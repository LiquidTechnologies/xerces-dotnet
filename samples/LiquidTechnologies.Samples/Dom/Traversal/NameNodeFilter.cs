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
// (dom/traversal/NameNodeFilter.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal.NodeFilterConstants;

namespace LiquidTechnologies.Samples.Dom.Traversal
{
    /// <summary>
    /// An example filter which enables the client to set a <b>name</b> value
    /// accept those node names which <b>match</b> (or explicitly <b>not match</b>)
    /// the set name value.
    /// </summary>
    public class NameNodeFilter : NodeFilter
    {
        internal string fName;

        internal bool fMatch = true;

        /// <summary>
        /// Return the name to compare with node name. If null, all node names
        ///  are successfully matched.
        /// </summary>
        public virtual string Name
        {
            get
            {
                return this.fName;
            }
            // <summary>
            // The name to compare with the node name. If null, all node names
            //  are successfully matched.
            // </summary>
            set
            {
                this.fName = value;
            }
        }

        /// <summary>Return match value.</summary>
        public virtual bool Match
        {
            get
            {
                return this.fMatch;
            }
            // <summary>
            // Controls whether the node name is accepted when it <b>does</b> match
            //  the setName value, or when it <b>does not</b> match the setName value.
            //  If the setName value is null this match value does not matter, and
            //  all names will match.
            //  If match is true, the node name is accepted when it matches.
            //  If match is false, the node name is accepted when does not match.
            // </summary>
            set
            {
                this.fMatch = value;
            }
        }

        /// <summary>acceptNode determines if this filter accepts a node name or not.</summary>
        public virtual short AcceptNode(Node n)
        {

            if (fName == null || fMatch && n.NodeName.Equals(fName, StringComparison.Ordinal)
            ||  !fMatch && !n.NodeName.Equals(fName, StringComparison.Ordinal))
                return FILTER_ACCEPT;
            else
                return FILTER_REJECT;
        }
    }
}
