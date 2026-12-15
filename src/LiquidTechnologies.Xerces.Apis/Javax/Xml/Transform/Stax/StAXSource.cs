/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// $Id: StAXSource.java 670394 2008-06-22 18:50:36Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/stax/StAXSource.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax
{
    public class StAXSource : Source
    {
        public const string FEATURE = "http://javax.xml.transform.stax.StAXSource/feature";

        private readonly XMLStreamReader? xmlStreamReader;

        private readonly XMLEventReader? xmlEventReader;

        private readonly string? systemId;

        public StAXSource(XMLStreamReader xmlStreamReader)
        {
            if (xmlStreamReader == null) {
                throw new ArgumentException("XMLStreamReader cannot be null.");
            }
            int @event = xmlStreamReader.EventType;
            if (@event != XMLStreamConstants.START_DOCUMENT &&
                @event != XMLStreamConstants.START_ELEMENT) {
                throw new InvalidOperationException("The state of the XMLStreamReader must be START_DOCUMENT or START_ELEMENT");
            }
            this.xmlStreamReader = xmlStreamReader;
            this.xmlEventReader = null;
            this.systemId = xmlStreamReader.Location!.SystemId;
        }

        public StAXSource(XMLEventReader xmlEventReader)
        {
            if (xmlEventReader == null) {
                throw new ArgumentException("XMLEventReader cannot be null.");
            }
            XMLEvent? @event = xmlEventReader.Peek();
            if (!@event!.IsStartDocument &&
                !@event.IsStartElement) {
                throw new InvalidOperationException("The state of the XMLEventReader must be START_DOCUMENT or START_ELEMENT");
            }
            this.xmlStreamReader = null;
            this.xmlEventReader = xmlEventReader;
            this.systemId = @event.Location!.SystemId;
        }

        public virtual XMLStreamReader? XMLStreamReader
        {
            get
            {
                return xmlStreamReader;
            }
        }

        public virtual XMLEventReader? XMLEventReader
        {
            get
            {
                return xmlEventReader;
            }
        }

        public virtual string? SystemId
        {
            get
            {
                return systemId;
            }
            set
            {
                throw new NotSupportedException("Setting systemId is not supported.");
            }
        }
    }
}
