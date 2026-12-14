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
// (dom/Writer.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Dom
{
    /// <summary>
    /// A sample DOM writer. This sample program illustrates how to
    /// traverse a DOM tree in order to print a document that is parsed.
    /// </summary>
    public class Writer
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

        /// <summary>Generate synthetic schema annotations feature id (http://apache.org/xml/features/generate-synthetic-annotations).</summary>
        protected internal static readonly string GENERATE_SYNTHETIC_ANNOTATIONS_ID = "http://apache.org/xml/features/generate-synthetic-annotations";

        /// <summary>Dynamic validation feature id (http://apache.org/xml/features/validation/dynamic).</summary>
        protected internal static readonly string DYNAMIC_VALIDATION_FEATURE_ID = "http://apache.org/xml/features/validation/dynamic";

        /// <summary>Load external DTD feature id (http://apache.org/xml/features/nonvalidating/load-external-dtd).</summary>
        protected internal static readonly string LOAD_EXTERNAL_DTD_FEATURE_ID = "http://apache.org/xml/features/nonvalidating/load-external-dtd";

        /// <summary>XInclude feature id (http://apache.org/xml/features/xinclude).</summary>
        protected internal static readonly string XINCLUDE_FEATURE_ID = "http://apache.org/xml/features/xinclude";

        /// <summary>XInclude fixup base URIs feature id (http://apache.org/xml/features/xinclude/fixup-base-uris).</summary>
        protected internal static readonly string XINCLUDE_FIXUP_BASE_URIS_FEATURE_ID = "http://apache.org/xml/features/xinclude/fixup-base-uris";

        /// <summary>XInclude fixup language feature id (http://apache.org/xml/features/xinclude/fixup-language).</summary>
        protected internal static readonly string XINCLUDE_FIXUP_LANGUAGE_FEATURE_ID = "http://apache.org/xml/features/xinclude/fixup-language";

        // default settings
        /// <summary>Default parser name.</summary>
        protected internal const string DEFAULT_PARSER_NAME = "dom.wrappers.Xerces";

        /// <summary>Default namespaces support (true).</summary>
        protected internal static readonly bool DEFAULT_NAMESPACES = true;

        /// <summary>Default validation support (false).</summary>
        protected internal static readonly bool DEFAULT_VALIDATION = false;

        /// <summary>Default load external DTD (true).</summary>
        protected internal static readonly bool DEFAULT_LOAD_EXTERNAL_DTD = true;

        /// <summary>Default Schema validation support (false).</summary>
        protected internal static readonly bool DEFAULT_SCHEMA_VALIDATION = false;

        /// <summary>Default Schema full checking support (false).</summary>
        protected internal static readonly bool DEFAULT_SCHEMA_FULL_CHECKING = false;

        /// <summary>Default honour all schema locations (false).</summary>
        protected internal static readonly bool DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS = false;

        /// <summary>Default validate schema annotations (false).</summary>
        protected internal static readonly bool DEFAULT_VALIDATE_ANNOTATIONS = false;

        /// <summary>Default generate synthetic schema annotations (false).</summary>
        protected internal static readonly bool DEFAULT_GENERATE_SYNTHETIC_ANNOTATIONS = false;

        /// <summary>Default dynamic validation support (false).</summary>
        protected internal static readonly bool DEFAULT_DYNAMIC_VALIDATION = false;

        /// <summary>Default XInclude processing support (false).</summary>
        protected internal static readonly bool DEFAULT_XINCLUDE = false;

        /// <summary>Default XInclude fixup base URIs support (true).</summary>
        protected internal static readonly bool DEFAULT_XINCLUDE_FIXUP_BASE_URIS = true;

        /// <summary>Default XInclude fixup language support (true).</summary>
        protected internal static readonly bool DEFAULT_XINCLUDE_FIXUP_LANGUAGE = true;

        /// <summary>Default canonical output (false).</summary>
        protected internal static readonly bool DEFAULT_CANONICAL = false;

        //
        // Data
        //
        /// <summary>Print writer.</summary>
        protected internal TextWriter fOut;

        /// <summary>Canonical output.</summary>
        protected internal bool fCanonical;

        /// <summary>Processing XML 1.1 document.</summary>
        protected internal bool fXML11;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public Writer()
        {
        }

        // <init>()
        public Writer(bool canonical)
        {
            fCanonical = canonical;
        }

        // <init>(boolean)
        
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
        /// <summary>Writes the specified node, recursively.</summary>
        public virtual void Write(Node node)
        {

            // is there anything to do?
            if (node == null) {
                return;
            }

            short type = node.NodeType;
            switch (type) {
                case NodeConstants.DOCUMENT_NODE: {
                    Document document = (Document)node;
                    fXML11 = "1.1".Equals(GetVersion(document), StringComparison.Ordinal);
                    if (!fCanonical) {
                        if (fXML11) {
                            fOut.WriteLine("<?xml version=\"1.1\" encoding=\"UTF-8\"?>");
                        }
                        else {
                            fOut.WriteLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
                        }
                        fOut.Flush();
                        Write(document.Doctype);
                    }
                    Write(document.DocumentElement);
                    break;
                }

                case NodeConstants.DOCUMENT_TYPE_NODE: {
                    DocumentType doctype = (DocumentType)node;
                    fOut.Write("<!DOCTYPE ");
                    fOut.Write(doctype.Name);
                    string publicId = doctype.PublicId;
                    string systemId = doctype.SystemId;
                    if (publicId != null) {
                        fOut.Write(" PUBLIC '");
                        fOut.Write(publicId);
                        fOut.Write("' '");
                        fOut.Write(systemId);
                        fOut.Write('\'');
                    }
                    else if (systemId != null) {
                        fOut.Write(" SYSTEM '");
                        fOut.Write(systemId);
                        fOut.Write('\'');
                    }
                    string internalSubset = doctype.InternalSubset;
                    if (internalSubset != null) {
                        fOut.WriteLine(" [");
                        fOut.Write(internalSubset);
                        fOut.Write(']');
                    }
                    fOut.WriteLine('>');
                    break;
                }

                case NodeConstants.ELEMENT_NODE: {
                    fOut.Write('<');
                    fOut.Write(node.NodeName);
                    Attr[] attrs= SortAttributes(node.Attributes);
                    for (int i = 0; i < attrs.Length; i++) {
                        Attr attr = attrs[i];
                        fOut.Write(' ');
                        fOut.Write(attr.NodeName);
                        fOut.Write("=\"");
                        NormalizeAndPrint(attr.NodeValue, true);
                        fOut.Write('"');
                    }
                    fOut.Write('>');
                    fOut.Flush();

                    Node child = node.FirstChild;
                    while (child != null) {
                        Write(child);
                        child = child.NextSibling;
                    }
                    break;
                }

                case NodeConstants.ENTITY_REFERENCE_NODE: {
                    if (fCanonical) {
                        Node child = node.FirstChild;
                        while (child != null) {
                            Write(child);
                            child = child.NextSibling;
                        }
                    }
                    else {
                        fOut.Write('&');
                        fOut.Write(node.NodeName);
                        fOut.Write(';');
                        fOut.Flush();
                    }
                    break;
                }

                case NodeConstants.CDATA_SECTION_NODE: {
                    if (fCanonical) {
                        NormalizeAndPrint(node.NodeValue, false);
                    }
                    else {
                        fOut.Write("<![CDATA[");
                        fOut.Write(node.NodeValue);
                        fOut.Write("]]>");
                    }
                    fOut.Flush();
                    break;
                }

                case NodeConstants.TEXT_NODE: {
                    NormalizeAndPrint(node.NodeValue, false);
                    fOut.Flush();
                    break;
                }

                case NodeConstants.PROCESSING_INSTRUCTION_NODE: {
                    fOut.Write("<?");
                    fOut.Write(node.NodeName);
                    string data = node.NodeValue;
                    if (data != null && data.Length > 0) {
                        fOut.Write(' ');
                        fOut.Write(data);
                    }
                    fOut.Write("?>");
                    fOut.Flush();
                    break;
                }

                case NodeConstants.COMMENT_NODE: {
                    if (!fCanonical) {
                        fOut.Write("<!--");
                        string comment = node.NodeValue;
                        if (comment != null && comment.Length > 0) {
                            fOut.Write(comment);
                        }
                        fOut.Write("-->");
                        fOut.Flush();
                    }
                }
                    break; // PORT: Java falls out of the switch
            }

            if (type == NodeConstants.ELEMENT_NODE) {
                fOut.Write("</");
                fOut.Write(node.NodeName);
                fOut.Write('>');
                fOut.Flush();
            }
        }

        // write(Node)
        /// <summary>Returns a sorted list of attributes.</summary>
        protected internal virtual Attr[] SortAttributes(NamedNodeMap attrs)
        {

            int len = (attrs != null) ? attrs.Length : 0;
            Attr[] array= new Attr[len];
            for (int i = 0; i < len; i++) {
                array[i] = (Attr)attrs.Item(i);
            }
            for (int i = 0; i < len - 1; i++) {
                string name = array[i].NodeName;
                int index = i;
                for (int j = i + 1; j < len; j++) {
                    string curName = array[j].NodeName;
                    if (curName.CompareToOrdinal(name) < 0) {
                        name = curName;
                        index = j;
                    }
                }
                if (index != i) {
                    Attr temp = array[i];
                    array[i] = array[index];
                    array[index] = temp;
                }
            }

            return array;
        }

        // sortAttributes(NamedNodeMap):Attr[]
        
        //
        // Protected methods
        //
        /// <summary>Normalizes and prints the given string.</summary>
        protected internal virtual void NormalizeAndPrint(string s, bool isAttValue)
        {

            int len = (s != null) ? s.Length : 0;
            for (int i = 0; i < len; i++) {
                char c = s[i];
                NormalizeAndPrint(c, isAttValue);
            }
        }

        // normalizeAndPrint(String,boolean)
        /// <summary>Normalizes and print the given character.</summary>
        protected internal virtual void NormalizeAndPrint(char c, bool isAttValue)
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
                    // A '"' that appears in character data
                    // does not need to be escaped.
                    if (isAttValue) {
                        fOut.Write("&quot;");
                    }
                    else {
                        fOut.Write("\"");
                    }
                    break;
                }
                case '\r': {
                    // If CR is part of the document's content, it
                    // must not be printed as a literal otherwise
                    // it would be normalized to LF when the document
                    // is reparsed.
                    fOut.Write("&#xD;");
                    break;
                }
                case '\n': {
                    if (fCanonical) {
                        fOut.Write("&#xA;");
                        break;
                    }
                    // else, default print char
                }
                    goto default; // PORT: Java falls through
                default: {
                    // In XML 1.1, control chars in the ranges [#x1-#x1F, #x7F-#x9F] must be escaped.
                    //
                    // Escape space characters that would be normalized to #x20 in attribute values
                    // when the document is reparsed.
                    //
                    // Escape NEL (0x85) and LSEP (0x2028) that appear in content
                    // if the document is XML 1.1, since they would be normalized to LF
                    // when the document is reparsed.
                    if (fXML11 && ((c >= 0x01 && c <= 0x1F && c != 0x09 && c != 0x0A)
                        || (c >= 0x7F && c <= 0x9F) || c == 0x2028)
                        || isAttValue && (c == 0x09 || c == 0x0A)) {
                        fOut.Write("&#x");
                        fOut.Write(JavaInteger.ToHexString(c).ToUpperInvariant());
                        fOut.Write(";");
                    }
                    else {
                        fOut.Write(c);
                    }
                }
                    break; // PORT: Java falls out of the switch
            }
        }

        // normalizeAndPrint(char,boolean)
        /// <summary>Extracts the XML version from the Document.</summary>
        protected internal virtual string GetVersion(Document document)
        {
            if (document == null) {
                return null;
            }
            // PORT: Java calls getXmlVersion() by reflection (DOM Level 2 fallback); Document has it.
            return document.XmlVersion;
        }

        // getVersion(Document)
        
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
            ParserWrapper parser = null;
            bool namespaces = DEFAULT_NAMESPACES;
            bool validation = DEFAULT_VALIDATION;
            bool externalDTD = DEFAULT_LOAD_EXTERNAL_DTD;
            bool schemaValidation = DEFAULT_SCHEMA_VALIDATION;
            bool schemaFullChecking = DEFAULT_SCHEMA_FULL_CHECKING;
            bool honourAllSchemaLocations = DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS;
            bool validateAnnotations = DEFAULT_VALIDATE_ANNOTATIONS;
            bool generateSyntheticAnnotations = DEFAULT_GENERATE_SYNTHETIC_ANNOTATIONS;
            bool dynamicValidation = DEFAULT_DYNAMIC_VALIDATION;
            bool xincludeProcessing = DEFAULT_XINCLUDE;
            bool xincludeFixupBaseURIs = DEFAULT_XINCLUDE_FIXUP_BASE_URIS;
            bool xincludeFixupLanguage = DEFAULT_XINCLUDE_FIXUP_LANGUAGE;
            bool canonical = DEFAULT_CANONICAL;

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
                    if (option.EqualsIgnoreCase("n")) {
                        namespaces = option.Equals("n", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("v")) {
                        validation = option.Equals("v", StringComparison.Ordinal);
                        continue;
                    }
                    if (option.EqualsIgnoreCase("xd")) {
                        externalDTD = option.Equals("xd", StringComparison.Ordinal);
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
                    if (option.EqualsIgnoreCase("ga")) {
                        generateSyntheticAnnotations = option.Equals("ga", StringComparison.Ordinal);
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
                    if (option.EqualsIgnoreCase("c")) {
                        canonical = option.Equals("c", StringComparison.Ordinal);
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
                    parser.SetFeature(LOAD_EXTERNAL_DTD_FEATURE_ID, externalDTD);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+LOAD_EXTERNAL_DTD_FEATURE_ID+")");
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
                    parser.SetFeature(GENERATE_SYNTHETIC_ANNOTATIONS_ID, generateSyntheticAnnotations);
                }
                catch (SAXException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+GENERATE_SYNTHETIC_ANNOTATIONS_ID+")");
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

                // setup writer
                if (writer == null) {
                    writer = new Writer();
                    try {
                        writer.SetOutput(JavaSystem.Out, "UTF8"); // PORT: Java passes System.out as the OutputStream
                    }
                    catch (ArgumentException) {
                        Console.Error.WriteLine("error: Unable to set output. Exiting.");
                        Environment.Exit(1);
                    }
                }

                // parse file
                writer.SetCanonical(canonical);
                try {
                    Document document = parser.Parse(arg);
                    writer.Write(document);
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

            Console.Error.WriteLine("usage: java dom.Writer (options) uri ...");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -p name     Select parser by name.");
            Console.Error.WriteLine("  -n | -N     Turn on/off namespace processing.");
            Console.Error.WriteLine("  -v | -V     Turn on/off validation.");
            Console.Error.WriteLine("  -xd | -XD   Turn on/off loading of external DTDs.");
            Console.Error.WriteLine("              NOTE: Always on when -v in use and not supported by all parsers.");
            Console.Error.WriteLine("  -s | -S     Turn on/off Schema validation support.");
            Console.Error.WriteLine("              NOTE: Not supported by all parsers.");
            Console.Error.WriteLine("  -f  | -F    Turn on/off Schema full checking.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -hs | -HS   Turn on/off honouring of all schema locations.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -va | -VA   Turn on/off validation of schema annotations.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -ga | -GA   Turn on/off generation of synthetic schema annotations.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -dv | -DV   Turn on/off dynamic validation.");
            Console.Error.WriteLine("              NOTE: Not supported by all parsers.");
            Console.Error.WriteLine("  -xi | -XI   Turn on/off XInclude processing.");
            Console.Error.WriteLine("              NOTE: Not supported by all parsers.");
            Console.Error.WriteLine("  -xb | -XB   Turn on/off base URI fixup during XInclude processing.");
            Console.Error.WriteLine("              NOTE: Requires use of -xi and not supported by all parsers.");
            Console.Error.WriteLine("  -xl | -XL   Turn on/off language fixup during XInclude processing.");
            Console.Error.WriteLine("              NOTE: Requires use of -xi and not supported by all parsers.");
            Console.Error.WriteLine("  -c | -C     Turn on/off Canonical XML output.");
            Console.Error.WriteLine("              NOTE: This is not W3C canonical output.");
            Console.Error.WriteLine("  -h          This help screen.");
            Console.Error.WriteLine();

            Console.Error.WriteLine("defaults:");
            Console.Error.WriteLine("  Parser:     "+DEFAULT_PARSER_NAME);
            Console.Error.Write("  Namespaces: ");
            Console.Error.WriteLine(DEFAULT_NAMESPACES ? "on" : "off");
            Console.Error.Write("  Validation: ");
            Console.Error.WriteLine(DEFAULT_VALIDATION ? "on" : "off");
            Console.Error.Write("  Load External DTD: ");
            Console.Error.WriteLine(DEFAULT_LOAD_EXTERNAL_DTD ? "on" : "off");
            Console.Error.Write("  Schema:     ");
            Console.Error.WriteLine(DEFAULT_SCHEMA_VALIDATION ? "on" : "off");
            Console.Error.Write("  Schema full checking:     ");
            Console.Error.WriteLine(DEFAULT_SCHEMA_FULL_CHECKING ? "on" : "off");
            Console.Error.Write("  Dynamic:    ");
            Console.Error.WriteLine(DEFAULT_DYNAMIC_VALIDATION ? "on" : "off");
            Console.Error.Write("  Canonical:  ");
            Console.Error.WriteLine(DEFAULT_CANONICAL ? "on" : "off");
            Console.Error.Write("  Honour all schema locations:       ");
            Console.Error.WriteLine(DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS ? "on" : "off");
            Console.Error.Write("  Validate Annotations:              ");
            Console.Error.WriteLine(DEFAULT_VALIDATE_ANNOTATIONS ? "on" : "off");
            Console.Error.Write("  Generate Synthetic Annotations:    ");
            Console.Error.WriteLine(DEFAULT_GENERATE_SYNTHETIC_ANNOTATIONS ? "on" : "off");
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
