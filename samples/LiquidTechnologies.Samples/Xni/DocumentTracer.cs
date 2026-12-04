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
// (xni/DocumentTracer.java, commit d1046958).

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
    /// Provides a complete trace of XNI document and DTD events for
    /// files parsed.
    /// </summary>
    public class DocumentTracer : XMLDocumentParser, XMLErrorHandler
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

        /// <summary>Character ref notification feature id (http://apache.org/xml/features/scanner/notify-char-refs).</summary>
        protected internal static readonly string NOTIFY_CHAR_REFS_FEATURE_ID = "http://apache.org/xml/features/scanner/notify-char-refs";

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

        /// <summary>Default character notifications (false).</summary>
        protected internal static readonly bool DEFAULT_NOTIFY_CHAR_REFS = false;

        //
        // Data
        //
        /// <summary>Temporary QName.</summary>
        private QName fQName = new QName();

        /// <summary>Print writer.</summary>
        protected internal TextWriter fOut;

        /// <summary>Indent level.</summary>
        protected internal int fIndent;

        protected internal NamespaceContext fNamespaceContext;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public DocumentTracer() : this(null)
        {
        }

        // <init>()
        /// <summary>Default constructor.</summary>
        public DocumentTracer(XMLParserConfiguration config) : base(config)
        {

            SetOutput(JavaWriters.PrintWriter(Console.Out));
            fConfiguration.ErrorHandler = this;
        }

        // <init>(XMLParserConfiguration)
        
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
        // XMLDocumentHandler methods
        //
        /// <summary>The start of the document.</summary>
        /// <param name="systemId">
        /// The system identifier of the entity if the entity
        ///                 is external, null otherwise.
        /// </param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {
            fNamespaceContext = namespaceContext;
            fIndent = 0;
            PrintIndent();
            fOut.Write("startDocument(");
            fOut.Write("locator=");
            if (locator == null) {
                fOut.Write("null");
            }
            else {
                fOut.Write('{');
                fOut.Write("publicId=");
                PrintQuotedString(locator.PublicId);
                fOut.Write(',');
                fOut.Write("literal systemId=");
                PrintQuotedString(locator.LiteralSystemId);
                fOut.Write(',');
                fOut.Write("baseSystemId=");
                PrintQuotedString(locator.BaseSystemId);
                fOut.Write(',');
                fOut.Write("expanded systemId=");
                PrintQuotedString(locator.ExpandedSystemId);
                fOut.Write(',');
                fOut.Write("lineNumber=");
                fOut.Write(locator.LineNumber);
                fOut.Write(',');
                fOut.Write("columnNumber=");
                fOut.Write(locator.ColumnNumber);
                fOut.Write('}');
            }
            fOut.Write(',');
            fOut.Write("encoding=");
            PrintQuotedString(encoding);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // XMLLocator()
        /// <summary>XML Declaration.</summary>
        public override void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("xmlDecl(");
            fOut.Write("version=");
            PrintQuotedString(version);
            fOut.Write(',');
            fOut.Write("encoding=");
            PrintQuotedString(encoding);
            fOut.Write(',');
            fOut.Write("standalone=");
            PrintQuotedString(standalone);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
        }

        // xmlDecl(String,String,String,String)
        /// <summary>Doctype declaration.</summary>
        public override void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("doctypeDecl(");
            fOut.Write("rootElement=");
            PrintQuotedString(rootElement);
            fOut.Write(',');
            fOut.Write("publicId=");
            PrintQuotedString(publicId);
            fOut.Write(',');
            fOut.Write("systemId=");
            PrintQuotedString(systemId);
            fOut.WriteLine(')');
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.Flush();
        }

        // doctypeDecl(String,String,String)
        /// <summary>Start element.</summary>
        public override void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            PrintInScopeNamespaces();

            PrintIndent();
            fOut.Write("startElement(");
            PrintElement(element, attributes);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startElement(QName,XMLAttributes)
        /// <summary>Empty element.</summary>
        public override void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            PrintInScopeNamespaces();
            PrintIndent();
            fOut.Write("emptyElement(");
            PrintElement(element, attributes);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
            PrintEndNamespaceMapping();
        }

        // emptyElement(QName,XMLAttributes)
        public override void Characters(XMLString text, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("characters(");
            fOut.Write("text=");
            PrintQuotedString(text.ch, text.offset, text.length);
            /***
            if (augs != null) {
                ElementPSVI element = (ElementPSVI)augs.getItem(Constants.ELEMENT_PSVI);
                fOut.print(",schemaNormalized=");
                printQuotedString(element.getSchemaNormalizedValue());
            }
            /***/
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // characters(XMLString)
        /// <summary>Ignorable whitespace.</summary>
        public override void IgnorableWhitespace(XMLString text, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("ignorableWhitespace(");
            fOut.Write("text=");
            PrintQuotedString(text.ch, text.offset, text.length);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // ignorableWhitespace(XMLString)
        /// <summary>End element.</summary>
        public override void EndElement(QName element, Augmentations augs)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endElement(");
            fOut.Write("element=");
            fOut.Write('{');
            fOut.Write("prefix=");
            PrintQuotedString(element.prefix);
            fOut.Write(',');
            fOut.Write("localpart=");
            PrintQuotedString(element.localpart);
            fOut.Write(',');
            fOut.Write("rawname=");
            PrintQuotedString(element.rawname);
            fOut.Write(',');
            fOut.Write("uri=");
            PrintQuotedString(element.uri);
            fOut.Write('}');
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();

            PrintEndNamespaceMapping();
        }

        // endElement(QName)
        /// <summary>Start CDATA section.</summary>
        public override void StartCDATA(Augmentations augs)
        {

            PrintIndent();
            fOut.Write("startCDATA(");
            if (augs != null) {
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startCDATA()
        /// <summary>End CDATA section.</summary>
        public override void EndCDATA(Augmentations augs)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endCDATA(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        //  endCDATA()
        /// <summary>Start entity.</summary>
        public override void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("startGeneralEntity(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("identifier=");
            fOut.Write(identifier);
            fOut.Write(',');
            fOut.Write("encoding=");
            PrintQuotedString(encoding);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startEntity(String,String,String,String)
        /// <summary>Text declaration.</summary>
        public override void TextDecl(string version, string encoding, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("textDecl(");
            fOut.Write("version=");
            PrintQuotedString(version);
            fOut.Write(',');
            fOut.Write("encoding=");
            PrintQuotedString(encoding);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // textDecl(String,String)
        /// <summary>Comment.</summary>
        public override void Comment(XMLString text, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("comment(");
            fOut.Write("text=");
            PrintQuotedString(text.ch, text.offset, text.length);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // comment(XMLText)
        /// <summary>Processing instruction.</summary>
        public override void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("processingInstruction(");
            fOut.Write("target=");
            PrintQuotedString(target);
            fOut.Write(',');
            fOut.Write("data=");
            PrintQuotedString(data.ch, data.offset, data.length);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // processingInstruction(String,XMLString)
        /// <summary>End entity.</summary>
        public override void EndGeneralEntity(string name, Augmentations augs)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endGeneralEntity(");
            fOut.Write("name=");
            PrintQuotedString(name);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // endEntity(String)
        /// <summary>End document.</summary>
        public override void EndDocument(Augmentations augs)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endDocument(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // endDocument();
        
        //
        // XMLDTDHandler
        //
        /// <summary>Start DTD.</summary>
        public override void StartDTD(XMLLocator locator, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("startDTD(");
            fOut.Write("locator=");
            if (locator == null) {
                fOut.Write("null");
            }
            else {
                fOut.Write('{');
                fOut.Write("publicId=");
                PrintQuotedString(locator.PublicId);
                fOut.Write(',');
                fOut.Write("literal systemId=");
                PrintQuotedString(locator.LiteralSystemId);
                fOut.Write(',');
                fOut.Write("baseSystemId=");
                PrintQuotedString(locator.BaseSystemId);
                fOut.Write(',');
                fOut.Write("expanded systemId=");
                PrintQuotedString(locator.ExpandedSystemId);
                fOut.Write(',');
                fOut.Write("lineNumber=");
                fOut.Write(locator.LineNumber);
                fOut.Write(',');
                fOut.Write("columnNumber=");
                fOut.Write(locator.ColumnNumber);
                fOut.Write('}');
            }
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startDTD(XMLLocator)
        /// <summary>Start external subset.</summary>
        public override void StartExternalSubset(XMLResourceIdentifier identifier, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("startExternalSubset(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startExternalSubset(Augmentations)
        /// <summary>End external subset.</summary>
        public override void EndExternalSubset(Augmentations augs)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endExternalSubset(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // endExternalSubset(Augmentations)
        /// <summary>Characters.</summary>
        public override void IgnoredCharacters(XMLString text, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("ignoredCharacters(");
            fOut.Write("text=");
            PrintQuotedString(text.ch, text.offset, text.length);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // characters(XMLString)
        /// <summary>Start entity.</summary>
        public override void StartParameterEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("startParameterEntity(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("identifier=");
            fOut.Write(identifier);
            fOut.Write(',');
            fOut.Write("encoding=");
            PrintQuotedString(encoding);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startEntity(String,String,String,String)
        /// <summary>End entity.</summary>
        public override void EndParameterEntity(string name, Augmentations augs)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endParameterEntity(");
            fOut.Write("name=");
            PrintQuotedString(name);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // endEntity(String)
        /// <summary>Element declaration.</summary>
        public override void ElementDecl(string name, string contentModel, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("elementDecl(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("contentModel=");
            PrintQuotedString(contentModel);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // elementDecl(String,String)
        /// <summary>Start attribute list.</summary>
        public override void StartAttlist(string elementName, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("startAttlist(");
            fOut.Write("elementName=");
            PrintQuotedString(elementName);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startAttlist(String)
        /// <summary>Attribute declaration.</summary>
        public override void AttributeDecl(string elementName, string attributeName, string type, string[] enumeration, string defaultType, XMLString defaultValue, XMLString nonNormalizedDefaultValue, Augmentations augs)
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
            fOut.Write("enumeration=");
            if (enumeration == null) {
                fOut.Write("null");
            }
            else {
                fOut.Write('{');
                for (int i = 0; i < enumeration.Length; i++) {
                    PrintQuotedString(enumeration[i]);
                    if (i < enumeration.Length - 1) {
                        fOut.Write(',');
                    }
                }
                fOut.Write('}');
            }
            fOut.Write(',');
            fOut.Write("defaultType=");
            PrintQuotedString(defaultType);
            fOut.Write(',');
            fOut.Write("defaultValue=");
            if (defaultValue == null) {
                fOut.Write("null");
            }
            else {
                PrintQuotedString(defaultValue.ch, defaultValue.offset,
                                  defaultValue.length);
            }
            fOut.Write(',');
            fOut.Write("nonNormalizedDefaultValue=");
            if (nonNormalizedDefaultValue == null) {
                fOut.Write("null");
            }
            else {
                PrintQuotedString(nonNormalizedDefaultValue.ch, nonNormalizedDefaultValue.offset,
                                  nonNormalizedDefaultValue.length);
            }
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // attributeDecl(String,String,String,String[],String,XMLString)
        /// <summary>End attribute list.</summary>
        public override void EndAttlist(Augmentations augs)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endAttlist(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // endAttlist()
        /// <summary>Internal entity declaration.</summary>
        public override void InternalEntityDecl(string name, XMLString text, XMLString nonNormalizedText, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("internalEntityDecl(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("text=");
            PrintQuotedString(text.ch, text.offset, text.length);
            fOut.Write(',');
            fOut.Write("nonNormalizedText=");
            PrintQuotedString(nonNormalizedText.ch, nonNormalizedText.offset,
                              nonNormalizedText.length);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // internalEntityDecl(String,XMLString)
        /// <summary>External entity declaration.</summary>
        public override void ExternalEntityDecl(string name, XMLResourceIdentifier identifier, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("externalEntityDecl(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("publicId=");
            PrintQuotedString(identifier.PublicId);
            fOut.Write(',');
            fOut.Write("systemId=");
            PrintQuotedString(identifier.LiteralSystemId);
            fOut.Write(',');
            fOut.Write("baseSystemId=");
            PrintQuotedString(identifier.BaseSystemId);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // externalEntityDecl(String,String,String)
        /// <summary>Unparsed entity declaration.</summary>
        public override void UnparsedEntityDecl(string name, XMLResourceIdentifier identifier, string notation, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("unparsedEntityDecl(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("publicId=");
            PrintQuotedString(identifier.PublicId);
            fOut.Write(',');
            fOut.Write("systemId=");
            PrintQuotedString(identifier.LiteralSystemId);
            fOut.Write(',');
            fOut.Write("baseSystemId=");
            PrintQuotedString(identifier.BaseSystemId);
            fOut.Write(',');
            fOut.Write("notation=");
            PrintQuotedString(notation);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // unparsedEntityDecl(String,String,String,String)
        /// <summary>Notation declaration.</summary>
        public override void NotationDecl(string name, XMLResourceIdentifier identifier, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("notationDecl(");
            fOut.Write("name=");
            PrintQuotedString(name);
            fOut.Write(',');
            fOut.Write("publicId=");
            PrintQuotedString(identifier.PublicId);
            fOut.Write(',');
            fOut.Write("systemId=");
            PrintQuotedString(identifier.LiteralSystemId);
            fOut.Write(',');
            fOut.Write("baseSystemId=");
            PrintQuotedString(identifier.BaseSystemId);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // notationDecl(String,String,String)
        /// <summary>Start conditional section.</summary>
        public override void StartConditional(short type, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("startConditional(");
            fOut.Write("type=");
            switch (type) {
                case XMLDTDHandlerConstants.CONDITIONAL_IGNORE: {
                    fOut.Write("CONDITIONAL_IGNORE");
                    break;
                }
                case XMLDTDHandlerConstants.CONDITIONAL_INCLUDE: {
                    fOut.Write("CONDITIONAL_INCLUDE");
                    break;
                }
                default: {
                    fOut.Write("??? ("+type+')');
                }
                    break; // PORT: Java falls out of the switch
            }
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startConditional(short)
        /// <summary>End conditional section.</summary>
        public override void EndConditional(Augmentations augs)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endConditional(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // endConditional()
        /// <summary>End DTD.</summary>
        public override void EndDTD(Augmentations augs)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endDTD(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // endDTD()
        
        //
        // XMLDTDContentModelHandler methods
        //
        /// <summary>Start content model.</summary>
        public override void StartContentModel(string elementName, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("startContentModel(");
            fOut.Write("elementName=");
            PrintQuotedString(elementName);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // startContentModel(String)
        /// <summary>Any.</summary>
        public override void Any(Augmentations augs)
        {

            PrintIndent();
            fOut.Write("any(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // any()
        /// <summary>Empty.</summary>
        public override void Empty(Augmentations augs)
        {

            PrintIndent();
            fOut.Write("empty(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // empty()
        /// <summary>Start group.</summary>
        public override void StartGroup(Augmentations augs)
        {

            PrintIndent();
            fOut.Write("startGroup(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
            fIndent++;
        }

        // childrenStartGroup()
        /// <summary>#PCDATA.</summary>
        public override void Pcdata(Augmentations augs)
        {

            PrintIndent();
            fOut.Write("pcdata(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // pcdata()
        /// <summary>Element.</summary>
        public override void Element(string elementName, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("element(");
            fOut.Write("elementName=");
            PrintQuotedString(elementName);
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // element(String)
        /// <summary>separator.</summary>
        public override void Separator(short separator, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("separator(");
            fOut.Write("separator=");
            switch (separator) {
                case XMLDTDContentModelHandlerConstants.SEPARATOR_CHOICE: {
                    fOut.Write("SEPARATOR_CHOICE");
                    break;
                }
                case XMLDTDContentModelHandlerConstants.SEPARATOR_SEQUENCE: {
                    fOut.Write("SEPARATOR_SEQUENCE");
                    break;
                }
                default: {
                    fOut.Write("??? ("+separator+')');
                }
                    break; // PORT: Java falls out of the switch
            }
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // separator(short)
        /// <summary>Occurrence.</summary>
        public override void Occurrence(short occurrence, Augmentations augs)
        {

            PrintIndent();
            fOut.Write("occurrence(");
            fOut.Write("occurrence=");
            switch (occurrence) {
                case XMLDTDContentModelHandlerConstants.OCCURS_ONE_OR_MORE: {
                    fOut.Write("OCCURS_ONE_OR_MORE");
                    break;
                }
                case XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_MORE: {
                    fOut.Write("OCCURS_ZERO_OR_MORE");
                    break;
                }
                case XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_ONE: {
                    fOut.Write("OCCURS_ZERO_OR_ONE");
                    break;
                }
                default: {
                    fOut.Write("??? ("+occurrence+')');
                }
                    break; // PORT: Java falls out of the switch
            }
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // occurrence(short)
        /// <summary>End group.</summary>
        public override void EndGroup(Augmentations augs)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endGroup(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // childrenEndGroup()
        /// <summary>End content model.</summary>
        public override void EndContentModel(Augmentations augs)
        {

            fIndent--;
            PrintIndent();
            fOut.Write("endContentModel(");
            if (augs != null) {
                fOut.Write(',');
                PrintAugmentations(augs);
            }
            fOut.WriteLine(')');
            fOut.Flush();
        }

        // endContentModel()
        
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
        protected internal virtual void PrintInScopeNamespaces()
        {
            int count = fNamespaceContext.DeclaredPrefixCount;
            if (count>0){
                for (int i = 0; i < count; i++) {
                    PrintIndent();
                    fOut.Write("declaredPrefix(");
                    fOut.Write("prefix=");
                    string prefix = fNamespaceContext.GetDeclaredPrefixAt(i);
                    PrintQuotedString(prefix);
                    fOut.Write(',');
                    fOut.Write("uri=");
                    PrintQuotedString(fNamespaceContext.GetURI(prefix));
                    fOut.WriteLine(')');
                    fOut.Flush();
                }
            }
        }

        protected internal virtual void PrintEndNamespaceMapping()
        {
            int count = fNamespaceContext.DeclaredPrefixCount;
            if (count > 0) {
                for (int i = 0; i < count; i++) {
                    PrintIndent();
                    fOut.Write("endPrefix(");
                    fOut.Write("prefix=");
                    string prefix = fNamespaceContext.GetDeclaredPrefixAt(i);
                    PrintQuotedString(prefix);
                    fOut.WriteLine(')');
                    fOut.Flush();
                }
            }
        }

        /// <summary>Prints an element.</summary>
        protected internal virtual void PrintElement(QName element, XMLAttributes attributes)
        {

            fOut.Write("element=");
            fOut.Write('{');
            fOut.Write("prefix=");
            PrintQuotedString(element.prefix);
            fOut.Write(',');
            fOut.Write("localpart=");
            PrintQuotedString(element.localpart);
            fOut.Write(',');
            fOut.Write("rawname=");
            PrintQuotedString(element.rawname);
            fOut.Write(',');
            fOut.Write("uri=");
            PrintQuotedString(element.uri);
            fOut.Write('}');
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
                    attributes.GetName(i, fQName);
                    string attrType = attributes.GetType(i);
                    string attrValue = attributes.GetValue(i);
                    string attrNonNormalizedValue = attributes.GetNonNormalizedValue(i);
                    Augmentations augs = attributes.GetAugmentations(i);
                    fOut.Write("name=");
                    fOut.Write('{');
                    fOut.Write("prefix=");
                    PrintQuotedString(fQName.prefix);
                    fOut.Write(',');
                    fOut.Write("localpart=");
                    PrintQuotedString(fQName.localpart);
                    fOut.Write(',');
                    fOut.Write("rawname=");
                    PrintQuotedString(fQName.rawname);
                    fOut.Write(',');
                    fOut.Write("uri=");
                    PrintQuotedString(fQName.uri);
                    fOut.Write('}');
                    fOut.Write(',');
                    fOut.Write("type=");
                    PrintQuotedString(attrType);
                    fOut.Write(',');
                    fOut.Write("value=");
                    PrintQuotedString(attrValue);
                    fOut.Write(',');
                    fOut.Write("nonNormalizedValue=");
                    PrintQuotedString(attrNonNormalizedValue);
                    if (attributes.IsSpecified(i) == false ) {
                       fOut.Write("(default)");
                    }
                    if (augs != null) {
                        fOut.Write(',');
                        PrintAugmentations(augs);
                    }
                    fOut.Write('}');
                }
                fOut.Write('}');
            }
        }

        // printElement(QName,XMLAttributes)
        /// <summary>Prints augmentations.</summary>
        protected internal virtual void PrintAugmentations(Augmentations augs)
        {
            fOut.Write("augs={");
            Enumeration keys = augs.Keys();
            while (keys.HasMoreElements()) {
                string key = (string)keys.NextElement();
                object value = augs.GetItem(key);
                fOut.Write(key);
                fOut.Write('#');
                fOut.Write(JavaString.ValueOf(value));
            }
            fOut.Write('}');
        }

        // printAugmentations(Augmentations)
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
        /// <summary>Prints the indent.</summary>
        protected internal virtual void PrintIndent()
        {

            for (int i = 0; i < fIndent; i++) {
                fOut.Write(' ');
            }
        }

        // printIndent()
        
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
            XMLDocumentParser parser = null;
            XMLParserConfiguration parserConfig = null;
            bool namespaces = DEFAULT_NAMESPACES;
            bool validation = DEFAULT_VALIDATION;
            bool schemaValidation = DEFAULT_SCHEMA_VALIDATION;
            bool schemaFullChecking = DEFAULT_SCHEMA_FULL_CHECKING;
            bool honourAllSchemaLocations = DEFAULT_HONOUR_ALL_SCHEMA_LOCATIONS;
            bool notifyCharRefs = DEFAULT_NOTIFY_CHAR_REFS;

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
                            parser = null;
                        }
                        catch (Exception) {
                            parserConfig = null;
                            Console.Error.WriteLine("error: Unable to instantiate parser configuration ("+parserName+")");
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
                        notifyCharRefs = option.Equals("c", StringComparison.Ordinal);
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
                    }
                    catch (Exception) {
                        Console.Error.WriteLine("error: Unable to instantiate parser configuration ("+DEFAULT_PARSER_CONFIG+")");
                        continue;
                    }
                }

                // set parser features
                if (parser == null) {
                    parser = new DocumentTracer(parserConfig);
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
                try {
                    parserConfig.SetFeature(NOTIFY_CHAR_REFS_FEATURE_ID, notifyCharRefs);
                }
                catch (XMLConfigurationException e) {
                    if (e.Type == XMLConfigurationException.NOT_RECOGNIZED) {
                        //e.printStackTrace();
                        Console.Error.WriteLine("warning: Parser does not recognize feature ("+NOTIFY_CHAR_REFS_FEATURE_ID+")");
                    }
                    else {
                        Console.Error.WriteLine("warning: Parser does not support feature ("+NOTIFY_CHAR_REFS_FEATURE_ID+")");
                    }
                }

                // parse file
                try {
                    parser.Parse(new XMLInputSource(null, arg, null));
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

            Console.Error.WriteLine("usage: java xni.DocumentTracer (options) uri ...");
            Console.Error.WriteLine();

            Console.Error.WriteLine("options:");
            Console.Error.WriteLine("  -p name     Specify parser configuration by name.");
            Console.Error.WriteLine("  -n | -N     Turn on/off namespace processing.");
            Console.Error.WriteLine("  -v | -V     Turn on/off validation.");
            Console.Error.WriteLine("  -s | -S     Turn on/off Schema validation support.");
            Console.Error.WriteLine("              NOTE: Not supported by all parser configurations.");
            Console.Error.WriteLine("  -f  | -F    Turn on/off Schema full checking.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -hs | -HS   Turn on/off honouring of all schema locations.");
            Console.Error.WriteLine("              NOTE: Requires use of -s and not supported by all parsers.");
            Console.Error.WriteLine("  -c | -C     Turn on/off character notifications");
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
            Console.Error.Write("  Char refs:  ");
            Console.Error.WriteLine(DEFAULT_NOTIFY_CHAR_REFS ? "on" : "off" );
        }

        // printUsage()
    }
}
