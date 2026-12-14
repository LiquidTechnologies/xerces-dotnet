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
// (jaxp/SourceValidator.java, commit 12a1d295).

using System;
using System.Collections;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Jaxp
{
    /// <summary>
    /// A sample demonstrating how to use the JAXP 1.4 Validation API
    /// to create a validator and use the validator to validate input
    /// from SAX, DOM, StAX or a stream. The output of this program shows
    /// the time spent executing the Validator.validate(Source) method.
    ///
    /// This class is useful as a "poor-man's" performance tester to
    /// compare the speed of various JAXP 1.4 validators with different
    /// input sources. However, it is important to note that the first
    /// validation time of a validator will include both VM class load time
    /// and validator initialization that would not be present in subsequent
    /// validations with the same document. Also note that when the source for
    /// validation is SAX, StAX or a stream, the validation time will also
    /// include the time to parse the document, whereas the DOM validation is
    /// completely in memory.
    ///
    /// <strong>Note:</strong> The results produced by this program
    /// should never be accepted as true performance measurements.
    /// </summary>
    public class SourceValidator : ErrorHandler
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

        /// <summary>XSD 1.1 CTA full XPath 2.0 checking feature id (http://apache.org/xml/features/validation/cta-full-xpath-checking).</summary>
        protected internal static readonly string XS11_CTA_FULL_XPATH_CHECKING_ID = "http://apache.org/xml/features/validation/cta-full-xpath-checking";

        /// <summary>SAX namespace prefixes feature id (http://xml.org/sax/features/namespace-prefixes).</summary>
        protected internal static readonly string SAX_NAMESPACE_PREFIXES_FEATURE_ID = "http://xml.org/sax/features/namespace-prefixes";

        /// <summary>SAX namespace xmlns URIs feature id (http://xml.org/sax/features/xmlns-uris).</summary>
        protected internal static readonly string SAX_XMLNS_URIS_FEATURE_ID = "http://xml.org/sax/features/xmlns-uris";

        /// <summary>XSD 1.1 assert comments and PI checking feature id (http://apache.org/xml/features/validation/assert-comments-and-pi-checking).</summary>
        protected internal static readonly string XS11_ASSERT_COMMENT_PI_CHECKING_ID = "http://apache.org/xml/features/validation/assert-comments-and-pi-checking";

        // property ids
        /// <summary>StAX support for reporting line and column numbers property id (javax.xml.stream.isSupportingLocationCoordinates).</summary>
        protected internal const string IS_SUPPORTING_LOCATION_COORDINATES = "javax.xml.stream.isSupportingLocationCoordinates";

        // default settings
        /// <summary>Default schema language (http://www.w3.org/2001/XMLSchema).</summary>
        protected internal const string DEFAULT_SCHEMA_LANGUAGE = XMLConstants.W3C_XML_SCHEMA_NS_URI;

        /// <summary>XSD 1.1 schema language (http://www.w3.org/XML/XMLSchema/v1.1).</summary>
        protected internal static readonly string XSD11_SCHEMA_LANGUAGE = "http://www.w3.org/XML/XMLSchema/v1.1";

        /// <summary>Default repetition (1).</summary>
        protected internal const int DEFAULT_REPETITION = 1;

        /// <summary>Default validation source.</summary>
        protected internal const string DEFAULT_VALIDATION_SOURCE = "sax";

        /// <summary>Default schema full checking support (false).</summary>
        protected internal static readonly bool DEFAULT_SCHEMA_FULL_CHECKING = false;

        /// <summary>Default honour all schema locations (false).</summary>
        protected internal static readonly bool DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS = false;

        /// <summary>Default validate schema annotations (false).</summary>
        protected internal static readonly bool DEFAULT_VALIDATE_ANNOTATIONS = false;

        /// <summary>Default generate synthetic schema annotations (false).</summary>
        protected internal static readonly bool DEFAULT_GENERATE_SYNTHETIC_ANNOTATIONS = false;

        /// <summary>Default sax namespace prefixes (true).</summary>
        protected internal static readonly bool DEFAULT_SAX_NAMESPACE_PREFIXES = true;

        /// <summary>Default sax xmlns uris (true).</summary>
        protected internal static readonly bool DEFAULT_SAX_XMLNS_URIS = true;

        /// <summary>Default XSD 1.1 CTA full XPath 2.0 checking (false).</summary>
        protected internal static readonly bool DEFAULT_XS11_CTA_XPATH_FULL_CHECKING = false;

        /// <summary>Default XSD 1.1 assert comments and PI checking (false).</summary>
        protected internal static readonly bool DEFAULT_XS11_ASSERT_COMMENT_PI_CHECKING = false;

        /// <summary>Default memory usage report (false).</summary>
        protected internal static readonly bool DEFAULT_MEMORY_USAGE = false;

        //
        // Data
        //
        protected internal readonly TextWriter fOut = JavaWriters.PrintWriter(Console.Out);

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public SourceValidator()
        {
        }

        // <init>()
        
        //
        // Public methods
        //
        public virtual void Validate(Validator validator, Source source, string systemId, int repetitions, bool memoryUsage)
        {
            try {
                long timeBefore = JavaSystem.CurrentTimeMillis();
                long memoryBefore = JavaRuntime.GetRuntime().FreeMemory();
                for (int j = 0; j < repetitions; ++j) {
                    validator.Validate(source);
                }
                long memoryAfter = JavaRuntime.GetRuntime().FreeMemory();
                long timeAfter = JavaSystem.CurrentTimeMillis();

                long time = timeAfter - timeBefore;
                long memory = memoryUsage
                            ? memoryBefore - memoryAfter : long.MinValue;
                PrintResults(fOut, systemId, time, memory, repetitions);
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

        // validate(Validator,Source,String,int,boolean)
        public virtual void Validate(Validator validator, XMLInputFactory xif, string systemId, int repetitions, bool memoryUsage)
        {
            try {
                Source source = new StreamSource(systemId);
                long timeBefore = JavaSystem.CurrentTimeMillis();
                long memoryBefore = JavaRuntime.GetRuntime().FreeMemory();
                for (int j = 0; j < repetitions; ++j) {
                    XMLStreamReader reader = xif.CreateXMLStreamReader(source);
                    validator.Validate(new StAXSource(reader));
                    reader.Close();
                }
                long memoryAfter = JavaRuntime.GetRuntime().FreeMemory();
                long timeAfter = JavaSystem.CurrentTimeMillis();

                long time = timeAfter - timeBefore;
                long memory = memoryUsage
                            ? memoryBefore - memoryAfter : long.MinValue;
                PrintResults(fOut, systemId, time, memory, repetitions);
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

        // validate(Validator,XMLInputFactory,String,int,boolean)
        /// <summary>Prints the results.</summary>
        public virtual void PrintResults(TextWriter @out, string uri, long time, long memory, int repetition)
        {

            // filename.xml: 631 ms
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
                @out.Write(((float)time)/repetition);
            }
            @out.Write(" ms");
            if (memory != long.MinValue) {
                @out.Write(", ");
                @out.Write(memory);
                @out.Write(" bytes");
            }
            @out.WriteLine();
            @out.Flush();
        }

        // printResults(PrintWriter,String,long,long,int)
        
        //
        // ErrorHandler methods
        //
        /// <summary>Warning.</summary>
        public virtual void Warning(SAXParseException ex)
        {
            PrintError("Warning", ex);
        }

        // warning(SAXParseException)
        /// <summary>Error.</summary>
        public virtual void Error(SAXParseException ex)
        {
            PrintError("Error", ex);
        }

        // error(SAXParseException)
        /// <summary>Fatal error.</summary>
        public virtual void FatalError(SAXParseException ex)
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
            ArrayList schemas = null;
            ArrayList instances = null;
            string schemaLanguage = DEFAULT_SCHEMA_LANGUAGE;
            int repetition = DEFAULT_REPETITION;
            string validationSource = DEFAULT_VALIDATION_SOURCE;
            bool schemaFullChecking = DEFAULT_SCHEMA_FULL_CHECKING;
            bool honourAllSchemaLocations = DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS;
            bool validateAnnotations = DEFAULT_VALIDATE_ANNOTATIONS;
            bool generateSyntheticAnnotations = DEFAULT_GENERATE_SYNTHETIC_ANNOTATIONS;
            bool saxNamespacePrefixes = DEFAULT_SAX_NAMESPACE_PREFIXES;
            bool saxXmlnsUris = DEFAULT_SAX_XMLNS_URIS;
            bool xs11CtaFullxpathchecking = DEFAULT_XS11_CTA_XPATH_FULL_CHECKING;
            bool xs11AssertCommentsAndPIchecking = DEFAULT_XS11_ASSERT_COMMENT_PI_CHECKING;
            bool memoryUsage = DEFAULT_MEMORY_USAGE;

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
                    if (arg.Equals("-vs", StringComparison.Ordinal)) {
                        if (i + 1 < argv.Length && !(arg = argv[i + 1]).StartsWith("-", StringComparison.Ordinal)) {
                            if (arg.Equals("sax", StringComparison.Ordinal) || arg.Equals("dom", StringComparison.Ordinal) || arg.Equals("stax", StringComparison.Ordinal) || arg.Equals("stream", StringComparison.Ordinal)) {
                                validationSource = arg;
                            }
                            else {
                                Console.Error.WriteLine("error: unknown source type ("+arg+").");
                            }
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
                    if (option.EqualsIgnoreCase("fx")) {
                        xs11CtaFullxpathchecking = option.Equals("fx", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("acp")) {
                        xs11AssertCommentsAndPIchecking = option.Equals("acp", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("m")) {
                        memoryUsage = option.Equals("m", StringComparison.Ordinal);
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
                // Create new instance of SourceValidator.
                SourceValidator sourceValidator = new SourceValidator();

                // Create SchemaFactory and configure
                SchemaFactory factory = SchemaFactory.NewInstance(schemaLanguage);
                factory.ErrorHandler = sourceValidator;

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

                if (XSD11_SCHEMA_LANGUAGE.Equals(schemaLanguage, StringComparison.Ordinal)) {
                    try {
                        factory.SetFeature(XS11_CTA_FULL_XPATH_CHECKING_ID, xs11CtaFullxpathchecking);
                    }
                    catch (SAXNotRecognizedException) {
                        Console.Error.WriteLine("warning: SchemaFactory does not recognize feature ("+XS11_CTA_FULL_XPATH_CHECKING_ID+")");
                    }
                    catch (SAXNotSupportedException) {
                        Console.Error.WriteLine("warning: SchemaFactory does not support feature ("+XS11_CTA_FULL_XPATH_CHECKING_ID+")");
                    }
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

                // Setup validator and input source.
                Validator validator = schema.NewValidator();
                validator.ErrorHandler = sourceValidator;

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

                if (XSD11_SCHEMA_LANGUAGE.Equals(schemaLanguage, StringComparison.Ordinal)) {
                    try {
                        validator.SetFeature(XS11_CTA_FULL_XPATH_CHECKING_ID, xs11CtaFullxpathchecking);
                    }
                    catch (SAXNotRecognizedException) {
                        Console.Error.WriteLine("warning: Validator does not recognize feature ("+XS11_CTA_FULL_XPATH_CHECKING_ID+")");
                    }
                    catch (SAXNotSupportedException) {
                        Console.Error.WriteLine("warning: Validator does not support feature ("+XS11_CTA_FULL_XPATH_CHECKING_ID+")");
                    }
                }

                if (XSD11_SCHEMA_LANGUAGE.Equals(schemaLanguage, StringComparison.Ordinal)) {
                    try {
                        validator.SetFeature(XS11_ASSERT_COMMENT_PI_CHECKING_ID, xs11AssertCommentsAndPIchecking);
                    }
                    catch (SAXNotRecognizedException) {
                        Console.Error.WriteLine("warning: Validator does not recognize feature ("+XS11_ASSERT_COMMENT_PI_CHECKING_ID+")");
                    }
                    catch (SAXNotSupportedException) {
                        Console.Error.WriteLine("warning: Validator does not support feature ("+XS11_ASSERT_COMMENT_PI_CHECKING_ID+")");
                    }
                }

                // Validate instance documents
                if (instances != null && instances.Count > 0) {
                    int length = instances.Count;
                    if (validationSource.Equals("sax", StringComparison.Ordinal)) {
                        // SAXSource
                        XMLReader reader = XMLReaderFactory.CreateXMLReader();
                        reader.SetFeature(SAX_NAMESPACE_PREFIXES_FEATURE_ID, saxNamespacePrefixes);
                        reader.SetFeature(SAX_XMLNS_URIS_FEATURE_ID, saxXmlnsUris);
                        reader.ErrorHandler = sourceValidator;
                        for (int j = 0; j < length; ++j) {
                            string systemId = (string) instances[j];
                            SAXSource source = new SAXSource(reader, new InputSource(systemId));
                            sourceValidator.Validate(validator, source, systemId, repetition, memoryUsage);
                        }
                    }
                    else if (validationSource.Equals("dom", StringComparison.Ordinal)) {
                        // DOMSource
                        DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
                        dbf.IsNamespaceAware = true;
                        DocumentBuilder db = dbf.NewDocumentBuilder();
                        db.SetErrorHandler(sourceValidator);
                        for (int j = 0; j < length; ++j) {
                            string systemId = (string) instances[j];
                            Document doc = db.Parse(systemId);
                            DOMSource source = new DOMSource(doc);
                            source.SystemId = systemId;
                            sourceValidator.Validate(validator, source, systemId, repetition, memoryUsage);
                        }
                    }
                    else if (validationSource.Equals("stax", StringComparison.Ordinal)) {
                        // StAXSource
                        XMLInputFactory xif = XMLInputFactory.NewInstance();
                        try {
                            // Enable reporting of column and line numbers in XMLStreamReaders which support it.
                            xif.SetProperty(IS_SUPPORTING_LOCATION_COORDINATES, true);
                        }
                        catch (ArgumentException) {}
                        for (int j = 0; j < length; ++j) {
                            string systemId = (string) instances[j];
                            sourceValidator.Validate(validator, xif, systemId, repetition, memoryUsage);
                        }
                    }
                    else {
                        // StreamSource
                        for (int j = 0; j < length; ++j) {
                            string systemId = (string) instances[j];
                            StreamSource source = new StreamSource(systemId);
                            sourceValidator.Validate(validator, source, systemId, repetition, memoryUsage);
                        }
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

            Console.Error.WriteLine("usage: java jaxp.SourceValidator (options) ...");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -l name     Select schema language by name.");
            Console.Error.WriteLine("  -x number   Select number of repetitions.");
            Console.Error.WriteLine("  -a uri ...  Provide a list of schema documents");
            Console.Error.WriteLine("  -i uri ...  Provide a list of instance documents to validate");
            Console.Error.WriteLine("  -vs source  Select validation source (sax|dom|stax|stream)");
            Console.Error.WriteLine("  -f   | -F   Turn on/off Schema full checking.");
            Console.Error.WriteLine("              NOTE: Not supported by all schema factories and validators.");
            Console.Error.WriteLine("  -hs  | -HS  Turn on/off honouring of all schema locations.");
            Console.Error.WriteLine("              NOTE: Not supported by all schema factories and validators.");
            Console.Error.WriteLine("  -va  | -VA  Turn on/off validation of schema annotations.");
            Console.Error.WriteLine("              NOTE: Not supported by all schema factories and validators.");
            Console.Error.WriteLine("  -ga  | -GA  Turn on/off generation of synthetic schema annotations.");
            Console.Error.WriteLine("              NOTE: Not supported by all schema factories and validators.");
            Console.Error.WriteLine("  -m   | -M   Turn on/off memory usage report");
            Console.Error.WriteLine("  -xsd11      Turn on/off XSD 1.1 support.");
            Console.Error.WriteLine("  -fx         Turn on/off full XPath 2.0 checks with CTA when working");
            Console.Error.WriteLine("              with XSD 1.1.");
            Console.Error.WriteLine("  -acp        Turn on/off assert comments and PI processing when working");
            Console.Error.WriteLine("              with XSD 1.1.");
            Console.Error.WriteLine("  -h          This help screen.");

            Console.Error.WriteLine();
            Console.Error.WriteLine("defaults:");
            Console.Error.WriteLine("  Schema language:                    " + DEFAULT_SCHEMA_LANGUAGE);
            Console.Error.WriteLine("  Repetition:                         " + DEFAULT_REPETITION);
            Console.Error.WriteLine("  Validation source:                  " + DEFAULT_VALIDATION_SOURCE);
            Console.Error.Write("  Schema full checking:               ");
            Console.Error.WriteLine(DEFAULT_SCHEMA_FULL_CHECKING ? "on" : "off");
            Console.Error.Write("  Honour all schema locations:        ");
            Console.Error.WriteLine(DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS ? "on" : "off");
            Console.Error.Write("  Validate annotations:               ");
            Console.Error.WriteLine(DEFAULT_VALIDATE_ANNOTATIONS ? "on" : "off");
            Console.Error.Write("  Generate synthetic annotations:     ");
            Console.Error.WriteLine(DEFAULT_GENERATE_SYNTHETIC_ANNOTATIONS ? "on" : "off");
            Console.Error.Write("  Memory:                             ");
            Console.Error.WriteLine(DEFAULT_MEMORY_USAGE ? "on" : "off");
            Console.Error.Write("  XSD 1.1 [-xsd11 option]:            ");
            Console.Error.WriteLine("off");
            Console.Error.Write("  CTA XPath 2.0:                      ");
            Console.Error.WriteLine(DEFAULT_XS11_CTA_XPATH_FULL_CHECKING ? "on" : "off");
            Console.Error.Write("  Assert comments and PI processing:  ");
            Console.Error.WriteLine(DEFAULT_XS11_ASSERT_COMMENT_PI_CHECKING ? "on" : "off");

            Console.Error.WriteLine();
            Console.Error.WriteLine("notes:");
            Console.Error.WriteLine("  The speed and memory results from this program should NOT be used as the");
            Console.Error.WriteLine("  basis of parser performance comparison! Real analytical methods should be");
            Console.Error.WriteLine("  used. For better results, perform multiple document validations within the");
            Console.Error.WriteLine("  same virtual machine to remove class loading from parse time and memory usage.");
        }

        // printUsage()
    }
}
