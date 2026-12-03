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
// (org/apache/xerces/impl/xs/models/XSCMBinOp.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dtd.Models;
using LiquidTechnologies.Xerces.Impl.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Models
{
    /// <summary>Content model Bin-Op node.</summary>
    public class XSCMBinOp : CMNode
    {
        // -------------------------------------------------------------------
        //  Constructors
        // -------------------------------------------------------------------
        public XSCMBinOp(int type, CMNode leftNode, CMNode rightNode) : base(type)
        {


            // Insure that its one of the types we require
            if ((Type() != XSModelGroupImpl.MODELGROUP_CHOICE)
            &&  (Type() != XSModelGroupImpl.MODELGROUP_SEQUENCE)) {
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
                //
                //  If its an alternation, then if either child is nullable then
                //  this node is nullable. If its a concatenation, then both of
                //  them have to be nullable.
                //
                if (Type() == XSModelGroupImpl.MODELGROUP_CHOICE)
                    return (fLeftChild.IsNullable || fRightChild.IsNullable);
                else if (Type() == XSModelGroupImpl.MODELGROUP_SEQUENCE)
                    return (fLeftChild.IsNullable && fRightChild.IsNullable);
                else
                    throw new Exception("ImplementationMessages.VAL_BST");
            }
        }

        // -------------------------------------------------------------------
        //  Protected, inherited methods
        // -------------------------------------------------------------------
        protected internal override void CalcFirstPos(CMStateSet toSet)
        {
            if (Type() == XSModelGroupImpl.MODELGROUP_CHOICE) {
                // Its the the union of the first positions of our children.
                toSet.SetTo(fLeftChild.FirstPos());
                toSet.Union(fRightChild.FirstPos());
            }
             else if (Type() == XSModelGroupImpl.MODELGROUP_SEQUENCE) {
                //
                //  If our left child is nullable, then its the union of our
                //  children's first positions. Else is our left child's first
                //  positions.
                //
                toSet.SetTo(fLeftChild.FirstPos());
                if (fLeftChild.IsNullable)
                    toSet.Union(fRightChild.FirstPos());
            }
             else {
                throw new Exception("ImplementationMessages.VAL_BST");
            }
        }

        protected internal override void CalcLastPos(CMStateSet toSet)
        {
            if (Type() == XSModelGroupImpl.MODELGROUP_CHOICE) {
                // Its the the union of the first positions of our children.
                toSet.SetTo(fLeftChild.LastPos());
                toSet.Union(fRightChild.LastPos());
            }
            else if (Type() == XSModelGroupImpl.MODELGROUP_SEQUENCE) {
                //
                //  If our right child is nullable, then its the union of our
                //  children's last positions. Else is our right child's last
                //  positions.
                //
                toSet.SetTo(fRightChild.LastPos());
                if (fRightChild.IsNullable)
                    toSet.Union(fLeftChild.LastPos());
            }
            else {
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
        private CMNode fLeftChild;

        private CMNode fRightChild;
    }
}
