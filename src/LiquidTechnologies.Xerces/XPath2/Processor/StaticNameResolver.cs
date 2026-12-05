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
// (org/eclipse/wst/xml/xpath2/processor/StaticNameResolver.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Ast;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>This class resolves static names.</summary>
    public class StaticNameResolver : XPathVisitor, StaticChecker
    {
        internal class DummyError : Exception
        {
        }

        private StaticContext _sc;

        private StaticNameError _err;

        /// <summary>Constructor for static name resolver</summary>
        /// <param name="sc">is the static context.</param>
        public StaticNameResolver(StaticContext sc)
        {
            _sc = sc;
            _err = null;
        }

        // the problem is that visistor interface does not throw exceptions...
        // so we get around it ;D
        private void Report_error(StaticNameError err)
        {
            _err = err;
            throw new DummyError();
        }

        private void Report_bad_prefix(string prefix)
        {
            Report_error(StaticNsNameError.Unknown_prefix(prefix));
        }

        /// <summary>Check the XPath node.</summary>
        /// <param name="node">is the XPath node to check.</param>
        /// <exception cref="StaticError">static error.</exception>
        public virtual void Check(XPathNode node)
        {
            try {
                node.Accept(this);
            } catch (DummyError) {
                throw _err;
            }
        }

        /// <summary>Validate an XPath by visiting all the nodes.</summary>
        /// <param name="xp">is the XPath.</param>
        /// <returns>null.</returns>
        public virtual object Visit(XPath xp)
        {
            for (Iterator i = xp.Iterator(); i.HasNext();) {
                Expr e = (Expr) i.Next();

                e.Accept(this);
            }

            return null;
        }

        // does a for and a quantified expression
        // takes the iterator for var expr paris
        private void DoForExpr(Iterator iter, Expr expr)
        {
            int scopes = 0;

            // add variables to scope and check the binding sequence
            while (iter.HasNext()) {
                VarExprPair pair = (VarExprPair) iter.Next();

                QName var = pair.Varname();
                if (!_sc.Expand_qname(var))
                    Report_bad_prefix(var.Prefix());

                Expr e = pair.Expr();

                e.Accept(this);

                _sc.New_scope();
                scopes++;
                _sc.Add_variable(var);
            }

            _sc.New_scope();
            scopes++;
            expr.Accept(this);

            // kill the scopes
            for (int i = 0; i < scopes; i++)
                _sc.Destroy_scope();
        }

        /// <summary>Validate a for expression.</summary>
        /// <param name="fex">is the for expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(ForExpr fex)
        {

            DoForExpr(fex.Iterator(), fex.Expr());

            return null;
        }

        /// <summary>Validate a quantified expression.</summary>
        /// <param name="qex">is the quantified expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(QuantifiedExpr qex)
        {
            // lets cheat
            DoForExpr(qex.Iterator(), qex.Expr());

            return null;
        }

        private void PrintExprs(Iterator i)
        {
            while (i.HasNext()) {
                Expr e = (Expr) i.Next();

                e.Accept(this);
            }
        }

        /// <summary>Validate an if expression.</summary>
        /// <param name="ifex">is the if expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(IfExpr ifex)
        {

            PrintExprs(ifex.Iterator());

            ifex.Then_clause().Accept(this);

            ifex.Else_clause().Accept(this);

            return null;
        }

        /// <summary>Validate a binary expression by checking its left and right children.</summary>
        /// <param name="name">is the name of the binary expression.</param>
        /// <param name="e">is the expression itself.</param>
        public virtual void PrintBinExpr(string name, BinExpr e)
        {
            e.Left().Accept(this);
            e.Right().Accept(this);
        }

        /// <summary>Validate an OR expression.</summary>
        /// <param name="orex">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(OrExpr orex)
        {
            PrintBinExpr("OR", orex);
            return null;
        }

        /// <summary>Validate an AND expression.</summary>
        /// <param name="andex">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(AndExpr andex)
        {
            PrintBinExpr("AND", andex);
            return null;
        }

        /// <summary>Validate a comparison expression.</summary>
        /// <param name="cmpex">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(CmpExpr cmpex)
        {
            PrintBinExpr("CMP" + cmpex.Type(), cmpex);
            return null;
        }

        /// <summary>Validate a range expression.</summary>
        /// <param name="rex">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(RangeExpr rex)
        {
            PrintBinExpr("RANGE", rex);
            return null;
        }

        /// <summary>Validate an additon expression.</summary>
        /// <param name="addex">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(AddExpr addex)
        {
            PrintBinExpr("ADD", addex);
            return null;
        }

        /// <summary>Validate a subtraction expression.</summary>
        /// <param name="subex">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(SubExpr subex)
        {
            PrintBinExpr("SUB", subex);
            return null;
        }

        /// <summary>Validate a multiplication expression.</summary>
        /// <param name="mulex">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(MulExpr mulex)
        {
            PrintBinExpr("MUL", mulex);
            return null;
        }

        /// <summary>Validate a division expression.</summary>
        /// <param name="mulex">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(DivExpr mulex)
        {
            PrintBinExpr("DIV", mulex);
            return null;
        }

        /// <summary>Validate an integer divison expression.</summary>
        /// <param name="mulex">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(IDivExpr mulex)
        {
            PrintBinExpr("IDIV", mulex);
            return null;
        }

        /// <summary>Validate a mod expression.</summary>
        /// <param name="mulex">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(ModExpr mulex)
        {
            PrintBinExpr("MOD", mulex);
            return null;
        }

        /// <summary>Validate a union expression.</summary>
        /// <param name="unex">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(UnionExpr unex)
        {
            PrintBinExpr("UNION", unex);
            return null;
        }

        /// <summary>Validate a piped expression.</summary>
        /// <param name="pipex">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(PipeExpr pipex)
        {
            PrintBinExpr("PIPE", pipex);
            return null;
        }

        /// <summary>Validate an intersection expression.</summary>
        /// <param name="iexpr">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(IntersectExpr iexpr)
        {
            PrintBinExpr("INTERSECT", iexpr);
            return null;
        }

        /// <summary>Validate an except expression.</summary>
        /// <param name="eexpr">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(ExceptExpr eexpr)
        {
            PrintBinExpr("INT_EXCEPT", eexpr);
            return null;
        }

        /// <summary>Validate an 'instance of' expression.</summary>
        /// <param name="ioexp">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(InstOfExpr ioexp)
        {
            PrintBinExpr("INSTANCEOF", ioexp);
            return null;
        }

        /// <summary>Validate a 'treat as' expression.</summary>
        /// <param name="taexp">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(TreatAsExpr taexp)
        {
            PrintBinExpr("TREATAS", taexp);
            return null;
        }

        /// <summary>Validate a castable expression.</summary>
        /// <param name="cexp">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(CastableExpr cexp)
        {
            PrintBinExpr("CASTABLE", cexp);
            return null;
        }

        /// <summary>Validate a cast expression.</summary>
        /// <param name="cexp">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(CastExpr cexp)
        {
            PrintBinExpr("CAST", cexp);
            // check if the "target type" (RHS) is an atomic type, and exists in in-scope schema types
            QName type = ((SingleType) cexp.Right()).Type();
            if (!_sc.Function_exists(type, 1)) {
                Report_error(new StaticTypeNameError(null));
            }
            return null;
        }

        /// <summary>Validate a unary expression by checking its one child.</summary>
        /// <param name="name">is the name of the expression.</param>
        /// <param name="e">is the expression itself.</param>
        public virtual void PrintUnExpr(string name, UnExpr e)
        {
            e.Arg().Accept(this);
        }

        /// <summary>Validate a minus expression.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(MinusExpr e)
        {
            PrintUnExpr("MINUS", e);
            return null;
        }

        /// <summary>Validate a plus expression.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(PlusExpr e)
        {
            PrintUnExpr("PLUS", e);
            return null;
        }

        /// <summary>Validate an xpath expression.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(XPathExpr e)
        {
            XPathExpr xp = e;

            while (xp != null) {
                StepExpr se = xp.Expr();

                if (se != null)
                    se.Accept(this);

                xp = xp.Next();
            }
            return null;
        }

        /// <summary>Validate a forward step.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(ForwardStep e)
        {
            e.Node_test().Accept(this);

            return null;
        }

        /// <summary>Validate a reverse step.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(ReverseStep e)
        {

            NodeTest nt = e.Node_test();
            if (nt != null)
                nt.Accept(this);

            return null;
        }

        /// <summary>Validate a name test.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(NameTest e)
        {
            QName name = e.Name();

            if (!_sc.Expand_qname(name))
                Report_bad_prefix(name.Prefix());

            return null;
        }

        /// <summary>Validate a variable reference.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(VarRef e)
        {
            QName var = e.Name();
            if (!_sc.Expand_qname(var))
                Report_bad_prefix(var.Prefix());

            if (!_sc.Variable_in_scope(var))
                Report_error(new StaticVarNameError("Variable not in scope: "
                        + var.String()));
            return null;
        }

        /// <summary>Validate a string literal.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(StringLiteral e)
        {
            return null;
        }

        /// <summary>Validate an integer literal.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(IntegerLiteral e)
        {
            return null;
        }

        /// <summary>Validate a double literal.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(DoubleLiteral e)
        {
            return null;
        }

        /// <summary>Validate a decimal literal.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(DecimalLiteral e)
        {
            return null;
        }

        /// <summary>Validate a parenthesized expression.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(ParExpr e)
        {
            PrintExprs(e.Iterator());
            return null;
        }

        /// <summary>Validate a context item expression.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(CntxItemExpr e)
        {
            return null;
        }

        /// <summary>Validate a function call.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(FunctionCall e)
        {
            QName name = e.Name();

            if (!_sc.Expand_function_qname(name))
                Report_bad_prefix(name.Prefix());

            if (!_sc.Function_exists(name, e.Arity()))
                Report_error(new StaticFunctNameError("Function does not exist: "
                        + name.String() + " arity: " + e.Arity()));

            PrintExprs(e.Iterator());
            return null;
        }

        /// <summary>Validate a single type.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(SingleType e)
        {
            QName type = e.Type();
            if (!_sc.Expand_elem_type_qname(type))
                Report_bad_prefix(type.Prefix());

            return null;
        }

        /// <summary>Validate a sequence type.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(SequenceType e)
        {
            ItemType it = e.Item_type();

            if (it != null)
                it.Accept(this);

            return null;
        }

        /// <summary>Validate an item type.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(ItemType e)
        {

            switch (e.Type()) {
            case ItemType.ITEM:
                break;
            case ItemType.QNAME:
                QName type = e.Qname();
                if (!_sc.Expand_elem_type_qname(type))
                    Report_bad_prefix(type.Prefix());

                if (!_sc.Type_defined(type) && !_sc.Function_exists(type, 1)) {
                    Report_error(new StaticTypeNameError("Type not defined: " + type.String()));
                }
                break;

            case ItemType.KINDTEST:
                e.Kind_test().Accept(this);
                break;
            }

            return null;
        }

        /// <summary>Validate an any kind test.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(AnyKindTest e)
        {
            return null;
        }

        /// <summary>Validate a document test.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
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
            return null;
        }

        /// <summary>Validate a text test.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(TextTest e)
        {
            return null;
        }

        /// <summary>Validate a comment test.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(CommentTest e)
        {
            return null;
        }

        /// <summary>Validate a processing instructing test.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(PITest e)
        {
            string arg = e.Arg();
            if (arg == null)
                arg = "";

            return null;
        }

        // XXX NO CHECK ?
        /// <summary>Validate an attribute test.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(AttributeTest e)
        {
            QName name = e.Name();

            if (name == null)
                return null;

            if (!_sc.Expand_qname(name))
                Report_bad_prefix(name.Prefix());

            name = e.Type();
            if (name == null)
                return null;

            if (!_sc.Expand_elem_type_qname(name))
                Report_bad_prefix(name.Prefix());

            return null;
        }

        /// <summary>Validate a schema attribute test.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(SchemaAttrTest e)
        {
            QName name = e.Arg();

            if (!_sc.Expand_qname(name))
                Report_bad_prefix(name.Prefix());

            if (!_sc.Attribute_declared(name))
                Report_error(new StaticAttrNameError("Attribute not decleared: "
                        + name.String()));

            return null;
        }

        // XXX NO SEMANTIC CHECK?!
        /// <summary>Validate an element test.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(ElementTest e)
        {
            QName name = e.Name();

            if (name == null)
                return null;

            if (!_sc.Expand_elem_type_qname(name))
                Report_bad_prefix(name.Prefix());

            name = e.Type();
            if (name == null)
                return null;

            if (!_sc.Expand_elem_type_qname(name))
                Report_bad_prefix(name.Prefix());

            return null;
        }

        /// <summary>Validate a schema element test.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(SchemaElemTest e)
        {
            QName elem = e.Name();

            if (!_sc.Expand_elem_type_qname(elem))
                Report_bad_prefix(elem.Prefix());

            if (!_sc.Element_declared(elem))
                Report_error(new StaticElemNameError("Element not declared: "
                        + elem.String()));
            return null;
        }

        private void PrintCollExprs(Iterator i)
        {
            while (i.HasNext()) {
                ICollection exprs = (ICollection) i.Next();

                PrintExprs(exprs.ToIterator());
            }
        }

        /// <summary>Validate an axis step.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(AxisStep e)
        {

            e.Step().Accept(this);

            PrintCollExprs(e.Iterator());
            return null;
        }

        /// <summary>Validate a filter expression.</summary>
        /// <param name="e">is the expression.</param>
        /// <returns>null.</returns>
        public virtual object Visit(FilterExpr e)
        {
            e.Primary().Accept(this);

            PrintCollExprs(e.Iterator());
            return null;
        }
    }
}
