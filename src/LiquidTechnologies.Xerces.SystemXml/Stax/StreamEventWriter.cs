/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.SystemXml.Stax
{
    /// <summary>
    /// A StAX <see cref="XMLEventWriter"/> over an <see cref="XMLStreamWriter"/>: each event is
    /// written with the matching stream writer call.
    /// </summary>
    public class StreamEventWriter : XMLEventWriter
    {
        private readonly XMLStreamWriter fWriter;

        public StreamEventWriter(XMLStreamWriter writer)
        {
            fWriter = writer ?? throw new ArgumentNullException(nameof(writer));
        }

        public virtual void Add(XMLEvent @event)
        {
            if (@event == null)
            {
                throw new ArgumentNullException(nameof(@event));
            }
            switch (@event.EventType)
            {
                case XMLStreamConstants.START_DOCUMENT:
                    {
                        var start = (StartDocument)@event;
                        if (start.EncodingSet())
                        {
                            fWriter.WriteStartDocument(start.CharacterEncodingScheme, start.Version);
                        }
                        else
                        {
                            fWriter.WriteStartDocument(start.Version);
                        }
                        break;
                    }
                case XMLStreamConstants.END_DOCUMENT:
                    fWriter.WriteEndDocument();
                    break;
                case XMLStreamConstants.START_ELEMENT:
                    {
                        StartElement start = @event.AsStartElement();
                        QName name = start.Name;
                        fWriter.WriteStartElement(name.Prefix, name.LocalPart, name.NamespaceURI);
                        for (Iterator i = start.Namespaces; i.HasNext();)
                        {
                            Add((XMLEvent)i.Next()!);
                        }
                        for (Iterator i = start.Attributes; i.HasNext();)
                        {
                            Add((XMLEvent)i.Next()!);
                        }
                        break;
                    }
                case XMLStreamConstants.END_ELEMENT:
                    fWriter.WriteEndElement();
                    break;
                case XMLStreamConstants.NAMESPACE:
                    {
                        var ns = (Namespace)@event;
                        if (ns.IsDefaultNamespaceDeclaration)
                        {
                            fWriter.WriteDefaultNamespace(ns.NamespaceURI);
                        }
                        else
                        {
                            fWriter.WriteNamespace(ns.Prefix, ns.NamespaceURI);
                        }
                        break;
                    }
                case XMLStreamConstants.ATTRIBUTE:
                    {
                        var attribute = (LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute)@event;
                        QName name = attribute.Name;
                        if (string.IsNullOrEmpty(name.NamespaceURI))
                        {
                            fWriter.WriteAttribute(name.LocalPart, attribute.Value);
                        }
                        else
                        {
                            fWriter.WriteAttribute(name.Prefix, name.NamespaceURI, name.LocalPart, attribute.Value);
                        }
                        break;
                    }
                case XMLStreamConstants.CHARACTERS:
                case XMLStreamConstants.SPACE:
                case XMLStreamConstants.CDATA:
                    {
                        Characters characters = @event.AsCharacters();
                        if (characters.IsCData)
                        {
                            fWriter.WriteCData(characters.Data);
                        }
                        else
                        {
                            fWriter.WriteCharacters(characters.Data);
                        }
                        break;
                    }
                case XMLStreamConstants.COMMENT:
                    fWriter.WriteComment(((Comment)@event).Text);
                    break;
                case XMLStreamConstants.PROCESSING_INSTRUCTION:
                    {
                        var pi = (ProcessingInstruction)@event;
                        fWriter.WriteProcessingInstruction(pi.Target, pi.Data);
                        break;
                    }
                case XMLStreamConstants.DTD:
                    fWriter.WriteDTD(((DTD)@event).DocumentTypeDeclaration);
                    break;
                case XMLStreamConstants.ENTITY_REFERENCE:
                    fWriter.WriteEntityRef(((EntityReference)@event).Name);
                    break;
                default:
                    throw new XMLStreamException("Unsupported event type " + @event.EventType, @event.Location);
            }
        }

        public virtual void Add(XMLEventReader reader)
        {
            if (reader == null)
            {
                throw new ArgumentNullException(nameof(reader));
            }
            while (reader.HasNext())
            {
                Add(reader.NextEvent());
            }
        }

        public virtual void Close()
        {
            fWriter.Close();
        }

        public virtual void Flush()
        {
            fWriter.Flush();
        }

        public virtual NamespaceContext? NamespaceContext
        {
            get => fWriter.NamespaceContext;
            set => fWriter.NamespaceContext = value;
        }

        public virtual string? GetPrefix(string uri)
        {
            return fWriter.GetPrefix(uri);
        }

        public virtual void SetDefaultNamespace(string? uri)
        {
            fWriter.SetDefaultNamespace(uri);
        }

        public virtual void SetPrefix(string prefix, string? uri)
        {
            fWriter.SetPrefix(prefix, uri);
        }
    }
}
