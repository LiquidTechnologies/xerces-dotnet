/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 * 
 *      http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/stax/events/XMLEventImpl.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Stax;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    // PORT: Java lets public classes extend this package-private class; C# needs it public.
    public abstract class XMLEventImpl : XMLEvent
    {
        /// <summary>
        /// Constant representing the type of this event.
        /// javax.xml.stream.XMLStreamConstants
        /// </summary>
        private int fEventType;

        /// <summary>Location object for this event.</summary>
        private Location fLocation;

        /// <summary>Constructor.</summary>
        internal XMLEventImpl(int eventType, Location location)
        {
            fEventType = eventType;
            if (location != null) {
                fLocation = new ImmutableLocation(location);
            }
            else {
                fLocation = EmptyLocation.GetInstance();
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.EventType"/>
        public int EventType
        {
            get
            {
                return fEventType;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.Location"/>
        public Location Location
        {
            get
            {
                return fLocation;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.IsStartElement"/>
        public bool IsStartElement
        {
            get
            {
                return START_ELEMENT == fEventType;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.IsAttribute"/>
        public bool IsAttribute
        {
            get
            {
                return ATTRIBUTE == fEventType;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.IsNamespace"/>
        public bool IsNamespace
        {
            get
            {
                return NAMESPACE == fEventType;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.IsEndElement"/>
        public bool IsEndElement
        {
            get
            {
                return END_ELEMENT == fEventType;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.IsEntityReference"/>
        public bool IsEntityReference
        {
            get
            {
                return ENTITY_REFERENCE == fEventType;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.IsProcessingInstruction"/>
        public bool IsProcessingInstruction
        {
            get
            {
                return PROCESSING_INSTRUCTION == fEventType;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.IsCharacters"/>
        public bool IsCharacters
        {
            get
            {
                return CHARACTERS == fEventType ||
                    CDATA == fEventType ||
                    SPACE == fEventType;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.IsStartDocument"/>
        public bool IsStartDocument
        {
            get
            {
                return START_DOCUMENT == fEventType;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.IsEndDocument"/>
        public bool IsEndDocument
        {
            get
            {
                return END_DOCUMENT == fEventType;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.AsStartElement"/>
        public StartElement AsStartElement()
        {
            return (StartElement) this;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.AsEndElement"/>
        public EndElement AsEndElement()
        {
            return (EndElement) this;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.AsCharacters"/>
        public Characters AsCharacters()
        {
            return (Characters) this;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.XMLEvent.SchemaType"/>
        public QName SchemaType
        {
            get
            {
                return null;
            }
        }

        public sealed override string ToString()
        {
            StringWriter writer = new StringWriter();
            try {
                WriteAsEncodedUnicode(writer);
            }
            catch (XMLStreamException) {}
            return writer.ToString();
        }

        // PORT: XMLEvent member implemented by subclasses (Java leaves it undeclared).
        public abstract void WriteAsEncodedUnicode(TextWriter writer);
    }
}
