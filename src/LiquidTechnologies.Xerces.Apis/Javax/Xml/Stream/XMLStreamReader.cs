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

// $Id: XMLStreamReader.java 669794 2008-06-20 05:13:36Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/stream/XMLStreamReader.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream
{
    public interface XMLStreamReader
    {
        void Close();

        int AttributeCount { get; }

        string GetAttributeLocalName(int index);

        QName GetAttributeName(int index);

        string? GetAttributeNamespace(int index);

        string GetAttributePrefix(int index);

        string GetAttributeType(int index);

        string GetAttributeValue(int index);

        string? GetAttributeValue(string? namespaceURI, string localName);

        string? CharacterEncodingScheme { get; }

        string GetElementText();

        string? Encoding { get; }

        int EventType { get; }

        string LocalName { get; }

        Location Location { get; }

        QName Name { get; }

        NamespaceContext NamespaceContext { get; }

        int NamespaceCount { get; }

        string? GetNamespacePrefix(int index);

        string? NamespaceURI { get; }

        string GetNamespaceURI(int index);

        string? GetNamespaceURI(string prefix);

        string? PIData { get; }

        string? PITarget { get; }

        string? Prefix { get; }

        object? GetProperty(string name);

        string? Text { get; }

        char[] TextCharacters { get; }

        int GetTextCharacters(int sourceStart, char[] target, int targetStart, int length);

        int TextLength { get; }

        int TextStart { get; }

        string? Version { get; }

        bool HasName();

        bool HasNext();

        bool HasText();

        bool IsAttributeSpecified(int index);

        bool IsCharacters { get; }

        bool IsEndElement { get; }

        bool IsStandalone { get; }

        bool IsStartElement { get; }

        bool IsWhiteSpace { get; }

        int Next();

        int NextTag();

        void Require(int type, string? namespaceURI, string? localName);

        bool StandaloneSet();
    }
}
