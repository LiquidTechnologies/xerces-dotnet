/*******************************************************************************
 * Copyright (c) 2009, 2010 Standards for Technology in Automotive Retail, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     David Carver - bug 280547 - initial API and implementation. 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnAdjustDateTimeToTimeZone.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Adjusts an xs:dateTime value to a specific timezone, or to no timezone at
    /// all. If <c>$timezone</c> is the empty sequence, returns an
    /// <c>xs:dateTime</c> without timezone. Otherwise, returns an
    /// <c>xs:dateTime</c> with a timezone.
    /// </summary>
    public class FnAdjustDateTimeToTimeZone : Function
    {
        private static ICollection _expected_args = null;

        private static readonly XSDayTimeDuration minDuration = new XSDayTimeDuration(
			0, 14, 0, 0, true);

        private static readonly XSDayTimeDuration maxDuration = new XSDayTimeDuration(
			0, 14, 0, 0, false);

        /// <summary>Constructor for FnDateTime.</summary>
        public FnAdjustDateTimeToTimeZone() : base(new QName("adjust-dateTime-to-timezone"), 1, 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return AdjustdateTime(args, Dynamic_context());
        }

        /// <summary>Evaluate the function using the arguments passed.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="sc">Result of static context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the fn:dateTime operation.</returns>
        public static ResultSequence AdjustdateTime(ICollection args, DynamicContext dc)
        {

            ICollection cargs = Function.Convert_arguments(args, ExpectedArgs());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();
            if (arg1.Empty()) {
                return rs;
            }
            ResultSequence arg2 = null;
            if (argiter.HasNext()) {
                arg2 = (ResultSequence) argiter.Next();
            }
            XSDateTime dateTime = (XSDateTime) arg1.First();
            XSDayTimeDuration timezone = null;

            if (arg2 != null && arg2.Empty()) {
                if (dateTime.Timezoned()) {
                    CalendarType localized = new XSDateTime(dateTime.Calendar(), null);
                    rs.Add(localized);
                    return rs;
                } else {
                    return arg1;
                }
            } else if (arg2 == null) {
                CalendarType localized = new XSDateTime(dateTime.NormalizeCalendar(dateTime.Calendar(), dateTime.Tz()), null);
                rs.Add(localized);
                return rs;
            }

            timezone = (XSDayTimeDuration) arg2.First();
            if (timezone.Lt(minDuration, dc) || timezone.Gt(maxDuration, dc)) {
                throw DynamicError.InvalidTimezone();
            }

            if (dateTime.Tz() == null) {
                rs.Add(new XSDateTime(dateTime.Calendar(), timezone));
                return rs;
            }

            try {
                XMLGregorianCalendar xmlCalendar = DatatypeFactory.NewInstance().NewXMLGregorianCalendar((JavaGregorianCalendar)dateTime.NormalizeCalendar(dateTime.Calendar(), dateTime.Tz()));

                Duration duration = DatatypeFactory.NewInstance().NewDuration(timezone.String_value());
                xmlCalendar.Add(duration);

                rs.Add(new XSDateTime(xmlCalendar.ToGregorianCalendar(), timezone));

            } catch (DatatypeConfigurationException) {
                throw DynamicError.InvalidTimezone();
            }

            return rs;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection ExpectedArgs()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args
                        .Add(new SeqType(new XSDateTime(), SeqType.OCC_QMARK));
                _expected_args.Add(new SeqType(new XSDayTimeDuration(),
                        SeqType.OCC_QMARK));
            }

            return _expected_args;
        }
    }
}
