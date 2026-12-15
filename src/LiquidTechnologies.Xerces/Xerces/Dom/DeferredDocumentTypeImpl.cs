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
// (org/apache/xerces/dom/DeferredDocumentTypeImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Dom.DeferredNodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// This class represents a Document Type <em>declaraction</em> in
    /// the document itself, <em>not</em> a Document Type Definition (DTD).
    /// An XML document may (or may not) have such a reference.
    ///
    /// DocumentType is an Extended DOM feature, used in XML documents but
    /// not in HTML.
    ///
    ///
    /// Note that Entities and Notations are no longer children of the
    /// DocumentType, but are parentless nodes hung only in their
    /// appropriate NamedNodeMaps.
    ///
    ///
    /// This area is UNDERSPECIFIED IN REC-DOM-Level-1-19981001
    /// Most notably, absolutely no provision was made for storing
    /// and using Element and Attribute information. Nor was the linkage
    /// between Entities and Entity References nailed down solidly.
    ///
    /// </summary>
    public class DeferredDocumentTypeImpl : DocumentTypeImpl, DeferredNode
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
        internal DeferredDocumentTypeImpl(DeferredDocumentImpl ownerDocument, int nodeIndex) : base(ownerDocument, null)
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

            // public and system ids
            publicID = ownerDocument.GetNodeValue(fNodeIndex);
            systemID = ownerDocument.GetNodeURI(fNodeIndex);
            int extraDataIndex = ownerDocument.GetNodeExtra(fNodeIndex);
            internalSubset = ownerDocument.GetNodeValue(extraDataIndex);
        }

        // synchronizeData()
        /// <summary>Synchronizes the entities, notations, and elements.</summary>
        protected internal override void SynchronizeChildren()
        {

            // we don't want to generate any event for this so turn them off
            bool orig = OwnerDocumentImpl().MutationEvents;
            OwnerDocumentImpl().MutationEvents = false;

            // no need to synchronize again
            NeedsSyncChildren(false);

            // create new node maps
            DeferredDocumentImpl ownerDocument =
                (DeferredDocumentImpl)this.ownerDocument;

            entities  = new NamedNodeMapImpl(this);
            notations = new NamedNodeMapImpl(this);
            elements  = new NamedNodeMapImpl(this);

            // fill node maps
            DeferredNode last = null;
            for (int index = ownerDocument.GetLastChild(fNodeIndex);
                index != -1;
                index = ownerDocument.GetPrevSibling(index)) {

                DeferredNode node = ownerDocument.GetNodeObject(index);
                int type = node.NodeType;
                switch (type) {

                    // internal, external, and unparsed entities
                    case NodeConstants.ENTITY_NODE: {
                        entities.SetNamedItem(node);
                        break;
                    }

                    // notations
                    case NodeConstants.NOTATION_NODE: {
                        notations.SetNamedItem(node);
                        break;
                    }

                    // element definitions
                    case NodeImpl.ELEMENT_DEFINITION_NODE: {
                        elements.SetNamedItem(node);
                        break;
                    }

                    // elements
                    case NodeConstants.ELEMENT_NODE: {
                        if (((DocumentImpl)OwnerDocument).allowGrammarAccess){
                            InsertBefore(node, last);
                            last = node;
                            break;
                        }
                    }

                    // NOTE: Should never get here! -Ac
                        goto default; // PORT: Java falls through
                    default: {
                        Console.Out.WriteLine("DeferredDocumentTypeImpl" +
                                           "#synchronizeInfo: " +
                                           "node.getNodeType() = " +
                                           node.NodeType +
                                           ", class = " +
                                           node.GetType().Name);
                    }
                        break; // PORT: Java falls out of the switch
                 }
            }

            // set mutation events flag back to its original value
            OwnerDocumentImpl().MutationEvents = orig;

            // set entities and notations read_only per DOM spec
            SetReadOnly(true, false);
        }

        // synchronizeChildren()
    }
}
