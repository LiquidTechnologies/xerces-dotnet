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
// (org/apache/xerces/impl/dtd/models/CMNode.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl.Dtd.Models
{
    /// <summary>A content model node.</summary>
    public abstract class CMNode
    {
        // -------------------------------------------------------------------
        //  Constructors
        // -------------------------------------------------------------------
        public CMNode(int type)
        {
            fType = type;
        }

        // -------------------------------------------------------------------
        //  Package, abstract methods
        // -------------------------------------------------------------------
        // made this public so it could be implemented and used outside this package -neilg.
        public abstract bool IsNullable { get; }

        // -------------------------------------------------------------------
        //  Package final methods
        // -------------------------------------------------------------------
        public int Type()
        {
            return fType;
        }

        // made this public so it could be implemented and used outside this package -neilg.
        public CMStateSet FirstPos()
        {
            if (fFirstPos == null)
            {
                fFirstPos = new CMStateSet(fMaxStates);
                CalcFirstPos(fFirstPos);
            }
            return fFirstPos;
        }

        // made this public so it could be implemented and used outside this package -neilg.
        public CMStateSet LastPos()
        {
            if (fLastPos == null)
            {
                fLastPos = new CMStateSet(fMaxStates);
                CalcLastPos(fLastPos);
            }
            return fLastPos;
        }

        internal void SetFollowPos(CMStateSet setToAdopt)
        {
            fFollowPos = setToAdopt;
        }

        public void SetMaxStates(int maxStates)
        {
            fMaxStates = maxStates;
        }

        public virtual bool IsCompactedForUPA
        {
            get
            {
                return fCompactedForUPA;
            }
        }

        public virtual void SetIsCompactUPAModel(bool value)
        {
            fCompactedForUPA = value;
        }

        // -------------------------------------------------------------------
        //  Protected, abstract methods
        // -------------------------------------------------------------------
        protected internal abstract void CalcFirstPos(CMStateSet toSet);

        protected internal abstract void CalcLastPos(CMStateSet toSet);

        // -------------------------------------------------------------------
        //  Private data members
        //
        //  fType
        //      The type of node. This indicates whether its a leaf or an
        //      operation. Though we also do derived classes for these types,
        //      it is too expensive to use runtime typing to find this out.
        //      This is one of the ContentSpecNode.NODE_XXX types.
        //
        //  fFirstPos
        //      The set of NFA states that represent the entry states of this
        //      node in the DFA.
        //
        //  fFollowPos
        //      The set of NFA states that can be gotten to from from this
        //      node in the DFA.
        //
        //  fLastPos
        //      The set of NFA states that represent the final states of this
        //      node in the DFA.
        //
        //  fMaxStates
        //      The maximum number of states that the NFA has, which means the
        //      max number of NFA states that have to be traced in the state
        //      sets during the building of the DFA. Its unfortunate that it
        //      has to be stored redundantly, but we need to fault in the
        //      state set members and they have to be sized to this size. We
        //      init to to -1 so it will cause an error if its used without
        //      being initialized.
        // -------------------------------------------------------------------
        private readonly int fType;

        private CMStateSet fFirstPos = null;

        private CMStateSet fFollowPos = null;

        private CMStateSet fLastPos = null;

        private int fMaxStates = -1;

        /*
        * This boolean is true if the model represented by the CMNode does not represent
        * the true model from the schema, but has had its min/maxOccurs modified for a
        * more compact representation (for purposes of UPA).
        */
        private bool fCompactedForUPA = false;
    }
}
