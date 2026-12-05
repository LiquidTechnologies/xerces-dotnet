/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 276134 - improvements to schema aware primitive type support
 *                                 for attribute/element nodes 
 *     David Carver - bug 262765 - fixed comparison on sequence range values.
 *     Jesper S Moller - bug 283214 - fix eq for untyped atomic values
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *     Jesper Steen Moeller - bug 280555 - Add pluggable collation support
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FsEq.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Class for the Equality function.</summary>
    public class FsEq : Function
    {
        /// <summary>Constructor for FsEq.</summary>
        public FsEq() : base(new QName("eq"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            JavaAssert.Assert(args.Count >= Min_arity() && args.Count <= Max_arity());

            return Fs_eq_value(args, Dynamic_context());
        }

        /// <summary>Converts arguments to values.</summary>
        /// <param name="args">Result from expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of conversion.</returns>
        private static ICollection Value_convert_args(ICollection args)
        {
            ICollection result = new ArrayList(args.Count);

            // atomize arguments
            for (Iterator i = args.ToIterator(); i.HasNext();) {
                ResultSequence rs = (ResultSequence) i.Next();

                //FnData.fast_atomize(rs);
                rs = FnData.Atomize(rs);

                if (rs.Empty())
                    return new ArrayList();

                if (rs.Size() > 1)
                    throw new DynamicError(TypeError.Invalid_type(null));

                AnyType arg = rs.First();

                if (arg is XSUntypedAtomic)
                    arg = new XSString(arg.String_value());

                rs = ResultSequenceFactory.Create_new();
                rs.Add(arg);
                result.Add(rs);
            }

            return result;
        }

        /// <summary>Conversion operation for the values of the arguments.</summary>
        /// <param name="args">Result from convert value operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of conversion.</returns>
        public static ResultSequence Fs_eq_value(ICollection args, DynamicContext dynamicContext)
        {
            return Do_cmp_value_op(args, typeof(CmpEq), "eq", dynamicContext);
        }

        /// <summary>A fast Equality operation, no conversion for the inputs performed.</summary>
        /// <param name="one">input1 of any type.</param>
        /// <param name="two">input2 of any type.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of Equality operation.</returns>
        public static bool Fs_eq_fast(AnyType one, AnyType two, DynamicContext dynamicContext)
        {

            one = FnData.Atomize(one);
            two = FnData.Atomize(two);

            if (one is XSUntypedAtomic)
                one = new XSString(one.String_value());

            if (two is XSUntypedAtomic)
                two = new XSString(two.String_value());

            if (!(one is CmpEq))
                DynamicError.Throw_type_error();

            CmpEq cmpone = (CmpEq) one;

            return cmpone.Eq(two, dynamicContext);
        }

        /// <summary>Making sure that the types are the same before comparing the inputs.</summary>
        /// <param name="a">input1 of any type.</param>
        /// <param name="b">input2 of any type.</param>
        /// <param name="dc">Dynamic Context</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of Equality operation.</returns>
        private static bool Do_general_pair(AnyType a, AnyType b, System.Reflection.MethodInfo comparator, DynamicContext dc)
        {

            // section 3.5.2

            // rule a
            // if one is untyped and other is numeric, cast untyped to
            // double
            if ((a is XSUntypedAtomic && b is NumericType)
                    || (b is XSUntypedAtomic && a is NumericType)) {
                if (a is XSUntypedAtomic)
                    a = new XSDouble(a.String_value());
                else
                    b = new XSDouble(b.String_value());

            }

            // rule b
            // if one is untyped and other is string or untyped, then cast
            // untyped to string
            else if ((a is XSUntypedAtomic
                    && (b is XSString || b is XSUntypedAtomic) || (b is XSUntypedAtomic && (a is XSString || a is XSUntypedAtomic)))) {

                if (a is XSUntypedAtomic)
                    a = new XSString(a.String_value());
                if (b is XSUntypedAtomic)
                    b = new XSString(b.String_value());
            }

            // rule c
            // if one is untyped and other is not string,untyped,numeric
            // cast untyped to dynamic type of other

            // XXX?
            else if (a is XSUntypedAtomic) {
                ResultSequence converted = ResultSequenceFactory.Create_new(a);
                JavaAssert.Assert(converted.Size() == 1);
                a = converted.First();
            } else if (b is XSUntypedAtomic) {
                ResultSequence converted = ResultSequenceFactory.Create_new(b);
                JavaAssert.Assert(converted.Size() == 1);
                b = converted.First();
            }

            // rule d
            // if value comparison is true, return true.

            ResultSequence one = ResultSequenceFactory.Create_new(a);
            ResultSequence two = ResultSequenceFactory.Create_new(b);

            ICollection args = new ArrayList();
            args.Add(one);
            args.Add(two);

            object[] margs= { args, dc };

            ResultSequence result = null;
            try {
                result = (ResultSequence) comparator.Invoke(null, margs);
            } catch (MemberAccessException) {
                JavaAssert.Assert(false);
            } catch (System.Reflection.TargetInvocationException err) {
                Exception ex = err.GetTargetException();

                if (ex is DynamicError)
                    throw (DynamicError) ex;

            }

            if (((XSBoolean) result.First()).Value())
                return true;

            return false;
        }

        /// <summary>A general equality function.</summary>
        /// <param name="args">input arguments.</param>
        /// <param name="dc">Dynamic context</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of general equality operation.</returns>
        public static ResultSequence Fs_eq_general(ICollection args, DynamicContext dc)
        {
            return Do_cmp_general_op(args, typeof(FsEq), "fs_eq_value", dc);
        }

        // voodoo 3
        /// <summary>Actual equality operation for fs_eq_general.</summary>
        /// <param name="args">input arguments.</param>
        /// <param name="type">type of the arguments.</param>
        /// <param name="mname">Method name for template simulation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the operation.</returns>
        public static ResultSequence Do_cmp_general_op(ICollection args, Type type, string mname, DynamicContext dc)
        {

            // do the voodoo
            System.Reflection.MethodInfo comparator = null;

            try {
                Type[] margsdef= { typeof(ICollection), typeof(DynamicContext) };

                comparator = type.GetJavaMethod(mname, margsdef);

            } catch (MissingMethodException err) {
                throw new Exception("Can¿'t find method : " + mname, err);
            }

            // sanity check args and get them
            if (args.Count != 2)
                DynamicError.Throw_type_error();

            Iterator argiter = args.ToIterator();

            ResultSequence one = (ResultSequence) argiter.Next();
            ResultSequence two = (ResultSequence) argiter.Next();

            // XXX ?
            if (one.Empty() || two.Empty())
                return ResultSequenceFactory.Create_new(new XSBoolean(false));

            // atomize
            one = FnData.Atomize(one);
            two = FnData.Atomize(two);

            // we gotta find a pair that satisfied the condition
            for (Iterator i = one.Iterator(); i.HasNext();) {
                AnyType a = (AnyType) i.Next();
                for (Iterator j = two.Iterator(); j.HasNext();) {
                    AnyType b = (AnyType) j.Next();

                    if (Do_general_pair(a, b, comparator, dc))
                        return ResultSequenceFactory
                                .Create_new(new XSBoolean(true));
                }
            }

            return ResultSequenceFactory.Create_new(new XSBoolean(false));
        }

        // voodoo 2
        /// <summary>Actual equality operation for fs_eq_value.</summary>
        /// <param name="args">input arguments.</param>
        /// <param name="type">type of the arguments.</param>
        /// <param name="mname">Method name for template simulation.</param>
        /// <param name="dynamicContext">Dynamic error.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the operation.</returns>
        public static ResultSequence Do_cmp_value_op(ICollection args, Type type, string mname, DynamicContext dynamicContext)
        {

            // sanity check args + convert em
            if (args.Count != 2)
                DynamicError.Throw_type_error();

            ICollection cargs = Value_convert_args(args);

            ResultSequence result = ResultSequenceFactory.Create_new();

            if (cargs.Count == 0)
                return result;

            // make sure arugments are comparable by equality
            Iterator argi = cargs.ToIterator();
            AnyType arg = ((ResultSequence) argi.Next()).First();
            ResultSequence arg2 = (ResultSequence) argi.Next();

            if (arg2.Size() != 1)
                DynamicError.Throw_type_error();

            if (!(type.IsInstance(arg)))
                DynamicError.Throw_type_error();

            try {
                Type[] margsdef= { typeof(AnyType), typeof(DynamicContext) };
                System.Reflection.MethodInfo method = null;

                method = type.GetJavaMethod(mname, margsdef);

                object[] margs= { arg2.First(), dynamicContext };
                bool? cmpres = (bool?) method.Invoke(arg, margs);

                return ResultSequenceFactory.Create_new(new XSBoolean(cmpres
                        .Value));
            } catch (MissingMethodException err) {
                JavaAssert.Assert(false);
                throw new Exception("cannot compare using method " + mname, err);
            } catch (MemberAccessException err) {
                JavaAssert.Assert(false);
                throw new Exception("cannot compare using method " + mname, err);
            } catch (System.Reflection.TargetInvocationException err) {
                Exception ex = err.GetTargetException();

                if (ex is DynamicError)
                    throw (DynamicError) ex;

                throw new Exception("cannot compare using method " + mname, ex);
            }
        }
    }
}
