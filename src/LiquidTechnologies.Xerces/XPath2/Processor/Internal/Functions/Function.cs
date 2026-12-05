/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 273719 - String Length does not work with Element arg.
 *     Mukul Gandhi - bug 273795 - improvements to function, substring (implemented
 *                                 numeric type promotion). 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Jesper Steen Moeller - bug 281159 - implement xs:anyUri -> xs:string promotion
 *     Jesper Steen Moller  - bug 281938 - undefined context should raise error
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/Function.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Processor.Internal.Utils;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Support for functions.</summary>
    public abstract class Function
    {
        protected internal QName _name;

        /// <summary>if negative, need to have "at least"</summary>
        protected internal int _min_arity;

        /// <summary>If "at least", this speci, unlimited if -1</summary>
        protected internal int _max_arity;

        protected internal FunctionLibrary _fl;

        /// <summary>Constructor for Function.</summary>
        /// <param name="name">QName.</param>
        /// <param name="arity">the arity of a specific function.</param>
        public Function(QName name, int arity)
        {
            _name = name;
            if (arity < 0) {
                throw new Exception("We want to avoid this!");
            }
            _min_arity = arity;
            _max_arity = arity;
            _fl = null;
        }

        /// <summary>Constructor for Function.</summary>
        /// <param name="name">QName.</param>
        /// <param name="arity">the arity of a specific function.</param>
        public Function(QName name, int min_arity, int max_arity)
        {
            _name = name;
            if (min_arity < 0 || max_arity < 0 || max_arity < min_arity) {
                throw new Exception("We want to avoid this!");
            }
            _min_arity = min_arity;
            _max_arity = max_arity;
            _fl = null;
        }

        /// <summary>Support for QName interface.</summary>
        /// <returns>Result of QName operation.</returns>
        public virtual QName Name()
        {
            return _name;
        }

        /// <summary>Minimal number of allowed arguments.</summary>
        /// <returns>The smallest number of erguments possible</returns>
        public virtual int Min_arity()
        {
            return _min_arity;
        }

        /// <summary>Maximum number of allowed arguments.</summary>
        /// <returns>The highest number of erguments possible</returns>
        public virtual int Max_arity()
        {
            return _max_arity;
        }

        /// <summary>Checks if this function has an to the</summary>
        /// <param name="actual_arity"></param>
        /// <returns></returns>
        public virtual bool Matches_arity(int actual_arity)
        {
            if (actual_arity < Min_arity()) return false;
            if (actual_arity > Max_arity()) return false;
            return true;
        }

        /// <summary>Default constructor for signature.</summary>
        /// <returns>Signature.</returns>
        public virtual string Signature()
        {
            return Signature(this);
        }

        /// <summary>Obtain the function name and arity from signature.</summary>
        /// <param name="f">current function.</param>
        /// <returns>Signature.</returns>
        public static string Signature(Function f)
        {
            return Signature(f.Name(), f.Is_vararg() ? -1 : f.Min_arity());
        }

        /// <summary>Apply the name and arity to signature.</summary>
        /// <param name="name">QName.</param>
        /// <param name="arity">arity of the function.</param>
        /// <returns>Signature.</returns>
        public static string Signature(QName name, int arity)
        {
            string n = name.Expanded_name();
            if (n == null)
                return null;

            n += "_";

            if (arity < 0)
                n += "x";
            else
                n += arity;

            return n;
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public abstract ResultSequence Evaluate(ICollection args);

        // convert argument according to section 3.1.5 of xpath 2.0 spec
        /// <summary>Convert the input argument according to section 3.1.5 of specification.</summary>
        /// <param name="arg">input argument.</param>
        /// <param name="expected">Expected Sequence type.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Converted argument.</returns>
        public static ResultSequence Convert_argument(ResultSequence arg, SeqType expected)
        {
            ResultSequence result = arg;

            // XXX: Should use type_class instead and use item.getClass().isAssignableTo(expected.type_class())
            AnyType expected_type = expected.Type();

            // expected is atomic
            if (expected_type is AnyAtomicType) {
                AnyAtomicType expected_aat = (AnyAtomicType) expected_type;

                // atomize
                ResultSequence rs = FnData.Atomize(arg);

                // cast untyped to expected type
                result = ResultSequenceFactory.Create_new();
                for (Iterator i = rs.Iterator(); i.HasNext();) {
                    AnyType item = (AnyType) i.Next();

                    if (item is XSUntypedAtomic) {
                        // create a new item of the expected
                        // type initialized with from the string
                        // value of the item
                        ResultSequence converted = null;
                        if (expected_aat is XSString) {
                           XSString strType = new XSString(item.String_value());
                           converted = ResultSequenceFactory.Create_new(strType);
                        }
                        else {
                           converted = ResultSequenceFactory.Create_new(item);
                        }

                        result.Concat(converted);
                    }
                    // xs:anyURI promotion to xs:string
                    else if (item is XSAnyURI && expected_aat is XSString) {
                        result.Add(new XSString(item.String_value()));
                    }
                    // numeric type promotion
                    else if (item is NumericType) {
                        if (expected_aat is XSDouble) {
                          XSDouble doubleType = new XSDouble(item.String_value());
                          result.Add(doubleType);
                        }
                        else {
                          result.Add(item);
                        }
                    } else {
                        result.Add(item);
                    }
                }
            }

            // do sequence type matching on converted arguments
            return expected.Match(result);
        }

        // convert arguments
        // returns collection of arguments
        /// <summary>Convert arguments.</summary>
        /// <param name="args">input arguments.</param>
        /// <param name="expected">expected arguments.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Converted arguments.</returns>
        public static ICollection Convert_arguments(ICollection args, ICollection expected)
        {
            ICollection result = new ArrayList();

            JavaAssert.Assert(args.Count <= expected.Count);

            Iterator argi = args.ToIterator();
            Iterator expi = expected.ToIterator();

            // convert all arguments
            while (argi.HasNext()) {
                result.Add(Convert_argument((ResultSequence) argi.Next(),
                        (SeqType) expi.Next()));
            }

            return result;
        }

        protected internal static ResultSequence GetResultSetForArityZero(DynamicContext d_context)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            AnyType contextItem = d_context.Context_item();
            if (contextItem != null) {
              // if context item is defined, then that is the default argument
              // to fn:string function
              rs.Add(new XSString(contextItem.String_value()));
            } else {
                throw DynamicError.ContextUndefined();
            }
            return rs;
        }

        /// <summary>Set the function library variable.</summary>
        /// <param name="fl">Function Library.</param>
        public virtual void Set_function_library(FunctionLibrary fl)
        {
            _fl = fl;
        }

        protected internal virtual StaticContext Static_context()
        {
            if (_fl == null)
                return null;

            return _fl.Static_context();
        }

        protected internal virtual DynamicContext Dynamic_context()
        {
            if (_fl == null)
                return null;

            return _fl.Dynamic_context();
        }

        public virtual bool Is_vararg()
        {
            return _min_arity != _max_arity;
        }

        /*
        * Support for F&O "Aggregate Functions".
        *
        * An input item in the sequence is converted according to following rules:
        * 1) Values of type xs:untypedAtomic are cast to xs:double
        * 2) Numeric values are converted to their least common type reachable by a combination of type promotion and subtype substitution
        * 3) Values of type xs:anyURI are cast to xs:string
        *
        * Eg: see XPath 2.0 F&O spec, sections "15.4.3 fn:max & 15.4.4 fn:min"
        */
        protected internal static AnyAtomicType ConvertInputItem(TypePromoter tp, AnyType seqItem)
        {

            AnyAtomicType convertedItem = null;

            if (seqItem is ElementType || seqItem is AttrType) {
               seqItem = FnData.Atomize(seqItem);
            }

            if (seqItem is NumericType) {
                convertedItem = tp.Promote(seqItem);
            }
            else if (seqItem is XSUntypedAtomic) {
                convertedItem = new XSDouble(seqItem.String_value());
            }
            else if (seqItem is XSAnyURI) {
                convertedItem = new XSString(seqItem.String_value());
            }
            else if (seqItem is AnyAtomicType){
               convertedItem = (AnyAtomicType)seqItem;
            }

            return convertedItem;
        }

        // convertInputItem
    }
}
