// XMLReader.java - read an XML document.
// http://www.saxproject.org
// Written by David Megginson
// NO WARRANTY!  This class is in the Public Domain.
// $Id: XMLReader.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/XMLReader.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax
{
    /// <summary>
    /// Interface for reading an XML document using callbacks.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// <strong>Note:</strong> despite its name, this interface does
    /// <em>not</em> extend the standard Java <see cref="TextReader">Reader</see>
    /// interface, because reading XML is a fundamentally different activity
    /// than reading character data.
    ///
    /// XMLReader is the interface that an XML parser's SAX2 driver must
    /// implement.  This interface allows an application to set and
    /// query features and properties in the parser, to register
    /// event handlers for document processing, and to initiate
    /// a document parse.
    ///
    /// All SAX interfaces are assumed to be synchronous: the
    /// <see cref="Parse">parse</see> methods must not return until parsing
    /// is complete, and readers must wait for an event-handler callback
    /// to return before reporting the next event.
    ///
    /// This interface replaces the (now deprecated) SAX 1.0 <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser">Parser</see> interface.  The XMLReader interface
    /// contains two important enhancements over the old Parser
    /// interface (as well as some minor ones):
    ///
    /// <ol>
    /// <li>it adds a standard way to query and set features and
    ///  properties; and</li>
    /// <li>it adds Namespace support, which is required for many
    ///  higher-level XML standards.</li>
    /// </ol>
    ///
    /// There are adapters available to convert a SAX1 Parser to
    /// a SAX2 XMLReader and vice-versa.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLFilter"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.ParserAdapter"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.XMLReaderAdapter"/>
    public interface XMLReader
    {
        ////////////////////////////////////////////////////////////////////
        // Configuration.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Look up the value of a feature flag.
        ///
        /// The feature name is any fully-qualified URI.  It is
        /// possible for an XMLReader to recognize a feature name but
        /// temporarily be unable to return its value.
        /// Some feature values may be available only in specific
        /// contexts, such as before, during, or after a parse.
        /// Also, some feature values may not be programmatically accessible.
        /// (In the case of an adapter for SAX1 <see cref="Parser"/>, there is no
        /// implementation-independent way to expose whether the underlying
        /// parser is performing validation, expanding external entities,
        /// and so forth.) 
        ///
        /// All XMLReaders are required to recognize the
        /// http://xml.org/sax/features/namespaces and the
        /// http://xml.org/sax/features/namespace-prefixes feature names.
        ///
        /// Typical usage is something like this:
        ///
        /// <pre>
        /// XMLReader r = new MySAXDriver();
        ///
        ///                         // try to activate validation
        /// try {
        ///   r.setFeature("http://xml.org/sax/features/validation", true);
        /// } catch (SAXException e) {
        ///   System.err.println("Cannot activate validation.");
        /// }
        ///
        ///                         // register event handlers
        /// r.setContentHandler(new MyContentHandler());
        /// r.setErrorHandler(new MyErrorHandler());
        ///
        ///                         // parse the first document
        /// try {
        ///   r.parse("http://www.foo.com/mydoc.xml");
        /// } catch (IOException e) {
        ///   System.err.println("I/O exception reading XML document");
        /// } catch (SAXException e) {
        ///   System.err.println("XML exception reading document.");
        /// }
        /// </pre>
        ///
        /// Implementors are free (and encouraged) to invent their own features,
        /// using names built on their own URIs.
        /// </summary>
        /// <param name="name">The feature name, which is a fully-qualified URI.</param>
        /// <returns>The current value of the feature (true or false).</returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the feature
        ///            value can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            XMLReader recognizes the feature name but
        ///            cannot determine its value at this time.
        /// </exception>
        /// <seealso cref="SetFeature"/>
        bool GetFeature(string name);

        /// <summary>
        /// Set the value of a feature flag.
        ///
        /// The feature name is any fully-qualified URI.  It is
        /// possible for an XMLReader to expose a feature value but
        /// to be unable to change the current value.
        /// Some feature values may be immutable or mutable only
        /// in specific contexts, such as before, during, or after
        /// a parse.
        ///
        /// All XMLReaders are required to support setting
        /// http://xml.org/sax/features/namespaces to true and
        /// http://xml.org/sax/features/namespace-prefixes to false.
        /// </summary>
        /// <param name="name">The feature name, which is a fully-qualified URI.</param>
        /// <param name="value">The requested value of the feature (true or false).</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the feature
        ///            value can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            XMLReader recognizes the feature name but
        ///            cannot set the requested value.
        /// </exception>
        /// <seealso cref="GetFeature"/>
        void SetFeature(string name, bool value);

        /// <summary>
        /// Look up the value of a property.
        ///
        /// The property name is any fully-qualified URI.  It is
        /// possible for an XMLReader to recognize a property name but
        /// temporarily be unable to return its value.
        /// Some property values may be available only in specific
        /// contexts, such as before, during, or after a parse.
        ///
        /// XMLReaders are not required to recognize any specific
        /// property names, though an initial core set is documented for
        /// SAX2.
        ///
        /// Implementors are free (and encouraged) to invent their own properties,
        /// using names built on their own URIs.
        /// </summary>
        /// <param name="name">The property name, which is a fully-qualified URI.</param>
        /// <returns>The current value of the property.</returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the property
        ///            value can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            XMLReader recognizes the property name but
        ///            cannot determine its value at this time.
        /// </exception>
        /// <seealso cref="SetProperty"/>
        object? GetProperty(string name);

        /// <summary>
        /// Set the value of a property.
        ///
        /// The property name is any fully-qualified URI.  It is
        /// possible for an XMLReader to recognize a property name but
        /// to be unable to change the current value.
        /// Some property values may be immutable or mutable only
        /// in specific contexts, such as before, during, or after
        /// a parse.
        ///
        /// XMLReaders are not required to recognize setting
        /// any specific property names, though a core set is defined by
        /// SAX2.
        ///
        /// This method is also the standard mechanism for setting
        /// extended handlers.
        /// </summary>
        /// <param name="name">The property name, which is a fully-qualified URI.</param>
        /// <param name="value">The requested value for the property.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the property
        ///            value can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            XMLReader recognizes the property name but
        ///            cannot set the requested value.
        /// </exception>
        void SetProperty(string name, object? value);

        /// <summary>Return the current entity resolver.</summary>
        /// <returns>
        /// The current entity resolver, or null if none
        ///         has been registered.
        /// </returns>
        /// <seealso cref="SetEntityResolver"/>
        EntityResolver? EntityResolver { get; set; }

        /// <summary>Return the current DTD handler.</summary>
        /// <returns>
        /// The current DTD handler, or null if none
        ///         has been registered.
        /// </returns>
        /// <seealso cref="SetDTDHandler"/>
        DTDHandler? DTDHandler { get; set; }

        /// <summary>Return the current content handler.</summary>
        /// <returns>
        /// The current content handler, or null if none
        ///         has been registered.
        /// </returns>
        /// <seealso cref="SetContentHandler"/>
        ContentHandler? ContentHandler { get; set; }

        /// <summary>Return the current error handler.</summary>
        /// <returns>
        /// The current error handler, or null if none
        ///         has been registered.
        /// </returns>
        /// <seealso cref="SetErrorHandler"/>
        ErrorHandler? ErrorHandler { get; set; }

        ////////////////////////////////////////////////////////////////////
        // Parsing.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Parse an XML document.
        ///
        /// The application can use this method to instruct the XML
        /// reader to begin parsing an XML document from any valid input
        /// source (a character stream, a byte stream, or a URI).
        ///
        /// Applications may not invoke this method while a parse is in
        /// progress (they should create a new XMLReader instead for each
        /// nested XML document).  Once a parse is complete, an
        /// application may reuse the same XMLReader object, possibly with a
        /// different input source.
        /// Configuration of the XMLReader object (such as handler bindings and
        /// values established for feature flags and properties) is unchanged
        /// by completion of a parse, unless the definition of that aspect of
        /// the configuration explicitly specifies other behavior.
        /// (For example, feature flags or properties exposing
        /// characteristics of the document being parsed.)
        ///
        ///
        /// During the parse, the XMLReader will provide information
        /// about the XML document through the registered event
        /// handlers.
        ///
        /// This method is synchronous: it will not return until parsing
        /// has ended.  If a client application wants to terminate
        /// parsing early, it should throw an exception.
        /// </summary>
        /// <param name="input">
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
        /// <seealso cref="SetContentHandler"/>
        /// <seealso cref="SetErrorHandler"/>
        void Parse(InputSource input);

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
