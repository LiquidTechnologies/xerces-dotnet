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
// (org/apache/xerces/impl/dtd/models/CMBinOp.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl.Dtd;

namespace LiquidTechnologies.Xerces.Impl.Dtd.Models
{
    /// <summary>Content model Bin-Op node.</summary>
    public class CMBinOp : CMNode
    {
        // -------------------------------------------------------------------
        //  Constructors
        // -------------------------------------------------------------------
        public CMBinOp(int type, CMNode leftNode, CMNode rightNode) : base(type)
        {


            // Insure that its one of the types we require
            if ((Type() != XMLContentSpec.CONTENTSPECNODE_CHOICE)
            &&  (Type() != XMLContentSpec.CONTENTSPECNODE_SEQ))
            {
                throw new Exception("ImplementationMessages.VAL_BST");
            }

            // Store the nodes and init any data that needs it
            fLeftChild = leftNode;
            fRightChild = rightNode;
        }

        // -------------------------------------------------------------------
        //  Package, final methods
        // -------------------------------------------------------------------
        internal CMNode Left
        {
            get
            {
                return fLeftChild;
            }
        }

        internal CMNode Right
        {
            get
            {
                return fRightChild;
            }
        }

        // -------------------------------------------------------------------
        //  Package, inherited methods
        // -------------------------------------------------------------------
        public override bool IsNullable
        {
            get
            {
                if (fNullable == -1) {
                    //
                    //  If it's an alternation, then if either child is nullable then
                    //  this node is nullable. If it's a concatenation, then both of
                    //  them have to be nullable.
                    //
                    if (Type() == XMLContentSpec.CONTENTSPECNODE_CHOICE)
                        fNullable = (fLeftChild.IsNullable || fRightChild.IsNullable) ? 1 : 0;
                    else if (Type() == XMLContentSpec.CONTENTSPECNODE_SEQ)
                        fNullable = (fLeftChild.IsNullable && fRightChild.IsNullable) ? 1 : 0;
                    else
                        throw new Exception("ImplementationMessages.VAL_BST");
                }
                return fNullable == 1;
            }
        }

        // -------------------------------------------------------------------
        //  Protected, inherited methods
        // -------------------------------------------------------------------
        protected internal override void CalcFirstPos(CMStateSet toSet)
        {
            if (Type() == XMLContentSpec.CONTENTSPECNODE_CHOICE)
            {
                // Its the the union of the first positions of our children.
                toSet.SetTo(fLeftChild.FirstPos());
                toSet.Union(fRightChild.FirstPos());
            }
             else if (Type() == XMLContentSpec.CONTENTSPECNODE_SEQ)
            {
                //
                //  If our left child is nullable, then its the union of our
                //  children's first positions. Else is our left child's first
                //  positions.
                //
                toSet.SetTo(fLeftChild.FirstPos());
                if (fLeftChild.IsNullable)
                    toSet.Union(fRightChild.FirstPos());
            }
             else
            {
                throw new Exception("ImplementationMessages.VAL_BST");
            }
        }

        protected internal override void CalcLastPos(CMStateSet toSet)
        {
            if (Type() == XMLContentSpec.CONTENTSPECNODE_CHOICE)
            {
                // Its the the union of the first positions of our children.
                toSet.SetTo(fLeftChild.LastPos());
                toSet.Union(fRightChild.LastPos());
            }
             else if (Type() == XMLContentSpec.CONTENTSPECNODE_SEQ)
            {
                //
                //  If our right child is nullable, then its the union of our
                //  children's last positions. Else is our right child's last
                //  positions.
                //
                toSet.SetTo(fRightChild.LastPos());
                if (fRightChild.IsNullable)
                    toSet.Union(fLeftChild.LastPos());
            }
             else
            {
                throw new Exception("ImplementationMessages.VAL_BST");
            }
        }

        // -------------------------------------------------------------------
        //  Private data members
        //
        //  fLeftChild
        //  fRightChild
        //      These are the references to the two nodes that are on either
        //      side of this binary operation.
        // -------------------------------------------------------------------
        private readonly CMNode fLeftChild;

        private readonly CMNode fRightChild;

        //  Cached result of isNullable(); -1 means not yet calculated.
        private int fNullable = -1;
    }
}
