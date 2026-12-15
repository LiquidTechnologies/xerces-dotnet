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
// (org/apache/xerces/dom/serialize/XmlnsSerializationTest.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xml.Serialize;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Dom.Serialize
{
    /// <summary>
    /// Tests that original behavior of XMLSerializer is not broken.
    /// The namespace fixup is only performed with DOMWriter.
    /// </summary>
    [TestFixture]
    public class XmlnsSerializationTest :DOMErrorHandler
    {
        [Test]
        public void TestXmlnsSerialization()
        {
            // Create a document.
            DocumentImpl document = new DocumentImpl();
            document.XmlEncoding = "utf-8";
            // Create an element with a default namespace declaration.
            Element outerNode = document.CreateElement("outer");
            outerNode.SetAttribute("xmlns", "myuri:");
            document.AppendChild(outerNode);

            // Create an inner element with no further namespace declaration.
            Element innerNode = document.CreateElement("inner");
            outerNode.AppendChild(innerNode);

            // DOM is complete, now serialize it.
            TextWriter writer = new StringWriter();
            OutputFormat format = new OutputFormat();
            format.Encoding = "utf-8";
            Serializer serializer = SerializerFactory.GetSerializerFactory("xml").MakeSerializer(writer, format);
            serializer.AsDOMSerializer().Serialize(document);
            string output = writer.ToString();
            ClassicAssert.IsTrue(output.IndexOf("outer", StringComparison.Ordinal) >= 0, "Should contain outer element");
            ClassicAssert.IsTrue(output.IndexOf("inner", StringComparison.Ordinal) >= 0, "Should contain inner element");

            DOMSerializerImpl s = new DOMSerializerImpl();
            LSSerializer domWriter = ((DOMImplementationLS)DOMImplementationImpl.GetDOMImplementation()).CreateLSSerializer();
            DOMConfiguration config = domWriter.DomConfig;
            config.SetParameter("error-handler", this);
            config.SetParameter("namespaces", false);
            LSOutput dOut = new DOMOutputImpl();
            MemoryStream baos = new MemoryStream(); // PORT: ByteArrayOutputStream
            dOut.ByteStream = baos;
            domWriter.Write(document, dOut);
            output = Encoding.UTF8.GetString(baos.ToArray());
            ClassicAssert.IsTrue(output.IndexOf("outer", StringComparison.Ordinal) >= 0, "DOMWriter output should contain outer");
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.dom3.DOMErrorHandler#handleError(org.apache.xerces.dom3.DOMError)
        */
        public virtual bool HandleError(DOMError error)
        {
            short severity = error.Severity;
            if (severity == DOMErrorConstants.SEVERITY_ERROR) {
                Console.Out.WriteLine("[dom3-error]: "+error.Message);
            }

            if (severity == DOMErrorConstants.SEVERITY_FATAL_ERROR) {
                       Console.Out.WriteLine("[dom3-fatal-error]: "+error.Message);
                   }

            if (severity == DOMErrorConstants.SEVERITY_WARNING) {
                Console.Out.WriteLine("[dom3-warning]: "+error.Message);
            }
            return true;
        }
    }
}
