/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/Normalizer.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Ast;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>Normalizer that uses XPathVisitor.</summary>
    public class Normalizer : XPathVisitor
    {
        private StaticContext _sc;

        /// <summary>Static Context is set to sc</summary>
        /// <param name="sc">is the StaticContext.</param>
        public Normalizer(StaticContext sc)
        {
            _sc = sc;
        }

        /// <summary>Returns the normalized tree</summary>
        /// <param name="xp">is the xpath expression.</param>
        /// <returns>the xpath expressions.</returns>
        public virtual object Visit(XPath xp)
        {
            ICollection exprs = new ArrayList();

            for (Iterator i = xp.Iterator(); i.HasNext();) {
                Expr e = (Expr) i.Next();

                Expr n = (Expr) e.Accept(this);

                exprs.Add(n);
            }

            return new XPath(exprs);
        }

        private void PrintVarExprPairs(Iterator i)
        {
            while (i.HasNext()) {
                VarExprPair pair = (VarExprPair) i.Next();

                QName var = pair.Varname();
                Expr e = pair.Expr();

                e.Accept(this);
            }
        }

        // does a for and a quantified expression
        // takes the iterator for var expr paris
        private void DoForExpr(Iterator iter, Expr expr)
        {
            ICollection vars = new ArrayList();

            // go through expression and cache variables
            while (iter.HasNext()) {
                VarExprPair pair = (VarExprPair) iter.Next();

                QName var = pair.Varname();
                Expr e = pair.Expr();

                // XXX this is wrong!
                // need to define new scope, and reference "inner scope"
                // [shadow outer vars]
                /*
                 * if(_sc.variable_exists(var)) report_error(new
                 * StaticNameError("Variable " + var.string() +
                 * " already defined"));
                 */
                // ok we can cheat here cuz we only care about variable
                // "presence" not its specific instance / value so we
                // can fakely shadow without creating explicit scopes
                // if variable already exists.... then leave it there...
                // [we do not need to create a new instance and delete
                // it at the end]
                // we only need to if variable does not exist
                // XXX: i fink this is all wrong
                vars.Add(var);

                e.Accept(this);
            }

            // add variables to scope
            for (Iterator i = vars.ToIterator(); i.HasNext();) {
                QName var = (QName) i.Next();
            }

            // do the bounded expression
            expr.Accept(this);

            // remove variables
        }

        /// <param name="fex">is the For expression.</param>
        /// <returns>fex expression.</returns>
        public virtual object Visit(ForExpr fex)
        {
            ForExpr last = fex;
            Expr ret = fex.Expr();
            int depth = 0;

            for (Iterator i = fex.Iterator(); i.HasNext();) {
                VarExprPair ve = (VarExprPair) i.Next();

                // ok we got nested fors...
                if (depth > 0) {
                    ICollection pairs = new ArrayList();
                    pairs.Add(ve);

                    ForExpr fe = new ForExpr(pairs, ret);
                    last.Set_expr(fe);

                    last = fe;
                }

                depth++;
            }

            // normalize return value, and set it to the last for expr
            ret.Accept(this);

            // get rid of the pairs in the parent (original) for
            if (depth > 1)
                fex.Truncate_pairs();

            return fex;
        }

        // XXX: code duplication
        /// <param name="qex">is the Quantified expression.</param>
        /// <returns>qex expression.</returns>
        public virtual object Visit(QuantifiedExpr qex)
        {
            QuantifiedExpr last = qex;
            Expr ret = qex.Expr();
            int depth = 0;

            for (Iterator i = qex.Iterator(); i.HasNext();) {
                VarExprPair ve = (VarExprPair) i.Next();

                // ok we got nested fors...
                if (depth > 0) {
                    ICollection pairs = new ArrayList();
                    pairs.Add(ve);

                    QuantifiedExpr qe = new QuantifiedExpr(qex.Type(), pairs, ret);
                    last.Set_expr(qe);

                    last = qe;
                }

                depth++;
            }

            // normalize return value, and set it to the last for expr
            ret.Accept(this);

            // get rid of the pairs in the parent (original) for
            if (depth > 1)
                qex.Truncate_pairs();

            return qex;
        }

        private void PrintExprs(Iterator i)
        {
            while (i.HasNext()) {
                Expr e = (Expr) i.Next();

                e.Accept(this);
            }
        }

        /// <param name="ifex">is the 'if' expression.</param>
        /// <returns>ifex expression.</returns>
        public virtual object Visit(IfExpr ifex)
        {

            PrintExprs(ifex.Iterator());

            ifex.Then_clause().Accept(this);

            ifex.Else_clause().Accept(this);

            return ifex;
        }

        /// <param name="name">of binary expression.</param>
        /// <param name="e">is the binary expression.</param>
        public virtual void PrintBinExpr(string name, BinExpr e)
        {
            e.Left().Accept(this);
            e.Right().Accept(this);
        }

        private BinExpr Make_logic_expr(BinExpr e)
        {
            ICollection normalized = Normalize_bin_args(e);

            XPathNode[] nor_arr= new XPathNode[2];
            int j = 0;

            for (Iterator i = normalized.ToIterator(); i.HasNext();) {
                nor_arr[j] = (XPathNode) i.Next();
                j++;
            }

            ICollection args = new ArrayList();
            args.Add(nor_arr[0]);
            e.Set_left(Make_function(new QName("fn", "boolean",
                    FnFunctionLibrary.XPATH_FUNCTIONS_NS), args));

            args.Clear();
            args.Add(nor_arr[1]);
            e.Set_right(Make_function(new QName("fn", "boolean",
                    FnFunctionLibrary.XPATH_FUNCTIONS_NS), args));

            return e;
        }

        /// <param name="orex">is the 'or' expression.</param>
        /// <returns>make logic expr(orex).</returns>
        public virtual object Visit(OrExpr orex)
        {
            return Make_logic_expr(orex);
        }

        /// <param name="andex">is the 'and' expression.</param>
        /// <returns>make logic expr(andex).</returns>
        public virtual object Visit(AndExpr andex)
        {
            return Make_logic_expr(andex);
        }

        /// <param name="cmpex">is the compare expression.</param>
        /// <returns>cmpex.</returns>
        public virtual object Visit(CmpExpr cmpex)
        {
            switch (cmpex.Type()) {
            case CmpExpr.EQ:
                return Make_CmpOp(cmpex, new QName("fs", "eq",
                        OpFunctionLibrary.XPATH_OP_NS));

            case CmpExpr.NE:
                return Make_CmpOp(cmpex, new QName("fs", "ne",
                        OpFunctionLibrary.XPATH_OP_NS));

            case CmpExpr.LT:
                return Make_CmpOp(cmpex, new QName("fs", "lt",
                        OpFunctionLibrary.XPATH_OP_NS));

            case CmpExpr.GT:
                return Make_CmpOp(cmpex, new QName("fs", "gt",
                        OpFunctionLibrary.XPATH_OP_NS));

            case CmpExpr.LE:
                return Make_CmpOp(cmpex, new QName("fs", "le",
                        OpFunctionLibrary.XPATH_OP_NS));

            case CmpExpr.GE:
                return Make_CmpOp(cmpex, new QName("fs", "ge",
                        OpFunctionLibrary.XPATH_OP_NS));

                // XXX don't have functs!
            case CmpExpr.IS:
                return Make_function(new QName("op", "node-equal"),
                        Normalize_bin_args(cmpex));

            case CmpExpr.LESS_LESS:
                return Make_function(new QName("op", "node-before"),
                        Normalize_bin_args(cmpex));

            case CmpExpr.GREATER_GREATER:
                return Make_function(new QName("op", "node-after"),
                        Normalize_bin_args(cmpex));
            }

            PrintBinExpr("CMP" + cmpex.Type(), cmpex);
            return cmpex;
        }

        private ICollection Normalize_bin_args(BinExpr e)
        {
            ICollection args = new ArrayList();

            XPathNode left = (XPathNode) e.Left().Accept(this);
            XPathNode right = (XPathNode) e.Right().Accept(this);

            args.Add(left);
            args.Add(right);

            return args;
        }

        /// <param name="rex">is the range expression.</param>
        /// <returns>a new function.</returns>
        public virtual object Visit(RangeExpr rex)
        {
            ICollection args = Normalize_bin_args(rex);
            return Make_function(new QName("op", "to",
                    OpFunctionLibrary.XPATH_OP_NS), args);
        }

        private XPathExpr Make_xpathexpr(PrimaryExpr pex)
        {
            FilterExpr fe = new FilterExpr(pex, new ArrayList());
            return new XPathExpr(0, fe);
        }

        private XPathExpr Make_int_lit(int i)
        {
            IntegerLiteral il = new IntegerLiteral(new BigInteger(i));
            return Make_xpathexpr(il);
        }

        private XPathExpr Make_string_lit(string s)
        {
            StringLiteral sl = new StringLiteral(s);
            return Make_xpathexpr(sl);
        }

        private XPathExpr Make_convert_operand(XPathExpr arg1, XPathExpr arg2)
        {
            ICollection args = new ArrayList();
            args.Add(arg1);
            args.Add(arg2);

            return Make_function(new QName("fs", "convert-operand",
                    OpFunctionLibrary.XPATH_OP_NS), args);
        }

        private XPathExpr Make_double_lit(double d)
        {
            DoubleLiteral dl = new DoubleLiteral(d);
            return Make_xpathexpr(dl);
        }

        // fs:fname( fs:convert-operand( fn:data(ARG1), 1.0E0 ),
        // fs:convert-operand( fn:data(ARG2), 1.0E0 )
        // )
        private XPathExpr Make_convert_binop(BinExpr e, XPathExpr convarg, QName name)
        {
            ICollection args = Normalize_bin_args(e);
            XPathExpr[] args_arr= new XPathExpr[2];
            int j = 0;

            for (Iterator i = args.ToIterator(); i.HasNext();) {
                args_arr[j] = (XPathExpr) i.Next();
                j++;
            }

            ICollection argsfname = new ArrayList();
            for (j = 0; j < 2; j++) {
                XPathExpr arg = Make_convert_operand(args_arr[j], convarg);
                argsfname.Add(arg);
            }
            return Make_function(name, argsfname);
        }

        private XPathExpr Make_ArithOp(BinExpr e, QName name)
        {
            return Make_convert_binop(e, Make_double_lit(1.0), name);
        }

        // fs:fname( fs:convert_operand( fn:data(ARG1), "string"),
        // fs:convert_operand( fn:data(ARG2), "string")
        // )
        private XPathExpr Make_CmpOp(BinExpr e, QName name)
        {
            return Make_convert_binop(e, Make_string_lit("string"), name);
        }

        /// <param name="addex">is the add expression.</param>
        /// <returns>a new function.</returns>
        public virtual object Visit(AddExpr addex)
        {
            return Make_ArithOp(addex, new QName("fs", "plus",
                    OpFunctionLibrary.XPATH_OP_NS));
        }

        /// <param name="subex">is the sub expression.</param>
        /// <returns>a new function.</returns>
        public virtual object Visit(SubExpr subex)
        {
            return Make_ArithOp(subex, new QName("fs", "minus",
                    OpFunctionLibrary.XPATH_OP_NS));
        }

        /// <param name="mulex">is the multiply expression.</param>
        /// <returns>a new function.</returns>
        public virtual object Visit(MulExpr mulex)
        {
            return Make_ArithOp(mulex, new QName("fs", "times",
                    OpFunctionLibrary.XPATH_OP_NS));
        }

        /// <param name="mulex">is the division expression.</param>
        /// <returns>a new function.</returns>
        public virtual object Visit(DivExpr mulex)
        {
            return Make_ArithOp(mulex, new QName("fs", "div",
                    OpFunctionLibrary.XPATH_OP_NS));
        }

        // XXX: integer cast!
        /// <param name="mulex">
        /// is the integer division expression that always returns an
        ///            integer.
        /// </param>
        /// <returns>a new function.</returns>
        public virtual object Visit(IDivExpr mulex)
        {
            return Make_ArithOp(mulex, new QName("fs", "idiv",
                    OpFunctionLibrary.XPATH_OP_NS));
        }

        /// <param name="mulex">is the mod expression.</param>
        /// <returns>a new function.</returns>
        public virtual object Visit(ModExpr mulex)
        {
            return Make_ArithOp(mulex, new QName("fs", "mod",
                    OpFunctionLibrary.XPATH_OP_NS));
        }

        /// <param name="unex">is the union expression.</param>
        /// <returns>a new function.</returns>
        public virtual object Visit(UnionExpr unex)
        {
            ICollection args = Normalize_bin_args(unex);
            return Make_function(new QName("op", "union",
                    OpFunctionLibrary.XPATH_OP_NS), args);
        }

        /// <param name="pipex">is the pipe expression.</param>
        /// <returns>a new function.</returns>
        public virtual object Visit(PipeExpr pipex)
        {
            ICollection args = Normalize_bin_args(pipex);
            return Make_function(new QName("op", "union",
                    OpFunctionLibrary.XPATH_OP_NS), args);
        }

        /// <param name="iexpr">is the intersect expression.</param>
        /// <returns>a new function.</returns>
        public virtual object Visit(IntersectExpr iexpr)
        {
            ICollection args = Normalize_bin_args(iexpr);
            return Make_function(new QName("op", "intersect",
                    OpFunctionLibrary.XPATH_OP_NS), args);
        }

        /// <param name="eexpr">is the except expression.</param>
        /// <returns>a new function.</returns>
        public virtual object Visit(ExceptExpr eexpr)
        {
            ICollection args = Normalize_bin_args(eexpr);
            return Make_function(new QName("op", "except",
                    OpFunctionLibrary.XPATH_OP_NS), args);
        }

        /// <param name="ioexp">is the instance of expression.</param>
        /// <returns>a ioexp.</returns>
        public virtual object Visit(InstOfExpr ioexp)
        {
            PrintBinExpr("INSTANCEOF", ioexp);
            return ioexp;
        }

        /// <param name="taexp">is the treat as expression.</param>
        /// <returns>a taexp.</returns>
        public virtual object Visit(TreatAsExpr taexp)
        {
            PrintBinExpr("TREATAS", taexp);
            return taexp;
        }

        /// <param name="cexp">is the castable expression.</param>
        /// <returns>cexp.</returns>
        public virtual object Visit(CastableExpr cexp)
        {
            PrintBinExpr("CASTABLE", cexp);
            return cexp;
        }

        /// <param name="cexp">is the cast expression.</param>
        /// <returns>cexp.</returns>
        public virtual object Visit(CastExpr cexp)
        {
            PrintBinExpr("CAST", cexp);
            return cexp;
        }

        /// <param name="name">is the name.</param>
        /// <param name="e">is the Un Expression.</param>
        public virtual void PrintUnExpr(string name, UnExpr e)
        {
            e.Arg().Accept(this);
        }

        /// <param name="e">is the minus expression.</param>
        /// <returns>new sub expression</returns>
        public virtual object Visit(MinusExpr e)
        {
            SubExpr se = new SubExpr(Make_int_lit(0), e.Arg());
            return se.Accept(this);
        }

        /// <param name="e">is the plus expression.</param>
        /// <returns>new add expression</returns>
        public virtual object Visit(PlusExpr e)
        {
            AddExpr ae = new AddExpr(Make_int_lit(0), e.Arg());

            return ae.Accept(this);
        }

        private XPathExpr Make_function(QName name, ICollection args)
        {

            FunctionCall fc = new FunctionCall(name, args);
            FilterExpr fe = new FilterExpr(fc, new ArrayList());
            return new XPathExpr(0, fe);
        }

        private XPathExpr Make_root_self_node()
        {

            // self::node()
            Step self_node = new ForwardStep(ForwardStep.SELF, new AnyKindTest());
            StepExpr self_node_expr = new AxisStep(self_node, new ArrayList());
            XPathExpr self_node_xpath = new XPathExpr(0, self_node_expr);

            // fn:root(self::node())
            ICollection args = new ArrayList();
            args.Add(self_node_xpath);
            XPathExpr xpe = Make_function(new QName("fn", "root",
                    FnFunctionLibrary.XPATH_FUNCTIONS_NS), args);

            return xpe;
        }

        private XPathExpr Make_descendant_or_self()
        {
            Step desc_self_node = new ForwardStep(ForwardStep.DESCENDANT_OR_SELF,
                    new AnyKindTest());
            StepExpr se = new AxisStep(desc_self_node, new ArrayList());

            return new XPathExpr(0, se);
        }

        /// <param name="e">is the xpath expression.</param>
        /// <returns>result.</returns>
        public virtual object Visit(XPathExpr e)
        {
            XPathExpr xp = e;
            int depth = 0; // indicates how many / we traversed
            XPathExpr result = e;

            while (xp != null) {
                int slashes = xp.Slashes();
                StepExpr se = xp.Expr();

                if (slashes == 1) {
                    // this is a single slash and nothing else...
                    if (se == null)
                        return Make_root_self_node();

                    // /RelativePathExpr
                    if (depth == 0) {
                        XPathExpr xpe = Make_root_self_node();
                        xpe.Set_next(e);

                        result = xpe;
                    }
                }

                if (slashes == 2) {
                    // //RelativePathExpr
                    if (depth == 0) {
                        XPathExpr desc = Make_descendant_or_self();
                        desc.Set_slashes(1);
                        e.Set_slashes(1);
                        desc.Set_next(e);

                        XPathExpr root_self = Make_root_self_node();
                        root_self.Set_next(desc);
                        return root_self;
                    }
                }

                if (se != null)
                    se.Accept(this);

                XPathExpr next = xp.Next();

                // peek if the next guy will have 2 slashes...
                if (next != null) {
                    // StepExpr//StepExpr
                    if (next.Slashes() == 2) {
                        // create the node to stick between the
                        // slashes
                        XPathExpr desc = Make_descendant_or_self();
                        desc.Set_slashes(1);

                        // current node / desc / next
                        xp.Set_next(desc);
                        desc.Set_next(next);
                        next.Set_slashes(1);
                    }
                }
                xp = next;
                depth++;
            }
            return result;
        }

        // XXX: normalzie!
        /// <param name="e">is the forward step.</param>
        /// <returns>e</returns>
        public virtual object Visit(ForwardStep e)
        {
            int axis = e.Axis();

            switch (axis) {
            case ForwardStep.AT_SYM:
                e.Set_axis(ForwardStep.ATTRIBUTE);
                break;

            case ForwardStep.NONE:
                e.Set_axis(ForwardStep.CHILD);
                break;

            }

            e.Node_test().Accept(this);

            return e;
        }

        /// <param name="e">is the reverse step.</param>
        /// <returns>e</returns>
        public virtual object Visit(ReverseStep e)
        {

            if (e.Axis() == ReverseStep.DOTDOT) {
                NodeTest nt1 = new AnyKindTest();
                Step s = new ReverseStep(ReverseStep.PARENT, nt1);

                return s;
            }

            NodeTest nt = e.Node_test();
            if (nt != null)
                nt.Accept(this);

            return e;
        }

        /// <param name="e">is the Name test.</param>
        /// <returns>e</returns>
        public virtual object Visit(NameTest e)
        {

            string prefix = e.Name().Prefix();

            // XXX: is this correct ?
            // i.e. if there is no prefix... its ok.. else it must exist
            if (prefix == null)
                return null;

            return e;
        }

        /// <param name="e">is the veriable reference.</param>
        /// <returns>e</returns>
        public virtual object Visit(VarRef e)
        {
            return e;
        }

        /// <param name="e">is the string literal.</param>
        /// <returns>e</returns>
        public virtual object Visit(StringLiteral e)
        {
            return e;
        }

        /// <param name="e">is the integer literal.</param>
        /// <returns>e</returns>
        public virtual object Visit(IntegerLiteral e)
        {
            return e;
        }

        /// <param name="e">is the double literal.</param>
        /// <returns>e</returns>
        public virtual object Visit(DoubleLiteral e)
        {
            return e;
        }

        /// <param name="e">is the decimal literal.</param>
        /// <returns>e</returns>
        public virtual object Visit(DecimalLiteral e)
        {
            return e;
        }

        /// <param name="e">is the par expression.</param>
        /// <returns>e</returns>
        public virtual object Visit(ParExpr e)
        {
            PrintExprs(e.Iterator());
            return e;
        }

        /// <param name="e">is the Cntx Item Expression.</param>
        /// <returns>new function</returns>
        public virtual object Visit(CntxItemExpr e)
        {
            return new VarRef(new QName("fs", "dot"));
        }

        // XXX: how do we normalize ?
        /// <param name="e">is the fucntion call.</param>
        /// <returns>e</returns>
        public virtual object Visit(FunctionCall e)
        {

            PrintExprs(e.Iterator());
            return e;
        }

        /// <param name="e">is the single type.</param>
        /// <returns>e</returns>
        public virtual object Visit(SingleType e)
        {
            return e;
        }

        /// <param name="e">is the sequence type.</param>
        /// <returns>e</returns>
        public virtual object Visit(SequenceType e)
        {
            ItemType it = e.Item_type();

            if (it != null)
                it.Accept(this);

            return e;
        }

        /// <param name="e">is the item type.</param>
        /// <returns>e</returns>
        public virtual object Visit(ItemType e)
        {

            switch (e.Type()) {
            case ItemType.ITEM:
                break;
            case ItemType.QNAME:
                break;

            case ItemType.KINDTEST:
                e.Kind_test().Accept(this);
                break;
            }

            return e;
        }

        /// <param name="e">is the any kind test.</param>
        /// <returns>e</returns>
        public virtual object Visit(AnyKindTest e)
        {
            return e;
        }

        /// <param name="e">is the document test.</param>
        /// <returns>e</returns>
        public virtual object Visit(DocumentTest e)
        {

            switch (e.Type()) {
            case DocumentTest.ELEMENT:
                e.Elem_test().Accept(this);
                break;

            case DocumentTest.SCHEMA_ELEMENT:
                e.Schema_elem_test().Accept(this);
                break;
            }
            return e;
        }

        /// <param name="e">is the text test.</param>
        /// <returns>e</returns>
        public virtual object Visit(TextTest e)
        {
            return e;
        }

        /// <param name="e">is the common test.</param>
        /// <returns>e</returns>
        public virtual object Visit(CommentTest e)
        {
            return e;
        }

        /// <param name="e">is the PI test.</param>
        /// <returns>e</returns>
        public virtual object Visit(PITest e)
        {
            string arg = e.Arg();
            if (arg == null)
                arg = "";

            return e;
        }

        // XXX NO CHECK ?
        /// <param name="e">is the attribute test.</param>
        /// <returns>e</returns>
        public virtual object Visit(AttributeTest e)
        {

            return e;
        }

        /// <param name="e">is the schema attribute test.</param>
        /// <returns>e</returns>
        public virtual object Visit(SchemaAttrTest e)
        {
            return e;
        }

        // XXX NO SEMANTIC CHECK?!
        /// <param name="e">is the element test.</param>
        /// <returns>e</returns>
        public virtual object Visit(ElementTest e)
        {

            return e;
        }

        /// <param name="e">is the schema element test.</param>
        /// <returns>e</returns>
        public virtual object Visit(SchemaElemTest e)
        {
            return e;
        }

        private void PrintCollExprs(Iterator i)
        {
            while (i.HasNext()) {
                ICollection exprs = (ICollection) i.Next();

                PrintExprs(exprs.ToIterator());
            }
        }

        /// <param name="e">is the axis step.</param>
        /// <returns>e</returns>
        public virtual object Visit(AxisStep e)
        {

            Step s = (Step) e.Step().Accept(this);
            e.Set_step(s);

            PrintCollExprs(e.Iterator());
            return e;
        }

        /// <param name="e">is the filter expression.</param>
        /// <returns>e</returns>
        public virtual object Visit(FilterExpr e)
        {
            PrimaryExpr pe = (PrimaryExpr) e.Primary().Accept(this);
            e.Set_primary(pe);

            PrintCollExprs(e.Iterator());
            return e;
        }
    }
}
