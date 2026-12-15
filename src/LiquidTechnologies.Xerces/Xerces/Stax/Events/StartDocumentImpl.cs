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
// (org/apache/xerces/stax/events/StartDocumentImpl.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    public sealed class StartDocumentImpl : XMLEventImpl, StartDocument
    {
        private readonly string fCharEncoding;

        private readonly bool fEncodingSet;

        private readonly string fVersion;

        private readonly bool fIsStandalone;

        private readonly bool fStandaloneSet;

        /// <param name="location"></param>
        public StartDocumentImpl(string charEncoding, bool encodingSet, bool isStandalone, bool standaloneSet, string version, Location location) : base(START_DOCUMENT, location)
        {

            fCharEncoding = charEncoding;
            fEncodingSet = encodingSet;
            fIsStandalone = isStandalone;
            fStandaloneSet = standaloneSet;
            fVersion = version;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartDocument.SystemId"/>
        public string SystemId
        {
            get
            {
                return Location.SystemId;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartDocument.CharacterEncodingScheme"/>
        public string CharacterEncodingScheme
        {
            get
            {
                return fCharEncoding;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartDocument.EncodingSet"/>
        public bool EncodingSet()
        {
            return fEncodingSet;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartDocument.IsStandalone"/>
        public bool IsStandalone
        {
            get
            {
                return fIsStandalone;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartDocument.StandaloneSet"/>
        public bool StandaloneSet()
        {
            return fStandaloneSet;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.StartDocument.Version"/>
        public string Version
        {
            get
            {
                return fVersion;
            }
        }

        public override void WriteAsEncodedUnicode(TextWriter writer)
        {
            try {
                writer.Write("<?xml version=\"");
                writer.Write(fVersion != null && fVersion.Length > 0 ? fVersion : "1.0");
                writer.Write('"');
                if (EncodingSet()) {
                    writer.Write(" encoding=\"");
                    writer.Write(fCharEncoding);
                    writer.Write('"');
                }
                if (StandaloneSet()) {
                    writer.Write(" standalone=\"");
                    writer.Write(fIsStandalone ? "yes" : "no");
                    writer.Write('"');
                }
                writer.Write("?>");
            }
            catch (IOException ioe) {
                throw new XMLStreamException(ioe);
            }
        }
    }
}
