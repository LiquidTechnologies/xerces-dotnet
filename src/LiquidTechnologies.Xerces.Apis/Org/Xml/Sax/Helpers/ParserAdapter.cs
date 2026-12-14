// ParserAdapter.java - adapt a SAX1 Parser to a SAX2 XMLReader.
// http://www.saxproject.org
// Written by David Megginson
// NO WARRANTY!  This class is in the public domain.
// $Id: ParserAdapter.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/helpers/ParserAdapter.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers
{
    /// <summary>
    /// Adapt a SAX1 Parser as a SAX2 XMLReader.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// This class wraps a SAX1 <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser">Parser</see>
    /// and makes it act as a SAX2 <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader">XMLReader</see>,
    /// with feature, property, and Namespace support.  Note
    /// that it is not possible to report <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.SkippedEntity">skippedEntity</see> events, since SAX1 does not make that information available.
    ///
    /// This adapter does not test for duplicate Namespace-qualified
    /// attribute names.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.XMLReaderAdapter"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser"/>
    public class ParserAdapter : XMLReader, DocumentHandler
    {
        ////////////////////////////////////////////////////////////////////
        // Constructors.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Construct a new parser adapter.
        ///
        /// Use the "org.xml.sax.parser" property to locate the
        /// embedded SAX1 driver.
        /// </summary>
        /// <exception cref="SAXException">
        /// If the embedded driver
        ///            cannot be instantiated or if the
        ///            org.xml.sax.parser property is not specified.
        /// </exception>
        public ParserAdapter() : base()
        {

            string? driver = JavaSystem.GetProperty("org.xml.sax.parser");

            try {
                Setup(ParserFactory.MakeParser());
            } catch (TypeLoadException e1) {
                throw new
                SAXException("Cannot find SAX1 driver class " +
                         driver, e1);
            } catch (MissingMethodException e3) {
                throw new
                SAXException("SAX1 driver class " +
                         driver +
                         " loaded but cannot be instantiated", e3);
            } catch (MemberAccessException e2) {
                throw new
                SAXException("SAX1 driver class " +
                         driver +
                         " found but cannot be loaded", e2);
            } catch (InvalidCastException) {
                throw new
                SAXException("SAX1 driver class " +
                         driver +
                         " does not implement org.xml.sax.Parser");
            } catch (NullReferenceException) {
                throw new
                SAXException("System property org.xml.sax.parser not specified");
            }
        }

        /// <summary>
        /// Construct a new parser adapter.
        ///
        /// Note that the embedded parser cannot be changed once the
        /// adapter is created; to embed a different parser, allocate
        /// a new ParserAdapter.
        /// </summary>
        /// <param name="parser">The SAX1 parser to embed.</param>
        /// <exception cref="NullReferenceException">
        /// If the parser parameter
        ///            is null.
        /// </exception>
        public ParserAdapter(Parser parser) : base()
        {
            Setup(parser);
        }

        /// <summary>Internal setup method.</summary>
        /// <param name="parser">The embedded parser.</param>
        /// <exception cref="NullReferenceException">
        /// If the parser parameter
        ///            is null.
        /// </exception>
        private void Setup(Parser parser)
        {
            if (parser == null) {
                throw new
                NullReferenceException("Parser argument must not be null");
            }
            this.parser = parser;
            atts = new AttributesImpl();
            nsSupport = new NamespaceSupport();
            attAdapter = new AttributeListAdapter(this);
        }

        ////////////////////////////////////////////////////////////////////
        // Implementation of org.xml.sax.XMLReader.
        ////////////////////////////////////////////////////////////////////
        
        
        //
        // Internal constants for the sake of convenience.
        //
        private const string FEATURES = "http://xml.org/sax/features/";

        private const string NAMESPACES = FEATURES + "namespaces";

        private const string NAMESPACE_PREFIXES = FEATURES + "namespace-prefixes";

        private const string XMLNS_URIs = FEATURES + "xmlns-uris";

        /// <summary>
        /// Set a feature flag for the parser.
        ///
        /// The only features recognized are namespaces and
        /// namespace-prefixes.
        /// </summary>
        /// <param name="name">The feature name, as a complete URI.</param>
        /// <param name="value">The requested feature value.</param>
        /// <exception cref="SAXNotRecognizedException">
        /// If the feature
        ///            can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// If the feature
        ///            can't be assigned that value.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.SetFeature"/>
        public virtual void SetFeature(string name, bool value)
        {
            if (name.Equals(NAMESPACES, StringComparison.Ordinal)) {
                CheckNotParsing("feature", name);
                namespaces = value;
                if (!namespaces && !prefixes) {
                prefixes = true;
                }
            } else if (name.Equals(NAMESPACE_PREFIXES, StringComparison.Ordinal)) {
                CheckNotParsing("feature", name);
                prefixes = value;
                if (!prefixes && !namespaces) {
                namespaces = true;
                }
            } else if (name.Equals(XMLNS_URIs, StringComparison.Ordinal)) {
                CheckNotParsing("feature", name);
                uris = value;
            } else {
                throw new SAXNotRecognizedException("Feature: " + name);
            }
        }

        /// <summary>
        /// Check a parser feature flag.
        ///
        /// The only features recognized are namespaces and
        /// namespace-prefixes.
        /// </summary>
        /// <param name="name">The feature name, as a complete URI.</param>
        /// <returns>The current feature value.</returns>
        /// <exception cref="SAXNotRecognizedException">
        /// If the feature
        ///            value can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// If the
        ///            feature is not currently readable.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.SetFeature"/>
        public virtual bool GetFeature(string name)
        {
            if (name.Equals(NAMESPACES, StringComparison.Ordinal)) {
                return namespaces;
            } else if (name.Equals(NAMESPACE_PREFIXES, StringComparison.Ordinal)) {
                return prefixes;
            } else if (name.Equals(XMLNS_URIs, StringComparison.Ordinal)) {
                return uris;
            } else {
                throw new SAXNotRecognizedException("Feature: " + name);
            }
        }

        /// <summary>
        /// Set a parser property.
        ///
        /// No properties are currently recognized.
        /// </summary>
        /// <param name="name">The property name.</param>
        /// <param name="value">The property value.</param>
        /// <exception cref="SAXNotRecognizedException">
        /// If the property
        ///            value can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// If the property
        ///            can't be assigned that value.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.SetProperty"/>
        public virtual void SetProperty(string name, object? value)
        {
            throw new SAXNotRecognizedException("Property: " + name);
        }

        /// <summary>
        /// Get a parser property.
        ///
        /// No properties are currently recognized.
        /// </summary>
        /// <param name="name">The property name.</param>
        /// <returns>The property value.</returns>
        /// <exception cref="SAXNotRecognizedException">
        /// If the property
        ///            value can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// If the property
        ///            value is not currently readable.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.GetProperty"/>
        public virtual object GetProperty(string name)
        {
            throw new SAXNotRecognizedException("Property: " + name);
        }

        /// <summary>Return the current entity resolver.</summary>
        /// <returns>The current entity resolver, or null if none was supplied.</returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.EntityResolver"/>
        public virtual EntityResolver? EntityResolver
        {
            get
            {
                return entityResolver;
            }
            // <summary>Set the entity resolver.</summary>
            // <param name="resolver">The new entity resolver.</param>
            // <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.SetEntityResolver"/>
            set
            {
                entityResolver = value;
            }
        }

        /// <summary>Return the current DTD handler.</summary>
        /// <returns>the current DTD handler, or null if none was supplied</returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.EntityResolver"/>
        public virtual DTDHandler? DTDHandler
        {
            get
            {
                return dtdHandler;
            }
            // <summary>Set the DTD handler.</summary>
            // <param name="handler">the new DTD handler</param>
            // <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.SetEntityResolver"/>
            set
            {
                dtdHandler = value;
            }
        }

        /// <summary>Return the current content handler.</summary>
        /// <returns>The current content handler, or null if none was supplied.</returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.EntityResolver"/>
        public virtual ContentHandler? ContentHandler
        {
            get
            {
                return contentHandler;
            }
            // <summary>Set the content handler.</summary>
            // <param name="handler">the new content handler</param>
            // <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.SetEntityResolver"/>
            set
            {
                contentHandler = value;
            }
        }

        /// <summary>Return the current error handler.</summary>
        /// <returns>The current error handler, or null if none was supplied.</returns>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.EntityResolver"/>
        public virtual ErrorHandler? ErrorHandler
        {
            get
            {
                return errorHandler;
            }
            // <summary>Set the error handler.</summary>
            // <param name="handler">The new error handler.</param>
            // <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.SetEntityResolver"/>
            set
            {
                errorHandler = value;
            }
        }

        /// <summary>Parse an XML document.</summary>
        /// <param name="systemId">The absolute URL of the document.</param>
        /// <exception cref="IOException">
        /// If there is a problem reading
        ///            the raw content of the document.
        /// </exception>
        /// <exception cref="SAXException">
        /// If there is a problem
        ///            processing the document.
        /// </exception>
        /// <seealso cref="Parse"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser.Parse"/>
        public virtual void Parse(string systemId)
        {
            Parse(new InputSource(systemId));
        }

        /// <summary>Parse an XML document.</summary>
        /// <param name="input">An input source for the document.</param>
        /// <exception cref="IOException">
        /// If there is a problem reading
        ///            the raw content of the document.
        /// </exception>
        /// <exception cref="SAXException">
        /// If there is a problem
        ///            processing the document.
        /// </exception>
        /// <seealso cref="Parse"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser.Parse"/>
        public virtual void Parse(InputSource input)
        {
            if (parsing) {
                throw new SAXException("Parser is already in use");
            }
            SetupParser();
            parsing = true;
            try {
                parser.Parse(input);
            } finally {
                parsing = false;
            }
            parsing = false;
        }

        ////////////////////////////////////////////////////////////////////
        // Implementation of org.xml.sax.DocumentHandler.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Adapter implementation method; do not call.
        /// Adapt a SAX1 document locator event.
        /// </summary>
        /// <param name="locator">A document locator.</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.SetDocumentLocator"/>
        public virtual void SetDocumentLocator(Locator locator)
        {
            this.locator = locator;
            if (contentHandler != null) {
                contentHandler.SetDocumentLocator(locator);
            }
        }

        /// <summary>
        /// Adapter implementation method; do not call.
        /// Adapt a SAX1 start document event.
        /// </summary>
        /// <exception cref="SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.StartDocument"/>
        public virtual void StartDocument()
        {
            if (contentHandler != null) {
                contentHandler.StartDocument();
            }
        }

        /// <summary>
        /// Adapter implementation method; do not call.
        /// Adapt a SAX1 end document event.
        /// </summary>
        /// <exception cref="SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.EndDocument"/>
        public virtual void EndDocument()
        {
            if (contentHandler != null) {
                contentHandler.EndDocument();
            }
        }

        /// <summary>
        /// Adapter implementation method; do not call.
        /// Adapt a SAX1 startElement event.
        ///
        /// If necessary, perform Namespace processing.
        /// </summary>
        /// <param name="qName">The qualified (prefixed) name.</param>
        /// <param name="qAtts">The XML attribute list (with qnames).</param>
        /// <exception cref="SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        public virtual void StartElement(string qName, AttributeList qAtts)
        {
                        // These are exceptions from the
                        // first pass; they should be
                        // ignored if there's a second pass,
                        // but reported otherwise.
            ArrayList? exceptions = null;

                        // If we're not doing Namespace
                        // processing, dispatch this quickly.
            if (!namespaces) {
                if (contentHandler != null) {
                attAdapter.SetAttributeList(qAtts);
                contentHandler.StartElement("", "", qName.Intern(),
                                attAdapter);
                }
                return;
            }


                        // OK, we're doing Namespace processing.
            nsSupport.PushContext();
            int length = qAtts.Length;

                        // First pass:  handle NS decls
            for (int i = 0; i < length; i++) {
                string attQName = qAtts.GetName(i)!;

                if (!attQName.StartsWith("xmlns", StringComparison.Ordinal))
                continue;
                        // Could be a declaration...
                string prefix;
                int n = attQName.IndexOf(':');

                            // xmlns=...
                if (n == -1 && attQName.Length == 5) {
                prefix = "";
                } else if (n != 5) {
                // XML namespaces spec doesn't discuss "xmlnsf:oo"
                // (and similarly named) attributes ... at most, warn
                continue;
                } else      // xmlns:foo=...
                prefix = attQName.Substring(n+1);

                string value = qAtts.GetValue(i)!;
                if (!nsSupport.DeclarePrefix(prefix, value)) {
                ReportError("Illegal Namespace prefix: " + prefix);
                continue;
                }
                if (contentHandler != null)
                contentHandler.StartPrefixMapping(prefix, value);
            }

                        // Second pass: copy all relevant
                        // attributes into the SAX2 AttributeList
                        // using updated prefix bindings
            atts.Clear();
            for (int i = 0; i < length; i++) {
                string attQName = qAtts.GetName(i)!;
                string? type = qAtts.GetType(i);
                string? value = qAtts.GetValue(i);

                        // Declaration?
                if (attQName.StartsWith("xmlns", StringComparison.Ordinal)) {
                string? prefix;
                int n = attQName.IndexOf(':');

                if (n == -1 && attQName.Length == 5) {
                    prefix = "";
                } else if (n != 5) {
                    // XML namespaces spec doesn't discuss "xmlnsf:oo"
                    // (and similarly named) attributes ... ignore
                    prefix = null;
                } else {
                    prefix = attQName.Substring(6);
                }
                        // Yes, decl:  report or prune
                if (prefix != null) {
                    if (prefixes) {
                    if (uris)
                        // note funky case:  localname can be null
                        // when declaring the default prefix, and
                        // yet the uri isn't null.
                        atts.AddAttribute(NamespaceSupport.XMLNS, prefix,
                            attQName.Intern(), type, value);
                    else
                        atts.AddAttribute("", "",
                            attQName.Intern(), type, value);
                    }
                    continue;
                }
                }

                        // Not a declaration -- report
                try {
                string[] attName= ProcessName(attQName, true, true);
                atts.AddAttribute(attName[0], attName[1], attName[2],
                          type, value);
                } catch (SAXException e) {
                if (exceptions == null)
                    exceptions = new ArrayList();
                exceptions.Add(e);
                atts.AddAttribute("", attQName, attQName, type, value);
                }
            }

            // now handle the deferred exception reports
            if (exceptions != null && errorHandler != null) {
                for (int i = 0; i < exceptions.Count; i++)
                errorHandler.Error((SAXParseException)
                        (exceptions[i]));
            }

                        // OK, finally report the event.
            if (contentHandler != null) {
                string[] name= ProcessName(qName, false, false);
                contentHandler.StartElement(name[0], name[1], name[2], atts);
            }
        }

        /// <summary>
        /// Adapter implementation method; do not call.
        /// Adapt a SAX1 end element event.
        /// </summary>
        /// <param name="qName">The qualified (prefixed) name.</param>
        /// <exception cref="SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.EndElement"/>
        public virtual void EndElement(string qName)
        {
                        // If we're not doing Namespace
                        // processing, dispatch this quickly.
            if (!namespaces) {
                if (contentHandler != null) {
                contentHandler.EndElement("", "", qName.Intern());
                }
                return;
            }

                        // Split the name.
            string[] names= ProcessName(qName, false, false);
            if (contentHandler != null) {
                contentHandler.EndElement(names[0], names[1], names[2]);
                Enumeration prefixes = nsSupport.DeclaredPrefixes;
                while (prefixes.HasMoreElements()) {
                string prefix = (string)prefixes.NextElement()!;
                contentHandler.EndPrefixMapping(prefix);
                }
            }
            nsSupport.PopContext();
        }

        /// <summary>
        /// Adapter implementation method; do not call.
        /// Adapt a SAX1 characters event.
        /// </summary>
        /// <param name="ch">An array of characters.</param>
        /// <param name="start">The starting position in the array.</param>
        /// <param name="length">The number of characters to use.</param>
        /// <exception cref="SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.Characters"/>
        public virtual void Characters(char[] ch, int start, int length)
        {
            if (contentHandler != null) {
                contentHandler.Characters(ch, start, length);
            }
        }

        /// <summary>
        /// Adapter implementation method; do not call.
        /// Adapt a SAX1 ignorable whitespace event.
        /// </summary>
        /// <param name="ch">An array of characters.</param>
        /// <param name="start">The starting position in the array.</param>
        /// <param name="length">The number of characters to use.</param>
        /// <exception cref="SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.IgnorableWhitespace"/>
        public virtual void IgnorableWhitespace(char[] ch, int start, int length)
        {
            if (contentHandler != null) {
                contentHandler.IgnorableWhitespace(ch, start, length);
            }
        }

        /// <summary>
        /// Adapter implementation method; do not call.
        /// Adapt a SAX1 processing instruction event.
        /// </summary>
        /// <param name="target">The processing instruction target.</param>
        /// <param name="data">The remainder of the processing instruction</param>
        /// <exception cref="SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.ProcessingInstruction"/>
        public virtual void ProcessingInstruction(string target, string? data)
        {
            if (contentHandler != null) {
                contentHandler.ProcessingInstruction(target, data);
            }
        }

        ////////////////////////////////////////////////////////////////////
        // Internal utility methods.
        ////////////////////////////////////////////////////////////////////
        /// <summary>Initialize the parser before each run.</summary>
        private void SetupParser()
        {
            // catch an illegal "nonsense" state.
            if (!prefixes && !namespaces)
                throw new InvalidOperationException ();

            nsSupport.Reset();
            if (uris)
                nsSupport.IsNamespaceDeclUris = true;

            if (entityResolver != null) {
                parser.SetEntityResolver(entityResolver);
            }
            if (dtdHandler != null) {
                parser.SetDTDHandler(dtdHandler);
            }
            if (errorHandler != null) {
                parser.SetErrorHandler(errorHandler);
            }
            parser.SetDocumentHandler(this);
            locator = null;
        }

        /// <summary>
        /// Process a qualified (prefixed) name.
        ///
        /// If the name has an undeclared prefix, use only the qname
        /// and make an ErrorHandler.error callback in case the app is
        /// interested.
        /// </summary>
        /// <param name="qName">The qualified (prefixed) name.</param>
        /// <param name="isAttribute">true if this is an attribute name.</param>
        /// <returns>The name split into three parts.</returns>
        /// <exception cref="SAXException">
        /// The client may throw
        ///            an exception if there is an error callback.
        /// </exception>
        private string[] ProcessName(string qName, bool isAttribute, bool useException)
        {
            string[]? parts= nsSupport.ProcessName(qName, nameParts,
                                   isAttribute);
            if (parts == null) {
                if (useException)
                throw MakeException("Undeclared prefix: " + qName);
                ReportError("Undeclared prefix: " + qName);
                parts = new string[3];
                parts[0] = parts[1] = "";
                parts[2] = qName.Intern();
            }
            return parts;
        }

        /// <summary>Report a non-fatal error.</summary>
        /// <param name="message">The error message.</param>
        /// <exception cref="SAXException">
        /// The client may throw
        ///            an exception.
        /// </exception>
        internal virtual void ReportError(string message)
        {
            if (errorHandler != null)
                errorHandler.Error(MakeException(message));
        }

        /// <summary>Construct an exception for the current context.</summary>
        /// <param name="message">The error message.</param>
        private SAXParseException MakeException(string message)
        {
            if (locator != null) {
                return new SAXParseException(message, locator);
            } else {
                return new SAXParseException(message, null, null, -1, -1);
            }
        }

        /// <summary>
        /// Throw an exception if we are parsing.
        ///
        /// Use this method to detect illegal feature or
        /// property changes.
        /// </summary>
        /// <param name="type">The type of thing (feature or property).</param>
        /// <param name="name">The feature or property name.</param>
        /// <exception cref="SAXNotSupportedException">
        /// If a
        ///            document is currently being parsed.
        /// </exception>
        private void CheckNotParsing(string type, string name)
        {
            if (parsing) {
                throw new SAXNotSupportedException("Cannot change " +
                                   type + ' ' +
                                   name + " while parsing");

            }
        }

        ////////////////////////////////////////////////////////////////////
        // Internal state.
        ////////////////////////////////////////////////////////////////////
        private NamespaceSupport nsSupport = null!; // PORT: set by Setup(), called from the constructors

        private AttributeListAdapter attAdapter = null!; // PORT: set by Setup(), called from the constructors

        private bool parsing = false;

        private string[] nameParts = new string[3];

        private Parser parser = null!; // PORT: set by Setup(), called from the constructors

        private AttributesImpl atts = null!; // PORT: set by Setup(), called from the constructors

        // Features
        private bool namespaces = true;

        private bool prefixes = false;

        private bool uris = false;

        // Properties
        
        // Handlers
        internal Locator? locator;

        internal EntityResolver? entityResolver = null;

        internal DTDHandler? dtdHandler = null;

        internal ContentHandler? contentHandler = null;

        internal ErrorHandler? errorHandler = null;

        ////////////////////////////////////////////////////////////////////
        // Inner class to wrap an AttributeList when not doing NS proc.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Adapt a SAX1 AttributeList as a SAX2 Attributes object.
        ///
        /// This class is in the Public Domain, and comes with NO
        /// WARRANTY of any kind.
        ///
        /// This wrapper class is used only when Namespace support
        /// is disabled -- it provides pretty much a direct mapping
        /// from SAX1 to SAX2, except that names and types are
        /// interned whenever requested.
        /// </summary>
        // PORT: non-static inner class in Java - needs an explicit outer reference.
        internal sealed class AttributeListAdapter : Attributes
        {
            /// <summary>Construct a new adapter.</summary>
            private readonly ParserAdapter outer;

            internal AttributeListAdapter(ParserAdapter outer)
            {
                this.outer = outer;
            }

            /// <summary>
            /// Set the embedded AttributeList.
            ///
            /// This method must be invoked before any of the others
            /// can be used.
            /// </summary>
            /// <param name="The">SAX1 attribute list (with qnames).</param>
            internal void SetAttributeList(AttributeList qAtts)
            {
                this.qAtts = qAtts;
            }

            /// <summary>Return the length of the attribute list.</summary>
            /// <returns>The number of attributes in the list.</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes.Length"/>
            public int Length
            {
                get
                {
                    return qAtts.Length;
                }
            }

            /// <summary>Return the Namespace URI of the specified attribute.</summary>
            /// <param name="The">attribute's index.</param>
            /// <returns>Always the empty string.</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes.GetURI"/>
            public string GetURI(int i)
            {
                return "";
            }

            /// <summary>Return the local name of the specified attribute.</summary>
            /// <param name="The">attribute's index.</param>
            /// <returns>Always the empty string.</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes.LocalName"/>
            public string GetLocalName(int i)
            {
                return "";
            }

            /// <summary>Return the qualified (prefixed) name of the specified attribute.</summary>
            /// <param name="The">attribute's index.</param>
            /// <returns>The attribute's qualified name, internalized.</returns>
            public string GetQName(int i)
            {
                return qAtts.GetName(i)!.Intern();
            }

            /// <summary>Return the type of the specified attribute.</summary>
            /// <param name="The">attribute's index.</param>
            /// <returns>The attribute's type as an internalized string.</returns>
            public string GetType(int i)
            {
                return qAtts.GetType(i)!.Intern();
            }

            /// <summary>Return the value of the specified attribute.</summary>
            /// <param name="The">attribute's index.</param>
            /// <returns>The attribute's value.</returns>
            public string? GetValue(int i)
            {
                return qAtts.GetValue(i);
            }

            /// <summary>Look up an attribute index by Namespace name.</summary>
            /// <param name="uri">The Namespace URI or the empty string.</param>
            /// <param name="localName">The local name.</param>
            /// <returns>The attributes index, or -1 if none was found.</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes.GetIndex"/>
            public int GetIndex(string? uri, string localName)
            {
                return -1;
            }

            /// <summary>Look up an attribute index by qualified (prefixed) name.</summary>
            /// <param name="qName">The qualified name.</param>
            /// <returns>The attributes index, or -1 if none was found.</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes.GetIndex"/>
            public int GetIndex(string qName)
            {
                int max = outer.atts.Length;
                for (int i = 0; i < max; i++) {
                if (qAtts.GetName(i)!.Equals(qName, StringComparison.Ordinal)) {
                    return i;
                }
                }
                return -1;
            }

            /// <summary>Look up the type of an attribute by Namespace name.</summary>
            /// <param name="uri">The Namespace URI</param>
            /// <param name="localName">The local name.</param>
            /// <returns>The attribute's type as an internalized string.</returns>
            public string? GetType(string? uri, string localName)
            {
                return null;
            }

            /// <summary>Look up the type of an attribute by qualified (prefixed) name.</summary>
            /// <param name="qName">The qualified name.</param>
            /// <returns>The attribute's type as an internalized string.</returns>
            public string GetType(string qName)
            {
                return qAtts.GetType(qName)!.Intern();
            }

            /// <summary>Look up the value of an attribute by Namespace name.</summary>
            /// <param name="uri">The Namespace URI</param>
            /// <param name="localName">The local name.</param>
            /// <returns>The attribute's value.</returns>
            public string? GetValue(string? uri, string localName)
            {
                return null;
            }

            /// <summary>Look up the value of an attribute by qualified (prefixed) name.</summary>
            /// <param name="qName">The qualified name.</param>
            /// <returns>The attribute's value.</returns>
            public string? GetValue(string qName)
            {
                return qAtts.GetValue(qName);
            }

            private AttributeList qAtts = null!; // PORT: set by SetAttributeList() before use
        }
    }
}
