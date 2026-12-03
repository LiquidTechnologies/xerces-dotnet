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
    /// <c>java.util.Calendar</c>: field-based view of an instant. Methods keep the Java names in
    /// PascalCase (no property conversion) so ported code maps mechanically.
    /// </summary>
    /// <remarks>
    /// Field resolution follows Java's "most recently set field wins" rule for the combinations
    /// Xerces uses (MONTH+DAY_OF_MONTH vs DAY_OF_YEAR, HOUR_OF_DAY vs HOUR+AM_PM). Week-based
    /// date resolution (WEEK_OF_YEAR + DAY_OF_WEEK) is not supported for setting a date.
    /// </remarks>
    [Serializable]
    public abstract class JavaCalendar : ICloneable, IComparable<JavaCalendar>
    {
        /// <summary>Field number for the era.</summary>
        public const int ERA = 0;
        /// <summary>Field number for the year (of the era).</summary>
        public const int YEAR = 1;
        /// <summary>Field number for the month (0-based).</summary>
        public const int MONTH = 2;
        /// <summary>Field number for the week of the year.</summary>
        public const int WEEK_OF_YEAR = 3;
        /// <summary>Field number for the week of the month.</summary>
        public const int WEEK_OF_MONTH = 4;
        /// <summary>Synonym of <see cref="DAY_OF_MONTH"/>.</summary>
        public const int DATE = 5;
        /// <summary>Field number for the day of the month (1-based).</summary>
        public const int DAY_OF_MONTH = 5;
        /// <summary>Field number for the day of the year (1-based).</summary>
        public const int DAY_OF_YEAR = 6;
        /// <summary>Field number for the day of the week (SUNDAY = 1).</summary>
        public const int DAY_OF_WEEK = 7;
        /// <summary>Field number for the ordinal day-of-week in the month.</summary>
        public const int DAY_OF_WEEK_IN_MONTH = 8;
        /// <summary>Field number for AM/PM.</summary>
        public const int AM_PM = 9;
        /// <summary>Field number for the hour (0-11).</summary>
        public const int HOUR = 10;
        /// <summary>Field number for the hour of the day (0-23).</summary>
        public const int HOUR_OF_DAY = 11;
        /// <summary>Field number for the minute.</summary>
        public const int MINUTE = 12;
        /// <summary>Field number for the second.</summary>
        public const int SECOND = 13;
        /// <summary>Field number for the millisecond.</summary>
        public const int MILLISECOND = 14;
        /// <summary>Field number for the raw zone offset in milliseconds.</summary>
        public const int ZONE_OFFSET = 15;
        /// <summary>Field number for the DST offset in milliseconds.</summary>
        public const int DST_OFFSET = 16;
        /// <summary>Number of fields.</summary>
        public const int FIELD_COUNT = 17;

        /// <summary>Day of week value.</summary>
        public const int SUNDAY = 1, MONDAY = 2, TUESDAY = 3, WEDNESDAY = 4, THURSDAY = 5, FRIDAY = 6, SATURDAY = 7;

        /// <summary>Month value.</summary>
        public const int JANUARY = 0, FEBRUARY = 1, MARCH = 2, APRIL = 3, MAY = 4, JUNE = 5, JULY = 6,
            AUGUST = 7, SEPTEMBER = 8, OCTOBER = 9, NOVEMBER = 10, DECEMBER = 11, UNDECIMBER = 12;

        /// <summary>AM_PM value.</summary>
        public const int AM = 0, PM = 1;

        /// <summary>Stamp of an unset field.</summary>
        protected internal const int UNSET = 0;

        /// <summary>Stamp of a field computed from the time.</summary>
        protected internal const int COMPUTED = 1;

        /// <summary>Calendar field values.</summary>
        protected internal int[] fields = new int[FIELD_COUNT];

        /// <summary>Per-field set stamps (UNSET, COMPUTED or a user stamp &gt;= 2).</summary>
        protected internal int[] stamp = new int[FIELD_COUNT];

        /// <summary>The instant, valid when <see cref="isTimeSet"/>.</summary>
        protected internal long time;

        /// <summary>Whether <see cref="time"/> is valid.</summary>
        protected internal bool isTimeSet;

        /// <summary>Whether <see cref="fields"/> reflect <see cref="time"/>.</summary>
        protected internal bool areFieldsSet;

        private int fNextStamp = 2;
        private bool fLenient = true;
        private JavaTimeZone fZone;
        private int fFirstDayOfWeek = SUNDAY;
        private int fMinimalDaysInFirstWeek = 1;

        /// <summary>Creates a calendar in the given zone (default zone if <c>null</c>).</summary>
        protected JavaCalendar(JavaTimeZone zone)
        {
            fZone = zone ?? JavaTimeZone.GetDefault();
        }

        /// <summary>A Gregorian calendar for now in the default zone.</summary>
        public static JavaCalendar GetInstance()
        {
            return new JavaGregorianCalendar();
        }

        /// <summary>A Gregorian calendar for now in the given zone.</summary>
        public static JavaCalendar GetInstance(JavaTimeZone zone)
        {
            return new JavaGregorianCalendar(zone);
        }

        /// <summary>Gets a field value (computing it if needed).</summary>
        public int Get(int field)
        {
            Complete();
            return fields[field];
        }

        /// <summary>Gets a field value without computing.</summary>
        protected internal int InternalGet(int field)
        {
            return fields[field];
        }

        /// <summary>Sets a field value; the time is recomputed lazily.</summary>
        public void Set(int field, int value)
        {
            if (field < 0 || field >= FIELD_COUNT)
            {
                throw new IndexOutOfRangeException();
            }
            if (isTimeSet && !areFieldsSet)
            {
                ComputeFieldsInternal();
            }
            fields[field] = value;
            stamp[field] = fNextStamp++;
            isTimeSet = false;
            areFieldsSet = false;
        }

        /// <summary>Sets year, month and day of month.</summary>
        public void Set(int year, int month, int date)
        {
            Set(YEAR, year);
            Set(MONTH, month);
            Set(DATE, date);
        }

        /// <summary>Sets year, month, day of month, hour of day and minute.</summary>
        public void Set(int year, int month, int date, int hourOfDay, int minute)
        {
            Set(year, month, date);
            Set(HOUR_OF_DAY, hourOfDay);
            Set(MINUTE, minute);
        }

        /// <summary>Sets year, month, day of month, hour of day, minute and second.</summary>
        public void Set(int year, int month, int date, int hourOfDay, int minute, int second)
        {
            Set(year, month, date, hourOfDay, minute);
            Set(SECOND, second);
        }

        /// <summary>Clears all fields and the time.</summary>
        public void Clear()
        {
            for (int i = 0; i < FIELD_COUNT; i++)
            {
                fields[i] = 0;
                stamp[i] = UNSET;
            }
            isTimeSet = false;
            areFieldsSet = false;
        }

        /// <summary>Clears one field.</summary>
        public void Clear(int field)
        {
            if (isTimeSet && !areFieldsSet)
            {
                ComputeFieldsInternal();
            }
            fields[field] = 0;
            stamp[field] = UNSET;
            isTimeSet = false;
            areFieldsSet = false;
        }

        /// <summary>Whether a field has a value (set or computed).</summary>
        public bool IsSet(int field)
        {
            return stamp[field] != UNSET;
        }

        /// <summary>The stamp of a field (for subclasses resolving fields).</summary>
        protected internal int GetStamp(int field)
        {
            return stamp[field];
        }

        /// <summary>The instant in milliseconds since the epoch.</summary>
        public long GetTimeInMillis()
        {
            if (!isTimeSet)
            {
                ComputeTimeInternal();
            }
            return time;
        }

        /// <summary>Sets the instant; fields are recomputed immediately.</summary>
        public void SetTimeInMillis(long millis)
        {
            time = millis;
            isTimeSet = true;
            ComputeFieldsInternal();
        }

        /// <summary>The instant as a <see cref="JavaDate"/>.</summary>
        public JavaDate GetTime()
        {
            return new JavaDate(GetTimeInMillis());
        }

        /// <summary>Sets the instant from a <see cref="JavaDate"/>.</summary>
        public void SetTime(JavaDate date)
        {
            SetTimeInMillis(date.GetTime());
        }

        /// <summary>The time zone.</summary>
        public JavaTimeZone GetTimeZone()
        {
            return fZone;
        }

        /// <summary>Sets the time zone; fields are recomputed from the time on next access.</summary>
        public void SetTimeZone(JavaTimeZone value)
        {
            fZone = value ?? throw new ArgumentNullException(nameof(value));
            areFieldsSet = false;
        }

        /// <summary>Whether field values are normalized leniently.</summary>
        public bool IsLenient()
        {
            return fLenient;
        }

        /// <summary>Sets lenient mode.</summary>
        public void SetLenient(bool lenient)
        {
            fLenient = lenient;
        }

        /// <summary>The first day of the week.</summary>
        public int GetFirstDayOfWeek()
        {
            return fFirstDayOfWeek;
        }

        /// <summary>Sets the first day of the week.</summary>
        public void SetFirstDayOfWeek(int value)
        {
            fFirstDayOfWeek = value;
            areFieldsSet = false;
        }

        /// <summary>The minimal number of days in the first week of the year.</summary>
        public int GetMinimalDaysInFirstWeek()
        {
            return fMinimalDaysInFirstWeek;
        }

        /// <summary>Sets the minimal number of days in the first week of the year.</summary>
        public void SetMinimalDaysInFirstWeek(int value)
        {
            fMinimalDaysInFirstWeek = value;
            areFieldsSet = false;
        }

        /// <summary>Adds a signed amount to a field, following Java's rules.</summary>
        public abstract void Add(int field, int amount);

        /// <summary>The maximum value of a field.</summary>
        public abstract int GetMaximum(int field);

        /// <summary>The minimum value of a field.</summary>
        public abstract int GetMinimum(int field);

        /// <summary>The highest minimum value of a field.</summary>
        public virtual int GetGreatestMinimum(int field)
        {
            return GetMinimum(field);
        }

        /// <summary>The lowest maximum value of a field.</summary>
        public abstract int GetLeastMaximum(int field);

        /// <summary>The maximum value of a field given the current date.</summary>
        public virtual int GetActualMaximum(int field)
        {
            return GetMaximum(field);
        }

        /// <summary>The minimum value of a field given the current date.</summary>
        public virtual int GetActualMinimum(int field)
        {
            return GetMinimum(field);
        }

        /// <summary>Computes <see cref="time"/> from <see cref="fields"/>.</summary>
        protected abstract void ComputeTime();

        /// <summary>Computes <see cref="fields"/> from <see cref="time"/>.</summary>
        protected abstract void ComputeFields();

        /// <summary>Ensures both time and fields are valid.</summary>
        protected void Complete()
        {
            if (!isTimeSet)
            {
                ComputeTimeInternal();
            }
            if (!areFieldsSet)
            {
                ComputeFieldsInternal();
            }
        }

        private void ComputeTimeInternal()
        {
            ComputeTime();
            isTimeSet = true;
        }

        private void ComputeFieldsInternal()
        {
            ComputeFields();
            for (int i = 0; i < FIELD_COUNT; i++)
            {
                stamp[i] = COMPUTED;
            }
            areFieldsSet = true;
        }

        /// <summary>A deep copy.</summary>
        public virtual object Clone()
        {
            var c = (JavaCalendar)MemberwiseClone();
            c.fields = (int[])fields.Clone();
            c.stamp = (int[])stamp.Clone();
            c.fZone = (JavaTimeZone)fZone.Clone();
            return c;
        }

        /// <summary>Compares the instants.</summary>
        public int CompareTo(JavaCalendar other)
        {
            return GetTimeInMillis().CompareTo(other.GetTimeInMillis());
        }

        /// <summary>Java <c>before(Object)</c>.</summary>
        public bool Before(object when)
        {
            return when is JavaCalendar c && CompareTo(c) < 0;
        }

        /// <summary>Java <c>after(Object)</c>.</summary>
        public bool After(object when)
        {
            return when is JavaCalendar c && CompareTo(c) > 0;
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            if (!(obj is JavaCalendar that) || obj.GetType() != GetType())
            {
                return false;
            }
            return GetTimeInMillis() == that.GetTimeInMillis() && fLenient == that.fLenient
                && fFirstDayOfWeek == that.fFirstDayOfWeek && fMinimalDaysInFirstWeek == that.fMinimalDaysInFirstWeek
                && fZone.HasSameRules(that.fZone) && fZone.GetID() == that.fZone.GetID();
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            long t = GetTimeInMillis();
            return ((int)t ^ (int)(t >> 32)) ^ (fLenient ? 1 : 0) ^ (fFirstDayOfWeek << 1) ^ (fMinimalDaysInFirstWeek << 4);
        }
    }
}
