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
// (org/apache/xerces/dom/PSVIDocumentImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Our own document implementation, which knows how to create an element
    /// with PSVI information.
    /// </summary>
    public class PSVIDocumentImpl : DocumentImpl
    {
        /// <summary>Create a document.</summary>
        public PSVIDocumentImpl() : base()
        {
        }

        /// <summary>
        /// For DOM2 support.
        /// The createDocument factory method is in DOMImplementation.
        /// </summary>
        public PSVIDocumentImpl(DocumentType doctype) : base(doctype)
        {
        }

        /// <summary>
        /// Deep-clone a document, including fixing ownerDoc for the cloned
        /// children. Note that this requires bypassing the WRONG_DOCUMENT_ERR
        /// protection. I've chosen to implement it by calling importNode
        /// which is DOM Level 2.
        /// </summary>
        /// <returns>org.w3c.dom.Node</returns>
        /// <param name="deep">boolean, iff true replicate children</param>
        public override Node CloneNode(bool deep)
        {

            PSVIDocumentImpl newdoc = new PSVIDocumentImpl();
            CallUserDataHandlers(this, newdoc, UserDataHandlerConstants.NODE_CLONED);
            CloneNode(newdoc, deep);

            // experimental
            newdoc.mutationEvents = mutationEvents;

            return newdoc;
        }

        // cloneNode(boolean):Node
        /// <summary>
        /// Retrieve information describing the abilities of this particular
        /// DOM implementation. Intended to support applications that may be
        /// using DOMs retrieved from several different sources, potentially
        /// with different underlying representations.
        /// </summary>
        public override DOMImplementation Implementation
        {
            get
            {
                // Currently implemented as a singleton, since it's hardcoded
                // information anyway.
                return PSVIDOMImplementationImpl.GetDOMImplementation();
            }
        }

        /// <summary>Create an element with PSVI information</summary>
        public override Element CreateElementNS(string namespaceURI, string qualifiedName)
        {
            return new PSVIElementNSImpl(this, namespaceURI, qualifiedName);
        }

        /// <summary>Create an element with PSVI information</summary>
        public override Element CreateElementNS(string namespaceURI, string qualifiedName, string localpart)
        {
            return new PSVIElementNSImpl(this, namespaceURI, qualifiedName, localpart);
        }

        /// <summary>Create an attribute with PSVI information</summary>
        public override Attr CreateAttributeNS(string namespaceURI, string qualifiedName)
        {
            return new PSVIAttrNSImpl(this, namespaceURI, qualifiedName);
        }

        /// <summary>Create an attribute with PSVI information</summary>
        public override Attr CreateAttributeNS(string namespaceURI, string qualifiedName, string localName)
        {
            return new PSVIAttrNSImpl(this, namespaceURI, qualifiedName, localName);
        }

        /// <summary>
        /// The configuration used when <c>Document.normalizeDocument</c> is
        /// invoked.
        /// </summary>
        public override DOMConfiguration DomConfig
        {
            get
            {
                _ = base.DomConfig;
                return fConfiguration;
            }
        }
    }
}
