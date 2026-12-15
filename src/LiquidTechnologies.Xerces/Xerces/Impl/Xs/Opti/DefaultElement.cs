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
// (org/apache/xerces/impl/xs/opti/DefaultElement.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    public class DefaultElement : NodeImpl, Element
    {
        // default constructor
        public DefaultElement()
        {
        }

        public DefaultElement(string prefix, string localpart, string rawname, string uri, short nodeType) : base(prefix, localpart, rawname, uri, nodeType)
        {
        }

        //
        // org.w3c.dom.Element methods
        //
        
        // getter methods
        public virtual string TagName
        {
            get
            {
                return null;
            }
        }

        public virtual string GetAttribute(string name)
        {
            return null;
        }

        public virtual Attr GetAttributeNode(string name)
        {
            return null;
        }

        public virtual NodeList GetElementsByTagName(string name)
        {
            return null;
        }

        public virtual string GetAttributeNS(string namespaceURI, string localName)
        {
            return null;
        }

        public virtual Attr GetAttributeNodeNS(string namespaceURI, string localName)
        {
            return null;
        }

        public virtual NodeList GetElementsByTagNameNS(string namespaceURI, string localName)
        {
            return null;
        }

        public virtual bool HasAttribute(string name)
        {
            return false;
        }

        public virtual bool HasAttributeNS(string namespaceURI, string localName)
        {
            return false;
        }

        public virtual TypeInfo SchemaTypeInfo
        {
            get
            {
                return null;
            }
        }

        // setter methods
        public virtual void SetAttribute(string name, string value)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual void RemoveAttribute(string name)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Attr RemoveAttributeNode(Attr oldAttr)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Attr SetAttributeNode(Attr newAttr)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual void SetAttributeNS(string namespaceURI, string qualifiedName, string value)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual void RemoveAttributeNS(string namespaceURI, string localName)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Attr SetAttributeNodeNS(Attr newAttr)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual void SetIdAttributeNode(Attr at, bool makeId)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual void SetIdAttribute(string name, bool makeId)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual void SetIdAttributeNS(string namespaceURI, string localName, bool makeId)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }
    }
}
