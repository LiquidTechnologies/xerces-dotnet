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

// $Id: StreamReaderDelegate.java 670273 2008-06-21 23:31:31Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/stream/util/StreamReaderDelegate.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Util
{
    public class StreamReaderDelegate : XMLStreamReader
    {
        private XMLStreamReader? reader;

        public StreamReaderDelegate()
        {
        }

        public StreamReaderDelegate(XMLStreamReader reader)
        {
            this.reader = reader;
        }

        public virtual XMLStreamReader? Parent
        {
            get
            {
                return reader;
            }
            set
            {
                this.reader = value;
            }
        }

        /*
        * XMLStreamReader methods
        */
        public virtual int Next()
        {
            return reader!.Next();
        }

        public virtual int NextTag()
        {
            return reader!.NextTag();
        }

        public virtual string GetElementText()
        {
            return reader!.GetElementText();
        }

        public virtual void Require(int type, string? namespaceURI, string? localName)
        {
            reader!.Require(type, namespaceURI, localName);
        }

        public virtual bool HasNext()
        {
            return reader!.HasNext();
        }

        public virtual void Close()
        {
            reader!.Close();
        }

        public virtual string? GetNamespaceURI(string prefix)
        {
            return reader!.GetNamespaceURI(prefix);
        }

        public virtual NamespaceContext NamespaceContext
        {
            get
            {
                return reader!.NamespaceContext;
            }
        }

        public virtual bool IsStartElement
        {
            get
            {
                return reader!.IsStartElement;
            }
        }

        public virtual bool IsEndElement
        {
            get
            {
                return reader!.IsEndElement;
            }
        }

        public virtual bool IsCharacters
        {
            get
            {
                return reader!.IsCharacters;
            }
        }

        public virtual bool IsWhiteSpace
        {
            get
            {
                return reader!.IsWhiteSpace;
            }
        }

        public virtual string? GetAttributeValue(string? namespaceURI, string localName)
        {
            return reader!.GetAttributeValue(namespaceURI, localName);
        }

        public virtual int AttributeCount
        {
            get
            {
                return reader!.AttributeCount;
            }
        }

        public virtual QName GetAttributeName(int index)
        {
            return reader!.GetAttributeName(index);
        }

        public virtual string GetAttributePrefix(int index)
        {
            return reader!.GetAttributePrefix(index);
        }

        public virtual string? GetAttributeNamespace(int index)
        {
            return reader!.GetAttributeNamespace(index);
        }

        public virtual string GetAttributeLocalName(int index)
        {
            return reader!.GetAttributeLocalName(index);
        }

        public virtual string GetAttributeType(int index)
        {
            return reader!.GetAttributeType(index);
        }

        public virtual string GetAttributeValue(int index)
        {
            return reader!.GetAttributeValue(index);
        }

        public virtual bool IsAttributeSpecified(int index)
        {
            return reader!.IsAttributeSpecified(index);
        }

        public virtual int NamespaceCount
        {
            get
            {
                return reader!.NamespaceCount;
            }
        }

        public virtual string? GetNamespacePrefix(int index)
        {
            return reader!.GetNamespacePrefix(index);
        }

        public virtual string GetNamespaceURI(int index)
        {
            return reader!.GetNamespaceURI(index);
        }

        public virtual int EventType
        {
            get
            {
                return reader!.EventType;
            }
        }

        public virtual string? Text
        {
            get
            {
                return reader!.Text;
            }
        }

        public virtual int GetTextCharacters(int sourceStart, char[] target, int targetStart, int length)
        {
            return reader!.GetTextCharacters(sourceStart, target, targetStart,
                    length);
        }

        public virtual char[] TextCharacters
        {
            get
            {
                return reader!.TextCharacters;
            }
        }

        public virtual int TextStart
        {
            get
            {
                return reader!.TextStart;
            }
        }

        public virtual int TextLength
        {
            get
            {
                return reader!.TextLength;
            }
        }

        public virtual string? Encoding
        {
            get
            {
                return reader!.Encoding;
            }
        }

        public virtual bool HasText()
        {
            return reader!.HasText();
        }

        public virtual Location Location
        {
            get
            {
                return reader!.Location;
            }
        }

        public virtual QName Name
        {
            get
            {
                return reader!.Name;
            }
        }

        public virtual string LocalName
        {
            get
            {
                return reader!.LocalName;
            }
        }

        public virtual bool HasName()
        {
            return reader!.HasName();
        }

        public virtual string? NamespaceURI
        {
            get
            {
                return reader!.NamespaceURI;
            }
        }

        public virtual string? Prefix
        {
            get
            {
                return reader!.Prefix;
            }
        }

        public virtual string? Version
        {
            get
            {
                return reader!.Version;
            }
        }

        public virtual bool IsStandalone
        {
            get
            {
                return reader!.IsStandalone;
            }
        }

        public virtual bool StandaloneSet()
        {
            return reader!.StandaloneSet();
        }

        public virtual string? CharacterEncodingScheme
        {
            get
            {
                return reader!.CharacterEncodingScheme;
            }
        }

        public virtual string? PITarget
        {
            get
            {
                return reader!.PITarget;
            }
        }

        public virtual string? PIData
        {
            get
            {
                return reader!.PIData;
            }
        }

        public virtual object? GetProperty(string name)
        {
            return reader!.GetProperty(name);
        }
    }
}
