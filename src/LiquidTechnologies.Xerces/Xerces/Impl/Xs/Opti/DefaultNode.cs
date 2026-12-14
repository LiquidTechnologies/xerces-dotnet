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
// (org/apache/xerces/impl/xs/opti/DefaultNode.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    public class DefaultNode : Node
    {
        // default constructor
        public DefaultNode()
        {
        }

        //
        // org.w3c.dom.Node methods
        //
        
        // getter methods
        public virtual string NodeName
        {
            get
            {
                return null;
            }
        }

        public virtual string NodeValue
        {
            get
            {
                return null;
            }
            set
            {
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
            }
        }

        public virtual short NodeType
        {
            get
            {
                return -1;
            }
        }

        public virtual Node ParentNode
        {
            get
            {
                return null;
            }
        }

        public virtual NodeList ChildNodes
        {
            get
            {
                return null;
            }
        }

        public virtual Node FirstChild
        {
            get
            {
                return null;
            }
        }

        public virtual Node LastChild
        {
            get
            {
                return null;
            }
        }

        public virtual Node PreviousSibling
        {
            get
            {
                return null;
            }
        }

        public virtual Node NextSibling
        {
            get
            {
                return null;
            }
        }

        public virtual NamedNodeMap Attributes
        {
            get
            {
                return null;
            }
        }

        public virtual Document OwnerDocument
        {
            get
            {
                return null;
            }
        }

        public virtual bool HasChildNodes()
        {
            return false;
        }

        public virtual Node CloneNode(bool deep)
        {
            return null;
        }

        public virtual void Normalize()
        {
        }

        public virtual bool IsSupported(string feature, string version)
        {
            return false;
        }

        public virtual string NamespaceURI
        {
            get
            {
                return null;
            }
        }

        public virtual string Prefix
        {
            get
            {
                return null;
            }
            set
            {
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
            }
        }

        public virtual string LocalName
        {
            get
            {
                return null;
            }
        }

        /// <summary>DOM Level 3</summary>
        public virtual string BaseURI
        {
            get
            {
                return null;
            }
        }

        public virtual bool HasAttributes()
        {
            return false;
        }

        public virtual Node InsertBefore(Node newChild, Node refChild)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Node ReplaceChild(Node newChild, Node oldChild)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Node RemoveChild(Node oldChild)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Node AppendChild(Node newChild)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual short CompareDocumentPosition(Node other)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual string TextContent
        {
            get
            {
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
            }
            set
            {
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
            }
        }

        public virtual bool IsSameNode(Node other)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual string LookupPrefix(string namespaceURI)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual bool IsDefaultNamespace(string namespaceURI)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual string LookupNamespaceURI(string prefix)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual bool IsEqualNode(Node arg)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual object GetFeature(string feature, string version)
        {
            return null;
        }

        public virtual object SetUserData(string key, object data, UserDataHandler handler)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual object GetUserData(string key)
        {
            return null;
        }
    }
}
