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
// (org/apache/xerces/impl/xs/XSOpenContentDecl.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Xs.XSOpenContentConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// The XML representation for an openContent declaration either
    /// an &lt;openContent&gt; or a &lt;defaultOpenContent&gt;
    /// </summary>
    public class XSOpenContentDecl : XSOpenContent
    {
        // the mode of the openContent
        public short fMode = MODE_NONE;

        // the appliesToEmpty flag
        public bool fAppliesToEmpty = false;

        // the wildcard declaration
        public XSWildcardDecl fWildcard = null;

        /// <summary>get the string description of this wildcard</summary>
        private string fDescription = null;

        public override string ToString()
        {
            if (fDescription == null) {
                StringBuilder buffer = new StringBuilder();
                buffer.Append("OC[mode=");
                if (fMode == MODE_NONE) {
                    buffer.Append("none,");
                }
                else if (fMode == MODE_INTERLEAVE) {
                    buffer.Append("interleave,");
                }
                else {
                    buffer.Append("suffix,");
                }
                buffer.Append(fWildcard.ToString());
                buffer.Append("]");
                fDescription = buffer.ToString();
            }

            return fDescription;
        }

        /// <summary>Get the type of the object, i.e ELEMENT_DECLARATION.</summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.OPEN_CONTENT;
            }
        }

        /// <summary>
        /// The <c>name</c> of this <c>XSObject</c> depending on the
        /// <c>XSObject</c> type.
        /// </summary>
        public virtual string Name
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// The namespace URI of this node, or <c>null</c> if it is
        /// unspecified.  defines how a namespace URI is attached to schema
        /// components.
        /// </summary>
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
                // REVISIT: implement
                return null;
            }
        }

        /// <summary>A mode type: none, interleave, suffix.</summary>
        public virtual short ModeType
        {
            get
            {
                return fMode;
            }
        }

        /// <summary>A wildcard declaration</summary>
        public virtual XSWildcard Wildcard
        {
            get
            {
                return fWildcard;
            }
        }

        // TODO: do we have two different implementations (i.e. XSOenContentDecl and XSDefaultOpenContentDecl)
        //       and add that method only to XSDefaultOpenContentDecl
        /// <summary>
        /// A flag that indicates whether a default open content is applied
        /// when the content type of a complex type declaration is empty
        /// </summary>
        public virtual bool AppliesToEmpty()
        {
            return fAppliesToEmpty;
        }
    }
}
