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
// (sax/DocumentTracer.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples.Sax
{
    /// <summary>
    /// Provides a complete trace of SAX2 events for files parsed. This is
    /// useful for making sure that a SAX parser implementation faithfully
    /// communicates all information in the document to the SAX handlers.
    /// </summary>
    public class DocumentTracer : DefaultHandler, ContentHandler, DTDHandler, ErrorHandler, DeclHandler, LexicalHandler, DocumentHandler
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

        /// <summary>Load external DTD feature id (http://apache.org/xml/features/nonvalidating/load-external-dtd).</summary>
        protected internal static readonly string LOAD_EXTERNAL_DTD_FEATURE_ID = "http://apache.org/xml/features/nonvalidating/load-external-dtd";

        /// <summary>XInclude feature id (http://apache.org/xml/features/xinclude).</summary>
        protected internal static readonly string XINCLUDE_FEATURE_ID = "http://apache.org/xml/features/xinclude";

        /// <summary>XInclude fixup base URIs feature id (http://apache.org/xml/features/xinclude/fixup-base-uris).</summary>
        protected internal static readonly string XINCLUDE_FIXUP_BASE_URIS_FEATURE_ID = "http://apache.org/xml/features/xinclude/fixup-base-uris";

        /// <summary>XInclude fixup language feature id (http://apache.org/xml/features/xinclude/fixup-language).</summary>
        protected internal static readonly string XINCLUDE_FIXUP_LANGUAGE_FEATURE_ID = "http://apache.org/xml/features/xinclude/fixup-language";

        // property ids
        /// <summary>Lexical handler property id (http://xml.org/sax/properties/lexical-handler).</summary>
        protected internal static readonly string LEXICAL_HANDLER_PROPERTY_ID = "http://xml.org/sax/properties/lexical-handler";

        // default settings
        /// <summary>Default parser name.</summary>
        protected internal const string DEFAULT_PARSER_NAME = "org.apache.xerces.parsers.SAXParser";

        /// <summary>Default namespaces support (true).</summary>
        protected internal static readonly bool DEFAULT_NAMESPACES = true;

        /// <summary>Default namespace prefixes (false).</summary>
        protected internal static readonly bool DEFAULT_NAMESPACE_PREFIXES = false;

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
        /// <summary>Print writer.</summary>
        protected internal TextWriter fOut;

        /// <summary>Indent level.</summary>
        protected internal int fIndent;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public DocumentTracer()
        {
            SetOutput(JavaWriters.PrintWriter(Console.Out));
        }

        // <init>()
        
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
        /// <summary>Sets the output writer.</summary>
        public virtual void SetOutput(TextWriter writer)
        {

            fOut = writer is TextWriter
                 ? (TextWriter)writer : JavaWriters.PrintWriter(writer);
        }

        // setOutput(Writer)
        
        //
        // ContentHandler and DocumentHandler methods
        //
        /// <summary>Set document locator.</summary>
        public override void SetDocumentLocator(Locator locator)
        {

            PrintIndent();
            fOut.Write("setDocumentLocator(");
            fOut.Write("locator=");
            fOut.Write(locator);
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
        /// <summary>Processing instruction.</summary>
        public override void ProcessingInstruction(string target, string data)
        {

            PrintIndent();
            fOut.Write("processingInstruction(");
            fOut.Write("target=");
            PrintQuotedString(target);
            fOut.Write(',');
            fOut.Write("data=");
            PrintQuotedString(data);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // processingInstruction(String,String)
        /// <summary>Characters.</summary>
        public override void Characters(char[] ch, int offset, int length)
        {

            PrintIndent();
            fOut.Write("characters(");
            fOut.Write("text=");
            PrintQuotedString(ch, offset, length);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // characters(char[],int,int)
        /// <summary>Ignorable whitespace.</summary>
        public override void IgnorableWhitespace(char[] ch, int offset, int length)
        {

            PrintIndent();
            fOut.Write("ignorableWhitespace(");
            fOut.Write("text=");
            PrintQuotedString(ch, offset, length);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // ignorableWhitespace(char[],int,int)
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
        // ContentHandler methods
        //
        /// <summary>Start prefix mapping.</summary>
        public override void StartPrefixMapping(string prefix, string uri)
        {

            PrintIndent();
            fOut.Write("startPrefixMapping(");
            fOut.Write("prefix=");
            PrintQuotedString(prefix);
            fOut.Write(',');
            fOut.Write("uri=");
            PrintQuotedString(uri);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // startPrefixMapping(String,String)
        /// <summary>Start element.</summary>
        public override void StartElement(string uri, string localName, string qname, Attributes attributes)
        {

            PrintIndent();
            fOut.Write("startElement(");
            fOut.Write("uri=");
            PrintQuotedString(uri);
            fOut.Write(',');
            fOut.Write("localName=");
            PrintQuotedString(localName);
            fOut.Write(',');
            fOut.Write("qname=");
            PrintQuotedString(qname);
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
                    string attrLocalName = attributes.GetLocalName(i);
                    string attrQName = attributes.GetQName(i);
                    string attrURI = attributes.GetURI(i);
                    string attrType = attributes.GetType(i);
                    string attrValue = attributes.GetValue(i);
                    fOut.Write('{');
                    fOut.Write("uri=");
                    PrintQuotedString(attrURI);
                    fOut.Write(',');
                    fOut.Write("localName=");
                    PrintQuotedString(attrLocalName);
                    fOut.Write(',');
                    fOut.Write("qname=");
                    PrintQuotedString(attrQName);
                    fOut.Write(',');
                    fOut.Write("type=");
                    PrintQuotedString(attrType);
                    fOut.Write(',');
                    fOut.Write("value=");
                    PrintQuotedString(attrValue);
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
            fOut.Write("uri=");
            PrintQuotedString(uri);
            fOut.Write(',');
            fOut.Write("localName=");
            PrintQuotedString(localName);
            fOut.Write(',');
            fOut.Write("qname=");
            PrintQuotedString(qname);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // endElement(String,String,String)
        /// <summary>End prefix mapping.</summary>
        public override void EndPrefixMapping(string prefix)
        {

            PrintIndent();
            fOut.Write("endPrefixMapping(");
            fOut.Write("prefix=");
            PrintQuotedString(prefix);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // endPrefixMapping(String)
        /// <summary>Skipped entity.</summary>
        public override void SkippedEntity(string name)
        {

            PrintIndent();
            fOut.Write("skippedEntity(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // skippedEntity(String)
        
        //
        // DocumentHandler methods
        //
        /// <summary>Start element.</summary>
        public virtual void StartElement(string name, AttributeList attributes)
        {

            PrintIndent();
            fOut.Write("startElement(");
            fOut.Write("name=");
            PrintQuotedString(name);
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
                        Console.Out.Write(',');
                    }
                    string attrName = attributes.GetName(i);
                    string attrType = attributes.GetType(i);
                    string attrValue = attributes.GetValue(i);
                    fOut.Write('{');
                    fOut.Write("name=");
                    PrintQuotedString(attrName);
                    fOut.Write(',');
                    fOut.Write("type=");
                    PrintQuotedString(attrType);
                    fOut.Write(',');
                    fOut.Write("value=");
                    PrintQuotedString(attrValue);
                    fOut.Write('}');
                }
                fOut.Write('}');
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startElement(String,AttributeList)
        /// <summary>End element.</summary>
        public virtual void EndElement(string name)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endElement(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // endElement(String)
        
        //
        // DTDHandler methods
        //
        /// <summary>Notation declaration.</summary>
        public override void NotationDecl(string name, string publicId, string systemId)
        {

            PrintIndent();
            fOut.Write("notationDecl(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("publicId=");
            PrintQuotedString(publicId);
            fOut.Write(',');
            fOut.Write("systemId=");
            PrintQuotedString(systemId);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // notationDecl(String,String,String)
        /// <summary>Unparsed entity declaration.</summary>
        public override void UnparsedEntityDecl(string name, string publicId, string systemId, string notationName)
        {
            PrintIndent();
            fOut.Write("unparsedEntityDecl(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("publicId=");
            PrintQuotedString(publicId);
            fOut.Write(',');
            fOut.Write("systemId=");
            PrintQuotedString(systemId);
            fOut.Write(',');
            fOut.Write("notationName=");
            PrintQuotedString(notationName);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // unparsedEntityDecl(String,String,String,String)
        
        //
        // LexicalHandler methods
        //
        /// <summary>Start DTD.</summary>
        public virtual void StartDTD(string name, string publicId, string systemId)
        {

            PrintIndent();
            fOut.Write("startDTD(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("publicId=");
            PrintQuotedString(publicId);
            fOut.Write(',');
            fOut.Write("systemId=");
            PrintQuotedString(systemId);
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startDTD(String,String,String)
        /// <summary>Start entity.</summary>
        public virtual void StartEntity(string name)
        {

            PrintIndent();
            fOut.Write("startEntity(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startEntity(String)
        /// <summary>Start CDATA section.</summary>
        public virtual void StartCDATA()
        {

            PrintIndent();
            fOut.WriteLine("startCDATA()");
            fOut.Flush();
            fIndent++;
        }

        // startCDATA()
        /// <summary>End CDATA section.</summary>
        public virtual void EndCDATA()
        {

            fIndent--;
            PrintIndent();
            fOut.WriteLine("endCDATA()");
            fOut.Flush();
        }

        // endCDATA()
        /// <summary>Comment.</summary>
        public virtual void Comment(char[] ch, int offset, int length)
        {

            PrintIndent();
            fOut.Write("comment(");
            fOut.Write("text=");
            PrintQuotedString(ch, offset, length);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // comment(char[],int,int)
        /// <summary>End entity.</summary>
        public virtual void EndEntity(string name)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endEntity(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.WriteLine(')');
        }

        // endEntity(String)
        /// <summary>End DTD.</summary>
        public virtual void EndDTD()
        {

            fIndent--;
            PrintIndent();
            fOut.WriteLine("endDTD()");
            fOut.Flush();
        }

        // endDTD()
        
        //
        // DeclHandler methods
        //
        /// <summary>Element declaration.</summary>
        public virtual void ElementDecl(string name, string contentModel)
        {

            PrintIndent();
            fOut.Write("elementDecl(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("contentModel=");
            PrintQuotedString(contentModel);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // elementDecl(String,String)
        /// <summary>Attribute declaration.</summary>
        public virtual void AttributeDecl(string elementName, string attributeName, string type, string valueDefault, string value)
        {

            PrintIndent();
            fOut.Write("attributeDecl(");
            fOut.Write("elementName=");
            PrintQuotedString(elementName);
            fOut.Write(',');
            fOut.Write("attributeName=");
            PrintQuotedString(attributeName);
            fOut.Write(',');
            fOut.Write("type=");
            PrintQuotedString(type);
            fOut.Write(',');
            fOut.Write("valueDefault=");
            PrintQuotedString(valueDefault);
            fOut.Write(',');
            fOut.Write("value=");
            PrintQuotedString(value);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // attributeDecl(String,String,String,String,String)
        /// <summary>Internal entity declaration.</summary>
        public virtual void InternalEntityDecl(string name, string text)
        {

            PrintIndent();
            fOut.Write("internalEntityDecl(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("text=");
            PrintQuotedString(text);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // internalEntityDecl(String,String)
        /// <summary>External entity declaration.</summary>
        public virtual void ExternalEntityDecl(string name, string publicId, string systemId)
        {

            PrintIndent();
            fOut.Write("externalEntityDecl(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("publicId=");
            PrintQuotedString(publicId);
            fOut.Write(',');
            fOut.Write("systemId=");
            PrintQuotedString(systemId);
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // externalEntityDecl(String,String,String)
        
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
        /// <summary>Print quoted string.</summary>
        protected internal virtual void PrintQuotedString(string s)
        {

            if (s == null) {
                fOut.Write("null");
                return;
            }

            fOut.Write('"');
            int length = s.Length;
            for (int i = 0; i < length; i++) {
                char c = s[i];
                NormalizeAndPrint(c);
            }
            fOut.Write('"');
        }

        // printQuotedString(String)
        /// <summary>Print quoted string.</summary>
        protected internal virtual void PrintQuotedString(char[] ch, int offset, int length)
        {

            fOut.Write('"');
            for (int i = 0; i < length; i++) {
                NormalizeAndPrint(ch[offset + i]);
            }
            fOut.Write('"');
        }

        // printQuotedString(char[],int,int)
        /// <summary>Normalize and print.</summary>
        protected internal virtual void NormalizeAndPrint(char c)
        {

            switch (c) {
                case '\n': {
                    fOut.Write("\\n");
                    break;
                }
                case '\r': {
                    fOut.Write("\\r");
                    break;
                }
                case '\t': {
                    fOut.Write("\\t");
                    break;
                }
                case '\\': {
                    fOut.Write("\\\\");
                    break;
                }
                case '"': {
                    fOut.Write("\\\"");
                    break;
                }
                default: {
                    fOut.Write(c);
                }
                    break; // PORT: Java falls out of the switch
            }
        }

        // normalizeAndPrint(char)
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

        //
        // MAIN
        //
        /// <summary>Main.</summary>
        public static void Main(string[] argv)
        {

            // is there anything to do?
            if (argv.Length == 0) {
                PrintUsage();
                Environment.Exit(1);
            }

            // variables
            DocumentTracer tracer = new DocumentTracer();
            TextWriter @out = JavaWriters.PrintWriter(Console.Out);
            XMLReader parser = null;
            bool namespaces = DEFAULT_NAMESPACES;
            bool namespacePrefixes = DEFAULT_NAMESPACE_PREFIXES;
            bool validation = DEFAULT_VALIDATION;
            bool externalDTD = DEFAULT_LOAD_EXTERNAL_DTD;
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
                    parser.SetFeature(LOAD_EXTERNAL_DTD_FEATURE_ID, externalDTD);
                }
                catch (SAXNotRecognizedException) {
                    Console.Error.WriteLine("warning: Parser does not recognize feature ("+LOAD_EXTERNAL_DTD_FEATURE_ID+")");
                }
                catch (SAXNotSupportedException) {
                    Console.Error.WriteLine("warning: Parser does not support feature ("+LOAD_EXTERNAL_DTD_FEATURE_ID+")");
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

                // set handlers
                parser.DTDHandler = tracer;
                parser.ErrorHandler = tracer;
                if (parser is XMLReader) {
                    parser.ContentHandler = tracer;
                    try {
                        parser.SetProperty("http://xml.org/sax/properties/declaration-handler", tracer);
                    }
                    catch (SAXException e) {
                        e.PrintStackTrace(Console.Error);
                    }
                    try {
                        parser.SetProperty("http://xml.org/sax/properties/lexical-handler", tracer);
                    }
                    catch (SAXException e) {
                        e.PrintStackTrace(Console.Error);
                    }
                }
                else {
                    ((Parser)parser).SetDocumentHandler(tracer);
                }

                // parse file
                try {
                    parser.Parse(arg);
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

            Console.Error.WriteLine("usage: java sax.DocumentTracer (options) uri ...");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -p name     Select parser by name.");
            Console.Error.WriteLine("  -n  | -N    Turn on/off namespace processing.");
            Console.Error.WriteLine("  -np | -NP   Turn on/off namespace prefixes.");
            Console.Error.WriteLine("              NOTE: Requires use of -n.");
            Console.Error.WriteLine("  -v  | -V    Turn on/off validation.");
            Console.Error.WriteLine("  -xd | -XD   Turn on/off loading of external DTDs.");
            Console.Error.WriteLine("              NOTE: Always on when -v in use and not supported by all parsers.");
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
            Console.Error.Write("  Namespaces: ");
            Console.Error.WriteLine(DEFAULT_NAMESPACES ? "on" : "off");
            Console.Error.Write("  Prefixes:   ");
            Console.Error.WriteLine(DEFAULT_NAMESPACE_PREFIXES ? "on" : "off");
            Console.Error.Write("  Validation: ");
            Console.Error.WriteLine(DEFAULT_VALIDATION ? "on" : "off");
            Console.Error.Write("  Load External DTD: ");
            Console.Error.WriteLine(DEFAULT_LOAD_EXTERNAL_DTD ? "on" : "off");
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
