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
// (org/apache/xerces/dom/serialize/NamespaceSerializationTest.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Dom;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Dom.Serialize
{
    /// <summary>
    /// This class is testing namespace algorithm during serialization.
    /// Creates an in-memory DOM document, modifies the tree, and serializes
    /// using LSSerializer, verifying that the output contains expected
    /// namespace declarations.
    /// </summary>
    [TestFixture]
    public class NamespaceSerializationTest
    {
        [Test]
        public void TestNamespaceSerialization()
        {
            DocumentImpl doc = new DocumentImpl();
            Element root = doc.CreateElementNS("http://ns", "root");
            doc.AppendChild(root);

            Element e1 = doc.CreateElementNS(null, "root");
            root.AppendChild(e1);
            e1.SetAttributeNS("http://www.w3.org/2000/xmlns/", "xmlns:xx", "foo");
            e1.SetAttributeNS("http://rsa2", "xx:attr", "value");

            root.AppendChild(doc.CreateElementNS("urn:schemas-xmlsoap-org:soap.v1", "s:child1"));

            root.AppendChild(doc.CreateElementNS("http://child2", "s:child2"));

            root.AppendChild(doc.CreateElementNS("http://child3/default", "child3"));

            root.AppendChild(doc.CreateElementNS(null, "child4"));

            e1 = doc.CreateElementNS("http://rsa", "m1:root");
            root.AppendChild(e1);
            Element e2 = doc.CreateElementNS("http://rsa", "m1:e1");
            e2.SetAttributeNS("http://rsa", "m1:a1", "v");
            e2.SetAttributeNS("http://rsa2", "m2:a2", "v");
            e1.AppendChild(e2);

            Element elm = doc.CreateElementNS("http://child7", "prefix:child7");
            Attr attr = doc.CreateAttributeNS("http://www.w3.org/2000/xmlns/", "xmlns:prefix");
            attr.Value = "http://child8";
            elm.SetAttributeNode(attr);
            root.AppendChild(elm);

            elm = doc.CreateElementNS(null, "child5");
            attr = doc.CreateAttributeNS("http://www.w3.org/2000/xmlns/", "xmlns:p");
            attr.Value = null;
            elm.SetAttributeNode(attr);
            root.AppendChild(elm);

            elm = doc.CreateElementNS("http://child6", "child6");
            attr = doc.CreateAttributeNS("http://www.w3.org/2000/xmlns/", "xmlns");
            attr.Value = "http://default";
            elm.SetAttributeNode(attr);
            attr = doc.CreateAttributeNS("http://www.w3.org/2000/xmlns/", "xmlns");
            attr.Value = "http://default2";
            elm.SetAttributeNode(attr);
            root.AppendChild(elm);

            elm = doc.CreateElementNS("urn:schemas-xmlsoap-org:soap.v1", "s:testAttributes");
            attr = doc.CreateAttributeNS(null, "attr1");
            elm.SetAttributeNode(attr);
            attr = doc.CreateAttributeNS("urn:schemas-xmlsoap-org:soap.v1", "s:attr2");
            elm.SetAttributeNode(attr);
            attr = doc.CreateAttributeNS("http://attr3", "attr3");
            elm.SetAttributeNode(attr);
            root.AppendChild(elm);

            elm = doc.CreateElementNS("urn:schemas-xmlsoap-org:soap.v1", "s:testAttributes2");
            attr = doc.CreateAttributeNS("http://attr_A", "attr_A");
            elm.SetAttributeNode(attr);
            attr = doc.CreateAttributeNS("http://www.w3.org/2000/xmlns/", "xmlns");
            attr.Value = "http://attr_A";
            elm.SetAttributeNode(attr);
            attr = doc.CreateAttributeNS("http://attr_B", "attr_B");
            elm.SetAttributeNode(attr);
            root.AppendChild(elm);

            LSSerializer writer = ((DOMImplementationLS) DOMImplementationImpl.GetDOMImplementation()).CreateLSSerializer();
            LSOutput dOut = new DOMOutputImpl();
            MemoryStream baos = new MemoryStream(); // PORT: ByteArrayOutputStream
            dOut.ByteStream = baos;
            writer.Write(doc, dOut);

            string output = Encoding.UTF8.GetString(baos.ToArray());
            ClassicAssert.IsTrue(output.IndexOf("xmlns", StringComparison.Ordinal) >= 0, "Output should contain xmlns: declarations");
            ClassicAssert.IsTrue(output.IndexOf("http://rsa2", StringComparison.Ordinal) >= 0, "Output should contain namespace http://rsa2");
            ClassicAssert.IsTrue(output.IndexOf("s:child1", StringComparison.Ordinal) >= 0, "Output should contain s:child1");
            ClassicAssert.IsTrue(output.IndexOf("s:child2", StringComparison.Ordinal) >= 0, "Output should contain s:child2");
            ClassicAssert.IsTrue(output.IndexOf("child3", StringComparison.Ordinal) >= 0, "Output should contain child3");
            ClassicAssert.IsTrue(output.IndexOf("child4", StringComparison.Ordinal) >= 0, "Output should contain child4");
            ClassicAssert.IsTrue(output.IndexOf("m1:root", StringComparison.Ordinal) >= 0, "Output should contain m1:root");
            ClassicAssert.IsTrue(output.IndexOf("m1:e1", StringComparison.Ordinal) >= 0, "Output should contain m1:e1");
            ClassicAssert.IsTrue(output.IndexOf("prefix:child7", StringComparison.Ordinal) >= 0, "Output should contain prefix:child7");
            ClassicAssert.IsTrue(output.IndexOf("xmlns:prefix", StringComparison.Ordinal) >= 0, "Output should contain xmlns:prefix");
            ClassicAssert.IsTrue(output.IndexOf("s:testAttributes", StringComparison.Ordinal) >= 0, "Output should contain s:testAttributes");
            ClassicAssert.IsTrue(output.IndexOf("s:testAttributes2", StringComparison.Ordinal) >= 0, "Output should contain s:testAttributes2");
        }
    }
}
