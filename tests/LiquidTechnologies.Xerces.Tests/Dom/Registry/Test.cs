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
// (dom/registry/Test.java, commit 12a1d295).

using System;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Bootstrap;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;

namespace LiquidTechnologies.Xerces.Tests.Dom.Registry
{
    [TestFixture]
    public class Test
    {
        private DOMImplementationRegistry registry;

        [SetUp]

        public void SetUp()
        {
            // set DOMImplementationSource
            JavaSystem.SetProperty(DOMImplementationRegistry.PROPERTY,
                              "org.apache.xerces.dom.DOMImplementationSourceImpl" +
                              " org.apache.xerces.dom.DOMXSImplementationSourceImpl");
            registry = DOMImplementationRegistry.NewInstance();
            ClassicAssert.IsNotNull(registry);
        }

        [Test]

        public void TestGetDOMImplementationXML()
        {
            DOMImplementation implementation = registry.GetDOMImplementation("XML");
            ClassicAssert.AreSame(CoreDOMImplementationImpl.GetDOMImplementation(), implementation);
        }

        [Test]

        public void TestGetDOMImplementationXMLMutationEvents()
        {
            DOMImplementation implementation = registry.GetDOMImplementation("XML MutationEvents");
            ClassicAssert.AreSame(DOMImplementationImpl.GetDOMImplementation(), implementation);
        }
    }
}
