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
 *     Jesper Steen Moller  - Bug 286062 - Add type promotion for numeric operators  
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FsPlus.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Class for Plus function.</summary>
    public class FsPlus : Function
    {
        /// <summary>Constructor for FsPlus.</summary>
        public FsPlus() : base(new QName("plus"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            JavaAssert.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            return Fs_plus(args);
        }

        /// <summary>Convert and promote arguments for operation.</summary>
        /// <param name="args">input arguments.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of conversion.</returns>
        private static ICollection Convert_args(ICollection args)
        {
            ICollection result = new ArrayList();

            // Keep track of numeric types for promotion
            bool has_float = false;
            bool has_double = false;

            // atomize arguments
            for (Iterator i = args.ToIterator(); i.HasNext();) {
                ResultSequence rs = FnData.Atomize((ResultSequence) i.Next());

                if (rs.Empty())
                    return new ArrayList();

                if (rs.Size() > 1)
                    throw new DynamicError(TypeError.Invalid_type(null));

                AnyType arg = rs.First();

                if (arg is XSUntypedAtomic) {
                    arg = new XSDouble(arg.String_value());
                }

                rs = ResultSequenceFactory.Create_new();
                rs.Add(arg);
                if (arg is XSDouble) has_double = true;
                if (arg is XSFloat) has_float = true;
                result.Add(rs);
            }

            if (has_double) has_float = false;

            if (has_double || has_float) {
                // promote arguments
                for (Iterator i = result.ToIterator(); i.HasNext();) {
                    ResultSequence rs = (ResultSequence) i.Next();

                    AnyType arg = rs.First();

                    if (has_double && (arg is XSFloat)) {
                        arg = new XSDouble(((XSFloat)arg).Float_value());
                    } else if (has_double && (arg is XSDecimal)) {
                        arg = new XSDouble(((XSDecimal)arg).Value.DoubleValue());
                    } else if (has_float && (arg is XSDecimal)) {
                        arg = new XSFloat(((XSDecimal)arg).Value.FloatValue());
                    }

                    if (rs.First() != arg) {
                        // Replace arg
                        rs.Clear();
                        rs.Add(arg);
                    }
                }

            }

            return result;
        }

        /// <summary>General operation on the arguments.</summary>
        /// <param name="args">input arguments.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the operation.</returns>
        public static ResultSequence Fs_plus(ICollection args)
        {
            return Do_math_op(args, typeof(MathPlus), "plus");
        }

        /// <summary>Unary operation on the arguments.</summary>
        /// <param name="args">input arguments.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the operation.</returns>
        public static ResultSequence Fs_plus_unary(ICollection args)
        {

            // make sure we got only one arg
            if (args.Count != 1)
                DynamicError.Throw_type_error();
            ResultSequence arg = (ResultSequence) args.ToIterator().Next();

            // make sure we got only one numeric atom
            if (arg.Size() != 1)
                DynamicError.Throw_type_error();
            AnyType at = arg.First();
            if (!(at is NumericType))
                DynamicError.Throw_type_error();

            // no-op
            return arg;
        }

        // voodoo
        /// <summary>Mathematical operation on the arguments.</summary>
        /// <param name="args">input arguments.</param>
        /// <param name="type">type of arguments.</param>
        /// <param name="mname">Method name for template simulation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of operation.</returns>
        public static ResultSequence Do_math_op(ICollection args, Type type, string mname)
        {

            // sanity check args + convert em
            if (args.Count != 2)
                DynamicError.Throw_type_error();

            ICollection cargs = Convert_args(args);

            ResultSequence result = ResultSequenceFactory.Create_new();

            if (cargs.Count == 0)
                return result;

            // make sure arugments are good [at least the first one]
            Iterator argi = cargs.ToIterator();
            AnyType arg = ((ResultSequence) argi.Next()).First();
            ResultSequence arg2 = (ResultSequence) argi.Next();

            if (!(type.IsInstance(arg)))
                DynamicError.Throw_type_error();

            // here is da ownage
            try {
                Type[] margsdef= { typeof(ResultSequence) };
                System.Reflection.MethodInfo method = null;

                method = type.GetJavaMethod(mname, margsdef);

                object[] margs= { arg2 };
                return (ResultSequence) method.Invoke(arg, margs);

            } catch (MissingMethodException err) {
                Console.Out.WriteLine("NoSuchMethodException: " + err.Message);
                JavaAssert.Assert(false);
            } catch (MemberAccessException err) {
                Console.Out.WriteLine("IllegalAccessException: " + err.Message);
                JavaAssert.Assert(false);
            } catch (System.Reflection.TargetInvocationException err) {
                Exception ex = err.GetTargetException();

                if (ex is DynamicError) {
                    throw (DynamicError) ex;
                }
            }
            return null; // unreach!
        }
    }
}
