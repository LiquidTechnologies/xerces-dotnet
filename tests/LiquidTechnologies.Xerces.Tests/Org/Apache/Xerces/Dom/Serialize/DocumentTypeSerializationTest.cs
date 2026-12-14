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
// (org/apache/xerces/dom/serialize/DocumentTypeSerializationTest.java, commit 12a1d295).

using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xml.Serialize;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Dom.Serialize
{
    /// <summary>Tests document type serialization with the built-in DOM Level 3 serializer.</summary>
    [TestFixture]
    public class DocumentTypeSerializationTest
    {
        private DOMImplementation implementation;

        private LSSerializer serializer;

        [SetUp]

        public void SetUp()
        {
            implementation = CoreDOMImplementationImpl.GetDOMImplementation();
            serializer = new DOMSerializerImpl();
            serializer.DomConfig.SetParameter("xml-declaration", false);
        }

        [Test]

        public void TestDocumentTypeWithoutSubsetsIsSerialized()
        {
            Document doc = implementation.CreateDocument(null, "html",
                    implementation.CreateDocumentType("html", null, null));
            ClassicAssert.AreEqual("<!DOCTYPE html><html/>", Serialize(doc));
        }

        [Test]

        public void TestDocumentTypeWithSystemIdIsSerialized()
        {
            Document doc = implementation.CreateDocument(null, "html",
                    implementation.CreateDocumentType("html", null, "html.dtd"));
            ClassicAssert.AreEqual("<!DOCTYPE html SYSTEM \"html.dtd\"><html/>", Serialize(doc));
        }

        [Test]

        public void TestDocumentWithoutDocumentTypeIsSerialized()
        {
            Document doc = implementation.CreateDocument(null, "html", null);
            ClassicAssert.AreEqual("<html/>", Serialize(doc));
        }

        private string Serialize(Document doc)
        {
            return Regex.Replace(serializer.WriteToString(doc), "[\\n\\r]", "");
        }
    }
}
