/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver (STAR) - bug 282223 - fixed casting issues. 
 *     David Carver - bug 280547 - fix dates for comparison 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSGYearMonth.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the YearMonth datatype</summary>
    public class XSGYearMonth : CalendarType, CmpEq
    {
        private const string XS_G_YEAR_MONTH = "xs:gYearMonth";

        private JavaCalendar _calendar;

        private bool _timezoned;

        private XSDuration _tz;

        /// <summary>Initialises a representation of the supplied year and month</summary>
        /// <param name="cal">Calendar representation of the year and month to be stored</param>
        /// <param name="tz">Timezone associated with this year and month</param>
        public XSGYearMonth(JavaCalendar cal, XSDuration tz)
        {
            _calendar = cal;
            if (tz != null) {
                _timezoned = true;
                _tz = tz;
            }
        }

        /// <summary>Initialises a representation of the current year and month</summary>
        public XSGYearMonth() : this(new JavaGregorianCalendar(JavaTimeZone.GetTimeZone("GMT")), null)
        {
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"gYearMonth" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "gYearMonth";
        }

        /// <summary>
        /// Parses a String representation of a year and month and constructs a new
        /// XSGYearMonth representation of it.
        /// </summary>
        /// <param name="str">
        /// The String representation of the year and month (and optional
        ///            timezone)
        /// </param>
        /// <returns>The XSGYearMonth representation of the supplied date</returns>
        public static XSGYearMonth Parse_gYearMonth(string str)
        {

            string yearMonth = "";
            string dayTime = "-01T00:00:00.0";

            int index = str.JavaIndexOf('+', 1);
            if (index == -1) {
                index = str.JavaIndexOf('-', 1);
                if (index == -1)
                    return null;
                index = str.JavaIndexOf('-', index + 1);
            }
            if (index == -1)
                index = str.JavaIndexOf('Z', 1);
            if (index != -1) {
                yearMonth = str.Substring(0, index);
                yearMonth += dayTime;
                yearMonth += str.Substring(index, str.Length - index);
            } else {
                yearMonth = str + dayTime;
            }

            XSDateTime dt = XSDateTime.ParseDateTime(yearMonth);
            if (dt == null)
                return null;

            return new XSGYearMonth(dt.Calendar(), dt.Tz());
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable gYearMonth in
        /// the supplied ResultSequence
        /// </summary>
        /// <param name="arg">
        /// The ResultSequence from which the gYearMonth is to be
        ///            extracted
        /// </param>
        /// <returns>New ResultSequence consisting of the supplied year and month</returns>
        /// <exception cref="DynamicError"></exception>
        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyAtomicType aat = (AnyAtomicType) arg.First();
            if (aat is NumericType || aat is XSDuration ||
                aat is XSTime || IsGDataType(aat) ||
                aat is XSBoolean || aat is XSBase64Binary ||
                aat is XSHexBinary || aat is XSAnyURI) {
                throw DynamicError.InvalidType();
            }

            if (!IsCastable(aat)) {
                throw DynamicError.Cant_cast(null);
            }

            XSGYearMonth val = CastGYearMonth(aat);

            if (val == null)
                throw DynamicError.Cant_cast(null);

            rs.Add(val);

            return rs;
        }

        protected internal virtual bool IsGDataType(AnyAtomicType aat)
        {
            string type = aat.String_type();
            if (type.Equals("xs:gMonthDay", StringComparison.Ordinal) ||
                type.Equals("xs:gDay", StringComparison.Ordinal) ||
                type.Equals("xs:gMonth", StringComparison.Ordinal) ||
                type.Equals("xs:gYear", StringComparison.Ordinal)) {
                return true;
            }
            return false;
        }

        private bool IsCastable(AnyAtomicType aat)
        {

            if (aat is XSString || aat is XSUntypedAtomic) {
                return true;
            }

            if (aat is XSGYearMonth) {
                return true;
            }

            if (aat is XSDate) {
                return true;
            }

            if (aat is XSTime) {
                return false;
            }

            if (aat is XSDateTime) {
                return true;
            }

            return false;
        }

        private XSGYearMonth CastGYearMonth(AnyAtomicType aat)
        {
            if (aat is XSGYearMonth) {
                XSGYearMonth gym = (XSGYearMonth) aat;
                return new XSGYearMonth(gym.Calendar(), gym.Tz());
            }

            if (aat is XSDate) {
                XSDate date = (XSDate) aat;
                return new XSGYearMonth(date.Calendar(), date.Tz());
            }

            if (aat is XSDateTime) {
                XSDateTime dateTime = (XSDateTime) aat;
                return new XSGYearMonth(dateTime.Calendar(), dateTime.Tz());
            }

            return Parse_gYearMonth(aat.String_value());
        }

        /// <summary>Retrieves the actual year as an integer</summary>
        /// <returns>The actual year as an integer</returns>
        public virtual int Year()
        {
            int y = _calendar.Get(JavaCalendar.YEAR);
            if (_calendar.Get(JavaCalendar.ERA) == JavaGregorianCalendar.BC)
                y *= -1;

            return y;
        }

        /// <summary>Retrieves the actual month as an integer</summary>
        /// <returns>The actual month as an integer</returns>
        public virtual int Month()
        {
            return _calendar.Get(JavaCalendar.MONTH) + 1;
        }

        /// <summary>Check for whether a timezone was specified at creation</summary>
        /// <returns>True if a timezone was specified. False otherwise</returns>
        public virtual bool Timezoned()
        {
            return _timezoned;
        }

        /// <summary>Retrieves a String representation of the stored year and month</summary>
        /// <returns>String representation of the stored year and month</returns>
        public override string String_value()
        {
            string ret = "";

            ret += XSDateTime.Pad_int(Year(), 4);

            ret += "-";
            ret += XSDateTime.Pad_int(Month(), 2);

            if (Timezoned()) {

                int hrs = Tz().Hours();
                int min = Tz().Minutes();
                double secs = Tz().Seconds();
                if (hrs == 0 && min == 0 && secs == 0) {
                  ret += "Z";
                }
                else {
                  string tZoneStr = "";
                  if (Tz().Negative()) {
                    tZoneStr += "-";
                  }
                  else {
                    tZoneStr += "+";
                  }
                  tZoneStr += XSDateTime.Pad_int(hrs, 2);
                  tZoneStr += ":";
                  tZoneStr += XSDateTime.Pad_int(min, 2);

                  ret += tZoneStr;
                }
            }

            return ret;
        }

        /// <summary>Retrieves the datatype's full pathname</summary>
        /// <returns>"xs:gYearMonth" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_G_YEAR_MONTH;
        }

        /// <summary>Retrieves the Calendar representation of the year and month stored</summary>
        /// <returns>Calendar representation of the year and month stored</returns>
        public virtual JavaCalendar Calendar()
        {
            return _calendar;
        }

        /// <summary>
        /// Equality comparison between this and the supplied representation. This
        /// representation must be of type XSGYearMonth
        /// </summary>
        /// <param name="arg">The XSGYearMonth to compare with</param>
        /// <returns>
        /// True if the two representations are of the same year and month.
        ///         False otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            XSGYearMonth val = (XSGYearMonth) NumericType.Get_single_type(arg,
                    typeof(XSGYearMonth));
            JavaCalendar thiscal = NormalizeCalendar(Calendar(), Tz());
            JavaCalendar thatcal = NormalizeCalendar(val.Calendar(), val.Tz());

            return thiscal.Equals(thatcal);
        }

        /// <summary>Retrieves the timezone associated with the date stored</summary>
        /// <returns>the timezone associated with the date stored</returns>
        public virtual XSDuration Tz()
        {
            return _tz;
        }
    }
}
