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
 * DeferredElementImpl.java at the same time.
 *
 * @version $Id$
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/dom/DeferredElementNSImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfoConstants;
using static LiquidTechnologies.Xerces.Dom.DeferredNodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// A namespace-aware element whose data and children are loaded on demand
    /// from its deferred document.
    /// </summary>
    /// <seealso cref="DeferredNode"/>
    /// <seealso cref="DeferredElementImpl"/>
    public class DeferredElementNSImpl : ElementNSImpl, DeferredNode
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
        internal DeferredElementNSImpl(DeferredDocumentImpl ownerDoc, int nodeIndex) : base(ownerDoc, null)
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
                (DeferredDocumentImpl) this.ownerDocument;

            // we don't want to generate any event for this so turn them off
            bool orig = ownerDocument.mutationEvents;
            ownerDocument.mutationEvents = false;

            name = ownerDocument.GetNodeName(fNodeIndex);

            // extract local part from QName
            int index = name.IndexOf(':');
            if (index < 0) {
                localName = name;
            }
            else {
                localName = name.Substring(index + 1);
            }

            namespaceURI = ownerDocument.GetNodeURI(fNodeIndex);
            type = (XSTypeDefinition)ownerDocument.GetTypeInfo(fNodeIndex);

            // attributes
            SetupDefaultAttributes();
            int attrIndex = ownerDocument.GetNodeExtra(fNodeIndex);
            if (attrIndex != -1) {
                NamedNodeMap attrs = Attributes;
                bool seenSchemaDefault = false;
                do {
                    AttrImpl attr = (AttrImpl) ownerDocument.GetNodeObject(attrIndex);
                    // Take special care of schema defaulted attributes. Calling the
                    // non-namespace aware setAttributeNode() method could overwrite
                    // another attribute with the same local name.
                    if (!attr.Specified && (seenSchemaDefault ||
                        (attr.NamespaceURI != null &&
                        attr.NamespaceURI != NamespaceContextConstants.XMLNS_URI &&
                        attr.Name.IndexOf(':') < 0))) {
                        seenSchemaDefault = true;
                        attrs.SetNamedItemNS(attr);
                    }
                    else {
                        attrs.SetNamedItem(attr);
                    }
                    attrIndex = ownerDocument.GetPrevSibling(attrIndex);
                } while (attrIndex != -1);
            }

            // set mutation events flag back to its original value
            ownerDocument.mutationEvents = orig;
        }

        // synchronizeData()
        /// <summary>
        /// Synchronizes the node's children with the internal structure.
        /// Fluffing the children at once solves a lot of work to keep
        /// the two structures in sync. The problem gets worse when
        /// editing the tree -- this makes it a lot easier.
        /// </summary>
        protected internal sealed override void SynchronizeChildren()
        {
            DeferredDocumentImpl ownerDocument =
                (DeferredDocumentImpl) OwnerDocumentImpl();
            ownerDocument.SynchronizeChildren(this, fNodeIndex);
        }

        // synchronizeChildren()
    }
}
