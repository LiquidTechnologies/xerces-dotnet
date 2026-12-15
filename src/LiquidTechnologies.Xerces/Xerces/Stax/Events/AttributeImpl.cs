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
// (org/apache/xerces/stax/events/AttributeImpl.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using Attribute = LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Stax.Events
{
    public class AttributeImpl : XMLEventImpl, Attribute
    {
        private readonly bool fIsSpecified;

        private readonly QName fName;

        private readonly string fValue;

        private readonly string fDtdType;

        /// <summary>Constructor.</summary>
        public AttributeImpl(QName name, string value, string dtdType, bool isSpecified, Location location) : this(ATTRIBUTE, name, value, dtdType, isSpecified, location)
        {
        }

        protected internal AttributeImpl(int type, QName name, string value, string dtdType, bool isSpecified, Location location) : base(type, location)
        {

            fName = name;
            fValue = value;
            fDtdType = dtdType;
            fIsSpecified = isSpecified;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute.Name"/>
        public QName Name
        {
            get
            {
                return fName;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute.Value"/>
        public string Value
        {
            get
            {
                return fValue;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute.DTDType"/>
        public string DTDType
        {
            get
            {
                return fDtdType;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events.Attribute.IsSpecified"/>
        public bool IsSpecified
        {
            get
            {
                return fIsSpecified;
            }
        }

        public sealed override void WriteAsEncodedUnicode(TextWriter writer)
        {
            try {
                // Write name
                string prefix = fName.Prefix;
                if (prefix != null && prefix.Length > 0) {
                    writer.Write(prefix);
                    writer.Write(':');
                }
                writer.Write(fName.LocalPart);
                // Write value
                writer.Write("=\"");
                writer.Write(fValue);
                writer.Write('"');
            }
            catch (IOException ioe) {
                throw new XMLStreamException(ioe);
            }
        }
    }
}
