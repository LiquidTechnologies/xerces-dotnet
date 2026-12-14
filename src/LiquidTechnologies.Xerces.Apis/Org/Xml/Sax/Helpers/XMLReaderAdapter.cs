// XMLReaderAdapter.java - adapt an SAX2 XMLReader to a SAX1 Parser
// http://www.saxproject.org
// Written by David Megginson
// NO WARRANTY!  This class is in the public domain.
// $Id: XMLReaderAdapter.java 226184 2005-04-08 10:53:24Z neeraj $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/xml/sax/helpers/XMLReaderAdapter.java, commit 12a1d295).

using System;
using System.Globalization;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers
{
    /// <summary>
    /// Adapt a SAX2 XMLReader as a SAX1 Parser.
    ///
    /// <blockquote>
    /// <em>This module, both source code and documentation, is in the
    /// Public Domain, and comes with <strong>NO WARRANTY</strong>.</em>
    /// See <a href='http://www.saxproject.org'>http://www.saxproject.org</a>
    /// for further information.
    /// </blockquote>
    ///
    /// This class wraps a SAX2 <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader">XMLReader</see>
    /// and makes it act as a SAX1 <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser">Parser</see>.  The XMLReader
    /// must support a true value for the
    /// http://xml.org/sax/features/namespace-prefixes property or parsing will fail
    /// with a <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">SAXException</see>; if the XMLReader
    /// supports a false value for the http://xml.org/sax/features/namespaces
    /// property, that will also be used to improve efficiency.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser"/>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader"/>
    public class XMLReaderAdapter : Parser, ContentHandler
    {
        ////////////////////////////////////////////////////////////////////
        // Constructor.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Create a new adapter.
        ///
        /// Use the "org.xml.sax.driver" property to locate the SAX2
        /// driver to embed.
        /// </summary>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// If the embedded driver
        ///            cannot be instantiated or if the
        ///            org.xml.sax.driver property is not specified.
        /// </exception>
        public XMLReaderAdapter()
        {
            Setup(XMLReaderFactory.CreateXMLReader());
        }

        /// <summary>
        /// Create a new adapter.
        ///
        /// Create a new adapter, wrapped around a SAX2 XMLReader.
        /// The adapter will make the XMLReader act like a SAX1
        /// Parser.
        /// </summary>
        /// <param name="xmlReader">The SAX2 XMLReader to wrap.</param>
        /// <exception cref="NullReferenceException">If the argument is null.</exception>
        public XMLReaderAdapter(XMLReader xmlReader)
        {
            Setup(xmlReader);
        }

        /// <summary>Internal setup.</summary>
        /// <param name="xmlReader">The embedded XMLReader.</param>
        private void Setup(XMLReader xmlReader)
        {
            if (xmlReader == null) {
                throw new NullReferenceException("XMLReader must not be null");
            }
            this.xmlReader = xmlReader;
            qAtts = new AttributesAdapter();
        }

        ////////////////////////////////////////////////////////////////////
        // Implementation of org.xml.sax.Parser.
        ////////////////////////////////////////////////////////////////////
        /// <summary>
        /// Set the locale for error reporting.
        ///
        /// This is not supported in SAX2, and will always throw
        /// an exception.
        /// </summary>
        /// <param name="locale">the locale for error reporting.</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser.SetLocale"/>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">Thrown unless overridden.</exception>
        public virtual void SetLocale(CultureInfo locale)
        {
            throw new SAXNotSupportedException("setLocale not supported");
        }

        /// <summary>Register the entity resolver.</summary>
        /// <param name="resolver">The new resolver.</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser.SetEntityResolver"/>
        public virtual void SetEntityResolver(EntityResolver? resolver)
        {
            xmlReader.EntityResolver = resolver;
        }

        /// <summary>Register the DTD event handler.</summary>
        /// <param name="handler">The new DTD event handler.</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser.SetDTDHandler"/>
        public virtual void SetDTDHandler(DTDHandler? handler)
        {
            xmlReader.DTDHandler = handler;
        }

        /// <summary>
        /// Register the SAX1 document event handler.
        ///
        /// Note that the SAX1 document handler has no Namespace
        /// support.
        /// </summary>
        /// <param name="handler">The new SAX1 document event handler.</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser.SetDocumentHandler"/>
        public virtual void SetDocumentHandler(DocumentHandler? handler)
        {
            documentHandler = handler;
        }

        /// <summary>Register the error event handler.</summary>
        /// <param name="handler">The new error event handler.</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser.SetErrorHandler"/>
        public virtual void SetErrorHandler(ErrorHandler? handler)
        {
            xmlReader.ErrorHandler = handler;
        }

        /// <summary>
        /// Parse the document.
        ///
        /// This method will throw an exception if the embedded
        /// XMLReader does not support the
        /// http://xml.org/sax/features/namespace-prefixes property.
        /// </summary>
        /// <param name="systemId">The absolute URL of the document.</param>
        /// <exception cref="IOException">
        /// If there is a problem reading
        ///            the raw content of the document.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// If there is a problem
        ///            processing the document.
        /// </exception>
        /// <seealso cref="Parse"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser.Parse"/>
        public virtual void Parse(string systemId)
        {
            Parse(new InputSource(systemId));
        }

        /// <summary>
        /// Parse the document.
        ///
        /// This method will throw an exception if the embedded
        /// XMLReader does not support the
        /// http://xml.org/sax/features/namespace-prefixes property.
        /// </summary>
        /// <param name="input">An input source for the document.</param>
        /// <exception cref="IOException">
        /// If there is a problem reading
        ///            the raw content of the document.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// If there is a problem
        ///            processing the document.
        /// </exception>
        /// <seealso cref="Parse"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser.Parse"/>
        public virtual void Parse(InputSource input)
        {
            SetupXMLReader();
            xmlReader.Parse(input);
        }

        /// <summary>Set up the XML reader.</summary>
        private void SetupXMLReader()
        {
            xmlReader.SetFeature("http://xml.org/sax/features/namespace-prefixes", true);
            try {
                xmlReader.SetFeature("http://xml.org/sax/features/namespaces",
                                     false);
            } catch (SAXException) {
                // NO OP: it's just extra information, and we can ignore it
            }
            xmlReader.ContentHandler = this;
        }

        ////////////////////////////////////////////////////////////////////
        // Implementation of org.xml.sax.ContentHandler.
        ////////////////////////////////////////////////////////////////////
        /// <summary>Set a document locator.</summary>
        /// <param name="locator">The document locator.</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.SetDocumentLocator"/>
        public virtual void SetDocumentLocator(Locator locator)
        {
            if (documentHandler != null)
                documentHandler.SetDocumentLocator(locator);
        }

        /// <summary>Start document event.</summary>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.StartDocument"/>
        public virtual void StartDocument()
        {
            if (documentHandler != null)
                documentHandler.StartDocument();
        }

        /// <summary>End document event.</summary>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.EndDocument"/>
        public virtual void EndDocument()
        {
            if (documentHandler != null)
                documentHandler.EndDocument();
        }

        /// <summary>Adapt a SAX2 start prefix mapping event.</summary>
        /// <param name="prefix">The prefix being mapped.</param>
        /// <param name="uri">The Namespace URI being mapped to.</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.StartPrefixMapping"/>
        public virtual void StartPrefixMapping(string prefix, string uri)
        {
        }

        /// <summary>Adapt a SAX2 end prefix mapping event.</summary>
        /// <param name="prefix">The prefix being mapped.</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.EndPrefixMapping"/>
        public virtual void EndPrefixMapping(string prefix)
        {
        }

        /// <summary>Adapt a SAX2 start element event.</summary>
        /// <param name="uri">The Namespace URI.</param>
        /// <param name="localName">The Namespace local name.</param>
        /// <param name="qName">The qualified (prefixed) name.</param>
        /// <param name="atts">The SAX2 attributes.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.EndDocument"/>
        public virtual void StartElement(string uri, string localName, string qName, Attributes atts)
        {
            if (documentHandler != null) {
                qAtts.SetAttributes(atts);
                documentHandler.StartElement(qName, qAtts);
            }
        }

        /// <summary>Adapt a SAX2 end element event.</summary>
        /// <param name="uri">The Namespace URI.</param>
        /// <param name="localName">The Namespace local name.</param>
        /// <param name="qName">The qualified (prefixed) name.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.EndElement"/>
        public virtual void EndElement(string uri, string localName, string qName)
        {
            if (documentHandler != null)
                documentHandler.EndElement(qName);
        }

        /// <summary>Adapt a SAX2 characters event.</summary>
        /// <param name="ch">An array of characters.</param>
        /// <param name="start">The starting position in the array.</param>
        /// <param name="length">The number of characters to use.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.Characters"/>
        public virtual void Characters(char[] ch, int start, int length)
        {
            if (documentHandler != null)
                documentHandler.Characters(ch, start, length);
        }

        /// <summary>Adapt a SAX2 ignorable whitespace event.</summary>
        /// <param name="ch">An array of characters.</param>
        /// <param name="start">The starting position in the array.</param>
        /// <param name="length">The number of characters to use.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.IgnorableWhitespace"/>
        public virtual void IgnorableWhitespace(char[] ch, int start, int length)
        {
            if (documentHandler != null)
                documentHandler.IgnorableWhitespace(ch, start, length);
        }

        /// <summary>Adapt a SAX2 processing instruction event.</summary>
        /// <param name="target">The processing instruction target.</param>
        /// <param name="data">The remainder of the processing instruction</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">
        /// The client may raise a
        ///            processing exception.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.ProcessingInstruction"/>
        public virtual void ProcessingInstruction(string target, string? data)
        {
            if (documentHandler != null)
                documentHandler.ProcessingInstruction(target, data);
        }

        /// <summary>Adapt a SAX2 skipped entity event.</summary>
        /// <param name="name">The name of the skipped entity.</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler.SkippedEntity"/>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXException">Throwable by subclasses.</exception>
        public virtual void SkippedEntity(string name)
        {
        }

        ////////////////////////////////////////////////////////////////////
        // Internal state.
        ////////////////////////////////////////////////////////////////////
        internal XMLReader xmlReader = null!; // PORT: set by Setup(), called from the constructors

        internal DocumentHandler? documentHandler;

        internal AttributesAdapter qAtts = null!; // PORT: set by Setup(), called from the constructors

        ////////////////////////////////////////////////////////////////////
        // Internal class.
        ////////////////////////////////////////////////////////////////////
        /// <summary>Internal class to wrap a SAX2 Attributes object for SAX1.</summary>
        // PORT: non-static inner class in Java - needs an explicit outer reference.
        internal sealed class AttributesAdapter : AttributeList
        {
            internal AttributesAdapter()
            {
            }

            /// <summary>Set the embedded Attributes object.</summary>
            /// <param name="The">embedded SAX2 Attributes.</param>
            internal void SetAttributes(Attributes attributes)
            {
                this.attributes = attributes;
            }

            /// <summary>Return the number of attributes.</summary>
            /// <returns>The length of the attribute list.</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList.Length"/>
            public int Length
            {
                get
                {
                    return attributes.Length;
                }
            }

            /// <summary>Return the qualified (prefixed) name of an attribute by position.</summary>
            /// <returns>The qualified name.</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList.Name"/>
            public string? GetName(int i)
            {
                return attributes.GetQName(i);
            }

            /// <summary>Return the type of an attribute by position.</summary>
            /// <returns>The type.</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList.Type"/>
            public string? GetType(int i)
            {
                return attributes.GetType(i);
            }

            /// <summary>Return the value of an attribute by position.</summary>
            /// <returns>The value.</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList.Value"/>
            public string? GetValue(int i)
            {
                return attributes.GetValue(i);
            }

            /// <summary>Return the type of an attribute by qualified (prefixed) name.</summary>
            /// <returns>The type.</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList.Type"/>
            public string? GetType(string qName)
            {
                return attributes.GetType(qName);
            }

            /// <summary>Return the value of an attribute by qualified (prefixed) name.</summary>
            /// <returns>The value.</returns>
            /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.AttributeList.Value"/>
            public string? GetValue(string qName)
            {
                return attributes.GetValue(qName);
            }

            private Attributes attributes = null!; // PORT: set by SetAttributes() before use
        }
    }
}
