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

// $Id: XMLStreamWriter.java 669794 2008-06-20 05:13:36Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/stream/XMLStreamWriter.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream
{
    public interface XMLStreamWriter
    {
        void Close();

        void Flush();

        NamespaceContext? NamespaceContext { get; set; }

        string? GetPrefix(string uri);

        object GetProperty(string? name);

        void SetDefaultNamespace(string? uri);

        void SetPrefix(string prefix, string? uri);

        void WriteAttribute(string localName, string? value);

        void WriteAttribute(string? namespaceURI, string localName, string? value);

        void WriteAttribute(string? prefix, string? namespaceURI, string localName, string? value);

        void WriteCData(string? data);

        void WriteCharacters(char[] text, int start, int len);

        void WriteCharacters(string? text);

        void WriteComment(string? data);

        void WriteDefaultNamespace(string? namespaceURI);

        void WriteDTD(string dtd);

        void WriteEmptyElement(string localName);

        void WriteEmptyElement(string? namespaceURI, string localName);

        void WriteEmptyElement(string? prefix, string localName, string? namespaceURI);

        void WriteEndDocument();

        void WriteEndElement();

        void WriteEntityRef(string name);

        void WriteNamespace(string? prefix, string? namespaceURI);

        void WriteProcessingInstruction(string target);

        void WriteProcessingInstruction(string target, string? data);

        void WriteStartDocument();

        void WriteStartDocument(string? version);

        void WriteStartDocument(string? encoding, string? version);

        void WriteStartElement(string localName);

        void WriteStartElement(string? namespaceURI, string localName);

        void WriteStartElement(string? prefix, string localName, string? namespaceURI);
    }
}
