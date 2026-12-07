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
using System.Text.RegularExpressions;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// <c>java.util.TimeZone</c>. Fixed-offset zones (<c>GMT</c>, <c>UTC</c>, <c>GMT+hh:mm</c>) are
    /// <see cref="JavaSimpleTimeZone"/>; region zones wrap <see cref="TimeZoneInfo"/>.
    /// </summary>
    [Serializable]
    public abstract class JavaTimeZone : ICloneable
    {
        private static readonly object fLock = new object();
        private static JavaTimeZone? fDefault;

        private string fId;

        /// <summary>Creates a zone with the given ID.</summary>
        protected JavaTimeZone(string id)
        {
            fId = id;
        }

        /// <summary>The zone ID.</summary>
        public string GetID()
        {
            return fId;
        }

        /// <summary>Sets the zone ID.</summary>
        public void SetID(string id)
        {
            fId = id ?? throw new ArgumentNullException(nameof(id));
        }

        /// <summary>Offset from UTC in milliseconds at the given instant (including DST).</summary>
        public abstract int GetOffset(long date);

        /// <summary>Standard (non-DST) offset from UTC in milliseconds.</summary>
        public abstract int GetRawOffset();

        /// <summary>Sets the standard offset (supported by fixed-offset zones only).</summary>
        public virtual void SetRawOffset(int offsetMillis)
        {
            throw new NotSupportedException();
        }

        /// <summary>Whether this zone observes daylight saving time.</summary>
        public abstract bool UseDaylightTime();

        /// <summary>Whether the instant is in daylight saving time.</summary>
        public virtual bool InDaylightTime(JavaDate date)
        {
            return GetOffset(date.GetTime()) != GetRawOffset();
        }

        /// <summary>The DST saving amount in milliseconds (0 if none).</summary>
        public virtual int GetDSTSavings()
        {
            return UseDaylightTime() ? 3600000 : 0;
        }

        /// <summary>Whether two zones have the same rules (ignoring ID).</summary>
        public virtual bool HasSameRules(JavaTimeZone other)
        {
            return other != null && GetRawOffset() == other.GetRawOffset() && UseDaylightTime() == other.UseDaylightTime();
        }

        /// <summary>A shallow copy.</summary>
        public virtual object Clone()
        {
            return MemberwiseClone();
        }

        /// <summary>The default zone (the local zone unless <see cref="SetDefault"/> was called).</summary>
        public static JavaTimeZone GetDefault()
        {
            lock (fLock)
            {
                if (fDefault == null)
                {
                    fDefault = new SystemTimeZone(TimeZoneInfo.Local);
                }
                return (JavaTimeZone)fDefault.Clone();
            }
        }

        /// <summary>Sets the default zone (<c>null</c> resets to the local zone).</summary>
        public static void SetDefault(JavaTimeZone zone)
        {
            lock (fLock)
            {
                fDefault = zone == null ? null : (JavaTimeZone)zone.Clone();
            }
        }

        /// <summary>
        /// Java <c>TimeZone.getTimeZone(id)</c>: custom IDs (<c>GMT+hh:mm</c>, <c>GMT-hhmm</c>,
        /// <c>GMT+h</c>), <c>GMT</c>/<c>UTC</c>, or a system zone ID. Unknown IDs give GMT, as in Java.
        /// </summary>
        public static JavaTimeZone GetTimeZone(string id)
        {
            if (id == null)
            {
                throw new ArgumentNullException(nameof(id));
            }
            if (id == "GMT" || id == "UTC" || id == "Z")
            {
                return new JavaSimpleTimeZone(0, id == "Z" ? "GMT" : id);
            }
            Match m = Regex.Match(id, @"^GMT([+-])(\d{1,2})(?::?(\d{2}))?$");
            if (m.Success)
            {
                int h = int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
                int mi = m.Groups[3].Success ? int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture) : 0;
                if (h <= 23 && mi <= 59)
                {
                    int off = ((h * 60) + mi) * 60000 * (m.Groups[1].Value == "-" ? -1 : 1);
                    return new JavaSimpleTimeZone(off, CustomId(off));
                }
            }
            try
            {
                return new SystemTimeZone(TimeZoneInfo.FindSystemTimeZoneById(id), id);
            }
            catch (Exception)
            {
                return new JavaSimpleTimeZone(0, "GMT");
            }
        }

        /// <summary>The normalized custom ID for an offset, e.g. <c>GMT+05:30</c>.</summary>
        public static string CustomId(int offsetMillis)
        {
            if (offsetMillis == 0)
            {
                return "GMT";
            }
            int minutes = Math.Abs(offsetMillis) / 60000;
            return string.Format(CultureInfo.InvariantCulture, "GMT{0}{1:00}:{2:00}",
                offsetMillis < 0 ? '-' : '+', minutes / 60, minutes % 60);
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            return GetType().Name + "[id=\"" + fId + "\",offset=" + GetRawOffset().ToString(CultureInfo.InvariantCulture) + "]";
        }

        [Serializable]
        private sealed class SystemTimeZone : JavaTimeZone
        {
            private readonly TimeZoneInfo fZone;

            internal SystemTimeZone(TimeZoneInfo zone) : this(zone, zone.Id)
            {
            }

            internal SystemTimeZone(TimeZoneInfo zone, string id) : base(id)
            {
                fZone = zone;
            }

            public override int GetOffset(long date)
            {
                long ticks = JavaDate.EpochTicks + (date * TimeSpan.TicksPerMillisecond);
                if (ticks < DateTime.MinValue.Ticks || ticks > DateTime.MaxValue.Ticks)
                {
                    return GetRawOffset();
                }
                return (int)(fZone.GetUtcOffset(new DateTime(ticks, DateTimeKind.Utc)).Ticks / TimeSpan.TicksPerMillisecond);
            }

            public override int GetRawOffset()
            {
                return (int)(fZone.BaseUtcOffset.Ticks / TimeSpan.TicksPerMillisecond);
            }

            public override bool UseDaylightTime()
            {
                return fZone.SupportsDaylightSavingTime;
            }

            public override bool HasSameRules(JavaTimeZone other)
            {
                return other is SystemTimeZone s ? s.fZone.HasSameRules(fZone) : base.HasSameRules(other);
            }
        }
    }

    /// <summary>
    /// <c>java.util.SimpleTimeZone</c> restricted to fixed offsets (no DST rules), which is all
    /// Xerces creates.
    /// </summary>
    [Serializable]
    public class JavaSimpleTimeZone : JavaTimeZone
    {
        private int fRawOffset;

        /// <summary>A fixed-offset zone.</summary>
        public JavaSimpleTimeZone(int rawOffset, string id) : base(id)
        {
            fRawOffset = rawOffset;
        }

        /// <inheritdoc/>
        public override int GetOffset(long date)
        {
            return fRawOffset;
        }

        /// <inheritdoc/>
        public override int GetRawOffset()
        {
            return fRawOffset;
        }

        /// <inheritdoc/>
        public override void SetRawOffset(int offsetMillis)
        {
            fRawOffset = offsetMillis;
        }

        /// <inheritdoc/>
        public override bool UseDaylightTime()
        {
            return false;
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            return obj is JavaSimpleTimeZone z && z.fRawOffset == fRawOffset && z.GetID() == GetID();
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return fRawOffset;
        }
    }
}
