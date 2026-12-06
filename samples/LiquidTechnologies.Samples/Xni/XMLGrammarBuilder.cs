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
// (xni/XMLGrammarBuilder.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Samples.Xni
{
    /// <summary>
    /// This sample program illustrates how to use Xerces2's grammar
    /// preparsing and caching functionality.  It permits either DTD or
    /// Schema grammars to be parsed, and then allows instance documents to
    /// be validated with them.
    ///  Note that, for access to a grammar's contents (via Xerces's
    /// Schema Component model interfaces), slightly different methods need
    /// to be used.  Nonetheless, this should go some way to indicating how
    /// grammar preparsing and caching can be coupled in Xerces to achieve
    /// better performance.  It's also hoped this sample shows the way
    /// towards combining this functionality in a DOM or SAX context.
    /// </summary>
    public class XMLGrammarBuilder
    {
        //
        // Constants
        //
        
        // property IDs:
        /// <summary>Property identifier: symbol table.</summary>
        public static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: grammar pool.</summary>
        public static readonly string GRAMMAR_POOL = Constants.XERCES_PROPERTY_PREFIX + Constants.XMLGRAMMAR_POOL_PROPERTY;

        // feature ids
        /// <summary>Namespaces feature id (http://xml.org/sax/features/namespaces).</summary>
        protected internal static readonly string NAMESPACES_FEATURE_ID = "http://xml.org/sax/features/namespaces";

        /// <summary>Validation feature id (http://xml.org/sax/features/validation).</summary>
        protected internal static readonly string VALIDATION_FEATURE_ID = "http://xml.org/sax/features/validation";

        /// <summary>Schema validation feature id (http://apache.org/xml/features/validation/schema).</summary>
        protected internal static readonly string SCHEMA_VALIDATION_FEATURE_ID = "http://apache.org/xml/features/validation/schema";

        /// <summary>Schema full checking feature id (http://apache.org/xml/features/validation/schema-full-checking).</summary>
        protected internal static readonly string SCHEMA_FULL_CHECKING_FEATURE_ID = "http://apache.org/xml/features/validation/schema-full-checking";

        /// <summary>Honour all schema locations feature id (http://apache.org/xml/features/honour-all-schemaLocations).</summary>
        protected internal static readonly string HONOUR_ALL_SCHEMA_LOCATIONS_ID = "http://apache.org/xml/features/honour-all-schemaLocations";

        // a larg(ish) prime to use for a symbol table to be shared
        // among
        // potentially man parsers.  Start one as close to 2K (20
        // times larger than normal) and see what happens...
        public const int BIG_PRIME = 2039;

        // default settings
        /// <summary>Default Schema full checking support (false).</summary>
        protected internal static readonly bool DEFAULT_SCHEMA_FULL_CHECKING = false;

        /// <summary>Default honour all schema locations (false).</summary>
        protected internal static readonly bool DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS = false;

        //
        // MAIN
        //
        /// <summary>Main program entry point.</summary>
        public static void Main(string[] argv)
        {

            // too few parameters
            if (argv.Length < 2) {
                PrintUsage();
                Environment.Exit(1);
            }

            XMLParserConfiguration parserConfiguration = null;
            string arg = null;
            int i = 0;

            arg = argv[i];
            if (arg.Equals("-p", StringComparison.Ordinal)) {
                // get parser name
                i++;
                string parserName = argv[i];

                // create parser
                try {
                    parserConfiguration = (XMLParserConfiguration)JavaClass.NewInstance(JavaClass.ForName(parserName)); // PORT: Java ObjectFactory.newInstance
                }
                catch (Exception) {
                    parserConfiguration = null;
                    Console.Error.WriteLine("error: Unable to instantiate parser configuration ("+parserName+")");
                }
                i++;
            }
            arg = argv[i];
            // process -d
            ArrayList externalDTDs = null;
            if (arg.Equals("-d", StringComparison.Ordinal)) {
                externalDTDs= new ArrayList();
                i++;
                while (i < argv.Length && !(arg = argv[i]).StartsWith("-", StringComparison.Ordinal)) {
                    externalDTDs.Add(arg);
                    i++;
                }
                // has to be at least one dTD or schema , and there has to be other parameters
                if (externalDTDs.Count == 0) {
                    PrintUsage();
                    Environment.Exit(1);
                }
            }

            // process -f/F and -hs/HS
            ArrayList schemas = null;
            bool schemaFullChecking = DEFAULT_SCHEMA_FULL_CHECKING;
            bool honourAllSchemaLocations = DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS;
            if(i < argv.Length) {
                arg = argv[i];
                if (arg.Equals("-f", StringComparison.Ordinal)) {
                    schemaFullChecking = true;
                    i++;
                    arg = argv[i];
                }
                else if (arg.Equals("-F", StringComparison.Ordinal)) {
                    schemaFullChecking = false;
                    i++;
                    arg = argv[i];
                }
                if (arg.Equals("-hs", StringComparison.Ordinal)) {
                    honourAllSchemaLocations = true;
                    i++;
                    arg = argv[i];
                }
                else if (arg.Equals("-HS", StringComparison.Ordinal)) {
                    honourAllSchemaLocations = false;
                    i++;
                    arg = argv[i];
                }
                if (arg.Equals("-a", StringComparison.Ordinal)) {
                    if(externalDTDs != null) {
                        PrintUsage();
                        Environment.Exit(1);
                    }

                    // process -a: schema files

                    schemas= new ArrayList();
                    i++;
                    while (i < argv.Length && !(arg = argv[i]).StartsWith("-", StringComparison.Ordinal)) {
                        schemas.Add(arg);
                        i++;
                    }

                    // has to be at least one dTD or schema , and there has to be other parameters
                    if (schemas.Count == 0) {
                        PrintUsage();
                        Environment.Exit(1);
                    }
                }

            }
            // process -i: instance files, if any
            ArrayList ifiles = null;
            if (i < argv.Length) {
                if (!arg.Equals("-i", StringComparison.Ordinal)) {
                    PrintUsage();
                    Environment.Exit(1);
                }

                i++;
                ifiles = new ArrayList();
                while (i < argv.Length && !(arg = argv[i]).StartsWith("-", StringComparison.Ordinal)) {
                    ifiles.Add(arg);
                    i++;
                }

                // has to be at least one instance file, and there has to be no more
                // parameters
                if (ifiles.Count == 0 || i != argv.Length) {
                    PrintUsage();
                    Environment.Exit(1);
                }
            }

            // now we have all our arguments.  We only
            // need to parse the DTD's/schemas, put them
            // in a grammar pool, possibly instantiate an
            // appropriate configuration, and we're on our way.

            SymbolTable sym = new SymbolTable(BIG_PRIME);
            XMLGrammarPreparser preparser = new XMLGrammarPreparser(sym);
            XMLGrammarPoolImpl grammarPool = new XMLGrammarPoolImpl();
            bool isDTD = false;
            if(externalDTDs != null) {
                preparser.RegisterPreparser(XMLGrammarDescriptionConstants.XML_DTD, null);
                isDTD = true;
            } else if(schemas != null) {
                preparser.RegisterPreparser(XMLGrammarDescriptionConstants.XML_SCHEMA, null);
                isDTD = false;
            } else {
                Console.Error.WriteLine("No schema or DTD specified!");
                Environment.Exit(1);
            }
            preparser.SetProperty(GRAMMAR_POOL, grammarPool);
            preparser.SetFeature(NAMESPACES_FEATURE_ID, true);
            preparser.SetFeature(VALIDATION_FEATURE_ID, true);
            // note we can set schema features just in case...
            preparser.SetFeature(SCHEMA_VALIDATION_FEATURE_ID, true);
            preparser.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, schemaFullChecking);
            preparser.SetFeature(HONOUR_ALL_SCHEMA_LOCATIONS_ID, honourAllSchemaLocations);
            // parse the grammar...

            try {
                if(isDTD) {
                    for (i = 0; i < externalDTDs.Count; i++) {
                        Grammar g = preparser.PreparseGrammar(XMLGrammarDescriptionConstants.XML_DTD, StringToXIS((string)externalDTDs[i]));
                        // we don't really care about g; grammarPool will take care of everything.
                    }
                } else { // must be schemas!
                    for (i = 0; i < schemas.Count; i++) {
                        Grammar g = preparser.PreparseGrammar(XMLGrammarDescriptionConstants.XML_SCHEMA, StringToXIS((string)schemas[i]));
                        // we don't really care about g; grammarPool will take care of everything.
                    }
                }
            } catch (Exception e) {
                e.PrintStackTrace();
                Environment.Exit(1);
            }
            // Now we have a grammar pool and a SymbolTable; just
            // build a configuration and we're on our way!
            if (parserConfiguration == null) {
                parserConfiguration = new XIncludeAwareParserConfiguration(sym, grammarPool);
            }
            else {
                // set GrammarPool and SymbolTable...
                parserConfiguration.SetProperty(SYMBOL_TABLE, sym);
                parserConfiguration.SetProperty(GRAMMAR_POOL, grammarPool);
            }
            // now must reset features, unfortunately:
            try{
                parserConfiguration.SetFeature(NAMESPACES_FEATURE_ID, true);
                parserConfiguration.SetFeature(VALIDATION_FEATURE_ID, true);
                // now we can still do schema features just in case,
                // so long as it's our configuraiton......
                parserConfiguration.SetFeature(SCHEMA_VALIDATION_FEATURE_ID, true);
                parserConfiguration.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, schemaFullChecking);
                parserConfiguration.SetFeature(HONOUR_ALL_SCHEMA_LOCATIONS_ID, honourAllSchemaLocations);
            } catch (Exception e) {
                e.PrintStackTrace();
                Environment.Exit(1);
            }
            // then for each instance file, try to validate it
            if (ifiles != null) {
                try {
                    for (i = 0; i < ifiles.Count; i++) {
                        parserConfiguration.Parse(StringToXIS((string)ifiles[i]));
                    }
                } catch (Exception e) {
                    e.PrintStackTrace();
                    Environment.Exit(1);
                }
            }
        }

        // main(String[])
        
        //
        // Private static methods
        //
        /// <summary>Prints the usage.</summary>
        private static void PrintUsage()
        {

            Console.Error.WriteLine("usage: java xni.XMLGrammarBuilder [-p name] -d uri ... | [-f|-F] [-hs|-HS] -a uri ... [-i uri ...]");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -p name     Select parser configuration by name to use for instance validation");
            Console.Error.WriteLine("  -d          Grammars to preparse are DTD external subsets");
            Console.Error.WriteLine("  -f  | -F    Turn on/off Schema full checking (default "+
                    (DEFAULT_SCHEMA_FULL_CHECKING ? "on" : "off)"));
            Console.Error.WriteLine("  -hs | -HS   Turn on/off honouring of all schema locations (default "+
                    (DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS ? "on" : "off)"));
            Console.Error.WriteLine("  -a uri ...  Provide a list of schema documents");
            Console.Error.WriteLine("  -i uri ...  Provide a list of instance documents to validate");
            Console.Error.WriteLine();
            Console.Error.WriteLine("NOTE: Both -d and -a cannot be specified!");
        }

        // printUsage()
        private static XMLInputSource StringToXIS(string uri)
        {
            return new XMLInputSource(null, uri, null);
        }
    }
}
