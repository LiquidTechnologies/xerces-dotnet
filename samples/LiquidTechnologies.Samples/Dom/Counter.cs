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
// (dom/Counter.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Dom
{
    /// <summary>
    /// A sample DOM counter. This sample program illustrates how to
    /// traverse a DOM tree in order to get information about the document.
    /// The output of this program shows the time and count of elements,
    /// attributes, ignorable whitespaces, and characters appearing in
    /// the document. Three times are shown: the parse time, the first
    /// traversal of the document, and the second traversal of the tree.
    ///
    /// This class is useful as a "poor-man's" performance tester to
    /// compare the speed and accuracy of various DOM parsers. However,
    /// it is important to note that the first parse time of a parser
    /// will include both VM class load time and parser initialization
    /// that would not be present in subsequent parses with the same
    /// file.
    ///
    /// <strong>Note:</strong> The results produced by this program
    /// should never be accepted as true performance measurements.
    /// </summary>
    public class Counter
    {
        //
        // Constants
        //
        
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

        /// <summary>Validate schema annotations feature id (http://apache.org/xml/features/validate-annotations).</summary>
        protected internal static readonly string VALIDATE_ANNOTATIONS_ID = "http://apache.org/xml/features/validate-annotations";

        /// <summary>Dynamic validation feature id (http://apache.org/xml/features/validation/dynamic).</summary>
        protected internal static readonly string DYNAMIC_VALIDATION_FEATURE_ID = "http://apache.org/xml/features/validation/dynamic";

        /// <summary>XInclude feature id (http://apache.org/xml/features/xinclude).</summary>
        protected internal static readonly string XINCLUDE_FEATURE_ID = "http://apache.org/xml/features/xinclude";

        /// <summary>XInclude fixup base URIs feature id (http://apache.org/xml/features/xinclude/fixup-base-uris).</summary>
        protected internal static readonly string XINCLUDE_FIXUP_BASE_URIS_FEATURE_ID = "http://apache.org/xml/features/xinclude/fixup-base-uris";

        /// <summary>XInclude fixup language feature id (http://apache.org/xml/features/xinclude/fixup-language).</summary>
        protected internal static readonly string XINCLUDE_FIXUP_LANGUAGE_FEATURE_ID = "http://apache.org/xml/features/xinclude/fixup-language";

        // default settings
        /// <summary>Default parser name (dom.wrappers.Xerces).</summary>
        protected internal const string DEFAULT_PARSER_NAME = "dom.wrappers.Xerces";

        /// <summary>Default repetition (1).</summary>
        protected internal const int DEFAULT_REPETITION = 1;

        /// <summary>Default namespaces support (true).</summary>
        protected internal static readonly bool DEFAULT_NAMESPACES = true;

        /// <summary>Default validation support (false).</summary>
        protected internal static readonly bool DEFAULT_VALIDATION = false;

        /// <summary>Default Schema validation support (false).</summary>
        protected internal static readonly bool DEFAULT_SCHEMA_VALIDATION = false;

        /// <summary>Default Schema full checking support (false).</summary>
        protected internal static readonly bool DEFAULT_SCHEMA_FULL_CHECKING = false;

        /// <summary>Default honour all schema locations (false).</summary>
        protected internal static readonly bool DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS = false;

        /// <summary>Default validate schema annotations (false).</summary>
        protected internal static readonly bool DEFAULT_VALIDATE_ANNOTATIONS = false;

        /// <summary>Default dynamic validation support (false).</summary>
        protected internal static readonly bool DEFAULT_DYNAMIC_VALIDATION = false;

        /// <summary>Default XInclude processing support (false).</summary>
        protected internal static readonly bool DEFAULT_XINCLUDE = false;

        /// <summary>Default XInclude fixup base URIs support (true).</summary>
        protected internal static readonly bool DEFAULT_XINCLUDE_FIXUP_BASE_URIS = true;

        /// <summary>Default XInclude fixup language support (true).</summary>
        protected internal static readonly bool DEFAULT_XINCLUDE_FIXUP_LANGUAGE = true;

        //
        // Data
        //
        /// <summary>Number of elements.</summary>
        protected internal long fElements;

        /// <summary>Number of attributes.</summary>
        protected internal long fAttributes;

        /// <summary>Number of characters.</summary>
        protected internal long fCharacters;

        /// <summary>Number of ignorable whitespace characters.</summary>
        protected internal long fIgnorableWhitespace;

        /// <summary>Document information.</summary>
        protected internal ParserWrapper.DocumentInfo fDocumentInfo;

        //
        // Public methods
        //
        /// <summary>Sets the parser wrapper.</summary>
        public virtual void SetDocumentInfo(ParserWrapper.DocumentInfo documentInfo)
        {
            fDocumentInfo = documentInfo;
        }

        // setDocumentInfo(ParserWrapper.DocumentInfo)
        /// <summary>Traverses the specified node, recursively.</summary>
        public virtual void Count(Node node)
        {

            // is there anything to do?
            if (node == null) {
                return;
            }

            int type = node.NodeType;
            switch (type) {
                case NodeConstants.DOCUMENT_NODE: {
                    fElements = 0;
                    fAttributes = 0;
                    fCharacters = 0;
                    fIgnorableWhitespace = 0;
                    Document document = (Document)node;
                    Count(document.DocumentElement);
                    break;
                }

                case NodeConstants.ELEMENT_NODE: {
                    fElements++;
                    NamedNodeMap attrs = node.Attributes;
                    if (attrs != null) {
                        fAttributes += attrs.Length;
                    }
                    // drop through to entity reference
                }

                    goto case NodeConstants.ENTITY_REFERENCE_NODE; // PORT: Java falls through
                case NodeConstants.ENTITY_REFERENCE_NODE: {
                    Node child = node.FirstChild;
                    while (child != null) {
                        Count(child);
                        child = child.NextSibling;
                    }
                    break;
                }

                case NodeConstants.CDATA_SECTION_NODE: {
                    fCharacters += ((Text)node).Length;
                    break;
                }

                case NodeConstants.TEXT_NODE: {
                    if (fDocumentInfo != null) {
                        Text text = (Text)node;
                        int length = text.Length;
                        if (fDocumentInfo.IsIgnorableWhitespace(text)) {
                            fIgnorableWhitespace += length;
                        }
                        else {
                            fCharacters += length;
                        }
                    }
                    break;
                }
            }
        }

        // count(Node)
        /// <summary>Prints the results.</summary>
        public virtual void PrintResults(TextWriter @out, string uri, long parse, long traverse1, long traverse2, int repetition)
        {

            // filename.xml: 631/200/100 ms (4 elems, 0 attrs, 78 spaces, 0 chars)
            @out.Write(uri);
            @out.Write(": ");
            if (repetition == 1) {
                @out.Write(parse);
            }
            else {
                @out.Write(parse);
                @out.Write('/');
                @out.Write(repetition);
                @out.Write('=');
                @out.Write(parse/repetition);
            }
            @out.Write(';');
            @out.Write(traverse1);
            @out.Write(';');
            @out.Write(traverse2);
            @out.Write(" ms (");
            @out.Write(fElements);
            @out.Write(" elems, ");
            @out.Write(fAttributes);
            @out.Write(" attrs, ");
            @out.Write(fIgnorableWhitespace);
            @out.Write(" spaces, ");
            @out.Write(fCharacters);
            @out.Write(" chars)");
            @out.WriteLine();
            @out.Flush();
        }

        // printResults(PrintWriter,String,long,long,long)
        
        //
        // MAIN
        //
        /// <summary>Main program entry point.</summary>
        public static void Main(string[] argv)
        {

            // is there anything to do?
            if (argv.Length == 0) {
                PrintUsage();
                Environment.Exit(1);
            }

            // variables
            Counter counter = new Counter();
            TextWriter @out = JavaWriters.PrintWriter(Console.Out);
            ParserWrapper parser = null;
            int repetition = DEFAULT_REPETITION;
            bool namespaces = DEFAULT_NAMESPACES;
            bool validation = DEFAULT_VALIDATION;
            bool schemaValidation = DEFAULT_SCHEMA_VALIDATION;
            bool schemaFullChecking = DEFAULT_SCHEMA_FULL_CHECKING;
            bool honourAllSchemaLocations = DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS;
            bool validateAnnotations = DEFAULT_VALIDATE_ANNOTATIONS;
            bool dynamicValidation = DEFAULT_DYNAMIC_VALIDATION;
            bool xincludeProcessing = DEFAULT_XINCLUDE;
            bool xincludeFixupBaseURIs = DEFAULT_XINCLUDE_FIXUP_BASE_URIS;
            bool xincludeFixupLanguage = DEFAULT_XINCLUDE_FIXUP_LANGUAGE;

            // process arguments
            for (int i = 0; i < argv.Length; i++) {
                string arg = argv[i];
                if (arg.StartsWith("-", StringComparison.Ordinal)) {
                    string option = arg.Substring(1);
                    if (option.Equals("p", StringComparison.Ordinal)) {
                        // get parser name
                        if (++i == argv.Length) {
                            Console.Error.WriteLine("error: Missing argument to -p option.");
                        }
                        string parserName = argv[i];

                        // create parser
                        try {
                            parser = (ParserWrapper)JavaClass.NewInstance(JavaClass.ForName(parserName));
                        }
                        catch (Exception) {
                            parser = null;
                            Console.Error.WriteLine("error: Unable to instantiate parser ("+parserName+")");
                        }
                        continue;
                    }
                    if (option.Equals("x", StringComparison.Ordinal)) {
                        if (++i == argv.Length) {
                            Console.Error.WriteLine("error: Missing argument to -x option.");
                            continue;
                        }
                        string number = argv[i];
                        try {
                            int value = JavaInteger.ParseInt(number);
                            if (value < 1) {
                                Console.Error.WriteLine("error: Repetition must be at least 1.");
                                continue;
                            }
                            repetition = value;
                        }
                        catch (FormatException) {
                            Console.Error.WriteLine("error: invalid number ("+number+").");
                        }
                        continue;
                    }
                    if (option.EqualsIgnoreCase("n")) {
                        namespaces = option.Equals("n", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("v")) {
                        validation = option.Equals("v", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("s")) {
                        schemaValidation = option.Equals("s", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("f")) {
                        schemaFullChecking = option.Equals("f", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("hs")) {
                        honourAllSchemaLocations = option.Equals("hs", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("va")) {
                        validateAnnotations = option.Equals("va", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("dv")) {
                        dynamicValidation = option.Equals("dv", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("xi")) {
                        xincludeProcessing = option.Equals("xi", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("xb")) {
                        xincludeFixupBaseURIs = option.Equals("xb", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("xl")) {
                        xincludeFixupLanguage = option.Equals("xl", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.Equals("h", StringComparison.Ordinal)) {
                        PrintUsage();
                        continue;
                    }
                }

                // use default parser?
                if (parser == null) {

                    // create parser
                    try {
                        parser = (ParserWrapper)JavaClass.NewInstance(JavaClass.ForName(DEFAULT_PARSER_NAME));
                    }
                    catch (Exception) {
                        Console.Error.WriteLine("error: Unable to instantiate parser ("+DEFAULT_PARSER_NAME+")");
                        continue;
                    }
                }

                // set parser features
                try {
                    parser.SetFeature(NAMESPACES_FEATURE_ID, namespaces);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+NAMESPACES_FEATURE_ID+")");
                }
                try {
                    parser.SetFeature(VALIDATION_FEATURE_ID, validation);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+VALIDATION_FEATURE_ID+")");
                }
                try {
                    parser.SetFeature(SCHEMA_VALIDATION_FEATURE_ID, schemaValidation);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+SCHEMA_VALIDATION_FEATURE_ID+")");
                }
                try {
                    parser.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, schemaFullChecking);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+SCHEMA_FULL_CHECKING_FEATURE_ID+")");
                }
                try {
                    parser.SetFeature(HONOUR_ALL_SCHEMA_LOCATIONS_ID, honourAllSchemaLocations);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+HONOUR_ALL_SCHEMA_LOCATIONS_ID+")");
                }
                try {
                    parser.SetFeature(VALIDATE_ANNOTATIONS_ID, validateAnnotations);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+VALIDATE_ANNOTATIONS_ID+")");
                }
                try {
                    parser.SetFeature(DYNAMIC_VALIDATION_FEATURE_ID, dynamicValidation);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+DYNAMIC_VALIDATION_FEATURE_ID+")");
                }
                try {
                    parser.SetFeature(XINCLUDE_FEATURE_ID, xincludeProcessing);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+XINCLUDE_FEATURE_ID+")");
                }
                try {
                    parser.SetFeature(XINCLUDE_FIXUP_BASE_URIS_FEATURE_ID, xincludeFixupBaseURIs);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+XINCLUDE_FIXUP_BASE_URIS_FEATURE_ID+")");
                }
                try {
                    parser.SetFeature(XINCLUDE_FIXUP_LANGUAGE_FEATURE_ID, xincludeFixupLanguage);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+XINCLUDE_FIXUP_LANGUAGE_FEATURE_ID+")");
                }

                // parse file
                try {
                    long beforeParse = JavaSystem.CurrentTimeMillis();
                    Document document = null;
                    for (int j = 0; j < repetition; j++) {
                        document = parser.Parse(arg);
                    }
                    long afterParse = JavaSystem.CurrentTimeMillis();
                    long parse = afterParse - beforeParse;

                    ParserWrapper.DocumentInfo documentInfo = parser.GetDocumentInfo();
                    counter.SetDocumentInfo(documentInfo);

                    long beforeTraverse1 = JavaSystem.CurrentTimeMillis();
                    counter.Count(document);
                    long afterTraverse1 = JavaSystem.CurrentTimeMillis();
                    long traverse1 = afterTraverse1 - beforeTraverse1;

                    long beforeTraverse2 = JavaSystem.CurrentTimeMillis();
                    counter.Count(document);
                    long afterTraverse2 = JavaSystem.CurrentTimeMillis();
                    long traverse2 = afterTraverse2 - beforeTraverse2;
                    counter.PrintResults(@out, arg, parse, traverse1, traverse2,
                                         repetition);
                }
                catch (SAXParseException) {
                    // ignore
                }
                catch (Exception e) {
                    Console.Error.WriteLine("error: Parse error occurred - "+e.Message);
                    Exception se = e;
                    if (e is SAXException) {
                        se = ((SAXException)e).Exception;
                    }
                    if (se != null)
                      se.PrintStackTrace(Console.Error);
                    else
                      e.PrintStackTrace(Console.Error);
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

            Console.Error.WriteLine("usage: java dom.Counter (options) uri ...");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -p name     Select parser by name.");
            Console.Error.WriteLine("  -x number   Select number of repetitions.");
            Console.Error.WriteLine("  -n  | -N    Turn on/off namespace processing.");
            Console.Error.WriteLine("  -v  | -V    Turn on/off validation.");
            Console.Error.WriteLine("  -s  | -S    Turn on/off Schema validation support.");
            Console.Error.WriteLine("              NOTE: Not supported by all parsers.");
            Console.Error.WriteLine("  -f  | -F    Turn on/off Schema full checking.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -hs | -HS   Turn on/off honouring of all schema locations.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -va | -VA   Turn on/off validation of schema annotations.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -dv | -DV   Turn on/off dynamic validation.");
            Console.Error.WriteLine("              NOTE: Not supported by all parsers.");
            Console.Error.WriteLine("  -xi | -XI   Turn on/off XInclude processing.");
            Console.Error.WriteLine("              NOTE: Not supported by all parsers.");
            Console.Error.WriteLine("  -xb | -XB   Turn on/off base URI fixup during XInclude processing.");
            Console.Error.WriteLine("              NOTE: Requires use of -xi and not supported by all parsers.");
            Console.Error.WriteLine("  -xl | -XL   Turn on/off language fixup during XInclude processing.");
            Console.Error.WriteLine("              NOTE: Requires use of -xi and not supported by all parsers.");
            Console.Error.WriteLine("  -h          This help screen.");
            Console.Error.WriteLine();

            Console.Error.WriteLine("defaults:");
            Console.Error.WriteLine("  Parser:     "+DEFAULT_PARSER_NAME);
            Console.Error.WriteLine("  Repetition: "+DEFAULT_REPETITION);
            Console.Error.Write("  Namespaces: ");
            Console.Error.WriteLine(DEFAULT_NAMESPACES ? "on" : "off");
            Console.Error.Write("  Validation: ");
            Console.Error.WriteLine(DEFAULT_VALIDATION ? "on" : "off");
            Console.Error.Write("  Schema:     ");
            Console.Error.WriteLine(DEFAULT_SCHEMA_VALIDATION ? "on" : "off");
            Console.Error.Write("  Schema full checking:            ");
            Console.Error.WriteLine(DEFAULT_SCHEMA_FULL_CHECKING ? "on" : "off");
            Console.Error.Write("  Honour all schema locations:     ");
            Console.Error.WriteLine(DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS ? "on" : "off");
            Console.Error.Write("  Validate annotations:            ");
            Console.Error.WriteLine(DEFAULT_VALIDATE_ANNOTATIONS ? "on" : "off");
            Console.Error.Write("  Dynamic:    ");
            Console.Error.WriteLine(DEFAULT_DYNAMIC_VALIDATION ? "on" : "off");
            Console.Error.Write("  XInclude:   ");
            Console.Error.WriteLine(DEFAULT_XINCLUDE ? "on" : "off");
            Console.Error.Write("  XInclude base URI fixup:  ");
            Console.Error.WriteLine(DEFAULT_XINCLUDE_FIXUP_BASE_URIS ? "on" : "off");
            Console.Error.Write("  XInclude language fixup:  ");
            Console.Error.WriteLine(DEFAULT_XINCLUDE_FIXUP_LANGUAGE ? "on" : "off");
        }

        // printUsage()
    }
}
