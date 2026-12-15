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
// (org/apache/xerces/dom/serialize/PreRootSerializationTest.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xml.Serialize;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Dom.Serialize
{
    /// <summary>
    /// Tests serialization of comments and processing instructions which
    /// appear before the document type declaration.
    /// </summary>
    [TestFixture]
    public class PreRootSerializationTest
    {
        [Test]
        public void TestProcessingInstructionBeforeDoctypeSAX()
        {
            string output = SerializeWithSAX(false);
            AssertBefore(output, "<?pi before", "<!DOCTYPE");
        }

        [Test]

        public void TestCommentBeforeDoctypeSAX()
        {
            string output = SerializeWithSAX(false);
            AssertBefore(output, "<!--before-dtd-->", "<!DOCTYPE");
        }

        [Test]

        public void TestProcessingInstructionAfterDoctypeSAX()
        {
            string output = SerializeWithSAX(false);
            AssertBefore(output, "<!DOCTYPE", "<?pi after");
        }

        [Test]

        public void TestCommentAfterDoctypeSAX()
        {
            string output = SerializeWithSAX(false);
            AssertBefore(output, "<!DOCTYPE", "<!--after-dtd-->");
        }

        [Test]

        public void TestProcessingInstructionBeforeDoctypeDOM()
        {
            string output = SerializeWithDOM();
            AssertBefore(output, "<?pi before", "<!DOCTYPE");
        }

        [Test]

        public void TestCommentBeforeDoctypeDOM()
        {
            string output = SerializeWithDOM();
            AssertBefore(output, "<!--before-dtd-->", "<!DOCTYPE");
        }

        [Test]

        public void TestCommentAfterDoctypeDOM()
        {
            string output = SerializeWithDOM();
            AssertBefore(output, "<!DOCTYPE", "<!--after-dtd-->");
        }

        [Test]

        public void TestNoDoctypeSAX()
        {
            string output = SerializeWithSAX(true);
            AssertBefore(output, "<!--before-dtd-->", "<root");
            AssertBefore(output, "<?pi before", "<root");
            ClassicAssert.AreEqual(-1, output.IndexOf("<!DOCTYPE", StringComparison.Ordinal));
        }

        private static string SerializeWithSAX(bool omitDoctype)
        {
            MemoryStream @out = new MemoryStream(); // PORT: ByteArrayOutputStream
            XMLSerializer serializer = new XMLSerializer();
            OutputFormat format = new OutputFormat();
            format.OmitDocumentType = omitDoctype;
            serializer.SetOutputFormat(format);
            serializer.SetOutputByteStream(@out);
            serializer.StartDocument();
            serializer.Comment("before-dtd");
            serializer.ProcessingInstruction("pi", "before");
            if (!omitDoctype) {
                serializer.StartDTD("root", "pub", "sys");
            }
            serializer.Comment("after-dtd");
            serializer.ProcessingInstruction("pi", "after");
            serializer.StartElement("root", null, "root", null);
            serializer.EndElement("root", null, "root");
            serializer.EndDocument();
            return Encoding.UTF8.GetString(@out.ToArray());
        }

        private static string SerializeWithDOM()
        {
            DOMImplementation implementation = CoreDOMImplementationImpl.GetDOMImplementation();
            DocumentType doctype = implementation.CreateDocumentType("root", "pub", "sys");
            Document doc = implementation.CreateDocument(null, "root", doctype);
            doc.InsertBefore(doc.CreateProcessingInstruction("pi", "before"), doctype);
            doc.InsertBefore(doc.CreateComment("before-dtd"), doctype);
            doc.InsertBefore(doc.CreateComment("after-dtd"), doc.DocumentElement);

            MemoryStream @out = new MemoryStream(); // PORT: ByteArrayOutputStream
            XMLSerializer serializer = new XMLSerializer();
            serializer.SetOutputByteStream(@out);
            serializer.Serialize(doc);
            return Encoding.UTF8.GetString(@out.ToArray());
        }

        private static void AssertBefore(string output, string first, string second)
        {
            int firstIndex = output.IndexOf(first, StringComparison.Ordinal);
            int secondIndex = output.IndexOf(second, StringComparison.Ordinal);
            ClassicAssert.IsTrue(firstIndex >= 0, "Expected '" + first + "' in: " + output);
            ClassicAssert.IsTrue(secondIndex >= 0, "Expected '" + second + "' in: " + output);
            ClassicAssert.IsTrue(firstIndex < secondIndex, "Expected '" + first + "' before '" + second + "' in: " + output);
        }
    }
}
