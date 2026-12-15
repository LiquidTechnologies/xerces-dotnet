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
 * DeferredAttrImpl.java at the same time.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/dom/DeferredAttrNSImpl.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfoConstants;
using static LiquidTechnologies.Xerces.Dom.DeferredNodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// A namespace-aware attribute whose data and value are loaded on demand
    /// from its deferred document.
    /// </summary>
    /// <seealso cref="DeferredNode"/>
    /// <seealso cref="DeferredAttrImpl"/>
    public sealed class DeferredAttrNSImpl : AttrNSImpl, DeferredNode
    {
        //
        // Data
        //
        /// <summary>Node index.</summary>
        internal int fNodeIndex;

        //
        // Constructors
        //
        /// <summary>
        /// This is the deferred constructor. Only the fNodeIndex is given here.
        /// All other data, can be requested from the ownerDocument via the index.
        /// </summary>
        internal DeferredAttrNSImpl(DeferredDocumentImpl ownerDocument, int nodeIndex) : base(ownerDocument, null)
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
        protected internal override void SynchronizeData()
        {

            // no need to sync in the future
            NeedsSyncData(false);

            // fluff data
            DeferredDocumentImpl ownerDocument =
            (DeferredDocumentImpl) OwnerDocumentImpl();
            name = ownerDocument.GetNodeName(fNodeIndex);

            // extract prefix and local part from QName
            int index = name.IndexOf(':');
            if (index < 0) {
                localName = name;
            }
            else {
                localName = name.Substring(index + 1);
            }

            int extra = ownerDocument.GetNodeExtra(fNodeIndex);
            IsSpecified = (extra & SPECIFIED) != 0;
            IsIdAttribute = (extra & ID) != 0;

            namespaceURI = ownerDocument.GetNodeURI(fNodeIndex);

            int extraNode = ownerDocument.GetLastChild(fNodeIndex);
            type = ownerDocument.GetTypeInfo(extraNode);
        }

        // synchronizeData()
        /// <summary>
        /// Synchronizes the node's children with the internal structure.
        /// Fluffing the children at once solves a lot of work to keep
        /// the two structures in sync. The problem gets worse when
        /// editing the tree -- this makes it a lot easier.
        /// </summary>
        protected internal override void SynchronizeChildren()
        {
            DeferredDocumentImpl ownerDocument =
                (DeferredDocumentImpl) OwnerDocumentImpl();
            ownerDocument.SynchronizeChildren(this, fNodeIndex);
        }

        // synchronizeChildren()
    }
}
