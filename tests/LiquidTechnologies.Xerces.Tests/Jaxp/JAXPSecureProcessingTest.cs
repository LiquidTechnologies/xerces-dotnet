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
// (jaxp/JAXPSecureProcessingTest.java, commit d1046958).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using LiquidTechnologies.Apis.Javax.Xml;
using LiquidTechnologies.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Apis.Javax.Xml.Validation;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Tests.Jaxp
{
    /// <summary>Tests for JAXP secure processing features.</summary>
    [TestFixture]
    [NonParallelizable] // PORT: sets system properties and the culture
    [Ignore("Phase 8: selects SecureProcessingConfiguration, which is built on XIncludeAwareParserConfiguration")]
    public class JAXPSecureProcessingTest
    {
        private const string ENTITY_EXPANSION_LIMIT_PROPERTY_NAME = "jdk.xml.entityExpansionLimit";

        private const string MAX_OCCUR_LIMIT_PROPERTY_NAME = "jdk.xml.maxOccur";

        private const string TOTAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME = "jdk.xml.totalEntitySizeLimit";

        private const string MAX_GENERAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME = "jdk.xml.maxGeneralEntitySizeLimit";

        private const string MAX_PARAMETER_ENTITY_SIZE_LIMIT_PROPERTY_NAME = "jdk.xml.maxParameterEntitySizeLimit";

        private const string RESOLVE_EXTERNAL_ENTITIES_PROPERTY_NAME = "jdk.xml.resolveExternalEntities";

        private readonly Dictionary<string, string> originalProperties = new Dictionary<string, string>();

        private CultureInfo originalLocale;

        [SetUp]
        public void SetUp()
        {
            originalLocale = CultureInfo.CurrentCulture;
            SetTestProperty("javax.xml.parsers.SAXParserFactory", "org.apache.xerces.jaxp.SAXParserFactoryImpl");
            SetTestProperty("javax.xml.parsers.DocumentBuilderFactory", "org.apache.xerces.jaxp.DocumentBuilderFactoryImpl");
            SetTestProperty("javax.xml.validation.SchemaFactory:" + XMLConstants.W3C_XML_SCHEMA_NS_URI,
                    "org.apache.xerces.jaxp.validation.XMLSchemaFactory");
            SetTestProperty("org.apache.xerces.xni.parser.XMLParserConfiguration",
                    "org.apache.xerces.parsers.SecureProcessingConfiguration");
            SetTestProperty(ENTITY_EXPANSION_LIMIT_PROPERTY_NAME, "0");
            SetTestProperty(MAX_OCCUR_LIMIT_PROPERTY_NAME, "0");
            SetTestProperty(TOTAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "0");
            SetTestProperty(MAX_GENERAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "0");
            SetTestProperty(MAX_PARAMETER_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "0");
            SetTestProperty(RESOLVE_EXTERNAL_ENTITIES_PROPERTY_NAME, "true");
            // English Locale required for the exception message assertions to match the correct number format
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en"); // PORT: Java's default Locale
        }

        private void SetTestProperty(string name, string value)
        {
            originalProperties[name] = JavaSystem.SetProperty(name, value);
        }

        [TearDown]
        public void TearDown()
        {
            try {
                foreach (KeyValuePair<string, string> property in originalProperties) {
                    if (property.Value == null) {
                        JavaSystem.ClearProperty(property.Key);
                    } else {
                        JavaSystem.SetProperty(property.Key, property.Value);
                    }
                }
                CultureInfo.CurrentCulture = originalLocale;
            } finally {
            }
        }

        [Test]
        public void TestSAXEntityExpansionLimitSG()
        {
            JavaSystem.SetProperty(ENTITY_EXPANSION_LIMIT_PROPERTY_NAME, "10000");
            XMLReader reader = NewSecureXMLReader();
            try {
                reader.Parse(new InputData("gEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"10,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXEntityExpansionLimitSP()
        {
            JavaSystem.SetProperty(ENTITY_EXPANSION_LIMIT_PROPERTY_NAME, "20000");
            XMLReader reader = NewSecureXMLReader();
            try {
                reader.Parse(new InputData("pEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"20,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXEntityExpansionLimitDG()
        {
            JavaSystem.SetProperty(ENTITY_EXPANSION_LIMIT_PROPERTY_NAME, "30000");
            XMLReader reader = NewDefaultXMLReader();
            try {
                reader.Parse(new InputData("gEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"30,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXEntityExpansionLimitDP()
        {
            JavaSystem.SetProperty(ENTITY_EXPANSION_LIMIT_PROPERTY_NAME, "40000");
            XMLReader reader = NewDefaultXMLReader();
            try {
                reader.Parse(new InputData("pEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"40,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMEntityExpansionLimitSG()
        {
            JavaSystem.SetProperty(ENTITY_EXPANSION_LIMIT_PROPERTY_NAME, "50000");
            DocumentBuilder reader = NewSecureDocumentBuilder();
            try {
                reader.Parse(new InputData("gEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"50,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMEntityExpansionLimitSP()
        {
            JavaSystem.SetProperty(ENTITY_EXPANSION_LIMIT_PROPERTY_NAME, "60000");
            DocumentBuilder reader = NewSecureDocumentBuilder();
            try {
                reader.Parse(new InputData("pEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"60,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMEntityExpansionLimitDG()
        {
            JavaSystem.SetProperty(ENTITY_EXPANSION_LIMIT_PROPERTY_NAME, "70000");
            DocumentBuilder reader = NewDefaultDocumentBuilder();
            try {
                reader.Parse(new InputData("gEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"70,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMEntityExpansionLimitDP()
        {
            JavaSystem.SetProperty(ENTITY_EXPANSION_LIMIT_PROPERTY_NAME, "80000");
            DocumentBuilder reader = NewDefaultDocumentBuilder();
            try {
                reader.Parse(new InputData("pEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"80,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXTotalEntitySizeLimitSG()
        {
            JavaSystem.SetProperty(TOTAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "1");
            XMLReader reader = NewSecureXMLReader();
            try {
                reader.Parse(new InputData("gEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"1\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXTotalEntitySizeLimitSP()
        {
            JavaSystem.SetProperty(TOTAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "10000");
            XMLReader reader = NewSecureXMLReader();
            try {
                reader.Parse(new InputData("pEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"10,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXTotalEntitySizeLimitDG()
        {
            JavaSystem.SetProperty(TOTAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "2");
            XMLReader reader = NewDefaultXMLReader();
            try {
                reader.Parse(new InputData("gEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"2\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXTotalEntitySizeLimitDP()
        {
            JavaSystem.SetProperty(TOTAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "20000");
            XMLReader reader = NewDefaultXMLReader();
            try {
                reader.Parse(new InputData("pEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"20,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMTotalEntitySizeLimitSG()
        {
            JavaSystem.SetProperty(TOTAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "3");
            DocumentBuilder reader = NewSecureDocumentBuilder();
            try {
                reader.Parse(new InputData("gEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"3\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMTotalEntitySizeLimitSP()
        {
            JavaSystem.SetProperty(TOTAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "30000");
            DocumentBuilder reader = NewSecureDocumentBuilder();
            try {
                reader.Parse(new InputData("pEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"30,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMTotalEntitySizeLimitDG()
        {
            JavaSystem.SetProperty(TOTAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "4");
            DocumentBuilder reader = NewDefaultDocumentBuilder();
            try {
                reader.Parse(new InputData("gEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"4\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMTotalEntitySizeLimitDP()
        {
            JavaSystem.SetProperty(TOTAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "40000");
            DocumentBuilder reader = NewDefaultDocumentBuilder();
            try {
                reader.Parse(new InputData("pEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"40,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXEntitySizeLimitSG()
        {
            JavaSystem.SetProperty(MAX_GENERAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "1");
            XMLReader reader = NewSecureXMLReader();
            try {
                reader.Parse(new InputData("gEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"1\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXEntitySizeLimitSG11()
        {
            JavaSystem.SetProperty(MAX_GENERAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "1");
            XMLReader reader = NewSecureXMLReader();
            try {
                reader.Parse(new InputData("gEntitySP11.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"1\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXEntitySizeLimitSP()
        {
            JavaSystem.SetProperty(MAX_PARAMETER_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "10000");
            XMLReader reader = NewSecureXMLReader();
            try {
                reader.Parse(new InputData("pEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"10,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXEntitySizeLimitSP11()
        {
            JavaSystem.SetProperty(MAX_PARAMETER_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "10000");
            XMLReader reader = NewSecureXMLReader();
            try {
                reader.Parse(new InputData("pEntitySP11.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"10,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXEntitySizeLimitDG()
        {
            JavaSystem.SetProperty(MAX_GENERAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "2");
            XMLReader reader = NewDefaultXMLReader();
            try {
                reader.Parse(new InputData("gEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"2\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXEntitySizeLimitDG11()
        {
            JavaSystem.SetProperty(MAX_GENERAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "2");
            XMLReader reader = NewDefaultXMLReader();
            try {
                reader.Parse(new InputData("gEntitySP11.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"2\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXEntitySizeLimitDP()
        {
            JavaSystem.SetProperty(MAX_PARAMETER_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "20000");
            XMLReader reader = NewDefaultXMLReader();
            try {
                reader.Parse(new InputData("pEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"20,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXEntitySizeLimitDP11()
        {
            JavaSystem.SetProperty(MAX_PARAMETER_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "20000");
            XMLReader reader = NewDefaultXMLReader();
            try {
                reader.Parse(new InputData("pEntitySP11.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"20,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMEntitySizeLimitSG()
        {
            JavaSystem.SetProperty(MAX_GENERAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "3");
            DocumentBuilder reader = NewSecureDocumentBuilder();
            try {
                reader.Parse(new InputData("gEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"3\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMEntitySizeLimitSG11()
        {
            JavaSystem.SetProperty(MAX_GENERAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "3");
            DocumentBuilder reader = NewSecureDocumentBuilder();
            try {
                reader.Parse(new InputData("gEntitySP11.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"3\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMEntitySizeLimitSP()
        {
            JavaSystem.SetProperty(MAX_PARAMETER_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "30000");
            DocumentBuilder reader = NewSecureDocumentBuilder();
            try {
                reader.Parse(new InputData("pEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"30,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMEntitySizeLimitSP11()
        {
            JavaSystem.SetProperty(MAX_PARAMETER_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "30000");
            DocumentBuilder reader = NewSecureDocumentBuilder();
            try {
                reader.Parse(new InputData("pEntitySP11.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"30,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMEntitySizeLimitDG()
        {
            JavaSystem.SetProperty(MAX_GENERAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "4");
            DocumentBuilder reader = NewDefaultDocumentBuilder();
            try {
                reader.Parse(new InputData("gEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"4\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMEntitySizeLimitDG11()
        {
            JavaSystem.SetProperty(MAX_GENERAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "4");
            DocumentBuilder reader = NewDefaultDocumentBuilder();
            try {
                reader.Parse(new InputData("gEntitySP11.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"4\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMEntitySizeLimitDP()
        {
            JavaSystem.SetProperty(MAX_PARAMETER_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "40000");
            DocumentBuilder reader = NewDefaultDocumentBuilder();
            try {
                reader.Parse(new InputData("pEntitySP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"40,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMEntitySizeLimitDP11()
        {
            JavaSystem.SetProperty(MAX_PARAMETER_ENTITY_SIZE_LIMIT_PROPERTY_NAME, "40000");
            DocumentBuilder reader = NewDefaultDocumentBuilder();
            try {
                reader.Parse(new InputData("pEntitySP11.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("\"40,000\"", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXMaxOccursLimit()
        {
            JavaSystem.SetProperty(MAX_OCCUR_LIMIT_PROPERTY_NAME, "2500");
            XMLReader reader = NewSecureSchemaAwareXMLReader();
            try {
                reader.Parse(new InputData("maxOccursSP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("2,500", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestDOMMaxOccursLimit()
        {
            JavaSystem.SetProperty(MAX_OCCUR_LIMIT_PROPERTY_NAME, "3500");
            DocumentBuilder reader = NewSecureSchemaAwareDocumentBuilder();
            try {
                reader.Parse(new InputData("maxOccursSP.xml"));
                Assert.Fail("Expected SAXParseException");
            }
            catch (SAXParseException se) {
                ClassicAssert.IsTrue(se.Message.IndexOf("3,500", StringComparison.Ordinal) != -1);
            }
        }

        [Test]
        public void TestSAXEnableExternalEntityResolution()
        {
            JavaSystem.SetProperty(RESOLVE_EXTERNAL_ENTITIES_PROPERTY_NAME, "true");
            XMLReader reader = NewSecureXMLReader();
            reader.EntityResolver = new ExpectingEntityResolver("xerces:///x:/this/does/not/exist.xml");
            try {
                reader.Parse(new InputData("badExternalEntity.xml"));
                Assert.Fail("Expected IOException");
            }
            catch (IOException) {}
        }

        [Test]
        public void TestDOMEnableExternalEntityResolution()
        {
            JavaSystem.SetProperty(RESOLVE_EXTERNAL_ENTITIES_PROPERTY_NAME, "true");
            DocumentBuilder reader = NewSecureDocumentBuilder();
            reader.SetEntityResolver(new ExpectingEntityResolver("xerces:///x:/this/does/not/exist.xml"));
            try {
                reader.Parse(new InputData("badExternalEntity.xml"));
                Assert.Fail("Expected IOException");
            }
            catch (IOException) {}
        }

        [Test]
        public void TestSAXDisableExternalEntityResolution()
        {
            JavaSystem.SetProperty(RESOLVE_EXTERNAL_ENTITIES_PROPERTY_NAME, "false");
            XMLReader reader = NewSecureXMLReader();
            reader.EntityResolver = new FailingEntityResolver();
            reader.ContentHandler = new SkippedEntityContentHandler();
            reader.Parse(new InputData("badExternalEntity.xml"));
        }

        [Test]
        public void TestDOMDisableExternalEntityResolution()
        {
            JavaSystem.SetProperty(RESOLVE_EXTERNAL_ENTITIES_PROPERTY_NAME, "false");
            DocumentBuilder reader = NewSecureDocumentBuilder();
            reader.SetEntityResolver(new FailingEntityResolver());
            Document doc = reader.Parse(new InputData("badExternalEntity.xml"));
            Element e = doc.DocumentElement;
            ClassicAssert.AreEqual("root", e.LocalName);
            NodeList nl = e.ChildNodes;
            ClassicAssert.AreEqual(1, nl.Length);
            Node n = nl.Item(0);
            ClassicAssert.AreEqual(NodeConstants.ENTITY_REFERENCE_NODE, n.NodeType);
            ClassicAssert.AreEqual("badEntity", n.NodeName);
            ClassicAssert.AreEqual(0, n.ChildNodes.Length);
        }

        private static XMLReader NewSecureXMLReader()
        {
            SAXParserFactory spf = SAXParserFactory.NewInstance();
            spf.IsNamespaceAware = true;
            spf.SetFeature(XMLConstants.FEATURE_SECURE_PROCESSING, true);
            return spf.NewSAXParser().XMLReader;
        }

        private static XMLReader NewSecureSchemaAwareXMLReader()
        {
            SchemaFactory sf = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
            sf.SetFeature(XMLConstants.FEATURE_SECURE_PROCESSING, true);
            SAXParserFactory spf = SAXParserFactory.NewInstance();
            spf.IsNamespaceAware = true;
            spf.Schema = sf.NewSchema();
            spf.SetFeature(XMLConstants.FEATURE_SECURE_PROCESSING, true);
            return spf.NewSAXParser().XMLReader;
        }

        private static XMLReader NewDefaultXMLReader()
        {
            SAXParserFactory spf = SAXParserFactory.NewInstance();
            spf.IsNamespaceAware = true;
            return spf.NewSAXParser().XMLReader;
        }

        private static DocumentBuilder NewSecureDocumentBuilder()
        {
            DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
            dbf.IsNamespaceAware = true;
            dbf.IsExpandEntityReferences = false;
            dbf.SetFeature(XMLConstants.FEATURE_SECURE_PROCESSING, true);
            return dbf.NewDocumentBuilder();
        }

        private static DocumentBuilder NewSecureSchemaAwareDocumentBuilder()
        {
            SchemaFactory sf = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
            sf.SetFeature(XMLConstants.FEATURE_SECURE_PROCESSING, true);
            DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
            dbf.IsNamespaceAware = true;
            dbf.IsExpandEntityReferences = false;
            dbf.Schema = sf.NewSchema();
            dbf.SetFeature(XMLConstants.FEATURE_SECURE_PROCESSING, true);
            return dbf.NewDocumentBuilder();
        }

        private static DocumentBuilder NewDefaultDocumentBuilder()
        {
            DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
            dbf.IsNamespaceAware = true;
            dbf.IsExpandEntityReferences = false;
            return dbf.NewDocumentBuilder();
        }

        /// <summary>PORT: Java anonymous EntityResolver asserting the system id it is asked for.</summary>
        private sealed class ExpectingEntityResolver : EntityResolver
        {
            private readonly string expected;

            internal ExpectingEntityResolver(string expected)
            {
                this.expected = expected;
            }

            public InputSource ResolveEntity(string publicId, string systemId)
            {
                ClassicAssert.AreEqual(expected, systemId);
                return null;
            }
        }

        /// <summary>PORT: Java anonymous EntityResolver that must not be called.</summary>
        private sealed class FailingEntityResolver : EntityResolver
        {
            public InputSource ResolveEntity(string publicId, string systemId)
            {
                Assert.Fail("resolveEntity call not expected.");
                return null;
            }
        }

        /// <summary>PORT: Java anonymous ContentHandler checking the event order around a skipped entity.</summary>
        private sealed class SkippedEntityContentHandler : ContentHandler
        {
            const int START_DOCUMENT = 0;
            const int START_ELEMENT = 1;
            const int SKIPPED_ENTITY = 2;
            const int END_ELEMENT = 3;
            const int END_DOCUMENT = 4;
            int state = START_DOCUMENT;
            public void StartPrefixMapping(string prefix, string uri) {
                Assert.Fail("startPrefixMapping not expected.");
            }
            public void StartElement(string uri, string localName,
                    string qName, Attributes atts) {
                ClassicAssert.AreEqual(START_ELEMENT, state);
                ClassicAssert.AreEqual("root", localName);
                state = SKIPPED_ENTITY;
            }
            public void StartDocument() {
                ClassicAssert.AreEqual(START_DOCUMENT, state);
                state = START_ELEMENT;
            }
            public void SkippedEntity(string name) {
                ClassicAssert.AreEqual(SKIPPED_ENTITY, state);
                ClassicAssert.AreEqual("badEntity", name);
                state = END_ELEMENT;
            }
            public void SetDocumentLocator(Locator locator) {
                // NO-OP
            }
            public void ProcessingInstruction(string target, string data) {
                Assert.Fail("processingInstruction not expected.");
            }
            public void IgnorableWhitespace(char[] ch, int start, int length) {
                Assert.Fail("ignorableWhitespace not expected.");
            }
            public void EndPrefixMapping(string arg0) {
                Assert.Fail("endPrefixMapping not expected.");
            }
            public void EndElement(string uri, string localName, string qName) {
                ClassicAssert.AreEqual(END_ELEMENT, state);
                ClassicAssert.AreEqual("root", localName);
                state = END_DOCUMENT;
            }
            public void EndDocument() {
                ClassicAssert.AreEqual(END_DOCUMENT, state);
            }
            public void Characters(char[] ch, int start, int length) {
                Assert.Fail("characters not expected.");
            }
        }

    }
}
