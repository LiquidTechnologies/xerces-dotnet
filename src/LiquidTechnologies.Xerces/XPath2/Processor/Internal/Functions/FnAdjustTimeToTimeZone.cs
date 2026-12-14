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
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnAdjustTimeToTimeZone.java, xercesj/xpath20 commit be006f92).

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
    public class FnAdjustTimeToTimeZone : Function
    {
        private static ICollection _expected_args = null;

        private static readonly XSDayTimeDuration minDuration = new XSDayTimeDuration(
			0, 14, 0, 0, true);

        private static readonly XSDayTimeDuration maxDuration = new XSDayTimeDuration(
			0, 14, 0, 0, false);

        /// <summary>Constructor for FnDateTime.</summary>
        public FnAdjustTimeToTimeZone() : base(new QName("adjust-time-to-timezone"), 1, 2)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return AdjustTime(args, Dynamic_context());
        }

        /// <summary>Evaluate the function using the arguments passed.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <param name="sc">Result of static context operation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of the fn:dateTime operation.</returns>
        public static ResultSequence AdjustTime(ICollection args, DynamicContext dc)
        {

            ICollection cargs = Function.Convert_arguments(args, ExpectedArgs());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();
            if (arg1.Empty()) {
                return rs;
            }
            ResultSequence arg2 = ResultSequenceFactory.Create_new();
            if (argiter.HasNext()) {
                arg2 = (ResultSequence) argiter.Next();
            }
            XSTime time = (XSTime) arg1.First();
            XSDayTimeDuration timezone = null;

            if (arg2.Empty()) {
                if (time.Timezoned()) {
                    XSTime localized = new XSTime(time.Calendar(), null);
                    rs.Add(localized);
                    return rs;
                } else {
                    return arg1;
                }
            }


            XMLGregorianCalendar xmlCalendar = null;

            try {
                if (time.Tz() != null) {
                    xmlCalendar = DatatypeFactory.NewInstance().NewXMLGregorianCalendar((JavaGregorianCalendar)time.NormalizeCalendar(time.Calendar(), time.Tz()));
                } else {
                    xmlCalendar = DatatypeFactory.NewInstance().NewXMLGregorianCalendarTime(time.Hour(), time.Minute(), (int)time.Second(), 0);
                }

                timezone = (XSDayTimeDuration) arg2.First();
                if (timezone.Lt(minDuration, dc) || timezone.Gt(maxDuration, dc)) {
                    throw DynamicError.InvalidTimezone();
                }

                if (time.Tz() == null) {
                    rs.Add(new XSTime(time.Calendar(), timezone));
                    return rs;
                }

                Duration duration = DatatypeFactory.NewInstance().NewDuration(timezone.String_value());
                xmlCalendar.Add(duration);

                rs.Add(new XSTime(xmlCalendar.ToGregorianCalendar(), timezone));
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
                        .Add(new SeqType(new XSTime(), SeqType.OCC_QMARK));
                _expected_args.Add(new SeqType(new XSDayTimeDuration(),
                        SeqType.OCC_QMARK));
            }

            return _expected_args;
        }
    }
}
