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
// (xs/QueryXS.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Bootstrap;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Samples.Xs
{
    /// <summary>
    /// This sample program illustrates how to use load XML Schemas and
    /// use XML Schema API (org.apache.xerces.xs) to navigate XML Schema components.
    /// </summary>
    public class QueryXS : DOMErrorHandler
    {
        public static void Main(string[] argv)
        {

            if (argv.Length == 0) {
                PrintUsage();
                Environment.Exit(1);
            }

            try {
                // get DOM Implementation using DOM Registry
                // System.setProperty(
                //    DOMImplementationRegistry.PROPERTY,
                //    "org.apache.xerces.dom.DOMXSImplementationSourceImpl");
                DOMImplementationRegistry registry = DOMImplementationRegistry.NewInstance();

                XSImplementation impl = (XSImplementation) registry.GetDOMImplementation("XS-Loader");

                XSLoader schemaLoader = impl.CreateXSLoader(null);

                DOMConfiguration config = schemaLoader.Config;

                // create Error Handler
                DOMErrorHandler errorHandler = new QueryXS();

                // set error handler
                config.SetParameter("error-handler", errorHandler);

                // set validation feature
                config.SetParameter("validate", true);

                // parse document
                Console.Out.WriteLine("Parsing " + argv[0] + "...");
                XSModel model = schemaLoader.LoadURI(argv[0]);
                if (model != null) {
                    // element declarations
                    XSNamedMap map = model.GetComponents(XSConstants.ELEMENT_DECLARATION);
                    if (map.Length != 0) {
                        Console.Out.WriteLine("*************************************************");
                        Console.Out.WriteLine("* Global element declarations: {namespace} name ");
                        Console.Out.WriteLine("*************************************************");
                        for (int i = 0; i < map.Length; i++) {
                            XSObject item = map.Item(i);
                            Console.Out.WriteLine("{" + JavaString.ValueOf(item.Namespace) + "}" + item.Name); // PORT: Java prints null as "null"
                        }
                    }
                    // attribute declarations
                    map = model.GetComponents(XSConstants.ATTRIBUTE_DECLARATION);
                    if (map.Length != 0) {
                        Console.Out.WriteLine("*************************************************");
                        Console.Out.WriteLine("* Global attribute declarations: {namespace} name");
                        Console.Out.WriteLine("*************************************************");
                        for (int i = 0; i < map.Length; i++) {
                            XSObject item = map.Item(i);
                            Console.Out.WriteLine("{" + JavaString.ValueOf(item.Namespace) + "}" + item.Name); // PORT: Java prints null as "null"
                        }
                    }
                    // notation declarations
                    map = model.GetComponents(XSConstants.TYPE_DEFINITION);
                    if (map.Length != 0) {
                        Console.Out.WriteLine("*************************************************");
                        Console.Out.WriteLine("* Global type declarations: {namespace} name");
                        Console.Out.WriteLine("*************************************************");
                        for (int i = 0; i < map.Length; i++) {
                            XSObject item = map.Item(i);
                            Console.Out.WriteLine("{" + JavaString.ValueOf(item.Namespace) + "}" + item.Name); // PORT: Java prints null as "null"
                        }
                    }

                    // notation declarations
                    map = model.GetComponents(XSConstants.NOTATION_DECLARATION);
                    if (map.Length != 0) {
                        Console.Out.WriteLine("*************************************************");
                        Console.Out.WriteLine("* Global notation declarations: {namespace} name");
                        Console.Out.WriteLine("*************************************************");
                        for (int i = 0; i < map.Length; i++) {
                            XSObject item = map.Item(i);
                            Console.Out.WriteLine("{" + JavaString.ValueOf(item.Namespace) + "}" + item.Name); // PORT: Java prints null as "null"
                        }
                    }

                }

            } catch (Exception ex) {
                ex.PrintStackTrace();
            }
        }

        private static void PrintUsage()
        {

            Console.Error.WriteLine("usage: java dom.QueryXS uri ...");
            Console.Error.WriteLine();
        }

        // printUsage()
        public virtual bool HandleError(DOMError error)
        {
            short severity = error.Severity;
            if (severity == DOMErrorConstants.SEVERITY_ERROR) {
                Console.Out.WriteLine("[xs-error]: "+error.Message);
            }

            if (severity == DOMErrorConstants.SEVERITY_WARNING) {
                Console.Out.WriteLine("[xs-warning]: "+error.Message);
            }
            return true;
        }
    }
}
