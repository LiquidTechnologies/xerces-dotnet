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
// (jaxp/ParserAPIUsage.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Jaxp
{
    /// <summary>A sample which demonstrates usage of the JAXP 1.3 Parser API.</summary>
    public class ParserAPIUsage : DefaultHandler
    {
        // default settings
        /// <summary>Default API to use.</summary>
        protected internal const string DEFAULT_API_TO_USE = "sax";

        /// <summary>Default XInclude processing support (false).</summary>
        protected internal static readonly bool DEFAULT_XINCLUDE = false;

        /// <summary>Default secure processing support (false).</summary>
        protected internal static readonly bool DEFAULT_SECURE_PROCESSING = false;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public ParserAPIUsage()
        {
        }

        // <init>()
        
        //
        // ErrorHandler methods
        //
        /// <summary>Warning.</summary>
        public override void Warning(SAXParseException ex)
        {
            PrintError("Warning", ex);
        }

        // warning(SAXParseException)
        /// <summary>Error.</summary>
        public override void Error(SAXParseException ex)
        {
            PrintError("Error", ex);
        }

        // error(SAXParseException)
        /// <summary>Fatal error.</summary>
        public override void FatalError(SAXParseException ex)
        {
            PrintError("Fatal Error", ex);
            throw ex;
        }

        // fatalError(SAXParseException)
        
        //
        // Protected methods
        //
        /// <summary>Prints the error message.</summary>
        protected internal virtual void PrintError(string type, SAXParseException ex)
        {

            Console.Error.Write("[");
            Console.Error.Write(type);
            Console.Error.Write("] ");
            string systemId = ex.SystemId;
            if (systemId != null) {
                int index = systemId.LastIndexOf('/');
                if (index != -1)
                    systemId = systemId.Substring(index + 1);
                Console.Error.Write(systemId);
            }
            Console.Error.Write(':');
            Console.Error.Write(ex.LineNumber);
            Console.Error.Write(':');
            Console.Error.Write(ex.ColumnNumber);
            Console.Error.Write(": ");
            Console.Error.Write(ex.Message);
            Console.Error.WriteLine();
            Console.Error.Flush();
        }

        // printError(String,SAXParseException)
        public static void Main(string[] argv)
        {

            // is there anything to do?
            if (argv.Length == 0) {
                PrintUsage();
                Environment.Exit(1);
            }

            // variables
            ParserAPIUsage parserAPIUsage = new ParserAPIUsage();
            ArrayList schemas = null;
            string docURI = argv[argv.Length - 1];
            string apiToUse = DEFAULT_API_TO_USE;
            bool xincludeProcessing = DEFAULT_XINCLUDE;
            bool secureProcessing = DEFAULT_SECURE_PROCESSING;

            // process arguments
            for (int i = 0; i < argv.Length - 1; ++i) {
                string arg = argv[i];
                if (arg.StartsWith("-", StringComparison.Ordinal)) {
                    string option = arg.Substring(1);
                    if (arg.Equals("-a", StringComparison.Ordinal)) {
                        // process -a: schema documents
                        if (schemas == null) {
                            schemas = new ArrayList();
                        }
                        while (i + 1 < argv.Length - 1 && !(arg = argv[i + 1]).StartsWith("-", StringComparison.Ordinal)) {
                            schemas.Add(arg);
                            ++i;
                        }
                        continue;
                    }
                    if (arg.Equals("-api", StringComparison.Ordinal)) {
                        if (i + 1 < argv.Length - 1 && !(arg = argv[i + 1]).StartsWith("-", StringComparison.Ordinal)) {
                            if (arg.Equals("sax", StringComparison.Ordinal) || arg.Equals("dom", StringComparison.Ordinal)) {
                                apiToUse = arg;
                            }
                            else {
                                Console.Error.WriteLine("error: unknown source type ("+arg+").");
                            }
                        }
                        continue;
                    }
                    if (option.EqualsIgnoreCase("xi")) {
                        xincludeProcessing = option.Equals("xi", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("sp")) {
                        secureProcessing = option.Equals("sp", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.Equals("h", StringComparison.Ordinal)) {
                        PrintUsage();
                        continue;
                    }
                    Console.Error.WriteLine("error: unknown option ("+option+").");
                    continue;
                }
            }

            try {
                // Build Schema from sources if there are any
                Schema schema = null;
                if (schemas != null && schemas.Count > 0) {
                    SchemaFactory factory = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
                    factory.ErrorHandler = parserAPIUsage;
                    int length = schemas.Count;
                    StreamSource[] sources = new StreamSource[length];
                    for (int j = 0; j < length; ++j) {
                        sources[j] = new StreamSource((string) schemas[j]);
                    }
                    schema = factory.NewSchema(sources);
                }

                if ("dom".Equals(apiToUse, StringComparison.Ordinal)) {
                    // Create a DocumentBuilderFactory
                    DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
                    dbf.IsNamespaceAware = true;
                    dbf.IsXIncludeAware = xincludeProcessing;
                    dbf.Schema = schema;
                    dbf.SetFeature(XMLConstants.FEATURE_SECURE_PROCESSING, secureProcessing);

                    // Create a DocumentBuilder
                    DocumentBuilder db = dbf.NewDocumentBuilder();

                    // Parse, reset the parser and then parse again.
                    db.SetErrorHandler(parserAPIUsage);
                    db.Parse(docURI);
                    db.Reset();
                    db.SetErrorHandler(parserAPIUsage);
                    db.Parse(docURI);
                }
                // "sax".equals(apiToUse)
                else {
                    // Create a SAXParserFactory
                    SAXParserFactory spf = SAXParserFactory.NewInstance();
                    spf.IsNamespaceAware = true;
                    spf.IsXIncludeAware = xincludeProcessing;
                    spf.Schema = schema;
                    spf.SetFeature(XMLConstants.FEATURE_SECURE_PROCESSING, secureProcessing);

                    // Create a SAXParser
                    SAXParser sp = spf.NewSAXParser();

                    // Parse, reset the parser and then parse again.
                    sp.Parse(docURI, parserAPIUsage);
                    sp.Reset();
                    sp.Parse(docURI, parserAPIUsage);
                }
            }
            catch (SAXParseException) {
                // ignore
            }
            catch (Exception e) {
                Console.Error.WriteLine("error: Parse error occurred - "+e.Message);
                if (e is SAXException) {
                    Exception nested = ((SAXException)e).Exception;
                    if (nested != null) {
                        e = nested;
                    }
                }
                e.PrintStackTrace(Console.Error);
            }
        }

        // main(String[])
        
        //
        // Private static methods
        //
        private static void PrintUsage()
        {

            Console.Error.WriteLine("usage: java jaxp.ParserAPIUsage (options) uri");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -a uri ...      Provide a list of schema documents.");
            Console.Error.WriteLine("  -api (sax|dom)  Select API to use (sax|dom).");
            Console.Error.WriteLine("  -xi | -XI       Turn on/off XInclude processing.");
            Console.Error.WriteLine("  -sp | -SP       Turn on/off secure processing.");
            Console.Error.WriteLine("  -h              This help screen.");

            Console.Error.WriteLine();
            Console.Error.WriteLine("defaults:");
            Console.Error.WriteLine("  API to use:            " + DEFAULT_API_TO_USE);
            Console.Error.Write("  XInclude:              ");
            Console.Error.WriteLine(DEFAULT_XINCLUDE ? "on" : "off");
            Console.Error.Write("  Secure processing:     ");
            Console.Error.WriteLine(DEFAULT_SECURE_PROCESSING ? "on" : "off");
        }

        // printUsage()
    }
}
