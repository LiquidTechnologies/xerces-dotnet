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
// (org/apache/xerces/stax/events/EntityReferenceImpl.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    public sealed class EntityReferenceImpl : XMLEventImpl, EntityReference
    {
        /// <summary>The name of the entity.</summary>
        private readonly string fName;

        /// <summary>The entity declaration for this entity reference.</summary>
        private readonly EntityDeclaration fDecl;

        /// <summary>Constructor.</summary>
        /// <param name="decl"></param>
        /// <param name="location"></param>
        public EntityReferenceImpl(EntityDeclaration decl, Location location) : this(decl != null ? decl.Name : "", decl, location)
        {
        }

        /// <summary>Constructor.</summary>
        /// <param name="name"></param>
        /// <param name="decl"></param>
        /// <param name="location"></param>
        public EntityReferenceImpl(string name, EntityDeclaration decl, Location location) : base(ENTITY_REFERENCE, location)
        {

            fName = (name != null) ? name : "";
            fDecl = decl;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EntityReference.Declaration"/>
        public EntityDeclaration Declaration
        {
            get
            {
                return fDecl;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.EntityReference.Name"/>
        public string Name
        {
            get
            {
                return fName;
            }
        }

        public override void WriteAsEncodedUnicode(TextWriter writer)
        {
            try {
                writer.Write('&');
                writer.Write(fName);
                writer.Write(';');
            }
            catch (IOException ioe) {
                throw new XMLStreamException(ioe);
            }
        }
    }
}
