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
// (org/apache/xerces/jaxp/validation/StAXDocumentHandler.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Events;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>An extension to XMLDocumentHandler for building StAX structures.</summary>
    internal interface StAXDocumentHandler : XMLDocumentHandler
    {
        /// <summary>Sets the <c>StAXResult</c> object which will be receiving the output.</summary>
        void SetStAXResult(StAXResult result);

        void StartDocument(XMLStreamReader reader);

        void EndDocument(XMLStreamReader reader);

        void Comment(XMLStreamReader reader);

        void ProcessingInstruction(XMLStreamReader reader);

        void EntityReference(XMLStreamReader reader);

        void StartDocument(StartDocument @event);

        void EndDocument(EndDocument @event);

        void DoctypeDecl(DTD @event);

        void Characters(Characters @event);

        void Cdata(Characters @event);

        void Comment(Comment @event);

        void ProcessingInstruction(ProcessingInstruction @event);

        void EntityReference(EntityReference @event);

        void SetIgnoringCharacters(bool ignore);
    }
}
