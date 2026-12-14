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
// (dom/ElementPrinter.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Dom
{
    /// <summary>This sample illustrates how to use the org.w3c.dom.ElementTraversal API.</summary>
    public class ElementPrinter
    {
        public static void Main(string[] argv)
        {

            if (argv.Length == 0) {
                PrintUsage();
                Environment.Exit(1);
            }

            try {
                DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
                dbf.IsNamespaceAware = true;
                dbf.IsExpandEntityReferences = false;
                DocumentBuilder db = dbf.NewDocumentBuilder();
                Document doc = db.Parse(argv[0]);

                DOMImplementation domImpl = doc.Implementation;
                if (domImpl.HasFeature("ElementTraversal", "1.0")) {
                    Print(doc.DocumentElement, 0);
                }
                else {
                    Console.Error.WriteLine("The DOM implementation does not claim support for ElementTraversal.");
                }
            }
            catch (Exception ex) {
                ex.PrintStackTrace();
            }
        }

        private static void Print(Element e, int depth)
        {
            do {
                ElementTraversal et = (ElementTraversal) e;
                for (int i = 0; i < depth; ++i) {
                    Console.Out.Write("--");
                }
                Console.Out.Write("--> [");
                Console.Out.Write(new QName(e.NamespaceURI, e.LocalName));
                Console.Out.WriteLine("], Child Element Count = " + et.ChildElementCount);
                Element firstElementChild = et.FirstElementChild;
                if (firstElementChild != null) {
                    Print(firstElementChild, depth + 1);
                }
                e = et.NextElementSibling;
            }
            while (e != null);
        }

        private static void PrintUsage()
        {
            Console.Error.WriteLine("usage: java dom.ElementPrinter uri");
        }
    }
}
