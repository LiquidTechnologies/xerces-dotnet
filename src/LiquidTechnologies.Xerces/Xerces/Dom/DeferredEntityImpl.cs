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
// (org/apache/xerces/dom/DeferredEntityImpl.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Dom.DeferredNodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Entity nodes hold the reference data for an XML Entity -- either
    /// parsed or unparsed. The nodeName (inherited from Node) will contain
    /// the name (if any) of the Entity. Its data will be contained in the
    /// Entity's children, in exactly the structure which an
    /// EntityReference to this name will present within the document's
    /// body.
    ///
    /// Note that this object models the actual entity, _not_ the entity
    /// declaration or the entity reference.
    ///
    ///
    /// An XML processor may choose to completely expand entities before
    /// the structure model is passed to the DOM; in this case, there will
    /// be no EntityReferences in the DOM tree.
    ///
    /// Quoting the 10/01 DOM Proposal,
    /// <blockquote>
    /// "The DOM Level 1 does not support editing Entity nodes; if a user
    /// wants to make changes to the contents of an Entity, every related
    /// EntityReference node has to be replaced in the structure model by
    /// a clone of the Entity's contents, and then the desired changes
    /// must be made to each of those clones instead. All the
    /// descendants of an Entity node are readonly."
    /// </blockquote>
    ///
    /// I'm interpreting this as: It is the parser's responsibility to call
    /// the non-DOM operation setReadOnly(true,true) after it constructs
    /// the Entity. Since the DOM explicitly decided not to deal with this,
    /// _any_ answer will involve a non-DOM operation, and this is the
    /// simplest solution.
    ///
    /// </summary>
    public class DeferredEntityImpl : EntityImpl, DeferredNode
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
        internal DeferredEntityImpl(DeferredDocumentImpl ownerDocument, int nodeIndex) : base(ownerDocument, null)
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
        /// <summary>
        /// Synchronize the entity data. This is special because of the way
        /// that the "fast" version stores the information.
        /// </summary>
        protected internal override void SynchronizeData()
        {

            // no need to sychronize again
            NeedsSyncData(false);

            // get the node data
            DeferredDocumentImpl ownerDocument =
                (DeferredDocumentImpl)this.ownerDocument;
            name = ownerDocument.GetNodeName(fNodeIndex);

            // get the entity data
            publicId    = ownerDocument.GetNodeValue(fNodeIndex);
            systemId    = ownerDocument.GetNodeURI(fNodeIndex);
            int extraDataIndex = ownerDocument.GetNodeExtra(fNodeIndex);
            ownerDocument.GetNodeType(extraDataIndex);

            notationName = ownerDocument.GetNodeName(extraDataIndex);

            // encoding and version DOM L3
            version     = ownerDocument.GetNodeValue(extraDataIndex);
            encoding    = ownerDocument.GetNodeURI(extraDataIndex);

            // baseURI, actualEncoding DOM L3
            int extraIndex2 = ownerDocument.GetNodeExtra(extraDataIndex);
            baseURI = ownerDocument.GetNodeName(extraIndex2);
            inputEncoding = ownerDocument.GetNodeValue(extraIndex2);
        }

        // synchronizeData()
        /// <summary>Synchronize the children.</summary>
        protected internal override void SynchronizeChildren()
        {

            // no need to synchronize again
            NeedsSyncChildren(false);

            IsReadOnly = false;
            DeferredDocumentImpl ownerDocument =
                (DeferredDocumentImpl) OwnerDocumentImpl();
            ownerDocument.SynchronizeChildren(this, fNodeIndex);
            SetReadOnly(true, true);
        }

        // synchronizeChildren()
    }
}
