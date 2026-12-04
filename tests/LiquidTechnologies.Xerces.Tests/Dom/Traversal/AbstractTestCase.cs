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
// (dom/traversal/AbstractTestCase.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Apis.Javax.Xml.Parsers;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Xerces.Tests.Dom.Traversal
{
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public abstract class AbstractTestCase
    {
        private DocumentBuilder fDocumentBuilder;

        private string savedConfiguration;

        [SetUp]
        public virtual void SetUp()
        {
            // PORT: DocumentBuilderFactory's DOMParser names XIncludeAwareParserConfiguration (Phase 8)
            savedConfiguration = DefaultParserConfiguration.Use(DefaultParserConfiguration.Xml11);
            DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
            dbf.IsNamespaceAware = true;
            fDocumentBuilder = dbf.NewDocumentBuilder();
        }

        [TearDown]
        public virtual void TearDown()
        {
            DefaultParserConfiguration.Restore(savedConfiguration);
        }

        protected internal ElementTraversal Parse(string input)
        {
            Document doc = fDocumentBuilder.Parse(new InputSource(new StringReader(input)));
            return ToElementTraversal(doc.DocumentElement);
        }

        protected internal ElementTraversal ToElementTraversal(Element e)
        {
            return (ElementTraversal) e;
        }
    }
}
