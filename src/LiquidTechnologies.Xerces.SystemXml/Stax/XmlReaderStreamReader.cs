/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.SystemXml.Stax
{
    /// <summary>
    /// A StAX <see cref="XMLStreamReader"/> over a <see cref="XmlReader"/>: the parser Java gets from
    /// the JDK, for the JAXP validator's <c>StAXSource</c> and schema loading.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The events follow the StAX specification: <c>START_DOCUMENT</c> first (with the XML
    /// declaration's version, encoding and standalone values), an empty element gives
    /// <c>START_ELEMENT</c> then <c>END_ELEMENT</c>, namespace declarations are namespaces (not
    /// attributes), whitespace outside the root element is <c>SPACE</c>, the document type
    /// declaration is <c>DTD</c> with the whole declaration as its text, and <c>END_DOCUMENT</c> last.
    /// </para>
    /// <para>
    /// A reader positioned on an element (<see cref="ReadState.Interactive"/>) is read from that
    /// element to its end: <c>START_DOCUMENT</c>, the element's subtree, <c>END_DOCUMENT</c>.
    /// <see cref="XmlReader"/> reports no attribute types (all are <c>CDATA</c>) and always replaces
    /// entity references. Errors are <see cref="XMLStreamException"/>s with the reader's location.
    /// Closing this reader does not close the <see cref="XmlReader"/> unless asked to.
    /// </para>
    /// </remarks>
    public class XmlReaderStreamReader : XMLStreamReader
    {
        private static readonly string[] Empty = new string[0];

        private readonly XmlReader fReader;
        private readonly bool fCloseReader;
        private readonly bool fCoalescing;
        private readonly int fStartDepth;
        private readonly bool fFragment;

        private int fEventType = XMLStreamConstants.START_DOCUMENT;
        private bool fEof;
        private bool fClosed;

        // XML declaration
        private string? fVersion;
        private string? fEncoding;
        private bool fStandalone;
        private bool fStandaloneSet;

        // current event
        private string? fLocalName;
        private string? fPrefix;
        private string? fNamespaceURI;
        private string? fText;
        private string? fPITarget;
        private Attr[] fAttributes = new Attr[0];
        private string[] fNsPrefixes = Empty;
        private string[] fNsURIs = Empty;
        private int fLine = 1;
        private int fColumn = 1;

        // an element read with IsEmptyElement: its END_ELEMENT is the next event
        private bool fPendingEnd;
        // the XmlReader is already on the next node (read ahead to coalesce text, or the first node)
        private bool fReadAhead;
        private int fElementDepth;

        // namespace scopes: one entry per open element
        private readonly List<KeyValuePair<string[], string[]>> fScopes = new List<KeyValuePair<string[], string[]>>();

        private struct Attr
        {
            internal string LocalName;
            internal string Prefix;
            internal string NamespaceURI;
            internal string Value;
            internal bool Specified;
        }

        /// <summary>A StAX reader over <paramref name="reader"/>, which is not closed by <see cref="Close"/>.</summary>
        public XmlReaderStreamReader(XmlReader reader) : this(reader, false, false)
        {
        }

        /// <summary>
        /// A StAX reader over <paramref name="reader"/>. <paramref name="closeReader"/>: <see cref="Close"/>
        /// also closes the <see cref="XmlReader"/>; <paramref name="coalescing"/>: adjacent text and
        /// CDATA sections are one <c>CHARACTERS</c> event (StAX <c>javax.xml.stream.isCoalescing</c>).
        /// </summary>
        public XmlReaderStreamReader(XmlReader reader, bool closeReader, bool coalescing)
        {
            fReader = reader ?? throw new ArgumentNullException(nameof(reader));
            fCloseReader = closeReader;
            fCoalescing = coalescing;
            try
            {
                if (reader.ReadState == ReadState.Initial)
                {
                    fStartDepth = 0;
                    if (!Advance())
                    {
                        fEof = true;
                    }
                    else if (reader.NodeType == XmlNodeType.XmlDeclaration)
                    {
                        ReadXmlDeclaration();
                        fEof = !Advance();
                    }
                    fReadAhead = true;
                }
                else if (reader.ReadState == ReadState.Interactive && reader.NodeType == XmlNodeType.Element)
                {
                    fFragment = true;
                    fStartDepth = reader.Depth;
                    fReadAhead = true;
                }
                else
                {
                    throw new XMLStreamException("The XmlReader must be unread or positioned on an element (it is " +
                                                 reader.ReadState + ", " + reader.NodeType + ").");
                }
            }
            catch (XmlException e)
            {
                throw Error(e);
            }
            SetLocation();
        }

        /// <summary>The <see cref="XmlReader"/> this reader reads.</summary>
        public XmlReader XmlReader => fReader;

        private bool Advance()
        {
            return fReader.Read();
        }

        private void ReadXmlDeclaration()
        {
            fVersion = fReader.GetAttribute("version");
            fEncoding = fReader.GetAttribute("encoding");
            string? standalone = fReader.GetAttribute("standalone");
            if (standalone != null)
            {
                fStandaloneSet = true;
                fStandalone = standalone == "yes";
            }
        }

        private XMLStreamException Error(XmlException e)
        {
            Location location = new SimpleLocation(e.LineNumber, e.LinePosition, fReader.BaseURI);
            return new XMLStreamException(e.Message, location, e);
        }

        private void SetLocation()
        {
            if (fReader is IXmlLineInfo info && info.HasLineInfo())
            {
                fLine = info.LineNumber;
                fColumn = info.LinePosition;
            }
        }

        //
        // XMLStreamReader methods
        //

        public virtual int Next()
        {
            if (fClosed)
            {
                throw new XMLStreamException("The reader is closed.");
            }
            if (fEventType == XMLStreamConstants.END_DOCUMENT)
            {
                throw new InvalidOperationException("No more events: END_DOCUMENT was reached.");
            }
            try
            {
                return fEventType = NextEvent();
            }
            catch (XmlException e)
            {
                throw Error(e);
            }
        }

        private int NextEvent()
        {
            ClearEvent();
            if (fPendingEnd)
            {
                fPendingEnd = false;
                return EndElement();
            }
            while (true)
            {
                if (fFragment && fElementDepth == 0 && fEventType != XMLStreamConstants.START_DOCUMENT)
                {
                    // the element the reader was positioned on has ended: leave the XmlReader on its end
                    fEof = true;
                    return XMLStreamConstants.END_DOCUMENT;
                }
                if (fReadAhead)
                {
                    fReadAhead = false;
                }
                else if (fEof || !Advance())
                {
                    fEof = true;
                }
                if (fEof || fReader.ReadState != ReadState.Interactive)
                {
                    fEof = true;
                    return XMLStreamConstants.END_DOCUMENT;
                }
                SetLocation();
                switch (fReader.NodeType)
                {
                    case XmlNodeType.Element:
                        return StartElement();
                    case XmlNodeType.EndElement:
                        return EndElement();
                    case XmlNodeType.Text:
                        return TextEvent(XMLStreamConstants.CHARACTERS);
                    case XmlNodeType.CDATA:
                        return TextEvent(fCoalescing ? XMLStreamConstants.CHARACTERS : XMLStreamConstants.CDATA);
                    case XmlNodeType.Whitespace:
                    case XmlNodeType.SignificantWhitespace:
                        return TextEvent(fElementDepth == 0 ? XMLStreamConstants.SPACE : XMLStreamConstants.CHARACTERS);
                    case XmlNodeType.Comment:
                        fText = fReader.Value;
                        return XMLStreamConstants.COMMENT;
                    case XmlNodeType.ProcessingInstruction:
                        fPITarget = fReader.Name;
                        fText = fReader.Value;
                        return XMLStreamConstants.PROCESSING_INSTRUCTION;
                    case XmlNodeType.DocumentType:
                        fText = DoctypeText();
                        return XMLStreamConstants.DTD;
                    case XmlNodeType.EntityReference:
                        // a reader that does not expand entities (XmlTextReader with EntityHandling.ExpandCharEntities)
                        fLocalName = fReader.Name;
                        fText = null;
                        return XMLStreamConstants.ENTITY_REFERENCE;
                    default:
                        // XmlDeclaration (after the first node), EndEntity, None: no StAX event
                        continue;
                }
            }
        }

        private void ClearEvent()
        {
            fLocalName = null;
            fPrefix = null;
            fNamespaceURI = null;
            fText = null;
            fPITarget = null;
            fAttributes = new Attr[0];
            fNsPrefixes = Empty;
            fNsURIs = Empty;
        }

        private int StartElement()
        {
            fLocalName = fReader.LocalName;
            fPrefix = fReader.Prefix;
            fNamespaceURI = fReader.NamespaceURI;
            var attrs = new List<Attr>();
            var nsPrefixes = new List<string>();
            var nsURIs = new List<string>();
            if (fReader.MoveToFirstAttribute())
            {
                do
                {
                    if (fReader.NamespaceURI == XMLConstants.XMLNS_ATTRIBUTE_NS_URI)
                    {
                        nsPrefixes.Add(fReader.Prefix.Length == 0 ? XMLConstants.DEFAULT_NS_PREFIX : fReader.LocalName);
                        nsURIs.Add(fReader.Value);
                    }
                    else
                    {
                        attrs.Add(new Attr
                        {
                            LocalName = fReader.LocalName,
                            Prefix = fReader.Prefix,
                            NamespaceURI = fReader.NamespaceURI,
                            Value = fReader.Value,
                            Specified = !fReader.IsDefault,
                        });
                    }
                } while (fReader.MoveToNextAttribute());
                fReader.MoveToElement();
            }
            fAttributes = attrs.ToArray();
            fNsPrefixes = nsPrefixes.ToArray();
            fNsURIs = nsURIs.ToArray();
            fScopes.Add(new KeyValuePair<string[], string[]>(fNsPrefixes, fNsURIs));
            fElementDepth++;
            if (fReader.IsEmptyElement)
            {
                fPendingEnd = true;
            }
            return XMLStreamConstants.START_ELEMENT;
        }

        private int EndElement()
        {
            // for an empty element the XmlReader is still on it (the END_ELEMENT is synthesized)
            fLocalName = fReader.LocalName;
            fPrefix = fReader.Prefix;
            fNamespaceURI = fReader.NamespaceURI;
            KeyValuePair<string[], string[]> scope = fScopes[fScopes.Count - 1];
            fNsPrefixes = scope.Key;
            fNsURIs = scope.Value;
            fScopes.RemoveAt(fScopes.Count - 1);
            fElementDepth--;
            return XMLStreamConstants.END_ELEMENT;
        }

        private int TextEvent(int type)
        {
            if (!fCoalescing)
            {
                fText = fReader.Value;
                return type;
            }
            // coalescing: adjacent text, whitespace and CDATA nodes are one event
            var sb = new StringBuilder(fReader.Value);
            bool allWhitespace = fReader.NodeType == XmlNodeType.Whitespace || fReader.NodeType == XmlNodeType.SignificantWhitespace;
            while (true)
            {
                if (!Advance())
                {
                    fEof = true;
                    fReadAhead = true;
                    break;
                }
                XmlNodeType t = fReader.NodeType;
                if (t == XmlNodeType.Text || t == XmlNodeType.CDATA || t == XmlNodeType.Whitespace || t == XmlNodeType.SignificantWhitespace)
                {
                    sb.Append(fReader.Value);
                    allWhitespace &= t == XmlNodeType.Whitespace || t == XmlNodeType.SignificantWhitespace;
                    continue;
                }
                fReadAhead = true;
                break;
            }
            fText = sb.ToString();
            return type == XMLStreamConstants.SPACE && allWhitespace ? XMLStreamConstants.SPACE : XMLStreamConstants.CHARACTERS;
        }

        private string DoctypeText()
        {
            var sb = new StringBuilder("<!DOCTYPE ");
            sb.Append(fReader.Name);
            string? pub = fReader.GetAttribute("PUBLIC");
            string? sys = fReader.GetAttribute("SYSTEM");
            if (pub != null)
            {
                sb.Append(" PUBLIC \"").Append(pub).Append("\" \"").Append(sys).Append('"');
            }
            else if (sys != null)
            {
                sb.Append(" SYSTEM \"").Append(sys).Append('"');
            }
            string subset = fReader.Value;
            if (!string.IsNullOrEmpty(subset))
            {
                sb.Append(" [").Append(subset).Append(']');
            }
            sb.Append('>');
            return sb.ToString();
        }

        public virtual int NextTag()
        {
            int eventType = Next();
            while ((eventType == XMLStreamConstants.CHARACTERS && IsWhiteSpace)
                   || (eventType == XMLStreamConstants.CDATA && IsWhiteSpace)
                   || eventType == XMLStreamConstants.SPACE
                   || eventType == XMLStreamConstants.PROCESSING_INSTRUCTION
                   || eventType == XMLStreamConstants.COMMENT)
            {
                eventType = Next();
            }
            if (eventType != XMLStreamConstants.START_ELEMENT && eventType != XMLStreamConstants.END_ELEMENT)
            {
                throw new XMLStreamException("expected start or end tag", Location);
            }
            return eventType;
        }

        public virtual string GetElementText()
        {
            if (fEventType != XMLStreamConstants.START_ELEMENT)
            {
                throw new XMLStreamException("parser must be on START_ELEMENT to read next text", Location);
            }
            int eventType = Next();
            var content = new StringBuilder();
            while (eventType != XMLStreamConstants.END_ELEMENT)
            {
                if (eventType == XMLStreamConstants.CHARACTERS || eventType == XMLStreamConstants.CDATA
                    || eventType == XMLStreamConstants.SPACE || eventType == XMLStreamConstants.ENTITY_REFERENCE)
                {
                    content.Append(Text);
                }
                else if (eventType == XMLStreamConstants.PROCESSING_INSTRUCTION || eventType == XMLStreamConstants.COMMENT)
                {
                    // skipping
                }
                else if (eventType == XMLStreamConstants.END_DOCUMENT)
                {
                    throw new XMLStreamException("unexpected end of document when reading element text content", Location);
                }
                else if (eventType == XMLStreamConstants.START_ELEMENT)
                {
                    throw new XMLStreamException("element text content may not contain START_ELEMENT", Location);
                }
                else
                {
                    throw new XMLStreamException("Unexpected event type " + eventType, Location);
                }
                eventType = Next();
            }
            return content.ToString();
        }

        public virtual void Require(int type, string? namespaceURI, string? localName)
        {
            if (type != fEventType)
            {
                throw new XMLStreamException("Event type " + type + " specified did not match with current parser event " + fEventType, Location);
            }
            if (namespaceURI != null && namespaceURI != NamespaceURI)
            {
                throw new XMLStreamException("Namespace URI " + namespaceURI + " specified did not match with current namespace URI", Location);
            }
            if (localName != null && localName != LocalName)
            {
                throw new XMLStreamException("LocalName " + localName + " specified did not match with current local name", Location);
            }
        }

        public virtual bool HasNext()
        {
            return !fClosed && fEventType != XMLStreamConstants.END_DOCUMENT;
        }

        public virtual void Close()
        {
            fClosed = true;
            if (fCloseReader)
            {
                fReader.Dispose();
            }
        }

        public virtual object? GetProperty(string name)
        {
            if (name == null)
            {
                throw new ArgumentException("Property name must not be null.");
            }
            return null;
        }

        public virtual int EventType => fEventType;

        public virtual bool IsStartElement => fEventType == XMLStreamConstants.START_ELEMENT;

        public virtual bool IsEndElement => fEventType == XMLStreamConstants.END_ELEMENT;

        public virtual bool IsCharacters => fEventType == XMLStreamConstants.CHARACTERS;

        public virtual bool IsWhiteSpace
        {
            get
            {
                if (fEventType == XMLStreamConstants.SPACE)
                {
                    return true;
                }
                if (fEventType != XMLStreamConstants.CHARACTERS && fEventType != XMLStreamConstants.CDATA)
                {
                    return false;
                }
                foreach (char c in fText!)
                {
                    if (c != ' ' && c != '\t' && c != '\n' && c != '\r')
                    {
                        return false;
                    }
                }
                return true;
            }
        }

        private void RequireElement(bool endToo)
        {
            if (fEventType != XMLStreamConstants.START_ELEMENT && !(endToo && fEventType == XMLStreamConstants.END_ELEMENT))
            {
                throw new InvalidOperationException("Current event is not " + (endToo ? "START_ELEMENT or END_ELEMENT" : "START_ELEMENT") + ".");
            }
        }

        public virtual int AttributeCount
        {
            get
            {
                RequireElement(false);
                return fAttributes.Length;
            }
        }

        private Attr Attribute(int index)
        {
            RequireElement(false);
            return fAttributes[index];
        }

        public virtual string GetAttributeLocalName(int index) => Attribute(index).LocalName;

        public virtual QName GetAttributeName(int index)
        {
            Attr a = Attribute(index);
            return new QName(a.NamespaceURI, a.LocalName, a.Prefix);
        }

        public virtual string? GetAttributeNamespace(int index)
        {
            string ns = Attribute(index).NamespaceURI;
            return ns.Length == 0 ? null : ns;
        }

        public virtual string GetAttributePrefix(int index) => Attribute(index).Prefix;

        public virtual string GetAttributeType(int index)
        {
            Attribute(index);
            return "CDATA";
        }

        public virtual string GetAttributeValue(int index) => Attribute(index).Value;

        public virtual string? GetAttributeValue(string? namespaceURI, string localName)
        {
            RequireElement(false);
            foreach (Attr a in fAttributes)
            {
                if (a.LocalName == localName && (namespaceURI == null || a.NamespaceURI == namespaceURI))
                {
                    return a.Value;
                }
            }
            return null;
        }

        public virtual bool IsAttributeSpecified(int index) => Attribute(index).Specified;

        public virtual int NamespaceCount
        {
            get
            {
                RequireElement(true);
                return fNsPrefixes.Length;
            }
        }

        public virtual string? GetNamespacePrefix(int index)
        {
            RequireElement(true);
            string p = fNsPrefixes[index];
            return p.Length == 0 ? null : p;
        }

        public virtual string GetNamespaceURI(int index)
        {
            RequireElement(true);
            return fNsURIs[index];
        }

        public virtual string? GetNamespaceURI(string prefix)
        {
            if (prefix == null)
            {
                throw new ArgumentException("Prefix must not be null.");
            }
            return ScopedContext.Lookup(fScopes, prefix);
        }

        public virtual NamespaceContext NamespaceContext => new ScopedContext(fScopes);

        public virtual string LocalName
        {
            get
            {
                if (fEventType == XMLStreamConstants.ENTITY_REFERENCE)
                {
                    return fLocalName!;
                }
                RequireElement(true);
                return fLocalName!;
            }
        }

        public virtual QName Name
        {
            get
            {
                RequireElement(true);
                return new QName(fNamespaceURI, fLocalName!, fPrefix!); // set for an element (RequireElement)
            }
        }

        public virtual string? NamespaceURI
        {
            get
            {
                if (fEventType != XMLStreamConstants.START_ELEMENT && fEventType != XMLStreamConstants.END_ELEMENT)
                {
                    return null;
                }
                return fNamespaceURI!.Length == 0 ? null : fNamespaceURI;
            }
        }

        public virtual string? Prefix
        {
            get
            {
                if (fEventType != XMLStreamConstants.START_ELEMENT && fEventType != XMLStreamConstants.END_ELEMENT)
                {
                    return null;
                }
                return fPrefix;
            }
        }

        public virtual bool HasName() => fEventType == XMLStreamConstants.START_ELEMENT || fEventType == XMLStreamConstants.END_ELEMENT;

        public virtual bool HasText()
        {
            switch (fEventType)
            {
                case XMLStreamConstants.CHARACTERS:
                case XMLStreamConstants.CDATA:
                case XMLStreamConstants.SPACE:
                case XMLStreamConstants.COMMENT:
                case XMLStreamConstants.DTD:
                case XMLStreamConstants.ENTITY_REFERENCE:
                    return true;
                default:
                    return false;
            }
        }

        public virtual string? Text
        {
            get
            {
                if (!HasText())
                {
                    throw new InvalidOperationException("Current event has no text.");
                }
                return fText;
            }
        }

        public virtual char[] TextCharacters => Text!.ToCharArray();

        public virtual int GetTextCharacters(int sourceStart, char[] target, int targetStart, int length)
        {
            string text = Text!;
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }
            if (sourceStart < 0 || sourceStart > text.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(sourceStart));
            }
            int n = Math.Min(length, text.Length - sourceStart);
            text.CopyTo(sourceStart, target, targetStart, n);
            return n;
        }

        public virtual int TextLength => Text!.Length;

        public virtual int TextStart
        {
            get
            {
                _ = Text;
                return 0;
            }
        }

        public virtual string? PITarget => fEventType == XMLStreamConstants.PROCESSING_INSTRUCTION ? fPITarget : null;

        public virtual string? PIData => fEventType == XMLStreamConstants.PROCESSING_INSTRUCTION ? fText : null;

        public virtual string? Encoding => null;

        public virtual string? CharacterEncodingScheme => fEncoding;

        public virtual string? Version => fVersion;

        public virtual bool IsStandalone => fStandalone;

        public virtual bool StandaloneSet() => fStandaloneSet;

        public virtual Location Location => new SimpleLocation(fLine, fColumn, fReader.BaseURI);

        /// <summary>A location snapshot.</summary>
        private sealed class SimpleLocation : Location
        {
            private readonly int fLineNumber;
            private readonly int fColumnNumber;
            private readonly string? fSystemId;

            internal SimpleLocation(int line, int column, string? systemId)
            {
                fLineNumber = line;
                fColumnNumber = column;
                fSystemId = string.IsNullOrEmpty(systemId) ? null : systemId;
            }

            public int CharacterOffset => -1;

            public int ColumnNumber => fColumnNumber;

            public int LineNumber => fLineNumber;

            public string? PublicId => null;

            public string? SystemId => fSystemId;
        }

        /// <summary>The namespace context of the open elements (a snapshot).</summary>
        private sealed class ScopedContext : NamespaceContext
        {
            private readonly List<KeyValuePair<string[], string[]>> fScopes;

            internal ScopedContext(List<KeyValuePair<string[], string[]>> scopes)
            {
                fScopes = new List<KeyValuePair<string[], string[]>>(scopes);
            }

            internal static string? Lookup(List<KeyValuePair<string[], string[]>> scopes, string prefix)
            {
                if (prefix == XMLConstants.XML_NS_PREFIX)
                {
                    return XMLConstants.XML_NS_URI;
                }
                if (prefix == XMLConstants.XMLNS_ATTRIBUTE)
                {
                    return XMLConstants.XMLNS_ATTRIBUTE_NS_URI;
                }
                for (int i = scopes.Count - 1; i >= 0; i--)
                {
                    string[] prefixes = scopes[i].Key;
                    for (int j = 0; j < prefixes.Length; j++)
                    {
                        if (prefixes[j] == prefix)
                        {
                            string uri = scopes[i].Value[j];
                            return uri.Length == 0 && prefix.Length == 0 ? null : uri;
                        }
                    }
                }
                return null;
            }

            public string GetNamespaceURI(string prefix)
            {
                if (prefix == null)
                {
                    throw new ArgumentException("Prefix must not be null.");
                }
                return Lookup(fScopes, prefix) ?? XMLConstants.NULL_NS_URI;
            }

            public string? GetPrefix(string namespaceURI)
            {
                Iterator prefixes = GetPrefixes(namespaceURI);
                return prefixes.HasNext() ? (string?)prefixes.Next() : null;
            }

            public Iterator GetPrefixes(string namespaceURI)
            {
                if (namespaceURI == null)
                {
                    throw new ArgumentException("Namespace URI must not be null.");
                }
                var result = new List<object>();
                if (namespaceURI == XMLConstants.XML_NS_URI)
                {
                    result.Add(XMLConstants.XML_NS_PREFIX);
                }
                else if (namespaceURI == XMLConstants.XMLNS_ATTRIBUTE_NS_URI)
                {
                    result.Add(XMLConstants.XMLNS_ATTRIBUTE);
                }
                else
                {
                    var seen = new HashSet<string>(StringComparer.Ordinal);
                    for (int i = fScopes.Count - 1; i >= 0; i--)
                    {
                        string[] prefixes = fScopes[i].Key;
                        for (int j = 0; j < prefixes.Length; j++)
                        {
                            if (seen.Add(prefixes[j]) && fScopes[i].Value[j] == namespaceURI)
                            {
                                result.Add(prefixes[j]);
                            }
                        }
                    }
                }
                return result.ToIterator();
            }
        }
    }
}
