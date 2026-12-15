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
// (org/apache/xerces/stax/events/NotationDeclarationImpl.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    public sealed class NotationDeclarationImpl : XMLEventImpl, NotationDeclaration
    {
        private readonly string fSystemId;

        private readonly string fPublicId;

        private readonly string fName;

        /// <summary>Constructor for an implementation of <see cref="NotationDeclaration"/>.</summary>
        /// <param name="name">the name</param>
        /// <param name="publicId">the public identifier for the notation declaration</param>
        /// <param name="systemId">the system identifier for the notation declaration</param>
        /// <param name="location">the location object for the notation declaration</param>
        /// <seealso cref="Location"/>
        public NotationDeclarationImpl(string name, string publicId, string systemId, Location location) : base(NOTATION_DECLARATION, location)
        {

            fName = name;
            fPublicId = publicId;
            fSystemId = systemId;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.NotationDeclaration.Name"/>
        public string Name
        {
            get
            {
                return fName;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.NotationDeclaration.PublicId"/>
        public string PublicId
        {
            get
            {
                return fPublicId;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.NotationDeclaration.SystemId"/>
        public string SystemId
        {
            get
            {
                return fSystemId;
            }
        }

        public override void WriteAsEncodedUnicode(TextWriter writer)
        {
            try {
                writer.Write("<!NOTATION ");
                if (fPublicId != null) {
                    writer.Write("PUBLIC \"");
                    writer.Write(fPublicId);
                    writer.Write('\"');
                    if (fSystemId != null) {
                        writer.Write(" \"");
                        writer.Write(fSystemId);
                        writer.Write('\"');
                    }
                }
                else {
                    writer.Write("SYSTEM \"");
                    writer.Write(fSystemId);
                    writer.Write('\"');
                }
                writer.Write(fName);
                writer.Write('>');
            }
            catch (IOException ioe) {
                throw new XMLStreamException(ioe);
            }
        }
    }
}
