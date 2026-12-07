/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.SystemXml
{
    /// <summary>
    /// The Xerces parser configuration behind <see cref="XercesXmlReader"/>, <see cref="XercesDom"/>,
    /// <see cref="XercesSax"/> and <see cref="XercesSchemaSet"/>: one place that turns
    /// <see cref="XercesXmlReaderSettings"/> into Xerces features and properties, so every entry point
    /// applies the settings the same way.
    /// </summary>
    /// <remarks>
    /// It also hands the XML Schema version to the schema validator. The configuration makes its
    /// validator when the pipeline is built for a document, and does not recognize the validator's
    /// <c>validation/schema/version</c> property before that, so the version is set on the validator each
    /// time the pipeline is built (before it is reset, which keeps the version).
    /// </remarks>
    internal sealed class XercesParserConfiguration : XIncludeAwareParserConfiguration
    {
        private const string NAMESPACES_ID = "http://xml.org/sax/features/namespaces";
        private const string VALIDATION_ID = "http://xml.org/sax/features/validation";
        private const string SCHEMA_VALIDATION_ID = "http://apache.org/xml/features/validation/schema";
        private const string DYNAMIC_VALIDATION_ID = "http://apache.org/xml/features/validation/dynamic";
        private const string XINCLUDE_ID = "http://apache.org/xml/features/xinclude";
        private const string DISALLOW_DOCTYPE_ID = "http://apache.org/xml/features/disallow-doctype-decl";
        private const string LOAD_EXTERNAL_DTD_ID = "http://apache.org/xml/features/nonvalidating/load-external-dtd";
        private const string USE_GRAMMAR_POOL_ONLY_ID = "http://apache.org/xml/features/internal/validation/schema/use-grammar-pool-only";
        private const string GRAMMAR_POOL_ID = "http://apache.org/xml/properties/internal/grammar-pool";
        private const string EXTERNAL_SCHEMA_LOCATION_ID = "http://apache.org/xml/properties/schema/external-schemaLocation";
        private const string EXTERNAL_NONS_SCHEMA_LOCATION_ID = "http://apache.org/xml/properties/schema/external-noNamespaceSchemaLocation";
        private const string SCHEMA_VERSION_ID = "http://apache.org/xml/properties/validation/schema/version";
        private const string SECURITY_MANAGER_ID = "http://apache.org/xml/properties/security-manager";

        private string? fSchemaVersion;

        /// <summary>A configuration with <paramref name="settings"/> applied.</summary>
        internal XercesParserConfiguration(XercesXmlReaderSettings? settings)
        {
            Apply(settings ?? new XercesXmlReaderSettings());
        }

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
            if (fSchemaVersion != null && fSchemaValidator != null)
            {
                fSchemaValidator.SetProperty(SCHEMA_VERSION_ID, fSchemaVersion);
            }
        }

        private void Apply(XercesXmlReaderSettings s)
        {
            SetFeature(NAMESPACES_ID, true);
            SetFeature(XINCLUDE_ID, s.XIncludeAware);
            Apis.Javax.Xml.Validation.Schema? compiled = s.EffectiveSchema;
            bool schema = s.SchemaValidation || compiled != null;
            if (schema || s.DtdValidation)
            {
                SetFeature(VALIDATION_ID, true);
                SetFeature(SCHEMA_VALIDATION_ID, schema);
            }
            if (s.DynamicValidation)
            {
                SetFeature(DYNAMIC_VALIDATION_ID, true);
            }
            string? version = s.SchemaVersion == XercesSchemaVersion.Xsd11 ? Constants.W3C_XML_SCHEMA11_NS_URI : null;
            if (s.Properties.TryGetValue(SCHEMA_VERSION_ID, out object? versionProperty))
            {
                version = (string?)versionProperty;
            }
            if (compiled is XSGrammarPoolContainer container)
            {
                SetProperty(GRAMMAR_POOL_ID, container.GrammarPool);
                SetFeature(USE_GRAMMAR_POOL_ONLY_ID, container.IsFullyComposed);
                version = container.XMLSchemaVersion;
            }
            else if (compiled != null)
            {
                throw new ArgumentException("The Schema was not made by a Xerces SchemaFactory.");
            }
            if (s.ExternalSchemaLocation != null)
            {
                SetProperty(EXTERNAL_SCHEMA_LOCATION_ID, s.ExternalSchemaLocation);
            }
            if (s.ExternalNoNamespaceSchemaLocation != null)
            {
                SetProperty(EXTERNAL_NONS_SCHEMA_LOCATION_ID, s.ExternalNoNamespaceSchemaLocation);
            }
            switch (s.DtdProcessing)
            {
                case DtdProcessing.Prohibit:
                    SetFeature(DISALLOW_DOCTYPE_ID, true);
                    break;
                case DtdProcessing.Ignore:
                    SetFeature(LOAD_EXTERNAL_DTD_ID, false);
                    break;
            }
            Util.SecurityManager? securityManager = CreateSecurityManager(s);
            if (securityManager != null)
            {
                SetProperty(SECURITY_MANAGER_ID, securityManager);
            }
            if (s.EntityResolver != null)
            {
                EntityResolver = s.EntityResolver;
            }
            else if (s.XmlResolver != null)
            {
                EntityResolver = new XmlResolverEntityResolver(s.XmlResolver);
            }
            foreach (KeyValuePair<string, bool> feature in s.Features)
            {
                SetFeature(feature.Key, feature.Value);
            }
            foreach (KeyValuePair<string, object?> property in s.Properties)
            {
                if (property.Key != SCHEMA_VERSION_ID)
                {
                    SetProperty(property.Key, property.Value);
                }
            }
            if (schema)
            {
                fSchemaVersion = version;
            }
        }

        /// <summary>The Xerces security manager the settings ask for, or null for none.</summary>
        internal static Util.SecurityManager? CreateSecurityManager(XercesXmlReaderSettings s)
        {
            if (!s.SecureProcessing && s.EntityExpansionLimit == null && s.MaxOccurNodeLimit == null)
            {
                return null;
            }
            var securityManager = new Util.SecurityManager();
            if (s.EntityExpansionLimit != null)
            {
                securityManager.EntityExpansionLimit = s.EntityExpansionLimit.Value;
            }
            if (s.MaxOccurNodeLimit != null)
            {
                securityManager.MaxOccurNodeLimit = s.MaxOccurNodeLimit.Value;
            }
            return securityManager;
        }

        /// <summary>
        /// The .NET exception for an exception from the Xerces pipeline: <see cref="XmlException"/> for a
        /// well-formedness error (with its line and position), the exception itself for .NET XML and I/O
        /// exceptions, and <see cref="XmlException"/> for other Xerces errors.
        /// </summary>
        internal static Exception Translate(Exception e)
        {
            for (Exception? cause = e; cause != null; cause = cause.InnerException)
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
    }

    /// <summary>
    /// Reports Xerces errors as <see cref="XercesXmlReaderSettings"/> says: warnings and errors to its
    /// <c>ValidationEventHandler</c> (an error throws <see cref="XmlSchemaValidationException"/> when
    /// there is no handler), fatal errors by throwing.
    /// </summary>
    internal sealed class XercesErrorReporter : XMLErrorHandler
    {
        private readonly XercesXmlReaderSettings fSettings;
        private readonly object fSender;

        internal XercesErrorReporter(XercesXmlReaderSettings settings, object sender)
        {
            fSettings = settings;
            fSender = sender;
        }

        internal static XmlSchemaValidationException ToException(XMLParseException exception)
        {
            return new XmlSchemaValidationException(exception.Message, exception, exception.LineNumber, exception.ColumnNumber);
        }

        public void Warning(string domain, string key, XMLParseException exception)
        {
            if (fSettings.HasValidationEventHandler)
            {
                fSettings.OnValidationEvent(fSender, new XercesValidationEventArgs(XmlSeverityType.Warning, ToException(exception), domain, key));
            }
        }

        public void Error(string domain, string key, XMLParseException exception)
        {
            XmlSchemaValidationException error = ToException(exception);
            if (!fSettings.HasValidationEventHandler)
            {
                throw error;
            }
            fSettings.OnValidationEvent(fSender, new XercesValidationEventArgs(XmlSeverityType.Error, error, domain, key));
        }

        public void FatalError(string domain, string key, XMLParseException exception)
        {
            throw exception;
        }
    }
}
