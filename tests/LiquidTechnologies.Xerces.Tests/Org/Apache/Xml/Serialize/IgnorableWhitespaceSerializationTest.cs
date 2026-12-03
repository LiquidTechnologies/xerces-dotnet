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
// (org/apache/xml/serialize/IgnorableWhitespaceSerializationTest.java, commit d1046958).

using System;
using System.IO;
using System.Text;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xml.Serialize;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xml.Serialize
{
    /// <summary>Tests serialization of ignorable whitespace in element content.</summary>
    [TestFixture]
    public class IgnorableWhitespaceSerializationTest
    {
        [Test]
        public void TestIgnorableWhitespaceIsPreservedWhenNotIndenting()
        {
            MemoryStream @out = new MemoryStream(); // PORT: ByteArrayOutputStream
            XMLSerializer serializer = new XMLSerializer();
            OutputFormat format = new OutputFormat();
            format.Indenting = false;
            serializer.SetOutputFormat(format);
            serializer.SetOutputByteStream(@out);

            serializer.StartDocument();
            serializer.StartElement("root", null, "root", null);
            serializer.IgnorableWhitespace("  \n".ToCharArray(), 0, 3);
            serializer.Characters("alpha".ToCharArray(), 0, 5);
            serializer.IgnorableWhitespace(" \t".ToCharArray(), 0, 2);
            serializer.Characters("beta".ToCharArray(), 0, 4);
            serializer.IgnorableWhitespace("\n  ".ToCharArray(), 0, 3);
            serializer.EndElement("root", null, "root");
            serializer.EndDocument();

            string output = Encoding.UTF8.GetString(@out.ToArray());
            string expected = "<root>  \nalpha \tbeta\n  </root>";
            ClassicAssert.IsTrue(output.IndexOf(expected, StringComparison.Ordinal) >= 0, "Expected '" + expected + "' in: " + output);
        }
    }
}
