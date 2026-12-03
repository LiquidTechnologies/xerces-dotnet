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
// (org/apache/xerces/impl/xs/XSParticleDecl.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>Store schema particle declaration.</summary>
    public class XSParticleDecl : XSParticle
    {
        // types of particles
        public const short PARTICLE_EMPTY = 0;

        public const short PARTICLE_ELEMENT = 1;

        public const short PARTICLE_WILDCARD = 2;

        public const short PARTICLE_MODELGROUP = 3;

        public const short PARTICLE_ZERO_OR_MORE = 4;

        public const short PARTICLE_ZERO_OR_ONE = 5;

        public const short PARTICLE_ONE_OR_MORE = 6;

        // type of the particle
        public short fType = PARTICLE_EMPTY;

        // term of the particle
        // for PARTICLE_ELEMENT : the element decl
        // for PARTICLE_WILDCARD: the wildcard decl
        // for PARTICLE_MODELGROUP: the model group
        public XSTerm fValue = null;

        // minimum occurrence of this particle
        public int fMinOccurs = 1;

        // maximum occurrence of this particle
        public int fMaxOccurs = 1;

        // optional annotation
        public XSObjectList fAnnotations = null;

        // clone this decl
        public virtual XSParticleDecl MakeClone()
        {
            XSParticleDecl particle = new XSParticleDecl();
            particle.fType = fType;
            particle.fMinOccurs = fMinOccurs;
            particle.fMaxOccurs = fMaxOccurs;
            particle.fDescription = fDescription;
            particle.fValue = fValue;
            particle.fAnnotations = fAnnotations;
            return particle;
        }

        /// <summary>
        /// 3.9.6 Schema Component Constraint: Particle Emptiable
        /// whether this particle is emptible
        /// </summary>
        public virtual bool Emptiable()
        {
            return MinEffectiveTotalRange() == 0;
        }

        // whether this particle contains nothing
        public virtual bool IsEmpty
        {
            get
            {
                if (fType == PARTICLE_EMPTY)
                     return true;
                if (fType == PARTICLE_ELEMENT || fType == PARTICLE_WILDCARD)
                    return false;

                return ((XSModelGroupImpl)fValue).IsEmpty;
            }
        }

        /// <summary>
        /// 3.8.6 Effective Total Range (all and sequence) and
        ///       Effective Total Range (choice)
        /// The following methods are used to return min/max range for a particle.
        /// They are not exactly the same as it's described in the spec, but all the
        /// values from the spec are retrievable by these methods.
        /// </summary>
        public virtual int MinEffectiveTotalRange()
        {
            if (fType == XSParticleDecl.PARTICLE_EMPTY) {
                return 0;
            }
            if (fType == PARTICLE_MODELGROUP) {
                return ((XSModelGroupImpl)fValue).MinEffectiveTotalRange() * fMinOccurs;
            }
            return fMinOccurs;
        }

        public virtual int MaxEffectiveTotalRange()
        {
            if (fType == XSParticleDecl.PARTICLE_EMPTY) {
                return 0;
            }
            if (fType == PARTICLE_MODELGROUP) {
                int max = ((XSModelGroupImpl)fValue).MaxEffectiveTotalRange();
                if (max == SchemaSymbols.OCCURRENCE_UNBOUNDED)
                    return SchemaSymbols.OCCURRENCE_UNBOUNDED;
                if (max != 0 && fMaxOccurs == SchemaSymbols.OCCURRENCE_UNBOUNDED)
                    return SchemaSymbols.OCCURRENCE_UNBOUNDED;
                return max * fMaxOccurs;
            }
            return fMaxOccurs;
        }

        /// <summary>get the string description of this particle</summary>
        private string fDescription = null;

        public override string ToString()
        {
            if (fDescription == null) {
                StringBuilder buffer = new StringBuilder();
                AppendParticle(buffer);
                if (!(fMinOccurs == 0 && fMaxOccurs == 0 ||
                      fMinOccurs == 1 && fMaxOccurs == 1)) {
                    buffer.Append('{').Append(fMinOccurs);
                    if (fMaxOccurs == SchemaSymbols.OCCURRENCE_UNBOUNDED)
                        buffer.Append("-UNBOUNDED");
                    else if (fMinOccurs != fMaxOccurs)
                        buffer.Append('-').Append(fMaxOccurs);
                    buffer.Append('}');
                }
                fDescription = buffer.ToString();
            }
            return fDescription;
        }

        /// <summary>
        /// append the string description of this particle to the string buffer
        /// this is for error message.
        /// </summary>
        internal virtual void AppendParticle(StringBuilder buffer)
        {
            switch (fType) {
            case PARTICLE_EMPTY:
                buffer.Append("EMPTY");
                break;
            case PARTICLE_ELEMENT:
                buffer.Append(fValue.ToString());
                break;
            case PARTICLE_WILDCARD:
                buffer.Append('(');
                buffer.Append(fValue.ToString());
                buffer.Append(')');
                break;
            case PARTICLE_MODELGROUP:
                buffer.Append(fValue.ToString());
                break;
            }
        }

        public virtual void Reset()
        {
            fType = PARTICLE_EMPTY;
            fValue = null;
            fMinOccurs = 1;
            fMaxOccurs = 1;
            fDescription = null;
            fAnnotations = null;
        }

        /// <summary>Get the type of the object, i.e ELEMENT_DECLARATION.</summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.PARTICLE;
            }
        }

        /// <summary>
        /// The <c>name</c> of this <c>XSObject</c> depending on the
        /// <c>XSObject</c> type.
        /// </summary>
        public virtual string Name
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// The namespace URI of this node, or <c>null</c> if it is
        /// unspecified.  defines how a namespace URI is attached to schema
        /// components.
        /// </summary>
        public virtual string Namespace
        {
            get
            {
                return null;
            }
        }

        /// <summary>{min occurs} determines the minimum number of terms that can occur.</summary>
        public virtual int MinOccurs
        {
            get
            {
                return fMinOccurs;
            }
        }

        /// <summary>{max occurs} whether the maxOccurs value is unbounded.</summary>
        public virtual bool MaxOccursUnbounded
        {
            get
            {
                return fMaxOccurs == SchemaSymbols.OCCURRENCE_UNBOUNDED;
            }
        }

        /// <summary>{max occurs} determines the maximum number of terms that can occur.</summary>
        public virtual int MaxOccurs
        {
            get
            {
                return fMaxOccurs;
            }
        }

        /// <summary>{term} One of a model group, a wildcard, or an element declaration.</summary>
        public virtual XSTerm Term
        {
            get
            {
                return fValue;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSObject.NamespaceItem"/>
        public virtual XSNamespaceItem NamespaceItem
        {
            get
            {
                return null;
            }
        }

        /// <summary>Optional. Annotations.</summary>
        public virtual XSObjectList Annotations
        {
            get
            {
                return (fAnnotations != null) ? fAnnotations : XSObjectListImpl.EMPTY_LIST;
            }
        }
    }
}
