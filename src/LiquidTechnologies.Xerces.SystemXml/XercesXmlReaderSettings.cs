/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.SystemXml
{
    /// <summary>The options of a <see cref="XercesXmlReader"/>, and of <see cref="XercesDom"/> and
    /// <see cref="XercesSax"/>, which parse with the same pipeline.</summary>
    public class XercesXmlReaderSettings
    {
        /// <summary>Validate against XML Schema: the document's <c>xsi:schemaLocation</c> hints,
        /// <see cref="ExternalSchemaLocation"/>/<see cref="ExternalNoNamespaceSchemaLocation"/>, <see cref="Schema"/>
        /// or <see cref="SchemaSet"/>.</summary>
        public bool SchemaValidation { get; set; }

        /// <summary>Validate against the document's DTD.</summary>
        public bool DtdValidation { get; set; }

        /// <summary>Validate only when a grammar is found (Xerces' <c>validation/dynamic</c> feature).</summary>
        public bool DynamicValidation { get; set; }

        /// <summary>A compiled schema (from a Xerces <c>SchemaFactory</c>) to validate against; turns on
        /// <see cref="SchemaValidation"/>. A schema made from sources is used alone; hints in the document
        /// are not loaded.</summary>
        public Schema? Schema { get; set; }

        /// <summary>A <see cref="XercesSchemaSet"/> to validate against (compiled when first used); turns
        /// on <see cref="SchemaValidation"/> and takes precedence over <see cref="Schema"/>.</summary>
        public XercesSchemaSet? SchemaSet { get; set; }

        /// <summary>The schema to validate against: <see cref="SchemaSet"/>'s, else <see cref="Schema"/>.</summary>
        internal Schema? EffectiveSchema => SchemaSet?.Schema ?? Schema;

        /// <summary>
        /// Limit what a document can make the parser do, for untrusted input: Xerces' security manager
        /// with its default limits (100,000 entity expansions; 3,000 content-model nodes).
        /// <see cref="EntityExpansionLimit"/> and <see cref="MaxOccurNodeLimit"/> change the limits (and
        /// turn the security manager on by themselves). To refuse DTDs altogether, set
        /// <see cref="DtdProcessing"/> to <see cref="System.Xml.DtdProcessing.Prohibit"/>.
        /// </summary>
        public bool SecureProcessing { get; set; }

        /// <summary>The most entity references a document may expand (Xerces' security manager); null is no
        /// limit unless <see cref="SecureProcessing"/> is on.</summary>
        public int? EntityExpansionLimit { get; set; }

        /// <summary>The most nodes Xerces may use for a content model (Xerces' security manager): a group
        /// repeated by a large <c>maxOccurs</c> is expanded into a node per occurrence. Null is no limit unless
        /// <see cref="SecureProcessing"/> is on.</summary>
        public int? MaxOccurNodeLimit { get; set; }

        /// <summary>The XML Schema language to validate with: XSD 1.0 (the default) or XSD 1.1
        /// (assertions, type alternatives, open content and the other 1.1 features). A
        /// <see cref="Schema"/> brings its own version (<c>XMLSchemaFactory</c> 1.0,
        /// <c>XMLSchema11Factory</c> 1.1) and this setting is then not used. Setting Xerces'
        /// <c>http://apache.org/xml/properties/validation/schema/version</c> property in
        /// <see cref="Properties"/> to <c>http://www.w3.org/XML/XMLSchema/v1.1</c> does the same.</summary>
        public XercesSchemaVersion SchemaVersion { get; set; } = XercesSchemaVersion.Xsd10;

        /// <summary>Xerces' <c>schema/external-schemaLocation</c> property: namespace and location pairs.</summary>
        public string? ExternalSchemaLocation { get; set; }

        /// <summary>Xerces' <c>schema/external-noNamespaceSchemaLocation</c> property.</summary>
        public string? ExternalNoNamespaceSchemaLocation { get; set; }

        /// <summary>Resolves external entities, the external DTD subset and schema documents; null is
        /// Xerces' own resolution (files and URLs). <see cref="EntityResolver"/> takes precedence.</summary>
        public XmlResolver? XmlResolver { get; set; }

        /// <summary>A Xerces resolver for external entities, the external DTD subset and schema documents.</summary>
        public XMLEntityResolver? EntityResolver { get; set; }

        /// <summary><see cref="System.Xml.DtdProcessing.Prohibit"/> rejects a document type declaration;
        /// <see cref="System.Xml.DtdProcessing.Ignore"/> does not load the external DTD subset (the internal
        /// subset is still read, as Xerces always does); <see cref="System.Xml.DtdProcessing.Parse"/> (the default)
        /// reads both.</summary>
        public DtdProcessing DtdProcessing { get; set; } = DtdProcessing.Parse;

        /// <summary>Process XInclude elements.</summary>
        public bool XIncludeAware { get; set; }

        /// <summary>Skip insignificant whitespace (<see cref="XmlNodeType.Whitespace"/> nodes).</summary>
        public bool IgnoreWhitespace { get; set; }

        /// <summary>Skip comments.</summary>
        public bool IgnoreComments { get; set; }

        /// <summary>Skip processing instructions.</summary>
        public bool IgnoreProcessingInstructions { get; set; }

        /// <summary>Close the input stream or reader when the <see cref="XercesXmlReader"/> is closed
        /// (<see cref="XercesDom"/> and <see cref="XercesSax"/> read the document to the end, and Xerces closes
        /// the input then).</summary>
        public bool CloseInput { get; set; }

        /// <summary>The name table; null makes a new one.</summary>
        public XmlNameTable? NameTable { get; set; }

        /// <summary>Xerces features to set, by their Java names (for example
        /// <c>http://apache.org/xml/features/validation/schema-full-checking</c>).</summary>
        public IDictionary<string, bool> Features { get; private set; } = new Dictionary<string, bool>(StringComparer.Ordinal);

        /// <summary>Xerces properties to set, by their Java names.</summary>
        public IDictionary<string, object?> Properties { get; private set; } = new Dictionary<string, object?>(StringComparer.Ordinal);

        /// <summary>
        /// Receives validation errors and warnings. Without a handler a validation error throws an
        /// <see cref="XmlSchemaValidationException"/> and warnings are dropped, as with
        /// <see cref="XmlReaderSettings.ValidationEventHandler"/>. Well-formedness errors always throw
        /// an <see cref="XmlException"/>.
        /// </summary>
        public event EventHandler<XercesValidationEventArgs>? ValidationEventHandler;

        internal bool HasValidationEventHandler => ValidationEventHandler != null;

        internal void OnValidationEvent(object sender, XercesValidationEventArgs e)
        {
            ValidationEventHandler?.Invoke(sender, e);
        }

        /// <summary>A copy of these settings (sharing the event handlers).</summary>
        public XercesXmlReaderSettings Clone()
        {
            var clone = (XercesXmlReaderSettings)MemberwiseClone();
            clone.Features = new Dictionary<string, bool>(Features, StringComparer.Ordinal);
            clone.Properties = new Dictionary<string, object?>(Properties, StringComparer.Ordinal);
            return clone;
        }
    }

    /// <summary>The XML Schema language a <see cref="XercesXmlReader"/> validates with.</summary>
    public enum XercesSchemaVersion
    {
        /// <summary>W3C XML Schema 1.0 (<c>http://www.w3.org/2001/XMLSchema</c>).</summary>
        Xsd10,

        /// <summary>W3C XML Schema 1.1 (<c>http://www.w3.org/XML/XMLSchema/v1.1</c>).</summary>
        Xsd11,
    }

    /// <summary>A validation error or warning reported by a <see cref="XercesXmlReader"/>.</summary>
    public class XercesValidationEventArgs : EventArgs
    {
        public XercesValidationEventArgs(XmlSeverityType severity, XmlSchemaValidationException exception, string? domain, string? key)
        {
            Severity = severity;
            Exception = exception;
            Domain = domain;
            Key = key;
        }

        /// <summary>Error or warning.</summary>
        public XmlSeverityType Severity { get; }

        /// <summary>The message and location.</summary>
        public XmlSchemaValidationException Exception { get; }

        /// <summary>The message text.</summary>
        public string Message => Exception.Message;

        /// <summary>Xerces' error domain (for example <c>http://www.w3.org/TR/xml-schema-1</c>).</summary>
        public string? Domain { get; }

        /// <summary>Xerces' error key (for example <c>cvc-datatype-valid.1.2.1</c>).</summary>
        public string? Key { get; }
    }
}
