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
// (org/apache/xerces/dom/DeferredElementDefinitionImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Dom.DeferredNodeConstants;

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
    public class DeferredElementDefinitionImpl : ElementDefinitionImpl, DeferredNode
    {
        //
        // Data
        //
        /// <summary>Node index.</summary>
        protected internal int fNodeIndex;

        //
        // Constructors
        //
        /// <summary>
        /// This is the deferred constructor. Only the fNodeIndex is given here.
        /// All other data, can be requested from the ownerDocument via the index.
        /// </summary>
        internal DeferredElementDefinitionImpl(DeferredDocumentImpl ownerDocument, int nodeIndex) : base(ownerDocument, null)
        {


            fNodeIndex = nodeIndex;
            NeedsSyncData(true);
            NeedsSyncChildren(true);
        }

        // <init>(DeferredDocumentImpl,int)
        
        //
        // DeferredNode methods
        //
        /// <summary>Returns the node index.</summary>
        public virtual int NodeIndex
        {
            get
            {
                return fNodeIndex;
            }
        }

        //
        // Protected methods
        //
        /// <summary>Synchronizes the data (name and value) for fast nodes.</summary>
        protected internal override void SynchronizeData()
        {

            // no need to sync in the future
            NeedsSyncData(false);

            // fluff data
            DeferredDocumentImpl ownerDocument =
                (DeferredDocumentImpl)this.ownerDocument;
            name = ownerDocument.GetNodeName(fNodeIndex);
        }

        // synchronizeData()
        /// <summary>Synchronizes the default attribute values.</summary>
        protected internal override void SynchronizeChildren()
        {

            // we don't want to generate any event for this so turn them off
            bool orig = this.ownerDocument.MutationEvents;
            this.ownerDocument.MutationEvents = false;

            // attributes are now synced
            NeedsSyncChildren(false);

            // create attributes node map
            DeferredDocumentImpl ownerDocument =
                (DeferredDocumentImpl)this.ownerDocument;
            attributes = new NamedNodeMapImpl(ownerDocument);

            // Default attributes dangle as children of the element
            // definition "node" in the internal fast table.
            for (int nodeIndex = ownerDocument.GetLastChild(fNodeIndex);
                 nodeIndex != -1;
                 nodeIndex = ownerDocument.GetPrevSibling(nodeIndex)) {
                Node attr = ownerDocument.GetNodeObject(nodeIndex);
                attributes.SetNamedItem(attr);
            }

            // set mutation events flag back to its original value
            ownerDocument.MutationEvents = orig;
        }

        // synchronizeChildren()
    }
}
