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
// (org/apache/xerces/impl/dtd/models/CMLeaf.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Dtd.Models
{
    /// <summary>Content model leaf node.</summary>
    public class CMLeaf : CMNode
    {
        //
        // Data
        //
        /// <summary>This is the element that this leaf represents.</summary>
        private readonly QName fElement = new QName();

        /// <summary>
        /// Part of the algorithm to convert a regex directly to a DFA
        /// numbers each leaf sequentially. If its -1, that means its an
        /// epsilon node. Zero and greater are non-epsilon positions.
        /// </summary>
        private int fPosition = -1;

        //
        // Constructors
        //
        /// <summary>Constructs a content model leaf.</summary>
        public CMLeaf(QName element, int position) : base(XMLContentSpec.CONTENTSPECNODE_LEAF)
        {


            // Store the element index and position
            fElement.SetValues(element);
            fPosition = position;
        }

        /// <summary>Constructs a content model leaf.</summary>
        public CMLeaf(QName element) : base(XMLContentSpec.CONTENTSPECNODE_LEAF)
        {


            // Store the element index and position
            fElement.SetValues(element);
        }

        //
        // Package methods
        //
        internal QName Element
        {
            get
            {
                return fElement;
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
            StringBuilder strRet = new StringBuilder(fElement.ToString());
            strRet.Append(" (");
            strRet.Append(fElement.uri);
            strRet.Append(',');
            strRet.Append(fElement.localpart);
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
