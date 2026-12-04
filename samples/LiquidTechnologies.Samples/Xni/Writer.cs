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
// (xni/Writer.java, commit d1046958).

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
    /// A sample XNI writer. This sample program illustrates how to
    /// use the XNI XMLDocumentHandler callbacks in order to print a
    /// document that is parsed.
    /// </summary>
    public class Writer : XMLDocumentParser, XMLErrorHandler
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

        // default settings
        /// <summary>Default parser configuration (org.apache.xerces.parsers.XIncludeAwareParserConfiguration).</summary>
        protected internal const string DEFAULT_PARSER_CONFIG = "org.apache.xerces.parsers.XIncludeAwareParserConfiguration";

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

        /// <summary>Default canonical output (false).</summary>
        protected internal static readonly bool DEFAULT_CANONICAL = false;

        /// <summary>Default incremental mode (false).</summary>
        protected internal static readonly bool DEFAULT_INCREMENTAL = false;

        //
        // Data
        //
        /// <summary>Print writer.</summary>
        protected internal TextWriter fOut;

        /// <summary>Canonical output.</summary>
        protected internal bool fCanonical;

        /// <summary>Element depth.</summary>
        protected internal int fElementDepth;

        /// <summary>Seen root element.</summary>
        protected internal bool fSeenRootElement;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public Writer(XMLParserConfiguration configuration) : base(configuration)
        {

            fConfiguration.ErrorHandler = this;
        }

        // <init>(XMLParserConfiguration)
        
        //
        // Public methods
        //
        /// <summary>Sets whether output is canonical.</summary>
        public virtual void SetCanonical(bool canonical)
        {
            fCanonical = canonical;
        }

        // setCanonical(boolean)
        /// <summary>Sets the output stream for printing.</summary>
        public virtual void SetOutput(Stream stream, string encoding)
        {

            if (encoding == null) {
                encoding = "UTF8";
            }

            TextWriter writer = JavaWriters.OutputStreamWriter(stream, encoding);
            fOut = JavaWriters.PrintWriter(writer);
        }

        // setOutput(OutputStream,String)
        /// <summary>Sets the output writer.</summary>
        public virtual void SetOutput(TextWriter writer)
        {

            fOut = writer is TextWriter
                 ? (TextWriter)writer : JavaWriters.PrintWriter(writer);
        }

        // setOutput(java.io.Writer)
        
        //
        // XMLDocumentHandler methods
        //
        /// <summary>Start document.</summary>
        public override void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {

            fSeenRootElement = false;
            fElementDepth = 0;

            if (!fCanonical) {
                fOut.WriteLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
                fOut.Flush();
            }
        }

        // startDocument(XMLLocator,String,NamespaceContext, Augmentations)
        /// <summary>Start element.</summary>
        public override void StartElement(QName element, XMLAttributes attrs, Augmentations augs)
        {

            fSeenRootElement = true;
            fElementDepth++;
            fOut.Write('<');
            fOut.Write(element.rawname);
            if (attrs != null) {
                /***
                attrs = sortAttributes(attrs);
                /***/
                int len = attrs.Length;
                for (int i = 0; i < len; i++) {
                    fOut.Write(' ');
                    fOut.Write(attrs.GetQName(i));
                    fOut.Write("=\"");
                    NormalizeAndPrint(attrs.GetValue(i));
                    fOut.Write('"');
                }
            }
            fOut.Write('>');
            fOut.Flush();
        }

        // startElement(QName,XMLAttributes,Augmentations)
        /// <summary>Empty element.</summary>
        public override void EmptyElement(QName element, XMLAttributes attrs, Augmentations augs)
        {

            fSeenRootElement = true;
            fElementDepth++;
            fOut.Write('<');
            fOut.Write(element.rawname);
            if (attrs != null) {
                /***
                attrs = sortAttributes(attrs);
                /***/
                int len = attrs.Length;
                for (int i = 0; i < len; i++) {
                    fOut.Write(' ');
                    fOut.Write(attrs.GetQName(i));
                    fOut.Write("=\"");
                    NormalizeAndPrint(attrs.GetValue(i));
                    fOut.Write('"');
                }
            }
            fOut.Write("/>");
            fOut.Flush();
        }

        // emptyElement(QName,XMLAttributes,Augmentations)
        /// <summary>Processing instruction.</summary>
        public override void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {

            if (fSeenRootElement) {
                fOut.Write('\n');
            }
            fOut.Write("<?");
            fOut.Write(target);
            if (data != null && data.length > 0) {
                fOut.Write(' ');
                fOut.Write(data.ToString());
            }
            fOut.Write("?>");
            if (!fSeenRootElement) {
                fOut.Write('\n');
            }
            fOut.Flush();
        }

        // processingInstruction(String,XMLString,Augmentations)
        /// <summary>Comment.</summary>
        public override void Comment(XMLString text, Augmentations augs)
        {
            if (!fCanonical) {
                if (fSeenRootElement && fElementDepth == 0) {
                    fOut.Write('\n');
                }
                fOut.Write("<!--");
                fOut.Write(text.ToString());
                fOut.Write("-->");
                if (!fSeenRootElement) {
                    fOut.Write('\n');
                }
                fOut.Flush();
            }
        }

        // comment(XMLString,Augmentations)
        /// <summary>Characters.</summary>
        public override void Characters(XMLString text, Augmentations augs)
        {

            NormalizeAndPrint(text);
            //fOut.println("one call...");
            fOut.Flush();
        }

        // characters(XMLString,Augmentations)
        /// <summary>Ignorable whitespace.</summary>
        public override void IgnorableWhitespace(XMLString text, Augmentations augs)
        {

            Characters(text, augs);
            fOut.Flush();
        }

        // ignorableWhitespace(XMLString,Augmentations)
        /// <summary>End element.</summary>
        public override void EndElement(QName element, Augmentations augs)
        {

            fElementDepth--;
            fOut.Write("</");
            fOut.Write(element.rawname);
            fOut.Write('>');
            fOut.Flush();
        }

        // endElement(QName,Augmentations)
        /// <summary>Start CDATA section.</summary>
        public override void StartCDATA(Augmentations augs)
        {
        }

        // startCDATA(Augmentations)
        /// <summary>End CDATA section.</summary>
        public override void EndCDATA(Augmentations augs)
        {
        }

        // endCDATA(Augmentations)
        
        //
        // XMLDTDHandler methods
        //
        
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
        
        /** Returns a sorted list of attributes. */
        /***
        protected XMLAttributes sortAttributes(XMLAttributes attrs) {
        
        XMLAttributesImpl attributes = new XMLAttributesImpl();
        
        int len = (attrs != null) ? attrs.getLength() : 0;
        for (int i = 0; i < len; i++) {
        String name = attrs.getQName(i);
        int count = attributes.getLength();
        int j = 0;
        while (j < count) {
        if (name.compareTo(attributes.getQName(j)) < 0) {
        break;
        }
        j++;
        }
        attributes.insertAttributeAt(j, name, attrs.getType(i),
        attrs.getValue(i));
        }
        
        return attributes;
        
        } // sortAttributes(XMLAttributeList):XMLAttributeList
        /***/
        /// <summary>Normalizes and prints the given string.</summary>
        protected internal virtual void NormalizeAndPrint(string s)
        {

            int len = (s != null) ? s.Length : 0;
            for (int i = 0; i < len; i++) {
                char c = s[i];
                NormalizeAndPrint(c);
            }
        }

        // normalizeAndPrint(String)
        /// <summary>Normalizes and prints the given array of characters.</summary>
        protected internal virtual void NormalizeAndPrint(XMLString text)
        {
            for (int i = 0; i < text.length; i++) {
                NormalizeAndPrint(text.ch[text.offset + i]);
            }
        }

        // normalizeAndPrint(XMLString)
        /// <summary>Normalizes and print the given character.</summary>
        protected internal virtual void NormalizeAndPrint(char c)
        {

            switch (c) {
                case '<': {
                    fOut.Write("&lt;");
                    break;
                }
                case '>': {
                    fOut.Write("&gt;");
                    break;
                }
                case '&': {
                    fOut.Write("&amp;");
                    break;
                }
                case '"': {
                    fOut.Write("&quot;");
                    break;
                }
                case '\r':
                case '\n': {
                    if (fCanonical) {
                        fOut.Write("&#");
                        fOut.Write(JavaInteger.ToString(c));
                        fOut.Write(';');
                        break;
                    }
                    // else, default print char
                }
                    goto default; // PORT: Java falls through
                default: {
                    fOut.Write(c);
                }
                    break; // PORT: Java falls out of the switch
            }
        }

        // normalizeAndPrint(char)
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
        // Main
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
            Writer writer = null;
            XMLParserConfiguration parserConfig = null;
            bool namespaces = DEFAULT_NAMESPACES;
            bool validation = DEFAULT_VALIDATION;
            bool schemaValidation = DEFAULT_SCHEMA_VALIDATION;
            bool schemaFullChecking = DEFAULT_SCHEMA_FULL_CHECKING;
            bool honourAllSchemaLocations = DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS;
            bool canonical = DEFAULT_CANONICAL;
            bool incremental = DEFAULT_INCREMENTAL;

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
                            parserConfig = (XMLParserConfiguration)JavaClass.NewInstance(JavaClass.ForName(parserName)); // PORT: Java ObjectFactory.newInstance
                            /***
                            parserConfig.addRecognizedFeatures(new String[] {
                                NAMESPACE_PREFIXES_FEATURE_ID,
                            });
                            /***/
                            writer = null;
                        }
                        catch (Exception e) {
                            parserConfig = null;
                            Console.Error.WriteLine("error: Unable to instantiate parser configuration ("+parserName+")");
                            e.PrintStackTrace(Console.Error);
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
                    if (option.EqualsIgnoreCase("c")) {
                        canonical = option.Equals("c", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("i")) {
                        incremental = option.Equals("i", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.Equals("h", StringComparison.Ordinal)) {
                        PrintUsage();
                        continue;
                    }
                }

                // use default parser?
                if (parserConfig == null) {

                    // create parser
                    try {
                        parserConfig = (XMLParserConfiguration)JavaClass.NewInstance(JavaClass.ForName(DEFAULT_PARSER_CONFIG)); // PORT: Java ObjectFactory.newInstance
                        /***
                        parserConfig.addRecognizedFeatures(new String[] {
                            NAMESPACE_PREFIXES_FEATURE_ID,
                        });
                        /***/
                    }
                    catch (Exception e) {
                        Console.Error.WriteLine("error: Unable to instantiate parser configuration ("+DEFAULT_PARSER_CONFIG+")");
                        e.PrintStackTrace(Console.Error);
                        continue;
                    }
                }

                // set parser features
                if (writer == null) {
                    writer = new Writer(parserConfig);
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
                    writer.SetOutput(JavaSystem.Out, "UTF8"); // PORT: Java passes System.out as the OutputStream
                }
                catch (ArgumentException) {
                    Console.Error.WriteLine("error: Unable to set output. Exiting.");
                    Environment.Exit(1);
                }
                writer.SetCanonical(canonical);
                try {
                    if (incremental && parserConfig is XMLPullParserConfiguration) {
                        XMLPullParserConfiguration pullParserConfig = (XMLPullParserConfiguration)parserConfig;
                        pullParserConfig.SetInputSource(new XMLInputSource(null, arg, null));
                        #pragma warning disable CS0219 // PORT: assigned but never used in the Java source too
                        int step = 1;
                        #pragma warning restore CS0219
                        do {
                            //System.err.println("# step "+step++);
                        } while (pullParserConfig.Parse(false));
                    }
                    else {
                        writer.Parse(new XMLInputSource(null, arg, null));
                    }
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

            Console.Error.WriteLine("usage: java sax.Writer (options) uri ...");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -p name     Select parser configuration by name.");
            Console.Error.WriteLine("  -n | -N     Turn on/off namespace processing.");
            Console.Error.WriteLine("  -v | -V     Turn on/off validation.");
            Console.Error.WriteLine("  -s | -S     Turn on/off Schema validation support.");
            Console.Error.WriteLine("              NOTE: Not supported by all parsers.");
            Console.Error.WriteLine("  -f  | -F    Turn on/off Schema full checking.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -hs | -HS   Turn on/off honouring of all schema locations.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            /***
            System.err.println("  -c | -C     Turn on/off Canonical XML output.");
            System.err.println("              NOTE: This is not W3C canonical output.");
            /***/
            Console.Error.WriteLine("  -i | -I     Incremental mode.");
            Console.Error.WriteLine("              NOTE: This feature only works if the configuration used");
            Console.Error.WriteLine("                    implements XMLPullParserConfiguration.");
            Console.Error.WriteLine("  -h          This help screen.");
            Console.Error.WriteLine();

            Console.Error.WriteLine("defaults:");
            Console.Error.WriteLine("  Config:     "+DEFAULT_PARSER_CONFIG);
            Console.Error.Write("  Namespaces: ");
            Console.Error.WriteLine(DEFAULT_NAMESPACES ? "on" : "off");
            Console.Error.Write("  Validation: ");
            Console.Error.WriteLine(DEFAULT_VALIDATION ? "on" : "off");
            Console.Error.Write("  Schema:     ");
            Console.Error.WriteLine(DEFAULT_SCHEMA_VALIDATION ? "on" : "off");
            Console.Error.Write("  Schema full checking:     ");
            Console.Error.WriteLine(DEFAULT_SCHEMA_FULL_CHECKING ? "on" : "off");
            Console.Error.Write("  Honour all schema locations:     ");
            Console.Error.WriteLine(DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS ? "on" : "off");
            /***
            System.err.print("  Canonical:  ");
            System.err.println(DEFAULT_CANONICAL ? "on" : "off");
            /***/
            Console.Error.Write("  Incremental:  ");
            Console.Error.WriteLine(DEFAULT_INCREMENTAL ? "on" : "off");
        }

        // printUsage()
    }
}
