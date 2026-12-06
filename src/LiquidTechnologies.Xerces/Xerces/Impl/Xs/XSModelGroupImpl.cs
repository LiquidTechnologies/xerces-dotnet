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
// (org/apache/xerces/impl/xs/XSModelGroupImpl.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Xs.XSModelGroupConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>Store schema model group declaration.</summary>
    public class XSModelGroupImpl : XSModelGroup
    {
        // types of model groups
        // REVISIT: can't use same constants as those for particles, because
        // there are place where the constants are used together. For example,
        // to check whether the content is an element or a sequence.
        public const short MODELGROUP_CHOICE = 101;

        public const short MODELGROUP_SEQUENCE = 102;

        public const short MODELGROUP_ALL = 103;

        // compositor of the model group
        public short fCompositor;

        // particles
        public XSParticleDecl[] fParticles = null;

        public int fParticleCount = 0;

        // this particle's optional annotations
        public XSObjectList fAnnotations = null;

        // whether this model group contains nothing
        public virtual bool IsEmpty
        {
            get
            {
                for (int i = 0; i < fParticleCount; i++) {
                    if (!fParticles[i].IsEmpty)
                        return false;
                }
                return true;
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
            if (fCompositor == MODELGROUP_CHOICE)
                return MinEffectiveTotalRangeChoice();
            else
                return MinEffectiveTotalRangeAllSeq();
        }

        // return the sum of all min values of the particles
        private int MinEffectiveTotalRangeAllSeq()
        {
            int total = 0;
            for (int i = 0; i < fParticleCount; i++)
                total += fParticles[i].MinEffectiveTotalRange();
            return total;
        }

        // return the min of all min values of the particles
        private int MinEffectiveTotalRangeChoice()
        {
            int min = 0, one;
            if (fParticleCount > 0)
                min = fParticles[0].MinEffectiveTotalRange();

            for (int i = 1; i < fParticleCount; i++) {
                one = fParticles[i].MinEffectiveTotalRange();
                if (one < min)
                    min = one;
            }

            return min;
        }

        public virtual int MaxEffectiveTotalRange()
        {
            if (fCompositor == MODELGROUP_CHOICE)
                return MaxEffectiveTotalRangeChoice();
            else
                return MaxEffectiveTotalRangeAllSeq();
        }

        // if one of the max value of the particles is unbounded, return unbounded;
        // otherwise return the sum of all max values
        private int MaxEffectiveTotalRangeAllSeq()
        {
            int total = 0, one;
            for (int i = 0; i < fParticleCount; i++) {
                one = fParticles[i].MaxEffectiveTotalRange();
                if (one == SchemaSymbols.OCCURRENCE_UNBOUNDED)
                    return SchemaSymbols.OCCURRENCE_UNBOUNDED;
                total += one;
            }
            return total;
        }

        // if one of the max value of the particles is unbounded, return unbounded;
        // otherwise return the max of all max values
        private int MaxEffectiveTotalRangeChoice()
        {
            int max = 0, one;
            if (fParticleCount > 0) {
                max = fParticles[0].MaxEffectiveTotalRange();
                if (max == SchemaSymbols.OCCURRENCE_UNBOUNDED)
                    return SchemaSymbols.OCCURRENCE_UNBOUNDED;
            }

            for (int i = 1; i < fParticleCount; i++) {
                one = fParticles[i].MaxEffectiveTotalRange();
                if (one == SchemaSymbols.OCCURRENCE_UNBOUNDED)
                    return SchemaSymbols.OCCURRENCE_UNBOUNDED;
                if (one > max)
                    max = one;
            }
            return max;
        }

        /// <summary>get the string description of this particle</summary>
        private string fDescription = null;

        public override string ToString()
        {
            // REVISIT: Commented code may help to eliminate redundant parentheses (test first before committing)
            if (fDescription == null) {
                StringBuilder buffer = new StringBuilder();
                if (fCompositor == MODELGROUP_ALL)
                    buffer.Append("all(");
                else  //if (fMinOccurs != 1 || fMaxOccurs != 1)
                    buffer.Append('(');
                if (fParticleCount > 0)
                    buffer.Append(fParticles[0].ToString());
                for (int i = 1; i < fParticleCount; i++) {
                    if (fCompositor == MODELGROUP_CHOICE)
                        buffer.Append('|');
                    else
                        buffer.Append(',');
                    buffer.Append(fParticles[i].ToString());
                }
                //if (fCompositor == MODELGROUP_ALL || fMinOccurs != 1 || fMaxOccurs != 1)
                      buffer.Append(')');
                fDescription = buffer.ToString();
            }
            return fDescription;
        }

        public virtual void Reset()
        {
            fCompositor = MODELGROUP_SEQUENCE;
            fParticles = null;
            fParticleCount = 0;
            fDescription = null;
            fAnnotations = null;
        }

        /// <summary>Get the type of the object, i.e ELEMENT_DECLARATION.</summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.MODEL_GROUP;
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

        /// <summary>
        /// {compositor} One of all, choice or sequence. The valid constants values
        /// are: ALL, CHOICE, SEQUENCE.
        /// </summary>
        public virtual short Compositor
        {
            get
            {
                if (fCompositor == MODELGROUP_CHOICE)
                    return XSModelGroupConstants.COMPOSITOR_CHOICE;
                else if (fCompositor == MODELGROUP_SEQUENCE)
                    return XSModelGroupConstants.COMPOSITOR_SEQUENCE;
                else
                    return XSModelGroupConstants.COMPOSITOR_ALL;
            }
        }

        /// <summary>{particles} A list of particles</summary>
        public virtual XSObjectList Particles
        {
            get
            {
                return new XSObjectListImpl(fParticles, fParticleCount);
            }
        }

        /// <summary>Optional. Annotation.</summary>
        public virtual XSAnnotation Annotation
        {
            get
            {
                return (fAnnotations != null) ? (XSAnnotation) fAnnotations.Item(0) : null;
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

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSObject.NamespaceItem"/>
        public virtual XSNamespaceItem NamespaceItem
        {
            get
            {
                return null;
            }
        }
    }
}
