/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.IO;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.SystemXml
{
    /// <summary>
    /// Parses .NET inputs with the Xerces SAX parser: the events go to a SAX
    /// <see cref="ContentHandler"/> (usually a subclass of
    /// <see cref="Apis.Org.Xml.Sax.Helpers.DefaultHandler"/>).
    /// </summary>
    /// <remarks>
    /// <para>The settings are those of <see cref="XercesXmlReader"/>. Errors are reported the same way:
    /// validation errors to <see cref="XercesXmlReaderSettings.ValidationEventHandler"/> (or thrown as
    /// <see cref="System.Xml.Schema.XmlSchemaValidationException"/> without a handler), well-formedness
    /// errors thrown as <see cref="XmlException"/>. The handler's own <see cref="ErrorHandler"/> methods
    /// are not called. A handler that is also a <see cref="DTDHandler"/>, <see cref="LexicalHandler"/> or
    /// <see cref="DeclHandler"/> gets those events too.</para>
    /// <para>For pull-style streaming, <see cref="XercesXmlReader"/> is usually simpler.</para>
    /// </remarks>
    public static class XercesSax
    {
        private const string LEXICAL_HANDLER = "http://xml.org/sax/properties/lexical-handler";
        private const string DECLARATION_HANDLER = "http://xml.org/sax/properties/declaration-handler";

        /// <summary>Parses a stream. Give <paramref name="baseUri"/> when the document refers to other files
        /// by relative URI.</summary>
        public static void Parse(Stream input, ContentHandler handler, XercesXmlReaderSettings? settings = null, string? baseUri = null)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }
            Parse(new XMLInputSource(null, baseUri, null, input, null), handler, settings);
        }

        /// <summary>Parses a text reader.</summary>
        public static void Parse(TextReader input, ContentHandler handler, XercesXmlReaderSettings? settings = null, string? baseUri = null)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }
            Parse(new XMLInputSource(null, baseUri, null, input, null), handler, settings);
        }

        /// <summary>Parses the document at a file path or URL.</summary>
        public static void Parse(string uriOrPath, ContentHandler handler, XercesXmlReaderSettings? settings = null)
        {
            if (uriOrPath == null)
            {
                throw new ArgumentNullException(nameof(uriOrPath));
            }
            Parse(new XMLInputSource(null, uriOrPath, null), handler, settings);
        }

        /// <summary>Parses the document at a URI.</summary>
        public static void Parse(Uri uri, ContentHandler handler, XercesXmlReaderSettings? settings = null)
        {
            if (uri == null)
            {
                throw new ArgumentNullException(nameof(uri));
            }
            Parse(uri.IsAbsoluteUri ? uri.AbsoluteUri : uri.OriginalString, handler, settings);
        }

        /// <summary>Parses a file.</summary>
        public static void Parse(FileInfo file, ContentHandler handler, XercesXmlReaderSettings? settings = null)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }
            Parse(XercesUris.FromFile(file), handler, settings);
        }

        private static void Parse(XMLInputSource source, ContentHandler handler, XercesXmlReaderSettings? settings)
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }
            settings = settings ?? new XercesXmlReaderSettings();
            var configuration = new XercesParserConfiguration(settings);
            var parser = new SAXParser(configuration);
            parser.ContentHandler = handler;
            if (handler is DTDHandler dtdHandler)
            {
                parser.DTDHandler = dtdHandler;
            }
            if (handler is LexicalHandler lexicalHandler)
            {
                parser.SetProperty(LEXICAL_HANDLER, lexicalHandler);
            }
            if (handler is DeclHandler declHandler)
            {
                parser.SetProperty(DECLARATION_HANDLER, declHandler);
            }
            configuration.ErrorHandler = new XercesErrorReporter(settings, parser);
            try
            {
                parser.Parse(source);
            }
            catch (Exception e)
            {
                throw XercesParserConfiguration.Translate(e);
            }
        }
    }

    /// <summary>Extension methods that turn Xerces and SAX exceptions into their .NET equivalents.</summary>
    public static class XercesExceptionExtensions
    {
        /// <summary>
        /// An <see cref="XmlException"/> with the message, line and column of a
        /// <see cref="SAXParseException"/> (the exception JAXP parsers and validators throw), and the
        /// <see cref="SAXParseException"/> as its inner exception.
        /// </summary>
        public static XmlException ToXmlException(this SAXParseException exception)
        {
            if (exception == null)
            {
                throw new ArgumentNullException(nameof(exception));
            }
            return new XmlException(exception.Message, exception, exception.LineNumber, exception.ColumnNumber);
        }
    }
}
