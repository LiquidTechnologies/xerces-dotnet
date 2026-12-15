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
// (org/apache/xml/serialize/BaseMarkupSerializerTest.java, commit 12a1d295).

using System;
using System.IO;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xml.Serialize;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xml.Serialize
{
    [TestFixture]
    public class BaseMarkupSerializerTest
    {
        [Test]
        public void TestTextSerializerUsesOutputFormatEncoding()
        {
            MemoryStream @out = new MemoryStream(); // PORT: ByteArrayOutputStream
            OutputFormat format = new OutputFormat(Method.TEXT, "ISO-8859-1", false);

            DOMSerializer serializer = (DOMSerializer) SerializerFactory
                    .GetSerializerFactory(Method.TEXT)
                    .MakeSerializer(@out, format);

            Document document = new DocumentImpl();
            DocumentFragment fragment = document.CreateDocumentFragment();
            fragment.AppendChild(document.CreateTextNode("\u00e9"));

            serializer.Serialize(fragment);

            byte[] bytes = @out.ToArray();
            ClassicAssert.AreEqual(1, bytes.Length, "unexpected number of bytes");
            ClassicAssert.AreEqual(0xE9, bytes[0] & 0xFF, "unexpected first byte");
        }
    }
}
