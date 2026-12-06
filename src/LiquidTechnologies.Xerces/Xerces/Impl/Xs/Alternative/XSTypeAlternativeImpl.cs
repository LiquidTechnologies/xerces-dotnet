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
// (org/apache/xerces/impl/xs/alternative/XSTypeAlternativeImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Alternative
{
    /// <summary>XML schema type alternative component.</summary>
    public class XSTypeAlternativeImpl : XSTypeAlternative
    {
        /// <summary>Name of the owning element</summary>
        protected internal readonly string fElementName;

        /// <summary>The restricted XPath 2.0 expression that represents the test attribute</summary>
        protected internal Test fTestExpr = null;

        /// <summary>The type definition associated with the type alternative component</summary>
        protected internal XSTypeDefinition fTypeDefinition;

        /// <summary>Optional annotations</summary>
        protected internal XSObjectList fAnnotations = null;

        /// <summary>Default XPath namespace</summary>
        protected internal string fXPathDefaultNamespace = null;

        protected internal NamespaceSupport fNamespaceContext = null;

        protected internal string fBaseURI = null;

        /// <summary>Constructor</summary>
        public XSTypeAlternativeImpl(string elementName, XSTypeDefinition type, XSObjectList annotations)
        {
            //A type alternative must belong to some element decl and
            //also must have a type definition property
            fElementName = elementName;
            fTypeDefinition = type;
        }

        public virtual void SetXPathDefauleNamespace(string @namespace)
        {
            fXPathDefaultNamespace = @namespace;
        }

        public virtual NamespaceSupport NamespaceContext
        {
            get
            {
                NamespaceSupport namespaceContext = fNamespaceContext;
                if (namespaceContext == null && fTestExpr != null) {
                    namespaceContext = fTestExpr.NamespaceContext;
                }
                return namespaceContext;
            }
            set
            {
                fNamespaceContext = value;
            }
        }

        // getNamespaceContext
        public virtual string BaseURI
        {
            get
            {
                return fBaseURI;
            }
            set
            {
                fBaseURI = value;
            }
        }

        //gets the name of the owning element
        public virtual string ElementName
        {
            get
            {
                return fElementName;
            }
        }

        public virtual string XPathDefaultNamespace
        {
            get
            {
                return fXPathDefaultNamespace;
            }
        }

        /// <summary>Returns a String representation of this object</summary>
        public override string ToString()
        {
            string s = base.ToString();
            int index1 = s.LastIndexOf('$');
            if (index1 != -1) {
                return s.Substring(index1 + 1);
            }
            int index2 = s.LastIndexOf('.');
            if (index2 != -1) {
                return s.Substring(index2 + 1);
            }
            return s;
        }

        public virtual bool Equals(XSTypeAlternativeImpl typeAlternative)
        {
            //ToDo
            return false;
        }

        /// <summary>Get the optional annotations</summary>
        public virtual XSObjectList Annotations
        {
            get
            {
                return fAnnotations;
            }
            set
            {
                fAnnotations = value;
            }
        }

        public virtual string TestStr
        {
            get
            {
                return (fTestExpr != null) ? fTestExpr.ToString() : null;
            }
        }

        public virtual Test Test
        {
            get
            {
                return fTestExpr;
            }
            // <summary>Sets the test attribute value</summary>
            set
            {
                fTestExpr = value;
            }
        }

        public virtual XSTypeDefinition TypeDefinition
        {
            get
            {
                return fTypeDefinition;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSObject.Name"/>
        public virtual string Name
        {
            get
            {
                return null;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSObject.Namespace"/>
        public virtual string Namespace
        {
            get
            {
                return null;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSObject.NamespaceItem"/>
        public virtual XSNamespaceItem NamespaceItem
        {
            get
            {
                return null;
            }
        }

        /// <summary>Get the type of the object</summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.TYPE_ALTERNATIVE;
            }
        }
    }
}
