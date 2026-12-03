/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *      http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// <c>java.util.Date</c>: a mutable instant in milliseconds since 1970-01-01T00:00:00Z.
    /// </summary>
    [Serializable]
    public class JavaDate : IComparable<JavaDate>, IComparable
    {
        /// <summary>Ticks of 1970-01-01T00:00:00Z.</summary>
        public static readonly long EpochTicks = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks;

        private long fTime;

        /// <summary>The current time.</summary>
        public JavaDate() : this(JavaSystem.CurrentTimeMillis())
        {
        }

        /// <summary>The given milliseconds since the epoch.</summary>
        public JavaDate(long date)
        {
            fTime = date;
        }

        /// <summary>Milliseconds since the epoch.</summary>
        public long GetTime()
        {
            return fTime;
        }

        /// <summary>Sets the milliseconds since the epoch.</summary>
        public void SetTime(long time)
        {
            fTime = time;
        }

        /// <summary>Java <c>before</c>.</summary>
        public bool Before(JavaDate when)
        {
            return fTime < when.fTime;
        }

        /// <summary>Java <c>after</c>.</summary>
        public bool After(JavaDate when)
        {
            return fTime > when.fTime;
        }

        /// <summary>Converts to a UTC <see cref="DateTimeOffset"/> (throws outside its range).</summary>
        public DateTimeOffset ToDateTimeOffset()
        {
            return new DateTimeOffset(EpochTicks + (fTime * TimeSpan.TicksPerMillisecond), TimeSpan.Zero);
        }

        /// <inheritdoc/>
        public int CompareTo(JavaDate other)
        {
            return fTime.CompareTo(other.fTime);
        }

        int IComparable.CompareTo(object obj)
        {
            return CompareTo((JavaDate)obj);
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            return obj is JavaDate d && d.fTime == fTime;
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return (int)fTime ^ (int)(fTime >> 32);
        }

        /// <summary>Java format <c>EEE MMM dd HH:mm:ss zzz yyyy</c> in the default time zone.</summary>
        public override string ToString()
        {
            var cal = new JavaGregorianCalendar();
            cal.SetTimeInMillis(fTime);
            string[] days = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
            string[] months = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
            return string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "{0} {1} {2:00} {3:00}:{4:00}:{5:00} {6} {7}",
                days[cal.Get(JavaCalendar.DAY_OF_WEEK) - 1], months[cal.Get(JavaCalendar.MONTH)],
                cal.Get(JavaCalendar.DAY_OF_MONTH), cal.Get(JavaCalendar.HOUR_OF_DAY),
                cal.Get(JavaCalendar.MINUTE), cal.Get(JavaCalendar.SECOND),
                cal.GetTimeZone().GetID(), cal.Get(JavaCalendar.YEAR));
        }
    }
}
