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
// (org/apache/xerces/impl/xs/models/XSCMUniOp.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dtd.Models;
using LiquidTechnologies.Xerces.Impl.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Models
{
    /// <summary>Content model Uni-Op node.</summary>
    public class XSCMUniOp : CMNode
    {
        // -------------------------------------------------------------------
        //  Constructors
        // -------------------------------------------------------------------
        public XSCMUniOp(int type, CMNode childNode) : base(type)
        {


            // Insure that its one of the types we require
            if ((Type() != XSParticleDecl.PARTICLE_ZERO_OR_ONE)
            &&  (Type() != XSParticleDecl.PARTICLE_ZERO_OR_MORE)
            &&  (Type() != XSParticleDecl.PARTICLE_ONE_OR_MORE)) {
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
                //
                //  For debugging purposes, make sure we got rid of all non '*'
                //  repetitions. Otherwise, '*' style nodes are always nullable.
                //
                if (Type() == XSParticleDecl.PARTICLE_ONE_OR_MORE)
                    return fChild.IsNullable;
                else
                    return true;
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
        private CMNode fChild;
    }
}
