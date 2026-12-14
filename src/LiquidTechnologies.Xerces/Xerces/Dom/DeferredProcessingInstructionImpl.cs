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
// (org/apache/xerces/dom/DeferredProcessingInstructionImpl.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Dom.DeferredNodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Processing Instructions (PIs) permit documents to carry
    /// processor-specific information alongside their actual content. PIs
    /// are most common in XML, but they are supported in HTML as well.
    /// </summary>
    public class DeferredProcessingInstructionImpl : ProcessingInstructionImpl, DeferredNode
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
        internal DeferredProcessingInstructionImpl(DeferredDocumentImpl ownerDocument, int nodeIndex) : base(ownerDocument, null, null)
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
        /// <summary>Synchronizes the data.</summary>
        protected internal override void SynchronizeData()
        {

            // no need to sync in the future
            NeedsSyncData(false);

            // fluff data
            DeferredDocumentImpl ownerDocument =
                (DeferredDocumentImpl) this.OwnerDocumentImpl();
            target  = ownerDocument.GetNodeName(fNodeIndex);
            data = ownerDocument.GetNodeValueString(fNodeIndex);
        }

        // synchronizeData()
    }
}
