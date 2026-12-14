// SAX exception class.
// http://www.saxproject.org
// No warranty; no copyright -- use this as you will.
// $Id: SAXException.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/SAXException.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax
{
    /// <summary>
    /// Encapsulate a general SAX error or warning.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// This class can contain basic error or warning information from
    /// either the XML parser or the application: a parser writer or
    /// application writer can subclass it to provide additional
    /// functionality.  SAX handlers may throw this exception or
    /// any exception subclassed from it.
    ///
    /// If the application needs to pass through other types of
    /// exceptions, it must wrap those exceptions in a SAXException
    /// or an exception derived from a SAXException.
    ///
    /// If the parser or application needs to include information about a
    /// specific location in an XML document, it should use the
    /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXParseException">SAXParseException</see> subclass.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXParseException"/>
    public class SAXException : Exception
    {
        /// <summary>Create a new SAXException.</summary>
        public SAXException() : base()
        {
            this.message = null;
            this.exception = null;
        }

        /// <summary>Create a new SAXException.</summary>
        /// <param name="message">The error or warning message.</param>
        public SAXException(string? message) : base(message)
        {
            this.message = message;
            this.exception = null;
        }

        /// <summary>
        /// Create a new SAXException wrapping an existing exception.
        ///
        /// The existing exception will be embedded in the new
        /// one, and its message will become the default message for
        /// the SAXException.
        /// </summary>
        /// <param name="e">The exception to be wrapped in a SAXException.</param>
        public SAXException(Exception? e) : base(null, e)
        {
            this.message = null;
            this.exception = e;
        }

        /// <summary>
        /// Create a new SAXException from an existing exception.
        ///
        /// The existing exception will be embedded in the new
        /// one, but the new exception will have its own message.
        /// </summary>
        /// <param name="message">The detail message.</param>
        /// <param name="e">The exception to be wrapped in a SAXException.</param>
        public SAXException(string? message, Exception? e) : base(message, e)
        {
            this.message = message;
            this.exception = e;
        }

        /// <summary>
        /// Return a detail message for this exception.
        ///
        /// If there is an embedded exception, and if the SAXException
        /// has no detail message of its own, this method will return
        /// the detail message from the embedded exception.
        /// </summary>
        /// <returns>The error or warning message.</returns>
        public override string? Message
        {
            get
            {
                // PORT: .NET Exception.Message is never null, so the Java test of
                // super.getMessage() uses the message passed to the constructor instead.
                if (message == null && exception != null) {
                    return exception.Message;
                } else {
                    return message;
                }
            }
        }

        /// <summary>Return the embedded exception, if any.</summary>
        /// <returns>The embedded exception, or null if there is none.</returns>
        public virtual Exception? Exception
        {
            get
            {
                return exception;
            }
        }

        /// <summary>Override toString to pick up any embedded exception.</summary>
        /// <returns>A string representation of this exception.</returns>
        public override string ToString()
        {
            if (exception != null) {
                return exception.ToString();
            } else {
                return base.ToString();
            }
        }

        //////////////////////////////////////////////////////////////////////
        // Internal state.
        //////////////////////////////////////////////////////////////////////
        private Exception? exception;

        // PORT: the constructor's message (may be null, unlike Exception.Message).
        private readonly string? message;
    }
}
