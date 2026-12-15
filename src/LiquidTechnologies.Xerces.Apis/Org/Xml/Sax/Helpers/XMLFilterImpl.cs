// XMLFilterImpl.java - base SAX2 filter implementation.
// http://www.saxproject.org
// Written by David Megginson
// NO WARRANTY!  This class is in the Public Domain.
// $Id: XMLFilterImpl.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/helpers/XMLFilterImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers
{
    /// <summary>
    /// Base class for deriving an XML filter.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// This class is designed to sit between an <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader">XMLReader</see> and the client application's event handlers.  By default, it
    /// does nothing but pass requests up to the reader and events
    /// on to the handlers unmodified, but subclasses can override
    /// specific methods to modify the event stream or the configuration
    /// requests as they pass through.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLFilter"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.EntityResolver"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DTDHandler"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ErrorHandler"/>
    public class XMLFilterImpl : XMLFilter, EntityResolver, DTDHandler, ContentHandler, ErrorHandler
    {
        ////////////////////////////////////////////////////////////////////
        // Constructors.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Construct an empty XML filter, with no parent.
        ///
        /// This filter will have no parent: you must assign a parent
        /// before you start a parse or do any configuration with
        /// setFeature or setProperty, unless you use this as a pure event
        /// consumer rather than as an <see cref="XMLReader"/>.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.SetFeature"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.SetProperty"/>
        /// <seealso cref="SetParent"/>
        public XMLFilterImpl() : base()
        {
        }

        /// <summary>Construct an XML filter with the specified parent.</summary>
        /// <seealso cref="SetParent"/>
        /// <seealso cref="Parent"/>
        public XMLFilterImpl(XMLReader parent) : base()
        {
            Parent = parent;
        }

        /// <summary>Get the parent reader.</summary>
        /// <returns>The parent XML reader, or null if none is set.</returns>
        /// <seealso cref="SetParent"/>
        public virtual XMLReader? Parent
        {
            get
            {
                return parent;
            }
            // <summary>
            // Set the parent reader.
            //
            // This is the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader">XMLReader</see> from which
            // this filter will obtain its events and to which it will pass its
            // configuration requests.  The parent may itself be another filter.
            //
            // If there is no parent reader set, any attempt to parse
            // or to set or get a feature or property will fail.
            // </summary>
            // <param name="parent">The parent XML reader.</param>
            // <seealso cref="Parent"/>
            set
            {
                this.parent = value;
            }
        }

        ////////////////////////////////////////////////////////////////////
        // Implementation of org.xml.sax.XMLReader.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Set the value of a feature.
        ///
        /// This will always fail if the parent is null.
        /// </summary>
        /// <param name="name">The feature name.</param>
        /// <param name="value">The requested feature value.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the feature
        ///            value can't be assigned or retrieved from the parent.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            parent recognizes the feature name but
        ///            cannot set the requested value.
        /// </exception>
        public virtual void SetFeature(string name, bool value)
        {
            if (parent != null) {
                parent.SetFeature(name, value);
            } else {
                throw new SAXNotRecognizedException("Feature: " + name);
            }
        }

        /// <summary>
        /// Look up the value of a feature.
        ///
        /// This will always fail if the parent is null.
        /// </summary>
        /// <param name="name">The feature name.</param>
        /// <returns>The current value of the feature.</returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the feature
        ///            value can't be assigned or retrieved from the parent.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            parent recognizes the feature name but
        ///            cannot determine its value at this time.
        /// </exception>
        public virtual bool GetFeature(string name)
        {
            if (parent != null) {
                return parent.GetFeature(name);
            } else {
                throw new SAXNotRecognizedException("Feature: " + name);
            }
        }

        /// <summary>
        /// Set the value of a property.
        ///
        /// This will always fail if the parent is null.
        /// </summary>
        /// <param name="name">The property name.</param>
        /// <param name="value">The requested property value.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the property
        ///            value can't be assigned or retrieved from the parent.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            parent recognizes the property name but
        ///            cannot set the requested value.
        /// </exception>
        public virtual void SetProperty(string name, object? value)
        {
            if (parent != null) {
                parent.SetProperty(name, value);
            } else {
                throw new SAXNotRecognizedException("Property: " + name);
            }
        }

        /// <summary>Look up the value of a property.</summary>
        /// <param name="name">The property name.</param>
        /// <returns>The current value of the property.</returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the property
        ///            value can't be assigned or retrieved from the parent.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            parent recognizes the property name but
        ///            cannot determine its value at this time.
        /// </exception>
        public virtual object? GetProperty(string name)
        {
            if (parent != null) {
                return parent.GetProperty(name);
            } else {
                throw new SAXNotRecognizedException("Property: " + name);
            }
        }

        /// <summary>Get the current entity resolver.</summary>
        /// <returns>The current entity resolver, or null if none was set.</returns>
        public virtual EntityResolver? EntityResolver
        {
            get
            {
                return entityResolver;
            }
            // <summary>Set the entity resolver.</summary>
            // <param name="resolver">The new entity resolver.</param>
            set
            {
                entityResolver = value;
            }
        }

        /// <summary>Get the current DTD event handler.</summary>
        /// <returns>The current DTD handler, or null if none was set.</returns>
        public virtual DTDHandler? DTDHandler
        {
            get
            {
                return dtdHandler;
            }
            // <summary>Set the DTD event handler.</summary>
            // <param name="handler">the new DTD handler</param>
            set
            {
                dtdHandler = value;
            }
        }

        /// <summary>Get the content event handler.</summary>
        /// <returns>The current content handler, or null if none was set.</returns>
        public virtual ContentHandler? ContentHandler
        {
            get
            {
                return contentHandler;
            }
            // <summary>Set the content event handler.</summary>
            // <param name="handler">the new content handler</param>
            set
            {
                contentHandler = value;
            }
        }

        /// <summary>Get the current error event handler.</summary>
        /// <returns>The current error handler, or null if none was set.</returns>
        public virtual ErrorHandler? ErrorHandler
        {
            get
            {
                return errorHandler;
            }
            // <summary>Set the error event handler.</summary>
            // <param name="handler">the new error handler</param>
            set
            {
                errorHandler = value;
            }
        }

        /// <summary>Parse a document.</summary>
        /// <param name="input">The input source for the document entity.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// Any SAX exception, possibly
        ///            wrapping another exception.
        /// </exception>
        /// <exception cref="IOException">
        /// An IO exception from the parser,
        ///            possibly from a byte stream or character stream
        ///            supplied by the application.
        /// </exception>
        public virtual void Parse(InputSource input)
        {
            SetupParse();
            parent!.Parse(input);
        }

        /// <summary>Parse a document.</summary>
        /// <param name="systemId">The system identifier as a fully-qualified URI.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// Any SAX exception, possibly
        ///            wrapping another exception.
        /// </exception>
        /// <exception cref="IOException">
        /// An IO exception from the parser,
        ///            possibly from a byte stream or character stream
        ///            supplied by the application.
        /// </exception>
        public virtual void Parse(string systemId)
        {
            Parse(new InputSource(systemId));
        }

        ////////////////////////////////////////////////////////////////////
        // Implementation of org.xml.sax.EntityResolver.
        ////////////////////////////////////////////////////////////////////
        /// <summary>Filter an external entity resolution.</summary>
        /// <param name="publicId">The entity's public identifier, or null.</param>
        /// <param name="systemId">The entity's system identifier.</param>
        /// <returns>A new InputSource or null for the default.</returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        /// <exception cref="IOException">
        /// The client may throw an
        ///            I/O-related exception while obtaining the
        ///            new InputSource.
        /// </exception>
        public virtual InputSource? ResolveEntity(string? publicId, string? systemId)
        {
            if (entityResolver != null) {
                return entityResolver.ResolveEntity(publicId, systemId);
            } else {
                return null;
            }
        }

        ////////////////////////////////////////////////////////////////////
        // Implementation of org.xml.sax.DTDHandler.
        ////////////////////////////////////////////////////////////////////
        /// <summary>Filter a notation declaration event.</summary>
        /// <param name="name">The notation name.</param>
        /// <param name="publicId">The notation's public identifier, or null.</param>
        /// <param name="systemId">The notation's system identifier, or null.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void NotationDecl(string name, string? publicId, string? systemId)
        {
            if (dtdHandler != null) {
                dtdHandler.NotationDecl(name, publicId, systemId);
            }
        }

        /// <summary>Filter an unparsed entity declaration event.</summary>
        /// <param name="name">The entity name.</param>
        /// <param name="publicId">The entity's public identifier, or null.</param>
        /// <param name="systemId">The entity's system identifier, or null.</param>
        /// <param name="notationName">The name of the associated notation.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void UnparsedEntityDecl(string name, string? publicId, string? systemId, string notationName)
        {
            if (dtdHandler != null) {
                dtdHandler.UnparsedEntityDecl(name, publicId, systemId,
                              notationName);
            }
        }

        ////////////////////////////////////////////////////////////////////
        // Implementation of org.xml.sax.ContentHandler.
        ////////////////////////////////////////////////////////////////////
        /// <summary>Filter a new document locator event.</summary>
        /// <param name="locator">The document locator.</param>
        public virtual void SetDocumentLocator(Locator locator)
        {
            this.locator = locator;
            if (contentHandler != null) {
                contentHandler.SetDocumentLocator(locator);
            }
        }

        /// <summary>Filter a start document event.</summary>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void StartDocument()
        {
            if (contentHandler != null) {
                contentHandler.StartDocument();
            }
        }

        /// <summary>Filter an end document event.</summary>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void EndDocument()
        {
            if (contentHandler != null) {
                contentHandler.EndDocument();
            }
        }

        /// <summary>Filter a start Namespace prefix mapping event.</summary>
        /// <param name="prefix">The Namespace prefix.</param>
        /// <param name="uri">The Namespace URI.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void StartPrefixMapping(string prefix, string uri)
        {
            if (contentHandler != null) {
                contentHandler.StartPrefixMapping(prefix, uri);
            }
        }

        /// <summary>Filter an end Namespace prefix mapping event.</summary>
        /// <param name="prefix">The Namespace prefix.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void EndPrefixMapping(string prefix)
        {
            if (contentHandler != null) {
                contentHandler.EndPrefixMapping(prefix);
            }
        }

        /// <summary>Filter a start element event.</summary>
        /// <param name="uri">The element's Namespace URI, or the empty string.</param>
        /// <param name="localName">The element's local name, or the empty string.</param>
        /// <param name="qName">
        /// The element's qualified (prefixed) name, or the empty
        ///        string.
        /// </param>
        /// <param name="atts">The element's attributes.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void StartElement(string uri, string localName, string qName, Attributes atts)
        {
            if (contentHandler != null) {
                contentHandler.StartElement(uri, localName, qName, atts);
            }
        }

        /// <summary>Filter an end element event.</summary>
        /// <param name="uri">The element's Namespace URI, or the empty string.</param>
        /// <param name="localName">The element's local name, or the empty string.</param>
        /// <param name="qName">
        /// The element's qualified (prefixed) name, or the empty
        ///        string.
        /// </param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void EndElement(string uri, string localName, string qName)
        {
            if (contentHandler != null) {
                contentHandler.EndElement(uri, localName, qName);
            }
        }

        /// <summary>Filter a character data event.</summary>
        /// <param name="ch">An array of characters.</param>
        /// <param name="start">The starting position in the array.</param>
        /// <param name="length">The number of characters to use from the array.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void Characters(char[] ch, int start, int length)
        {
            if (contentHandler != null) {
                contentHandler.Characters(ch, start, length);
            }
        }

        /// <summary>Filter an ignorable whitespace event.</summary>
        /// <param name="ch">An array of characters.</param>
        /// <param name="start">The starting position in the array.</param>
        /// <param name="length">The number of characters to use from the array.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void IgnorableWhitespace(char[] ch, int start, int length)
        {
            if (contentHandler != null) {
                contentHandler.IgnorableWhitespace(ch, start, length);
            }
        }

        /// <summary>Filter a processing instruction event.</summary>
        /// <param name="target">The processing instruction target.</param>
        /// <param name="data">The text following the target.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void ProcessingInstruction(string target, string? data)
        {
            if (contentHandler != null) {
                contentHandler.ProcessingInstruction(target, data);
            }
        }

        /// <summary>Filter a skipped entity event.</summary>
        /// <param name="name">The name of the skipped entity.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void SkippedEntity(string name)
        {
            if (contentHandler != null) {
                contentHandler.SkippedEntity(name);
            }
        }

        ////////////////////////////////////////////////////////////////////
        // Implementation of org.xml.sax.ErrorHandler.
        ////////////////////////////////////////////////////////////////////
        /// <summary>Filter a warning event.</summary>
        /// <param name="e">The warning as an exception.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void Warning(SAXParseException e)
        {
            if (errorHandler != null) {
                errorHandler.Warning(e);
            }
        }

        /// <summary>Filter an error event.</summary>
        /// <param name="e">The error as an exception.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void Error(SAXParseException e)
        {
            if (errorHandler != null) {
                errorHandler.Error(e);
            }
        }

        /// <summary>Filter a fatal error event.</summary>
        /// <param name="e">The error as an exception.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may throw
        ///            an exception during processing.
        /// </exception>
        public virtual void FatalError(SAXParseException e)
        {
            if (errorHandler != null) {
                errorHandler.FatalError(e);
            }
        }

        ////////////////////////////////////////////////////////////////////
        // Internal methods.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Set up before a parse.
        ///
        /// Before every parse, check whether the parent is
        /// non-null, and re-register the filter for all of the
        /// events.
        /// </summary>
        private void SetupParse()
        {
            if (parent == null) {
                throw new NullReferenceException("No parent for filter");
            }
            parent.EntityResolver = this;
            parent.DTDHandler = this;
            parent.ContentHandler = this;
            parent.ErrorHandler = this;
        }

        ////////////////////////////////////////////////////////////////////
        // Internal state.
        ////////////////////////////////////////////////////////////////////
        private XMLReader? parent = null;

        private Locator? locator = null;

        private EntityResolver? entityResolver = null;

        private DTDHandler? dtdHandler = null;

        private ContentHandler? contentHandler = null;

        private ErrorHandler? errorHandler = null;
    }
}
