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
// (xni/Counter.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Samples.Xni
{
    /// <summary>
    /// A sample XNI counter. The output of this program shows the time
    /// and count of elements, attributes, ignorable whitespaces, and
    /// characters appearing in the document.
    ///
    /// This class is useful as a "poor-man's" performance tester to
    /// compare the speed and accuracy of various parser configurations.
    /// However, it is important to note that the first parse time of a
    /// parser will include both VM class load time and parser
    /// initialization that would not be present in subsequent parses
    /// with the same file.
    ///
    /// <strong>Note:</strong> The results produced by this program
    /// should never be accepted as true performance measurements.
    /// </summary>
    public class Counter : XMLDocumentParser, XMLErrorHandler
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

        // default settings
        /// <summary>Default parser configuration (org.apache.xerces.parsers.XIncludeAwareParserConfiguration).</summary>
        protected internal const string DEFAULT_PARSER_CONFIG = "org.apache.xerces.parsers.XIncludeAwareParserConfiguration";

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
        public Counter(XMLParserConfiguration configuration) : base(configuration)
        {

            fConfiguration.ErrorHandler = this;
        }

        // <init>(XMLParserConfiguration)
        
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
        public override void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {

            fElements            = 0;
            fAttributes          = 0;
            fCharacters          = 0;
            fIgnorableWhitespace = 0;
            fTagCharacters       = 0;
            fOtherCharacters     = 0;
        }

        // startDocument(XMLLocator,String, NamespaceContext, Augmentations)
        /// <summary>Start element.</summary>
        public override void StartElement(QName element, XMLAttributes attrs, Augmentations augs)
        {

            fElements++;
            fTagCharacters++; // open angle bracket
            fTagCharacters += element.rawname.Length;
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

        // startElement(QName,XMLAttributes)
        /// <summary>Empty element.</summary>
        public override void EmptyElement(QName element, XMLAttributes attrs, Augmentations augs)
        {

            fElements++;
            fTagCharacters++; // open angle bracket
            fTagCharacters += element.rawname.Length;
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
            fTagCharacters++; // forward slash
            fTagCharacters++; // close angle bracket
        }

        // startElement(QName,XMLAttributes)
        /// <summary>Characters.</summary>
        public override void Characters(XMLString text, Augmentations augs)
        {

            fCharacters += text.length;
        }

        // characters(XMLString);
        /// <summary>Ignorable whitespace.</summary>
        public override void IgnorableWhitespace(XMLString text, Augmentations augs)
        {

            fIgnorableWhitespace += text.length;
        }

        // ignorableWhitespace(XMLString);
        /// <summary>Processing instruction.</summary>
        public override void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
            fTagCharacters += 2; // "<?"
            fTagCharacters += target.Length;
            if (data.length > 0) {
                fTagCharacters++; // space
                fOtherCharacters += data.length;
            }
            fTagCharacters += 2; // "?>"
        }

        // processingInstruction(String,XMLString)
        
        //
        // XMLErrorHandler methods
        //
        /// <summary>Warning.</summary>
        public virtual void Warning(string domain, string key, XMLParseException ex)
        {
            PrintError("Warning", ex);
        }

        // warning(String,String,XMLParseException)
        /// <summary>Error.</summary>
        public virtual void Error(string domain, string key, XMLParseException ex)
        {
            PrintError("Error", ex);
        }

        // error(String,String,XMLParseException)
        /// <summary>Fatal error.</summary>
        public virtual void FatalError(string domain, string key, XMLParseException ex)
        {
            PrintError("Fatal Error", ex);
            throw ex;
        }

        // fatalError(String,String,XMLParseException)
        
        //
        // Protected methods
        //
        /// <summary>Prints the error message.</summary>
        protected internal virtual void PrintError(string type, XMLParseException ex)
        {

            Console.Error.Write("[");
            Console.Error.Write(type);
            Console.Error.Write("] ");
            string systemId = ex.ExpandedSystemId;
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

        // printError(String,XMLParseException)
        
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
            TextWriter @out = JavaWriters.PrintWriter(Console.Out);
            XMLDocumentParser parser = null;
            XMLParserConfiguration parserConfig = null;
            int repetition = DEFAULT_REPETITION;
            bool namespaces = DEFAULT_NAMESPACES;
            bool namespacePrefixes = DEFAULT_NAMESPACE_PREFIXES;
            bool validation = DEFAULT_VALIDATION;
            bool schemaValidation = DEFAULT_SCHEMA_VALIDATION;
            bool schemaFullChecking = DEFAULT_SCHEMA_FULL_CHECKING;
            bool honourAllSchemaLocations = DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS;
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
                            parserConfig = (XMLParserConfiguration)JavaClass.NewInstance(JavaClass.ForName(parserName)); // PORT: Java ObjectFactory.newInstance
                            parserConfig.AddRecognizedFeatures(new string[] {
                                NAMESPACE_PREFIXES_FEATURE_ID,
                            });
                            parser = null;
                        }
                        catch (Exception) {
                            parserConfig = null;
                            Console.Error.WriteLine("error: Unable to instantiate parser configuration ("+parserName+")");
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
                if (parserConfig == null) {

                    // create parser
                    try {
                        parserConfig = (XMLParserConfiguration)JavaClass.NewInstance(JavaClass.ForName(DEFAULT_PARSER_CONFIG)); // PORT: Java ObjectFactory.newInstance
                        parserConfig.AddRecognizedFeatures(new string[] {
                            NAMESPACE_PREFIXES_FEATURE_ID,
                        });
                    }
                    catch (Exception) {
                        Console.Error.WriteLine("error: Unable to instantiate parser configuration ("+DEFAULT_PARSER_CONFIG+")");
                        continue;
                    }
                }

                // set parser features
                if (parser == null) {
                    parser = new Counter(parserConfig);
                }
                try {
                    parserConfig.SetFeature(NAMESPACES_FEATURE_ID, namespaces);
                }
                catch (XMLConfigurationException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+NAMESPACES_FEATURE_ID+")");
                }
                try {
                    parserConfig.SetFeature(VALIDATION_FEATURE_ID, validation);
                }
                catch (XMLConfigurationException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+VALIDATION_FEATURE_ID+")");
                }
                try {
                    parserConfig.SetFeature(SCHEMA_VALIDATION_FEATURE_ID, schemaValidation);
                }
                catch (XMLConfigurationException e) {
                    if (e.Type == XMLConfigurationException.NOT_SUPPORTED) {
                        Console.Error.WriteLine("warning: Parser does not support feature ("+SCHEMA_VALIDATION_FEATURE_ID+")");
                    }
                }
                try {
                    parserConfig.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, schemaFullChecking);
                }
                catch (XMLConfigurationException e) {
                    if (e.Type == XMLConfigurationException.NOT_SUPPORTED) {
                        Console.Error.WriteLine("warning: Parser does not support feature ("+SCHEMA_FULL_CHECKING_FEATURE_ID+")");
                    }
                }
                try {
                    parserConfig.SetFeature(HONOUR_ALL_SCHEMA_LOCATIONS_ID, honourAllSchemaLocations);
                }
                catch (XMLConfigurationException e) {
                    if (e.Type == XMLConfigurationException.NOT_SUPPORTED) {
                        Console.Error.WriteLine("warning: Parser does not support feature ("+HONOUR_ALL_SCHEMA_LOCATIONS_ID+")");
                    }
                }

                // parse file
                try {
                    long timeBefore = JavaSystem.CurrentTimeMillis();
                    long memoryBefore = 0;
                    if(memoryUsage) {
                        GC.Collect(); // PORT: Java System.gc()
                        memoryBefore = JavaRuntime.GetRuntime().FreeMemory();
                    }
                    for (int j = 0; j < repetition; j++) {
                        parser.Parse(new XMLInputSource(null, arg, null));
                    }
                    long memory = long.MinValue;
                    if(memoryUsage) {
                        long memoryAfter = JavaRuntime.GetRuntime().FreeMemory();
                        memory = memoryBefore - memoryAfter;
                    }

                    long timeAfter = JavaSystem.CurrentTimeMillis();
                    long time = timeAfter - timeBefore;
                    ((Counter)parser).PrintResults(@out, arg, time,
                                                   memory, tagginess,
                                                   repetition);
                }
                catch (XMLParseException) {
                    // ignore
                }
                catch (Exception e) {
                    Console.Error.WriteLine("error: Parse error occurred - "+e.Message);
                    if (e is XNIException) {
                        e = ((XNIException)e).Exception;
                    }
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

            Console.Error.WriteLine("usage: java xni.Counter (options) uri ...");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -p name     Select parser configuration by name.");
            Console.Error.WriteLine("  -x number   Select number of repetitions.");
            Console.Error.WriteLine("  -n  | -N    Turn on/off namespace processing.");
            Console.Error.WriteLine("  -np | -NP   Turn on/off namespace prefixes.");
            Console.Error.WriteLine("              NOTE: Requires use of -n.");
            Console.Error.WriteLine("  -v  | -V    Turn on/off validation.");
            Console.Error.WriteLine("  -s  | -S    Turn on/off Schema validation support.");
            Console.Error.WriteLine("              NOTE: Not supported by all parser configurations.");
            Console.Error.WriteLine("  -f  | -F    Turn on/off Schema full checking.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -hs | -HS   Turn on/off honouring of all schema locations.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -m  | -M    Turn on/off memory usage report.");
            Console.Error.WriteLine("  -t  | -T    Turn on/off \"tagginess\" report.");
            Console.Error.WriteLine("  --rem text  Output user defined comment before next parse.");
            Console.Error.WriteLine("  -h          This help screen.");

            Console.Error.WriteLine();
            Console.Error.WriteLine("defaults:");
            Console.Error.WriteLine("  Config:     "+DEFAULT_PARSER_CONFIG);
            Console.Error.WriteLine("  Repetition: "+DEFAULT_REPETITION);
            Console.Error.Write("  Namespaces: ");
            Console.Error.WriteLine(DEFAULT_NAMESPACES ? "on" : "off");
            Console.Error.Write("  Prefixes:   ");
            Console.Error.WriteLine(DEFAULT_NAMESPACE_PREFIXES ? "on" : "off");
            Console.Error.Write("  Validation: ");
            Console.Error.WriteLine(DEFAULT_VALIDATION ? "on" : "off");
            Console.Error.Write("  Schema:     ");
            Console.Error.WriteLine(DEFAULT_SCHEMA_VALIDATION ? "on" : "off");
            Console.Error.Write("  Schema full checking:     ");
            Console.Error.WriteLine(DEFAULT_SCHEMA_FULL_CHECKING ? "on" : "off");
            Console.Error.Write("  Honour all schema locations:     ");
            Console.Error.WriteLine(DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS ? "on" : "off");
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
            Console.Error.WriteLine("  Not all features are supported by different parser configurations.");
        }

        // printUsage()
    }
}
