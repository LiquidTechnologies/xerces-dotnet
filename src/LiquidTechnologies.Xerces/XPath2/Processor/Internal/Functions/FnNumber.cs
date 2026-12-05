/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Jesper Steen Moeller - bug 262765 - fixes float handling for fn:number 
 *     Mukul Gandhi - bug 298519 - improvements to fn:number implementation,
 *                                 catering to node arguments. 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnNumber.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the value indicated by $arg or, if $arg is not specified, the context
    /// item after atomization, converted to an xs:double. If $arg or the context
    /// item cannot be converted to an xs:double, the xs:double value NaN is
    /// returned. If the context item is undefined an error is raised:
    /// [err:FONC0001].
    /// </summary>
    public class FnNumber : Function
    {
        /// <summary>Constructor for FnNumber.</summary>
        public FnNumber() : base(new QName("number"), 0, 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {

            JavaAssert.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            ResultSequence argument = null;
            if (args.JavaIsEmpty()) {
                argument = GetResultSetForArityZero(Dynamic_context());
            } else {
                argument = (ResultSequence) args.ToIterator().Next();
            }

            ResultSequence rs = ResultSequenceFactory.Create_new();
            rs.Add(Fn_number(argument, Dynamic_context()));
            return rs;
        }

        /// <summary>Number operation.</summary>
        /// <param name="arg">Result from the expressions evaluation.</param>
        /// <param name="dc">Result of dynamic context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:number operation.</returns>
        public static XSDouble Fn_number(ResultSequence arg, DynamicContext dc)
        {

            if (arg.Size() > 1) {
                throw new DynamicError(TypeError.Invalid_type("bad argument passed to fn:number()"));
            } else if (arg.Size() == 1) {
                AnyType at = arg.First();

                /*
                if (!(at instanceof AnyAtomicType))
                    DynamicError.throw_type_error();
                */

                if (at is AnyAtomicType) {
                  if ((at is XSDouble)) {
                     return (XSDouble)at;
                  } else if ((at is XSFloat)) {
                      float value = ((XSFloat)at).Float_value();
                      if (float.IsNaN(value)) {
                          return new XSDouble(double.NaN);
                      } else if (value == float.NegativeInfinity) {
                          return new XSDouble(double.NegativeInfinity);
                      } else if (value == float.PositiveInfinity) {
                          return new XSDouble(double.PositiveInfinity);
                      } else {
                          return new XSDouble((double)value);
                      }
                  } else {
                     XSDouble d = XSDouble.Parse_double(at.String_value());
                     return d != null ? d : new XSDouble(double.NaN);
                  }
                }
                else if (at is NodeType) {
                    XSDouble d = XSDouble.Parse_double((FnData.Atomize(at)).String_value());
                    return d != null ? d : new XSDouble(double.NaN);
                }
            } else {
                return new XSDouble(double.NaN);
            }

            // unreach
            return null;
        }
    }
}
