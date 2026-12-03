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
// (org/apache/xerces/parsers/CDATABufferingTest.java, commit d1046958).

using System;
using System.IO;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Dom;
using static LiquidTechnologies.Apis.Org.W3c.Dom.NodeConstants;
using LiquidTechnologies.Xerces.Parsers;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Parsers
{
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class CDATABufferingTest
    {
        private string savedConfiguration;

        [SetUp]
        public void UseConfiguration()
        {
            savedConfiguration = DefaultParserConfiguration.Use(DefaultParserConfiguration.Xml11);
        }

        [TearDown]
        public void RestoreConfiguration()
        {
            DefaultParserConfiguration.Restore(savedConfiguration);
        }

        [Test]
        public void TestCdataChunksAreBuffered()
        {
            DOMParser parser = new DOMParser();
            parser.SetProperty("http://apache.org/xml/properties/dom/document-class-name", typeof(CountingDocument).FullName); // PORT: Java Class.getName() is the full name
            parser.Parse(new InputSource(new StringReader("<root><![CDATA[one\ntwo\nthree]]>\nsuffix</root>")));

            Document document = parser.Document;
            CDATASection section = (CDATASection) document.DocumentElement.FirstChild;
            ClassicAssert.AreEqual("one\ntwo\nthree", section.Data);
            ClassicAssert.AreEqual(0, ((CountingCDATASection) section).appendDataCalls);
            ClassicAssert.AreEqual("\nsuffix", section.NextSibling.NodeValue);
        }

        public sealed class CountingDocument : DocumentImpl
        {
            public override CDATASection CreateCDATASection(string data)
            {
                return new CountingCDATASection(this, data);
            }
        }

        public sealed class CountingCDATASection : CDATASectionImpl
        {
            internal int appendDataCalls;

            internal CountingCDATASection(CoreDocumentImpl ownerDocument, string data) : base(ownerDocument, data)
            {
            }

            public override void AppendData(string data)
            {
                appendDataCalls++;
                base.AppendData(data);
            }
        }
    }
}
