using System.Globalization;
using System.Threading;
using LiquidTechnologies.Xerces.Compat;
using NUnit.Framework;

namespace LiquidTechnologies.XPath2.Tests
{
    /// <summary>
    /// The environment the Java oracles run in (tools/oracle/xpath2: -Duser.language=en
    /// -Duser.country=US -Duser.timezone=UTC), for every test of the assembly: the default time zone
    /// (the XPath implicit time zone, fn:current-dateTime) is UTC and the culture en-US.
    /// </summary>
    [SetUpFixture]
    public class JavaEnvironment
    {
        private CultureInfo savedCulture;

        [OneTimeSetUp]
        public void SetUp()
        {
            JavaTimeZone.SetDefault(JavaTimeZone.GetTimeZone("UTC"));
            savedCulture = Thread.CurrentThread.CurrentCulture;
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("en-US");
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            JavaTimeZone.SetDefault(null);
            CultureInfo.DefaultThreadCurrentCulture = null;
            Thread.CurrentThread.CurrentCulture = savedCulture;
        }
    }
}
