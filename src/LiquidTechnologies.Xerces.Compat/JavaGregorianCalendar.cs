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
using System.Globalization;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// <c>java.util.GregorianCalendar</c>: hybrid Julian/Gregorian calendar with a configurable
    /// cutover (default 1582-10-15). Xerces sets a pure Gregorian cutover
    /// (<c>new Date(Long.MIN_VALUE)</c>) for XML Schema dates.
    /// </summary>
    [Serializable]
    public class JavaGregorianCalendar : JavaCalendar
    {
        /// <summary>ERA value for years before 1 AD.</summary>
        public const int BC = 0;

        /// <summary>ERA value for years from 1 AD.</summary>
        public const int AD = 1;

        private const long MillisPerDay = 86400000L;

        /// <summary>Default cutover instant: 1582-10-15T00:00:00Z.</summary>
        private const long DefaultGregorianCutover = -12219292800000L;

        private static readonly int[] MinValues = { 0, 1, 0, 1, 0, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, -13 * 3600000, 0 };
        private static readonly int[] LeastMaxValues = { 1, 292269054, 11, 52, 4, 28, 365, 7, 4, 1, 11, 23, 59, 59, 999, 14 * 3600000, 20 * 60000 };
        private static readonly int[] MaxValues = { 1, 292278994, 11, 53, 6, 31, 366, 7, 6, 1, 11, 23, 59, 59, 999, 14 * 3600000, 2 * 3600000 };

        private long fGregorianCutover = DefaultGregorianCutover;
        private long fCutoverEpochDay = JavaMath.FloorDiv(DefaultGregorianCutover, MillisPerDay);

        /// <summary>Now, in the default time zone.</summary>
        public JavaGregorianCalendar() : this(JavaTimeZone.GetDefault(), System.Globalization.CultureInfo.CurrentCulture)
        {
        }

        /// <summary>Now, in the given time zone.</summary>
        public JavaGregorianCalendar(JavaTimeZone zone) : this(zone, System.Globalization.CultureInfo.CurrentCulture)
        {
        }

        /// <summary>
        /// Now, in the given time zone. Java's locale sets the first day of the week and minimal
        /// days in the first week; this port has fixed week rules, so the locale is not used.
        /// </summary>
        public JavaGregorianCalendar(JavaTimeZone zone, System.Globalization.CultureInfo locale) : base(zone)
        {
            SetTimeInMillis(JavaSystem.CurrentTimeMillis());
        }

        /// <summary>The given date at midnight in the default time zone.</summary>
        public JavaGregorianCalendar(int year, int month, int dayOfMonth)
            : this(year, month, dayOfMonth, 0, 0, 0)
        {
        }

        /// <summary>The given date and time in the default time zone.</summary>
        public JavaGregorianCalendar(int year, int month, int dayOfMonth, int hourOfDay, int minute)
            : this(year, month, dayOfMonth, hourOfDay, minute, 0)
        {
        }

        /// <summary>The given date and time in the default time zone.</summary>
        public JavaGregorianCalendar(int year, int month, int dayOfMonth, int hourOfDay, int minute, int second)
            : base(JavaTimeZone.GetDefault())
        {
            Clear();
            Set(ERA, AD);
            Set(year, month, dayOfMonth, hourOfDay, minute, second);
            Set(MILLISECOND, 0);
        }

        /// <summary>Sets the Julian → Gregorian cutover instant.</summary>
        public void SetGregorianChange(JavaDate date)
        {
            long cutover = date.GetTime();
            if (cutover == fGregorianCutover)
            {
                return;
            }
            Complete();
            fGregorianCutover = cutover;
            fCutoverEpochDay = JavaMath.FloorDiv(cutover, MillisPerDay);
            areFieldsSet = false;
            Complete();
        }

        /// <summary>The Julian → Gregorian cutover instant.</summary>
        public JavaDate GetGregorianChange()
        {
            return new JavaDate(fGregorianCutover);
        }

        /// <summary>Leap year test in this calendar (Julian rule before the cutover year).</summary>
        public bool IsLeapYear(int year)
        {
            if (UseGregorianForYear(year))
            {
                return GregorianLeap(year);
            }
            return JavaMath.FloorMod(year, 4) == 0;
        }

        private bool UseGregorianForYear(int extendedYear)
        {
            if (fGregorianCutover == long.MinValue)
            {
                return true;
            }
            return extendedYear >= CivilFromDays(fCutoverEpochDay, true)[0];
        }

        private static bool GregorianLeap(long y)
        {
            return (y % 4 == 0) && ((y % 100 != 0) || (y % 400 == 0));
        }

        /// <inheritdoc/>
        public override int GetMaximum(int field)
        {
            return MaxValues[field];
        }

        /// <inheritdoc/>
        public override int GetMinimum(int field)
        {
            return MinValues[field];
        }

        /// <inheritdoc/>
        public override int GetLeastMaximum(int field)
        {
            return LeastMaxValues[field];
        }

        /// <inheritdoc/>
        public override int GetActualMaximum(int field)
        {
            Complete();
            int y = ExtendedYear();
            switch (field)
            {
                case DAY_OF_MONTH:
                    return MonthLength(y, InternalGet(MONTH));
                case DAY_OF_YEAR:
                    return IsLeapYear(y) ? 366 : 365;
                default:
                    return GetMaximum(field);
            }
        }

        private int ExtendedYear()
        {
            int year = InternalGet(YEAR);
            return InternalGet(ERA) == BC ? 1 - year : year;
        }

        private int MonthLength(int extendedYear, int month)
        {
            switch (month)
            {
                case FEBRUARY:
                    return IsLeapYear(extendedYear) ? 29 : 28;
                case APRIL:
                case JUNE:
                case SEPTEMBER:
                case NOVEMBER:
                    return 30;
                default:
                    return 31;
            }
        }

        /// <inheritdoc/>
        public override void Add(int field, int amount)
        {
            if (amount == 0)
            {
                return;
            }
            if (field < 0 || field >= ZONE_OFFSET)
            {
                throw new ArgumentException("Invalid field: " + field.ToString(CultureInfo.InvariantCulture));
            }
            Complete();
            switch (field)
            {
                case ERA:
                    {
                        int era = InternalGet(ERA) + amount;
                        Set(ERA, era > AD ? AD : (era < BC ? BC : era));
                        PinDayOfMonth();
                        return;
                    }
                case YEAR:
                    {
                        int y = ExtendedYear() + amount;
                        SetExtendedYear(y);
                        PinDayOfMonth();
                        return;
                    }
                case MONTH:
                    {
                        long m = (long)InternalGet(MONTH) + amount;
                        int y = ExtendedYear() + (int)JavaMath.FloorDiv(m, 12);
                        SetExtendedYear(y);
                        Set(MONTH, (int)JavaMath.FloorMod(m, 12));
                        PinDayOfMonth();
                        return;
                    }
            }
            long delta;
            bool keepWallTime = true;
            switch (field)
            {
                case WEEK_OF_YEAR:
                case WEEK_OF_MONTH:
                case DAY_OF_WEEK_IN_MONTH:
                    delta = amount * 7L * MillisPerDay;
                    break;
                case DAY_OF_MONTH:
                case DAY_OF_YEAR:
                case DAY_OF_WEEK:
                    delta = amount * MillisPerDay;
                    break;
                case AM_PM:
                    delta = amount * 12L * 3600000L;
                    break;
                case HOUR:
                case HOUR_OF_DAY:
                    delta = amount * 3600000L;
                    keepWallTime = false;
                    break;
                case MINUTE:
                    delta = amount * 60000L;
                    keepWallTime = false;
                    break;
                case SECOND:
                    delta = amount * 1000L;
                    keepWallTime = false;
                    break;
                default:
                    delta = amount;
                    keepWallTime = false;
                    break;
            }
            long t = GetTimeInMillis();
            if (keepWallTime)
            {
                // keep the local wall-clock time across offset changes (DST)
                int before = GetTimeZone().GetOffset(t);
                long nt = t + delta;
                int after = GetTimeZone().GetOffset(nt);
                SetTimeInMillis(nt + before - after);
            }
            else
            {
                SetTimeInMillis(t + delta);
            }
        }

        private void SetExtendedYear(int y)
        {
            if (y > 0)
            {
                Set(ERA, AD);
                Set(YEAR, y);
            }
            else
            {
                Set(ERA, BC);
                Set(YEAR, 1 - y);
            }
        }

        private void PinDayOfMonth()
        {
            int max = MonthLength(ExtendedYear(), InternalGet(MONTH));
            if (InternalGet(DAY_OF_MONTH) > max)
            {
                Set(DAY_OF_MONTH, max);
            }
        }

        /// <inheritdoc/>
        protected override void ComputeTime()
        {
            if (!IsLenient())
            {
                Validate();
            }
            int year = GetStamp(YEAR) != UNSET ? InternalGet(YEAR) : 1970;
            int era = GetStamp(ERA) != UNSET ? InternalGet(ERA) : AD;
            long y = era == BC ? 1L - year : year;

            long epochDay;
            int doyStamp = GetStamp(DAY_OF_YEAR);
            if (doyStamp > Math.Max(GetStamp(MONTH), GetStamp(DAY_OF_MONTH)) && doyStamp > COMPUTED)
            {
                epochDay = EpochDayOf(y, 0, 1) + InternalGet(DAY_OF_YEAR) - 1;
            }
            else
            {
                int month = GetStamp(MONTH) != UNSET ? InternalGet(MONTH) : JANUARY;
                int dom = GetStamp(DAY_OF_MONTH) != UNSET ? InternalGet(DAY_OF_MONTH) : 1;
                y += JavaMath.FloorDiv((long)month, 12);
                month = (int)JavaMath.FloorMod((long)month, 12);
                epochDay = EpochDayOf(y, month, 1) + dom - 1;
            }

            long hourOfDay;
            int hodStamp = GetStamp(HOUR_OF_DAY);
            if (hodStamp >= Math.Max(GetStamp(HOUR), GetStamp(AM_PM)))
            {
                hourOfDay = hodStamp != UNSET ? InternalGet(HOUR_OF_DAY) : 0;
            }
            else
            {
                hourOfDay = (GetStamp(HOUR) != UNSET ? InternalGet(HOUR) : 0)
                    + (12L * (GetStamp(AM_PM) != UNSET ? InternalGet(AM_PM) : AM));
            }
            long millisOfDay = hourOfDay;
            millisOfDay = (millisOfDay * 60) + (GetStamp(MINUTE) != UNSET ? InternalGet(MINUTE) : 0);
            millisOfDay = (millisOfDay * 60) + (GetStamp(SECOND) != UNSET ? InternalGet(SECOND) : 0);
            millisOfDay = (millisOfDay * 1000) + (GetStamp(MILLISECOND) != UNSET ? InternalGet(MILLISECOND) : 0);

            long local = (epochDay * MillisPerDay) + millisOfDay;
            long offset;
            if (GetStamp(ZONE_OFFSET) > COMPUTED || GetStamp(DST_OFFSET) > COMPUTED)
            {
                offset = (GetStamp(ZONE_OFFSET) != UNSET ? InternalGet(ZONE_OFFSET) : GetTimeZone().GetRawOffset())
                    + (GetStamp(DST_OFFSET) != UNSET ? InternalGet(DST_OFFSET) : 0);
            }
            else
            {
                JavaTimeZone z = GetTimeZone();
                offset = z.GetOffset(local - z.GetRawOffset());
            }
            time = local - offset;
        }

        private void Validate()
        {
            for (int f = 0; f < ZONE_OFFSET; f++)
            {
                if (GetStamp(f) <= COMPUTED || f == DAY_OF_WEEK || f == WEEK_OF_YEAR || f == WEEK_OF_MONTH || f == DAY_OF_WEEK_IN_MONTH)
                {
                    continue;
                }
                int v = InternalGet(f);
                int max = MaxValues[f];
                if (f == DAY_OF_MONTH && GetStamp(MONTH) != UNSET)
                {
                    int year = GetStamp(YEAR) != UNSET ? InternalGet(YEAR) : 1970;
                    int ey = (GetStamp(ERA) != UNSET && InternalGet(ERA) == BC) ? 1 - year : year;
                    int m = InternalGet(MONTH);
                    if (m >= 0 && m <= 11)
                    {
                        max = MonthLength(ey, m);
                    }
                }
                if (v < MinValues[f] || v > max)
                {
                    throw new ArgumentException(FieldName(f));
                }
            }
        }

        private static string FieldName(int f)
        {
            string[] names =
            {
                "ERA", "YEAR", "MONTH", "WEEK_OF_YEAR", "WEEK_OF_MONTH", "DAY_OF_MONTH", "DAY_OF_YEAR",
                "DAY_OF_WEEK", "DAY_OF_WEEK_IN_MONTH", "AM_PM", "HOUR", "HOUR_OF_DAY", "MINUTE", "SECOND",
                "MILLISECOND", "ZONE_OFFSET", "DST_OFFSET",
            };
            return names[f];
        }

        /// <inheritdoc/>
        protected override void ComputeFields()
        {
            JavaTimeZone z = GetTimeZone();
            int offset = z.GetOffset(time);
            int raw = z.GetRawOffset();
            long local = time + offset;
            long epochDay = JavaMath.FloorDiv(local, MillisPerDay);
            long msOfDay = JavaMath.FloorMod(local, MillisPerDay);
            bool gregorian = epochDay >= fCutoverEpochDay;
            long[] ymd = CivilFromDays(epochDay, gregorian);
            long y = ymd[0];
            int month = (int)ymd[1];
            int dom = (int)ymd[2];

            fields[ERA] = y > 0 ? AD : BC;
            fields[YEAR] = (int)(y > 0 ? y : 1 - y);
            fields[MONTH] = month;
            fields[DAY_OF_MONTH] = dom;
            long jan1 = EpochDayOf(y, 0, 1);
            int doy = (int)(epochDay - jan1) + 1;
            fields[DAY_OF_YEAR] = doy;
            int dow = (int)JavaMath.FloorMod(epochDay + 4, 7) + 1;
            fields[DAY_OF_WEEK] = dow;
            fields[DAY_OF_WEEK_IN_MONTH] = ((dom - 1) / 7) + 1;
            fields[WEEK_OF_MONTH] = WeekNumber(dom, dow);
            int woy = WeekNumber(doy, dow);
            if (woy == 0)
            {
                // belongs to the last week of the previous year
                long prevJan1 = EpochDayOf(y - 1, 0, 1);
                int prevDoy = (int)(epochDay - prevJan1) + 1;
                woy = WeekNumber(prevDoy, dow);
            }
            else if (woy >= 52)
            {
                int yearLength = (int)(EpochDayOf(y + 1, 0, 1) - jan1);
                int lastDoy = doy + 7 - (int)JavaMath.FloorMod((long)dow - GetFirstDayOfWeek(), 7) - 1;
                if (lastDoy > yearLength && (lastDoy - yearLength) >= GetMinimalDaysInFirstWeek())
                {
                    woy = 1;
                }
            }
            fields[WEEK_OF_YEAR] = woy;
            int hour = (int)(msOfDay / 3600000L);
            fields[HOUR_OF_DAY] = hour;
            fields[AM_PM] = hour / 12;
            fields[HOUR] = hour % 12;
            fields[MINUTE] = (int)((msOfDay / 60000L) % 60);
            fields[SECOND] = (int)((msOfDay / 1000L) % 60);
            fields[MILLISECOND] = (int)(msOfDay % 1000L);
            fields[ZONE_OFFSET] = raw;
            fields[DST_OFFSET] = offset - raw;
        }

        private int WeekNumber(int dayOfPeriod, int dayOfWeek)
        {
            int periodStartDayOfWeek = (int)JavaMath.FloorMod((long)dayOfWeek - GetFirstDayOfWeek() - dayOfPeriod + 1, 7);
            int weekNo = (dayOfPeriod + periodStartDayOfWeek - 1) / 7;
            if ((7 - periodStartDayOfWeek) >= GetMinimalDaysInFirstWeek())
            {
                ++weekNo;
            }
            return weekNo;
        }

        /// <summary>Epoch day of a date (month 0-based, day 1-based), honouring the cutover.</summary>
        private long EpochDayOf(long extendedYear, int month, int day)
        {
            long g = DaysFromCivil(extendedYear, month + 1, day, true);
            if (g >= fCutoverEpochDay)
            {
                return g;
            }
            return DaysFromCivil(extendedYear, month + 1, day, false);
        }

        /// <summary>Days since 1970-01-01 of a proleptic Gregorian or Julian date (month 1-12).</summary>
        private static long DaysFromCivil(long y, long m, long d, bool gregorian)
        {
            y -= m <= 2 ? 1 : 0;
            if (gregorian)
            {
                long era = JavaMath.FloorDiv(y, 400);
                long yoe = y - (era * 400);
                long doy = (((153 * (m + (m > 2 ? -3 : 9))) + 2) / 5) + d - 1;
                long doe = (yoe * 365) + (yoe / 4) - (yoe / 100) + doy;
                return (era * 146097) + doe - 719468;
            }
            else
            {
                long era = JavaMath.FloorDiv(y, 4);
                long yoe = y - (era * 4);
                long doy = (((153 * (m + (m > 2 ? -3 : 9))) + 2) / 5) + d - 1;
                long doe = (yoe * 365) + doy;
                return (era * 1461) + doe - 719470;
            }
        }

        /// <summary>Proleptic Gregorian or Julian date of an epoch day: {extended year, month 0-11, day}.</summary>
        private static long[] CivilFromDays(long z, bool gregorian)
        {
            long y;
            long doy;
            if (gregorian)
            {
                z += 719468;
                long era = JavaMath.FloorDiv(z, 146097);
                long doe = z - (era * 146097);
                long yoe = (doe - (doe / 1460) + (doe / 36524) - (doe / 146096)) / 365;
                y = yoe + (era * 400);
                doy = doe - ((365 * yoe) + (yoe / 4) - (yoe / 100));
            }
            else
            {
                z += 719470;
                long era = JavaMath.FloorDiv(z, 1461);
                long doe = z - (era * 1461);
                long yoe = (doe - (doe / 1460)) / 365;
                y = yoe + (era * 4);
                doy = doe - (365 * yoe);
            }
            long mp = ((5 * doy) + 2) / 153;
            long d = doy - (((153 * mp) + 2) / 5) + 1;
            long m = mp + (mp < 10 ? 3 : -9);
            return new[] { y + (m <= 2 ? 1 : 0), m - 1, d };
        }
    }
}
