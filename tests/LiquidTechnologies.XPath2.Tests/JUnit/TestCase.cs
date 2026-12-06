// PORT-HANDWRITTEN
// Stand-in for JUnit 3's junit.framework.TestCase (as in JUnit 4.10, the version the Java oracle
// runs with), for the converted xercesj/xpath20 tests and, linked into LiquidTechnologies.Xerces.Tests,
// the converted XML Schema 1.1 tests (Xsd11/). Only what the tests use: the name, setUp/tearDown and
// the junit.framework.Assert methods. Failures throw AssertionFailedError/ComparisonFailure with the
// same messages as JUnit, because the oracle comparison (XPath2OracleTest) records them.

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Tests.JUnit
{
    /// <summary>JUnit 3 <c>TestCase</c>: a test class whose public <c>Test*</c> methods are tests.</summary>
    public abstract class TestCase
    {
        protected TestCase()
        {
        }

        /// <summary>JUnit's <c>TestCase(String name)</c>: the name of the test method to run.</summary>
        protected TestCase(string name)
        {
            Name = name;
        }

        /// <summary>JUnit's <c>getName()</c>.</summary>
        public string Name { get; set; }

        protected internal virtual void SetUp()
        {
        }

        protected internal virtual void TearDown()
        {
        }

        public static void AssertTrue(string message, bool condition)
        {
            if (!condition)
            {
                Fail(message);
            }
        }

        public static void AssertTrue(bool condition)
        {
            AssertTrue(null, condition);
        }

        public static void AssertFalse(string message, bool condition)
        {
            AssertTrue(message, !condition);
        }

        public static void AssertFalse(bool condition)
        {
            AssertFalse(null, condition);
        }

        public static void Fail(string message)
        {
            throw new AssertionFailedError(message);
        }

        public static void Fail()
        {
            Fail(null);
        }

        public static void AssertEquals(string message, object expected, object actual)
        {
            if (expected == null && actual == null)
            {
                return;
            }
            if (expected != null && JavaEquals(expected, actual))
            {
                return;
            }
            FailNotEquals(message, expected, actual);
        }

        public static void AssertEquals(object expected, object actual)
        {
            AssertEquals(null, expected, actual);
        }

        public static void AssertEquals(string message, string expected, string actual)
        {
            if (expected == null && actual == null)
            {
                return;
            }
            if (expected != null && expected.Equals(actual, StringComparison.Ordinal))
            {
                return;
            }
            throw new ComparisonFailure(message ?? "", expected, actual);
        }

        public static void AssertEquals(string expected, string actual)
        {
            AssertEquals(null, expected, actual);
        }

        public static void AssertEquals(string message, double expected, double actual, double delta)
        {
            if (expected.CompareTo(actual) == 0)
            {
                return;
            }
            if (!(Math.Abs(expected - actual) <= delta))
            {
                FailNotEquals(message, expected, actual);
            }
        }

        public static void AssertEquals(double expected, double actual, double delta)
        {
            AssertEquals(null, expected, actual, delta);
        }

        public static void AssertEquals(string message, long expected, long actual)
        {
            AssertEquals(message, (object)expected, (object)actual);
        }

        public static void AssertEquals(long expected, long actual)
        {
            AssertEquals(null, expected, actual);
        }

        public static void AssertEquals(string message, int expected, int actual)
        {
            AssertEquals(message, (object)expected, (object)actual);
        }

        public static void AssertEquals(int expected, int actual)
        {
            AssertEquals(null, expected, actual);
        }

        public static void AssertEquals(string message, bool expected, bool actual)
        {
            AssertEquals(message, (object)expected, (object)actual);
        }

        public static void AssertEquals(bool expected, bool actual)
        {
            AssertEquals(null, expected, actual);
        }

        public static void AssertNotNull(string message, object o)
        {
            AssertTrue(message, o != null);
        }

        public static void AssertNotNull(object o)
        {
            AssertNotNull(null, o);
        }

        public static void AssertNull(string message, object o)
        {
            AssertTrue(message, o == null);
        }

        public static void AssertNull(object o)
        {
            AssertNull(null, o);
        }

        public static void FailNotEquals(string message, object expected, object actual)
        {
            Fail(Format(message, expected, actual));
        }

        public static string Format(string message, object expected, object actual)
        {
            string formatted = "";
            if (!string.IsNullOrEmpty(message))
            {
                formatted = message + " ";
            }
            return formatted + "expected:<" + JavaString.ValueOf(expected) + "> but was:<" + JavaString.ValueOf(actual) + ">";
        }

        // Object.equals of boxed Java values: Integer.equals(Long) is false in Java, as Equals is here.
        private static bool JavaEquals(object expected, object actual)
        {
            return expected.Equals(actual);
        }
    }

    /// <summary>
    /// JUnit's <c>AssertionFailedError</c>. In Java it is an <c>Error</c>, which <c>catch (Exception)</c>
    /// does not catch; no xpath20 test catches <c>Exception</c> around an assertion, so it extends
    /// <see cref="Exception"/> here.
    /// </summary>
    [Serializable]
    public class AssertionFailedError : Exception
    {
        public AssertionFailedError()
        {
        }

        public AssertionFailedError(string message)
            : base(message)
        {
            JavaMessage = message;
        }

        /// <summary>Java <c>getMessage()</c>: <c>null</c> when there is no message.</summary>
        public string JavaMessage { get; }
    }

    /// <summary>JUnit's <c>ComparisonFailure</c>: a failed <c>assertEquals</c> of strings.</summary>
    [Serializable]
    public class ComparisonFailure : AssertionFailedError
    {
        public ComparisonFailure(string message, string expected, string actual)
            : base(message)
        {
            Expected = expected;
            Actual = actual;
        }

        public string Expected { get; }

        public string Actual { get; }
    }
}
