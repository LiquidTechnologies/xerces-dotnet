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
// (org/apache/xerces/impl/dtd/DTDContentModelDepthTest.java, commit d1046958).

using System.IO;
using System.Text;
using NUnit.Framework;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Parsers;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Impl.Dtd
{
    /// <summary>
    /// Tests that deeply nested DTD content models do not exhaust the stack.
    /// </summary>
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class DTDContentModelDepthTest
    {
        private const int DEPTH = 5000;

        private string savedConfiguration;

        [SetUp]
        public void SetUp()
        {
            savedConfiguration = DefaultParserConfiguration.Use(DefaultParserConfiguration.Dtd);
        }

        [TearDown]
        public void TearDown()
        {
            DefaultParserConfiguration.Restore(savedConfiguration);
        }

        [Test]
        public void TestDeeplyNestedContentModelDoesNotOverflowStack()
        {
            SAXParser parser = new SAXParser();
            parser.SetFeature("http://xml.org/sax/features/validation", true);
            parser.SetFeature(
                    "http://apache.org/xml/features/nonvalidating/load-external-dtd",
                    false);
            parser.ContentHandler = new DefaultHandler();
            parser.Parse(new InputSource(new StringReader(CreateDocument(DEPTH))));
        }

        private string CreateDocument(int depth)
        {
            StringBuilder document = new StringBuilder("<!DOCTYPE a [<!ELEMENT a ");
            for (int i = 0; i < depth; i++)
            {
                document.Append("(e").Append(i).Append(',');
            }
            document.Append('e').Append(depth);
            for (int i = 0; i < depth; i++)
            {
                document.Append(')');
            }
            document.Append('>');
            for (int i = 0; i <= depth; i++)
            {
                document.Append("<!ELEMENT e").Append(i).Append(" EMPTY>");
            }
            document.Append("]><a>");
            for (int i = 0; i <= depth; i++)
            {
                document.Append("<e").Append(i).Append("/>");
            }
            document.Append("</a>");
            return document.ToString();
        }
    }
}
