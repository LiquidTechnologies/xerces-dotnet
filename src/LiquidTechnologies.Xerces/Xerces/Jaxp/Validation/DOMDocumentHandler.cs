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
// (org/apache/xerces/jaxp/validation/DOMDocumentHandler.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>An extension to XMLDocumentHandler for building DOM structures.</summary>
    internal interface DOMDocumentHandler : XMLDocumentHandler
    {
        /// <summary>
        /// Sets the <c>DOMResult</c> object which
        /// receives the constructed DOM nodes.
        /// </summary>
        /// <param name="result">the object which receives the constructed DOM nodes</param>
        void SetDOMResult(DOMResult result);

        /// <summary>A document type declaration.</summary>
        /// <param name="node">a DocumentType node</param>
        /// <exception cref="XNIException">if an error occurs. This should be handled by implementations of <see cref="LiquidTechnologies.Xerces.Xni.XMLDocumentHandler"/></exception>
        void DoctypeDecl(DocumentType node);

        void Characters(Text node);

        void Cdata(CDATASection node);

        /// <summary>A comment.</summary>
        /// <param name="node">a Comment node</param>
        /// <exception cref="XNIException">if an error occurs. This should be handled by implementations of <see cref="LiquidTechnologies.Xerces.Xni.XMLDocumentHandler"/></exception>
        void Comment(Comment node);

        /// <summary>
        /// A processing instruction. Processing instructions consist of a
        /// target name and, optionally, text data. The data is only meaningful
        /// to the application.
        ///
        /// Typically, a processing instruction's data will contain a series
        /// of pseudo-attributes. These pseudo-attributes follow the form of
        /// element attributes but are <strong>not</strong> parsed or presented
        /// to the application as anything other than text. The application is
        /// responsible for parsing the data.
        ///
        /// </summary>
        /// <param name="node">a ProcessingInstruction node</param>
        /// <exception cref="XNIException">if an error occurs. This should be handled by implementations of <see cref="LiquidTechnologies.Xerces.Xni.XMLDocumentHandler"/></exception>
        void ProcessingInstruction(ProcessingInstruction node);

        void SetIgnoringCharacters(bool ignore);
    }
}
