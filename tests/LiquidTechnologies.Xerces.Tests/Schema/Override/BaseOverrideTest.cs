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
// (schema/override/BaseOverrideTest.java, XML Schema 1.1 merge commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Tests.Schema.Annotations;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Tests.Schema.Override
{
    /// <summary>Base of the override tests (no tests of its own).</summary>
    public class BaseOverrideTest : TestCase
    {
        public static Document ParseXmlDom(string name)
        {
            Document document = null;
            try {

              // getting the default implementation of DOM builder
              DocumentBuilderFactory factory
                 = DocumentBuilderFactory.NewInstance();
              DocumentBuilder builder = factory.NewDocumentBuilder();

              // parsing the XML file
              // PORT: new File(new URI(name))
              document = builder.Parse(new FileInfo(new Uri(name).LocalPath));

            } catch (Exception e) {
              // catching all exceptions
              Console.Out.WriteLine();
              Console.Out.WriteLine(e.ToString());
            }
            return document;
        }

        protected internal virtual string GetLocalName(Node node)
        {
            string localName = "";
            localName = DOMUtil.GetLocalName(node);
            if(localName.IndexOf(":", StringComparison.Ordinal) > -1){
                return localName.JavaSplit(":")[1];
            }

            return localName;
        }
    }
}
