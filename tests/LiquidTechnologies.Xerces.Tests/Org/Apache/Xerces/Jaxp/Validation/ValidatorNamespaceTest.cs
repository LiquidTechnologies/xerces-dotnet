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
// (org/apache/xerces/jaxp/validation/ValidatorNamespaceTest.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Apis.Javax.Xml.Transform.Sax;
using LiquidTechnologies.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Apis.Javax.Xml.Validation;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Jaxp.Validation;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Jaxp.Validation
{
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class ValidatorNamespaceTest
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

        private static readonly string SCHEMA = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'"
            + " targetNamespace='urn:inventory' elementFormDefault='qualified'>"
            + "<xs:element name='inventory'><xs:complexType><xs:sequence>"
            + "<xs:element name='item' type='xs:string'/>"
            + "</xs:sequence></xs:complexType></xs:element></xs:schema>";

        [Test]

        public void TestAcceptsEqualNamespaceFromSaxFilter()
        {
            Validate("<inventory xmlns='urn:inventory'><item>book</item></inventory>");
        }

        [Test]

        public void TestRejectsDifferentNamespaceFromSaxFilter()
        {
            try {
                Validate("<inventory xmlns='urn:inventory'><item xmlns='urn:other'>book</item></inventory>");
                Assert.Fail("Accepted a child element in the wrong namespace");
            } catch (SAXParseException expected) {
                ClassicAssert.IsTrue(expected.Message.IndexOf("cvc-complex-type.2.4.a", StringComparison.Ordinal) >= 0);
            }
        }

        private void Validate(string document)
        {
            Validator validator = new XMLSchemaFactory().NewSchema(
                    new StreamSource(new StringReader(SCHEMA))).NewValidator();
            XMLFilterImpl filter = new CopyingNamespaceFilter(new SAXParser());
            validator.Validate(new SAXSource(filter, new InputSource(new StringReader(document))));
        }

        /// <summary>
        /// PORT: Java anonymous XMLFilterImpl passing on namespace URIs as new (non-interned)
        /// string instances.
        /// </summary>
        private sealed class CopyingNamespaceFilter : XMLFilterImpl
        {
            internal CopyingNamespaceFilter(XMLReader parent) : base(parent)
            {
            }

            public override void StartElement(string uri, string localName, string qName, Attributes attributes)
            {
                base.StartElement(new string(uri.ToCharArray()), localName, qName, attributes);
            }

            public override void EndElement(string uri, string localName, string qName)
            {
                base.EndElement(new string(uri.ToCharArray()), localName, qName);
            }
        }
    }
}
