/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Util;

namespace LiquidTechnologies.Xerces.SystemXml.Stax
{
    /// <summary>
    /// A StAX <see cref="XMLEventReader"/> over an <see cref="XMLStreamReader"/>: each stream event
    /// becomes an event object made by the <see cref="XMLEventAllocator"/>.
    /// </summary>
    public class StreamEventReader : XMLEventReader
    {
        private readonly XMLStreamReader fReader;
        private readonly XMLEventAllocator fAllocator;
        private XMLEvent? fPeeked;
        private XMLEvent? fLast;
        private bool fStarted;
        private bool fDone;

        /// <summary>An event reader over <paramref name="reader"/> with the default allocator.</summary>
        public StreamEventReader(XMLStreamReader reader) : this(reader, null)
        {
        }

        /// <summary>An event reader over <paramref name="reader"/>; a null allocator is the default one.</summary>
        public StreamEventReader(XMLStreamReader reader, XMLEventAllocator? allocator)
        {
            fReader = reader ?? throw new ArgumentNullException(nameof(reader));
            fAllocator = allocator ?? new StreamEventAllocator();
        }

        public virtual bool HasNext()
        {
            return fPeeked != null || (!fDone && (!fStarted || fReader.HasNext()));
        }

        public virtual XMLEvent NextEvent()
        {
            if (fPeeked != null)
            {
                XMLEvent e = fPeeked;
                fPeeked = null;
                return fLast = e;
            }
            if (!HasNext())
            {
                throw new InvalidOperationException("No more events.");
            }
            if (fStarted)
            {
                fReader.Next();
            }
            fStarted = true;
            XMLEvent result = fAllocator.Allocate(fReader);
            if (result.IsEndDocument)
            {
                fDone = true;
            }
            return fLast = result;
        }

        public virtual object Next()
        {
            return NextEvent();
        }

        public virtual void Remove()
        {
            throw new NotSupportedException();
        }

        public virtual XMLEvent? Peek()
        {
            if (fPeeked == null && HasNext())
            {
                XMLEvent? last = fLast;
                fPeeked = NextEvent();
                fLast = last; // peeking does not change the current event
            }
            return fPeeked;
        }

        public virtual XMLEvent NextTag()
        {
            XMLEvent e = NextEvent();
            while ((e.IsCharacters && e.AsCharacters().IsWhiteSpace)
                   || e.IsProcessingInstruction
                   || e.EventType == XMLStreamConstants.COMMENT
                   || e.IsStartDocument)
            {
                e = NextEvent();
            }
            if (!e.IsStartElement && !e.IsEndElement)
            {
                throw new XMLStreamException("expected start or end tag", e.Location);
            }
            return e;
        }

        public virtual string GetElementText()
        {
            // the current event is the one NextEvent last returned (a peeked event comes after it)
            if (fLast == null || !fLast.IsStartElement)
            {
                throw new XMLStreamException("parser must be on START_ELEMENT to read next text", fLast?.Location);
            }
            var content = new StringBuilder();
            while (true)
            {
                XMLEvent e = NextEvent();
                if (e.IsEndElement)
                {
                    return content.ToString();
                }
                if (e.IsCharacters)
                {
                    content.Append(e.AsCharacters().Data);
                }
                else if (e.IsEntityReference)
                {
                    // replaced entities are reported as text; an unreplaced one has no text
                }
                else if (e.IsProcessingInstruction || e.EventType == XMLStreamConstants.COMMENT)
                {
                    // skipping
                }
                else if (e.IsEndDocument)
                {
                    throw new XMLStreamException("unexpected end of document when reading element text content", e.Location);
                }
                else if (e.IsStartElement)
                {
                    throw new XMLStreamException("element text content may not contain START_ELEMENT", e.Location);
                }
                else
                {
                    throw new XMLStreamException("Unexpected event type " + e.EventType, e.Location);
                }
            }
        }

        public virtual object? GetProperty(string name)
        {
            return fReader.GetProperty(name);
        }

        public virtual void Close()
        {
            fReader.Close();
        }
    }
}
