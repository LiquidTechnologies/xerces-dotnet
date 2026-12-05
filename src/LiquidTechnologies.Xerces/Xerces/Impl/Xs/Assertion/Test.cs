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
// (org/apache/xerces/impl/xs/assertion/Test.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Xs.Assertion
{
    /// <summary>Representation of XML Schema 1.1 assertion "test" attribute.</summary>
    public class Test
    {
        /// <summary>The XPath expression string for the assertion component</summary>
        protected internal readonly string fExpressionStr;

        /// <summary>The Namespace context information for assert component</summary>
        protected internal readonly NamespaceContext fNsContext;

        /// <summary>The assertion component to which the test belongs</summary>
        protected internal readonly XSAssert fAssert;

        /// <summary>Constructs a test for assertion component</summary>
        public Test(string xpathStr, NamespaceContext nsContext, XSAssert assertion)
        {
            fExpressionStr = xpathStr;
            fNsContext = nsContext;
            fAssert = assertion;
        }

        /// <summary>Returns the test XPath string value</summary>
        public virtual string XPathStr
        {
            get
            {
                return fExpressionStr;
            }
        }

        /// <summary>Returns the namespace context for assertion component</summary>
        public virtual NamespaceContext NamespaceContext
        {
            get
            {
                return fNsContext;
            }
        }

        /// <summary>Returns the assertion component</summary>
        public virtual XSAssert Assertion
        {
            get
            {
                return fAssert;
            }
        }
    }
}
