/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Util;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;

namespace LiquidTechnologies.Xerces.SystemXml.Stax
{
    /// <summary>
    /// The StAX <see cref="XMLInputFactory"/> of the .NET port: readers over <see cref="System.Xml.XmlReader"/>
    /// (<see cref="XmlReaderStreamReader"/>, <see cref="StreamEventReader"/>). It is what
    /// <c>XMLInputFactory.NewInstance()</c> returns when the <c>javax.xml.stream.XMLInputFactory</c>
    /// system property is not set (Java returns the JDK's parser).
    /// </summary>
    /// <remarks>
    /// Properties: <c>javax.xml.stream.isCoalescing</c> (default false),
    /// <c>javax.xml.stream.supportDTD</c> (default true: the DTD is processed and reported; false: it
    /// is skipped), <c>javax.xml.stream.isSupportingExternalEntities</c> (default true: external
    /// entities and the external DTD subset are resolved with <see cref="XmlUrlResolver"/>, or the
    /// <c>javax.xml.stream.resolver</c> if set), <c>javax.xml.stream.reporter</c>,
    /// <c>javax.xml.stream.allocator</c>. <see cref="System.Xml.XmlReader"/> is always namespace aware,
    /// always replaces entity references and does not validate, so <c>isNamespaceAware</c> and
    /// <c>isReplacingEntityReferences</c> accept only true and <c>isValidating</c> only false.
    /// Beyond StAX, <see cref="CreateXMLStreamReader(System.Xml.XmlReader)"/> reads a caller's
    /// <see cref="System.Xml.XmlReader"/>.
    /// </remarks>
    public class XmlReaderInputFactory : XMLInputFactory
    {
        private readonly Dictionary<string, object?> fProperties = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            { IS_NAMESPACE_AWARE, true },
            { IS_VALIDATING, false },
            { IS_COALESCING, false },
            { IS_REPLACING_ENTITY_REFERENCES, true },
            { IS_SUPPORTING_EXTERNAL_ENTITIES, true },
            { SUPPORT_DTD, true },
            { REPORTER, null },
            { RESOLVER, null },
            { ALLOCATOR, null },
        };

        public XmlReaderInputFactory()
        {
        }

        private bool Flag(string name)
        {
            return fProperties[name] is bool b && b;
        }

