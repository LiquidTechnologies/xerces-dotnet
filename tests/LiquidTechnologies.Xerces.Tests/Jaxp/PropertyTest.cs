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
// (jaxp/PropertyTest.java, commit d1046958).

using System;
using LiquidTechnologies.Apis.Javax.Xml.Parsers;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.Xml.Sax.Helpers;

namespace LiquidTechnologies.Xerces.Tests.Jaxp
{
    /// <summary>Tests JAXP 1.2 properties</summary>
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class PropertyTest
    {
        private string savedConfiguration;

        [SetUp]
        public void UseConfiguration()
        {
            savedConfiguration = DefaultParserConfiguration.Use(DefaultParserConfiguration.Xml11); // PORT: the parsers name XIncludeAwareParserConfiguration (Phase 8)
        }

        [TearDown]
        public void RestoreConfiguration()
        {
            DefaultParserConfiguration.Restore(savedConfiguration);
        }

        [Test]
        public void TestSchemaProperties()
        {
            SAXParser parser = NewSchemaParser();
            parser.SetProperty(
                "http://java.sun.com/xml/jaxp/properties/schemaSource",
                new string[] { "personal.xsd", "ipo.xsd" });
            parser.Parse("tests/jaxp/data/personal-schema.xml", new DefaultHandler());
        }

        [Test]

        public void TestSchemasWithSameTargetNamespace()
        {
            SAXParser parser = NewSchemaParser();
            parser.SetProperty(
                "http://java.sun.com/xml/jaxp/properties/schemaSource",
                new string[] { "address.xsd", "ipo.xsd" });
            try {
                parser.Parse("tests/jaxp/data/personal-schema.xml", new DefaultHandler());
                Assert.Fail("Should have thrown IllegalArgumentException for address.xsd, ipo.xsd");
            } catch (ArgumentException) {
                // expected
            }
        }

        [Test]

        public void TestSchemasWithoutTargetNamespace()
        {
            SAXParser parser = NewSchemaParser();
            parser.SetProperty(
                "http://java.sun.com/xml/jaxp/properties/schemaSource",
                new string[] { "personal.xsd", "ipo.xsd", "a.xsd" });
            try {
                parser.Parse("tests/jaxp/data/personal-schema.xml", new DefaultHandler());
                Assert.Fail("Should have thrown IllegalArgumentException for personal.xsd, ipo.xsd, a.xsd");
            } catch (ArgumentException) {
                // expected
            }
        }

        private SAXParser NewSchemaParser()
        {
            SAXParserFactory spf = SAXParserFactory.NewInstance();
            spf.IsValidating = true;
            spf.IsNamespaceAware = true;
            SAXParser parser = spf.NewSAXParser();
            parser.SetProperty(
                "http://java.sun.com/xml/jaxp/properties/schemaLanguage",
                "http://www.w3.org/2001/XMLSchema");
            return parser;
        }
    }
}
