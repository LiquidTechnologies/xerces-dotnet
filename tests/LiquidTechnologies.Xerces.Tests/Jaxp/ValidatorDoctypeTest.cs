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
// (jaxp/ValidatorDoctypeTest.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Apis.Javax.Xml.Transform.Sax;
using LiquidTechnologies.Apis.Javax.Xml.Transform.Stax;
using LiquidTechnologies.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Apis.Javax.Xml.Validation;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Parsers;

namespace LiquidTechnologies.Xerces.Tests.Jaxp
{
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class ValidatorDoctypeTest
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

        private static readonly string DISALLOW_DOCTYPE = "http://apache.org/xml/features/disallow-doctype-decl";

        private static readonly string SCHEMA = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>"
            + "<xs:element name='root' type='xs:string'/></xs:schema>";

        private const string DOCUMENT_WITHOUT_DOCTYPE = "<root/>";

        private const string DOCUMENT_WITH_DOCTYPE = "<!DOCTYPE root>" + DOCUMENT_WITHOUT_DOCTYPE;

        private Validator validator;

        [SetUp]

        public void SetUp()
        {
            validator = new XMLSchemaFactory().NewSchema(StreamSource(SCHEMA)).NewValidator();
        }

        [Test]

        public void TestStreamSourceRejectsDoctypeOnFirstValidation()
        {
            validator.SetFeature(DISALLOW_DOCTYPE, true);

            AssertDoctypeRejected(StreamSource(DOCUMENT_WITH_DOCTYPE));
            validator.Validate(StreamSource(DOCUMENT_WITHOUT_DOCTYPE));
        }

        [Test]

        public void TestStreamSourceTracksFeatureChangesAcrossSourceTypes()
        {
            validator.Validate(StreamSource(DOCUMENT_WITH_DOCTYPE));

            validator.SetFeature(DISALLOW_DOCTYPE, true);
            validator.Validate(SaxSource(DOCUMENT_WITHOUT_DOCTYPE));
            AssertDoctypeRejected(StreamSource(DOCUMENT_WITH_DOCTYPE));

            validator.SetFeature(DISALLOW_DOCTYPE, false);
            validator.Validate(SaxSource(DOCUMENT_WITHOUT_DOCTYPE));
            validator.Validate(StreamSource(DOCUMENT_WITH_DOCTYPE));
        }

        [Test]

        public void TestValidatorCreatedSaxReaderRejectsDoctype()
        {
            validator.SetFeature(DISALLOW_DOCTYPE, true);

            AssertDoctypeRejected(SaxSource(DOCUMENT_WITH_DOCTYPE));
            validator.Validate(SaxSource(DOCUMENT_WITHOUT_DOCTYPE));
        }

        [Test]

        public void TestSuppliedSaxReaderRejectsDoctypeAndRestoresSetting()
        {
            validator.SetFeature(DISALLOW_DOCTYPE, true);
            XMLReader reader = new SAXParser();
            reader.SetFeature(DISALLOW_DOCTYPE, false);

            AssertDoctypeRejected(new SAXSource(reader, new InputSource(new StringReader(DOCUMENT_WITH_DOCTYPE))));
            ClassicAssert.IsFalse(reader.GetFeature(DISALLOW_DOCTYPE));

            reader.SetFeature(DISALLOW_DOCTYPE, true);
            validator.Validate(new SAXSource(reader, new InputSource(new StringReader(DOCUMENT_WITHOUT_DOCTYPE))));
            ClassicAssert.IsTrue(reader.GetFeature(DISALLOW_DOCTYPE));
        }

        [Test]

        public void TestUnsupportedSaxReaderFailsBeforeParsing()
        {
            validator.SetFeature(DISALLOW_DOCTYPE, true);
            XMLReader reader = new NonParsingFilter();
            try {
                validator.Validate(new SAXSource(reader, new InputSource(new StringReader(DOCUMENT_WITHOUT_DOCTYPE))));
                Assert.Fail("Expected an exception for an unsupported SAX reader");
            }
            catch (SAXNotRecognizedException) {
                // The reader does not support the feature.
            }
        }

        [Test]

        public void TestDomSourceRejectsDoctypeOnDocumentAndElement()
        {
            DOMImplementation implementation = DOMImplementationImpl.GetDOMImplementation();
            Document document = implementation.CreateDocument(null, "root",
                    implementation.CreateDocumentType("root", null, null));
            validator.Validate(new DOMSource(document));

            validator.SetFeature(DISALLOW_DOCTYPE, true);
            AssertDoctypeRejected(new DOMSource(document));
            AssertDoctypeRejected(new DOMSource(document.DocumentElement));
            validator.Validate(new DOMSource(implementation.CreateDocument(null, "root", null)));
        }

        [Test]
        [Ignore("PORT: needs a StAX parser (XMLInputFactory); Java uses the JDK's. .NET has none: Phase 10 adds an XmlReader-backed one.")]
        public void TestStaxSourceRejectsDeliveredDtdEvents()
        {
            XMLInputFactory factory = XMLInputFactory.NewInstance();
            validator.Validate(new StAXSource(factory.CreateXMLStreamReader(new StringReader(DOCUMENT_WITH_DOCTYPE))));
            validator.Validate(new StAXSource(factory.CreateXMLEventReader(new StringReader(DOCUMENT_WITH_DOCTYPE))));

            validator.SetFeature(DISALLOW_DOCTYPE, true);
            AssertDoctypeRejected(new StAXSource(factory.CreateXMLStreamReader(new StringReader(DOCUMENT_WITH_DOCTYPE))));
            AssertDoctypeRejected(new StAXSource(factory.CreateXMLEventReader(new StringReader(DOCUMENT_WITH_DOCTYPE))));
            validator.Validate(new StAXSource(factory.CreateXMLStreamReader(new StringReader(DOCUMENT_WITHOUT_DOCTYPE))));
            validator.Validate(new StAXSource(factory.CreateXMLEventReader(new StringReader(DOCUMENT_WITHOUT_DOCTYPE))));
        }

        private static StreamSource StreamSource(string xml)
        {
            return new StreamSource(new StringReader(xml));
        }

        private static SAXSource SaxSource(string xml)
        {
            return new SAXSource(new InputSource(new StringReader(xml)));
        }

        /// <summary>PORT: Java anonymous XMLFilterImpl that must not be asked to parse.</summary>
        private sealed class NonParsingFilter : XMLFilterImpl
        {
            public override void Parse(InputSource input)
            {
                Assert.Fail("Reader must support DOCTYPE rejection before parsing");
            }
        }

        private void AssertDoctypeRejected(Source source)
        {
            try {
                validator.Validate(source);
                Assert.Fail("Expected the DOCTYPE declaration to be rejected");
            }
            catch (SAXParseException) {
                // The same document is valid when the DOCTYPE is allowed.
            }
        }
    }
}
