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
// (jaxp/TypeInfoWriter.java, commit 12a1d295).

using System;
using System.Collections;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Jaxp
{
    /// <summary>
    /// Provides a trace of the schema type information for elements and
    /// attributes in an XML document. This demonstrates usage of the
    /// JAXP 1.3 Validation API, particuarly how to read type information
    /// from a TypeInfoProvider.
    /// </summary>
    public class TypeInfoWriter : DefaultHandler
    {
        //
        // Constants
        //
        
        // feature ids
        /// <summary>Schema full checking feature id (http://apache.org/xml/features/validation/schema-full-checking).</summary>
        protected internal static readonly string SCHEMA_FULL_CHECKING_FEATURE_ID = "http://apache.org/xml/features/validation/schema-full-checking";

        /// <summary>Honour all schema locations feature id (http://apache.org/xml/features/honour-all-schemaLocations).</summary>
        protected internal static readonly string HONOUR_ALL_SCHEMA_LOCATIONS_ID = "http://apache.org/xml/features/honour-all-schemaLocations";

        /// <summary>Validate schema annotations feature id (http://apache.org/xml/features/validate-annotations)</summary>
        protected internal static readonly string VALIDATE_ANNOTATIONS_ID = "http://apache.org/xml/features/validate-annotations";

        /// <summary>Generate synthetic schema annotations feature id (http://apache.org/xml/features/generate-synthetic-annotations).</summary>
        protected internal static readonly string GENERATE_SYNTHETIC_ANNOTATIONS_ID = "http://apache.org/xml/features/generate-synthetic-annotations";

        // default settings
        /// <summary>Default schema language (http://www.w3.org/2001/XMLSchema).</summary>
        protected internal const string DEFAULT_SCHEMA_LANGUAGE = XMLConstants.W3C_XML_SCHEMA_NS_URI;

        /// <summary>XSD 1.1 schema language (http://www.w3.org/XML/XMLSchema/v1.1).</summary>
        protected internal static readonly string XSD11_SCHEMA_LANGUAGE = "http://www.w3.org/XML/XMLSchema/v1.1";

        /// <summary>Default parser name (org.apache.xerces.parsers.SAXParser).</summary>
        protected internal const string DEFAULT_PARSER_NAME = "org.apache.xerces.parsers.SAXParser";

        /// <summary>Default schema full checking support (false).</summary>
        protected internal static readonly bool DEFAULT_SCHEMA_FULL_CHECKING = false;

        /// <summary>Default honour all schema locations (false).</summary>
        protected internal static readonly bool DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS = false;

        /// <summary>Default validate schema annotations (false).</summary>
        protected internal static readonly bool DEFAULT_VALIDATE_ANNOTATIONS = false;

        /// <summary>Default generate synthetic schema annotations (false).</summary>
        protected internal static readonly bool DEFAULT_GENERATE_SYNTHETIC_ANNOTATIONS = false;

        //
        // Data
        //
        /// <summary>TypeInfo provider.</summary>
        protected internal TypeInfoProvider fTypeInfoProvider;

        /// <summary>Print writer.</summary>
        protected internal TextWriter fOut;

        /// <summary>Indent level.</summary>
        protected internal int fIndent;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public TypeInfoWriter()
        {
        }

        //
        // ContentHandler and DocumentHandler methods
        //
        /// <summary>Set document locator.</summary>
        public override void SetDocumentLocator(Locator locator)
        {

            fIndent = 0;
            PrintIndent();
            fOut.Write("setDocumentLocator(");
            fOut.Write("systemId=");
            PrintQuotedString(locator.SystemId);
            fOut.Write(", publicId=");
            PrintQuotedString(locator.PublicId);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // setDocumentLocator(Locator)
        /// <summary>Start document.</summary>
        public override void StartDocument()
        {

            fIndent = 0;
            PrintIndent();
            fOut.WriteLine("startDocument()");
            fOut.Flush();
            fIndent++;
        }

        // startDocument()
        /// <summary>Start element.</summary>
        public override void StartElement(string uri, string localName, string qname, Attributes attributes)
        {

            TypeInfo type;
            PrintIndent();
            fOut.Write("startElement(");
            fOut.Write("name=");
            PrintQName(uri, localName);
            fOut.Write(',');
            fOut.Write("type=");
            if (fTypeInfoProvider != null && (type = fTypeInfoProvider.ElementTypeInfo) != null) {
                PrintQName(type.TypeNamespace, type.TypeName);
            }
            else {
                fOut.Write("null");
            }
            fOut.Write(',');
            fOut.Write("attributes=");
            if (attributes == null) {
                fOut.WriteLine("null");
            }
            else {
                fOut.Write('{');
                int length = attributes.Length;
                for (int i = 0; i < length; i++) {
                    if (i > 0) {
                        fOut.Write(',');
                    }
                    string attrURI = attributes.GetURI(i);
                    string attrLocalName = attributes.GetLocalName(i);
                    fOut.Write('{');
                    fOut.Write("name=");
                    PrintQName(attrURI, attrLocalName);
                    fOut.Write(',');
                    fOut.Write("type=");
                    if (fTypeInfoProvider != null && (type = fTypeInfoProvider.GetAttributeTypeInfo(i)) != null) {
                        PrintQName(type.TypeNamespace, type.TypeName);
                    }
                    else {
                        fOut.Write("null");
                    }
                    fOut.Write(',');
                    fOut.Write("id=");
                    fOut.Write(fTypeInfoProvider != null && fTypeInfoProvider.IsIdAttribute(i) ? "\"true\"" : "\"false\"");
                    fOut.Write(',');
                    fOut.Write("specified=");
                    fOut.Write(fTypeInfoProvider == null || fTypeInfoProvider.IsSpecified(i) ? "\"true\"" : "\"false\"");
                    fOut.Write('}');
                }
                fOut.Write('}');
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startElement(String,String,String,Attributes)
        /// <summary>End element.</summary>
        public override void EndElement(string uri, string localName, string qname)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endElement(");
            fOut.Write("name=");
            PrintQName(uri, localName);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // endElement(String,String,String)
        /// <summary>End document.</summary>
        public override void EndDocument()
        {
            fIndent--;
            PrintIndent();
            fOut.WriteLine("endDocument()");
            fOut.Flush();
        }

        // endDocument()
        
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
        // Public methods
        //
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
        
        //
        // Protected methods
        //
        /// <summary>Sets the TypeInfoProvider used by this writer.</summary>
        protected internal virtual void SetTypeInfoProvider(TypeInfoProvider provider)
        {
            fTypeInfoProvider = provider;
        }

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
        /// <summary>Prints the indent.</summary>
        protected internal virtual void PrintIndent()
        {
            for (int i = 0; i < fIndent; i++) {
                fOut.Write(' ');
            }
        }

        // printIndent()
        protected internal virtual void PrintQName(string uri, string localName)
        {
            if (uri != null && uri.Length > 0) {
                PrintQuotedString('{' + uri + "}" + localName);
                return;
            }
            PrintQuotedString(localName);
        }

        /// <summary>Print quoted string.</summary>
        protected internal virtual void PrintQuotedString(string s)
        {

            if (s == null) {
                fOut.Write("null");
                return;
            }
            fOut.Write('"');
            fOut.Write(s);
            fOut.Write('"');
        }

        // printQuotedString(String)
        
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
            XMLReader parser = null;
            ArrayList schemas = null;
            ArrayList instances = null;
            string schemaLanguage = DEFAULT_SCHEMA_LANGUAGE;
            bool schemaFullChecking = DEFAULT_SCHEMA_FULL_CHECKING;
            bool honourAllSchemaLocations = DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS;
            bool validateAnnotations = DEFAULT_VALIDATE_ANNOTATIONS;
            bool generateSyntheticAnnotations = DEFAULT_GENERATE_SYNTHETIC_ANNOTATIONS;

            // process arguments
            for (int i = 0; i < argv.Length; ++i) {
                string arg = argv[i];
                if (arg.StartsWith("-", StringComparison.Ordinal)) {
                    string option = arg.Substring(1);
                    if (option.Equals("l", StringComparison.Ordinal)) {
                        // get schema language name
                        if (++i == argv.Length) {
                            Console.Error.WriteLine("error: Missing argument to -l option.");
                        }
                        else {
                            schemaLanguage = argv[i];
                        }
                        continue;
                    }
                    if (option.Equals("xsd11", StringComparison.Ordinal)) {
                        schemaLanguage = XSD11_SCHEMA_LANGUAGE;
                        continue;
                    }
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
                        catch (Exception e) {
                            try {
                                Parser sax1Parser = ParserFactory.MakeParser(parserName);
                                parser = new ParserAdapter(sax1Parser);
                                Console.Error.WriteLine("warning: Features and properties not supported on SAX1 parsers.");
                            }
                            catch (Exception) {
                                parser = null;
                                Console.Error.WriteLine("error: Unable to instantiate parser ("+parserName+")");
                                e.PrintStackTrace(Console.Error);
                                Environment.Exit(1);
                            }
                        }
                        continue;
                    }
                    if (arg.Equals("-a", StringComparison.Ordinal)) {
                        // process -a: schema documents
                        if (schemas == null) {
                            schemas = new ArrayList();
                        }
                        while (i + 1 < argv.Length && !(arg = argv[i + 1]).StartsWith("-", StringComparison.Ordinal)) {
                            schemas.Add(arg);
                            ++i;
                        }
                        continue;
                    }
                    if (arg.Equals("-i", StringComparison.Ordinal)) {
                        // process -i: instance documents
                        if (instances == null) {
                            instances = new ArrayList();
                        }
                        while (i + 1 < argv.Length && !(arg = argv[i + 1]).StartsWith("-", StringComparison.Ordinal)) {
                            instances.Add(arg);
                            ++i;
                        }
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
                    if (option.EqualsIgnoreCase("ga")) {
                        generateSyntheticAnnotations = option.Equals("ga", StringComparison.Ordinal);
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

            // use default parser?
            if (parser == null) {
                // create parser
                try {
                    parser = XMLReaderFactory.CreateXMLReader(DEFAULT_PARSER_NAME);
                }
                catch (Exception e) {
                    Console.Error.WriteLine("error: Unable to instantiate parser ("+DEFAULT_PARSER_NAME+")");
                    e.PrintStackTrace(Console.Error);
                    Environment.Exit(1);
                }
            }

            try {
                // Create writer
                TypeInfoWriter writer = new TypeInfoWriter();
                writer.SetOutput(JavaSystem.Out, "UTF8"); // PORT: Java passes System.out as the OutputStream

                // Create SchemaFactory and configure
                SchemaFactory factory = SchemaFactory.NewInstance(schemaLanguage);
                factory.ErrorHandler = writer;

                try {
                    factory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, schemaFullChecking);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: SchemaFactory does not recognize feature ("+SCHEMA_FULL_CHECKING_FEATURE_ID+")");
                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: SchemaFactory does not support feature ("+SCHEMA_FULL_CHECKING_FEATURE_ID+")");
                }
                try {
                    factory.SetFeature(HONOUR_ALL_SCHEMA_LOCATIONS_ID, honourAllSchemaLocations);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: SchemaFactory does not recognize feature ("+HONOUR_ALL_SCHEMA_LOCATIONS_ID+")");
                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: SchemaFactory does not support feature ("+HONOUR_ALL_SCHEMA_LOCATIONS_ID+")");
                }
                try {
                    factory.SetFeature(VALIDATE_ANNOTATIONS_ID, validateAnnotations);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: SchemaFactory does not recognize feature ("+VALIDATE_ANNOTATIONS_ID+")");
                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: SchemaFactory does not support feature ("+VALIDATE_ANNOTATIONS_ID+")");
                }
                try {
                    factory.SetFeature(GENERATE_SYNTHETIC_ANNOTATIONS_ID, generateSyntheticAnnotations);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: SchemaFactory does not recognize feature ("+GENERATE_SYNTHETIC_ANNOTATIONS_ID+")");
                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: SchemaFactory does not support feature ("+GENERATE_SYNTHETIC_ANNOTATIONS_ID+")");
                }

                // Build Schema from sources
                Schema schema;
                if (schemas != null && schemas.Count > 0) {
                    int length = schemas.Count;
                    StreamSource[] sources = new StreamSource[length];
                    for (int j = 0; j < length; ++j) {
                        sources[j] = new StreamSource((string) schemas[j]);
                    }
                    schema = factory.NewSchema(sources);
                }
                else {
                    schema = factory.NewSchema();
                }

                // Setup validator and parser
                ValidatorHandler validator = schema.NewValidatorHandler();
                parser.ContentHandler = validator;
                if (validator is DTDHandler) {
                    parser.DTDHandler = (DTDHandler) validator;
                }
                parser.ErrorHandler = writer;
                validator.ContentHandler = writer;
                validator.ErrorHandler = writer;
                writer.SetTypeInfoProvider(validator.TypeInfoProvider);

                try {
                    validator.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, schemaFullChecking);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Validator does not recognize feature ("+SCHEMA_FULL_CHECKING_FEATURE_ID+")");
                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Validator does not support feature ("+SCHEMA_FULL_CHECKING_FEATURE_ID+")");
                }
                try {
                    validator.SetFeature(HONOUR_ALL_SCHEMA_LOCATIONS_ID, honourAllSchemaLocations);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Validator does not recognize feature ("+HONOUR_ALL_SCHEMA_LOCATIONS_ID+")");
                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Validator does not support feature ("+HONOUR_ALL_SCHEMA_LOCATIONS_ID+")");
                }
                try {
                    validator.SetFeature(VALIDATE_ANNOTATIONS_ID, validateAnnotations);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Validator does not recognize feature ("+VALIDATE_ANNOTATIONS_ID+")");
                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Validator does not support feature ("+VALIDATE_ANNOTATIONS_ID+")");
                }
                try {
                    validator.SetFeature(GENERATE_SYNTHETIC_ANNOTATIONS_ID, generateSyntheticAnnotations);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Validator does not recognize feature ("+GENERATE_SYNTHETIC_ANNOTATIONS_ID+")");
                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Validator does not support feature ("+GENERATE_SYNTHETIC_ANNOTATIONS_ID+")");
                }

                // Validate instance documents and print type information
                if (instances != null && instances.Count > 0) {
                    int length = instances.Count;
                    for (int j = 0; j < length; ++j) {
                        parser.Parse((string) instances[j]);
                    }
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
        /// <summary>Prints the usage.</summary>
        private static void PrintUsage()
        {

            Console.Error.WriteLine("usage: java jaxp.TypeInfoWriter (options) ...");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -l name     Select schema language by name.");
            Console.Error.WriteLine("  -p name     Select parser by name.");
            Console.Error.WriteLine("  -a uri ...  Provide a list of schema documents");
            Console.Error.WriteLine("  -i uri ...  Provide a list of instance documents to validate");
            Console.Error.WriteLine("  -f  | -F    Turn on/off Schema full checking.");
            Console.Error.WriteLine("              NOTE: Not supported by all schema factories and validators.");
            Console.Error.WriteLine("  -hs | -HS   Turn on/off honouring of all schema locations.");
            Console.Error.WriteLine("              NOTE: Not supported by all schema factories and validators.");
            Console.Error.WriteLine("  -va | -VA   Turn on/off validation of schema annotations.");
            Console.Error.WriteLine("              NOTE: Not supported by all schema factories and validators.");
            Console.Error.WriteLine("  -ga | -GA   Turn on/off generation of synthetic schema annotations.");
            Console.Error.WriteLine("              NOTE: Not supported by all schema factories and validators.");
            Console.Error.WriteLine("  -xsd11      Turn on XSD 1.1 support.");
            Console.Error.WriteLine("  -h          This help screen.");

            Console.Error.WriteLine();
            Console.Error.WriteLine("defaults:");
            Console.Error.WriteLine("  Schema language:                 " + DEFAULT_SCHEMA_LANGUAGE);
            Console.Error.WriteLine("  Parser:                          " + DEFAULT_PARSER_NAME);
            Console.Error.Write("  Schema full checking:            ");
            Console.Error.WriteLine(DEFAULT_SCHEMA_FULL_CHECKING ? "on" : "off");
            Console.Error.Write("  Honour all schema locations:     ");
            Console.Error.WriteLine(DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS ? "on" : "off");
            Console.Error.Write("  Validate annotations:            ");
            Console.Error.WriteLine(DEFAULT_VALIDATE_ANNOTATIONS ? "on" : "off");
            Console.Error.Write("  Generate synthetic annotations:  ");
            Console.Error.WriteLine(DEFAULT_GENERATE_SYNTHETIC_ANNOTATIONS ? "on" : "off");
        }

        // printUsage()
    }
}
