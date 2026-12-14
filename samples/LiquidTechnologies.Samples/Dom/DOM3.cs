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
// (dom/DOM3.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Bootstrap;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Traversal;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSParserFilterConstants;

namespace LiquidTechnologies.Samples.Dom
{
    /// <summary>
    /// This sample program illustrates how to use DOM L3
    /// DOMBuilder, DOMBuilderFilter DOMWriter and other DOM L3 functionality
    /// to preparse, revalidate and safe document.
    /// </summary>
    public class DOM3 : DOMErrorHandler, LSParserFilter
    {
        /// <summary>Default namespaces support (true).</summary>
        protected internal static readonly bool DEFAULT_NAMESPACES = true;

        /// <summary>Default validation support (false).</summary>
        protected internal static readonly bool DEFAULT_VALIDATION = false;

        /// <summary>Default Schema validation support (false).</summary>
        protected internal static readonly bool DEFAULT_SCHEMA_VALIDATION = false;

        internal static LSParser builder;

        public static void Main(string[] argv)
        {

            if (argv.Length == 0) {
                PrintUsage();
                Environment.Exit(1);
            }


            try {

                // get DOM Implementation using DOM Registry
                // System.setProperty(DOMImplementationRegistry.PROPERTY,"org.apache.xerces.dom.DOMXSImplementationSourceImpl");
                DOMImplementationRegistry registry =
                    DOMImplementationRegistry.NewInstance();

                DOMImplementationLS impl =
                    (DOMImplementationLS)registry.GetDOMImplementation("LS");

                // create DOMBuilder
                builder = impl.CreateLSParser(DOMImplementationLSConstants.MODE_SYNCHRONOUS, null);

                DOMConfiguration config = builder.DomConfig;

                // create Error Handler
                DOMErrorHandler errorHandler = new DOM3();

                // create filter
                LSParserFilter filter = new DOM3();

                builder.Filter = filter;

                // set error handler
                config.SetParameter("error-handler", errorHandler);


                // set validation feature
                //config.setParameter("validate", Boolean.FALSE);
                config.SetParameter("validate",true);

                // set schema language
                config.SetParameter("schema-type", "http://www.w3.org/2001/XMLSchema");
                //config.setParameter("psvi",Boolean.TRUE);
                //config.setParameter("schema-type","http://www.w3.org/TR/REC-xml");

                // set schema location
                config.SetParameter("schema-location","personal.xsd");

                // parse document
                Console.Out.WriteLine("Parsing "+argv[0]+"...");
                Document doc = builder.ParseURI(argv[0]);

                // set error handler on the Document
                config = doc.DomConfig;

                config.SetParameter("error-handler", errorHandler);

                // set validation feature
                config.SetParameter("validate", true);
                config.SetParameter("schema-type", "http://www.w3.org/2001/XMLSchema");
                //config.setParameter("schema-type","http://www.w3.org/TR/REC-xml");
                config.SetParameter("schema-location","data/personal.xsd");

                // remove comments from the document
                config.SetParameter("comments", false);

                Console.Out.WriteLine("Normalizing document... ");
                doc.NormalizeDocument();


                // create DOMWriter
                LSSerializer domWriter = impl.CreateLSSerializer();

                Console.Out.WriteLine("Serializing document... ");
                config = domWriter.DomConfig;
                config.SetParameter("xml-declaration", false);
                //config.setParameter("validate",errorHandler);

                // serialize document to standard output
                //domWriter.writeNode(System.out, doc);
                LSOutput dOut = impl.CreateLSOutput();
                dOut.ByteStream = JavaSystem.Out; // PORT: Java passes System.out as the OutputStream
                domWriter.Write(doc,dOut);

            } catch ( Exception ex ) {
                ex.PrintStackTrace();
            }
        }

        private static void PrintUsage()
        {

            Console.Error.WriteLine("usage: java dom.DOM3 uri ...");
            Console.Error.WriteLine();
            Console.Error.WriteLine("NOTE: You can only validate DOM tree against XML Schemas.");
        }

        // printUsage()
        public virtual bool HandleError(DOMError error)
        {
            short severity = error.Severity;
            if (severity == DOMErrorConstants.SEVERITY_ERROR) {
                Console.Out.WriteLine("[dom3-error]: "+error.Message);
            }

            if (severity == DOMErrorConstants.SEVERITY_WARNING) {
                Console.Out.WriteLine("[dom3-warning]: "+error.Message);
            }
            return true;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSParserFilter.AcceptNode"/>
        public virtual short AcceptNode(Node enode)
        {
            return NodeFilterConstants.FILTER_ACCEPT;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSParserFilter.WhatToShow"/>
        public virtual int WhatToShow
        {
            get
            {
                return NodeFilterConstants.SHOW_ELEMENT;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.LSParserFilter.StartElement"/>
        public virtual short StartElement(Element elt)
        {
            return LSParserFilterConstants.FILTER_ACCEPT;
        }
    }
}
