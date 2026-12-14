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
// (org/apache/xerces/dom/DeferredTextImpl.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Dom.DeferredNodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Text nodes hold the non-markup, non-Entity content of
    /// an Element or Attribute.
    ///
    /// When a document is first made available to the DOM, there is only
    /// one Text object for each block of adjacent plain-text. Users (ie,
    /// applications) may create multiple adjacent Texts during editing --
    /// see <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Element.Normalize"/> for discussion.
    ///
    ///
    /// Note that CDATASection is a subclass of Text. This is conceptually
    /// valid, since they're really just two different ways of quoting
    /// characters when they're written out as part of an XML stream.
    ///
    /// </summary>
    public class DeferredTextImpl : TextImpl, DeferredNode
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
        internal DeferredTextImpl(DeferredDocumentImpl ownerDocument, int nodeIndex) : base(ownerDocument, null)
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
        /// <summary>Synchronizes the underlying data.</summary>
        protected internal override void SynchronizeData()
        {

            // no need for future synchronizations
            NeedsSyncData(false);

            // get initial text value
            DeferredDocumentImpl ownerDocument =
                (DeferredDocumentImpl) this.OwnerDocumentImpl();
            data = ownerDocument.GetNodeValueString(fNodeIndex);

            // NOTE: We used to normalize adjacent text node values here.
            //       This code has moved to the DeferredDocumentImpl
            //       getNodeValueString() method. -Ac

            // ignorable whitespace
            IsIgnorableWhitespace(ownerDocument.GetNodeExtra(fNodeIndex) == 1);
        }

        // synchronizeData()
    }
}
