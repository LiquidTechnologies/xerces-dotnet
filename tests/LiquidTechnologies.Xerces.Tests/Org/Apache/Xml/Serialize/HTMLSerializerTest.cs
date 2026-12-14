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
// (org/apache/xml/serialize/HTMLSerializerTest.java, commit 12a1d295).

using System;
using System.IO;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xml.Serialize;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xml.Serialize
{
    /// <summary>Tests HTML and XHTML serialization of empty non-void elements.</summary>
    [TestFixture]
    public class HTMLSerializerTest
    {
        [Test]
        public void TestIframeIsExplicitlyClosedInHTML()
        {
            string output = Serialize(false);
            ClassicAssert.IsTrue(output.IndexOf("<iframe src=\"http://example.com/\"></iframe>", StringComparison.Ordinal) >= 0, output);
        }

        [Test]

        public void TestIframeIsExplicitlyClosedInXHTML()
        {
            string output = Serialize(true);
            ClassicAssert.IsTrue(output.IndexOf("<iframe src=\"http://example.com/\"></iframe>", StringComparison.Ordinal) >= 0, output);
            ClassicAssert.IsFalse(output.IndexOf("<iframe src=\"http://example.com/\" />", StringComparison.Ordinal) >= 0, output);
        }

        [Test]

        public void TestEmptyVoidElementIsSelfClosedInXHTML()
        {
            Document document = CreateDocument("br");
            string output = Serialize(document, true);
            ClassicAssert.IsTrue(output.IndexOf("<br />", StringComparison.Ordinal) >= 0, output);
        }

        private string Serialize(bool xhtml)
        {
            return Serialize(CreateDocument("iframe"), xhtml);
        }

        private string Serialize(Document document, bool xhtml)
        {
            StringWriter writer = new StringWriter();
            OutputFormat format = new OutputFormat("html", "UTF-8", false);
            format.OmitXMLDeclaration = true;
            format.OmitDocumentType = true;
            HTMLSerializer serializer = xhtml
                    ? new XHTMLSerializer(writer, format)
                    : new HTMLSerializer(writer, format);
            serializer.Serialize(document);
            return writer.ToString();
        }

        private Document CreateDocument(string tagName)
        {
            Document document = new DocumentImpl();
            Element html = document.CreateElement("html");
            document.AppendChild(html);
            Element body = document.CreateElement("body");
            html.AppendChild(body);
            Element element = document.CreateElement(tagName);
            if ("iframe".Equals(tagName, StringComparison.Ordinal)) {
                element.SetAttribute("src", "http://example.com/");
            }
            body.AppendChild(element);
            return document;
        }
    }
}
