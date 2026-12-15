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
// (org/apache/xerces/dom/DeferredNotationImpl.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Dom.DeferredNodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Notations are how the Document Type Description (DTD) records hints
    /// about the format of an XML "unparsed entity" -- in other words,
    /// non-XML data bound to this document type, which some applications
    /// may wish to consult when manipulating the document. A Notation
    /// represents a name-value pair, with its nodeName being set to the
    /// declared name of the notation.
    ///
    /// Notations are also used to formally declare the "targets" of
    /// Processing Instructions.
    ///
    ///
    /// Note that the Notation's data is non-DOM information; the DOM only
    /// records what and where it is.
    ///
    ///
    /// See the XML 1.0 spec, sections 4.7 and 2.6, for more info.
    ///
    ///
    /// Level 1 of the DOM does not support editing Notation contents.
    ///
    /// </summary>
    public class DeferredNotationImpl : NotationImpl, DeferredNode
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
        internal DeferredNotationImpl(DeferredDocumentImpl ownerDocument, int nodeIndex) : base(ownerDocument, null)
        {


            fNodeIndex = nodeIndex;
            NeedsSyncData(true);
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
        /// Synchronizes the data. This is special because of the way
        /// that the "fast" notation stores its information internally.
        /// </summary>
        protected internal override void SynchronizeData()
        {

            // no need to synchronize again
            NeedsSyncData(false);

            // name
            DeferredDocumentImpl ownerDocument =
                (DeferredDocumentImpl)this.OwnerDocumentImpl();
            name = ownerDocument.GetNodeName(fNodeIndex);

            ownerDocument.GetNodeType(fNodeIndex);
            // public and system ids
            publicId = ownerDocument.GetNodeValue(fNodeIndex);
            systemId = ownerDocument.GetNodeURI(fNodeIndex);
            int extraDataIndex = ownerDocument.GetNodeExtra(fNodeIndex);
            ownerDocument.GetNodeType(extraDataIndex);
            baseURI = ownerDocument.GetNodeName(extraDataIndex);
        }

        // synchronizeData()
    }
}
