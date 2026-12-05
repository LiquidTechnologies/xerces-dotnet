/*******************************************************************************
 * Copyright (c) 2009, 2010 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - bug 281822 - initial API and implementation
 *     David Carver - bug 282223 - implementation of xs:duration 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnDateTime.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// A special constructor function for constructing a xs:dateTime value from a xs:date
    /// value and a xs:time value.
    /// ref: Section 5.2 of the F&O spec, http://www.w3.org/TR/xpath-functions/.
    /// </summary>
    public class FnDateTime : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnDateTime.</summary>
        public FnDateTime() : base(new QName("dateTime"), 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return DateTime(args, Static_context());
        }

        /// <summary>Evaluate the function using the arguments passed.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="sc">Result of static context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the fn:dateTime operation.</returns>
        public static ResultSequence DateTime(ICollection args, StaticContext sc)
        {

            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();
            ResultSequence arg2 = (ResultSequence) argiter.Next();
            XSDate param1 = (XSDate)arg1.First();
            XSTime param2 = (XSTime)arg2.First();

            // if either of the parameter is an empty sequence, the result
            // is an empty sequence
            if (param1 == null || param2 == null) {
              return rs;
            }

            JavaCalendar cal = JavaCalendar.GetInstance();
            cal.Set(param1.Year(), param1.Month() - 1, param1.Day());
            cal.Set(JavaCalendar.HOUR_OF_DAY, param2.Hour());
            cal.Set(JavaCalendar.MINUTE, param2.Minute());
            cal.Set(JavaCalendar.SECOND, (new double?(Math.Floor(param2.Second())).Value.ToJavaInt()));
            cal.Set(JavaCalendar.MILLISECOND, 0);

            XSDuration dateTimeZone = param1.Tz();
            XSDuration timeTimeZone = param2.Tz();
            if ((dateTimeZone != null && timeTimeZone != null) &&
                 !dateTimeZone.String_value().Equals(timeTimeZone.String_value(), StringComparison.Ordinal)) {
              // it's an error, if the arguments have different timezones
              throw DynamicError.InconsistentTimeZone();
            } else if (dateTimeZone == null && timeTimeZone != null) {
               rs.Add(new XSDateTime(cal, timeTimeZone));
            } else if (dateTimeZone != null && timeTimeZone == null) {
               rs.Add(new XSDateTime(cal, dateTimeZone));
            }
            else if ((dateTimeZone != null && timeTimeZone != null) &&
                     dateTimeZone.String_value().Equals(timeTimeZone.String_value(), StringComparison.Ordinal)) {
               rs.Add(new XSDateTime(cal, dateTimeZone));
            }
            else {
               rs.Add(new XSDateTime(cal, null));
            }

            return rs;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(new XSDate(), SeqType.OCC_QMARK));
                _expected_args.Add(new SeqType(new XSTime(), SeqType.OCC_QMARK));
            }

            return _expected_args;
        }
    }
}
