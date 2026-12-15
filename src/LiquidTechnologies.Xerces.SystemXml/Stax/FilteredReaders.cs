/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Util;

namespace LiquidTechnologies.Xerces.SystemXml.Stax
{
    /// <summary>
    /// <c>XMLInputFactory.createFilteredReader(XMLStreamReader, StreamFilter)</c>: only the events the
    /// filter accepts are reported. The reader moves to the first accepted event when it is made.
    /// </summary>
    public class FilteredStreamReader : StreamReaderDelegate
    {
        private readonly StreamFilter fFilter;

        public FilteredStreamReader(XMLStreamReader reader, StreamFilter filter) : base(reader)
        {
            fFilter = filter ?? throw new ArgumentNullException(nameof(filter));
            while (!fFilter.Accept(this) && base.HasNext())
            {
                base.Next();
            }
        }

        public override int Next()
        {
            do
            {
                base.Next();
            } while (!fFilter.Accept(this) && base.HasNext());
            return base.EventType;
        }

        public override int NextTag()
        {
            int eventType;
            do
            {
                eventType = base.NextTag();
            } while (!fFilter.Accept(this) && base.HasNext());
            return eventType;
        }
    }

    /// <summary>
    /// <c>XMLInputFactory.createFilteredReader(XMLEventReader, EventFilter)</c>: only the events the
    /// filter accepts are returned.
    /// </summary>
    public class FilteredEventReader : EventReaderDelegate
    {
        private readonly EventFilter fFilter;
        private XMLEvent? fNext;

        public FilteredEventReader(XMLEventReader reader, EventFilter filter) : base(reader)
        {
            fFilter = filter ?? throw new ArgumentNullException(nameof(filter));
        }

        private bool Fill()
        {
            while (fNext == null && base.HasNext())
            {
                XMLEvent e = base.NextEvent();
                if (fFilter.Accept(e))
                {
                    fNext = e;
                }
            }
            return fNext != null;
        }

        public override bool HasNext()
        {
            return Fill();
        }

        public override XMLEvent NextEvent()
        {
            if (!Fill())
            {
                throw new InvalidOperationException("No more events.");
            }
            XMLEvent e = fNext!;
            fNext = null;
            return e;
        }

        public override object Next()
        {
            return NextEvent();
        }

        public override XMLEvent? Peek()
        {
            return Fill() ? fNext : null;
        }

        public override XMLEvent NextTag()
        {
            XMLEvent e = NextEvent();
            while ((e.IsCharacters && e.AsCharacters().IsWhiteSpace) || e.IsProcessingInstruction
                   || e.EventType == XMLStreamConstants.COMMENT || e.IsStartDocument)
            {
                e = NextEvent();
            }
            if (!e.IsStartElement && !e.IsEndElement)
            {
                throw new XMLStreamException("expected start or end tag", e.Location);
            }
            return e;
        }
    }
}
