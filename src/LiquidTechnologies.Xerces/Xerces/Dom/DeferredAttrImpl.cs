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
 * DeferredAttrNSImpl.java at the same time.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/dom/DeferredAttrImpl.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfoConstants;
using static LiquidTechnologies.Xerces.Dom.DeferredNodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Attribute represents an XML-style attribute of an
    /// Element. Typically, the allowable values are controlled by its
    /// declaration in the Document Type Definition (DTD) governing this
    /// kind of document.
    ///
    /// If the attribute has not been explicitly assigned a value, but has
    /// been declared in the DTD, it will exist and have that default. Only
    /// if neither the document nor the DTD specifies a value will the
    /// Attribute really be considered absent and have no value; in that
    /// case, querying the attribute will return null.
    ///
    ///
    /// Attributes may have multiple children that contain their data. (XML
    /// allows attributes to contain entity references, and tokenized
    /// attribute types such as NMTOKENS may have a child for each token.)
    /// For convenience, the Attribute object's getValue() method returns
    /// the string version of the attribute's value.
    ///
    ///
    /// Attributes are not children of the Elements they belong to, in the
    /// usual sense, and have no valid Parent reference. However, the spec
    /// says they _do_ belong to a specific Element, and an INUSE exception
    /// is to be thrown if the user attempts to explicitly share them
    /// between elements.
    ///
    ///
    /// Note that Elements do not permit attributes to appear to be shared
    /// (see the INUSE exception), so this object's mutability is
    /// officially not an issue.
    ///
    ///
    /// DeferredAttrImpl inherits from AttrImpl which does not support
    /// Namespaces. DeferredAttrNSImpl, which inherits from AttrNSImpl, does.
    ///
    /// </summary>
    /// <seealso cref="DeferredAttrNSImpl"/>
    public sealed class DeferredAttrImpl : AttrImpl, DeferredNode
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
        internal DeferredAttrImpl(DeferredDocumentImpl ownerDocument, int nodeIndex) : base(ownerDocument, null)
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
            int extra = ownerDocument.GetNodeExtra(fNodeIndex);
            IsSpecified = (extra & SPECIFIED) != 0;
            IsIdAttribute = (extra & ID) != 0;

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
