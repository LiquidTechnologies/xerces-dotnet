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
// (org/apache/xerces/stax/events/DTDImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    public sealed class DTDImpl : XMLEventImpl, DTD
    {
        private readonly string fDTD;

        /// <summary>Constructor.</summary>
        public DTDImpl(string dtd, Location location) : base(XMLStreamConstants.DTD, location)
        {

            fDTD = (dtd != null) ? dtd : null;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.DTD.DocumentTypeDeclaration"/>
        public string DocumentTypeDeclaration
        {
            get
            {
                return fDTD;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.DTD.ProcessedDTD"/>
        public object ProcessedDTD
        {
            get
            {
                return null;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.DTD.Notations"/>
        public IList Notations
        {
            get
            {
                return JavaCollections.EMPTY_LIST;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.DTD.Entities"/>
        public IList Entities
        {
            get
            {
                return JavaCollections.EMPTY_LIST;
            }
        }

        public override void WriteAsEncodedUnicode(TextWriter writer)
        {
            try {
                writer.Write(fDTD);
            }
            catch (IOException ioe) {
                throw new XMLStreamException(ioe);
            }
        }
    }
}