        /// <summary>The <see cref="XmlReaderSettings"/> the factory's readers are created with.</summary>
        public virtual XmlReaderSettings CreateReaderSettings()
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = Flag(SUPPORT_DTD) ? DtdProcessing.Parse : DtdProcessing.Ignore,
                CloseInput = false,
                IgnoreWhitespace = false,
                IgnoreComments = false,
                IgnoreProcessingInstructions = false,
            };
            XMLResolver? resolver = XMLResolver;
            if (!Flag(IS_SUPPORTING_EXTERNAL_ENTITIES))
            {
                settings.XmlResolver = null;
            }
            else if (resolver != null)
            {
                settings.XmlResolver = new StaxXmlResolver(resolver);
            }
            else
            {
                settings.XmlResolver = new XmlUrlResolver();
            }
            return settings;
        }

        /// <summary>A StAX reader over a caller's <see cref="System.Xml.XmlReader"/> (not closed with the StAX reader).</summary>
        public virtual XMLStreamReader CreateXMLStreamReader(XmlReader reader)
        {
            return new XmlReaderStreamReader(reader, false, Flag(IS_COALESCING));
        }

        private XMLStreamReader Create(TextReader reader, string? systemId)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader));
            }
            return new XmlReaderStreamReader(XmlReader.Create(reader, CreateReaderSettings(), systemId), true, Flag(IS_COALESCING));
        }

        private XMLStreamReader Create(System.IO.Stream stream, string? systemId)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }
            return new XmlReaderStreamReader(XmlReader.Create(stream, CreateReaderSettings(), systemId), true, Flag(IS_COALESCING));
        }

        public override XMLStreamReader CreateXMLStreamReader(TextReader reader)
        {
            return Create(reader, null);
        }

        public override XMLStreamReader CreateXMLStreamReader(string? systemId, TextReader reader)
        {
            return Create(reader, systemId);
        }

        public override XMLStreamReader CreateXMLStreamReader(System.IO.Stream stream)
        {
            return Create(stream, null);
        }

        public override XMLStreamReader CreateXMLStreamReader(string? systemId, System.IO.Stream stream)
        {
            return Create(stream, systemId);
        }

        public override XMLStreamReader CreateXMLStreamReader(System.IO.Stream stream, string? encoding)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }
            if (encoding == null)
            {
                return Create(stream, null);
            }
            System.Text.Encoding e;
            try
            {
                e = System.Text.Encoding.GetEncoding(encoding);
            }
            catch (ArgumentException ex)
            {
                throw new XMLStreamException("Unsupported encoding: " + encoding, ex);
            }
            return Create(new StreamReader(stream, e, false), null);
        }

        public override XMLStreamReader CreateXMLStreamReader(Source? source)
        {
            switch (source)
            {
                case StAXSource stax when stax.XMLStreamReader != null:
                    return stax.XMLStreamReader;
                case StreamSource stream:
                    if (stream.Reader != null)
                    {
                        return Create(stream.Reader, stream.SystemId);
                    }
                    if (stream.InputStream != null)
                    {
                        return Create(stream.InputStream, stream.SystemId);
                    }
                    if (stream.SystemId != null)
                    {
                        return new XmlReaderStreamReader(XmlReader.Create(stream.SystemId, CreateReaderSettings()), true, Flag(IS_COALESCING));
                    }
                    throw new ArgumentException("The StreamSource has no reader, stream or system id.");
                default:
                    throw new NotSupportedException("Unsupported Source: " + (source == null ? "null" : source.GetType().FullName));
            }
        }

        private XMLEventReader Events(XMLStreamReader reader)
        {
            return new StreamEventReader(reader, EventAllocator);
        }

        public override XMLEventReader CreateXMLEventReader(TextReader reader)
        {
            return Events(CreateXMLStreamReader(reader));
        }

        public override XMLEventReader CreateXMLEventReader(string? systemId, TextReader reader)
        {
            return Events(CreateXMLStreamReader(systemId, reader));
        }

        public override XMLEventReader CreateXMLEventReader(XMLStreamReader reader)
        {
            return Events(reader ?? throw new ArgumentNullException(nameof(reader)));
        }

        /// <summary>A StAX event reader over a caller's <see cref="System.Xml.XmlReader"/>.</summary>
        public virtual XMLEventReader CreateXMLEventReader(XmlReader reader)
        {
            return Events(CreateXMLStreamReader(reader));
        }

        public override XMLEventReader CreateXMLEventReader(Source? source)
        {
            if (source is StAXSource stax && stax.XMLEventReader != null)
            {
                return stax.XMLEventReader;
            }
            return Events(CreateXMLStreamReader(source));
        }

        public override XMLEventReader CreateXMLEventReader(System.IO.Stream stream)
        {
            return Events(CreateXMLStreamReader(stream));
        }

        public override XMLEventReader CreateXMLEventReader(System.IO.Stream stream, string? encoding)
        {
            return Events(CreateXMLStreamReader(stream, encoding));
        }

        public override XMLEventReader CreateXMLEventReader(string? systemId, System.IO.Stream stream)
        {
            return Events(CreateXMLStreamReader(systemId, stream));
        }

        public override XMLStreamReader CreateFilteredReader(XMLStreamReader reader, StreamFilter filter)
        {
            return new FilteredStreamReader(reader, filter);
        }

        public override XMLEventReader CreateFilteredReader(XMLEventReader reader, EventFilter filter)
        {
            return new FilteredEventReader(reader, filter);
        }

        public override XMLResolver? XMLResolver
        {
            get => (XMLResolver?)fProperties[RESOLVER];
            set => fProperties[RESOLVER] = value;
        }

        public override XMLReporter? XMLReporter
        {
            get => (XMLReporter?)fProperties[REPORTER];
            set => fProperties[REPORTER] = value;
        }

        public override XMLEventAllocator? EventAllocator
        {
            get => (XMLEventAllocator?)fProperties[ALLOCATOR];
            set => fProperties[ALLOCATOR] = value;
        }

        public override void SetProperty(string? name, object? value)
        {
            if (name == null || !fProperties.ContainsKey(name))
            {
                throw new ArgumentException("Property " + name + " is not supported.");
            }
            switch (name)
            {
                case IS_NAMESPACE_AWARE:
                case IS_REPLACING_ENTITY_REFERENCES:
                    if (!(value is bool t && t))
                    {
                        throw new ArgumentException("Property " + name + " must be true: System.Xml.XmlReader always works that way.");
                    }
                    break;
                case IS_VALIDATING:
                    if (!(value is bool f && !f))
                    {
                        throw new ArgumentException("Property " + name + " must be false: validating StAX parsing is not supported.");
                    }
                    break;
                case IS_COALESCING:
                case IS_SUPPORTING_EXTERNAL_ENTITIES:
                case SUPPORT_DTD:
                    if (!(value is bool))
                    {
                        throw new ArgumentException("Property " + name + " takes a bool.");
                    }
                    break;
                case REPORTER:
                    if (value != null && !(value is XMLReporter))
                    {
                        throw new ArgumentException("Property " + name + " takes an XMLReporter.");
                    }
                    break;
                case RESOLVER:
                    if (value != null && !(value is XMLResolver))
                    {
                        throw new ArgumentException("Property " + name + " takes an XMLResolver.");
                    }
                    break;
                case ALLOCATOR:
                    if (value != null && !(value is XMLEventAllocator))
                    {
                        throw new ArgumentException("Property " + name + " takes an XMLEventAllocator.");
                    }
                    break;
            }
            fProperties[name] = value;
        }

        public override object? GetProperty(string? name)
        {
            if (name == null || !fProperties.TryGetValue(name, out object? value))
            {
                throw new ArgumentException("Property " + name + " is not supported.");
            }
            return value;
        }

        public override bool IsPropertySupported(string? name)
        {
            return name != null && fProperties.ContainsKey(name);
        }
    }
}
