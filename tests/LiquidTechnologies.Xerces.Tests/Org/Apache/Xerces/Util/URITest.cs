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
// (org/apache/xerces/util/URITest.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Util
{
    /// <summary>Tests parsing and serialization of the port component of a URI.</summary>
    [TestFixture]
    public class URITest
    {
        [Test]
        public void TestPortWithLeadingZerosIsPreserved()
        {
            URI uri = new URI("http://example.com:0080/path?query#fragment");
            ClassicAssert.AreEqual("http://example.com:0080/path?query#fragment", uri.ToString());
            ClassicAssert.AreEqual("example.com", uri.Host);
            ClassicAssert.AreEqual(80, uri.Port);
            ClassicAssert.AreEqual("//example.com:0080", uri.Authority);
            ClassicAssert.AreEqual("//example.com:0080/path?query#fragment", uri.SchemeSpecificPart);
        }

        [Test]
        public void TestPortOutsideRangeIsPreserved()
        {
            URI uri = new URI("http://example.com:70000/path");
            ClassicAssert.AreEqual("http://example.com:70000/path", uri.ToString());
            ClassicAssert.AreEqual("example.com", uri.Host);
            ClassicAssert.AreEqual(70000, uri.Port);
            ClassicAssert.AreEqual("//example.com:70000", uri.Authority);
        }

        [Test]
        public void TestPortBeyondIntegerRangeIsPreserved()
        {
            URI uri = new URI("http://example.com:999999999999999999999/path");
            ClassicAssert.AreEqual("http://example.com:999999999999999999999/path", uri.ToString());
            ClassicAssert.AreEqual("example.com", uri.Host);
            ClassicAssert.AreEqual("//example.com:999999999999999999999", uri.Authority);
        }

        [Test]
        public void TestEmptyPortIsPreserved()
        {
            URI uri = new URI("http://example.com:/path");
            ClassicAssert.AreEqual("http://example.com:/path", uri.ToString());
            ClassicAssert.AreEqual("example.com", uri.Host);
            ClassicAssert.AreEqual(-1, uri.Port);
            ClassicAssert.AreEqual("//example.com:", uri.Authority);
        }

        [Test]
        public void TestIPv6PortIsPreserved()
        {
            URI uri = new URI("http://[::1]:0080/path");
            ClassicAssert.AreEqual("http://[::1]:0080/path", uri.ToString());
            ClassicAssert.AreEqual("[::1]", uri.Host);
            ClassicAssert.AreEqual(80, uri.Port);
            ClassicAssert.AreEqual("//[::1]:0080", uri.Authority);
        }

        [Test]
        public void TestCopyPreservesPortString()
        {
            URI uri = new URI("http://example.com:0080/path");
            URI copy = new URI(uri);
            ClassicAssert.AreEqual("http://example.com:0080/path", copy.ToString());
            ClassicAssert.AreEqual(80, copy.Port);
        }

        [Test]
        public void TestSetPortOutsideRange()
        {
            URI uri = new URI("http://example.com/path");
            uri.Port = 70000;
            ClassicAssert.AreEqual("http://example.com:70000/path", uri.ToString());
            ClassicAssert.AreEqual(70000, uri.Port);
        }

        [Test]
        public void TestPortsWithLeadingZerosAreNotEqual()
        {
            URI uri1 = new URI("http://example.com:0080");
            URI uri2 = new URI("http://example.com:80");
            ClassicAssert.IsFalse(uri1.Equals(uri2));
        }

        [Test]
        public void TestInvalidPortSyntaxIsRejected()
        {
            string[] invalidURIs = {
                "http://example.com:80a",
                "http://example.com:abc",
                "http://example.com:-1",
                "http://example.com:+80",
                "http://example.com:80.0",
                "http://example.com: 80",
                "http://example.com:\u0661\u0662"
            };
            foreach (string invalidURI in invalidURIs) {
                AssertMalformed(invalidURI);
            }
        }

        private void AssertMalformed(string uriSpec)
        {
            try {
                _ = new URI(uriSpec);
                Assert.Fail("Expected MalformedURIException for " + uriSpec);
            }
            catch (URI.MalformedURIException) {
                // expected
            }
        }
    }
}
