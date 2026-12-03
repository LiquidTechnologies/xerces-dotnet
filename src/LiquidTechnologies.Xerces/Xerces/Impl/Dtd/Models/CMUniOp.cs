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
// (org/apache/xerces/impl/dtd/models/CMUniOp.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dtd;

namespace LiquidTechnologies.Xerces.Impl.Dtd.Models
{
    /// <summary>Content model Uni-Op node.</summary>
    public class CMUniOp : CMNode
    {
        // -------------------------------------------------------------------
        //  Constructors
        // -------------------------------------------------------------------
        public CMUniOp(int type, CMNode childNode) : base(type)
        {


            // Insure that its one of the types we require
            if ((Type() != XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE)
            &&  (Type() != XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE)
            &&  (Type() != XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE))
            {
                throw new Exception("ImplementationMessages.VAL_UST");
            }

            // Store the node and init any data that needs it
            fChild = childNode;
        }

        // -------------------------------------------------------------------
        //  Package, final methods
        // -------------------------------------------------------------------
        internal CMNode Child
        {
            get
            {
                return fChild;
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
                    //  For debugging purposes, make sure we got rid of all non '*'
                    //  repetitions. Otherwise, '*' style nodes are always nullable.
                    //
                    if (Type() == XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE)
                        fNullable = fChild.IsNullable ? 1 : 0;
                    else
                        fNullable = 1;
                }
                return fNullable == 1;
            }
        }

        // -------------------------------------------------------------------
        //  Protected, inherited methods
        // -------------------------------------------------------------------
        protected internal override void CalcFirstPos(CMStateSet toSet)
        {
            // Its just based on our child node's first pos
            toSet.SetTo(fChild.FirstPos());
        }

        protected internal override void CalcLastPos(CMStateSet toSet)
        {
            // Its just based on our child node's last pos
            toSet.SetTo(fChild.LastPos());
        }

        // -------------------------------------------------------------------
        //  Private data members
        //
        //  fChild
        //      This is the reference to the one child that we have for this
        //      unary operation.
        // -------------------------------------------------------------------
        private readonly CMNode fChild;

        //  Cached result of isNullable(); -1 means not yet calculated.
        private int fNullable = -1;
    }
}
