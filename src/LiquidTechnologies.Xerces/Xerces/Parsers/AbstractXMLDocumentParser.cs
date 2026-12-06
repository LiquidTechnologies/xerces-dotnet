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
// (org/apache/xerces/parsers/AbstractXMLDocumentParser.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>
    /// This is the base class for all XML document parsers. XMLDocumentParser
    /// provides a common implementation shared by the various document parsers
    /// in the Xerces package. While this class is provided for convenience, it
    /// does not prevent other kinds of parsers to be constructed using the XNI
    /// interfaces.
    /// </summary>
    public abstract class AbstractXMLDocumentParser : XMLParser, XMLDocumentHandler, XMLDTDHandler, XMLDTDContentModelHandler
    {
        //
        // Data
        //
        
        // state
        /// <summary>True if inside DTD.</summary>
        protected internal bool fInDTD;

        /// <summary>Document source</summary>
        protected internal XMLDocumentSource fDocumentSource;

        /// <summary>DTD source</summary>
        protected internal XMLDTDSource fDTDSource;

        /// <summary>DTD content model source</summary>
        protected internal XMLDTDContentModelSource fDTDContentModelSource;

        //
        // Constructors
        //
        /// <summary>Constructs a document parser using the default symbol table and grammar pool.</summary>
        /// <param name="config">a parser configuration from which properties and features can be retrieved</param>
        protected internal AbstractXMLDocumentParser(XMLParserConfiguration config) : base(config)
        {


            // set handlers
            config.DocumentHandler = this;
            config.DTDHandler = this;
            config.DTDContentModelHandler = this;
        }

        // <init>(XMLParserConfiguration)
        
        //
        // XMLDocumentHandler methods
        //
        /// <summary>The start of the document.</summary>
        /// <param name="locator">the system identifier of the entity if the entity is external, otherwise null</param>
        /// <param name="encoding">
        /// the auto-detected IANA encoding name of the entity stream. This value will be
        ///        null in those situations where the entity encoding is not auto-detected (e.g. internal
        ///        entities or a document entity that is parsed from a java.io.Reader)
        /// </param>
        /// <param name="namespaceContext">
        /// the namespace context in effect at the start of this document.
        ///        This object represents the current context. Implementors of this class are
        ///        responsible for copying the namespace bindings from the current context
        ///        (and its parent contexts) if that information is important
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {
        }

        // startDocument(XMLLocator,String)
        /// <summary>
        /// Notifies of the presence of an XMLDecl line in the document. If
        /// present, this method will be called immediately following the
        /// startDocument call.
        /// </summary>
        /// <param name="version">the XML version</param>
        /// <param name="encoding">the IANA encoding name of the document, or null if not specified</param>
        /// <param name="standalone">the standalone value, or null if not specified</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {
        }

        // xmlDecl(String,String,String)
        /// <summary>Notifies of the presence of the DOCTYPE line in the document.</summary>
        /// <param name="rootElement">the name of the root element</param>
        /// <param name="publicId">
        /// the public identifier if an external DTD or null if the external DTD
        ///                 is specified using SYSTEM
        /// </param>
        /// <param name="systemId">the system identifier if an external DTD, null</param>
        /// <param name="augs">additional information that may include infoset augmentations otherwise</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {
        }

        // doctypeDecl(String,String,String)
        /// <summary>
        /// The start of an element. If the document specifies the start element
        /// by using an empty tag, then the startElement method will immediately
        /// be followed by the endElement method, with no intervening methods.
        /// </summary>
        /// <param name="element">the name of the element</param>
        /// <param name="attributes">the element attributes</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
        }

        // startElement(QName,XMLAttributes)
        /// <summary>An empty element.</summary>
        /// <param name="element">the name of the element</param>
        /// <param name="attributes">the element attributes</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            StartElement(element, attributes, augs);
            EndElement(element, augs);
        }

        // emptyElement(QName,XMLAttributes)
        /// <summary>Character content.</summary>
        /// <param name="text">the content</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void Characters(XMLString text, Augmentations augs)
        {
        }

        // characters(XMLString)
        /// <summary>
        /// Ignorable whitespace. For this method to be called, the document
        /// source must have some way of determining that the text containing
        /// only whitespace characters should be considered ignorable. For
        /// example, the validator can determine if a length of whitespace
        /// characters in the document are ignorable based on the element
        /// content model.
        /// </summary>
        /// <param name="text">the ignorable whitespace</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
        }

        // ignorableWhitespace(XMLString)
        /// <summary>The end of an element.</summary>
        /// <param name="element">yhe name of the element</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void EndElement(QName element, Augmentations augs)
        {
        }

        // endElement(QName)
        /// <summary>The start of a CDATA section.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void StartCDATA(Augmentations augs)
        {
        }

        // startCDATA()
        /// <summary>The end of a CDATA section.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void EndCDATA(Augmentations augs)
        {
        }

        // endCDATA()
        /// <summary>The end of the document.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void EndDocument(Augmentations augs)
        {
        }

        // endDocument()
        /// <summary>
        /// This method notifies the start of an entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">the name of the entity</param>
        /// <param name="identifier">the resource identifier</param>
        /// <param name="encoding">
        /// the auto-detected IANA encoding name of the entity stream. This value
        ///        will be null in those situations where the entity encoding is not auto-detected
        ///        (e.g. internal entities or a document entity that is parsed from a java.io.Reader)
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">if an error occurs. This should be handled by implementations of <see cref="LiquidTechnologies.Xerces.Xni.XMLDocumentHandler"/>.</exception>
        public virtual void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
        }

        // startGeneralEntity(String,XMLResourceIdentifier,String,Augmentations)
        /// <summary>
        /// Notifies of the presence of a TextDecl line in an entity. If present,
        /// this method will be called immediately following the startEntity call.
        ///
        /// <strong>Note:</strong> This method will never be called for the
        /// document entity; it is only called for external general entities
        /// referenced in document content.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="version">the XML version, or null if not specified</param>
        /// <param name="encoding">the IANA encoding name of the entity</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void TextDecl(string version, string encoding, Augmentations augs)
        {
        }

        // textDecl(String, String, Augmentations)
        /// <summary>
        /// This method notifies the end of an entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">the name of the entity</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void EndGeneralEntity(string name, Augmentations augs)
        {
        }

        // endGeneralEntity(String,Augmentations)
        /// <summary>A comment.</summary>
        /// <param name="text">the text in the comment</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by application to signal an error</exception>
        public virtual void Comment(XMLString text, Augmentations augs)
        {
        }

        // comment (XMLString, Augmentations)
        /// <summary>
        /// A processing instruction. Processing instructions consist of a
        /// target name and, optionally, text data. The data is only meaningful
        /// to the application.
        ///
        /// Typically, a processing instruction's data will contain a series
        /// of pseudo-attributes. These pseudo-attributes follow the form of
        /// element attributes but are <strong>not</strong> parsed or presented
        /// to the application as anything other than text. The application is
        /// responsible for parsing the data.
        /// </summary>
        /// <param name="target">the target</param>
        /// <param name="data">the data or null if none specified</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
        }

        // setDocumentSource
        /// <summary>Returns the document source</summary>
        public virtual XMLDocumentSource DocumentSource
        {
            get
            {
                return fDocumentSource;
            }
            // <summary>Sets the document source</summary>
            set
            {
                fDocumentSource = value;
            }
        }

        // getDocumentSource
        //
        // XMLDTDHandler methods
        //
        /// <summary>The start of the DTD.</summary>
        /// <param name="locator">
        /// the document locator, or null if the document
        ///                 location cannot be reported during the parsing of
        ///                 the document DTD. However, it is <em>strongly</em>
        ///                 recommended that a locator be supplied that can
        ///                 at least report the base URI of the DTD.
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void StartDTD(XMLLocator locator, Augmentations augs)
        {
            fInDTD = true;
        }

        // startDTD(XMLLocator)
        /// <summary>The start of the DTD external subset.</summary>
        /// <param name="augmentations">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void StartExternalSubset(XMLResourceIdentifier identifier, Augmentations augmentations)
        {
        }

        // startExternalSubset(Augmentations)
        /// <summary>The end of the DTD external subset.</summary>
        /// <param name="augmentations">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void EndExternalSubset(Augmentations augmentations)
        {
        }

        // endExternalSubset(Augmentations)
        /// <summary>
        /// This method notifies the start of an entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="identifier">The resource identifier.</param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">if an error occurs. This should be handled by implementations of <see cref="LiquidTechnologies.Xerces.Xni.XMLDocumentHandler"/>.</exception>
        public virtual void StartParameterEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
        }

        // startParameterEntity(String,XMLResourceIdentifier,String,Augmentations)
        /// <summary>
        /// This method notifies the end of an entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndParameterEntity(string name, Augmentations augs)
        {
        }

        // endParameterEntity(String,Augmentations)
        /// <summary>Characters within an IGNORE conditional section.</summary>
        /// <param name="text">The ignored text.</param>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void IgnoredCharacters(XMLString text, Augmentations augs)
        {
        }

        // ignoredCharacters(XMLString, Augmentations)
        /// <summary>An element declaration.</summary>
        /// <param name="name">The name of the element.</param>
        /// <param name="contentModel">The element content model.</param>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void ElementDecl(string name, string contentModel, Augmentations augs)
        {
        }

        // elementDecl(String,String)
        /// <summary>The start of an attribute list.</summary>
        /// <param name="elementName">
        /// The name of the element that this attribute
        ///                    list is associated with.
        /// </param>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void StartAttlist(string elementName, Augmentations augs)
        {
        }

        // startAttlist(String)
        /// <summary>An attribute declaration.</summary>
        /// <param name="elementName">
        /// The name of the element that this attribute
        ///                      is associated with.
        /// </param>
        /// <param name="attributeName">The name of the attribute.</param>
        /// <param name="type">
        /// The attribute type. This value will be one of
        ///                      the following: "CDATA", "ENTITY", "ENTITIES",
        ///                      "ENUMERATION", "ID", "IDREF", "IDREFS",
        ///                      "NMTOKEN", "NMTOKENS", or "NOTATION".
        /// </param>
        /// <param name="enumeration">
        /// If the type has the value "ENUMERATION" or
        ///                      "NOTATION", this array holds the allowed attribute
        ///                      values; otherwise, this array is null.
        /// </param>
        /// <param name="defaultType">
        /// The attribute default type. This value will be
        ///                      one of the following: "#FIXED", "#IMPLIED",
        ///                      "#REQUIRED", or null.
        /// </param>
        /// <param name="defaultValue">
        /// The attribute default value, or null if no
        ///                      default value is specified.
        /// </param>
        /// <param name="nonNormalizedDefaultValue">
        /// The attribute default value with no normalization
        ///                      performed, or null if no default value is specified.
        /// </param>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void AttributeDecl(string elementName, string attributeName, string type, string[] enumeration, string defaultType, XMLString defaultValue, XMLString nonNormalizedDefaultValue, Augmentations augs)
        {
        }

        // attributeDecl(String,String,String,String[],String,XMLString, XMLString, Augmentations)
        /// <summary>The end of an attribute list.</summary>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void EndAttlist(Augmentations augs)
        {
        }

        // endAttlist()
        /// <summary>An internal entity declaration.</summary>
        /// <param name="name">
        /// The name of the entity. Parameter entity names start with
        ///             '%', whereas the name of a general entity is just the
        ///             entity name.
        /// </param>
        /// <param name="text">The value of the entity.</param>
        /// <param name="nonNormalizedText">
        /// The non-normalized value of the entity. This
        ///             value contains the same sequence of characters that was in
        ///             the internal entity declaration, without any entity
        ///             references expanded.
        /// </param>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void InternalEntityDecl(string name, XMLString text, XMLString nonNormalizedText, Augmentations augs)
        {
        }

        // internalEntityDecl(String,XMLString,XMLString)
        /// <summary>An external entity declaration.</summary>
        /// <param name="name">
        /// the name of the entity. Parameter entity names start with '%', whereas
        ///             the name of a general entity is just the entity name
        /// </param>
        /// <param name="identifier">
        /// an object containing all location information pertinent to this
        ///                   external entity
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void ExternalEntityDecl(string name, XMLResourceIdentifier identifier, Augmentations augs)
        {
        }

        // externalEntityDecl(String,XMLResourceIdentifier, Augmentations)
        /// <summary>An unparsed entity declaration.</summary>
        /// <param name="name">the name of the entity</param>
        /// <param name="identifier">
        /// an object containing all location information pertinent to this
        ///                   unparsed entity declaration
        /// </param>
        /// <param name="notation">the name of the notation</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void UnparsedEntityDecl(string name, XMLResourceIdentifier identifier, string notation, Augmentations augs)
        {
        }

        // unparsedEntityDecl(String,XMLResourceIdentifier, String, Augmentations)
        /// <summary>A notation declaration</summary>
        /// <param name="name">the name of the notation</param>
        /// <param name="identifier">an object containing all location information pertinent to this notation</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void NotationDecl(string name, XMLResourceIdentifier identifier, Augmentations augs)
        {
        }

        // notationDecl(String,XMLResourceIdentifier, Augmentations)
        /// <summary>The start of a conditional section.</summary>
        /// <param name="type">
        /// the type of the conditional section. This value will either be
        ///             CONDITIONAL_INCLUDE or CONDITIONAL_IGNORE
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDHandler.CONDITIONAL_INCLUDE"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDHandler.CONDITIONAL_IGNORE"/>
        public virtual void StartConditional(short type, Augmentations augs)
        {
        }

        // startConditional(short)
        /// <summary>The end of a conditional section.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void EndConditional(Augmentations augs)
        {
        }

        // endConditional()
        /// <summary>The end of the DTD.</summary>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void EndDTD(Augmentations augs)
        {
            fInDTD = false;
        }

        public virtual XMLDTDSource DTDSource
        {
            get
            {
                return fDTDSource;
            }
            set
            {
                fDTDSource = value;
            }
        }

        //
        // XMLDTDContentModelHandler methods
        //
        /// <summary>
        /// The start of a content model. Depending on the type of the content
        /// model, specific methods may be called between the call to the
        /// startContentModel method and the call to the endContentModel method.
        /// </summary>
        /// <param name="elementName">the name of the element</param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void StartContentModel(string elementName, Augmentations augs)
        {
        }

        // startContentModel(String, Augmentations)
        /// <summary>A content model of ANY.</summary>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="Empty"/>
        /// <seealso cref="StartGroup"/>
        public virtual void Any(Augmentations augs)
        {
        }

        // any(Augmentations)
        /// <summary>A content model of EMPTY.</summary>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="Any"/>
        /// <seealso cref="StartGroup"/>
        public virtual void Empty(Augmentations augs)
        {
        }

        // empty(Augmentations)
        /// <summary>
        /// A start of either a mixed or children content model. A mixed
        /// content model will immediately be followed by a call to the
        /// <c>pcdata()</c> method. A children content model will
        /// contain additional groups and/or elements.
        /// </summary>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="Any"/>
        /// <seealso cref="Empty"/>
        public virtual void StartGroup(Augmentations augs)
        {
        }

        // stargGroup(Augmentations)
        /// <summary>
        /// The appearance of "#PCDATA" within a group signifying a
        /// mixed content model. This method will be the first called
        /// following the content model's <c>startGroup()</c>.
        /// </summary>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="StartGroup"/>
        public virtual void Pcdata(Augmentations augs)
        {
        }

        // pcdata(Augmentations)
        /// <summary>A referenced element in a mixed or children content model.</summary>
        /// <param name="elementName">The name of the referenced element.</param>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void Element(string elementName, Augmentations augs)
        {
        }

        // element(String, Augmentations)
        /// <summary>
        /// The separator between choices or sequences of a mixed or children
        /// content model.
        /// </summary>
        /// <param name="separator">The type of children separator.</param>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="SEPARATOR_CHOICE"/>
        /// <seealso cref="SEPARATOR_SEQUENCE"/>
        public virtual void Separator(short separator, Augmentations augs)
        {
        }

        // separator(short, Augmentations)
        /// <summary>
        /// The occurrence count for a child in a children content model or
        /// for the mixed content model group.
        /// </summary>
        /// <param name="occurrence">
        /// The occurrence count for the last element
        ///                   or group.
        /// </param>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="OCCURS_ZERO_OR_ONE"/>
        /// <seealso cref="OCCURS_ZERO_OR_MORE"/>
        /// <seealso cref="OCCURS_ONE_OR_MORE"/>
        public virtual void Occurrence(short occurrence, Augmentations augs)
        {
        }

        // occurence(short, Augmentations)
        /// <summary>The end of a group for mixed or children content models.</summary>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void EndGroup(Augmentations augs)
        {
        }

        // endGroup(Augmentations)
        /// <summary>The end of a content model.</summary>
        /// <param name="augs">
        /// additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void EndContentModel(Augmentations augs)
        {
        }

        // get content model source
        public virtual XMLDTDContentModelSource DTDContentModelSource
        {
            get
            {
                return fDTDContentModelSource;
            }
            set
            {
                fDTDContentModelSource = value;
            }
        }

        //
        // Protected methods
        //
        protected internal override void Reset()
        {
            base.Reset();
            fInDTD = false;
        }

        // reset()
    }
}
