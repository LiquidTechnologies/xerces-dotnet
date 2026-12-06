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
// (org/apache/xerces/impl/dtd/models/CMAny.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Dtd.Models
{
    /// <summary>Content model any node.</summary>
    public class CMAny : CMNode
    {
        //
        // Data
        //
        /// <summary>
        /// The any content model type. This value is one of the following:
        /// XMLContentSpec.CONTENTSPECNODE_ANY,
        /// XMLContentSpec.CONTENTSPECNODE_ANY_OTHER,
        /// XMLContentSpec.CONTENTSPECNODE_ANY_LOCAL.
        /// </summary>
        private readonly int fType;

        /// <summary>
        /// URI of the any content model. This value is set if the type is
        /// of the following:
        /// XMLContentSpec.CONTENTSPECNODE_ANY,
        /// XMLContentSpec.CONTENTSPECNODE_ANY_OTHER.
        /// </summary>
        private readonly string fURI;

        /// <summary>
        /// Part of the algorithm to convert a regex directly to a DFA
        /// numbers each leaf sequentially. If its -1, that means its an
        /// epsilon node. Zero and greater are non-epsilon positions.
        /// </summary>
        private int fPosition = -1;

        //
        // Constructors
        //
        /// <summary>Constructs a content model any.</summary>
        public CMAny(int type, string uri, int position) : base(type)
        {


            // Store the information
            fType = type;
            fURI = uri;
            fPosition = position;
        }

        //
        // Package methods
        //
        internal new int Type
        {
            get
            {
                return fType;
            }
        }

        internal string URI
        {
            get
            {
                return fURI;
            }
        }

        internal int Position
        {
            get
            {
                return fPosition;
            }
            set
            {
                fPosition = value;
            }
        }

        //
        // CMNode methods
        //
        
        // package
        public override bool IsNullable
        {
            get
            {
                // Leaf nodes are never nullable unless its an epsilon node
                return (fPosition == -1);
            }
        }

        public override string ToString()
        {
            StringBuilder strRet = new StringBuilder();
            strRet.Append('(');
            strRet.Append("##any:uri=");
            strRet.Append(fURI);
            strRet.Append(')');
            if (fPosition >= 0) {
                strRet.Append(" (Pos:")
                      .Append(JavaInteger.ToString(fPosition))
                      .Append(')');
            }
            return strRet.ToString();
        }

        // protected
        protected internal override void CalcFirstPos(CMStateSet toSet)
        {
            // If we are an epsilon node, then the first pos is an empty set
            if (fPosition == -1)
                toSet.ZeroBits();

            // Otherwise, its just the one bit of our position
            else
                toSet.SetBit(fPosition);
        }

        protected internal override void CalcLastPos(CMStateSet toSet)
        {
            // If we are an epsilon node, then the last pos is an empty set
            if (fPosition == -1)
                toSet.ZeroBits();

            // Otherwise, its just the one bit of our position
            else
                toSet.SetBit(fPosition);
        }
    }
}
