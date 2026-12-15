/*******************************************************************************
 * Copyright (c) 2005, 2011 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 274805 - improvements to xs:integer data type 
 *     Jesper Steen Moeller - bug 285145 - check arguments to op:to
 *     Jesper Steen Moeller - bug 262765 - fixed node state iteration
 *     Jesper Steen Moller  - bug 275610 - Avoid big time and memory overhead for externals
 *     Jesper Steen Moller  - bug 280555 - Add pluggable collation support
 *     Jesper Steen Moller  - bug 281938 - undefined context should raise error
 *     Jesper Steen Moller  - bug 262765 - use correct 'effective boolean value'
 *     Jesper Steen Moller  - bug 312191 - instance of test fails with partial matches
 *     Mukul Gandhi         - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *     Mukul Gandhi         - bug 325262 - providing ability to store an XPath2 sequence into an user-defined variable
 *     Jesper Steen Moller  - bug 316988 - Removed O(n^2) performance for large results
 *     Mukul Gandhi         - bug 343224 - allow user defined simpleType definitions to be available in in-scope schema types
 *     Mukul Gandhi         - bug 353373 - "preceding" & "following" axes behavior is erroneous
 *     Mukul Gandhi         - bug 362026 - "instance of" must not atomize the LHS before the comparison check
 *     Mukul Gandhi         - bug 362446 - providing API to have non document node as root node of an XDM tree
 *     Mukul Gandhi			- bug 393904 - improvements to computing typed value of element nodes
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/DefaultEvaluator.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Ast;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>Default evaluator interface</summary>
    public class DefaultEvaluator : XPathVisitor, Evaluator
    {
        private static readonly string XML_SCHEMA_NS = "http://www.w3.org/2001/XMLSchema";

        private static readonly QName ANY_ATOMIC_TYPE = new QName("xs",
			"anyAtomicType", XML_SCHEMA_NS);

        internal class DummyError : Exception
        {
            // 0: dynamic error
            // 1: type error
            private int _type;

            public DummyError(int type)
            {
                _type = type;
            }

            public virtual int Type()
            {
                return _type;
            }
        }

        private DynamicContext _dc;

        private XPathException _err;

        // stuff anyone may use
        private ICollection _g_coll;

        private XSInteger _g_xsint;

        // this is a parameter that may be set on a call...
        // the parameter may become invalid on the next call... i.e. the
        // previous parameter is not saved... so use with care! [remember...
        // this thing is highly recursive]
        private object _param;

        // temporary variable to track if a reverse step is currently been processed
        private bool fIsReverseStep = false;

        internal class Pair
        {
            public object _one;

            public object _two;

            public Pair(object o, object t)
            {
                _one = o;
                _two = t;
            }
        }

        /// <summary>set parameters</summary>
        /// <param name="dc">is the dynamic context.</param>
        /// <param name="doc">is the document.</param>
        public DefaultEvaluator(DynamicContext dc, Document doc)
        {
            _dc = dc;
            _err = null;

            // initialize context item with root of document
            ResultSequence rs = ResultSequenceFactory.Create_new();
            if (doc != null) rs.Add(new DocType(doc));

            _dc.Set_focus(new Focus(rs));

            _param = null;

            _g_coll = new ArrayList();
            _g_xsint = new XSInteger();
        }

        /// <summary>set parameters</summary>
        /// <param name="dc">is the dynamic context.</param>
        /// <param name="doc">is the document.</param>
        /// <param name="rootNode">possibly a non document node as root node of XDM tree.</param>
        public DefaultEvaluator(DynamicContext dc, Document doc, Node rootNode)
        {
            _dc = dc;
            _err = null;

            // initialize context item with root of document
            ResultSequence rs = ResultSequenceFactory.Create_new();
            if (rootNode != null && rootNode.OwnerDocument == doc) {
                _dc.RootNode = rootNode;
                // only "document node" and "element node" are currently supported as root nodes
                if (rootNode.NodeType == NodeConstants.DOCUMENT_NODE) {
                    rs.Add(new DocType((Document) rootNode));
                }
                else if (rootNode.NodeType == NodeConstants.ELEMENT_NODE) {
                    rs.Add(new ElementType((Element) rootNode));
                }
                _dc.Set_focus(new Focus(rs));
            }
            else {
                if (doc != null) rs.Add(new DocType(doc));
               _dc.Set_focus(new Focus(rs));
            }

            _param = null;

            _g_coll = new ArrayList();
            _g_xsint = new XSInteger();
        }

        // XXX this kinda sux
        // the problem is that visistor interface does not throw exceptions...
        // so we get around it ;D
        private void Report_error(DynamicError err)
        {
            _err = err;
            throw new DummyError(0);
        }

        private void Report_error(TypeError err)
        {
            _err = err;
            throw new DummyError(1);
        }

        private void Report_error(StaticNameError err)
        {
            throw new DummyError(666);
        }

        /// <summary>evaluate the xpath node</summary>
        /// <param name="node">is the xpath node.</param>
        /// <exception cref="dynamic">error.</exception>
        /// <returns>result sequence.</returns>
        public virtual ResultSequence Evaluate(XPathNode node)
        {
            try {
                return (ResultSequence) node.Accept(this);
            } catch (DummyError e) {
                switch (e.Type()) {
                case 0:
                    throw (DynamicError) _err;
                case 1:
                    throw new DynamicError((TypeError) _err);

                default:
                    JavaAssert.Assert(false);
                    break; // PORT: Java falls out of the switch
                }
            }

            return null; // unreach
        }

        // basically the comma operator...
        private ResultSequence Do_expr(Iterator i)
        {

            ResultSequence rs = null;

            while (i.HasNext()) {
                Expr e = (Expr) i.Next();

                ResultSequence result = (ResultSequence) e.Accept(this);

                if (rs == null)
                    rs = result;
                else
                    rs.Concat(result);
            }

            if (rs == null)
                rs = ResultSequenceFactory.Create_new();
            return rs;
        }

        /// <summary>iterate through xpath expression</summary>
        /// <param name="xp">is the xpath.</param>
        /// <returns>result sequence.</returns>
        public virtual object Visit(XPath xp)
        {
            ResultSequence rs = Do_expr(xp.Iterator());

            return rs;
        }

        // XXX ugly
        // type: 0 = for [return == "correct"]
        // 1 = for all [return false, return empty on true]
        // 2 = there exists [return true, return empty on false]
        private ResultSequence Do_for_quantified_expr(ListIterator iter, Expr finalexpr, int type)
        {

            // we have more vars to bind...
            if (iter.HasNext()) {
                bool allocated_var = false;
                ResultSequence result = ResultSequenceFactory.Create_new();
                VarExprPair ve = (VarExprPair) iter.Next();

                // evaluate binding sequence
                ResultSequence rs = (ResultSequence) ve.Expr().Accept(this);

                // XXX
                if (rs.Empty()) {
                    iter.Previous();
                    return result;
                }

                QName varname = ve.Varname();

                // for each item of binding sequence, bind the range
                // variable and do the expression, concatenating the
                // result

                for (Iterator i = rs.Iterator(); i.HasNext();) {
                    AnyType item = (AnyType) i.Next();

                    _dc.Set_variable(varname, item);
                    allocated_var = true;

                    _dc.New_scope();
                    ResultSequence res = Do_for_quantified_expr(iter, finalexpr,
                            type);
                    _dc.Destroy_scope();
                    JavaAssert.Assert(res != null);

                    // ok here we got a "real" result, now figure
                    // out what to do with it
                    XSBoolean effbool = null;
                    switch (type) {
                    // for expression
                    case 0:
                        result.Concat(res);
                        break;

                    // we need the effective boolean value
                    // of the expression
                    case 1:
                    case 2:
                        effbool = Effective_boolean_value(res);
                        break;

                    default:
                        JavaAssert.Assert(false);
                        break; // PORT: Java falls out of the switch
                    }

                    // we got a quantified expression
                    if (effbool != null) {
                        // for all
                        if (type == 1) {
                            result = ResultSequenceFactory.Create_new(effbool);
                            if (!effbool.Value())
                                break;
                        }
                        // there exists
                        else if (type == 2) {
                            result = ResultSequenceFactory.Create_new(effbool);
                            if (effbool.Value())
                                break;
                        } else
                            JavaAssert.Assert(false);
                    }
                }

                if (allocated_var) {
                    bool del = _dc.Del_variable(varname);
                    JavaAssert.Assert(del == true);
                }

                iter.Previous();
                return result;
            }
            // we finally got to do the "last expression"
            else {
                return (ResultSequence) finalexpr.Accept(this);
            }
        }

        /// <summary>visit for expression</summary>
        /// <param name="fex">is the for expression.</param>
        /// <returns>a new function.</returns>
        public virtual object Visit(ForExpr fex)
        {
            // XXX
            IList pairs = new ArrayList(fex.Ve_pairs());
            return Do_for_quantified_expr(pairs.ListIterator(), fex.Expr(), 0);
        }

        /// <summary>visit quantified expression</summary>
        /// <param name="qex">is the quantified expression.</param>
        /// <returns>a new function or null.</returns>
        public virtual object Visit(QuantifiedExpr qex)
        {
            // XXX
            IList pairs = new ArrayList(qex.Ve_pairs());

            int hack = 0;

            switch (qex.Type()) {
            case QuantifiedExpr.SOME:
                hack = 2;
                break;
            case QuantifiedExpr.ALL:
                hack = 1;
                break;

            default:
                JavaAssert.Assert(false);
                return null; // unreach
            }
            ResultSequence rs = Do_for_quantified_expr(pairs.ListIterator(), qex
                    .Expr(), hack);

            // make sure we found answer
            if (!rs.Empty())
                return rs;

            // ok because all of this is a hack... here we go
            switch (qex.Type()) {
            case QuantifiedExpr.SOME:
                return ResultSequenceFactory.Create_new(new XSBoolean(false));
            case QuantifiedExpr.ALL:
                return ResultSequenceFactory.Create_new(new XSBoolean(true));
            default:
                JavaAssert.Assert(false);
                return null; // unreach
            }
        }

        /// <summary>visit if expression</summary>
        /// <param name="ifex">is the if expression.</param>
        /// <returns>a ifex.then_clause().accept(this).</returns>
        public virtual object Visit(IfExpr ifex)
        {
            ResultSequence test_res = Do_expr(ifex.Iterator());

            XSBoolean res = Effective_boolean_value(test_res);

            if (res.Value())
                return ifex.Then_clause().Accept(this);
            else
                return ifex.Else_clause().Accept(this);
        }

        private bool[] Do_logic_exp(BinExpr e)
        {
            ICollection args = Do_bin_args(e);

            Iterator argiter = args.ToIterator();

            ResultSequence one = (ResultSequence) argiter.Next();
            ResultSequence two = (ResultSequence) argiter.Next();

            bool oneb = Effective_boolean_value(one).Value();
            bool twob = Effective_boolean_value(two).Value();

            bool[] res= { oneb, twob };
            return res;
        }

        /// <summary>visit or expression</summary>
        /// <param name="orex">is the or expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(OrExpr orex)
        {
            bool[] res= Do_logic_exp(orex);

            return ResultSequenceFactory
                    .Create_new(new XSBoolean(res[0] || res[1]));
        }

        /// <summary>visit and expression</summary>
        /// <param name="andex">is the and expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(AndExpr andex)
        {
            bool[] res= Do_logic_exp(andex);

            return ResultSequenceFactory
                    .Create_new(new XSBoolean(res[0] && res[1]));
        }

        private ResultSequence Node_cmp(int type, ICollection args)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            JavaAssert.Assert(args.Count == 2);

            Iterator argsiter = args.ToIterator();

            ResultSequence one = (ResultSequence) argsiter.Next();
            ResultSequence two = (ResultSequence) argsiter.Next();

            int size_one = one.Size();
            int size_two = two.Size();

            if (size_one > 1 || size_two > 1)
                Report_error(TypeError.Invalid_type(null));

            if (size_one == 0 || size_two == 0)
                return rs;

            AnyType at_one = one.First();
            AnyType at_two = two.First();

            if (!(at_one is NodeType) || !(at_two is NodeType))
                Report_error(TypeError.Invalid_type(null));

            // ok we got the args finally
            NodeType nt_one = (NodeType) at_one;
            NodeType nt_two = (NodeType) at_two;

            bool answer = false; // we are pessimistic as usual

            // do comparison
            switch (type) {
            case CmpExpr.IS:
                answer = nt_one.Node_value() == nt_two.Node_value();
                break;

            case CmpExpr.LESS_LESS:
                answer = nt_one.Before(nt_two);
                break;

            case CmpExpr.GREATER_GREATER:
                answer = nt_one.After(nt_two);
                break;

            default:
                JavaAssert.Assert(false);
                break; // PORT: Java falls out of the switch
            }

            rs.Add(new XSBoolean(answer));
            return rs;
        }

        /// <summary>visit compare expression</summary>
        /// <param name="cmpex">is the compare expression.</param>
        /// <returns>a new function or null</returns>
        public virtual object Visit(CmpExpr cmpex)
        {
            try {
                ICollection args = Do_bin_args(cmpex);

                switch (cmpex.Type()) {
                case CmpExpr.EQ:
                    return FsEq.Fs_eq_value(args, _dc);

                case CmpExpr.NE:
                    return FsNe.Fs_ne_value(args, _dc);

                case CmpExpr.GT:
                    return FsGt.Fs_gt_value(args, _dc);

                case CmpExpr.LT:
                    return FsLt.Fs_lt_value(args, _dc);

                case CmpExpr.GE:
                    return FsGe.Fs_ge_value(args, _dc);

                case CmpExpr.LE:
                    return FsLe.Fs_le_value(args, _dc);

                case CmpExpr.EQUALS:
                    return FsEq.Fs_eq_general(args, _dc);

                case CmpExpr.NOTEQUALS:
                    return FsNe.Fs_ne_general(args, _dc);

                case CmpExpr.GREATER:
                    return FsGt.Fs_gt_general(args, _dc);

                case CmpExpr.LESSTHAN:
                    return FsLt.Fs_lt_general(args, _dc);

                case CmpExpr.GREATEREQUAL:
                    return FsGe.Fs_ge_general(args, _dc);

                case CmpExpr.LESSEQUAL:
                    return FsLe.Fs_le_general(args, _dc);

                case CmpExpr.IS:
                case CmpExpr.LESS_LESS:
                case CmpExpr.GREATER_GREATER:
                    return Node_cmp(cmpex.Type(), args);

                default:
                    JavaAssert.Assert(false);
                    break; // PORT: Java falls out of the switch
                }
            } catch (DynamicError err) {
                Report_error(err);
            }
            return null; // unreach
        }

        /// <summary>visit range expression</summary>
        /// <param name="rex">is the range expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(RangeExpr rex)
        {
            ResultSequence one = (ResultSequence) rex.Left().Accept(this);
            ResultSequence two = (ResultSequence) rex.Right().Accept(this);
            if (one.Empty() || two.Empty()) return ResultSequenceFactory.Create_new();
            ICollection args = new ArrayList();
            args.Add(one);
            args.Add(two);

            try {
                return OpTo.Op_to(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        private XSBoolean Effective_boolean_value(ResultSequence rs)
        {
            try {
                return FnBoolean.Fn_boolean(rs);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        /// <summary>visit and expression</summary>
        /// <param name="addex">is the and expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(AddExpr addex)
        {
            try {
                ICollection args = Do_bin_args(addex);
                return FsPlus.Fs_plus(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        /// <summary>visit sub expression</summary>
        /// <param name="subex">is the sub expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(SubExpr subex)
        {
            try {
                ICollection args = Do_bin_args(subex);
                return FsMinus.Fs_minus(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        /// <summary>visit multiply expression</summary>
        /// <param name="mulex">is the mul expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(MulExpr mulex)
        {
            try {
                ICollection args = Do_bin_args(mulex);
                return FsTimes.Fs_times(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        /// <summary>visit division expression</summary>
        /// <param name="mulex">is the division expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(DivExpr mulex)
        {
            try {
                ICollection args = Do_bin_args(mulex);
                return FsDiv.Fs_div(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        /// <summary>visit integer division expression</summary>
        /// <param name="mulex">is the integer division expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(IDivExpr mulex)
        {
            try {
                ICollection args = Do_bin_args(mulex);
                return FsIDiv.Fs_idiv(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        /// <summary>visit modular expression</summary>
        /// <param name="mulex">is the modular expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(ModExpr mulex)
        {
            try {
                ICollection args = Do_bin_args(mulex);
                return FsMod.Fs_mod(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        private ICollection Do_bin_args(BinExpr e)
        {
            ResultSequence one = (ResultSequence) e.Left().Accept(this);
            ResultSequence two = (ResultSequence) e.Right().Accept(this);

            ICollection args = new ArrayList();
            args.Add(one);
            args.Add(two);

            return args;
        }

        /// <summary>visit union expression</summary>
        /// <param name="unex">is the union expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(UnionExpr unex)
        {
            try {
                ICollection args = Do_bin_args(unex);
                return OpUnion.Op_union(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        // XXX same as above
        /// <summary>visit pipe expression</summary>
        /// <param name="pipex">is the pipe expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(PipeExpr pipex)
        {
            try {
                ICollection args = Do_bin_args(pipex);
                return OpUnion.Op_union(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        /// <summary>visit intersect expression</summary>
        /// <param name="iexpr">is the intersect expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(IntersectExpr iexpr)
        {
            try {
                ICollection args = Do_bin_args(iexpr);
                return OpIntersect.Op_intersect(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        /// <summary>visit except expression</summary>
        /// <param name="eexpr">is the except expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(ExceptExpr eexpr)
        {
            try {
                ICollection args = Do_bin_args(eexpr);
                return OpExcept.Op_except(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        /// <summary>visit instance of expression</summary>
        /// <param name="ioexp">is the instance of expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(InstOfExpr ioexp)
        {
            // get the value
            ResultSequence rs = (ResultSequence) ioexp.Left().Accept(this);

            // get the sequence type
            SequenceType seqt = (SequenceType) ioexp.Right();
            return ResultSequenceFactory.Create_new(new XSBoolean(IsInstanceOf(rs, seqt)));
        }

        private bool IsInstanceOf(ResultSequence rs, SequenceType seqt)
        {
            object oldParam = this._param;
            try {
                this._param = new Pair(null, rs);
                int sequenceLength = rs.Size();
                // Run the matcher
                seqt.Accept(this);
                int lengthAfter = rs.Size();

                if (sequenceLength != lengthAfter)
                    return false; // Something didn't match, so it's not an instance of it

                return seqt.IsLengthValid(sequenceLength);
            } finally {
                this._param = oldParam;
            }
        }

        /// <summary>visit treat-as expression</summary>
        /// <param name="taexp">is the treat-as expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(TreatAsExpr taexp)
        {

            ResultSequence rs = (ResultSequence) taexp.Left().Accept(this);

            SequenceType seqt = (SequenceType) taexp.Right();
            SeqType st = new SeqType(seqt, _dc, rs);

            try {
                st.Match(rs);
            } catch (DynamicError err) {
                Report_error(err);
            }

            return rs;
        }

        /// <summary>visit castable expression</summary>
        /// <param name="cexp">is the castable expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(CastableExpr cexp)
        {
            bool castable = false;
            try {
                CastExpr ce = new CastExpr((Expr) cexp.Left(), (SingleType) cexp.Right());
                Visit(ce);
                castable = true;
            } catch (Exception) {
                castable = false;
            }

            return ResultSequenceFactory.Create_new(new XSBoolean(castable));
        }

        /// <summary>visit cast expression</summary>
        /// <param name="cexp">is the cast expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(CastExpr cexp)
        {

            ResultSequence rs = (ResultSequence) cexp.Left().Accept(this);
            SingleType st = (SingleType) cexp.Right();

            try {
               rs = FnData.Atomize(rs);
            }
            catch (DynamicError err) {
               Report_error(err);
               return null; // unreach
            }

            if (rs.Size() > 1)
                Report_error(TypeError.Invalid_type(null));

            if (rs.Empty()) {
                if (st.Qmark())
                    return rs;
                else
                    Report_error(TypeError.Invalid_type(null));
            }

            AnyType at = rs.First();

            if (!(at is AnyAtomicType))
                Report_error(TypeError.Invalid_type(null));

            AnyAtomicType aat = (AnyAtomicType) at;

            QName type = st.Type();

            if (_dc.Function_exists(type, 1)) {
                // check if constructor exists
                // prepare args from function
                ICollection args = new ArrayList();
                args.Add(ResultSequenceFactory.Create_new(aat));
                try {
                    return _dc.Evaluate_function(type, args);
                } catch (DynamicError err) {
                    Report_error(err);
                    return null; // unreach
                }
            }
            else {
                // check castable with other in-scope "use defined" simple types
                XSTypeDefinition inScopeTypeDefn = ((DefaultStaticContext) _dc).GetInScopeTypeDefinition(type);
                if (inScopeTypeDefn == null || inScopeTypeDefn is XSComplexTypeDefinition ||
                      ((XSSimpleTypeDefinition) inScopeTypeDefn).Variety != XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC) {
                    throw new DummyError(1);
                }
                else if (XPath20TypeHelper.IsValueValidForSimpleType(at.String_value(), (XSSimpleType) inScopeTypeDefn)) {
                    return JavaBoolean.ValueOf(true);
                }
                else {
                    throw new DummyError(0);
                }
            }
        }

        /// <summary>visit minus expression</summary>
        /// <param name="e">is the minus expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(MinusExpr e)
        {
            ResultSequence rs = (ResultSequence) e.Arg().Accept(this);

            ICollection args = new ArrayList();
            args.Add(rs);

            try {
                return FsMinus.Fs_minus_unary(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        /// <summary>visit plus expression</summary>
        /// <param name="e">is the plus expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(PlusExpr e)
        {
            ResultSequence rs = (ResultSequence) e.Arg().Accept(this);

            ICollection args = new ArrayList();
            args.Add(rs);

            try {
                return FsPlus.Fs_plus_unary(args);
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        // this will evaluate the step expression for the whole focus and return
        // the result.
        //
        // i.e. It will execute the step expression for each item in the focus
        // [each time changing the context item].
        private ResultSequence Do_step(StepExpr se)
        {

            ResultSequence rs = ResultSequenceFactory.Create_new();
            ArrayList results = new ArrayList();
            int type = 0; // 0: don't know yet
            // 1: atomic
            // 2: node

            Focus focus = _dc.Focus();
            int original_pos = focus.Position();

            // execute step for all items in focus
            while (true) {
                results.Add(se.Accept(this));

                // go to next
                if (!focus.Advance_cp())
                    break;
            }

            // make sure we didn't change focus
            focus.Set_position(original_pos);

            bool node_types = false;

            // check the results
            for (Iterator i = results.ToIterator(); i.HasNext();) {
                ResultSequence result = (ResultSequence) i.Next();

                // make sure results are of same type, and add them in
                for (Iterator j = result.Iterator(); j.HasNext();) {
                    AnyType item = (AnyType) j.Next();

                    // first item
                    if (type == 0) {
                        if (item is AnyAtomicType)
                            type = 1;
                        else if (item is NodeType)
                            type = 2;
                        else
                            JavaAssert.Assert(false);
                    }

                    // make sure we got coherent types
                    switch (type) {
                    // atomic... just concat
                    case 1:
                        if (!(item is AnyAtomicType))
                            Report_error(TypeError.Mixed_vals(null));
                        rs.Add(item);
                        break;

                    case 2:
                        node_types = true;
                        if (!(item is NodeType))
                            Report_error(TypeError.Mixed_vals(null));
                        rs.Add(item);
                        break;

                    default:
                        JavaAssert.Assert(false);
                        break; // PORT: Java falls out of the switch
                    }
                }
            }

            // XXX lame
            if (node_types) {
                rs = NodeType.Linearize(rs);
            }

            return rs;
        }

        private ResultSequence Root_self_node()
        {
            Axis axis = new SelfAxis();
            ResultSequence rs;

            // XXX the cast!!!
            rs = axis.Iterate((NodeType) _dc.Context_item(), _dc);

            rs = Kind_test(rs, typeof(NodeType));

            try {
                IList records = new ArrayList();
                records.Add(rs);
                rs = FnRoot.Fn_root(records, _dc);
            } catch (DynamicError err) {
                Report_error(err);
            }
            return rs;
        }

        private ResultSequence Descendant_or_self_node(ResultSequence rs)
        {
            ResultSequence res = ResultSequenceFactory.Create_new();
            Axis axis = new DescendantOrSelfAxis();

            // for all nodes, get descendant or self nodes
            for (Iterator i = rs.Iterator(); i.HasNext();) {
                NodeType item = (NodeType) i.Next();

                ResultSequence nodes = axis.Iterate(item, _dc);
                nodes = Kind_test(nodes, typeof(NodeType));

                res.Concat(nodes);
            }

            return res;
        }

        /// <summary>visit XPath expression</summary>
        /// <param name="e">is the XPath expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(XPathExpr e)
        {
            XPathExpr xp = e;

            ResultSequence rs = null;
            Focus original_focus = _dc.Focus();

            // do all the steps
            while (xp != null) {
                StepExpr se = xp.Expr();

                if (se != null) {
                    // this is not the first step
                    if (rs != null) {
                        // XXX ?
                        // the expression didn't return any
                        // results...
                        if (rs.Size() == 0)
                            break;

                        // make sure result of previous step are
                        // nodes!
                        for (Iterator i = rs.Iterator(); i.HasNext();) {
                            AnyType item = (AnyType) i.Next();

                            if (!(item is NodeType)) {
                                Report_error(TypeError.Step_conatins_atoms(null));
                                return null; // unreach
                            }
                        }

                        // check if we got a //
                        if (xp.Slashes() == 2) {
                            rs = Descendant_or_self_node(rs);

                            if (rs.Size() == 0)
                                break;
                        }

                        // make result of previous step the new
                        // focus
                        _dc.Set_focus(new Focus(rs));

                        // do the step for all item in context
                        rs = Do_step(se);
                    }
                    // this is first step...
                    // note... we may be called from upstream...
                    // like in the expression sorbo/*[2] ... we may
                    // be called to evaluate the 2... the caller
                    // will iterate through the whole outer focus
                    // for us
                    else {
                        // XXX ???
                        if (xp.Slashes() == 1) {
                            rs = Root_self_node();
                            _dc.Set_focus(new Focus(rs));

                            rs = Do_step(se);
                        } else if (xp.Slashes() == 2) {
                            ResultSequence res = ResultSequenceFactory.Create_new();
                            rs = Root_self_node();

                            rs = Descendant_or_self_node(rs);

                            _dc.Set_focus(new Focus(rs));

                            rs = Do_step(se);
                        } else
                            rs = (ResultSequence) se.Accept(this);
                    }
                }
                // the expression is "/"
                else {
                    JavaAssert.Assert(xp.Slashes() == 1);

                    rs = Root_self_node();
                }

                xp = xp.Next();
            }

            // restore focus
            _dc.Set_focus(original_focus);

            return rs;
        }

        /// <summary>visit a forward step expression</summary>
        /// <param name="e">is the forward step.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(ForwardStep e)
        {

            // get context node
            AnyType ci = _dc.Context_item();

            if (ci == null)
                Report_error(DynamicError.ContextUndefined());

            if (!(ci is NodeType))
                Report_error(TypeError.Ci_not_node(ci.String_type()));

            NodeType cn = (NodeType) ci;

            // get the nodes on the axis
            ForwardAxis axis = e.Iterator();
            ResultSequence nodes = axis.Iterate(cn, _dc);
            // get all nodes in the axis, and principal node
            Pair arg = new Pair(axis.Principal_node_kind().String_type(), nodes);

            // do the name test
            _param = arg;
            ResultSequence rs = (ResultSequence) e.Node_test().Accept(this);
            if (_dc.RootNode != null) {
               rs = RemoveInvalidNodesFromResultSet(rs, _dc.RootNode );
            }

            return rs;
        }

        // XXX unify with top
        /// <summary>visit a reverse step expression</summary>
        /// <param name="e">is the reverse step.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(ReverseStep e)
        {
            fIsReverseStep = true;
            // get context node
            AnyType ci = _dc.Context_item();

            if (!(ci is NodeType))
                Report_error(TypeError.Ci_not_node(ci.String_type()));

            NodeType cn = (NodeType) ci;

            // get the nodes on the axis
            ReverseAxis axis = e.Iterator();

            // short for "gimme da parent"
            if (e.Axis() == ReverseStep.DOTDOT) {
                axis = new ParentAxis();
                ResultSequence nodes1 = Kind_test(axis.Iterate(cn, _dc), typeof(NodeType));
                if (_dc.RootNode != null) {
                   nodes1 = RemoveInvalidNodesFromResultSet(nodes1, _dc.RootNode);
                }
                return nodes1;
            }

            JavaAssert.Assert(axis != null);

            ResultSequence nodes = axis.Iterate(cn, _dc);
            // get all nodes in the axis, and principal node
            Pair arg = new Pair(axis.Principal_node_kind().String_type(), nodes);

            // do the name test
            _param = arg;
            ResultSequence rs = (ResultSequence) e.Node_test().Accept(this);
            if (_dc.RootNode != null) {
               rs = RemoveInvalidNodesFromResultSet(rs, _dc.RootNode);
            }
            return rs;
        }

        /*
        * Remove invalid nodes from result set (for e.g if any of result nodes are outside of input XDM tree).
        * Return a ResultSequence after removing invalid nodes.
        */
        private ResultSequence RemoveInvalidNodesFromResultSet(ResultSequence resultNodes, Node rootNode)
        {

            ResultSequence validResultNodes = ResultSequenceFactory.Create_new();

            for (Iterator iter = resultNodes.Iterator(); iter.HasNext();) {
                AnyType resultNode = (AnyType)iter.Next();
                Node resultNodeVal = null;
                if (resultNode is DocType) {
                    resultNodeVal = ((DocType)resultNode).Node_value();
                }
                else if (resultNode is ElementType) {
                    resultNodeVal = ((ElementType)resultNode).Node_value();
                }
                if (!(resultNodeVal != null && (rootNode.CompareDocumentPosition(resultNodeVal) == (NodeConstants.DOCUMENT_POSITION_CONTAINS | NodeConstants.DOCUMENT_POSITION_PRECEDING)))) {
                    validResultNodes.Add(resultNode);
                }
            }

            return validResultNodes;
        }

        // removeInvalidNodesFromResultSet
        
        // XXX this routine sux
        private bool Name_test(NodeType node, QName name, string type)
        {
            // make sure principal node kind is the same
            if (node == null) {
                return false;
            }
            if (!type.Equals(node.String_type(), StringComparison.Ordinal)) {
                return false;
            }

            string test_prefix = name.Prefix();

            // if unprefixed and principal node kind is element, set default
            // element namespace
            if (test_prefix == null && type.Equals("element", StringComparison.Ordinal)) {
                // XXX make a new copy
                name = new QName(null, name.Local());
                name.Set_namespace(_dc.Default_namespace());

                // if we actually have a namespace, pretend we do =D
                if (name.Namespace() != null)
                    test_prefix = "";
            }

            QName node_name = node.Node_name();

            JavaAssert.Assert(node_name != null);

            // make sure namespace matches
            string node_namespace = node_name.Namespace();

            string test_namespace = null;
            if (name.Expanded())
                test_namespace = name.Namespace();

            // name test has no prefix
            if (test_prefix == null) {
                // ok no namespace... match
                if (node_namespace == null) {
                } else {
                    return false;
                }
            }
            // name test has a prefix and is not wildcard
            // XXX AT THIS POINT ALL PREFIXES NEED TO BE RESOLVED!
            else if (!test_namespace.Equals("*", StringComparison.Ordinal)) {
                // the node doesn't have a namespace... no match
                if (node_namespace == null) {
                    return false;
                }
                // check namespaces
                else {
                    if (node_namespace.Equals(test_namespace, StringComparison.Ordinal)) {
                        // namespace matches
                    } else {
                        return false;
                    }
                }
            }

            // make sure local part matches
            // check for wildcard in localpart
            if (name.Local().Equals("*", StringComparison.Ordinal))
                return true;

            // check if local part matches
            if (!name.Local().Equals(node_name.Local(), StringComparison.Ordinal)) {
                return false;
            }

            return true;
        }

        /// <summary>visit a name test expression</summary>
        /// <param name="e">is thename test.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(NameTest e)
        {
            QName name = e.Name();

            // get the arguments
            Pair arg = (Pair) _param;
            string type = (string) arg._one;
            ResultSequence rs = (ResultSequence) arg._two;

            for (Iterator i = rs.Iterator(); i.HasNext();) {
                NodeType nt = (NodeType) i.Next();

                // check if node passes name test
                if (!Name_test(nt, name, type))
                    i.Remove();

            }

            return rs;
        }

        /// <summary>visit variable reference</summary>
        /// <param name="e">is the variable reference.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(VarRef e)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            object var = _dc.Get_variable(e.Name());

            JavaAssert.Assert(var != null);

            if (var is AnyType) {
               rs.Add((AnyType) var);
            }
            else if (var is ResultSequence) {
               rs.Concat((ResultSequence) var);
            }

            return rs;
        }

        /// <summary>visit string literal.</summary>
        /// <param name="e">is the string literal.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(StringLiteral e)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            rs.Add(e.Value());
            return rs;
        }

        /// <summary>visit integer literal.</summary>
        /// <param name="e">is the integer literal.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(IntegerLiteral e)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            rs.Add(e.Value());
            return rs;
        }

        /// <summary>visit double literal.</summary>
        /// <param name="e">is the double literal.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(DoubleLiteral e)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            rs.Add(e.Value());
            return rs;
        }

        /// <summary>visit decimal literal.</summary>
        /// <param name="e">is the decimal literal.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(DecimalLiteral e)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            rs.Add(e.Value());
            return rs;
        }

        /// <summary>visit parent expression.</summary>
        /// <param name="e">is the parent expression.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(ParExpr e)
        {
            return Do_expr(e.Iterator());
        }

        /// <summary>visit context item expression.</summary>
        /// <param name="e">is the context item expression.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(CntxItemExpr e)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            AnyType contextItem = _dc.Context_item();
            if (contextItem == null) {
                Report_error(DynamicError.ContextUndefined());
            }
            rs.Add(contextItem);
            return rs;
        }

        /// <summary>visit function call.</summary>
        /// <param name="e">is the function call.</param>
        /// <returns>a new function or null</returns>
        public virtual object Visit(FunctionCall e)
        {
            ArrayList args = new ArrayList();

            for (Iterator i = e.Iterator(); i.HasNext();) {
                Expr arg = (Expr) i.Next();
                // each argument will produce a result sequence
                args.Add(arg.Accept(this));
            }

            try {
                ResultSequence rs = _dc.Evaluate_function(e.Name(), args);
                return rs;
            } catch (DynamicError err) {
                Report_error(err);
                return null; // unreach
            }
        }

        /// <summary>visit single type.</summary>
        /// <param name="e">is the single type.</param>
        /// <returns>null</returns>
        public virtual object Visit(SingleType e)
        {
            return null;
        }

        /// <summary>visit sequence type.</summary>
        /// <param name="e">is the sequence type.</param>
        /// <returns>null</returns>
        public virtual object Visit(SequenceType e)
        {
            ItemType it = e.Item_type();

            if (it != null)
                it.Accept(this);

            return null;
        }

        /// <summary>visit item type.</summary>
        /// <param name="e">is the item type.</param>
        /// <returns>null</returns>
        public virtual object Visit(ItemType e)
        {

            switch (e.Type()) {
            case ItemType.ITEM:
                break;
            case ItemType.QNAME:

                // try {
                if (!_dc.Type_defined(e.Qname()) && !_dc.Function_exists(e.Qname(), 1))
                    Report_error(new StaticTypeNameError("Type not defined: " + e.Qname().String()));

                ResultSequence arg = (ResultSequence) ((Pair) _param)._two;
                Item_test(arg, e.Qname());
                break;

            case ItemType.KINDTEST:
                e.Kind_test().Accept(this);
                break;
            }

            return null;
        }

        private ResultSequence Item_test(ResultSequence rs, QName qname)
        {
            for (Iterator i = rs.Iterator(); i.HasNext();) {
                AnyType item = (AnyType) i.Next();

                if (item is NodeType) {
                    /*NodeType node = ((NodeType)item);
                    if (node.node_value() instanceof ItemPSVI) {
                        if (_dc.derives_from(node , qname)) continue;
                    } */
                    i.Remove();
                    continue;
                    // fall through => non-match
                } else {
                    // atomic of some sort
                    if (qname.Equals(ANY_ATOMIC_TYPE)) continue; // match !

                    AnyAtomicType aat = _dc.Make_atomic(qname);
                    if (aat.GetType().IsInstance(item)) continue;

                    // fall through => non-match
                }
                i.Remove();
            }
            return rs;
        }

        private ResultSequence Kind_test(ResultSequence rs, Type kind)
        {
            for (Iterator i = rs.Iterator(); i.HasNext();) {
                if (!kind.IsInstance(i.Next()))
                    i.Remove();
            }
            return rs;
        }

        /// <summary>visit any kind test.</summary>
        /// <param name="e">is the any kind test.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(AnyKindTest e)
        {
            ResultSequence arg = (ResultSequence) ((Pair) _param)._two;

            return Kind_test(arg, typeof(NodeType));
        }

        /// <summary>visit document test.</summary>
        /// <param name="e">is the document test.</param>
        /// <returns>result sequence</returns>
        public virtual object Visit(DocumentTest e)
        {
            ResultSequence arg = (ResultSequence) ((Pair) _param)._two;
            int type = e.Type();

            // filter doc nodes
            ResultSequence rs = Kind_test(arg, typeof(DocType));

            if (type == DocumentTest.NONE)
                return rs;

            // for all docs, find the ones with exactly one element, and do
            // the element test
            for (Iterator i = rs.Iterator(); i.HasNext();) {
                DocType doc = (DocType) i.Next();
                int elem_count = 0;
                ElementType elem = null;

                // make sure doc has only 1 element
                NodeList children = doc.Node_value().ChildNodes;
                for (int j = 0; j < children.Length; j++) {
                    Node child = children.Item(j);

                    // bingo
                    if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                        elem_count++;

                        if (elem_count > 1)
                            break;

                        elem = new ElementType((Element) child);
                    }
                }

                // this doc is no good... send him to hell
                if (elem_count != 1) {
                    i.Remove();
                    continue;
                }

                JavaAssert.Assert(elem != null);

                // setup parameter for element test
                ResultSequence res = ResultSequenceFactory.Create_new();
                res.Add(elem);
                _param = new Pair("element", res);

                // do name test
                res = null;
                if (type == DocumentTest.ELEMENT)
                    res = (ResultSequence) e.Elem_test().Accept(this);
                else if (type == DocumentTest.SCHEMA_ELEMENT)
                    res = (ResultSequence) e.Schema_elem_test().Accept(this);
                else
                    JavaAssert.Assert(false);

                // check if element survived nametest
                if (res.Size() != 1)
                    i.Remove();
            }

            return rs;
        }

        /// <summary>visit text test.</summary>
        /// <param name="e">is the text test.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(TextTest e)
        {
            ResultSequence arg = (ResultSequence) ((Pair) _param)._two;

            return Kind_test(arg, typeof(TextType));
        }

        /// <summary>visit comment test.</summary>
        /// <param name="e">is the text test.</param>
        /// <returns>a new function</returns>
        public virtual object Visit(CommentTest e)
        {
            ResultSequence arg = (ResultSequence) ((Pair) _param)._two;

            return Kind_test(arg, typeof(CommentType));
        }

        /// <summary>visit PI test.</summary>
        /// <param name="e">is the PI test.</param>
        /// <returns>a argument</returns>
        public virtual object Visit(PITest e)
        {
            ResultSequence arg = (ResultSequence) ((Pair) _param)._two;

            string pit_arg = e.Arg();

            // match any pi
            if (pit_arg == null)
                return Kind_test(arg, typeof(PIType));

            for (Iterator i = arg.Iterator(); i.HasNext();) {
                AnyType item = (AnyType) i.Next();

                // match PI
                if (item is PIType) {
                    PIType pi = (PIType) item;

                    // match target
                    if (!pit_arg.Equals(pi.Value().Target, StringComparison.Ordinal))
                        i.Remove();
                } else
                    i.Remove();
            }

            return arg;
        }

        /// <summary>visit attribute test.</summary>
        /// <param name="e">is the attribute test.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(AttributeTest e)
        {
            // filter out all attrs
            ResultSequence rs = Kind_test((ResultSequence) ((Pair) _param)._two,
                    typeof(AttrType));

            // match the name if it's not a wild card
            QName name = e.Name();
            if (name != null && !e.Wild()) {
                for (Iterator i = rs.Iterator(); i.HasNext();) {
                    if (!Name_test((NodeType) i.Next(), name, "attribute"))

                        i.Remove();
                }
            }

            // match the type
            QName type = e.Type();
            if (type != null) {
                for (Iterator i = rs.Iterator(); i.HasNext();) {
                    NodeType node = (NodeType) i.Next();

                    // check if element derives from
                    if (!_dc.Derives_from(node, type))
                        i.Remove();
                }
            }

            return rs;
        }

        /// <summary>visit schema attribute test.</summary>
        /// <param name="e">is the schema attribute test.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(SchemaAttrTest e)
        {
            // filter out all attrs
            ResultSequence rs = Kind_test((ResultSequence) ((Pair) _param)._two,
                    typeof(AttrType));

            // match the name
            QName name = e.Arg();
            for (Iterator i = rs.Iterator(); i.HasNext();) {
                if (!Name_test((NodeType) i.Next(), name, "attribute"))

                    i.Remove();
            }

            // check the type
            XSTypeDefinition et = _dc.Attribute_type_definition(name);
            for (Iterator i = rs.Iterator(); i.HasNext();) {
                NodeType node = (NodeType) i.Next();

                if (!_dc.Derives_from(node, et))
                    i.Remove();

            }

            return rs;
        }

        /// <summary>visit element test.</summary>
        /// <param name="e">is the element test.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(ElementTest e)
        {

            // filter out all elements
            ResultSequence rs = Kind_test((ResultSequence) ((Pair) _param)._two,
                    typeof(ElementType));

            // match the name if it's not a wild card
            QName name = e.Name();
            if (name != null && !e.Wild()) {
                for (Iterator i = rs.Iterator(); i.HasNext();) {
                    if (!Name_test((ElementType) i.Next(), name, "element"))

                        i.Remove();
                }
            }

            // match the type
            QName type = e.Type();
            if (type != null) {
                for (Iterator i = rs.Iterator(); i.HasNext();) {
                    NodeType node = (NodeType) i.Next();

                    // check if element derives from
                    if (_dc.Derives_from(node, type)) {
                        // nilled may be true or false
                        if (e.Qmark()) {
                        }
                        // nilled has to be false
                        else {
                            XSBoolean nilled = (XSBoolean) node.Nilled().First();
                            if (nilled.Value())
                                i.Remove();
                        }

                    } else
                        i.Remove();
                }
            }

            return rs;
        }

        /// <summary>visit schema element test.</summary>
        /// <param name="e">is the schema element test.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(SchemaElemTest e)
        {
            // filter out all elements
            ResultSequence rs = Kind_test((ResultSequence) ((Pair) _param)._two,
                    typeof(ElementType));

            // match the name
            // XXX substitution groups
            QName name = e.Name();
            for (Iterator i = rs.Iterator(); i.HasNext();) {
                if (!Name_test((ElementType) i.Next(), name, "element"))

                    i.Remove();
            }

            // check the type
            XSTypeDefinition et = _dc.Element_type_definition(name);
            for (Iterator i = rs.Iterator(); i.HasNext();) {
                NodeType node = (NodeType) i.Next();

                if (!_dc.Derives_from(node, et)) {
                    i.Remove();
                    continue;
                }

                XSBoolean nilled = (XSBoolean) node.Nilled().First();
                // XXX or, in schema it is nillable
                if (nilled.Value())
                    i.Remove();
            }

            return rs;
        }

        private bool Predicate_truth(ResultSequence rs)
        {
            // rule 1 of spec... if numeric type:
            // if num eq position then true else false
            if (rs.Size() == 1) {
                AnyType at = rs.Get(0);

                if (at is NumericType) {
                    try {
                        _g_xsint.Set_int(new BigInteger(_dc.Context_position()));
                        return FsEq.Fs_eq_fast(at, _g_xsint, _dc);
                    } catch (DynamicError err) {
                        Report_error(err);

                        // unreach
                        JavaAssert.Assert(false);
                        return false;
                    }
                }
            }

            // rule 2
            XSBoolean ret = Effective_boolean_value(rs);

            return ret.Value();
        }

        // do the predicate for all items in focus
        private ResultSequence Do_predicate(ICollection exprs)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            Focus focus = _dc.Focus();
            int original_cp = focus.Position();

            // optimization
            // check if predicate is single numeric constant
            if (exprs.Count == 1) {
                Expr expr = (Expr) exprs.ToIterator().Next();

                if (expr is XPathExpr) {
                    XPathExpr xpe = (XPathExpr) expr;
                    if (xpe.Next() == null && xpe.Slashes() == 0
                            && xpe.Expr() is FilterExpr) {
                        FilterExpr fex = (FilterExpr) xpe.Expr();
                        if (fex.Primary() is IntegerLiteral) {
                            int pos = (((IntegerLiteral) fex.Primary()).Value()
                                    .Int_value()).IntValue();

                            if (pos <= focus.Last() && pos > 0) {
                                if (fIsReverseStep == true) {
                                    pos = focus.Last() - pos + 1;
                                    fIsReverseStep = false; // reset
                                }
                                focus.Set_position(pos);
                                rs.Add(focus.Context_item());
                            }
                            focus.Set_position(original_cp);
                            return rs;
                        }
                    }
                }
            }

            // go through all elements
            while (true) {
                // do the predicate
                // XXX saxon doesn't allow for predicates to have
                // commas... but XPath 2.0 spec seems to do
                ResultSequence res = Do_expr(exprs.ToIterator());

                // if predicate is true, the context item is definitely
                // in the sequence
                if (Predicate_truth(res))
                    rs.Add(_dc.Context_item());

                res.Release();
                if (!focus.Advance_cp())
                    break;

            }

            // restore
            focus.Set_position(original_cp);

            return rs;
        }

        /// <summary>visit axis step.</summary>
        /// <param name="e">is the axis step.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(AxisStep e)
        {
            ResultSequence rs = (ResultSequence) e.Step().Accept(this);

            if (e.Predicate_count() == 0)
                return rs;

            // I take it predicates are logical ANDS...
            Focus original_focus = _dc.Focus();

            // go through all predicates
            for (Iterator i = e.Iterator(); i.HasNext();) {
                // empty results... get out of here ? XXX
                if (rs.Size() == 0)
                    break;

                _dc.Set_focus(new Focus(rs));
                rs = Do_predicate((ICollection) i.Next());

            }

            // restore focus [context switching ;D ]
            _dc.Set_focus(original_focus);
            return rs;
        }

        // XXX unify with top ?
        /// <summary>visit filter expression</summary>
        /// <param name="e">is the filter expression.</param>
        /// <returns>a result sequence</returns>
        public virtual object Visit(FilterExpr e)
        {
            ResultSequence rs = (ResultSequence) e.Primary().Accept(this);

            // if no predicates are present, then the result is the same as
            // the primary expression
            if (e.Predicate_count() == 0)
                return rs;

            Focus original_focus = _dc.Focus();

            // go through all predicates
            for (Iterator i = e.Iterator(); i.HasNext();) {
                if (rs.Size() == 0)
                    break;

                _dc.Set_focus(new Focus(rs));
                rs = Do_predicate((ICollection) i.Next());

            }

            // restore focus [context switching ;D ]
            _dc.Set_focus(original_focus);
            return rs;
        }
    }
}
