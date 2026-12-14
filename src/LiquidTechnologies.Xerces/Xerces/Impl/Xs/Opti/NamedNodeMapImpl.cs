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
// (org/apache/xerces/impl/xs/opti/NamedNodeMapImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    public class NamedNodeMapImpl : NamedNodeMap
    {
        internal Attr[] attrs;

        public NamedNodeMapImpl(Attr[] attrs)
        {
            this.attrs = attrs;
        }

        public virtual Node GetNamedItem(string name)
        {
            for (int i=0; i<attrs.Length; i++) {
                    if (attrs[i].Name.Equals(name, StringComparison.Ordinal)) {
                        return attrs[i];
                    }
                }
                return null;
        }

        public virtual Node Item(int index)
        {
            if (index < 0 && index > Length) {
                return null;
            }
            return attrs[index];
        }

        public virtual int Length
        {
            get
            {
                return attrs.Length;
            }
        }

        public virtual Node GetNamedItemNS(string namespaceURI, string localName)
        {
            for (int i=0; i<attrs.Length; i++) {
                    if (attrs[i].Name.Equals(localName, StringComparison.Ordinal) && attrs[i].NamespaceURI.Equals(namespaceURI, StringComparison.Ordinal)) {
                        return attrs[i];
                    }
                }
                return null;
        }

        public virtual Node SetNamedItemNS(Node arg)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Node SetNamedItem(Node arg)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Node RemoveNamedItem(string name)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public virtual Node RemoveNamedItemNS(string namespaceURI, string localName)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }
    }
}
