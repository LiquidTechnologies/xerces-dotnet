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
// (org/apache/xerces/stax/events/EntityDeclarationImpl.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    public sealed class EntityDeclarationImpl : XMLEventImpl, EntityDeclaration
    {
        private readonly string fPublicId;

        private readonly string fSystemId;

        private readonly string fName;

        private readonly string fNotationName;

        /// <summary>Constructor for an implementation of <see cref="EntityDeclaration"/>.</summary>
        /// <param name="publicId">the entity's public identifier, or null</param>
        /// <param name="systemId">the entity's system identifier</param>
        /// <param name="name">the entity's name</param>
        /// <param name="notationName">the name of the associated notation</param>
        /// <param name="location">the <see cref="Location"/></param>
        public EntityDeclarationImpl(string publicId, string systemId, string name, string notationName, Location location) : base(ENTITY_DECLARATION, location)
        {

            fPublicId = publicId;
            fSystemId = systemId;
            fName = name;
            fNotationName = notationName;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EntityDeclaration.PublicId"/>
        public string PublicId
        {
            get
            {
                return fPublicId;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EntityDeclaration.SystemId"/>
        public string SystemId
        {
            get
            {
                return fSystemId;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EntityDeclaration.Name"/>
        public string Name
        {
            get
            {
                return fName;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EntityDeclaration.NotationName"/>
        public string NotationName
        {
            get
            {
                return fNotationName;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EntityDeclaration.ReplacementText"/>
        public string ReplacementText
        {
            get
            {
                // TODO Auto-generated method stub
                return null;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EntityDeclaration.BaseURI"/>
        public string BaseURI
        {
            get
            {
                // TODO Auto-generated method stub
                return null;
            }
        }

        public override void WriteAsEncodedUnicode(TextWriter writer)
        {
            try {
                writer.Write("<!ENTITY ");
                writer.Write(fName);
                if (fPublicId != null) {
                    writer.Write(" PUBLIC \"");
                    writer.Write(fPublicId);
                    writer.Write("\" \"");
                    writer.Write(fSystemId);
                    writer.Write('"');
                }
                else {
                    writer.Write(" SYSTEM \"");
                    writer.Write(fSystemId);
                    writer.Write('"');
                }
                if (fNotationName != null) {
                    writer.Write(" NDATA ");
                    writer.Write(fNotationName);
                }
                writer.Write('>');
            }
            catch (IOException ioe) {
                throw new XMLStreamException(ioe);
            }
        }
    }
}
