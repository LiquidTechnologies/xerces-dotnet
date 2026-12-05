/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver (STAR) - bug 262765 - Correct parsing of Date to get day correctly.
 *     David Carver (STAR) - bug 282223 - fixed issue with casting.
 *     David Carver - bug 280547 - fix dates for comparison 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSGDay.java, xercesj/xpath20 commit be006f92).

using System;
using System.Text;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>A representation of the Day datatype</summary>
    public class XSGDay : CalendarType, CmpEq
    {
        private const string XS_G_DAY = "xs:gDay";

        private JavaCalendar _calendar;

        private bool _timezoned;

        private XSDuration _tz;

        /// <summary>Initializes a representation of the supplied day</summary>
        /// <param name="cal">Calendar representation of the day to be stored</param>
        /// <param name="tz">Timezone associated with this day</param>
        public XSGDay(JavaCalendar cal, XSDuration tz)
        {
            _calendar = cal;
            if (tz != null) {
                _timezoned = true;
                _tz = tz;
            }
        }

        /// <summary>Initialises a representation of the current day</summary>
        public XSGDay() : this(new JavaGregorianCalendar(JavaTimeZone.GetTimeZone("GMT")), null)
        {
        }

        /// <summary>Retrieves the datatype's name</summary>
        /// <returns>"gDay" which is the datatype's name</returns>
        public override string Type_name()
        {
            return "gDay";
        }

        /// <summary>
        /// Parses a String representation of a day and constructs a new XSGDay
        /// representation of it.
        /// </summary>
        /// <param name="str">The String representation of the day (and optional timezone)</param>
        /// <returns>The XSGDay representation of the supplied date</returns>
        public static XSGDay Parse_gDay(string str)
        {

            string startdate = "1972-12-";
            string starttime = "T00:00:00";

            int index = str.JavaLastIndexOf('+', str.Length);

            if (index == -1)
                index = str.LastIndexOf('-');
            if (index == -1)
                index = str.JavaLastIndexOf('Z', str.Length);
            if (index != -1) {
                int zIndex = str.JavaLastIndexOf('Z', str.Length);
                if (zIndex == -1) {
                    if (index > 4)
                        zIndex = index;
                }
                if (zIndex == -1) {
                    zIndex = str.LastIndexOf('+');
                }

                string[] split = str.JavaSplit("-");
                startdate += split[3].ReplaceAll("Z", "");

                if (str.IndexOf('T') != -1) {
                    if (split.Length > 4) {
                        string[] timesplit = split[4].JavaSplit(":");
                        if (timesplit.Length < 3) {
                            starttime = "T";
                            StringBuilder buf = new StringBuilder(starttime);
                            for (int cnt = 0; cnt < timesplit.Length; cnt++) {
                                buf.Append(timesplit[cnt] + ":");
                            }
                            buf.Append("00");
                            starttime = buf.ToString();
                        } else {
                            starttime += timesplit[0] + ":" + timesplit[1] + ":" + timesplit[2];
                        }
                    }
                }
                startdate = startdate.JavaTrim();
                startdate += starttime;

                if (zIndex != -1) {

                    startdate += str.Substring(zIndex);
                }
            } else {
                startdate += str + starttime;
            }

            XSDateTime dt = XSDateTime.ParseDateTime(startdate);
            if (dt == null)
                return null;

            return new XSGDay(dt.Calendar(), dt.Tz());
        }

        /// <summary>
        /// Creates a new ResultSequence consisting of the extractable gDay in the
        /// supplied ResultSequence
        /// </summary>
        /// <param name="arg">The ResultSequence from which the gDay is to be extracted</param>
        /// <returns>New ResultSequence consisting of the supplied day</returns>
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

            XSGDay val = CastGDay(aat);

            if (val == null)
                throw DynamicError.Cant_cast(null);

            rs.Add(val);

            return rs;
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
                aat is XSGDay) {
                return true;
            }

            return false;
        }

        protected internal virtual bool IsGDataType(AnyAtomicType aat)
        {
            string type = aat.String_type();
            if (type.Equals("xs:gMonthDay", StringComparison.Ordinal) ||
                type.Equals("xs:gMonth", StringComparison.Ordinal) ||
                type.Equals("xs:gYear", StringComparison.Ordinal) ||
                type.Equals("xs:gYearMonth", StringComparison.Ordinal)) {
                return true;
            }
            return false;
        }

        private XSGDay CastGDay(AnyAtomicType aat)
        {
            if (aat is XSGDay) {
                XSGDay gday = (XSGDay) aat;
                return new XSGDay(gday.Calendar(), gday.Tz());
            }

            if (aat is XSDate) {
                XSDate date = (XSDate) aat;
                return new XSGDay(date.Calendar(), date.Tz());
            }

            if (aat is XSDateTime) {
                XSDateTime dateTime = (XSDateTime) aat;
                return new XSGDay(dateTime.Calendar(), dateTime.Tz());
            }
            return Parse_gDay(aat.String_value());
        }

        /// <summary>Retrieves the actual day as an integer</summary>
        /// <returns>The actual day as an integer</returns>
        public virtual int Day()
        {
            return _calendar.Get(JavaCalendar.DAY_OF_MONTH);
        }

        /// <summary>Check for whether a timezone was specified at creation</summary>
        /// <returns>True if a timezone was specified. False otherwise</returns>
        public virtual bool Timezoned()
        {
            return _timezoned;
        }

        /// <summary>Retrieves a String representation of the stored day</summary>
        /// <returns>String representation of the stored day</returns>
        public override string String_value()
        {
            string ret = "---";

            JavaCalendar adjustFortimezone = Calendar();

            ret += XSDateTime.Pad_int(adjustFortimezone.Get(JavaCalendar.DAY_OF_MONTH), 2);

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
        /// <returns>"xs:gDay" which is the datatype's full pathname</returns>
        public override string String_type()
        {
            return XS_G_DAY;
        }

        /// <summary>Retrieves the Calendar representation of the day stored</summary>
        /// <returns>Calendar representation of the day stored</returns>
        public virtual JavaCalendar Calendar()
        {
            return _calendar;
        }

        /// <summary>
        /// Equality comparison between this and the supplied representation. This
        /// representation must be of type XSGDay
        /// </summary>
        /// <param name="arg">The XSGDay to compare with</param>
        /// <returns>
        /// True if the two representations are of the same day. False
        ///         otherwise
        /// </returns>
        /// <exception cref="DynamicError"></exception>
        public virtual bool Eq(AnyType arg, DynamicContext context)
        {
            XSGDay val = (XSGDay) NumericType.Get_single_type(arg, typeof(XSGDay));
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
