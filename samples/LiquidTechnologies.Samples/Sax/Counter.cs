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
// (sax/Counter.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Sax
{
    /// <summary>
    /// A sample SAX2 counter. This sample program illustrates how to
    /// register a SAX2 ContentHandler and receive the callbacks in
    /// order to print information about the document. The output of
    /// this program shows the time and count of elements, attributes,
    /// ignorable whitespaces, and characters appearing in the document.
    ///
    /// This class is useful as a "poor-man's" performance tester to
    /// compare the speed and accuracy of various SAX parsers. However,
    /// it is important to note that the first parse time of a parser
    /// will include both VM class load time and parser initialization
    /// that would not be present in subsequent parses with the same
    /// file.
    ///
    /// <strong>Note:</strong> The results produced by this program
    /// should never be accepted as true performance measurements.
    /// </summary>
    public class Counter : DefaultHandler
    {
        //
        // Constants
        //
        
        // feature ids
        /// <summary>Namespaces feature id (http://xml.org/sax/features/namespaces).</summary>
        protected internal static readonly string NAMESPACES_FEATURE_ID = "http://xml.org/sax/features/namespaces";

        /// <summary>Namespace prefixes feature id (http://xml.org/sax/features/namespace-prefixes).</summary>
        protected internal static readonly string NAMESPACE_PREFIXES_FEATURE_ID = "http://xml.org/sax/features/namespace-prefixes";

        /// <summary>Validation feature id (http://xml.org/sax/features/validation).</summary>
        protected internal static readonly string VALIDATION_FEATURE_ID = "http://xml.org/sax/features/validation";

        /// <summary>Schema validation feature id (http://apache.org/xml/features/validation/schema).</summary>
        protected internal static readonly string SCHEMA_VALIDATION_FEATURE_ID = "http://apache.org/xml/features/validation/schema";

        /// <summary>Schema full checking feature id (http://apache.org/xml/features/validation/schema-full-checking).</summary>
        protected internal static readonly string SCHEMA_FULL_CHECKING_FEATURE_ID = "http://apache.org/xml/features/validation/schema-full-checking";

        /// <summary>Honour all schema locations feature id (http://apache.org/xml/features/honour-all-schemaLocations).</summary>
        protected internal static readonly string HONOUR_ALL_SCHEMA_LOCATIONS_ID = "http://apache.org/xml/features/honour-all-schemaLocations";

        /// <summary>Validate schema annotations feature id (http://apache.org/xml/features/validate-annotations)</summary>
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
        /// <summary>Default parser name.</summary>
        protected internal const string DEFAULT_PARSER_NAME = "org.apache.xerces.parsers.SAXParser";

        /// <summary>Default repetition (1).</summary>
        protected internal const int DEFAULT_REPETITION = 1;

        /// <summary>Default namespaces support (true).</summary>
        protected internal static readonly bool DEFAULT_NAMESPACES = true;

        /// <summary>Default namespace prefixes (false).</summary>
        protected internal static readonly bool DEFAULT_NAMESPACE_PREFIXES = false;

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

        /// <summary>Default memory usage report (false).</summary>
        protected internal static readonly bool DEFAULT_MEMORY_USAGE = false;

        /// <summary>Default "tagginess" report (false).</summary>
        protected internal static readonly bool DEFAULT_TAGGINESS = false;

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

        /// <summary>Number of characters of tags.</summary>
        protected internal long fTagCharacters;

        /// <summary>Number of other content characters for the "tagginess" calculation.</summary>
        protected internal long fOtherCharacters;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public Counter()
        {
        }

        // <init>()
        
        //
        // Public methods
        //
        /// <summary>Prints the results.</summary>
        public virtual void PrintResults(TextWriter @out, string uri, long time, long memory, bool tagginess, int repetition)
        {

            // filename.xml: 631 ms (4 elems, 0 attrs, 78 spaces, 0 chars)
            @out.Write(uri);
            @out.Write(": ");
            if (repetition == 1) {
                @out.Write(time);
            }
            else {
                @out.Write(time);
                @out.Write('/');
                @out.Write(repetition);
                @out.Write('=');
                @out.Write(time/repetition);
            }
            @out.Write(" ms");
            if (memory != long.MinValue) {
                @out.Write(", ");
                @out.Write(memory);
                @out.Write(" bytes");
            }
            @out.Write(" (");
            @out.Write(fElements);
            @out.Write(" elems, ");
            @out.Write(fAttributes);
            @out.Write(" attrs, ");
            @out.Write(fIgnorableWhitespace);
            @out.Write(" spaces, ");
            @out.Write(fCharacters);
            @out.Write(" chars)");
            if (tagginess) {
                @out.Write(' ');
                long totalCharacters = fTagCharacters + fOtherCharacters
                                     + fCharacters + fIgnorableWhitespace;
                long tagValue = fTagCharacters * 100 / totalCharacters;
                @out.Write(tagValue);
                @out.Write("% tagginess");
            }
            @out.WriteLine();
            @out.Flush();
        }

        // printResults(PrintWriter,String,long)
        
        //
        // ContentHandler methods
        //
        /// <summary>Start document.</summary>
        public override void StartDocument()
        {

            fElements            = 0;
            fAttributes          = 0;
            fCharacters          = 0;
            fIgnorableWhitespace = 0;
            fTagCharacters       = 0;
        }

        // startDocument()
        /// <summary>Start element.</summary>
        public override void StartElement(string uri, string local, string raw, Attributes attrs)
        {

            fElements++;
            fTagCharacters++; // open angle bracket
            fTagCharacters += raw.Length;
            if (attrs != null) {
                int attrCount = attrs.Length;
                fAttributes += attrCount;
                for (int i = 0; i < attrCount; i++) {
                    fTagCharacters++; // space
                    fTagCharacters += attrs.GetQName(i).Length;
                    fTagCharacters++; // '='
                    fTagCharacters++; // open quote
                    fOtherCharacters += attrs.GetValue(i).Length;
                    fTagCharacters++; // close quote
                }
            }
            fTagCharacters++; // close angle bracket
        }

        // startElement(String,String,StringAttributes)
        /// <summary>Characters.</summary>
        public override void Characters(char[] ch, int start, int length)
        {

            fCharacters += length;
        }

        // characters(char[],int,int);
        /// <summary>Ignorable whitespace.</summary>
        public override void IgnorableWhitespace(char[] ch, int start, int length)
        {

            fIgnorableWhitespace += length;
        }

        // ignorableWhitespace(char[],int,int);
        /// <summary>Processing instruction.</summary>
        public override void ProcessingInstruction(string target, string data)
        {
            fTagCharacters += 2; // "<?"
            fTagCharacters += target.Length;
            if (data != null && data.Length > 0) {
                fTagCharacters++; // space
                fOtherCharacters += data.Length;
            }
            fTagCharacters += 2; // "?>"
        }

        // processingInstruction(String,String)
        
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
            //throw ex;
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
            if (ex == null) {
                Console.Out.WriteLine("!!!");
            }
            else {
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
        }

        // printError(String,SAXParseException)
        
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
            XMLReader parser = null;
            int repetition = DEFAULT_REPETITION;
            bool namespaces = DEFAULT_NAMESPACES;
            bool namespacePrefixes = DEFAULT_NAMESPACE_PREFIXES;
            bool validation = DEFAULT_VALIDATION;
            bool schemaValidation = DEFAULT_SCHEMA_VALIDATION;
            bool schemaFullChecking = DEFAULT_SCHEMA_FULL_CHECKING;
            bool honourAllSchemaLocations = DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS;
            bool validateAnnotations = DEFAULT_VALIDATE_ANNOTATIONS;
            bool dynamicValidation = DEFAULT_DYNAMIC_VALIDATION;
            bool xincludeProcessing = DEFAULT_XINCLUDE;
            bool xincludeFixupBaseURIs = DEFAULT_XINCLUDE_FIXUP_BASE_URIS;
            bool xincludeFixupLanguage = DEFAULT_XINCLUDE_FIXUP_LANGUAGE;
            bool memoryUsage = DEFAULT_MEMORY_USAGE;
            bool tagginess = DEFAULT_TAGGINESS;

            // process arguments
            for (int i = 0; i < argv.Length; i++) {
                string arg = argv[i];
                if (arg.StartsWith("-", StringComparison.Ordinal)) {
                    string option = arg.Substring(1);
                    if (option.Equals("p", StringComparison.Ordinal)) {
                        // get parser name
                        if (++i == argv.Length) {
                            Console.Error.WriteLine("error: Missing argument to -p option.");
                            continue;
                        }
                        string parserName = argv[i];

                        // create parser
                        try {
                            parser = XMLReaderFactory.CreateXMLReader(parserName);
                        }
                        catch (Exception) {
                            try {
                                Parser sax1Parser = ParserFactory.MakeParser(parserName);
                                parser = new ParserAdapter(sax1Parser);
                                Console.Error.WriteLine("warning: Features and properties not supported on SAX1 parsers.");
                            }
                            catch (Exception) {
                                parser = null;
                                Console.Error.WriteLine("error: Unable to instantiate parser ("+parserName+")");
                            }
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
                    if (option.EqualsIgnoreCase("np")) {
                        namespacePrefixes = option.Equals("np", StringComparison.Ordinal);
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
                    if (option.EqualsIgnoreCase("m")) {
                        memoryUsage = option.Equals("m", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("t")) {
                        tagginess = option.Equals("t", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.Equals("-rem", StringComparison.Ordinal)) {
                        if (++i == argv.Length) {
                            Console.Error.WriteLine("error: Missing argument to -# option.");
                            continue;
                        }
                        Console.Out.Write("# ");
                        Console.Out.WriteLine(argv[i]);
                        continue;
                    }
                    if (option.Equals("h", StringComparison.Ordinal)) {
                        PrintUsage();
                        continue;
                    }
                    Console.Error.WriteLine("error: unknown option ("+option+").");
                    continue;
                }

                // use default parser?
                if (parser == null) {

                    // create parser
                    try {
                        parser = XMLReaderFactory.CreateXMLReader(DEFAULT_PARSER_NAME);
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
                    parser.SetFeature(NAMESPACE_PREFIXES_FEATURE_ID, namespacePrefixes);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+NAMESPACE_PREFIXES_FEATURE_ID+")");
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
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Parser does not recognize feature ("+SCHEMA_VALIDATION_FEATURE_ID+")");

                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+SCHEMA_VALIDATION_FEATURE_ID+")");
                }
                try {
                    parser.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, schemaFullChecking);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Parser does not recognize feature ("+SCHEMA_FULL_CHECKING_FEATURE_ID+")");

                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+SCHEMA_FULL_CHECKING_FEATURE_ID+")");
                }
                try {
                    parser.SetFeature(HONOUR_ALL_SCHEMA_LOCATIONS_ID, honourAllSchemaLocations);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Parser does not recognize feature ("+HONOUR_ALL_SCHEMA_LOCATIONS_ID+")");
                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+HONOUR_ALL_SCHEMA_LOCATIONS_ID+")");
                }
                try {
                    parser.SetFeature(VALIDATE_ANNOTATIONS_ID, validateAnnotations);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Parser does not recognize feature ("+VALIDATE_ANNOTATIONS_ID+")");

                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+VALIDATE_ANNOTATIONS_ID+")");
                }
                try {
                    parser.SetFeature(DYNAMIC_VALIDATION_FEATURE_ID, dynamicValidation);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Parser does not recognize feature ("+DYNAMIC_VALIDATION_FEATURE_ID+")");

                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+DYNAMIC_VALIDATION_FEATURE_ID+")");
                }
                try {
                    parser.SetFeature(XINCLUDE_FEATURE_ID, xincludeProcessing);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Parser does not recognize feature ("+XINCLUDE_FEATURE_ID+")");

                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+XINCLUDE_FEATURE_ID+")");
                }
                try {
                    parser.SetFeature(XINCLUDE_FIXUP_BASE_URIS_FEATURE_ID, xincludeFixupBaseURIs);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Parser does not recognize feature ("+XINCLUDE_FIXUP_BASE_URIS_FEATURE_ID+")");

                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+XINCLUDE_FIXUP_BASE_URIS_FEATURE_ID+")");
                }
                try {
                    parser.SetFeature(XINCLUDE_FIXUP_LANGUAGE_FEATURE_ID, xincludeFixupLanguage);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Parser does not recognize feature ("+XINCLUDE_FIXUP_LANGUAGE_FEATURE_ID+")");

                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+XINCLUDE_FIXUP_LANGUAGE_FEATURE_ID+")");
                }

                // parse file
                parser.ContentHandler = counter;
                parser.ErrorHandler = counter;
                try {
                    long timeBefore = JavaSystem.CurrentTimeMillis();
                    long memoryBefore = JavaRuntime.GetRuntime().FreeMemory();
                    for (int j = 0; j < repetition; j++) {
                        parser.Parse(arg);
                    }
                    long memoryAfter = JavaRuntime.GetRuntime().FreeMemory();
                    long timeAfter = JavaSystem.CurrentTimeMillis();

                    long time = timeAfter - timeBefore;
                    long memory = memoryUsage
                                ? memoryBefore - memoryAfter : long.MinValue;
                    counter.PrintResults(@out, arg, time, memory, tagginess,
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

            Console.Error.WriteLine("usage: java sax.Counter (options) uri ...");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -p name     Select parser by name.");
            Console.Error.WriteLine("  -x number   Select number of repetitions.");
            Console.Error.WriteLine("  -n  | -N    Turn on/off namespace processing.");
            Console.Error.WriteLine("  -np | -NP   Turn on/off namespace prefixes.");
            Console.Error.WriteLine("              NOTE: Requires use of -n.");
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
            Console.Error.WriteLine("  -m  | -M    Turn on/off memory usage report");
            Console.Error.WriteLine("  -t  | -T    Turn on/off \"tagginess\" report.");
            Console.Error.WriteLine("  --rem text  Output user defined comment before next parse.");
            Console.Error.WriteLine("  -h          This help screen.");

            Console.Error.WriteLine();
            Console.Error.WriteLine("defaults:");
            Console.Error.WriteLine("  Parser:     "+DEFAULT_PARSER_NAME);
            Console.Error.WriteLine("  Repetition: "+DEFAULT_REPETITION);
            Console.Error.Write("  Namespaces: ");
            Console.Error.WriteLine(DEFAULT_NAMESPACES ? "on" : "off");
            Console.Error.Write("  Prefixes:   ");
            Console.Error.WriteLine(DEFAULT_NAMESPACE_PREFIXES ? "on" : "off");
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
            Console.Error.Write("  Memory:     ");
            Console.Error.WriteLine(DEFAULT_MEMORY_USAGE ? "on" : "off");
            Console.Error.Write("  Tagginess:  ");
            Console.Error.WriteLine(DEFAULT_TAGGINESS ? "on" : "off");

            Console.Error.WriteLine();
            Console.Error.WriteLine("notes:");
            Console.Error.WriteLine("  The speed and memory results from this program should NOT be used as the");
            Console.Error.WriteLine("  basis of parser performance comparison! Real analytical methods should be");
            Console.Error.WriteLine("  used. For better results, perform multiple document parses within the same");
            Console.Error.WriteLine("  virtual machine to remove class loading from parse time and memory usage.");
            Console.Error.WriteLine();
            Console.Error.WriteLine("  The \"tagginess\" measurement gives a rough estimate of the percentage of");
            Console.Error.WriteLine("  markup versus content in the XML document. The percent tagginess of a ");
            Console.Error.WriteLine("  document is equal to the minimum amount of tag characters required for ");
            Console.Error.WriteLine("  elements, attributes, and processing instructions divided by the total");
            Console.Error.WriteLine("  amount of characters (characters, ignorable whitespace, and tag characters)");
            Console.Error.WriteLine("  in the document.");
            Console.Error.WriteLine();
            Console.Error.WriteLine("  Not all features are supported by different parsers.");
        }

        // printUsage()
    }
}
