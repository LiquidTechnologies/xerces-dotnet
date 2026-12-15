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

/*
 * WARNING: because java doesn't support multi-inheritance some code is
 * duplicated. If you're changing this file you probably want to change
 * DeferredElementNSImpl.java at the same time.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/dom/DeferredElementImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfoConstants;
using static LiquidTechnologies.Xerces.Dom.DeferredNodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// An element without namespace support whose data and children are loaded
    /// on demand from its deferred document.
    ///
    ///
    /// Elements represent most of the "markup" and structure of the
    /// document.  They contain both the data for the element itself
    /// (element name and attributes), and any contained nodes, including
    /// document text (as children).
    ///
    /// Elements may have Attributes associated with them; the API for this is
    /// defined in Node, but the function is implemented here. In general, XML
    /// applications should retrive Attributes as Nodes, since they may contain
    /// entity references and hence be a fairly complex sub-tree. HTML users will
    /// be dealing with simple string values, and convenience methods are provided
    /// to work in terms of Strings.
    ///
    ///
    /// DeferredElementImpl inherits from ElementImpl which does not support
    /// Namespaces. DeferredElementNSImpl, which inherits from ElementNSImpl, does.
    ///
    /// </summary>
    /// <seealso cref="DeferredNode"/>
    /// <seealso cref="DeferredElementNSImpl"/>
    public class DeferredElementImpl : ElementImpl, DeferredNode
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
        /// This is the deferred constructor. Only the fNodeIndex is given here. All
        /// other data, can be requested from the ownerDocument via the index.
        /// </summary>
        internal DeferredElementImpl(DeferredDocumentImpl ownerDoc, int nodeIndex) : base(ownerDoc, null)
        {


            fNodeIndex = nodeIndex;
            NeedsSyncChildren(true);
        }

        // <init>(DocumentImpl,int)
        
        //
        // DeferredNode methods
        //
        /// <summary>Returns the node index.</summary>
        public int NodeIndex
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
        protected internal sealed override void SynchronizeData()
        {

            // no need to sync in the future
            NeedsSyncData(false);

            // fluff data
            DeferredDocumentImpl ownerDocument =
                (DeferredDocumentImpl)this.ownerDocument;

            // we don't want to generate any event for this so turn them off
            bool orig = ownerDocument.mutationEvents;
            ownerDocument.mutationEvents = false;

            name = ownerDocument.GetNodeName(fNodeIndex);

            // attributes
            SetupDefaultAttributes();
            int index = ownerDocument.GetNodeExtra(fNodeIndex);
            if (index != -1) {
                NamedNodeMap attrs = Attributes;
                do {
                    NodeImpl attr = (NodeImpl)ownerDocument.GetNodeObject(index);
                    attrs.SetNamedItem(attr);
                    index = ownerDocument.GetPrevSibling(index);
                } while (index != -1);
            }

            // set mutation events flag back to its original value
            ownerDocument.mutationEvents = orig;
        }

        // synchronizeData()
        protected internal sealed override void SynchronizeChildren()
        {
            DeferredDocumentImpl ownerDocument =
                (DeferredDocumentImpl) OwnerDocumentImpl();
            ownerDocument.SynchronizeChildren(this, fNodeIndex);
        }

        // synchronizeChildren()
    }
}
