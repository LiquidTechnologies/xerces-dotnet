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
// (org/apache/xerces/dom/ElementDefinitionImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// NON-DOM CLASS: Describe one of the Elements (and its associated
    /// Attributes) defined in this Document Type.
    ///
    /// I've included this in Level 1 purely as an anchor point for default
    /// attributes. In Level 2 it should enable the ChildRule support.
    ///
    /// </summary>
    public class ElementDefinitionImpl : ParentNode
    {
        //
        // Data
        //
        /// <summary>Element definition name.</summary>
        protected internal string name;

        /// <summary>Default attributes.</summary>
        protected internal NamedNodeMapImpl attributes;

        //
        // Constructors
        //
        /// <summary>Factory constructor.</summary>
        public ElementDefinitionImpl(CoreDocumentImpl ownerDocument, string name) : base(ownerDocument)
        {

            this.name = name;
            attributes = new NamedNodeMapImpl(ownerDocument);
        }

        //
        // Node methods
        //
        /// <summary>
        /// A short integer indicating what type of node this is. The named
        /// constants for this value are defined in the org.w3c.dom.Node interface.
        /// </summary>
        public override short NodeType
        {
            get
            {
                return NodeImpl.ELEMENT_DEFINITION_NODE;
            }
        }

        /// <summary>Returns the element definition name</summary>
        public override string NodeName
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return name;
            }
        }

        /// <summary>Replicate this object.</summary>
        public override Node CloneNode(bool deep)
        {

            ElementDefinitionImpl newnode =
                (ElementDefinitionImpl) base.CloneNode(deep);
            // NamedNodeMap must be explicitly replicated to avoid sharing
            newnode.attributes = attributes.CloneMap(newnode);
            return newnode;
        }

        // cloneNode(boolean):Node
        /// <summary>
        /// Query the attributes defined on this Element.
        ///
        /// In the base implementation, this Map simply contains Attribute objects
        /// representing the defaults. In a more serious implementation, it would
        /// contain AttributeDefinitionImpl objects for all declared Attributes,
        /// indicating which are Default, DefaultFixed, Implicit and/or Required.
        ///
        /// </summary>
        /// <returns>org.w3c.dom.NamedNodeMap containing org.w3c.dom.Attribute</returns>
        public override NamedNodeMap Attributes
        {
            get
            {

                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                return attributes;
            }
        }

        // getAttributes():NamedNodeMap
    }
}
