/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver (STAR) - bug 282223 - fix casting issues. 
 *     David Carver - bug 280547 - fix dates for comparison 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSGYear.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the gMonth datatype</summary>
    public class XSGYear : CalendarType, CmpEq
    {
        private const string XS_G_YEAR = "xs:gYear";

        private JavaCalendar _calendar;

        private bool _timezoned;

        private XSDuration _tz;

        /// <summary>Initialises a representation of the supplied month</summary>
        /// <param name="cal">Calendar representation of the month to be stored</param>
        /// <param name="tz">Timezone associated with this month</param>
        public XSGYear(JavaCalendar cal, XSDuration tz)
        {
            _calendar = cal;
            if (tz != null) {
                _timezoned = true;
                _tz = tz;
            }
        }

        /// <summary>Initialises a representation of the current year</summary>
        public XSGYear() : this(new JavaGregorianCalendar(JavaTimeZone.GetTimeZone("GMT")), null)
        {
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"gYear" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "gYear";
        }

        /// <summary>
        /// Parses a String representation of a year and constructs a new XSGYear
        /// representation of it.
        /// </summary>
        /// <param name="str">The String representation of the year (and optional timezone)</param>
        /// <returns>The XSGYear representation of the supplied date</returns>
        public static XSGYear Parse_gYear(string str)
        {


            string year = "";
            string monthDaytime = "-01-01T00:00:00.0";


            int index = str.JavaIndexOf('+', 1);
            if (index == -1)
                index = str.JavaIndexOf('-', 1);
            if (index == -1)
                index = str.JavaIndexOf('Z', 1);
            if (index != -1) {
                year = str.Substring(0, index);
                year += monthDaytime;
                year += str.Substring(index, str.Length - index);
            } else {
                year = str + monthDaytime;
            }

            XSDateTime dt = XSDateTime.ParseDateTime(year);
            if (dt == null)
                return null;

            return new XSGYear(dt.Calendar(), dt.Tz());
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable gYear in the
        /// supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which the gYear is to be extracted</param>
        /// <returns>New ResultSequence consisting of the supplied year</returns>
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

            XSGYear val = CastGYear(aat);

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
                type.Equals("xs:gYearMonth", StringComparison.Ordinal)) {
                return true;
            }
            return false;
        }

        private bool IsCastable(AnyAtomicType aat)
        {
            if (aat is XSString || aat is XSUntypedAtomic) {
                return true;
            }

            if (aat is XSTime) {
                return false;
            }

            if (aat is XSDate || aat is XSDateTime ||
                aat is XSGYear) {
                return true;
            }

            return false;
        }

        private XSGYear CastGYear(AnyAtomicType aat)
        {
            if (aat is XSGYear) {
                XSGYear gy = (XSGYear) aat;
                return new XSGYear(gy.Calendar(), gy.Tz());
            }

            if (aat is XSDate) {
                XSDate date = (XSDate) aat;
                return new XSGYear(date.Calendar(), date.Tz());
            }

            if (aat is XSDateTime) {
                XSDateTime dateTime = (XSDateTime) aat;
                return new XSGYear(dateTime.Calendar(), dateTime.Tz());
            }

            return Parse_gYear(aat.String_value());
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

        /// <summary>Check for whether a timezone was specified at creation</summary>
        /// <returns>True if a timezone was specified. False otherwise</returns>
        public virtual bool Timezoned()
        {
            return _timezoned;
        }

        /// <summary>Retrieves a String representation of the stored year</summary>
        /// <returns>String representation of the stored year</returns>
        public override string String_value()
        {
            string ret = "";

            ret += XSDateTime.Pad_int(Year(), 4);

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
        /// <returns>"xs:gYear" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_G_YEAR;
        }

        /// <summary>Retrieves the Calendar representation of the year stored</summary>
        /// <returns>Calendar representation of the year stored</returns>
        public virtual JavaCalendar Calendar()
        {
            return _calendar;
        }

        /// <summary>
        /// Equality comparison between this and the supplied representation. This
        /// representation must be of type XSGYear
        /// </summary>
        /// <param name="arg">The XSGYear to compare with</param>
        /// <returns>
        /// True if the two representations are of the same year. False
        ///         otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            XSGYear val = (XSGYear) NumericType.Get_single_type(arg, typeof(XSGYear));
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
