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
// (org/apache/xml/serialize/CDATASerializationTest.java, commit 12a1d295).

using System;
using System.IO;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xml.Serialize;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xml.Serialize
{
    /// <summary>Tests serialization of CDATA sections at the end of a document fragment.</summary>
    [TestFixture]
    public class CDATASerializationTest
    {
        [Test]
        public void TestCDATAAtEndOfDocumentFragmentIsClosed()
        {
            Document document = new DocumentImpl();
            DocumentFragment fragment = document.CreateDocumentFragment();
            fragment.AppendChild(document.CreateTextNode(".txt."));
            fragment.AppendChild(document.CreateCDATASection(".cdt."));
            fragment.AppendChild(document.CreateTextNode(".txt."));
            fragment.AppendChild(document.CreateCDATASection(".cdt."));

            StringWriter writer = new StringWriter();
            XMLSerializer serializer = new XMLSerializer(writer, new OutputFormat());
            serializer.Serialize(fragment);

            ClassicAssert.AreEqual(".txt.<![CDATA[.cdt..txt..cdt.]]>", writer.ToString());
        }
    }
}
