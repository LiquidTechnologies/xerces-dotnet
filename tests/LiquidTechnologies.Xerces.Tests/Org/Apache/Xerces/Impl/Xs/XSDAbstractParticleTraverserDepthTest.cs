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
// (org/apache/xerces/impl/xs/XSDAbstractParticleTraverserDepthTest.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Impl.Xs.Models;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Impl.Xs
{
    using Schema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

    /// <summary>Tests that deeply nested schema particles do not exhaust the stack.</summary>
    [TestFixture]
    public class XSDAbstractParticleTraverserDepthTest
    {
        private const int DEPTH = 5000;

        [Test]
        public void TestDeeplyNestedSequencesDoNotOverflowStack()
        {
            ClassicAssert.IsNotNull(NewSchema(NestedModelGroupSchema("sequence", DEPTH)));
        }

        [Test]
        public void TestDeeplyNestedChoicesDoNotOverflowStack()
        {
            ClassicAssert.IsNotNull(NewSchema(NestedModelGroupSchema("choice", DEPTH)));
        }

        [Test]
        public void TestContentModelBuilderSkipsDeepSingleChildGroups()
        {
            XSParticleDecl leaf = new XSParticleDecl();
            leaf.fType = XSParticleDecl.PARTICLE_ELEMENT;
            leaf.fValue = new XSElementDecl();
            XSParticleDecl particle = leaf;
            for (int i = 0; i < 12000; i++) {
                short compositor = i % 2 == 0
                        ? XSModelGroupImpl.MODELGROUP_SEQUENCE : XSModelGroupImpl.MODELGROUP_CHOICE;
                particle = Group(compositor, particle);
            }

            XSComplexTypeDecl type = new XSComplexTypeDecl();
            type.fContentType = XSComplexTypeDefinitionConstants.CONTENTTYPE_ELEMENT;
            type.fParticle = particle;
            CMBuilder builder = new CMBuilder(new CMNodeFactory());
            ClassicAssert.IsNotNull(builder.GetContentModel(type, false));

            // A repeated group with multiple children uses the expanded syntax tree.
            XSParticleDecl repeated = Group(XSModelGroupImpl.MODELGROUP_SEQUENCE, particle, leaf);
            repeated.fMaxOccurs = 2;
            type.fParticle = repeated;
            ClassicAssert.IsNotNull(builder.GetContentModel(type, false));
        }

        private static XSParticleDecl Group(short compositor, params XSParticleDecl[] children)
        {
            XSModelGroupImpl model = new XSModelGroupImpl();
            model.fCompositor = compositor;
            model.fParticles = children;
            model.fParticleCount = children.Length;
            XSParticleDecl particle = new XSParticleDecl();
            particle.fType = XSParticleDecl.PARTICLE_MODELGROUP;
            particle.fValue = model;
            return particle;
        }

        private static Schema NewSchema(string xsd)
        {
            SchemaFactory factory = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
            return factory.NewSchema(new StreamSource(new StringReader(xsd)));
        }

        private static string NestedModelGroupSchema(string modelGroup, int depth)
        {
            StringBuilder schema = new StringBuilder();
            schema.Append("<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>");
            schema.Append("<xs:element name='root'><xs:complexType>");
            for (int i = 0; i < depth; i++) {
                schema.Append("<xs:").Append(modelGroup).Append('>');
            }
            schema.Append("<xs:element name='leaf' type='xs:string'/>");
            for (int i = 0; i < depth; i++) {
                schema.Append("</xs:").Append(modelGroup).Append('>');
            }
            schema.Append("</xs:complexType></xs:element></xs:schema>");
            return schema.ToString();
        }
    }
}
