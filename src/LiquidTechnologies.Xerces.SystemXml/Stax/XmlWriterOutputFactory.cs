/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.IO;
using System.Text;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;

namespace LiquidTechnologies.Xerces.SystemXml.Stax
{
    /// <summary>
    /// The StAX <see cref="XMLOutputFactory"/> of the .NET port: writers over
    /// <see cref="System.Xml.XmlWriter"/> (<see cref="XmlWriterStreamWriter"/>,
    /// <see cref="StreamEventWriter"/>). It is what <c>XMLOutputFactory.NewInstance()</c> returns when
    /// the <c>javax.xml.stream.XMLOutputFactory</c> system property is not set.
    /// </summary>
    /// <remarks>
    /// The one property is <c>javax.xml.stream.isRepairingNamespaces</c> (default false). Output to a
    /// stream is UTF-8 without a byte order mark unless an encoding is given. Beyond StAX,
    /// <see cref="CreateXMLStreamWriter(System.Xml.XmlWriter)"/> writes to a caller's
    /// <see cref="System.Xml.XmlWriter"/>.
    /// </remarks>
    public class XmlWriterOutputFactory : XMLOutputFactory
    {
        private bool fRepairing;

        public XmlWriterOutputFactory()
        {
        }

        /// <summary>The <see cref="XmlWriterSettings"/> the factory's writers are created with.</summary>
        public virtual XmlWriterSettings CreateWriterSettings(Encoding? encoding)
        {
            return new XmlWriterSettings
            {
                ConformanceLevel = ConformanceLevel.Auto,
                // the declaration is written by WriteStartDocument, as StAX does
                OmitXmlDeclaration = false,
                CloseOutput = false,
                Encoding = encoding ?? new UTF8Encoding(false),
                NewLineHandling = NewLineHandling.None,
                CheckCharacters = false,
            };
        }

        /// <summary>A StAX writer over a caller's <see cref="System.Xml.XmlWriter"/> (not closed with the StAX writer).</summary>
        public virtual XMLStreamWriter CreateXMLStreamWriter(XmlWriter writer)
        {
            return new XmlWriterStreamWriter(writer, false, fRepairing);
        }

        /// <summary>A StAX event writer over a caller's <see cref="System.Xml.XmlWriter"/>.</summary>
        public virtual XMLEventWriter CreateXMLEventWriter(XmlWriter writer)
        {
            return new StreamEventWriter(CreateXMLStreamWriter(writer));
        }

        public override XMLStreamWriter CreateXMLStreamWriter(TextWriter stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }
            return new XmlWriterStreamWriter(XmlWriter.Create(stream, CreateWriterSettings(null)), true, fRepairing);
        }

        public override XMLStreamWriter CreateXMLStreamWriter(System.IO.Stream stream)
        {
            return CreateXMLStreamWriter(stream, null);
        }

        public override XMLStreamWriter CreateXMLStreamWriter(System.IO.Stream stream, string? encoding)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }
            Encoding? e = null;
            if (encoding != null)
            {
                try
                {
                    e = Encoding.GetEncoding(encoding);
                }
                catch (ArgumentException ex)
                {
                    throw new XMLStreamException("Unsupported encoding: " + encoding, ex);
                }
                if (e is UTF8Encoding)
                {
                    e = new UTF8Encoding(false);
                }
            }
            return new XmlWriterStreamWriter(XmlWriter.Create(stream, CreateWriterSettings(e)), true, fRepairing);
        }

        public override XMLStreamWriter CreateXMLStreamWriter(Result? result)
        {
            switch (result)
            {
                case StAXResult stax when stax.XMLStreamWriter != null:
                    return stax.XMLStreamWriter;
                case StreamResult stream:
                    if (stream.Writer != null)
                    {
                        return CreateXMLStreamWriter(stream.Writer);
                    }
                    if (stream.OutputStream != null)
                    {
                        return CreateXMLStreamWriter(stream.OutputStream);
                    }
                    if (stream.SystemId != null)
                    {
                        string path = stream.SystemId;
                        if (Uri.TryCreate(path, UriKind.Absolute, out Uri? uri) && uri.IsFile)
                        {
                            path = uri.LocalPath;
                        }
                        return new XmlWriterStreamWriter(XmlWriter.Create(path, CreateWriterSettings(null)), true, fRepairing);
                    }
                    throw new ArgumentException("The StreamResult has no writer, stream or system id.");
                default:
                    throw new NotSupportedException("Unsupported Result: " + (result == null ? "null" : result.GetType().FullName));
            }
        }

        public override XMLEventWriter CreateXMLEventWriter(Result? result)
        {
            if (result is StAXResult stax && stax.XMLEventWriter != null)
            {
                return stax.XMLEventWriter;
            }
            return new StreamEventWriter(CreateXMLStreamWriter(result));
        }

        public override XMLEventWriter CreateXMLEventWriter(System.IO.Stream stream)
        {
            return new StreamEventWriter(CreateXMLStreamWriter(stream));
        }

        public override XMLEventWriter CreateXMLEventWriter(System.IO.Stream stream, string? encoding)
        {
            return new StreamEventWriter(CreateXMLStreamWriter(stream, encoding));
        }

        public override XMLEventWriter CreateXMLEventWriter(TextWriter stream)
        {
            return new StreamEventWriter(CreateXMLStreamWriter(stream));
        }

        public override void SetProperty(string? name, object? value)
        {
            if (name != IS_REPAIRING_NAMESPACES)
            {
                throw new ArgumentException("Property " + name + " is not supported.");
            }
            if (!(value is bool b))
            {
                throw new ArgumentException("Property " + name + " takes a bool.");
            }
            fRepairing = b;
        }

        public override object GetProperty(string? name)
        {
            if (name != IS_REPAIRING_NAMESPACES)
            {
                throw new ArgumentException("Property " + name + " is not supported.");
            }
            return fRepairing;
        }

        public override bool IsPropertySupported(string? name)
        {
            return name == IS_REPAIRING_NAMESPACES;
        }
    }
}
