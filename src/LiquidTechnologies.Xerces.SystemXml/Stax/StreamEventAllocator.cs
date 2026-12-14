/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Util;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Stax;

namespace LiquidTechnologies.Xerces.SystemXml.Stax
{
    /// <summary>
    /// The default <see cref="XMLEventAllocator"/>: makes the event for the stream reader's current
    /// event with Xerces' <see cref="XMLEventFactoryImpl"/> (Xerces' StAX event classes).
    /// </summary>
    public class StreamEventAllocator : XMLEventAllocator
    {
        public virtual XMLEventAllocator NewInstance()
        {
            return new StreamEventAllocator();
        }

        public virtual void Allocate(XMLStreamReader reader, XMLEventConsumer consumer)
        {
            consumer.Add(Allocate(reader));
        }

        public virtual XMLEvent Allocate(XMLStreamReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader));
            }
            var factory = new XMLEventFactoryImpl();
            factory.SetLocation(reader.Location);
            switch (reader.EventType)
            {
                case XMLStreamConstants.START_DOCUMENT:
                    {
                        string? encoding = reader.CharacterEncodingScheme;
                        string version = reader.Version ?? "1.0";
                        // a null encoding (no encoding declaration) is reported as not set
                        return reader.StandaloneSet()
                            ? factory.CreateStartDocument(encoding, version, reader.IsStandalone)
                            : factory.CreateStartDocument(encoding, version);
                    }
                case XMLStreamConstants.END_DOCUMENT:
                    return factory.CreateEndDocument();
                case XMLStreamConstants.START_ELEMENT:
                    {
                        var attributes = new List<object>();
                        for (int i = 0; i < reader.AttributeCount; i++)
                        {
                            attributes.Add(factory.CreateAttribute(reader.GetAttributePrefix(i) ?? "",
                                reader.GetAttributeNamespace(i) ?? XMLConstants.NULL_NS_URI, reader.GetAttributeLocalName(i),
                                reader.GetAttributeValue(i)));
                        }
                        return factory.CreateStartElement(reader.Prefix ?? "", reader.NamespaceURI ?? XMLConstants.NULL_NS_URI,
                            reader.LocalName, attributes.ToIterator(), Namespaces(factory, reader).ToIterator(), reader.NamespaceContext);
                    }
                case XMLStreamConstants.END_ELEMENT:
                    return factory.CreateEndElement(reader.Prefix ?? "", reader.NamespaceURI ?? XMLConstants.NULL_NS_URI,
                        reader.LocalName, Namespaces(factory, reader).ToIterator());
                case XMLStreamConstants.CHARACTERS:
                    return factory.CreateCharacters(reader.Text);
                case XMLStreamConstants.CDATA:
                    return factory.CreateCData(reader.Text);
                case XMLStreamConstants.SPACE:
                    return factory.CreateIgnorableSpace(reader.Text);
                case XMLStreamConstants.COMMENT:
                    return factory.CreateComment(reader.Text);
                case XMLStreamConstants.PROCESSING_INSTRUCTION:
                    return factory.CreateProcessingInstruction(reader.PITarget, reader.PIData);
                case XMLStreamConstants.DTD:
                    return factory.CreateDTD(reader.Text);
                case XMLStreamConstants.ENTITY_REFERENCE:
                    return factory.CreateEntityReference(reader.LocalName, null);
                default:
                    throw new XMLStreamException("Unsupported event type " + reader.EventType, reader.Location);
            }
        }

        private static List<object> Namespaces(XMLEventFactoryImpl factory, XMLStreamReader reader)
        {
            var namespaces = new List<object>();
            for (int i = 0; i < reader.NamespaceCount; i++)
            {
                string? prefix = reader.GetNamespacePrefix(i);
                namespaces.Add(prefix == null || prefix.Length == 0
                    ? factory.CreateNamespace(reader.GetNamespaceURI(i))
                    : factory.CreateNamespace(prefix, reader.GetNamespaceURI(i)));
            }
            return namespaces;
        }
    }
}
