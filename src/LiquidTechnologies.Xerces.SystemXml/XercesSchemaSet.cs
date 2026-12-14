/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Schema;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.SystemXml.Stax;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.SystemXml
{
    /// <summary>
    /// A set of XML Schema documents compiled once and used to validate many documents: the .NET face of
    /// Xerces' JAXP <c>SchemaFactory</c>, <c>Schema</c> and <c>Validator</c>, in the manner of
    /// <see cref="XmlSchemaSet"/>.
    /// </summary>
    /// <remarks>
    /// <para>Add the schema documents (<see cref="Stream"/>, <see cref="TextReader"/>, <see cref="XmlReader"/>,
    /// <see cref="Uri"/>, <see cref="FileInfo"/> or a path), then <see cref="Compile"/>; using <see cref="Schema"/>,
    /// <see cref="Model"/> or a <c>Validate</c> method compiles the set if that has not been done. All schema
    /// errors are collected and thrown together as a <see cref="XercesSchemaException"/>.</para>
    /// <para>Once compiled the set does not change and can be used from several threads at once; each
    /// <c>Validate</c> call validates on its own. The compiled set is also Xerces' grammar cache: the schema
    /// documents are parsed once however many documents are validated.</para>
    /// <para><see cref="Version"/> picks XML Schema 1.0 (the default) or 1.1 (assertions, conditional type
    /// assignment, open content and the other 1.1 features).</para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var schemas = new XercesSchemaSet();
    /// schemas.Add(new FileInfo("order.xsd"));
    /// XercesValidationResult result = schemas.Validate(new FileInfo("order.xml"));
    /// foreach (XercesValidationError error in result.Errors)
    ///     Console.WriteLine(error);   // file:///.../order.xml(3,25): error cvc-...: ...
    /// </code>
    /// </example>
    public class XercesSchemaSet
    {
        private readonly List<Source> fSources = new List<Source>();
        private readonly List<XercesValidationError> fWarnings = new List<XercesValidationError>();
        private readonly object fLock = new object();
        private Schema? fSchema;
        private XSModel? fModel;
        private bool fModelBuilt;

        /// <summary>A set that validates with XML Schema 1.0.</summary>
        public XercesSchemaSet() : this(XercesSchemaVersion.Xsd10)
        {
        }

        /// <summary>A set that validates with the given XML Schema version.</summary>
        public XercesSchemaSet(XercesSchemaVersion version)
        {
            Version = version;
        }

        /// <summary>The XML Schema language: XSD 1.0 or XSD 1.1. Set it before compiling.</summary>
        public XercesSchemaVersion Version { get; set; }

        /// <summary>Resolves the schema documents' <c>xs:include</c>, <c>xs:import</c>, <c>xs:redefine</c> and
        /// <c>xs:override</c> locations, and the external entities and DTDs of validated documents. Null is
        /// Xerces' own resolution (files and URLs).</summary>
        public XmlResolver? XmlResolver { get; set; }

        /// <summary>Apply Xerces' security limits (the JAXP secure-processing feature): entity expansion in
        /// the schema documents and in the documents validated, and the size of content models. A content
        /// model is built when the first element of its type is validated; one that would need more than
        /// 3,000 nodes (a group with a large <c>maxOccurs</c>, say) then stops the validation with an
        /// <see cref="XmlException"/>.</summary>
        public bool SecureProcessing { get; set; }

        /// <summary>Check the schema components fully when compiling (Xerces'
        /// <c>validation/schema-full-checking</c> feature: particle restriction and unique particle
        /// attribution). On by default, as in Xerces' JAXP factory.</summary>
        public bool FullChecking { get; set; } = true;

        /// <summary>Raised for each error and warning while a document is validated, as well as being
        /// collected in the <see cref="XercesValidationResult"/>.</summary>
        public event EventHandler<XercesValidationEventArgs>? ValidationEventHandler;

        /// <summary>Whether the set has been compiled.</summary>
        public bool IsCompiled => fSchema != null;

        /// <summary>The warnings reported when the set was compiled.</summary>
        public IReadOnlyList<XercesValidationError> CompileWarnings => fWarnings;

        // ---- adding schema documents ----

        /// <summary>Adds a schema document read from a stream. Give <paramref name="baseUri"/> when it
        /// includes or imports other schema documents by relative location.</summary>
        public XercesSchemaSet Add(Stream schema, string? baseUri = null)
        {
            if (schema == null)
            {
                throw new ArgumentNullException(nameof(schema));
            }
            return AddSource(new StreamSource(schema, baseUri));
        }

        /// <summary>Adds a schema document read from a text reader.</summary>
        public XercesSchemaSet Add(TextReader schema, string? baseUri = null)
        {
            if (schema == null)
            {
                throw new ArgumentNullException(nameof(schema));
            }
            return AddSource(new StreamSource(schema, baseUri));
        }

        /// <summary>Adds the schema document at a file path or URL.</summary>
        public XercesSchemaSet Add(string uriOrPath)
        {
            if (uriOrPath == null)
            {
                throw new ArgumentNullException(nameof(uriOrPath));
            }
            return AddSource(new StreamSource(uriOrPath));
        }

        /// <summary>Adds the schema document at a URI.</summary>
        public XercesSchemaSet Add(Uri uri)
        {
            if (uri == null)
            {
                throw new ArgumentNullException(nameof(uri));
            }
            return Add(uri.IsAbsoluteUri ? uri.AbsoluteUri : uri.OriginalString);
        }

        /// <summary>Adds a schema document from a file.</summary>
        public XercesSchemaSet Add(FileInfo file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }
            return Add(XercesUris.FromFile(file));
        }

        /// <summary>Adds a schema document read from an <see cref="XmlReader"/> (positioned at the start, or on
        /// the <c>xs:schema</c> element). The reader's <see cref="XmlReader.BaseURI"/> resolves relative
        /// locations.</summary>
        public XercesSchemaSet Add(XmlReader schema)
        {
            if (schema == null)
            {
                throw new ArgumentNullException(nameof(schema));
            }
            return AddSource(new XmlReaderSource(schema));
        }

        private XercesSchemaSet AddSource(Source source)
        {
            lock (fLock)
            {
                if (fSchema != null)
                {
                    throw new InvalidOperationException("The schema set has been compiled; make a new XercesSchemaSet to add schema documents.");
                }
                fSources.Add(source);
            }
            return this;
        }

        // ---- compiling ----

        /// <summary>
        /// Compiles the schema documents. Throws <see cref="XercesSchemaException"/> listing every error
        /// when a schema document is not valid (or is not well-formed, or cannot be read). Compiling again
        /// does nothing.
        /// </summary>
        public void Compile()
        {
            lock (fLock)
            {
                if (fSchema != null)
                {
                    return;
                }
                SchemaFactory factory = Version == XercesSchemaVersion.Xsd11 ? new XMLSchema11Factory() : (SchemaFactory)new XMLSchemaFactory();
                var errors = new Collector(null);
                factory.ErrorHandler = errors;
                if (XmlResolver != null)
                {
                    factory.ResourceResolver = new XmlResolverEntityResolver(XmlResolver);
                }
                if (SecureProcessing)
                {
                    factory.SetFeature(XMLConstants.FEATURE_SECURE_PROCESSING, true);
                }
                factory.SetFeature("http://apache.org/xml/features/validation/schema-full-checking", FullChecking);
                Schema schema;
                try
                {
                    schema = factory.NewSchema(fSources.ToArray());
                }
                catch (SAXParseException e)
                {
                    if (!errors.Contains(e))
                    {
                        errors.Add(XmlSeverityType.Error, e);
                    }
                    throw new XercesSchemaException(errors.Items);
                }
                catch (SAXException e)
                {
                    throw new XercesSchemaException(e.Message, e);
                }
                if (!errors.IsValid)
                {
                    throw new XercesSchemaException(errors.Items);
                }
                fWarnings.AddRange(errors.Items);
                fSources.Clear();
                fSchema = schema;
            }
        }

        /// <summary>The compiled JAXP schema, for the JAXP APIs (<c>Validator</c>, <c>ValidatorHandler</c>,
        /// <c>DocumentBuilderFactory.Schema</c>). Compiles the set if needed.</summary>
        public Schema Schema
        {
            get
            {
                Compile();
                return fSchema!;
            }
        }

        /// <summary>The schema component model of the compiled set: element and type declarations, facets,
        /// particles, annotations (see <see cref="XSModelExtensions"/>). Null for an empty set. Compiles the
        /// set if needed.</summary>
        public XSModel? Model
        {
            get
            {
                Schema schema = Schema;
                lock (fLock)
                {
                    if (!fModelBuilt)
                    {
                        fModel = BuildModel(schema);
                        fModelBuilt = true;
                    }
                    return fModel;
                }
            }
        }

        private static XSModel? BuildModel(Schema schema)
        {
            if (!(schema is XSGrammarPoolContainer container))
            {
                return null;
            }
            Grammar[] grammars = container.GrammarPool.RetrieveInitialGrammarSet(XMLGrammarDescriptionConstants.XML_SCHEMA);
            if (grammars == null || grammars.Length == 0)
            {
                return null;
            }
            var schemaGrammars = new XSGrammar[grammars.Length];
            for (int i = 0; i < grammars.Length; i++)
            {
                schemaGrammars[i] = (XSGrammar)grammars[i];
            }
            return schemaGrammars[0].ToXSModel(schemaGrammars);
        }

        // ---- validating ----

        /// <summary>Validates a document read from a stream. Give <paramref name="baseUri"/> when the document
        /// refers to other files by relative URI. Throws <see cref="XmlException"/> if the document is not
        /// well-formed.</summary>
        public XercesValidationResult Validate(Stream document, string? baseUri = null)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }
            return ValidateWithReader(settings => XercesXmlReader.Create(document, settings, baseUri));
        }

        /// <summary>Validates a document read from a text reader.</summary>
        public XercesValidationResult Validate(TextReader document, string? baseUri = null)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }
            return ValidateWithReader(settings => XercesXmlReader.Create(document, settings, baseUri));
        }

        /// <summary>Validates the document at a file path or URL.</summary>
        public XercesValidationResult Validate(string uriOrPath)
        {
            if (uriOrPath == null)
            {
                throw new ArgumentNullException(nameof(uriOrPath));
            }
            return ValidateWithReader(settings => XercesXmlReader.Create(uriOrPath, settings));
        }

        /// <summary>Validates the document at a URI.</summary>
        public XercesValidationResult Validate(Uri uri)
        {
            if (uri == null)
            {
                throw new ArgumentNullException(nameof(uri));
            }
            return Validate(uri.IsAbsoluteUri ? uri.AbsoluteUri : uri.OriginalString);
        }

        /// <summary>Validates a file.</summary>
        public XercesValidationResult Validate(FileInfo file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }
            return Validate(XercesUris.FromFile(file));
        }

        /// <summary>
        /// Validates what an <see cref="XmlReader"/> reads (from its current position; the reader is read to
        /// the end). Use this for any <see cref="XmlReader"/>, such as one over an <c>XDocument</c>. The
        /// error locations are those the reader reports through <see cref="IXmlLineInfo"/>.
        /// </summary>
        public XercesValidationResult Validate(XmlReader document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }
            Validator validator = Schema.NewValidator();
            var errors = new Collector(this);
            validator.ErrorHandler = errors;
            if (XmlResolver != null)
            {
                validator.ResourceResolver = new XmlResolverEntityResolver(XmlResolver);
            }
            try
            {
                validator.Validate(new XmlReaderSource(document));
            }
            catch (SAXParseException e)
            {
                throw e.ToXmlException();
            }
            catch (SAXException e) when (e.InnerException is XMLStreamException stream)
            {
                // the XmlReader found the document not well-formed: rethrow its own XmlException
                throw stream.NestedException as XmlException ?? new XmlException(stream.Message, stream);
            }
            return new XercesValidationResult(errors.Items);
        }

        /// <summary>Validates an <see cref="XmlDocument"/> (or any <see cref="XmlNode"/>: an element is
        /// validated as if it were the document element). DOM nodes have no line numbers, so the errors have
        /// none.</summary>
        public XercesValidationResult Validate(XmlNode node)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }
            using (var reader = new XmlNodeReader(node))
            {
                return Validate(reader);
            }
        }

        private XercesValidationResult ValidateWithReader(Func<XercesXmlReaderSettings, XercesXmlReader> create)
        {
            var errors = new List<XercesValidationError>();
            var settings = new XercesXmlReaderSettings
            {
                Schema = Schema,
                XmlResolver = XmlResolver,
                SecureProcessing = SecureProcessing,
            };
            settings.ValidationEventHandler += (sender, e) =>
            {
                errors.Add(new XercesValidationError(e));
                ValidationEventHandler?.Invoke(this, e);
            };
            using (XercesXmlReader reader = create(settings))
            {
                while (reader.Read())
                {
                }
            }
            return new XercesValidationResult(errors);
        }

        /// <summary>Collects the errors of a JAXP schema factory or validator.</summary>
        private sealed class Collector : ErrorHandler
        {
            private readonly XercesSchemaSet? fOwner;
            internal readonly List<XercesValidationError> Items = new List<XercesValidationError>();
            private readonly List<SAXParseException> fExceptions = new List<SAXParseException>();

            internal Collector(XercesSchemaSet? owner)
            {
                fOwner = owner;
            }

            internal bool IsValid => Items.TrueForAll(e => e.Severity != XmlSeverityType.Error);

            internal bool Contains(SAXParseException e) => fExceptions.Contains(e);

            internal void Add(XmlSeverityType severity, SAXParseException e)
            {
                fExceptions.Add(e);
                var error = new XercesValidationError(severity, e);
                Items.Add(error);
                if (fOwner?.ValidationEventHandler != null)
                {
                    var exception = new XmlSchemaValidationException(e.Message, e, e.LineNumber, e.ColumnNumber);
                    fOwner.ValidationEventHandler(fOwner, new XercesValidationEventArgs(severity, exception, null, error.Key));
                }
            }

            public void Warning(SAXParseException e) => Add(XmlSeverityType.Warning, e);

            public void Error(SAXParseException e) => Add(XmlSeverityType.Error, e);

            public void FatalError(SAXParseException e)
            {
                throw e;
            }
        }
    }

    /// <summary>One validation error or warning: what <see cref="XercesSchemaSet"/> reports.</summary>
    public sealed class XercesValidationError
    {
        // Xerces' XML Schema messages start with their error code: "cvc-complex-type.2.4.a: Invalid content...".
        private static readonly Regex KeyPrefix = new Regex(@"^([a-z0-9]+(?:-[A-Za-z0-9]+)+(?:\.[A-Za-z0-9]+)*): ", RegexOptions.CultureInvariant);

        internal XercesValidationError(XmlSeverityType severity, SAXParseException e)
        {
            Severity = severity;
            Message = e.Message ?? string.Empty; // a SAXException message may be null; .NET messages are not
            Key = KeyOf(e.Message);
            LineNumber = Math.Max(e.LineNumber, 0);
            LinePosition = Math.Max(e.ColumnNumber, 0);
            SourceUri = e.SystemId;
        }

        internal XercesValidationError(XercesValidationEventArgs e)
        {
            Severity = e.Severity;
            Message = e.Message;
            Key = e.Key;
            LineNumber = Math.Max(e.Exception.LineNumber, 0);
            LinePosition = Math.Max(e.Exception.LinePosition, 0);
            SourceUri = (e.Exception.InnerException as Xni.Parser.XMLParseException)?.ExpandedSystemId;
        }

        private static string? KeyOf(string? message)
        {
            Match? match = message == null ? null : KeyPrefix.Match(message);
            return match != null && match.Success ? match.Groups[1].Value : null;
        }

        /// <summary>Error or warning.</summary>
        public XmlSeverityType Severity { get; }

        /// <summary>The message, as Xerces words it.</summary>
        public string Message { get; }

        /// <summary>The XML Schema error code (for example <c>cvc-complex-type.2.4.a</c>, the constraint of the
        /// XML Schema recommendation that failed), or null when the error has none.</summary>
        public string? Key { get; }

        /// <summary>The line of the error, or 0 when unknown.</summary>
        public int LineNumber { get; }

        /// <summary>The column of the error, or 0 when unknown.</summary>
        public int LinePosition { get; }

        /// <summary>The URI of the document the error is in, or null when unknown.</summary>
        public string? SourceUri { get; }

        /// <summary>"source(line,column): error message", as compilers report.</summary>
        public override string ToString()
        {
            string where = SourceUri ?? "";
            if (LineNumber > 0)
            {
                where += "(" + LineNumber + "," + LinePosition + ")";
            }
            return (where.Length > 0 ? where + ": " : "") + (Severity == XmlSeverityType.Error ? "error " : "warning ") + Message;
        }
    }

    /// <summary>The result of <see cref="XercesSchemaSet"/> validation: valid or not, and every error and warning.</summary>
    public sealed class XercesValidationResult
    {
        internal XercesValidationResult(List<XercesValidationError> errors)
        {
            Errors = errors.AsReadOnly();
            IsValid = errors.TrueForAll(e => e.Severity != XmlSeverityType.Error);
        }

        /// <summary>True when there were no errors (warnings do not count).</summary>
        public bool IsValid { get; }

        /// <summary>The errors and warnings, in document order.</summary>
        public IReadOnlyList<XercesValidationError> Errors { get; }

        /// <summary>Throws <see cref="XmlSchemaValidationException"/> for the first error, if there is one;
        /// returns this result otherwise.</summary>
        public XercesValidationResult ThrowIfInvalid()
        {
            foreach (XercesValidationError error in Errors)
            {
                if (error.Severity == XmlSeverityType.Error)
                {
                    throw new XmlSchemaValidationException(error.Message, null, error.LineNumber, error.LinePosition);
                }
            }
            return this;
        }
    }

    /// <summary>The schema documents of a <see cref="XercesSchemaSet"/> are not valid, or could not be read.</summary>
    [Serializable]
    public class XercesSchemaException : XmlSchemaException
    {
        internal XercesSchemaException(List<XercesValidationError> errors)
            : base(Describe(errors), null, First(errors)?.LineNumber ?? 0, First(errors)?.LinePosition ?? 0)
        {
            Errors = errors.AsReadOnly();
        }

        internal XercesSchemaException(string? message, Exception? inner) : base(message, inner)
        {
            Errors = new List<XercesValidationError>().AsReadOnly();
        }

        /// <summary>Every error and warning found in the schema documents.</summary>
        public IReadOnlyList<XercesValidationError> Errors { get; }

        private static XercesValidationError? First(List<XercesValidationError> errors)
        {
            return errors.Find(e => e.Severity == XmlSeverityType.Error);
        }

        private static string Describe(List<XercesValidationError> errors)
        {
            XercesValidationError? first = First(errors);
            int count = errors.FindAll(e => e.Severity == XmlSeverityType.Error).Count;
            string message = first?.ToString() ?? "The schema could not be compiled.";
            return count > 1 ? message + " (and " + (count - 1) + " more errors)" : message;
        }
    }
}
