/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Diagnostics;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>assert cond;</c> / <c>assert cond : detail;</c>. Java checks assertions only when the
    /// JVM runs with <c>-ea</c>, which it does not by default, and code goes on past a failed
    /// assertion when they are off (e.g. the XPath 2.0 engine's <c>NodeType.dom_to_xpath</c> returns
    /// null for a DocumentType node). So the calls are compiled only when the symbol
    /// <c>JAVA_ASSERTIONS</c> is defined (the arguments are then not evaluated either, as in Java);
    /// with it, a failed assertion throws like Java's <c>AssertionError</c>.
    /// </summary>
    public static class JavaAssert
    {
        /// <summary>Java <c>assert cond;</c>.</summary>
        [Conditional("JAVA_ASSERTIONS")]
        public static void Assert(bool condition)
        {
            if (!condition)
            {
                throw new JavaAssertionError(null);
            }
        }

        /// <summary>Java <c>assert cond : detail;</c>.</summary>
        [Conditional("JAVA_ASSERTIONS")]
        public static void Assert(bool condition, object detail)
        {
            if (!condition)
            {
                throw new JavaAssertionError(Convert.ToString(detail, System.Globalization.CultureInfo.InvariantCulture));
            }
        }
    }

    /// <summary>Java <c>AssertionError</c>, thrown by <see cref="JavaAssert"/> when assertions are on.</summary>
    [Serializable]
    public class JavaAssertionError : Exception
    {
        /// <summary>Creates the error with the assertion's detail message.</summary>
        public JavaAssertionError(string? message) : base(message)
        {
        }
    }
}
