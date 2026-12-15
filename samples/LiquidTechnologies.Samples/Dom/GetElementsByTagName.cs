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
// (dom/GetElementsByTagName.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Dom
{
    /// <summary>
    /// A sample DOM filter. This sample program illustrates how to
    /// use the Document#getElementsByTagName() method to quickly
    /// and easily locate elements by name.
    /// </summary>
    public class GetElementsByTagName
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

        /// <summary>Default element name (*).</summary>
        protected internal const string DEFAULT_ELEMENT_NAME = "*";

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
        // Public static methods
        //
        /// <summary>Prints the specified elements in the given document.</summary>
        public static void Print(TextWriter @out, Document document, string elementName, string attributeName)
        {

            // get elements that match
            NodeList elements = document.GetElementsByTagName(elementName);

            // is there anything to do?
            if (elements == null) {
                return;
            }

            // print all elements
            if (attributeName == null) {
                int elementCount = elements.Length;
                for (int i = 0; i < elementCount; i++) {
                    Element element = (Element)elements.Item(i);
                    Print(@out, element, element.Attributes);
                }
            }

            // print elements with given attribute name
            else {
                int elementCount = elements.Length;
                for (int i = 0; i < elementCount; i++) {
                    Element      element    = (Element)elements.Item(i);
                    NamedNodeMap attributes = element.Attributes;
                    if (attributes.GetNamedItem(attributeName) != null) {
                        Print(@out, element, attributes);
                    }
                }
            }
        }

        // print(PrintWriter,Document,String,String)
        
        //
        // Protected static methods
        //
        /// <summary>Prints the specified element.</summary>
        protected internal static void Print(TextWriter @out, Element element, NamedNodeMap attributes)
        {

            @out.Write('<');
            @out.Write(element.NodeName);
            if (attributes != null) {
                int attributeCount = attributes.Length;
                for (int i = 0; i < attributeCount; i++) {
                    Attr attribute = (Attr)attributes.Item(i);
                    @out.Write(' ');
                    @out.Write(attribute.NodeName);
                    @out.Write("=\"");
                    @out.Write(Normalize(attribute.NodeValue));
                    @out.Write('"');
                }
            }
            @out.WriteLine('>');
            @out.Flush();
        }

        // print(PrintWriter,Element,NamedNodeMap)
        /// <summary>Normalizes the given string.</summary>
        protected internal static string Normalize(string s)
        {
            StringBuilder str = new StringBuilder();

            int len = (s != null) ? s.Length : 0;
            for (int i = 0; i < len; i++) {
                char ch = s[i];
                switch (ch) {
                case '<': {
                        str.Append("&lt;");
                        break;
                    }
                case '>': {
                        str.Append("&gt;");
                        break;
                    }
                case '&': {
                        str.Append("&amp;");
                        break;
                    }
                case '"': {
                        str.Append("&quot;");
                        break;
                    }
                case '\r':
                case '\n': {
                        str.Append("&#");
                        str.Append(JavaInteger.ToString(ch));
                        str.Append(';');
                        break;
                    }
                default: {
                        str.Append(ch);
                    }
                    break; // PORT: Java falls out of the switch
                }
            }

            return str.ToString();
        }

        // normalize(String):String
        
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
            ParserWrapper parser = null;
            string elementName = DEFAULT_ELEMENT_NAME;
            string attributeName = null;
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
                    if (option.Equals("e", StringComparison.Ordinal)) {
                        if (++i == argv.Length) {
                            Console.Error.WriteLine("error: Missing argument to -e option.");
                        }
                        elementName = argv[i];
                        continue;
                    }
                    if (option.Equals("a", StringComparison.Ordinal)) {
                        if (++i == argv.Length) {
                            Console.Error.WriteLine("error: Missing argument to -a option.");
                        }
                        attributeName = argv[i];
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
                    Document document = parser.Parse(arg);
                    GetElementsByTagName.Print(@out, document, elementName, attributeName);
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
        }

        // main(String[])
        
        //
        // Private static methods
        //
        /// <summary>Prints the usage.</summary>
        private static void PrintUsage()
        {

            Console.Error.WriteLine("usage: java dom.GetElementsByTagName (options) uri ...");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -p name     Select parser by name.");
            Console.Error.WriteLine("  -e name     Specify element name for search.");
            Console.Error.WriteLine("  -a name     Specify attribute name for specified elements.");
            Console.Error.WriteLine("  -n | -N     Turn on/off namespace processing.");
            Console.Error.WriteLine("  -v | -V     Turn on/off validation.");
            Console.Error.WriteLine("  -s | -S     Turn on/off Schema validation support.");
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
            Console.Error.WriteLine("  Element:    "+DEFAULT_ELEMENT_NAME);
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
