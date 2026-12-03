using System;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Compat
{
    /// <summary>
    /// Checks <see cref="JavaGregorianCalendar"/> and <see cref="JavaTimeZone"/> against
    /// java.util.GregorianCalendar/TimeZone (not part of the Xerces-J suite).
    /// </summary>
    [TestFixture]
    public class JavaCalendarTest
    {
        private static JavaGregorianCalendar Gmt()
        {
            JavaGregorianCalendar c = new JavaGregorianCalendar(JavaTimeZone.GetTimeZone("GMT"));
            c.Clear();
            return c;
        }

        [Test]
        public void EpochIsZero()
        {
            JavaGregorianCalendar c = Gmt();
            c.Set(1970, JavaCalendar.JANUARY, 1);
            Assert.That(c.GetTimeInMillis(), Is.EqualTo(0L));
        }

        [Test]
        public void NegativeMillisResolveToFields()
        {
            JavaGregorianCalendar c = Gmt();
            c.SetTimeInMillis(-1);
            Assert.That(c.Get(JavaCalendar.YEAR), Is.EqualTo(1969));
            Assert.That(c.Get(JavaCalendar.MONTH), Is.EqualTo(JavaCalendar.DECEMBER));
            Assert.That(c.Get(JavaCalendar.DAY_OF_MONTH), Is.EqualTo(31));
            Assert.That(c.Get(JavaCalendar.HOUR_OF_DAY), Is.EqualTo(23));
            Assert.That(c.Get(JavaCalendar.MILLISECOND), Is.EqualTo(999));
        }

        [Test]
        public void DayOfWeekAndYear()
        {
            JavaGregorianCalendar c = Gmt();
            c.Set(2024, JavaCalendar.FEBRUARY, 29);
            Assert.That(c.Get(JavaCalendar.DAY_OF_WEEK), Is.EqualTo(JavaCalendar.THURSDAY));
            c.Set(2023, JavaCalendar.DECEMBER, 31);
            Assert.That(c.Get(JavaCalendar.DAY_OF_YEAR), Is.EqualTo(365));
        }

        [Test]
        public void AddMonthClampsDay()
        {
            JavaGregorianCalendar c = Gmt();
            c.Set(2023, JavaCalendar.JANUARY, 31);
            c.Add(JavaCalendar.MONTH, 1);
            Assert.That(c.Get(JavaCalendar.MONTH), Is.EqualTo(JavaCalendar.FEBRUARY));
            Assert.That(c.Get(JavaCalendar.DAY_OF_MONTH), Is.EqualTo(28));
        }

        [Test]
        public void GregorianCutover()
        {
            JavaGregorianCalendar c = Gmt();
            c.Set(1582, JavaCalendar.OCTOBER, 4);
            c.Add(JavaCalendar.DAY_OF_MONTH, 1);
            Assert.That(c.Get(JavaCalendar.DAY_OF_MONTH), Is.EqualTo(15));
            Assert.That(c.IsLeapYear(1500), Is.True, "Julian rule before the cutover");
            Assert.That(c.IsLeapYear(1700), Is.False);
            Assert.That(c.IsLeapYear(1900), Is.False);
            Assert.That(c.IsLeapYear(2000), Is.True);
        }

        [Test]
        public void ActualMaximum()
        {
            JavaGregorianCalendar c = Gmt();
            c.Set(2023, JavaCalendar.FEBRUARY, 1);
            Assert.That(c.GetActualMaximum(JavaCalendar.DAY_OF_MONTH), Is.EqualTo(28));
            c.Set(2024, JavaCalendar.FEBRUARY, 1);
            Assert.That(c.GetActualMaximum(JavaCalendar.DAY_OF_MONTH), Is.EqualTo(29));
        }

        [Test]
        public void LenientRollsOverAndStrictThrows()
        {
            JavaGregorianCalendar c = Gmt();
            c.Set(2023, JavaCalendar.JANUARY, 32);
            Assert.That(c.Get(JavaCalendar.MONTH), Is.EqualTo(JavaCalendar.FEBRUARY));
            Assert.That(c.Get(JavaCalendar.DAY_OF_MONTH), Is.EqualTo(1));

            JavaGregorianCalendar strict = Gmt();
            strict.SetLenient(false);
            strict.Set(2023, JavaCalendar.FEBRUARY, 30);
            Assert.That(() => strict.GetTimeInMillis(), Throws.InstanceOf<ArgumentException>());
        }

        [Test]
        public void IsoWeekOfYear()
        {
            JavaGregorianCalendar c = Gmt();
            c.SetFirstDayOfWeek(JavaCalendar.MONDAY);
            c.SetMinimalDaysInFirstWeek(4);
            c.Set(2021, JavaCalendar.JANUARY, 1);
            Assert.That(c.Get(JavaCalendar.WEEK_OF_YEAR), Is.EqualTo(53));
        }

        [Test]
        public void ZoneOffsetAppliesToMillis()
        {
            JavaGregorianCalendar c = new JavaGregorianCalendar(JavaTimeZone.GetTimeZone("GMT+01:00"));
            c.Clear();
            c.Set(1970, JavaCalendar.JANUARY, 1, 1, 0, 0);
            Assert.That(c.GetTimeInMillis(), Is.EqualTo(0L));
            Assert.That(c.Get(JavaCalendar.ZONE_OFFSET), Is.EqualTo(3600000));
        }

        [Test]
        public void CustomTimeZoneIds()
        {
            JavaTimeZone tz = JavaTimeZone.GetTimeZone("GMT+05:30");
            Assert.That(tz.GetRawOffset(), Is.EqualTo(19800000));
            Assert.That(tz.GetID(), Is.EqualTo("GMT+05:30"));
            Assert.That(JavaTimeZone.GetTimeZone("GMT-8").GetID(), Is.EqualTo("GMT-08:00"));
            Assert.That(JavaTimeZone.GetTimeZone("No/Such_Zone").GetID(), Is.EqualTo("GMT"));
        }
    }
}
