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

// $Id: StartElement.java 669794 2008-06-20 05:13:36Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/stream/events/StartElement.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.XMLStreamConstants;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events
{
    public interface StartElement : XMLEvent
    {
        Attribute? GetAttributeByName(QName name);

        Iterator Attributes { get; }

        QName Name { get; }

        NamespaceContext? NamespaceContext { get; }

        Iterator Namespaces { get; }

        string? GetNamespaceURI(string prefix);
    }
}
