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
// (org/apache/xerces/impl/xs/models/CMBuilder.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dtd.Models;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Models
{
    /// <summary>This class constructs content models for a given grammar.</summary>
    public class CMBuilder
    {
        // REVISIT: should update the decl pool to cache XSCM objects too
        private XSDeclarationPool fDeclPool = null;

        // It never changes, so a static member is good enough
        private static readonly XSEmptyCM fEmptyCM = new XSEmptyCM();

        // needed for DFA construction
        private int fLeafCount;

        // needed for UPA
        private int fParticleCount;

        //Factory to create Bin, Uni, Leaf nodes
        private readonly CMNodeFactory fNodeFactory;

        // XML Schema 1.1 flag
        private short fSchemaVersion = Constants.SCHEMA_VERSION_1_0;

        public CMBuilder(CMNodeFactory nodeFactory)
        {
            fDeclPool = null;
            fNodeFactory = nodeFactory ;
        }

        public virtual void SetDeclPool(XSDeclarationPool declPool)
        {
            fDeclPool = declPool;
        }

        /// <summary>Set XML Schema 11 flag</summary>
        public virtual void SetSchemaVersion(short version)
        {
            fSchemaVersion = version;
        }

        /// <summary>Get content model for a given type</summary>
        /// <param name="typeDecl">get content model for which complex type</param>
        /// <returns>a content model validator</returns>
        public virtual XSCMValidator GetContentModel(XSComplexTypeDecl typeDecl, bool forUPA)
        {

            // for complex type with empty or simple content,
            // there is no content model validator
            short contentType = typeDecl.ContentType;
            if (contentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE ||
                contentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_EMPTY) {
                return null;
            }

            return GetContentModel((XSParticleDecl)typeDecl.Particle, (XSOpenContentDecl)typeDecl.OpenContent, forUPA);
        }

        /// <summary>Get content model for a given particle</summary>
        /// <param name="particle">get content model for which particle</param>
        /// <returns>a content model validator</returns>
        public virtual XSCMValidator GetContentModel(XSParticleDecl particle)
        {
            return GetContentModel(particle, null, false);
        }

        private XSCMValidator GetContentModel(XSParticleDecl particle, XSOpenContentDecl openContent, bool forUPA)
        {

            // if there is no particle, return the empty content model
            if (particle == null) {
                return fEmptyCM;
            }

            // if the content model contains "all" model group,
            // we create an "all" content model, otherwise a DFA content model
            XSCMValidator cmValidator = null;
            if (particle.fType == XSParticleDecl.PARTICLE_MODELGROUP &&
                ((XSModelGroupImpl)particle.fValue).fCompositor == XSModelGroupImpl.MODELGROUP_ALL) {
                if (fSchemaVersion < Constants.SCHEMA_VERSION_1_1) {
                    cmValidator = CreateAllCM(particle);
                }
                else {
                    cmValidator = CreateAll11CM(particle, openContent);
                }
            }
            else {
                cmValidator = CreateDFACM(particle, forUPA, openContent);
            }

            //now we are throught building content model and have passed sucessfully of the nodecount check
            //if set by the application
            fNodeFactory.ResetNodeCount() ;

            // if the validator returned is null, it means there is nothing in
            // the content model, so we return the empty content model.
            if (cmValidator == null) {
                if (openContent == null) {
                    cmValidator = fEmptyCM;
                }
                else {
                    cmValidator = new XSEmptyCM(openContent);
                }
            }

            return cmValidator;
        }

        internal virtual XSCMValidator CreateAllCM(XSParticleDecl particle)
        {
            if (particle.fMaxOccurs == 0)
                return null;

            // get the model group, and add all children of it to the content model
            XSModelGroupImpl group = (XSModelGroupImpl)particle.fValue;
            // create an all content model. the parameter indicates whether
            // the <all> itself is optional
            XSAllCM allContent = new XSAllCM(particle.fMinOccurs == 0, group.fParticleCount, fSchemaVersion);
            for (int i = 0; i < group.fParticleCount; i++) {
                // add the element decl to the all content model
                allContent.AddElement((XSElementDecl)group.fParticles[i].fValue,
                group.fParticles[i].fMinOccurs == 0);
            }
            return allContent;
        }

        internal virtual XSCMValidator CreateAll11CM(XSParticleDecl particle, XSOpenContentDecl openContent)
        {
            if (particle.fMaxOccurs == 0)
                return null;

            // get the model group, and add all children of it to the content model
            XSModelGroupImpl group = (XSModelGroupImpl)particle.fValue;
            // create an all content model. the parameter indicates whether
            // the <all> itself is optional
            XS11AllCM allContent = new XS11AllCM(particle.fMinOccurs == 0,
                    group.fParticleCount, group.fParticles, openContent);
            return allContent;
        }

        internal virtual XSCMValidator CreateDFACM(XSParticleDecl particle, bool forUPA, XSOpenContentDecl openContent)
        {
            fLeafCount = 0;
            fParticleCount = 0;
            // convert particle tree to CM tree
            CMNode node = UseRepeatingLeafNodes(particle) ? BuildCompactSyntaxTree(particle) : BuildSyntaxTree(particle, forUPA);
            if (node == null)
                return null;
            // build DFA content model from the CM tree
            return new XSDFACM(node, fLeafCount, fSchemaVersion, openContent);
        }

        // 1. convert particle tree to CM tree:
        // 2. expand all occurrence values: a{n, unbounded} -> a, a, ..., a+
        //                                  a{n, m} -> a, a, ..., a?, a?, ...
        // 3. convert model groups (a, b, c, ...) or (a | b | c | ...) to
        //    binary tree: (((a,b),c),...) or (((a|b)|c)|...)
        // 4. make sure each leaf node (XSCMLeaf) has a distinct position
        private CMNode BuildSyntaxTree(XSParticleDecl particle, bool forUPA)
        {
            particle = UnwrapSingleChildGroups(particle);

            int maxOccurs = particle.fMaxOccurs;
            int minOccurs = particle.fMinOccurs;

            bool compactedForUPA = false;
            if (forUPA) {
                // When doing UPA, we reduce the size of the minOccurs/maxOccurs values to make
                // processing the DFA faster.  For UPA the exact values don't matter.
                if (minOccurs > 1) {
                    if (maxOccurs > minOccurs || particle.MaxOccursUnbounded) {
                        minOccurs = 1;
                        compactedForUPA = true;
                    }
                    else { // maxOccurs == minOccurs
                        minOccurs = 2;
                        compactedForUPA = true;
                    }
                }
                if (maxOccurs > 1) {
                    maxOccurs = 2;
                    compactedForUPA = true;
                }
            }

            short type = particle.fType;
            CMNode nodeRet = null;

            if ((type == XSParticleDecl.PARTICLE_WILDCARD) ||
                (type == XSParticleDecl.PARTICLE_ELEMENT)) {
                // (task 1) element and wildcard particles should be converted to
                // leaf nodes
                // REVISIT: Make a clone of the leaf particle, so that if there
                // are two references to the same group, we have two different
                // leaf particles for the same element or wildcard decl.
                // This is useful for checking UPA.
                nodeRet = fNodeFactory.GetCMLeafNode(particle.fType, particle.fValue, fParticleCount++, fLeafCount++);
                // (task 2) expand occurrence values
                nodeRet = ExpandContentModel(nodeRet, minOccurs, maxOccurs);
                if (nodeRet != null) {
                    nodeRet.SetIsCompactUPAModel(compactedForUPA);
                }
            }
            else if (type == XSParticleDecl.PARTICLE_MODELGROUP) {
                // (task 1,3) convert model groups to binary trees
                XSModelGroupImpl group = (XSModelGroupImpl)particle.fValue;
                CMNode temp = null;
                // when the model group is a choice of more than one particles, but
                // only one of the particle is not empty, (for example
                // <choice>
                //   <sequence/>
                //   <element name="e"/>
                // </choice>
                // ) we can't not return that one particle ("e"). instead, we should
                // treat such particle as optional ("e?").
                // the following int variable keeps track of the number of non-empty children
                int count = 0;
                for (int i = 0; i < group.fParticleCount; i++) {
                    // first convert each child to a CM tree
                    temp = BuildSyntaxTree(group.fParticles[i], forUPA);
                    // then combine them using binary operation
                    if (temp != null) {
                        compactedForUPA |= temp.IsCompactedForUPA;
                        ++count;
                        if (nodeRet == null) {
                            nodeRet = temp;
                        }
                        else {
                            nodeRet = fNodeFactory.GetCMBinOpNode(group.fCompositor, nodeRet, temp);
                        }
                    }
                }
                // (task 2) expand occurrence values
                if (nodeRet != null) {
                    // when the group is "choice" and the group has one or more empty children,
                    // we need to create a zero-or-one (optional) node for the non-empty particles.
                    if (group.fCompositor == XSModelGroupImpl.MODELGROUP_CHOICE && count < group.fParticleCount) {
                        nodeRet = fNodeFactory.GetCMUniOpNode(XSParticleDecl.PARTICLE_ZERO_OR_ONE, nodeRet);
                    }
                    nodeRet = ExpandContentModel(nodeRet, minOccurs, maxOccurs);
                    nodeRet.SetIsCompactUPAModel(compactedForUPA);
                }
            }

            return nodeRet;
        }

        // 2. expand all occurrence values: a{n, unbounded} -> a, a, ..., a+
        //                                  a{n, m} -> a, a, ..., a?, a?, ...
        // 4. make sure each leaf node (XSCMLeaf) has a distinct position
        private CMNode ExpandContentModel(CMNode node, int minOccurs, int maxOccurs)
        {

            CMNode nodeRet = null;

            if (minOccurs==1 && maxOccurs==1) {
                nodeRet = node;
            }
            else if (minOccurs==0 && maxOccurs==1) {
                //zero or one
                nodeRet = fNodeFactory.GetCMUniOpNode(XSParticleDecl.PARTICLE_ZERO_OR_ONE, node);
            }
            else if (minOccurs == 0 && maxOccurs==SchemaSymbols.OCCURRENCE_UNBOUNDED) {
                //zero or more
                nodeRet = fNodeFactory.GetCMUniOpNode(XSParticleDecl.PARTICLE_ZERO_OR_MORE, node);
            }
            else if (minOccurs == 1 && maxOccurs==SchemaSymbols.OCCURRENCE_UNBOUNDED) {
                //one or more
                nodeRet = fNodeFactory.GetCMUniOpNode(XSParticleDecl.PARTICLE_ONE_OR_MORE, node);
            }
            else if (maxOccurs == SchemaSymbols.OCCURRENCE_UNBOUNDED) {
                // => a,a,..,a+
                // create a+ node first, then put minOccurs-1 a's in front of it
                // for the first time "node" is used, we don't need to make a copy
                // and for other references to node, we make copies
                nodeRet = fNodeFactory.GetCMUniOpNode(XSParticleDecl.PARTICLE_ONE_OR_MORE, node);
                // (task 4) we need to call copyNode here, so that we append
                // an entire new copy of the node (a subtree). this is to ensure
                // all leaf nodes have distinct position
                // we know that minOccurs > 1
                nodeRet = fNodeFactory.GetCMBinOpNode(XSModelGroupImpl.MODELGROUP_SEQUENCE,
                                                      MultiNodes(node, minOccurs-1, true), nodeRet);
            }
            else {
                // {n,m} => a,a,a,...(a),(a),...
                // first n a's, then m-n a?'s.
                // copyNode is called, for the same reason as above
                if (minOccurs > 0) {
                    nodeRet = MultiNodes(node, minOccurs, false);
                }
                if (maxOccurs > minOccurs) {
                    node = fNodeFactory.GetCMUniOpNode(XSParticleDecl.PARTICLE_ZERO_OR_ONE, node);
                    if (nodeRet == null) {
                        nodeRet = MultiNodes(node, maxOccurs-minOccurs, false);
                    }
                    else {
                        nodeRet = fNodeFactory.GetCMBinOpNode(XSModelGroupImpl.MODELGROUP_SEQUENCE,
                                                              nodeRet, MultiNodes(node, maxOccurs-minOccurs, true));
                    }
                }
            }

            return nodeRet;
        }

        private CMNode MultiNodes(CMNode node, int num, bool copyFirst)
        {
            if (num == 0) {
                return null;
            }
            if (num == 1) {
                return copyFirst ? CopyNode(node) : node;
            }
            int num1 = num/2;
            return fNodeFactory.GetCMBinOpNode(XSModelGroupImpl.MODELGROUP_SEQUENCE,
                                               MultiNodes(node, num1, copyFirst),
                                               MultiNodes(node, num-num1, true));
        }

        // 4. make sure each leaf node (XSCMLeaf) has a distinct position
        private CMNode CopyNode(CMNode node)
        {
            int type = node.Type();
            // for choice or sequence, copy the two subtrees, and combine them
            if (type == XSModelGroupImpl.MODELGROUP_CHOICE ||
                type == XSModelGroupImpl.MODELGROUP_SEQUENCE) {
                XSCMBinOp bin = (XSCMBinOp)node;
                node = fNodeFactory.GetCMBinOpNode(type, CopyNode(bin.Left),
                                     CopyNode(bin.Right));
            }
            // for ?+*, copy the subtree, and put it in a new ?+* node
            else if (type == XSParticleDecl.PARTICLE_ZERO_OR_MORE ||
                     type == XSParticleDecl.PARTICLE_ONE_OR_MORE ||
                     type == XSParticleDecl.PARTICLE_ZERO_OR_ONE) {
                XSCMUniOp uni = (XSCMUniOp)node;
                node = fNodeFactory.GetCMUniOpNode(type, CopyNode(uni.Child));
            }
            // for element/wildcard (leaf), make a new leaf node,
            // with a distinct position
            else if (type == XSParticleDecl.PARTICLE_ELEMENT ||
                     type == XSParticleDecl.PARTICLE_WILDCARD) {
                XSCMLeaf leaf = (XSCMLeaf)node;
                node = fNodeFactory.GetCMLeafNode(leaf.Type(), leaf.Leaf, leaf.ParticleId, fLeafCount++);
            }

            return node;
        }

        // A special version of buildSyntaxTree() which builds a compact syntax tree
        // containing compound leaf nodes which carry occurence information. This method
        // for building the syntax tree is chosen over buildSyntaxTree() when
        // useRepeatingLeafNodes() returns true.
        private CMNode BuildCompactSyntaxTree(XSParticleDecl particle)
        {
            particle = UnwrapSingleChildGroups(particle);
            int maxOccurs = particle.fMaxOccurs;
            int minOccurs = particle.fMinOccurs;
            short type = particle.fType;
            CMNode nodeRet = null;

            if ((type == XSParticleDecl.PARTICLE_WILDCARD) ||
                (type == XSParticleDecl.PARTICLE_ELEMENT)) {
                return BuildCompactSyntaxTree2(particle, minOccurs, maxOccurs);
            }
            else if (type == XSParticleDecl.PARTICLE_MODELGROUP) {
                XSModelGroupImpl group = (XSModelGroupImpl)particle.fValue;
                if (group.fParticleCount == 1 && (minOccurs != 1 || maxOccurs != 1)) {
                    return BuildCompactSyntaxTree2(group.fParticles[0], minOccurs, maxOccurs);
                }
                else {
                    CMNode temp = null;

                    // when the model group is a choice of more than one particles, but
                    // only one of the particle is not empty, (for example
                    // <choice>
                    //   <sequence/>
                    //   <element name="e"/>
                    // </choice>
                    // ) we can't not return that one particle ("e"). instead, we should
                    // treat such particle as optional ("e?").
                    // the following int variable keeps track of the number of non-empty children
                    int count = 0;
                    for (int i = 0; i < group.fParticleCount; i++) {
                        // first convert each child to a CM tree
                        temp = BuildCompactSyntaxTree(group.fParticles[i]);
                        // then combine them using binary operation
                        if (temp != null) {
                            ++count;
                            if (nodeRet == null) {
                                nodeRet = temp;
                            }
                            else {
                                nodeRet = fNodeFactory.GetCMBinOpNode(group.fCompositor, nodeRet, temp);
                            }
                        }
                    }
                    if (nodeRet != null) {
                        // when the group is "choice" and the group has one or more empty children,
                        // we need to create a zero-or-one (optional) node for the non-empty particles.
                        if (group.fCompositor == XSModelGroupImpl.MODELGROUP_CHOICE && count < group.fParticleCount) {
                            nodeRet = fNodeFactory.GetCMUniOpNode(XSParticleDecl.PARTICLE_ZERO_OR_ONE, nodeRet);
                        }
                    }
                }
            }
            return nodeRet;
        }

        private CMNode BuildCompactSyntaxTree2(XSParticleDecl particle, int minOccurs, int maxOccurs)
        {
            // Convert element and wildcard particles to leaf nodes. Wrap repeating particles in a CMUniOpNode.
            CMNode nodeRet = null;
            if (minOccurs == 1 && maxOccurs == 1) {
                nodeRet = fNodeFactory.GetCMLeafNode(particle.fType, particle.fValue, fParticleCount++, fLeafCount++);
            }
            else if (minOccurs == 0 && maxOccurs == 1) {
                // zero or one
                nodeRet = fNodeFactory.GetCMLeafNode(particle.fType, particle.fValue, fParticleCount++, fLeafCount++);
                nodeRet = fNodeFactory.GetCMUniOpNode(XSParticleDecl.PARTICLE_ZERO_OR_ONE, nodeRet);
            }
            else if (minOccurs == 0 && maxOccurs==SchemaSymbols.OCCURRENCE_UNBOUNDED) {
                // zero or more
                nodeRet = fNodeFactory.GetCMLeafNode(particle.fType, particle.fValue, fParticleCount++, fLeafCount++);
                nodeRet = fNodeFactory.GetCMUniOpNode(XSParticleDecl.PARTICLE_ZERO_OR_MORE, nodeRet);
            }
            else if (minOccurs == 1 && maxOccurs==SchemaSymbols.OCCURRENCE_UNBOUNDED) {
                // one or more
                nodeRet = fNodeFactory.GetCMLeafNode(particle.fType, particle.fValue, fParticleCount++, fLeafCount++);
                nodeRet = fNodeFactory.GetCMUniOpNode(XSParticleDecl.PARTICLE_ONE_OR_MORE, nodeRet);
            }
            else {
                // {n,m}: Instead of expanding this out, create a compound leaf node which carries the
                // occurence information and wrap it in the appropriate CMUniOpNode.
                nodeRet = fNodeFactory.GetCMRepeatingLeafNode(particle.fType, particle.fValue, minOccurs, maxOccurs, fParticleCount++, fLeafCount++);
                if (minOccurs == 0) {
                    nodeRet = fNodeFactory.GetCMUniOpNode(XSParticleDecl.PARTICLE_ZERO_OR_MORE, nodeRet);
                }
                else {
                    nodeRet = fNodeFactory.GetCMUniOpNode(XSParticleDecl.PARTICLE_ONE_OR_MORE, nodeRet);
                }
            }
            return nodeRet;
        }

        /// <summary>
        /// A sequence or choice of one particle has the same content model as its
        /// child when the group occurs exactly once. Skip chains of these groups
        /// without using the call stack.
        /// </summary>
        private XSParticleDecl UnwrapSingleChildGroups(XSParticleDecl particle)
        {
            while (particle.fType == XSParticleDecl.PARTICLE_MODELGROUP &&
                    particle.fMinOccurs == 1 && particle.fMaxOccurs == 1) {
                XSModelGroupImpl group = (XSModelGroupImpl) particle.fValue;
                if (group.fParticleCount != 1 ||
                        (group.fCompositor != XSModelGroupImpl.MODELGROUP_SEQUENCE &&
                         group.fCompositor != XSModelGroupImpl.MODELGROUP_CHOICE)) {
                    break;
                }
                particle = group.fParticles[0];
            }
            return particle;
        }

        // This method checks if this particle can be transformed into a compact syntax
        // tree containing compound leaf nodes which carry occurence information. Currently
        // it returns true if each model group has minOccurs/maxOccurs == 1 or
        // contains only one element/wildcard particle with minOccurs/maxOccurs == 1.
        private bool UseRepeatingLeafNodes(XSParticleDecl particle)
        {
            particle = UnwrapSingleChildGroups(particle);
            int maxOccurs = particle.fMaxOccurs;
            int minOccurs = particle.fMinOccurs;
            short type = particle.fType;

            if (type == XSParticleDecl.PARTICLE_MODELGROUP) {
                XSModelGroupImpl group = (XSModelGroupImpl) particle.fValue;
                if (minOccurs != 1 || maxOccurs != 1) {
                    if (group.fParticleCount == 1) {
                        XSParticleDecl particle2 = (XSParticleDecl) group.fParticles[0];
                        short type2 = particle2.fType;
                        return ((type2 == XSParticleDecl.PARTICLE_ELEMENT ||
                                type2 == XSParticleDecl.PARTICLE_WILDCARD) &&
                                particle2.fMinOccurs == 1 &&
                                particle2.fMaxOccurs == 1);
                    }
                    return (group.fParticleCount == 0);
                }
                for (int i = 0; i < group.fParticleCount; ++i) {
                    if (!UseRepeatingLeafNodes(group.fParticles[i])) {
                        return false;
                    }
                }
            }
            return true;
        }

        // Called by XS11CMRestriction to make sure we don't use too much memory
        // when we have to represent an "all" model group as a DFA. The parameter
        // "occurs" is the number of distinct states in that DFA.
        internal virtual void TestOccurrences(int occurs)
        {
            fNodeFactory.TestOccurrences(occurs);
        }
    }
}
