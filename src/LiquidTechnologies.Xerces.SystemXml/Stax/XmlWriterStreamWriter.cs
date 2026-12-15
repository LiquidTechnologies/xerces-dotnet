/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.SystemXml.Stax
{
    /// <summary>
    /// A StAX <see cref="XMLStreamWriter"/> over a <see cref="System.Xml.XmlWriter"/>.
    /// </summary>
    /// <remarks>
    /// A start tag is held until the next call that is not <c>WriteAttribute</c> or
    /// <c>WriteNamespace</c>/<c>WriteDefaultNamespace</c>, so its namespace declarations are known
    /// before the element is handed to the <see cref="System.Xml.XmlWriter"/> (which checks namespace
    /// well-formedness). Without <c>javax.xml.stream.isRepairingNamespaces</c> a namespace URI given
    /// without a prefix must be bound (<c>SetPrefix</c>, <c>SetDefaultNamespace</c>,
    /// <c>WriteNamespace</c> or the <c>NamespaceContext</c>); with it, missing declarations are added.
    /// <c>WriteStartElement</c> then <c>WriteEndElement</c> writes <c>&lt;a&gt;&lt;/a&gt;</c>;
    /// <c>WriteEmptyElement</c> writes <c>&lt;a /&gt;</c>.
    /// </remarks>
    public class XmlWriterStreamWriter : XMLStreamWriter
    {
        private readonly XmlWriter fWriter;
        private readonly bool fCloseWriter;
        private readonly bool fRepairing;

        // namespace bindings: one scope per open element, plus the document scope at index 0
        private readonly List<List<KeyValuePair<string, string>>> fScopes = new List<List<KeyValuePair<string, string>>>();
        private NamespaceContext? fRootContext;
        private int fGeneratedPrefix;
        private int fOpenElements;

        // the held start tag
        private bool fStartPending;
        private bool fEmptyPending;
        private string? fPrefix;
        private string fLocalName = "";
        private string? fNamespaceURI;
        private readonly List<string?[]> fAttributes = new List<string?[]>();
        private readonly List<KeyValuePair<string, string>> fDeclarations = new List<KeyValuePair<string, string>>();

        /// <summary>A StAX writer over <paramref name="writer"/>, which is not closed with it; namespaces are not repaired.</summary>
        public XmlWriterStreamWriter(XmlWriter writer) : this(writer, false, false)
        {
        }

        /// <summary>A StAX writer over <paramref name="writer"/>.</summary>
        /// <param name="writer">The writer to write to.</param>
        /// <param name="closeWriter">Whether <see cref="Close"/> closes <paramref name="writer"/>.</param>
        /// <param name="repairingNamespaces">The <c>javax.xml.stream.isRepairingNamespaces</c> behaviour.</param>
        public XmlWriterStreamWriter(XmlWriter writer, bool closeWriter, bool repairingNamespaces)
        {
            fWriter = writer ?? throw new ArgumentNullException(nameof(writer));
            fCloseWriter = closeWriter;
            fRepairing = repairingNamespaces;
            fScopes.Add(new List<KeyValuePair<string, string>>());
        }

        /// <summary>The underlying <see cref="System.Xml.XmlWriter"/>.</summary>
        public XmlWriter XmlWriter => fWriter;

        private static XMLStreamException Wrap(Exception e)
        {
            return new XMLStreamException(e.Message, e);
        }

        // ---- namespaces ----

        private string? LookupNamespace(string prefix)
        {
            if (prefix == XMLConstants.XML_NS_PREFIX)
            {
                return XMLConstants.XML_NS_URI;
            }
            if (prefix == XMLConstants.XMLNS_ATTRIBUTE)
            {
                return XMLConstants.XMLNS_ATTRIBUTE_NS_URI;
            }
            for (int i = fScopes.Count - 1; i >= 0; i--)
            {
                List<KeyValuePair<string, string>> scope = fScopes[i];
                for (int j = scope.Count - 1; j >= 0; j--)
                {
                    if (scope[j].Key == prefix)
                    {
                        return scope[j].Value;
                    }
                }
            }
            return fRootContext?.GetNamespaceURI(prefix);
        }

        private string? LookupPrefix(string uri, bool allowDefault)
        {
            if (uri == XMLConstants.XML_NS_URI)
            {
                return XMLConstants.XML_NS_PREFIX;
            }
            if (uri == XMLConstants.XMLNS_ATTRIBUTE_NS_URI)
            {
                return XMLConstants.XMLNS_ATTRIBUTE;
            }
            for (int i = fScopes.Count - 1; i >= 0; i--)
            {
                List<KeyValuePair<string, string>> scope = fScopes[i];
                for (int j = scope.Count - 1; j >= 0; j--)
                {
                    string prefix = scope[j].Key;
                    if (scope[j].Value == uri && (allowDefault || prefix.Length > 0) && LookupNamespace(prefix) == uri)
                    {
                        return prefix;
                    }
                }
            }
            if (fRootContext != null)
            {
                string? prefix = fRootContext.GetPrefix(uri);
                if (prefix != null && (allowDefault || prefix.Length > 0) && LookupNamespace(prefix) == uri)
                {
                    return prefix;
                }
            }
            return null;
        }

        private void Bind(string prefix, string? uri)
        {
            fScopes[fScopes.Count - 1].Add(new KeyValuePair<string, string>(prefix, uri ?? ""));
        }

        private string GeneratePrefix()
        {
            string prefix;
            do
            {
                prefix = "ns" + (++fGeneratedPrefix);
            } while (LookupNamespace(prefix) != null);
            return prefix;
        }

        private void Declare(string prefix, string uri)
        {
            for (int i = 0; i < fDeclarations.Count; i++)
            {
                if (fDeclarations[i].Key == prefix)
                {
                    if (fDeclarations[i].Value == uri)
                    {
                        return;
                    }
                    if (fRepairing)
                    {
                        fDeclarations[i] = new KeyValuePair<string, string>(prefix, uri);
                        Bind(prefix, uri);
                        return;
                    }
                }
            }
            fDeclarations.Add(new KeyValuePair<string, string>(prefix, uri));
            Bind(prefix, uri);
        }

        private string? DeclaredNamespace(string prefix)
        {
            for (int i = fDeclarations.Count - 1; i >= 0; i--)
            {
                if (fDeclarations[i].Key == prefix)
                {
                    return fDeclarations[i].Value;
                }
            }
            return null;
        }

        // ---- the held start tag ----

        private void CloseStartTag()
        {
            if (!fStartPending)
            {
                return;
            }
            fStartPending = false;
            try
            {
                if (fRepairing)
                {
                    Repair();
                }
                string prefix = fPrefix ?? "";
                string? elementNamespace = DeclaredNamespace(prefix) ?? fNamespaceURI;
                if (elementNamespace == null)
                {
                    // WriteStartElement(localName): the element is in the default namespace in scope
                    fWriter.WriteStartElement(null, fLocalName, null);
                }
                else
                {
                    fWriter.WriteStartElement(prefix, fLocalName, elementNamespace);
                }
                foreach (KeyValuePair<string, string> declaration in fDeclarations)
                {
                    if (declaration.Key.Length == 0)
                    {
                        fWriter.WriteAttributeString(XMLConstants.XMLNS_ATTRIBUTE, XMLConstants.XMLNS_ATTRIBUTE_NS_URI, declaration.Value);
                    }
                    else
                    {
                        fWriter.WriteAttributeString(XMLConstants.XMLNS_ATTRIBUTE, declaration.Key, XMLConstants.XMLNS_ATTRIBUTE_NS_URI, declaration.Value);
                    }
                }
                foreach (string?[] attribute in fAttributes)
                {
                    string attributePrefix = attribute[0] ?? "";
                    if (attributePrefix.Length == 0)
                    {
                        fWriter.WriteAttributeString(attribute[1]!, attribute[3]);
                    }
                    else
                    {
                        string? attributeNamespace = DeclaredNamespace(attributePrefix) ?? attribute[2] ?? LookupNamespace(attributePrefix);
                        fWriter.WriteAttributeString(attributePrefix, attribute[1]!, attributeNamespace, attribute[3]);
                    }
                }
                fOpenElements++;
            }
            catch (Exception e) when (e is XmlException || e is ArgumentException || e is InvalidOperationException)
            {
                throw Wrap(e);
            }
            finally
            {
                fAttributes.Clear();
                fDeclarations.Clear();
            }
            if (fEmptyPending)
            {
                fEmptyPending = false;
                EndElement(false);
            }
        }

        /// <summary>javax.xml.stream.isRepairingNamespaces: declares the prefixes the start tag needs.</summary>
        private void Repair()
        {
            string uri = fNamespaceURI ?? "";
            if (fPrefix == null)
            {
                // WriteStartElement(namespaceURI, localName): a bound prefix, else the default namespace
                fPrefix = LookupPrefix(uri, true);
                if (fPrefix == null)
                {
                    fPrefix = "";
                    Declare("", uri);
                }
            }
            else if ((LookupNamespace(fPrefix) ?? "") != uri)
            {
                Declare(fPrefix, uri);
            }
            foreach (string?[] attribute in fAttributes)
            {
                string attributeNamespace = attribute[2] ?? "";
                if (attributeNamespace.Length == 0)
                {
                    attribute[0] = "";
                    continue;
                }
                string? prefix = attribute[0];
                if (prefix == null || prefix.Length == 0)
                {
                    prefix = LookupPrefix(attributeNamespace, false) ?? GeneratePrefix();
                    attribute[0] = prefix;
                }
                if (LookupNamespace(prefix) != attributeNamespace)
                {
                    Declare(prefix, attributeNamespace);
                }
            }
        }

        private void StartElement(string? prefix, string localName, string? namespaceURI, bool empty)
        {
            if (localName == null)
            {
                throw new ArgumentNullException(nameof(localName));
            }
            CloseStartTag();
            fScopes.Add(new List<KeyValuePair<string, string>>());
            fStartPending = true;
            fEmptyPending = empty;
            fPrefix = prefix;
            fLocalName = localName;
            fNamespaceURI = namespaceURI;
        }

        private string? RequirePrefix(string? namespaceURI, bool element)
        {
            if (namespaceURI == null)
            {
                throw new XMLStreamException("Namespace URI cannot be null");
            }
            string? prefix = LookupPrefix(namespaceURI, element);
            if (prefix == null)
            {
                if (fRepairing)
                {
                    return null;
                }
                if (namespaceURI.Length == 0)
                {
                    return "";
                }
                throw new XMLStreamException("Prefix cannot be null: the namespace URI '" + namespaceURI + "' is not bound.");
            }
            return prefix;
        }

        private void EndElement(bool full)
        {
            if (fOpenElements == 0)
            {
                throw new XMLStreamException("No element to end.");
            }
            try
            {
                if (full)
                {
                    fWriter.WriteFullEndElement();
                }
                else
                {
                    fWriter.WriteEndElement();
                }
            }
            catch (Exception e) when (e is XmlException || e is ArgumentException || e is InvalidOperationException)
            {
                throw Wrap(e);
            }
            fOpenElements--;
            fScopes.RemoveAt(fScopes.Count - 1);
        }

        private void RequireStartTag(string what)
        {
            if (!fStartPending)
            {
                throw new XMLStreamException(what + " must follow a start element.");
            }
        }

        // ---- XMLStreamWriter ----

        public virtual void WriteStartElement(string localName)
        {
            StartElement("", localName, null, false);
        }

        public virtual void WriteStartElement(string? namespaceURI, string localName)
        {
            string? prefix = RequirePrefix(namespaceURI, true);
            StartElement(prefix, localName, namespaceURI, false);
        }

        public virtual void WriteStartElement(string? prefix, string localName, string? namespaceURI)
        {
            if (namespaceURI == null)
            {
                throw new XMLStreamException("Namespace URI cannot be null");
            }
            StartElement(prefix ?? "", localName, namespaceURI, false);
        }

        public virtual void WriteEmptyElement(string localName)
        {
            StartElement("", localName, null, true);
        }

        public virtual void WriteEmptyElement(string? namespaceURI, string localName)
        {
            string? prefix = RequirePrefix(namespaceURI, true);
            StartElement(prefix, localName, namespaceURI, true);
        }

        public virtual void WriteEmptyElement(string? prefix, string localName, string? namespaceURI)
        {
            if (namespaceURI == null)
            {
                throw new XMLStreamException("Namespace URI cannot be null");
            }
            StartElement(prefix ?? "", localName, namespaceURI, true);
        }

        public virtual void WriteEndElement()
        {
            CloseStartTag();
            EndElement(true);
        }

        public virtual void WriteEndDocument()
        {
            CloseStartTag();
            while (fOpenElements > 0)
            {
                EndElement(false);
            }
            Flush();
        }

        public virtual void Close()
        {
            CloseStartTag();
            Flush();
            if (fCloseWriter)
            {
                fWriter.Close();
            }
        }

        public virtual void Flush()
        {
            fWriter.Flush();
        }

        public virtual void WriteAttribute(string localName, string? value)
        {
            RequireStartTag("An attribute");
            fAttributes.Add(new[] { "", localName, "", value });
        }

        public virtual void WriteAttribute(string? namespaceURI, string localName, string? value)
        {
            RequireStartTag("An attribute");
            string? prefix = RequirePrefix(namespaceURI, false);
            fAttributes.Add(new[] { prefix, localName, namespaceURI, value });
        }

        public virtual void WriteAttribute(string? prefix, string? namespaceURI, string localName, string? value)
        {
            RequireStartTag("An attribute");
            if (namespaceURI == null)
            {
                throw new XMLStreamException("Namespace URI cannot be null");
            }
            fAttributes.Add(new[] { prefix ?? "", localName, namespaceURI, value });
        }

        public virtual void WriteNamespace(string? prefix, string? namespaceURI)
        {
            if (prefix == null || prefix.Length == 0 || prefix == XMLConstants.XMLNS_ATTRIBUTE)
            {
                WriteDefaultNamespace(namespaceURI);
                return;
            }
            RequireStartTag("A namespace declaration");
            Declare(prefix, namespaceURI ?? "");
        }

        public virtual void WriteDefaultNamespace(string? namespaceURI)
        {
            RequireStartTag("A namespace declaration");
            Declare("", namespaceURI ?? "");
        }

        public virtual void WriteComment(string? data)
        {
            CloseStartTag();
            Write(() => fWriter.WriteComment(data));
        }

        public virtual void WriteProcessingInstruction(string target)
        {
            WriteProcessingInstruction(target, "");
        }

        public virtual void WriteProcessingInstruction(string target, string? data)
        {
            CloseStartTag();
            Write(() => fWriter.WriteProcessingInstruction(target, data ?? ""));
        }

        public virtual void WriteCData(string? data)
        {
            CloseStartTag();
            Write(() => fWriter.WriteCData(data));
        }

        public virtual void WriteDTD(string dtd)
        {
            CloseStartTag();
            Write(() => fWriter.WriteRaw(dtd));
        }

        public virtual void WriteEntityRef(string name)
        {
            CloseStartTag();
            Write(() => fWriter.WriteEntityRef(name));
        }

        public virtual void WriteStartDocument()
        {
            WriteStartDocument(null, "1.0");
        }

        public virtual void WriteStartDocument(string? version)
        {
            WriteStartDocument(null, version);
        }

        public virtual void WriteStartDocument(string? encoding, string? version)
        {
            string declaration = "version=\"" + (version ?? "1.0") + "\"";
            if (encoding != null)
            {
                declaration += " encoding=\"" + encoding + "\"";
            }
            // the XmlWriter writes an "xml" processing instruction as the XML declaration
            Write(() => fWriter.WriteProcessingInstruction("xml", declaration));
        }

        public virtual void WriteCharacters(string? text)
        {
            CloseStartTag();
            Write(() => fWriter.WriteString(text));
        }

        public virtual void WriteCharacters(char[] text, int start, int len)
        {
            CloseStartTag();
            Write(() => fWriter.WriteChars(text, start, len));
        }

        private static void Write(Action write)
        {
            try
            {
                write();
            }
            catch (Exception e) when (e is XmlException || e is ArgumentException || e is InvalidOperationException)
            {
                throw Wrap(e);
            }
        }

        public virtual string? GetPrefix(string uri)
        {
            return LookupPrefix(uri, true);
        }

        public virtual void SetPrefix(string prefix, string? uri)
        {
            if (prefix == null)
            {
                throw new ArgumentNullException(nameof(prefix));
            }
            Bind(prefix, uri);
        }

        public virtual void SetDefaultNamespace(string? uri)
        {
            Bind("", uri);
        }

        public virtual NamespaceContext? NamespaceContext
        {
            get => new WriterContext(this);
            set
            {
                if (fOpenElements > 0 || fStartPending)
                {
                    throw new XMLStreamException("The namespace context can only be set before the first element.");
                }
                fRootContext = value;
            }
        }

        public virtual object GetProperty(string? name)
        {
            if (name == XMLOutputFactory.IS_REPAIRING_NAMESPACES)
            {
                return fRepairing;
            }
            throw new ArgumentException("Property " + name + " is not supported.");
        }

        private sealed class WriterContext : NamespaceContext
        {
            private readonly XmlWriterStreamWriter fOwner;

            internal WriterContext(XmlWriterStreamWriter owner)
            {
                fOwner = owner;
            }

            public string GetNamespaceURI(string prefix)
            {
                if (prefix == null)
                {
                    throw new ArgumentNullException(nameof(prefix));
                }
                string? uri = fOwner.LookupNamespace(prefix);
                return uri == null || uri.Length == 0 ? XMLConstants.NULL_NS_URI : uri;
            }

            public string? GetPrefix(string namespaceURI)
            {
                if (namespaceURI == null)
                {
                    throw new ArgumentNullException(nameof(namespaceURI));
                }
                return fOwner.LookupPrefix(namespaceURI, true);
            }

            public Iterator GetPrefixes(string namespaceURI)
            {
                string? prefix = GetPrefix(namespaceURI);
                return (prefix == null ? new List<string>() : new List<string> { prefix }).ToIterator();
            }
        }
    }
}
