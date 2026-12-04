/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.IO;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.io.CharConversionException</c>: an <see cref="IOException"/> for character
    /// conversion errors. .NET has no equivalent, and Xerces catches it separately from other I/O
    /// errors (its <c>MalformedByteSequenceException</c> derives from it).
    /// </summary>
    public class CharConversionException : IOException
    {
        /// <summary>Creates an exception with no detail message.</summary>
        public CharConversionException()
        {
        }

        /// <summary>Creates an exception with a detail message.</summary>
        public CharConversionException(string message)
            : base(message)
        {
        }

        /// <summary>Creates an exception with a detail message and cause.</summary>
        public CharConversionException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    /// <summary>
    /// Java <c>java.net.MalformedURLException</c>: an <see cref="IOException"/>, thrown by
    /// <see cref="JavaUrl.NewUrl"/> (Java <c>new URL(spec)</c>), so callers that report I/O failures
    /// also report an unusable URL, as in Java.
    /// </summary>
    public class MalformedURLException : IOException
    {
        /// <summary>Creates an exception with no detail message.</summary>
        public MalformedURLException()
        {
        }

        /// <summary>Creates an exception with a detail message.</summary>
        public MalformedURLException(string message)
            : base(message)
        {
        }

        /// <summary>Creates an exception with a detail message and its cause.</summary>
        public MalformedURLException(string message, Exception cause)
            : base(message, cause)
        {
        }
    }
}
