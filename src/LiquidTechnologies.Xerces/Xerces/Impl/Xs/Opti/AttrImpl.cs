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
// (org/apache/xerces/impl/xs/opti/AttrImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    /// <summary>This class represents a single attribute.</summary>
    public class AttrImpl : NodeImpl, Attr
    {
        internal Element element;

        internal string value;

        /// <summary>Default Constructor</summary>
        public AttrImpl()
        {
            nodeType = NodeConstants.ATTRIBUTE_NODE;
        }

        /// <summary>Constructs an attribute.</summary>
        /// <param name="element">the <see cref="Element"/> which owns this attribute</param>
        /// <param name="prefix">the QName prefix</param>
        /// <param name="localpart">the QName local part</param>
        /// <param name="rawname">the QName raw name</param>
        /// <param name="uri">the URI binding for the associated prefix</param>
        /// <param name="value">the value of the attribute</param>
        public AttrImpl(Element element, string prefix, string localpart, string rawname, string uri, string value) : base(prefix, localpart, rawname, uri, NodeConstants.ATTRIBUTE_NODE)
        {

            this.element = element;
            this.value = value;
        }

        public virtual string Name
        {
            get
            {
                return rawname;
            }
        }

        public virtual bool Specified
        {
            get
            {
                return true;
            }
        }

        public virtual string Value
        {
            get
            {
                return value;
            }
            set
            {
                this.value = value;
            }
        }

        public override string NodeValue
        {
            get
            {
                return Value;
            }
        }

        public virtual Element OwnerElement
        {
            get
            {
                return element;
            }
        }

        public override Document OwnerDocument
        {
            get
            {
                return element.OwnerDocument;
            }
        }

        public virtual bool IsId
        {
            get
            {
                return false;
            }
        }

        /// <summary>Method getSchemaTypeInfo.</summary>
        /// <returns>TypeInfo</returns>
        public virtual TypeInfo SchemaTypeInfo
        {
            get
            {
                return null;
            }
        }

        /// <summary>NON-DOM method for debugging convenience</summary>
        public override string ToString()
        {
            return Name + "=" + "\"" + Value + "\"";
        }
    }
}
