/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.IO;
using System.Text;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.SystemXml
{
    /// <summary>
    /// Loads Xerces DOM documents from .NET inputs and saves them to .NET outputs: the
    /// <c>DocumentBuilderFactory</c>, <c>DOMImplementationLS</c>, <c>LSSerializer</c> and <c>LSOutput</c>
    /// steps in one call each.
    /// </summary>
    /// <remarks>
    /// <para>Loading takes the same <see cref="XercesXmlReaderSettings"/> as <see cref="XercesXmlReader"/>:
    /// DTD or XML Schema validation, XInclude, an <see cref="XmlResolver"/>, the security limits and any
    /// Xerces feature or property. Validation errors go to the settings'
    /// <see cref="XercesXmlReaderSettings.ValidationEventHandler"/>; without a handler the first one throws
    /// <see cref="System.Xml.Schema.XmlSchemaValidationException"/>. A well-formedness error throws
    /// <see cref="XmlException"/> with its line and position. Nothing is written to the console.</para>
    /// <para>As in Xerces-J, the parser closes the input stream or reader when it has read the
    /// document.</para>
    /// <para>The documents are Xerces DOM documents (<see cref="Document"/>); see
    /// <see cref="XercesDomExtensions.ToXmlDocument"/> for a <see cref="XmlDocument"/>.</para>
    /// </remarks>
    public static class XercesDom
    {
        // ---- loading ----

        /// <summary>Loads a document from a stream. Give <paramref name="baseUri"/> when the document refers to
        /// other files (a DTD, XInclude, schema locations) by relative URI.</summary>
        public static Document Load(Stream input, XercesXmlReaderSettings? settings = null, string? baseUri = null)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }
            return Load(new XMLInputSource(null, baseUri, null, input, null), settings);
        }

        /// <summary>Loads a document from a text reader. Give <paramref name="baseUri"/> when the document
        /// refers to other files by relative URI.</summary>
        public static Document Load(TextReader input, XercesXmlReaderSettings? settings = null, string? baseUri = null)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }
            return Load(new XMLInputSource(null, baseUri, null, input, null), settings);
        }

        /// <summary>Loads the document at a file path or URL (opened by Xerces, or by the settings'
        /// <see cref="XercesXmlReaderSettings.XmlResolver"/>).</summary>
        public static Document Load(string uriOrPath, XercesXmlReaderSettings? settings = null)
        {
            if (uriOrPath == null)
            {
                throw new ArgumentNullException(nameof(uriOrPath));
            }
            return Load(new XMLInputSource(null, uriOrPath, null), settings);
        }

        /// <summary>Loads the document at a URI.</summary>
        public static Document Load(Uri uri, XercesXmlReaderSettings? settings = null)
        {
            if (uri == null)
            {
                throw new ArgumentNullException(nameof(uri));
            }
            return Load(uri.IsAbsoluteUri ? uri.AbsoluteUri : uri.OriginalString, settings);
        }

        /// <summary>Loads a document from a file.</summary>
        public static Document Load(FileInfo file, XercesXmlReaderSettings? settings = null)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }
            return Load(XercesUris.FromFile(file), settings);
        }

        /// <summary>Loads a document from a string of XML.</summary>
        public static Document LoadXml(string xml, XercesXmlReaderSettings? settings = null, string? baseUri = null)
        {
            if (xml == null)
            {
                throw new ArgumentNullException(nameof(xml));
            }
            return Load(new StringReader(xml), settings, baseUri);
        }

        private static Document Load(XMLInputSource source, XercesXmlReaderSettings? settings)
        {
            settings = settings ?? new XercesXmlReaderSettings();
            var configuration = new XercesParserConfiguration(settings);
            var parser = new DOMParser(configuration);
            configuration.ErrorHandler = new XercesErrorReporter(settings, parser);
            try
            {
                parser.Parse(source);
                return parser.Document;
            }
            catch (Exception e)
            {
                throw XercesParserConfiguration.Translate(e);
            }
            finally
            {
                parser.DropDocumentReferences();
            }
        }

        // ---- saving ----

        /// <summary>Writes a node (a whole document, or an element and its content) to a stream, encoded as
        /// <see cref="XercesWriterSettings.Encoding"/> (UTF-8 by default).</summary>
        public static void Save(Node node, Stream output, XercesWriterSettings? settings = null)
        {
            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }
            settings = settings ?? new XercesWriterSettings();
            Write(node, settings, o =>
            {
                o.ByteStream = output;
                o.Encoding = (settings.Encoding ?? new UTF8Encoding(false)).WebName.ToUpperInvariant();
            });
        }

        /// <summary>Writes a node to a text writer. The XML declaration names
        /// <see cref="XercesWriterSettings.Encoding"/> when it is set.</summary>
        public static void Save(Node node, TextWriter output, XercesWriterSettings? settings = null)
        {
            if (output == null)
            {
                throw new ArgumentNullException(nameof(output));
            }
            settings = settings ?? new XercesWriterSettings();
            Write(node, settings, o =>
            {
                o.CharacterStream = output;
                if (settings.Encoding != null)
                {
                    o.Encoding = settings.Encoding.WebName.ToUpperInvariant();
                }
            });
            output.Flush();
        }

        /// <summary>Writes a node to a file (created or overwritten).</summary>
        public static void Save(Node node, string path, XercesWriterSettings? settings = null)
        {
            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }
            using (var stream = File.Create(path))
            {
                Save(node, stream, settings);
            }
        }

        /// <summary>Writes a node to a file (created or overwritten).</summary>
        public static void Save(Node node, FileInfo file, XercesWriterSettings? settings = null)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }
            Save(node, file.FullName, settings);
        }

        /// <summary>The XML text of a node. There is no XML declaration unless
        /// <see cref="XercesWriterSettings.OmitXmlDeclaration"/> is false.</summary>
        public static string ToXmlString(Node node, XercesWriterSettings? settings = null)
        {
            settings = settings ?? new XercesWriterSettings { OmitXmlDeclaration = true };
            var writer = new StringWriter();
            Save(node, writer, settings);
            return writer.ToString();
        }

        private static void Write(Node node, XercesWriterSettings settings, Action<LSOutput> target)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }
            var implementation = (DOMImplementationLS)CoreDOMImplementationImpl.GetDOMImplementation();
            LSSerializer serializer = implementation.CreateLSSerializer();
            DOMConfiguration config = serializer.DomConfig;
            config.SetParameter("format-pretty-print", settings.Indent);
            config.SetParameter("xml-declaration", !settings.OmitXmlDeclaration);
            var errors = new FirstError();
            config.SetParameter("error-handler", errors);
            if (settings.NewLine != null)
            {
                serializer.NewLine = settings.NewLine;
            }
            LSOutput output = implementation.CreateLSOutput();
            target(output);
            if (!serializer.Write(node, output))
            {
                throw new XmlException(errors.Message ?? "The node could not be serialized.", errors.Exception);
            }
        }

        private sealed class FirstError : DOMErrorHandler
        {
            internal string? Message;
            internal Exception? Exception;

            public bool HandleError(DOMError error)
            {
                if (Message == null && error.Severity != DOMErrorConstants.SEVERITY_WARNING)
                {
                    Message = error.Message;
                    Exception = error.RelatedException as Exception;
                }
                return true;
            }
        }
    }

    /// <summary>How <see cref="XercesDom"/> writes XML.</summary>
    public class XercesWriterSettings
    {
        /// <summary>Indent the output (the DOM <c>format-pretty-print</c> parameter).</summary>
        public bool Indent { get; set; }

        /// <summary>Leave out the <c>&lt;?xml ...?&gt;</c> declaration (the DOM <c>xml-declaration</c>
        /// parameter, inverted).</summary>
        public bool OmitXmlDeclaration { get; set; }

        /// <summary>The output encoding: the bytes written to a stream, and the name in the XML declaration.
        /// Null is UTF-8 for streams; for a text writer null leaves the declaration to the serializer.</summary>
        public Encoding? Encoding { get; set; }

        /// <summary>The line break to write; null is the serializer's default.</summary>
        public string? NewLine { get; set; }
    }

    /// <summary>Extension methods for Xerces DOM nodes and <see cref="XmlDocument"/>.</summary>
    public static class XercesDomExtensions
    {
        /// <summary>The XML text of the node (no XML declaration unless the settings ask for one).</summary>
        public static string ToXmlString(this Node node, XercesWriterSettings? settings = null)
        {
            return XercesDom.ToXmlString(node, settings);
        }

        /// <summary>A <see cref="XmlDocument"/> copy of a Xerces document (<see cref="XmlDocumentConverter.ToXmlDocument"/>).</summary>
        public static XmlDocument ToXmlDocument(this Document document)
        {
            return XmlDocumentConverter.ToXmlDocument(document);
        }

        /// <summary>A Xerces DOM copy of a <see cref="XmlDocument"/> (<see cref="XmlDocumentConverter.ToXercesDocument"/>).</summary>
        public static Document ToXercesDocument(this XmlDocument document)
        {
            return XmlDocumentConverter.ToXercesDocument(document);
        }
    }

    internal static class XercesUris
    {
        /// <summary>The <c>file:</c> URI of a file, as Xerces expects a system id.</summary>
        internal static string FromFile(FileInfo file)
        {
            return new Uri(file.FullName).AbsoluteUri;
        }
    }
}
