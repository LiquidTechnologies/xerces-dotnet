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
// (org/apache/xerces/impl/xs/traversers/XSDAbstractParticleTraverser.java, commit 12a1d295).

using System;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    internal abstract class XSDAbstractParticleTraverser : XSDAbstractTraverser
    {
        internal XSDAbstractParticleTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        /// <summary>
        /// Traverse the "All" declaration
        ///
        /// &lt;all
        ///   id = ID
        ///   maxOccurs = 1 : 1
        ///   minOccurs = (0 | 1) : 1&gt;
        ///   Content: (annotation?, (element | any | group)*)
        /// &lt;/all&gt;
        /// </summary>
        internal virtual XSParticleDecl TraverseAll(Element allDecl, XSDocumentInfo schemaDoc, SchemaGrammar grammar, int allContextFlags, XSObject parent)
        {

            // General Attribute Checking

            object[] attrValues = fAttrChecker.CheckAttributes(allDecl, false, schemaDoc);

            Element child = DOMUtil.GetFirstChildElement(allDecl);

            XSAnnotationImpl annotation = null;
            if (child !=null && DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                annotation = TraverseAnnotationDecl(child, attrValues, false, schemaDoc);
                child = DOMUtil.GetNextSiblingElement(child);
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(allDecl);
                if (text != null) {
                    annotation = TraverseSyntheticAnnotation(allDecl, text, attrValues, false, schemaDoc);
                }
            }
            string childName = null;
            XSParticleDecl particle;
            fPArray.PushContext();

            for (; child != null; child = DOMUtil.GetNextSiblingElement(child)) {

                particle = null;
                childName = DOMUtil.GetLocalName(child);

                // Only elements are allowed in <all>
                if (childName.Equals(SchemaSymbols.ELT_ELEMENT, StringComparison.Ordinal)) {
                    particle = fSchemaHandler.fElementTraverser.TraverseLocal(child, schemaDoc, grammar, PROCESSING_ALL_EL, parent);
                    if (particle != null) {
                        fPArray.AddParticle(particle);
                    }
                }
                else {
                    // XML Schema 1.1 - allow wildcard and group
                    if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                        if (childName.Equals(SchemaSymbols.ELT_ANY, StringComparison.Ordinal)) {
                            particle = fSchemaHandler.fWildCardTraverser.TraverseAny(child, schemaDoc, grammar);
                            if (particle != null) {
                                fPArray.AddParticle(particle);
                            }
                        }
                        else if (childName.Equals(SchemaSymbols.ELT_GROUP, StringComparison.Ordinal)) {
                            // check for the constraints on minOccurs and maxOccurs attributes of xs:group particle
                            object[] groupAttrValues = fAttrChecker.CheckAttributes(child, false, schemaDoc);
                            XInt  groupMinAttr = (XInt)  groupAttrValues[XSAttributeChecker.ATTIDX_MINOCCURS];
                            XInt  groupMaxAttr = (XInt)  groupAttrValues[XSAttributeChecker.ATTIDX_MAXOCCURS];
                            if (!(groupMinAttr.IntValue() == 1 && groupMaxAttr.IntValue() == 1)) {
                                ReportSchemaError("cos-all-limited.1.3", null, child);
                            }

                            particle = fSchemaHandler.fGroupTraverser.TraverseLocal(child, schemaDoc, grammar);
                            if (particle != null) {
                                ExpandGroupParticleForCompositorAll(particle, child);
                            }
                        }
                        else {
                           // in XML Schema 1.1 mode, it's an error to have anything other than xs:any or xs:group at this point.
                           // report an error.
                           object[] args = {"all", "(annotation?, (element | any | group)*)", DOMUtil.GetLocalName(child)};
                           ReportSchemaError("s4s-elt-must-match.1", args, child);
                        }
                    }
                    else {
                        // in XML Schema 1.0 mode, it's an error to have anything other than xs:element at this point.
                        // report an error.
                        object[] args = {"all", "(annotation?, element*)", DOMUtil.GetLocalName(child)};
                        ReportSchemaError("s4s-elt-must-match.1", args, child);
                    }
                }
            }

            particle = null;
            XInt minAtt = (XInt)attrValues[XSAttributeChecker.ATTIDX_MINOCCURS];
            XInt maxAtt = (XInt)attrValues[XSAttributeChecker.ATTIDX_MAXOCCURS];
            long? defaultVals = (long?)attrValues[XSAttributeChecker.ATTIDX_FROMDEFAULT];

            XSModelGroupImpl group = new XSModelGroupImpl();
            group.fCompositor = XSModelGroupImpl.MODELGROUP_ALL;
            group.fParticleCount = fPArray.ParticleCount;
            group.fParticles = fPArray.PopContext();
            XSObjectList annotations;
            if (annotation != null) {
                annotations = new XSObjectListImpl();
                ((XSObjectListImpl)annotations).AddXSObject(annotation);
            } else {
                annotations = XSObjectListImpl.EMPTY_LIST;
            }
            group.fAnnotations = annotations;
            particle = new XSParticleDecl();
            particle.fType = XSParticleDecl.PARTICLE_MODELGROUP;
            particle.fMinOccurs = minAtt.IntValue();
            particle.fMaxOccurs = maxAtt.IntValue();
            particle.fValue = group;
            particle.fAnnotations = annotations;

            particle = CheckOccurrences(particle,
                    SchemaSymbols.ELT_ALL,
                    (Element)allDecl.ParentNode,
                    allContextFlags,
                    defaultVals.Value);
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            return particle;
        }

        /*
        * Given a particle declaration (having model-group as it's term) add all-of it's leaf descendant
        * particles (element and wild-card declarations) to a global particle array (fPArray), by expanding
        * the input particle (method argument) recursively.
        */
        private void ExpandGroupParticleForCompositorAll(XSParticleDecl particle, Element contextElement)
        {

            XSModelGroupImpl group = (XSModelGroupImpl) particle.fValue;
            if (group.Compositor == XSModelGroupConstants.COMPOSITOR_ALL) {
                XSParticleDecl[] subParticles = group.fParticles;
                for (int partlIdx = 0; partlIdx < group.fParticleCount; partlIdx++) {
                   short particleType = subParticles[partlIdx].fType;
                   if (particleType == XSParticleDecl.PARTICLE_ELEMENT  ||
                       particleType == XSParticleDecl.PARTICLE_WILDCARD) {
                         fPArray.AddParticle(subParticles[partlIdx]);
                   }
                   else {
                       // the sub particle is a model-group. call the method recursively.
                       ExpandGroupParticleForCompositorAll(subParticles[partlIdx], contextElement);
                   }
                }
            }
            else {
                string wrongCompsName = (group.Compositor == XSModelGroupConstants.COMPOSITOR_SEQUENCE) ?
                                         "xs:"+SchemaSymbols.ELT_SEQUENCE : "xs:"+SchemaSymbols.ELT_CHOICE;
                // it's an error to have a non-all (xs:all) compositor within "xs:all -> xs:group"
                ReportSchemaError("cos-all-limited.2-xs11", new object[] { wrongCompsName }, contextElement);
            }
        }

        // expandGroupParticleForCompositorAll
        /// <summary>
        /// Traverse the Sequence declaration
        ///
        /// <sequence
        ///   id = ID
        ///   maxOccurs = string
        ///   minOccurs = nonNegativeInteger>
        ///   Content: (annotation? , (element | group | choice | sequence | any)*)
        /// </sequence>
        /// </summary>
        /// <param name="seqDecl"></param>
        /// <param name="schemaDoc"></param>
        /// <param name="grammar"></param>
        /// <returns></returns>
        internal virtual XSParticleDecl TraverseSequence(Element seqDecl, XSDocumentInfo schemaDoc, SchemaGrammar grammar, int allContextFlags, XSObject parent)
        {

            return TraverseSeqChoice(seqDecl, schemaDoc, grammar, allContextFlags, false, parent);
        }

        /// <summary>
        /// Traverse the Choice declaration
        ///
        /// <choice
        ///   id = ID
        ///   maxOccurs = string
        ///   minOccurs = nonNegativeInteger>
        ///   Content: (annotation? , (element | group | choice | sequence | any)*)
        /// </choice>
        /// </summary>
        /// <param name="choiceDecl"></param>
        /// <param name="schemaDoc"></param>
        /// <param name="grammar"></param>
        /// <returns></returns>
        internal virtual XSParticleDecl TraverseChoice(Element choiceDecl, XSDocumentInfo schemaDoc, SchemaGrammar grammar, int allContextFlags, XSObject parent)
        {

            return TraverseSeqChoice(choiceDecl, schemaDoc, grammar, allContextFlags, true, parent);
        }

        /// <summary>Common traversal for <choice> and <sequence></summary>
        /// <param name="decl"></param>
        /// <param name="schemaDoc"></param>
        /// <param name="grammar"></param>
        /// <param name="choice">If traversing <choice> this parameter is true.</param>
        /// <returns></returns>
        private XSParticleDecl TraverseSeqChoice(Element decl, XSDocumentInfo schemaDoc, SchemaGrammar grammar, int allContextFlags, bool choice, XSObject parent)
        {

            //
            //  Traverse nested model groups with an explicit stack rather than
            //  by recursing, so that deeply nested sequences and choices cannot
            //  exhaust the Java stack.
            //
            List<ParticleFrame> frames = new List<ParticleFrame>();
            frames.Add(new ParticleFrame(this, decl, schemaDoc, grammar, allContextFlags,
                    choice, parent));

            while (true) {
                int last = frames.Count - 1;
                ParticleFrame frame = frames[last];
                Element child = frame.fNextChild;

                if (child != null) {
                    frame.fNextChild = DOMUtil.GetNextSiblingElement(child);

                    string childName = DOMUtil.GetLocalName(child);
                    XSParticleDecl particle = null;
                    if (childName.Equals(SchemaSymbols.ELT_ELEMENT, StringComparison.Ordinal)) {
                        particle = fSchemaHandler.fElementTraverser.TraverseLocal(child,
                                frame.fSchemaDoc, frame.fGrammar, NOT_ALL_CONTEXT, frame.fParent);
                    }
                    else if (childName.Equals(SchemaSymbols.ELT_GROUP, StringComparison.Ordinal)) {
                        particle = fSchemaHandler.fGroupTraverser.TraverseLocal(child,
                                frame.fSchemaDoc, frame.fGrammar);

                        // A content type of all can only appear
                        // as the content type of a complex type definition.
                        if (HasAllContent(particle)) {
                            // don't insert the "all" particle, otherwise we won't be
                            // able to create DFA from this content model
                            particle = null;
                            ReportSchemaError("cos-all-limited.1.2", null, child);
                        }
                    }
                    else if (childName.Equals(SchemaSymbols.ELT_CHOICE, StringComparison.Ordinal)) {
                        frames.Add(new ParticleFrame(this, child, frame.fSchemaDoc,
                                frame.fGrammar, NOT_ALL_CONTEXT, true, frame.fParent));
                        continue;
                    }
                    else if (childName.Equals(SchemaSymbols.ELT_SEQUENCE, StringComparison.Ordinal)) {
                        frames.Add(new ParticleFrame(this, child, frame.fSchemaDoc,
                                frame.fGrammar, NOT_ALL_CONTEXT, false, frame.fParent));
                        continue;
                    }
                    else if (childName.Equals(SchemaSymbols.ELT_ANY, StringComparison.Ordinal)) {
                        particle = fSchemaHandler.fWildCardTraverser.TraverseAny(child,
                                frame.fSchemaDoc, frame.fGrammar);
                    }
                    else {
                        object [] args;
                        string expected = "(annotation?, (element | group | choice | sequence | any)*)";
                        if (frame.fChoice) {
                            args = new object[]{"choice", expected, childName};
                        }
                        else {
                            args = new object[]{"sequence", expected, childName};
                        }
                        ReportSchemaError("s4s-elt-must-match.1", args, child);
                    }

                    if (particle != null) {
                        fPArray.AddParticle(particle);
                    }
                }
                else {
                    XSParticleDecl particle = frame.Finish();
                    frames.RemoveAt(last);
                    if (last == 0) {
                        return particle;
                    }
                    if (particle != null) {
                        fPArray.AddParticle(particle);
                    }
                }
            }
        }

        /// <summary>Holds the in-progress traversal state for one model group.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        private sealed class ParticleFrame
        {
            private readonly XSDAbstractParticleTraverser outer;

            internal readonly Element fDecl;

            internal readonly XSDocumentInfo fSchemaDoc;

            internal readonly SchemaGrammar fGrammar;

            internal readonly int fAllContextFlags;

            internal readonly bool fChoice;

            internal readonly XSObject fParent;

            internal readonly object[] fAttrValues;

            internal readonly XSAnnotationImpl fAnnotation;

            internal Element fNextChild;

            internal ParticleFrame(XSDAbstractParticleTraverser outer, Element decl, XSDocumentInfo schemaDoc, SchemaGrammar grammar, int allContextFlags, bool choice, XSObject parent)
            {
                this.outer = outer;
                fDecl = decl;
                fSchemaDoc = schemaDoc;
                fGrammar = grammar;
                fAllContextFlags = allContextFlags;
                fChoice = choice;
                fParent = parent;
                fAttrValues = outer.fAttrChecker.CheckAttributes(decl, false, schemaDoc);

                Element child = DOMUtil.GetFirstChildElement(decl);
                XSAnnotationImpl annotation = null;
                if (child != null && DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                    annotation = outer.TraverseAnnotationDecl(child, fAttrValues, false, schemaDoc);
                    child = DOMUtil.GetNextSiblingElement(child);
                }
                else {
                    string text = DOMUtil.GetSyntheticAnnotation(decl);
                    if (text != null) {
                        annotation = outer.TraverseSyntheticAnnotation(decl, text, fAttrValues, false, schemaDoc);
                    }
                }
                fAnnotation = annotation;
                fNextChild = child;
                outer.fPArray.PushContext();
            }

            internal XSParticleDecl Finish()
            {
                XInt minAtt = (XInt)fAttrValues[XSAttributeChecker.ATTIDX_MINOCCURS];
                XInt maxAtt = (XInt)fAttrValues[XSAttributeChecker.ATTIDX_MAXOCCURS];
                long? defaultVals = (long?)fAttrValues[XSAttributeChecker.ATTIDX_FROMDEFAULT];

                XSModelGroupImpl group = new XSModelGroupImpl();
                group.fCompositor = fChoice ? XSModelGroupImpl.MODELGROUP_CHOICE : XSModelGroupImpl.MODELGROUP_SEQUENCE;
                group.fParticleCount = outer.fPArray.ParticleCount;
                group.fParticles = outer.fPArray.PopContext();
                XSObjectList annotations;
                if (fAnnotation != null) {
                    annotations = new XSObjectListImpl();
                    ((XSObjectListImpl)annotations).AddXSObject(fAnnotation);
                } else {
                    annotations = XSObjectListImpl.EMPTY_LIST;
                }
                group.fAnnotations = annotations;
                XSParticleDecl particle = new XSParticleDecl();
                particle.fType = XSParticleDecl.PARTICLE_MODELGROUP;
                particle.fMinOccurs = minAtt.IntValue();
                particle.fMaxOccurs = maxAtt.IntValue();
                particle.fValue = group;
                particle.fAnnotations = annotations;

                particle = outer.CheckOccurrences(particle,
                        fChoice ? SchemaSymbols.ELT_CHOICE : SchemaSymbols.ELT_SEQUENCE,
                                (Element)fDecl.ParentNode,
                                fAllContextFlags,
                                defaultVals.Value);
                outer.fAttrChecker.ReturnAttrArray(fAttrValues, fSchemaDoc);

                return particle;
            }
        }

        // Determines whether a content spec tree represents an "all" content model
        protected internal virtual bool HasAllContent(XSParticleDecl particle)
        {
            // If the content is not empty, is the top node ALL?
            if (particle != null && particle.fType == XSParticleDecl.PARTICLE_MODELGROUP) {
                return ((XSModelGroupImpl)particle.fValue).fCompositor == XSModelGroupImpl.MODELGROUP_ALL;
            }

            return false;
        }

        // the inner class: used to store particles for model groups
        // to avoid creating a new Vector in each model group, or when traversing
        // each model group, we use this one big array to store all particles
        // for model groups. when the traversal finishes, this class returns an
        // XSParticleDecl[] containing all particles for the current model group.
        // it's possible that we need to traverse another model group while
        // traversing one (one inside another one; referring to a global group,
        // etc.), so we have push/pos context methods to save the same of the
        // current traversal before starting the traversal of another model group.
        internal class ParticleArray
        {
            // big array to contain all particles
            internal XSParticleDecl[] fParticles = new XSParticleDecl[10];

            // the ending position of particles in the array for each context
            // index 0 is reserved, with value 0. index 1 is used for the fist
            // context. so that the number of particles for context 'i' can be
            // computed simply by fPos[i] - fPos[i-1].
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            internal int[] fPos;

            // number of contexts
            internal int fContextCount = 0;

            internal ParticleArray()
            {
                fPos = new int[5];
            }

            // start a new context (start traversing a new model group)
            internal virtual void PushContext()
            {
                fContextCount++;
                // resize position array if necessary
                if (fContextCount == fPos.Length) {
                    int newSize = fContextCount * 2;
                    int[] newArray = new int[newSize];
                    Array.Copy(fPos, 0, newArray, 0, fContextCount);
                    fPos = newArray;
                }
                // the initial ending position of the current context is the
                // ending position of the previsous context. which means there is
                // no particle for the current context yet.
                fPos[fContextCount] = fPos[fContextCount-1];
            }

            // get the number of particles of this context (model group)
            internal virtual int ParticleCount
            {
                get
                {
                    return fPos[fContextCount] - fPos[fContextCount-1];
                }
            }

            // add a particle to the current context
            internal virtual void AddParticle(XSParticleDecl particle)
            {
                // resize the particle array if necessary
                if (fPos[fContextCount] == fParticles.Length) {
                    int newSize = fPos[fContextCount] * 2;
                    XSParticleDecl[] newArray = new XSParticleDecl[newSize];
                    Array.Copy(fParticles, 0, newArray, 0, fPos[fContextCount]);
                    fParticles = newArray;
                }
                fParticles[fPos[fContextCount]++] = particle;
            }

            // end the current context, and return an array of particles
            internal virtual XSParticleDecl[] PopContext()
            {
                int count = fPos[fContextCount] - fPos[fContextCount-1];
                XSParticleDecl[] array = null;
                if (count != 0) {
                    array = new XSParticleDecl[count];
                    Array.Copy(fParticles, fPos[fContextCount-1], array, 0, count);
                    // clear the particle array, to release memory
                    for (int i = fPos[fContextCount-1]; i < fPos[fContextCount]; i++)
                        fParticles[i] = null;
                }
                fContextCount--;
                return array;
            }
        }

        // the big particle array to hold all particles in model groups
        internal ParticleArray fPArray = new ParticleArray();
    }
}
