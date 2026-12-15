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
// (org/apache/xerces/impl/xs/opti/DefaultDocument.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    public class DefaultDocument : NodeImpl, Document
    {
        private string fDocumentURI = null;

        // default constructor
        public DefaultDocument()
        {
            this.nodeType = NodeConstants.DOCUMENT_NODE;
        }

        //
        // org.w3c.dom.Node methods
        //
        public override string NodeName
        {
            get
            {
                return "#document";
            }
        }

        //
        // org.w3c.dom.Document methods
        //
        public virtual DocumentType Doctype
        {
            get
            {
                return null;
            }
        }

        public virtual DOMImplementation Implementation
        {
            get
            {
                return null;
            }
        }

        public virtual Element DocumentElement
        {
            get
            {
                return null;
            }
        }

        public virtual NodeList GetElementsByTagName(string tagname)
        {
            return null;
        }

        public virtual NodeList GetElementsByTagNameNS(string namespaceURI, string localName)
        {
            return null;
        }

        public virtual Element GetElementById(string elementId)
        {
            return null;
        }

        public virtual Node ImportNode(Node importedNode, bool deep)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Element CreateElement(string tagName)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual DocumentFragment CreateDocumentFragment()
        {
            return null;
        }

        public virtual Text CreateTextNode(string data)
        {
            return null;
        }

        public virtual Comment CreateComment(string data)
        {
            return null;
        }

        public virtual CDATASection CreateCDATASection(string data)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual ProcessingInstruction CreateProcessingInstruction(string target, string data)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Attr CreateAttribute(string name)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual EntityReference CreateEntityReference(string name)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Element CreateElementNS(string namespaceURI, string qualifiedName)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Attr CreateAttributeNS(string namespaceURI, string qualifiedName)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        // DOM Level 3 methods.
        public virtual string InputEncoding
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// public void setInputEncoding(String actualEncoding){
        /// throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        /// }
        /// </summary>
        public virtual string XmlEncoding
        {
            get
            {
                return null;
            }
        }

        /**
        * An attribute specifying, as part of the XML declaration, the encoding
        * of this document. This is <code>null</code> when unspecified.
        * @since DOM Level 3
        public void setXmlEncoding(String encoding){
        throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }
        */
        /// <summary>
        /// An attribute specifying, as part of the XML declaration, whether this
        /// document is standalone.
        /// <br> This attribute represents the property [standalone] defined in .
        /// </summary>
        public virtual bool XmlStandalone
        {
            get
            {
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
            }
            // <summary>
            // An attribute specifying, as part of the XML declaration, whether this
            // document is standalone.
            // <br> This attribute represents the property [standalone] defined in .
            // </summary>
            set
            {
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
            }
        }

        /// <summary>
        /// An attribute specifying, as part of the XML declaration, the version
        /// number of this document. This is <c>null</c> when unspecified.
        /// <br> This attribute represents the property [version] defined in .
        /// </summary>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: Raised if the version is set to a value that is
        ///   not supported by this <c>Document</c>.
        /// </exception>
        public virtual string XmlVersion
        {
            get
            {
                return null;
            }
            // <summary>
            // An attribute specifying, as part of the XML declaration, the version
            // number of this document. This is <c>null</c> when unspecified.
            // <br> This attribute represents the property [version] defined in .
            // </summary>
            // <exception cref="DOMException">
            // NOT_SUPPORTED_ERR: Raised if the version is set to a value that is
            //   not supported by this <c>Document</c>.
            // </exception>
            set
            {
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
            }
        }

        /// <summary>
        /// An attribute specifying whether errors checking is enforced or not.
        /// When set to <c>false</c>, the implementation is free to not
        /// test every possible error case normally defined on DOM operations,
        /// and not raise any <c>DOMException</c>. In case of error, the
        /// behavior is undefined. This attribute is <c>true</c> by
        /// defaults.
        /// </summary>
        public virtual bool StrictErrorChecking
        {
            get
            {
                return false;
            }
            // <summary>
            // An attribute specifying whether errors checking is enforced or not.
            // When set to <c>false</c>, the implementation is free to not
            // test every possible error case normally defined on DOM operations,
            // and not raise any <c>DOMException</c>. In case of error, the
            // behavior is undefined. This attribute is <c>true</c> by
            // defaults.
            // </summary>
            set
            {
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
            }
        }

        /// <summary>
        /// The location of the document or <c>null</c> if undefined.
        /// <br>Beware that when the <c>Document</c> supports the feature
        /// "HTML" , the href attribute of the HTML BASE element takes precedence
        /// over this attribute.
        /// </summary>
        public virtual string DocumentURI
        {
            get
            {
                return fDocumentURI;
            }
            // <summary>
            // The location of the document or <c>null</c> if undefined.
            // <br>Beware that when the <c>Document</c> supports the feature
            // "HTML" , the href attribute of the HTML BASE element takes precedence
            // over this attribute.
            // </summary>
            set
            {
                fDocumentURI = value;
            }
        }

        /// <summary>DOM Level 3</summary>
        public virtual Node AdoptNode(Node source)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        /// <summary>DOM Level 3</summary>
        public virtual void NormalizeDocument()
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        /// <summary>
        /// The configuration used when <c>Document.normalizeDocument</c> is
        /// invoked.
        /// </summary>
        public virtual DOMConfiguration DomConfig
        {
            get
            {
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
            }
        }

        /// <summary>DOM Level 3</summary>
        public virtual Node RenameNode(Node n, string namespaceURI, string name)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }
    }
}
