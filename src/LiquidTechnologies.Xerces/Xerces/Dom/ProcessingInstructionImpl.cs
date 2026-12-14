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
// (org/apache/xerces/dom/ProcessingInstructionImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Processing Instructions (PIs) permit documents to carry
    /// processor-specific information alongside their actual content. PIs
    /// are most common in XML, but they are supported in HTML as well.
    ///
    /// This class inherits from CharacterDataImpl to reuse its setNodeValue method.
    ///
    /// </summary>
    public class ProcessingInstructionImpl : CharacterDataImpl, ProcessingInstruction
    {
        //
        // Data
        //
        protected internal string target;

        //
        // Constructors
        //
        /// <summary>Factory constructor.</summary>
        public ProcessingInstructionImpl(CoreDocumentImpl ownerDoc, string target, string data) : base(ownerDoc, data)
        {

            this.target = target;
        }

        //
        // Node methods
        //
        /// <summary>
        /// A short integer indicating what type of node this is. The named
        /// constants for this value are defined in the org.w3c.dom.Node interface.
        /// </summary>
        public override short NodeType
        {
            get
            {
                return NodeConstants.PROCESSING_INSTRUCTION_NODE;
            }
        }

        /// <summary>Returns the target</summary>
        public override string NodeName
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return target;
            }
        }

        //
        // ProcessingInstruction methods
        //
        /// <summary>
        /// A PI's "target" states what processor channel the PI's data
        /// should be directed to. It is defined differently in HTML and XML.
        /// In XML, a PI's "target" is the first (whitespace-delimited) token
        /// following the "^lt;?" token that begins the PI.
        /// In HTML, target is always null.
        /// Note that getNodeName is aliased to getTarget.
        /// </summary>
        public virtual string Target
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return target;
            }
        }

        // getTarget():String
        /// <summary>
        /// Returns the absolute base URI of this node or null if the implementation
        /// wasn't able to obtain an absolute URI. Note: If the URI is malformed, a
        /// null is returned.
        /// </summary>
        /// <returns>The absolute base URI of this node or null.</returns>
        public override string BaseURI
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return ownerNode.BaseURI;
            }
        }
    }
}
