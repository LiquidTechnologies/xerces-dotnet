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
// (socket/DelayedInput.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Socket
{
    /// <summary>
    /// This sample delays the input to the SAX parser to simulate reading data
    /// from a socket where data is not always immediately available. An XML
    /// parser should be able to parse the input and perform the necessary
    /// callbacks as data becomes available. So this is a good way to test
    /// any parser that implements the SAX2 <c>XMLReader</c> interface
    /// to see if it can parse data as it arrives.
    ///
    /// <strong>Note:</strong> This sample uses NSGMLS-like output of elements
    /// and attributes interspersed with information about how many bytes are
    /// being read at a time.
    /// </summary>
    public class DelayedInput : DefaultHandler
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

        // default settings
        /// <summary>Default parser name.</summary>
        protected internal const string DEFAULT_PARSER_NAME = "org.apache.xerces.parsers.SAXParser";

        /// <summary>Default namespaces support (true).</summary>
        protected internal static readonly bool DEFAULT_NAMESPACES = true;

        /// <summary>Default validation support (false).</summary>
        protected internal static readonly bool DEFAULT_VALIDATION = false;

        /// <summary>Default Schema validation support (false).</summary>
        protected internal static readonly bool DEFAULT_SCHEMA_VALIDATION = false;

        /// <summary>Default Schema full checking support (false).</summary>
        protected internal static readonly bool DEFAULT_SCHEMA_FULL_CHECKING = false;

        //
        // Data
        //
        /// <summary>Print writer.</summary>
        protected internal TextWriter fOut;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public DelayedInput()
        {
        }

        // <init>()
        
        //
        // ContentHandler methods
        //
        /// <summary>Start element.</summary>
        public override void StartElement(string uri, string localpart, string rawname, Attributes attrs)
        {

            Console.Out.WriteLine("("+rawname);
            int length = attrs != null ? attrs.Length : 0;
            for (int i = 0; i < length; i++) {
                Console.Out.WriteLine("A"+attrs.GetQName(i)+' '+attrs.GetValue(i));
            }
        }

        // startElement(String,String,String,Attributes)
        /// <summary>End element.</summary>
        public override void EndElement(string uri, string localpart, string rawname)
        {
            Console.Out.WriteLine(")"+rawname);
        }

        // endElement(String,String,String)
        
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
        
        //
        // Classes
        //
        /// <summary>
        /// Delayed input stream filter. This class will limit block reads to a small
        /// number of bytes (suitable for display on a standard 80 column terminal)
        /// pausing in small increments, randomly. This lets you can verify that the
        /// parser can parse the input and make the appropriate callbacks as the
        /// data arrives.
        /// </summary>
        internal class DelayedInputStream : JavaFilterInputStream
        {
            //
            // Data
            //
            /// <summary>Random number generator.</summary>
            private Random fRandom = new Random(unchecked((int)JavaSystem.CurrentTimeMillis())); // PORT: Java long seed

            //
            // Constructors
            //
            /// <summary>Constructs a delayed input stream from the specified input stream.</summary>
            public DelayedInputStream(Stream @in) : base(@in)
            {
            }

            // <init>(InputStream)
            
            //
            // InputStream methods
            //
            /// <summary>Performs a delayed block read.</summary>
            public override int Read(byte[] buffer, int offset, int length)
            {

                // keep read small enough for display
                if (length > 48) {
                    length = 48;
                }
                int count = 0;

                // read bytes and pause
                long before = JavaSystem.CurrentTimeMillis();
                count = @in.Read(buffer, offset, length);
                try {
                    System.Threading.Thread.Sleep(Math.Abs(fRandom.Next()) % 2000);
                }
                catch (System.Threading.ThreadInterruptedException e) {
                    e.PrintStackTrace(Console.Error);
                }
                long after = JavaSystem.CurrentTimeMillis();

                // print output
                Console.Out.Write("read "+count+" bytes in "+(after-before)+" ms: ");
                PrintBuffer(buffer, offset, count);
                Console.Out.WriteLine();

                // return number of characters read
                return count;
            }

            // read(byte[],int,int):int
            
            //
            // Private methods
            //
            /// <summary>Prints the specified buffer.</summary>
            private void PrintBuffer(byte[] buffer, int offset, int length)
            {

                // is there anything to do?
                if (length <= 0) {
                    Console.Out.Write("no data read");
                    return;
                }

                // print buffer
                Console.Out.Write('[');
                for (int i = 0; i < length; i++) {
                    switch ((char)buffer[offset + i]) {
                        case '\r': {
                            Console.Out.Write("\\r");
                            break;
                        }
                        case '\n': {
                            Console.Out.Write("\\n");
                            break;
                        }
                        default: {
                            Console.Out.Write((char)buffer[offset + i]);
                        }
                            break; // PORT: Java falls out of the switch
                    }
                }
                Console.Out.Write(']');
            }

            // printBuffer(byte[],int,int)
        }

        // class DelayedInputStream
        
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
            DefaultHandler handler = new DelayedInput();
            XMLReader parser = null;
            bool namespaces = DEFAULT_NAMESPACES;
            bool validation = DEFAULT_VALIDATION;
            bool schemaValidation = DEFAULT_SCHEMA_VALIDATION;
            bool schemaFullChecking = DEFAULT_SCHEMA_FULL_CHECKING;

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
                                Console.Error.WriteLine("error: Unable to instantiate parser ("+DEFAULT_PARSER_NAME+")");
                            }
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
                    if (option.Equals("h", StringComparison.Ordinal)) {
                        PrintUsage();
                        continue;
                    }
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

                // parse file
                parser.ContentHandler = handler;
                parser.ErrorHandler = handler;
                try {
                    Console.Out.WriteLine("# filename: "+arg);
                    Stream stream = new DelayedInputStream(new FileStream(arg, FileMode.Open, FileAccess.Read)); // PORT: Java FileInputStream
                    InputSource source = new InputSource(stream);
                    source.SystemId = arg;
                    parser.Parse(source);
                }
                catch (SAXParseException) {
                    // ignore
                }
                catch (Exception e) {
                    Console.Error.WriteLine("error: Parse error occurred - "+e.Message);
                    if (e is SAXException) {
                        e = ((SAXException)e).Exception;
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

            Console.Error.WriteLine("usage: java socket.DelayedInput (options) filename ...");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -p name  Select parser by name.");
            Console.Error.WriteLine("  -n | -N  Turn on/off namespace processing.");
            Console.Error.WriteLine("  -v | -V  Turn on/off validation.");
            Console.Error.WriteLine("  -s | -S  Turn on/off Schema validation support.");
            Console.Error.WriteLine("           NOTE: Not supported by all parsers.");
            Console.Error.WriteLine("  -f  | -F Turn on/off Schema full checking.");
            Console.Error.WriteLine("           NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -h       This help screen.");
            Console.Error.WriteLine();

            Console.Error.WriteLine("defaults:");
            Console.Error.WriteLine("  Parser:     "+DEFAULT_PARSER_NAME);
            Console.Error.Write("  Namespaces: ");
            Console.Error.WriteLine(DEFAULT_NAMESPACES ? "on" : "off");
            Console.Error.Write("  Validation: ");
            Console.Error.WriteLine(DEFAULT_VALIDATION ? "on" : "off");
            Console.Error.Write("  Schema:     ");
            Console.Error.WriteLine(DEFAULT_SCHEMA_VALIDATION ? "on" : "off");
            Console.Error.Write("  Schema full checking:     ");
            Console.Error.WriteLine(DEFAULT_SCHEMA_FULL_CHECKING ? "on" : "off");
        }

        // printUsage()
    }
}
