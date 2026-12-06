/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.SystemXml
{
    /// <summary>
    /// A <see cref="System.Xml.XmlReader"/> over the Xerces parser: Xerces does the parsing, DTD and XML
    /// Schema validation and XInclude, and the document is read with the <see cref="System.Xml.XmlReader"/> API.
    /// The schema validation result of each element and attribute is available as Xerces PSVI
    /// (<see cref="ElementPsvi"/>, <see cref="AttributePsvi"/>).
    /// </summary>
    /// <remarks>
    /// <para>The reader pulls from Xerces' pull parser configuration (<see cref="XMLPullParserConfiguration"/>):
    /// the input is parsed a piece at a time as nodes are read.</para>
    /// <para>Nodes are reported as <see cref="XmlReader.Create(TextReader)"/> reports them: entity references
    /// are expanded, adjacent text (including character and entity references) is one
    /// <see cref="XmlNodeType.Text"/> node, whitespace-only text is <see cref="XmlNodeType.Whitespace"/>
    /// (<see cref="XmlNodeType.SignificantWhitespace"/> within <c>xml:space='preserve'</c>), and an empty
    /// element has no end element node. Namespace declarations are attributes. The
    /// <see cref="XmlNodeType.DocumentType"/> node has the <c>PUBLIC</c> and <c>SYSTEM</c> attributes but
    /// no value (Xerces does not report the internal subset text to the document). Xerces does not report
    /// whitespace outside the document element, so there are no <see cref="XmlNodeType.Whitespace"/> nodes
    /// before or after it, and the <see cref="XmlNodeType.XmlDeclaration"/> value is rebuilt with double
    /// quotes.</para>
    /// <para>The line and position of a node are where Xerces' scanner stood when the previous node ended,
    /// moved past the markup that opens the node (<c>&lt;</c>, <c>&lt;/</c>, <c>&lt;!--</c>, <c>&lt;?</c>,
    /// <c>&lt;![CDATA[</c>); attributes report their element's position.</para>
    /// <para>A well-formedness error throws <see cref="XmlException"/>. A validation error is passed to the
    /// <see cref="XercesXmlReaderSettings.ValidationEventHandler"/>, or throws
    /// <see cref="XmlSchemaValidationException"/> when there is none. Errors are found as Xerces parses,
    /// which can be ahead of the node being read.</para>
    /// <para>With schema validation, the text of an element of simple type and attribute values are
    /// reported whitespace-normalized as the schema type says (Xerces'
    /// <c>http://apache.org/xml/features/validation/schema/normalized-value</c> feature; set it false in
    /// <see cref="XercesXmlReaderSettings.Features"/> for the text as written), and attributes the schema
    /// or DTD defaults are reported with <see cref="XmlReader.IsDefault"/> true.</para>
    /// </remarks>
    public class XercesXmlReader : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
    {
        private const string NAMESPACES = "http://xml.org/sax/features/namespaces";
        private const string VALIDATION = "http://xml.org/sax/features/validation";
        private const string SCHEMA_VALIDATION = "http://apache.org/xml/features/validation/schema";
        private const string DYNAMIC_VALIDATION = "http://apache.org/xml/features/validation/dynamic";
        private const string XINCLUDE = "http://apache.org/xml/features/xinclude";
        private const string DISALLOW_DOCTYPE = "http://apache.org/xml/features/disallow-doctype-decl";
        private const string LOAD_EXTERNAL_DTD = "http://apache.org/xml/features/nonvalidating/load-external-dtd";
        private const string USE_GRAMMAR_POOL_ONLY = "http://apache.org/xml/features/internal/validation/schema/use-grammar-pool-only";
        private const string GRAMMAR_POOL = "http://apache.org/xml/properties/internal/grammar-pool";
        private const string EXTERNAL_SCHEMA_LOCATION = "http://apache.org/xml/properties/schema/external-schemaLocation";
        private const string EXTERNAL_NONS_SCHEMA_LOCATION = "http://apache.org/xml/properties/schema/external-noNamespaceSchemaLocation";
        private const string XML_SCHEMA_VERSION = "http://apache.org/xml/properties/validation/schema/version";
        private const string XMLNS_NAMESPACE = "http://www.w3.org/2000/xmlns/";
        private const string XML_NAMESPACE = "http://www.w3.org/XML/1998/namespace";

        private readonly XercesXmlReaderSettings fSettings;
        private readonly XMLPullParserConfiguration fConfiguration;
        private readonly XmlNameTable fNameTable;
        private readonly XmlNamespaceManager fNamespaces;
        private readonly EventHandler fHandler;
        private readonly IDisposable fInput;
        private readonly string fBaseUri;

        private readonly Queue<Node> fQueue = new Queue<Node>();
        private readonly List<Scope> fScopes = new List<Scope>();
        private ReadState fState = ReadState.Initial;
        private bool fParseDone;
        private Node fNode;
        private bool fPopPending;
        private int fAttribute = -1;
        private bool fOnAttributeValue;

        // ---- creation ----

        /// <summary>A reader of <paramref name="input"/>.</summary>
        public static XercesXmlReader Create(Stream input, XercesXmlReaderSettings settings = null, string baseUri = null)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }
            return new XercesXmlReader(new XMLInputSource(null, baseUri, null, input, null), input, settings, baseUri);
        }

        /// <summary>A reader of <paramref name="input"/>.</summary>
        public static XercesXmlReader Create(TextReader input, XercesXmlReaderSettings settings = null, string baseUri = null)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }
            return new XercesXmlReader(new XMLInputSource(null, baseUri, null, input, null), input, settings, baseUri);
        }

        /// <summary>A reader of the document at <paramref name="uri"/> (a file path or URL), opened by Xerces
        /// or by the settings' resolver.</summary>
        public static XercesXmlReader Create(string uri, XercesXmlReaderSettings settings = null)
        {
            if (uri == null)
            {
                throw new ArgumentNullException(nameof(uri));
            }
            return new XercesXmlReader(new XMLInputSource(null, uri, null), null, settings, uri);
        }

        private XercesXmlReader(XMLInputSource source, IDisposable input, XercesXmlReaderSettings settings, string baseUri)
        {
            fSettings = settings?.Clone() ?? new XercesXmlReaderSettings();
            fInput = fSettings.CloseInput ? input : null;
            fBaseUri = baseUri ?? "";
            fNameTable = fSettings.NameTable ?? new NameTable();
            fNamespaces = new XmlNamespaceManager(fNameTable);
            fHandler = new EventHandler(this);

            var configuration = new Configuration();
            Configure(configuration);
            configuration.DocumentHandler = fHandler;
            configuration.ErrorHandler = fHandler;
            fConfiguration = configuration;
            try
            {
                fConfiguration.SetInputSource(source);
            }
            catch (Exception e)
            {
                throw Translate(e);
            }
        }

        /// <summary>
        /// The parser configuration, which hands the XML Schema version to the schema validator. The
        /// configuration makes its validator when the pipeline is built for a document, and does not
        /// recognize the validator's <c>validation/schema/version</c> property before that, so the
        /// version is set on the validator each time the pipeline is built (before it is reset, which
        /// keeps the version).
        /// </summary>
        private sealed class Configuration : XIncludeAwareParserConfiguration
        {
            internal string SchemaVersion;

            protected override void ConfigurePipeline()
            {
                base.ConfigurePipeline();
                SetSchemaVersion();
            }

            protected override void ConfigureXML11Pipeline()
            {
                base.ConfigureXML11Pipeline();
                SetSchemaVersion();
            }

            private void SetSchemaVersion()
            {
                if (SchemaVersion != null && fSchemaValidator != null)
                {
                    fSchemaValidator.SetProperty(XML_SCHEMA_VERSION, SchemaVersion);
                }
            }
        }

        private void Configure(Configuration configuration)
        {
            XercesXmlReaderSettings s = fSettings;
            configuration.SetFeature(NAMESPACES, true);
            configuration.SetFeature(XINCLUDE, s.XIncludeAware);
            bool schema = s.SchemaValidation || s.Schema != null;
            if (schema || s.DtdValidation)
            {
                configuration.SetFeature(VALIDATION, true);
                configuration.SetFeature(SCHEMA_VALIDATION, schema);
            }
            if (s.DynamicValidation)
            {
                configuration.SetFeature(DYNAMIC_VALIDATION, true);
            }
            string version = s.SchemaVersion == XercesSchemaVersion.Xsd11 ? Constants.W3C_XML_SCHEMA11_NS_URI : null;
            if (s.Properties.TryGetValue(XML_SCHEMA_VERSION, out object versionProperty))
            {
                version = (string)versionProperty;
            }
            if (s.Schema is XSGrammarPoolContainer container)
            {
                configuration.SetProperty(GRAMMAR_POOL, container.GrammarPool);
                configuration.SetFeature(USE_GRAMMAR_POOL_ONLY, container.IsFullyComposed);
                version = container.XMLSchemaVersion;
            }
            else if (s.Schema != null)
            {
                throw new ArgumentException("The Schema was not made by a Xerces SchemaFactory.");
            }
            if (s.ExternalSchemaLocation != null)
            {
                configuration.SetProperty(EXTERNAL_SCHEMA_LOCATION, s.ExternalSchemaLocation);
            }
            if (s.ExternalNoNamespaceSchemaLocation != null)
            {
                configuration.SetProperty(EXTERNAL_NONS_SCHEMA_LOCATION, s.ExternalNoNamespaceSchemaLocation);
            }
            switch (s.DtdProcessing)
            {
                case DtdProcessing.Prohibit:
                    configuration.SetFeature(DISALLOW_DOCTYPE, true);
                    break;
                case DtdProcessing.Ignore:
                    configuration.SetFeature(LOAD_EXTERNAL_DTD, false);
                    break;
            }
            if (s.EntityResolver != null)
            {
                configuration.EntityResolver = s.EntityResolver;
            }
            else if (s.XmlResolver != null)
            {
                configuration.EntityResolver = new XmlResolverEntityResolver(s.XmlResolver);
            }
            foreach (KeyValuePair<string, bool> feature in s.Features)
            {
                configuration.SetFeature(feature.Key, feature.Value);
            }
            foreach (KeyValuePair<string, object> property in s.Properties)
            {
                if (property.Key != XML_SCHEMA_VERSION)
                {
                    configuration.SetProperty(property.Key, property.Value);
                }
            }
            if (schema)
            {
                configuration.SchemaVersion = version;
            }
        }

        // ---- nodes ----

        private sealed class Attribute
        {
            internal string Prefix;
            internal string LocalName;
            internal string NamespaceURI;
            internal string Name;
            internal string Value;
            internal bool Specified;
            internal AttributePSVI Psvi;
        }

        private sealed class Node
        {
            internal XmlNodeType Type;
            internal string Prefix = "";
            internal string LocalName = "";
            internal string NamespaceURI = "";
            internal string Name = "";
            internal string Value = "";
            internal bool IsEmpty;
            internal int Depth;
            internal int Line;
            internal int Position;
            internal List<Attribute> Attributes;
            internal ElementPSVI Psvi;
        }

        private sealed class Scope
        {
            internal string Lang;
            internal XmlSpace Space;
        }

        // ---- XNI events ----

        private sealed class EventHandler : XMLDocumentHandler, XMLErrorHandler
        {
            private readonly XercesXmlReader fReader;
            private readonly StringBuilder fText = new StringBuilder();
            private readonly QName fName = new QName();
            private readonly Stack<bool> fPreserve = new Stack<bool>();
            private XMLLocator fLocator;
            private bool fTextIgnorable;
            private bool fInCData;
            private int fDepth;
            private int fLine = 1;
            private int fColumn = 1;
            private int fTextLine;
            private int fTextColumn;

            internal EventHandler(XercesXmlReader reader)
            {
                fReader = reader;
            }

            public XMLDocumentSource DocumentSource { get; set; }

            private void Mark()
            {
                if (fLocator != null && fLocator.LineNumber > 0)
                {
                    fLine = fLocator.LineNumber;
                    fColumn = fLocator.ColumnNumber;
                }
            }

            private Node Add(XmlNodeType type, int skip)
            {
                FlushText();
                var node = new Node { Type = type, Depth = fDepth, Line = fLine, Position = fColumn + skip };
                fReader.fQueue.Enqueue(node);
                return node;
            }

            private void FlushText()
            {
                if (fText.Length == 0)
                {
                    return;
                }
                string text = fText.ToString();
                fText.Length = 0;
                XmlNodeType type;
                if (fTextIgnorable || IsWhitespace(text))
                {
                    type = !fTextIgnorable && fDepth > 0 && fPreserve.Count > 0 && fPreserve.Peek()
                        ? XmlNodeType.SignificantWhitespace
                        : XmlNodeType.Whitespace;
                    if (type == XmlNodeType.Whitespace && fReader.fSettings.IgnoreWhitespace)
                    {
                        return;
                    }
                }
                else
                {
                    type = XmlNodeType.Text;
                }
                fReader.fQueue.Enqueue(new Node
                {
                    Type = type, Value = text, Depth = fDepth, Line = fTextLine, Position = fTextColumn,
                });
            }

            private static bool IsWhitespace(string text)
            {
                foreach (char c in text)
                {
                    if (c != ' ' && c != '\t' && c != '\r' && c != '\n')
                    {
                        return false;
                    }
                }
                return true;
            }

            private void AppendText(XMLString text, bool ignorable)
            {
                if (fText.Length == 0)
                {
                    fTextIgnorable = ignorable;
                    fTextLine = fLine;
                    fTextColumn = fColumn;
                }
                else
                {
                    fTextIgnorable &= ignorable;
                }
                fText.Append(text.ch, text.offset, text.length);
            }

            private string Name(string name)
            {
                return name == null ? "" : fReader.fNameTable.Add(name);
            }

            private Node Element(QName element, XMLAttributes attributes, Augmentations augs, bool empty)
            {
                Node node = Add(XmlNodeType.Element, 1);
                node.Prefix = Name(element.prefix);
                node.LocalName = Name(element.localpart ?? element.rawname);
                node.NamespaceURI = Name(element.uri);
                node.Name = Name(element.rawname);
                node.IsEmpty = empty;
                node.Psvi = Psvi(augs);
                bool preserve = fPreserve.Count > 0 && fPreserve.Peek();
                int count = attributes.Length;
                if (count > 0)
                {
                    node.Attributes = new List<Attribute>(count);
                    for (int i = 0; i < count; i++)
                    {
                        attributes.GetName(i, fName);
                        var attribute = new Attribute
                        {
                            Prefix = Name(fName.prefix),
                            LocalName = Name(fName.localpart ?? fName.rawname),
                            NamespaceURI = Name(fName.uri),
                            Name = Name(fName.rawname),
                            Value = attributes.GetValue(i),
                            Specified = attributes.IsSpecified(i),
                        };
                        if (attribute.NamespaceURI.Length == 0 && (attribute.Name == "xmlns" || attribute.Prefix == "xmlns"))
                        {
                            attribute.NamespaceURI = Name(XMLNS_NAMESPACE);
                        }
                        Augmentations attributeAugs = attributes.GetAugmentations(i);
                        if (attributeAugs?.GetItem(Constants.ATTRIBUTE_PSVI) is AttributePSVI attributePsvi)
                        {
                            attribute.Psvi = new AttributePSVImpl(true, attributePsvi);
                        }
                        if (attribute.Name == "xml:space")
                        {
                            preserve = attribute.Value == "preserve" || (attribute.Value != "default" && preserve);
                        }
                        node.Attributes.Add(attribute);
                    }
                }
                if (!empty)
                {
                    fPreserve.Push(preserve);
                    fDepth++;
                }
                return node;
            }

            private static ElementPSVI Psvi(Augmentations augs)
            {
                return augs?.GetItem(Constants.ELEMENT_PSVI) is ElementPSVI psvi ? new ElementPSVImpl(true, psvi) : null;
            }

            public void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
            {
                fLocator = locator;
                Mark();
            }

            public void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
            {
                Node node = Add(XmlNodeType.XmlDeclaration, 2);
                node.Name = node.LocalName = Name("xml");
                node.Attributes = new List<Attribute>();
                var value = new StringBuilder();
                void Pseudo(string name, string text)
                {
                    if (text == null)
                    {
                        return;
                    }
                    node.Attributes.Add(new Attribute
                    {
                        Prefix = "", LocalName = Name(name), Name = Name(name), NamespaceURI = "", Value = text, Specified = true,
                    });
                    value.Append(value.Length == 0 ? "" : " ").Append(name).Append("=\"").Append(text).Append('"');
                }
                Pseudo("version", version);
                Pseudo("encoding", encoding);
                Pseudo("standalone", standalone);
                node.Value = value.ToString();
                Mark();
            }

            public void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
            {
                Node node = Add(XmlNodeType.DocumentType, 2);
                node.Name = node.LocalName = Name(rootElement);
                node.Attributes = new List<Attribute>();
                if (publicId != null)
                {
                    node.Attributes.Add(new Attribute { Prefix = "", LocalName = "PUBLIC", Name = "PUBLIC", NamespaceURI = "", Value = publicId, Specified = true });
                }
                if (systemId != null)
                {
                    node.Attributes.Add(new Attribute { Prefix = "", LocalName = "SYSTEM", Name = "SYSTEM", NamespaceURI = "", Value = systemId, Specified = true });
                }
                Mark();
            }

            public void Comment(XMLString text, Augmentations augs)
            {
                if (!fReader.fSettings.IgnoreComments)
                {
                    Add(XmlNodeType.Comment, 4).Value = text.ToString();
                }
                // a skipped comment does not split the text around it
                Mark();
            }

            public void ProcessingInstruction(string target, XMLString data, Augmentations augs)
            {
                if (!fReader.fSettings.IgnoreProcessingInstructions)
                {
                    Node node = Add(XmlNodeType.ProcessingInstruction, 2);
                    node.Name = node.LocalName = Name(target);
                    node.Value = data.ToString();
                }
                Mark();
            }

            public void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
            {
                Element(element, attributes, augs, false);
                Mark();
            }

            public void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
            {
                Element(element, attributes, augs, true);
                Mark();
            }

            public void EndElement(QName element, Augmentations augs)
            {
                FlushText();
                fDepth--;
                fPreserve.Pop();
                Node node = Add(XmlNodeType.EndElement, 2);
                node.Prefix = Name(element.prefix);
                node.LocalName = Name(element.localpart ?? element.rawname);
                node.NamespaceURI = Name(element.uri);
                node.Name = Name(element.rawname);
                node.Psvi = Psvi(augs);
                Mark();
            }

            public void Characters(XMLString text, Augmentations augs)
            {
                if (fInCData)
                {
                    fText.Append(text.ch, text.offset, text.length);
                }
                else
                {
                    AppendText(text, false);
                }
                Mark();
            }

            public void IgnorableWhitespace(XMLString text, Augmentations augs)
            {
                AppendText(text, true);
                Mark();
            }

            public void StartCDATA(Augmentations augs)
            {
                FlushText();
                fInCData = true;
                fTextLine = fLine;
                fTextColumn = fColumn + 9;
            }

            public void EndCDATA(Augmentations augs)
            {
                fInCData = false;
                string text = fText.ToString();
                fText.Length = 0;
                fReader.fQueue.Enqueue(new Node { Type = XmlNodeType.CDATA, Value = text, Depth = fDepth, Line = fTextLine, Position = fTextColumn });
                Mark();
            }

            public void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
            {
                // entity references are expanded: their content continues the text
            }

            public void TextDecl(string version, string encoding, Augmentations augs)
            {
            }

            public void EndGeneralEntity(string name, Augmentations augs)
            {
            }

            public void EndDocument(Augmentations augs)
            {
                FlushText();
                Mark();
            }

            // ---- errors ----

            private XmlSchemaValidationException Exception(XMLParseException exception)
            {
                return new XmlSchemaValidationException(exception.Message, exception, exception.LineNumber, exception.ColumnNumber);
            }

            public void Warning(string domain, string key, XMLParseException exception)
            {
                if (fReader.fSettings.HasValidationEventHandler)
                {
                    fReader.fSettings.OnValidationEvent(fReader, new XercesValidationEventArgs(XmlSeverityType.Warning, Exception(exception), domain, key));
                }
            }

            public void Error(string domain, string key, XMLParseException exception)
            {
                XmlSchemaValidationException error = Exception(exception);
                if (!fReader.fSettings.HasValidationEventHandler)
                {
                    throw error;
                }
                fReader.fSettings.OnValidationEvent(fReader, new XercesValidationEventArgs(XmlSeverityType.Error, error, domain, key));
            }

            public void FatalError(string domain, string key, XMLParseException exception)
            {
                throw exception;
            }
        }

        // ---- reading ----

        private static Exception Translate(Exception e)
        {
            for (Exception cause = e; cause != null; cause = cause.InnerException)
            {
                switch (cause)
                {
                    case XmlSchemaException _:
                    case XmlException _:
                        return cause;
                    case XMLParseException parse:
                        return new XmlException(parse.Message, parse, parse.LineNumber, parse.ColumnNumber);
                    case IOException _:
                        return cause;
                }
                if (!(cause is XNIException))
                {
                    break;
                }
            }
            return e is XNIException ? new XmlException(e.Message, e) : e;
        }

        private bool Fill()
        {
            while (fQueue.Count == 0 && !fParseDone)
            {
                try
                {
                    fParseDone = !fConfiguration.Parse(false);
                }
                catch (Exception e)
                {
                    fParseDone = true;
                    fState = ReadState.Error;
                    throw Translate(e);
                }
            }
            return fQueue.Count > 0;
        }

        private void PushScope(Node element)
        {
            fNamespaces.PushScope();
            Scope parent = fScopes.Count > 0 ? fScopes[fScopes.Count - 1] : null;
            var scope = new Scope { Lang = parent?.Lang ?? "", Space = parent?.Space ?? XmlSpace.None };
            if (element.Attributes != null)
            {
                foreach (Attribute attribute in element.Attributes)
                {
                    if (attribute.NamespaceURI == XMLNS_NAMESPACE)
                    {
                        string prefix = attribute.Prefix.Length == 0 ? "" : attribute.LocalName;
                        if (prefix != "xml" && prefix != "xmlns")
                        {
                            fNamespaces.AddNamespace(prefix, attribute.Value);
                        }
                    }
                    else if (attribute.Name == "xml:lang")
                    {
                        scope.Lang = attribute.Value;
                    }
                    else if (attribute.Name == "xml:space")
                    {
                        scope.Space = attribute.Value == "preserve" ? XmlSpace.Preserve
                            : attribute.Value == "default" ? XmlSpace.Default : scope.Space;
                    }
                }
            }
            fScopes.Add(scope);
        }

        private void PopScope()
        {
            fNamespaces.PopScope();
            fScopes.RemoveAt(fScopes.Count - 1);
        }

        public override bool Read()
        {
            switch (fState)
            {
                case ReadState.Closed:
                case ReadState.EndOfFile:
                case ReadState.Error:
                    return false;
            }
            fAttribute = -1;
            fOnAttributeValue = false;
            if (fPopPending)
            {
                fPopPending = false;
                PopScope();
            }
            if (!Fill())
            {
                fNode = null;
                fState = ReadState.EndOfFile;
                return false;
            }
            fState = ReadState.Interactive;
            fNode = fQueue.Dequeue();
            if (fNode.Type == XmlNodeType.Element)
            {
                PushScope(fNode);
                fPopPending = fNode.IsEmpty;
            }
            else if (fNode.Type == XmlNodeType.EndElement)
            {
                fPopPending = true;
            }
            return true;
        }

        public override void Close()
        {
            if (fState == ReadState.Closed)
            {
                return;
            }
            fState = ReadState.Closed;
            fNode = null;
            fQueue.Clear();
            try
            {
                fConfiguration.Cleanup();
            }
            finally
            {
                fInput?.Dispose();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Close();
            }
            base.Dispose(disposing);
        }

        // ---- current node ----

        private Attribute CurrentAttribute => fAttribute >= 0 ? fNode.Attributes[fAttribute] : null;

        public override XmlNodeType NodeType
        {
            get
            {
                if (fNode == null)
                {
                    return XmlNodeType.None;
                }
                if (fAttribute >= 0)
                {
                    return fOnAttributeValue ? XmlNodeType.Text : XmlNodeType.Attribute;
                }
                return fNode.Type;
            }
        }

        public override string LocalName => fOnAttributeValue ? "" : CurrentAttribute?.LocalName ?? fNode?.LocalName ?? "";

        public override string NamespaceURI => fOnAttributeValue ? "" : CurrentAttribute?.NamespaceURI ?? fNode?.NamespaceURI ?? "";

        public override string Prefix => fOnAttributeValue ? "" : CurrentAttribute?.Prefix ?? fNode?.Prefix ?? "";

        public override string Name => fOnAttributeValue ? "" : CurrentAttribute?.Name ?? fNode?.Name ?? "";

        public override string Value => CurrentAttribute?.Value ?? fNode?.Value ?? "";

        public override int Depth
        {
            get
            {
                if (fNode == null)
                {
                    return 0;
                }
                return fNode.Depth + (fAttribute >= 0 ? 1 : 0) + (fOnAttributeValue ? 1 : 0);
            }
        }

        public override string BaseURI => fBaseUri;

        public override bool IsEmptyElement => fAttribute < 0 && fNode != null && fNode.IsEmpty;

        public override bool IsDefault => CurrentAttribute != null && !CurrentAttribute.Specified;

        public override bool EOF => fState == ReadState.EndOfFile;

        public override ReadState ReadState => fState;

        public override XmlNameTable NameTable => fNameTable;

        public override XmlSpace XmlSpace => fScopes.Count > 0 ? fScopes[fScopes.Count - 1].Space : XmlSpace.None;

        public override string XmlLang => fScopes.Count > 0 ? fScopes[fScopes.Count - 1].Lang : "";

        /// <summary>The Xerces PSVI of the current element: on an <see cref="XmlNodeType.Element"/> node the
        /// declaration and type found at the start tag; on an <see cref="XmlNodeType.EndElement"/> node, or an
        /// empty element, the complete result (validity, errors, normalized value). Null without schema
        /// validation, or on other nodes.</summary>
        public ElementPSVI ElementPsvi => fAttribute < 0 ? fNode?.Psvi : null;

        /// <summary>The Xerces PSVI of the current attribute (after <see cref="MoveToAttribute(int)"/> and the
        /// other attribute moves). Null without schema validation.</summary>
        public AttributePSVI AttributePsvi => CurrentAttribute?.Psvi;

        // ---- attributes ----

        public override int AttributeCount => fNode?.Attributes?.Count ?? 0;

        private int IndexOf(string name)
        {
            List<Attribute> attributes = fNode?.Attributes;
            if (attributes != null)
            {
                for (int i = 0; i < attributes.Count; i++)
                {
                    if (attributes[i].Name == name)
                    {
                        return i;
                    }
                }
            }
            return -1;
        }

        private int IndexOf(string localName, string namespaceURI)
        {
            List<Attribute> attributes = fNode?.Attributes;
            namespaceURI = namespaceURI ?? "";
            if (attributes != null)
            {
                for (int i = 0; i < attributes.Count; i++)
                {
                    if (attributes[i].LocalName == localName && attributes[i].NamespaceURI == namespaceURI)
                    {
                        return i;
                    }
                }
            }
            return -1;
        }

        public override string GetAttribute(string name)
        {
            int i = IndexOf(name);
            return i < 0 ? null : fNode.Attributes[i].Value;
        }

        public override string GetAttribute(string name, string namespaceURI)
        {
            int i = IndexOf(name, namespaceURI);
            return i < 0 ? null : fNode.Attributes[i].Value;
        }

        public override string GetAttribute(int i)
        {
            if (i < 0 || i >= AttributeCount)
            {
                throw new ArgumentOutOfRangeException(nameof(i));
            }
            return fNode.Attributes[i].Value;
        }

        private bool MoveTo(int i)
        {
            if (i < 0)
            {
                return false;
            }
            fAttribute = i;
            fOnAttributeValue = false;
            return true;
        }

        public override bool MoveToAttribute(string name)
        {
            return MoveTo(IndexOf(name));
        }

        public override bool MoveToAttribute(string name, string ns)
        {
            return MoveTo(IndexOf(name, ns));
        }

        public override void MoveToAttribute(int i)
        {
            if (i < 0 || i >= AttributeCount)
            {
                throw new ArgumentOutOfRangeException(nameof(i));
            }
            MoveTo(i);
        }

        public override bool MoveToFirstAttribute()
        {
            return AttributeCount > 0 && MoveTo(0);
        }

        public override bool MoveToNextAttribute()
        {
            if (fAttribute + 1 < AttributeCount)
            {
                return MoveTo(fAttribute + 1);
            }
            return false;
        }

        public override bool MoveToElement()
        {
            if (fAttribute < 0)
            {
                return false;
            }
            fAttribute = -1;
            fOnAttributeValue = false;
            return true;
        }

        public override bool ReadAttributeValue()
        {
            if (fAttribute < 0 || fOnAttributeValue)
            {
                return false;
            }
            fOnAttributeValue = true;
            return true;
        }

        public override void ResolveEntity()
        {
            throw new InvalidOperationException("Entity references are expanded: there is no entity reference to resolve.");
        }

        // ---- namespaces ----

        public override string LookupNamespace(string prefix)
        {
            return fNamespaces.LookupNamespace(prefix ?? "");
        }

        IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
        {
            return fNamespaces.GetNamespacesInScope(scope);
        }

        string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
        {
            return fNamespaces.LookupPrefix(namespaceName);
        }

        // ---- line info ----

        public bool HasLineInfo()
        {
            return true;
        }

        public int LineNumber => fNode?.Line ?? 0;

        public int LinePosition => fNode?.Position ?? 0;
    }
}
