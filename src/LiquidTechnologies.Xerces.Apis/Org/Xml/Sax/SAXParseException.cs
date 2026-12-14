// SAX exception class.
// http://www.saxproject.org
// No warranty; no copyright -- use this as you will.
// $Id: SAXParseException.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/SAXParseException.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax
{
    /// <summary>
    /// Encapsulate an XML parse error or warning.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// This exception may include information for locating the error
    /// in the original XML document, as if it came from a <see cref="Locator"/>
    /// object.  Note that although the application
    /// will receive a SAXParseException as the argument to the handlers
    /// in the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ErrorHandler">ErrorHandler</see> interface,
    /// the application is not actually required to throw the exception;
    /// instead, it can simply read the information in it and take a
    /// different action.
    ///
    /// Since this exception is a subclass of <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">SAXException</see>, it inherits the ability to wrap another exception.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ErrorHandler"/>
    public class SAXParseException : SAXException
    {
        //////////////////////////////////////////////////////////////////////
        // Constructors.
        //////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Create a new SAXParseException from a message and a Locator.
        ///
        /// This constructor is especially useful when an application is
        /// creating its own exception from within a <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler">ContentHandler</see> callback.
        /// </summary>
        /// <param name="message">The error or warning message.</param>
        /// <param name="locator">
        /// The locator object for the error or warning (may be
        ///        null).
        /// </param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator"/>
        public SAXParseException(string? message, Locator? locator) : base(message)
        {
            if (locator != null) {
                Init(locator.PublicId, locator.SystemId,
                 locator.LineNumber, locator.ColumnNumber);
            } else {
                Init(null, null, -1, -1);
            }
        }

        /// <summary>
        /// Wrap an existing exception in a SAXParseException.
        ///
        /// This constructor is especially useful when an application is
        /// creating its own exception from within a <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler">ContentHandler</see> callback, and needs to wrap an existing exception that is not a
        /// subclass of <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">SAXException</see>.
        /// </summary>
        /// <param name="message">
        /// The error or warning message, or null to
        ///                use the message from the embedded exception.
        /// </param>
        /// <param name="locator">
        /// The locator object for the error or warning (may be
        ///        null).
        /// </param>
        /// <param name="e">Any exception.</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator"/>
        public SAXParseException(string? message, Locator? locator, Exception? e) : base(message, e)
        {
            if (locator != null) {
                Init(locator.PublicId, locator.SystemId,
                 locator.LineNumber, locator.ColumnNumber);
            } else {
                Init(null, null, -1, -1);
            }
        }

        /// <summary>
        /// Create a new SAXParseException.
        ///
        /// This constructor is most useful for parser writers.
        ///
        /// All parameters except the message are as if
        /// they were provided by a <see cref="Locator"/>.  For example, if the
        /// system identifier is a URL (including relative filename), the
        /// caller must resolve it fully before creating the exception.
        /// </summary>
        /// <param name="message">The error or warning message.</param>
        /// <param name="publicId">
        /// The public identifier of the entity that generated
        ///                 the error or warning.
        /// </param>
        /// <param name="systemId">
        /// The system identifier of the entity that generated
        ///                 the error or warning.
        /// </param>
        /// <param name="lineNumber">
        /// The line number of the end of the text that
        ///                   caused the error or warning.
        /// </param>
        /// <param name="columnNumber">
        /// The column number of the end of the text that
        ///                     cause the error or warning.
        /// </param>
        public SAXParseException(string? message, string? publicId, string? systemId, int lineNumber, int columnNumber) : base(message)
        {
            Init(publicId, systemId, lineNumber, columnNumber);
        }

        /// <summary>
        /// Create a new SAXParseException with an embedded exception.
        ///
        /// This constructor is most useful for parser writers who
        /// need to wrap an exception that is not a subclass of
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">SAXException</see>.
        ///
        /// All parameters except the message and exception are as if
        /// they were provided by a <see cref="Locator"/>.  For example, if the
        /// system identifier is a URL (including relative filename), the
        /// caller must resolve it fully before creating the exception.
        /// </summary>
        /// <param name="message">
        /// The error or warning message, or null to use
        ///                the message from the embedded exception.
        /// </param>
        /// <param name="publicId">
        /// The public identifier of the entity that generated
        ///                 the error or warning.
        /// </param>
        /// <param name="systemId">
        /// The system identifier of the entity that generated
        ///                 the error or warning.
        /// </param>
        /// <param name="lineNumber">
        /// The line number of the end of the text that
        ///                   caused the error or warning.
        /// </param>
        /// <param name="columnNumber">
        /// The column number of the end of the text that
        ///                     cause the error or warning.
        /// </param>
        /// <param name="e">Another exception to embed in this one.</param>
        public SAXParseException(string? message, string? publicId, string? systemId, int lineNumber, int columnNumber, Exception? e) : base(message, e)
        {
            Init(publicId, systemId, lineNumber, columnNumber);
        }

        /// <summary>Internal initialization method.</summary>
        /// <param name="publicId">
        /// The public identifier of the entity which generated the exception,
        ///        or null.
        /// </param>
        /// <param name="systemId">
        /// The system identifier of the entity which generated the exception,
        ///        or null.
        /// </param>
        /// <param name="lineNumber">The line number of the error, or -1.</param>
        /// <param name="columnNumber">The column number of the error, or -1.</param>
        private void Init(string? publicId, string? systemId, int lineNumber, int columnNumber)
        {
            this.publicId = publicId;
            this.systemId = systemId;
            this.lineNumber = lineNumber;
            this.columnNumber = columnNumber;
        }

        /// <summary>Get the public identifier of the entity where the exception occurred.</summary>
        /// <returns>
        /// A string containing the public identifier, or null
        ///         if none is available.
        /// </returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator.PublicId"/>
        public virtual string? PublicId
        {
            get
            {
                return this.publicId;
            }
        }

        /// <summary>
        /// Get the system identifier of the entity where the exception occurred.
        ///
        /// If the system identifier is a URL, it will have been resolved
        /// fully.
        /// </summary>
        /// <returns>
        /// A string containing the system identifier, or null
        ///         if none is available.
        /// </returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator.SystemId"/>
        public virtual string? SystemId
        {
            get
            {
                return this.systemId;
            }
        }

        /// <summary>
        /// The line number of the end of the text where the exception occurred.
        ///
        /// The first line is line 1.
        /// </summary>
        /// <returns>
        /// An integer representing the line number, or -1
        ///         if none is available.
        /// </returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator.LineNumber"/>
        public virtual int LineNumber
        {
            get
            {
                return this.lineNumber;
            }
        }

        /// <summary>
        /// The column number of the end of the text where the exception occurred.
        ///
        /// The first column in a line is position 1.
        /// </summary>
        /// <returns>
        /// An integer representing the column number, or -1
        ///         if none is available.
        /// </returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Locator.ColumnNumber"/>
        public virtual int ColumnNumber
        {
            get
            {
                return this.columnNumber;
            }
        }

        //////////////////////////////////////////////////////////////////////
        // Internal state.
        //////////////////////////////////////////////////////////////////////
        /// <seealso cref="PublicId"/>
        private string? publicId;

        /// <seealso cref="SystemId"/>
        private string? systemId;

        /// <seealso cref="LineNumber"/>
        private int lineNumber;

        /// <seealso cref="ColumnNumber"/>
        private int columnNumber;
    }
}
