// SAX parser interface.
// http://www.saxproject.org
// No warranty; no copyright -- use this as you will.
// $Id: Parser.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/Parser.java, commit 12a1d295).

using System;
using System.Globalization;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax
{
    /// <summary>
    /// Basic interface for SAX (Simple API for XML) parsers.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// This was the main event supplier interface for SAX1; it has
    /// been replaced in SAX2 by <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader">XMLReader</see>,
    /// which includes Namespace support and sophisticated configurability
    /// and extensibility.
    ///
    /// All SAX1 parsers must implement this basic interface: it allows
    /// applications to register handlers for different types of events
    /// and to initiate a parse from a URI, or a character stream.
    ///
    /// All SAX1 parsers must also implement a zero-argument constructor
    /// (though other constructors are also allowed).
    ///
    /// SAX1 parsers are reusable but not re-entrant: the application
    /// may reuse a parser object (possibly with a different input source)
    /// once the first parse has completed successfully, but it may not
    /// invoke the parse() methods recursively within a parse.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.EntityResolver"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DTDHandler"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ErrorHandler"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.HandlerBase"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.InputSource"/>
    [Obsolete("This interface has been replaced by the SAX2 <see cref=\"LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader\">XMLReader</see> interface, which includes Namespace support.")]
    public interface Parser
    {
        /// <summary>
        /// Allow an application to request a locale for errors and warnings.
        ///
        /// SAX parsers are not required to provide localisation for errors
        /// and warnings; if they cannot support the requested locale,
        /// however, they must throw a SAX exception.  Applications may
        /// not request a locale change in the middle of a parse.
        /// </summary>
        /// <param name="locale">A Java Locale object.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// Throws an exception
        ///            (using the previous or default locale) if the
        ///            requested locale is not supported.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXParseException"/>
        void SetLocale(CultureInfo locale);

        /// <summary>
        /// Allow an application to register a custom entity resolver.
        ///
        /// If the application does not register an entity resolver, the
        /// SAX parser will resolve system identifiers and open connections
        /// to entities itself (this is the default behaviour implemented in
        /// HandlerBase).
        ///
        /// Applications may register a new or different entity resolver
        /// in the middle of a parse, and the SAX parser must begin using
        /// the new resolver immediately.
        /// </summary>
        /// <param name="resolver">The object for resolving entities.</param>
        /// <seealso cref="EntityResolver"/>
        /// <seealso cref="HandlerBase"/>
        void SetEntityResolver(EntityResolver? resolver);

        /// <summary>
        /// Allow an application to register a DTD event handler.
        ///
        /// If the application does not register a DTD handler, all DTD
        /// events reported by the SAX parser will be silently
        /// ignored (this is the default behaviour implemented by
        /// HandlerBase).
        ///
        /// Applications may register a new or different
        /// handler in the middle of a parse, and the SAX parser must
        /// begin using the new handler immediately.
        /// </summary>
        /// <param name="handler">The DTD handler.</param>
        /// <seealso cref="DTDHandler"/>
        /// <seealso cref="HandlerBase"/>
        void SetDTDHandler(DTDHandler? handler);

        /// <summary>
        /// Allow an application to register a document event handler.
        ///
        /// If the application does not register a document handler, all
        /// document events reported by the SAX parser will be silently
        /// ignored (this is the default behaviour implemented by
        /// HandlerBase).
        ///
        /// Applications may register a new or different handler in the
        /// middle of a parse, and the SAX parser must begin using the new
        /// handler immediately.
        /// </summary>
        /// <param name="handler">The document handler.</param>
        /// <seealso cref="DocumentHandler"/>
        /// <seealso cref="HandlerBase"/>
        void SetDocumentHandler(DocumentHandler? handler);

        /// <summary>
        /// Allow an application to register an error event handler.
        ///
        /// If the application does not register an error event handler,
        /// all error events reported by the SAX parser will be silently
        /// ignored, except for fatalError, which will throw a SAXException
        /// (this is the default behaviour implemented by HandlerBase).
        ///
        /// Applications may register a new or different handler in the
        /// middle of a parse, and the SAX parser must begin using the new
        /// handler immediately.
        /// </summary>
        /// <param name="handler">The error handler.</param>
        /// <seealso cref="ErrorHandler"/>
        /// <seealso cref="SAXException"/>
        /// <seealso cref="HandlerBase"/>
        void SetErrorHandler(ErrorHandler? handler);

        /// <summary>
        /// Parse an XML document.
        ///
        /// The application can use this method to instruct the SAX parser
        /// to begin parsing an XML document from any valid input
        /// source (a character stream, a byte stream, or a URI).
        ///
        /// Applications may not invoke this method while a parse is in
        /// progress (they should create a new Parser instead for each
        /// additional XML document).  Once a parse is complete, an
        /// application may reuse the same Parser object, possibly with a
        /// different input source.
        /// </summary>
        /// <param name="source">
        /// The input source for the top-level of the
        ///        XML document.
        /// </param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// Any SAX exception, possibly
        ///            wrapping another exception.
        /// </exception>
        /// <exception cref="IOException">
        /// An IO exception from the parser,
        ///            possibly from a byte stream or character stream
        ///            supplied by the application.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.InputSource"/>
        /// <seealso cref="Parse"/>
        /// <seealso cref="SetEntityResolver"/>
        /// <seealso cref="SetDTDHandler"/>
        /// <seealso cref="SetDocumentHandler"/>
        /// <seealso cref="SetErrorHandler"/>
        void Parse(InputSource source);

        /// <summary>
        /// Parse an XML document from a system identifier (URI).
        ///
        /// This method is a shortcut for the common case of reading a
        /// document from a system identifier.  It is the exact
        /// equivalent of the following:
        ///
        /// <pre>
        /// parse(new InputSource(systemId));
        /// </pre>
        ///
        /// If the system identifier is a URL, it must be fully resolved
        /// by the application before it is passed to the parser.
        /// </summary>
        /// <param name="systemId">The system identifier (URI).</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// Any SAX exception, possibly
        ///            wrapping another exception.
        /// </exception>
        /// <exception cref="IOException">
        /// An IO exception from the parser,
        ///            possibly from a byte stream or character stream
        ///            supplied by the application.
        /// </exception>
        /// <seealso cref="Parse"/>
        void Parse(string systemId);
    }
}
