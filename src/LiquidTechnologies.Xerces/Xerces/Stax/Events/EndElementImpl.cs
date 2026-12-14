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
// (org/apache/xerces/stax/events/EndElementImpl.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    public sealed class EndElementImpl : ElementImpl, EndElement
    {
        /// <param name="location">The location object for this event.</param>
        public EndElementImpl(QName name, Iterator namespaces, Location location) : base(name, false, namespaces, location)
        {
        }

        public override void WriteAsEncodedUnicode(TextWriter writer)
        {
            try {
                // Write end tags.
                writer.Write("</");
                QName name = Name;
                string prefix = name.Prefix;
                if (prefix != null && prefix.Length > 0) {
                    writer.Write(prefix);
                    writer.Write(':');
                }
                writer.Write(name.LocalPart);
                writer.Write('>');
            }
            catch (IOException ioe) {
                throw new XMLStreamException(ioe);
            }
        }
    }
}
