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
// (org/apache/xerces/stax/events/CharactersImpl.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Util;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    public sealed class CharactersImpl : XMLEventImpl, Characters
    {
        private readonly string fData;

        /// <summary>Standard constructor.</summary>
        /// <param name="data">the text characters of this event</param>
        /// <param name="eventType">int value representing the type of this event. javax.xml.stream.XMLStreamConstants</param>
        /// <param name="location">Location object for this event</param>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Location"/>
        public CharactersImpl(string data, int eventType, Location location) : base(eventType, location)
        {

            fData = (data != null) ? data : "";
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Characters.Data"/>
        public string Data
        {
            get
            {
                return fData;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Characters.IsWhiteSpace"/>
        public bool IsWhiteSpace
        {
            get
            {
                int length = fData != null ? fData.Length : 0;
                if (length == 0) {
                    return false;
                }
                for (int i = 0; i < length; ++i) {
                    if (!XMLChar.IsSpace(fData[i])) {
                        return false;
                    }
                }
                return true;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Characters.IsCData"/>
        public bool IsCData
        {
            get
            {
                return CDATA == EventType;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Characters.IsIgnorableWhiteSpace"/>
        public bool IsIgnorableWhiteSpace
        {
            get
            {
                return SPACE == EventType;
            }
        }

        public override void WriteAsEncodedUnicode(TextWriter writer)
        {
            try {
                writer.Write(fData);
            }
            catch (IOException ioe) {
                throw new XMLStreamException(ioe);
            }
        }
    }
}
