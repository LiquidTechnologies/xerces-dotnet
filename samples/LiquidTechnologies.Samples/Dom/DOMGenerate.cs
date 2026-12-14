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
// (dom/DOMGenerate.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Bootstrap;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Dom
{
    /// <summary>
    /// Simple Sample that:
    /// - Generates a DOM from scratch.
    /// - Writes the DOM to a String using an LSSerializer
    /// </summary>
    public class DOMGenerate
    {
        public static void Main(string[] argv)
        {
            try {
                DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
                dbf.IsNamespaceAware = true;
                DocumentBuilder db = dbf.NewDocumentBuilder();
                Document doc = db.NewDocument();

                Element root = doc.CreateElementNS(null, "person"); // Create Root Element
                Element item = doc.CreateElementNS(null, "name");   // Create element
                item.AppendChild( doc.CreateTextNode("Jeff") );
                root.AppendChild( item );                           // Attach element to Root element
                item = doc.CreateElementNS(null, "age");            // Create another Element
                item.AppendChild( doc.CreateTextNode("28" ) );
                root.AppendChild( item );                           // Attach Element to previous element down tree
                item = doc.CreateElementNS(null, "height");
                item.AppendChild( doc.CreateTextNode("1.80" ) );
                root.AppendChild( item );                           // Attach another Element - grandaugther
                doc.AppendChild( root );                            // Add Root to Document

                DOMImplementationRegistry registry = DOMImplementationRegistry.NewInstance();
                DOMImplementationLS domImplLS = (DOMImplementationLS)registry.GetDOMImplementation("LS");

                LSSerializer ser = domImplLS.CreateLSSerializer();  // Create a serializer for the DOM
                LSOutput @out = domImplLS.CreateLSOutput();
                StringWriter stringOut = new StringWriter();        // Writer will be a String
                @out.CharacterStream = stringOut;
                ser.Write(doc, @out);                                // Serialize the DOM

                Console.Out.WriteLine( "STRXML = "
                        + stringOut.ToString() );                   // Spit out the DOM as a String
            } catch ( Exception ex ) {
                ex.PrintStackTrace();
            }
        }
    }
}
