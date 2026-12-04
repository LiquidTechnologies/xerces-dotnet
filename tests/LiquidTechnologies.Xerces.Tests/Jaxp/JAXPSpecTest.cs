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
// (jaxp/JAXPSpecTest.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Apis.Javax.Xml.Parsers;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Apis.Org.Xml.Sax.Helpers;

namespace LiquidTechnologies.Xerces.Tests.Jaxp
{
    /// <summary>
    /// This testcase tests for following scenarios as per JAXP 1.2 specification.
    ///
    /// 1.Parser(SAX and DOM) should ignore SchemaLanguage property when validation
    ///  feature is set to false.
    /// 2.SAXParser should throw SAXNotSupportedException when SchemaSource property is
    ///  set without setting SchemaLanguage property.
    /// 3.DOMParser should throw IllegalArgumentException when SchemaSource property is
    ///  set without setting SchemaLanguage property.
    /// 4.Parser(SAX and DOM) should ignore SchemaSource property when validation
    ///  feature is set to false.
    /// </summary>
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class JAXPSpecTest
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

        /// <summary>
        /// Schema Language property should be ignored if
        /// validation feature is set to false
        /// </summary>
        /// <exception cref="Exception"></exception>
        [Test]
        public void TestSchemaLanguageSAX()
        {
            SAXParserFactory spf = SAXParserFactory.NewInstance();
            spf.IsValidating = false;
            SAXParser saxParser = spf.NewSAXParser();
            saxParser.SetProperty(
            "http://java.sun.com/xml/jaxp/properties/schemaLanguage",
            "http://www.w3.org/2001/XMLSchema");
            saxParser.Parse("tests/jaxp/data/personal-schema.xml", new DefaultHandler());
        }

        /// <summary>
        /// SAXParser should throw SAXNotSupportedException when SchemaSource property is
        /// set without setting SchemaLanguage property
        /// </summary>
        /// <exception cref="Exception"></exception>
        [Test]
        public void TestSchemaSourceSAX()
        {
            try {
                SAXParserFactory spf = SAXParserFactory.NewInstance();
                spf.IsValidating = true;
                SAXParser saxParser = spf.NewSAXParser();
                saxParser.SetProperty(
                "http://java.sun.com/xml/jaxp/properties/schemaSource",
                "tests/jaxp/data/personal-schema.xsd");
                saxParser.Parse("tests/jaxp/data/personal-schema.xml", new DefaultHandler());
                Assert.Fail("Should have thrown SAXNotSupportedException");
            } catch (SAXNotSupportedException) {
                // expected
            }
        }

        /// <summary>
        /// Schema Source property should be ignored if
        /// validation feature is set to false
        /// </summary>
        /// <exception cref="Exception"></exception>
        [Test]
        public void TestSchemaSourceSAXNotValidating()
        {
            SAXParserFactory spf = SAXParserFactory.NewInstance();
            spf.IsValidating = false;
            SAXParser saxParser = spf.NewSAXParser();
            saxParser.SetProperty(
            "http://java.sun.com/xml/jaxp/properties/schemaLanguage",
            "http://www.w3.org/2001/XMLSchema");
            saxParser.SetProperty(
            "http://java.sun.com/xml/jaxp/properties/schemaSource",
            "tests/jaxp/data/personal-schema.xsd");
            saxParser.Parse("tests/jaxp/data/personal-schema.xml", new DefaultHandler());
        }

        /// <summary>
        /// Schema Source property should be ignored if
        /// validation feature is set to false
        /// </summary>
        /// <exception cref="Exception"></exception>
        [Test]
        public void TestSchemaSourceDOMNotValidating()
        {
            DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
            dbf.IsValidating = false;
            dbf.SetAttribute(
            "http://java.sun.com/xml/jaxp/properties/schemaLanguage",
            "http://www.w3.org/2001/XMLSchema");
            dbf.SetAttribute(
            "http://java.sun.com/xml/jaxp/properties/schemaSource",
            "tests/jaxp/data/personal-schema.xsd");
            DocumentBuilder docBuilder = dbf.NewDocumentBuilder();
            docBuilder.SetErrorHandler(new DefaultHandler());
            Document document = docBuilder.Parse(
            new FileInfo("tests/jaxp/data/personal-schema.xml"));
        }

        /// <summary>
        /// Schema Language property should be ignored if
        /// validation feature is set to false
        /// </summary>
        /// <exception cref="Exception"></exception>
        [Test]
        public void TestSchemaLanguageDOM()
        {
            DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
            dbf.IsValidating = false;
            dbf.SetAttribute(
            "http://java.sun.com/xml/jaxp/properties/schemaLanguage",
            "http://www.w3.org/2001/XMLSchema");
            DocumentBuilder docBuilder = dbf.NewDocumentBuilder();
            docBuilder.SetErrorHandler(new DefaultHandler());
            Document document = docBuilder.Parse(
            new FileInfo("tests/jaxp/data/personal-schema.xml"));
        }

        /// <summary>
        /// DOMParser should throw IllegalArgumentException when SchemaSource property is
        /// set without setting SchemaLanguage property.
        /// </summary>
        /// <exception cref="Exception"></exception>
        [Test]
        public void TestSchemaSourceDOM()
        {
            try {
                DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
                dbf.IsValidating = true;
                dbf.SetAttribute(
                "http://java.sun.com/xml/jaxp/properties/schemaSource",
                "tests/jaxp/data/personal-schema.xsd");
                DocumentBuilder docBuilder = dbf.NewDocumentBuilder();
                docBuilder.SetErrorHandler(new DefaultHandler());
                Document document = docBuilder.Parse(
                "tests/jaxp/data/personal-schema.xml");
                Assert.Fail("Should have thrown IllegalArgumentException");
            } catch (ArgumentException) {
                // expected
            }
        }
    }
}
