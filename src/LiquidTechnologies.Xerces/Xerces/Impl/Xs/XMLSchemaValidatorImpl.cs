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
// (org/apache/xerces/impl/xs/XMLSchemaValidatorImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs.Assertion;
using LiquidTechnologies.Xerces.Impl.Xs.Identity;
using LiquidTechnologies.Xerces.Impl.Xs.Models;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using MalformedURIException = LiquidTechnologies.Xerces.Util.URI.MalformedURIException;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// The XML Schema validator. The validator implements a document
    /// filter: receiving document events from the scanner; validating
    /// the content and structure; augmenting the InfoSet, if applicable;
    /// and notifying the parser of the information resulting from the
    /// validation process.
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://xml.org/sax/features/validation</li>
    ///  <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///  <li>http://apache.org/xml/properties/internal/entity-resolver</li>
    /// </ul>
    /// </summary>
    public class XMLSchemaValidatorImpl : XMLSchemaValidator, XMLComponent, XMLDocumentFilter, RevalidationHandler
    {
        //
        // XMLComponent methods
        //
        /// <summary>
        /// Returns a list of feature identifiers that are recognized by
        /// this component. This method may return null if no features
        /// are recognized by this component.
        /// </summary>
        public virtual string[] RecognizedFeatures
        {
            get
            {
                return (string[]) (RECOGNIZED_FEATURES.Clone());
            }
        }

        // getRecognizedFeatures():String[]
        /// <summary>
        /// Sets the state of a feature. This method is called by the component
        /// manager any time after reset when a feature changes state.
        ///
        /// <strong>Note:</strong> Components should silently ignore features
        /// that do not affect the operation of the component.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="state">The state of the feature.</param>
        /// <exception cref="SAXNotRecognizedException">
        /// The component should not throw
        ///                                   this exception.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// The component should not throw
        ///                                  this exception.
        /// </exception>
        public virtual void SetFeature(string featureId, bool state)
        {
        }

        // setFeature(String,boolean)
        /// <summary>
        /// Returns a list of property identifiers that are recognized by
        /// this component. This method may return null if no properties
        /// are recognized by this component.
        /// </summary>
        public virtual string[] RecognizedProperties
        {
            get
            {
                return (string[]) (RECOGNIZED_PROPERTIES.Clone());
            }
        }

        // getRecognizedProperties():String[]
        /// <summary>
        /// Sets the value of a property. This method is called by the component
        /// manager any time after reset when a property changes value.
        ///
        /// <strong>Note:</strong> Components should silently ignore properties
        /// that do not affect the operation of the component.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The value of the property.</param>
        /// <exception cref="SAXNotRecognizedException">
        /// The component should not throw
        ///                                   this exception.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// The component should not throw
        ///                                  this exception.
        /// </exception>
        public virtual void SetProperty(string propertyId, object value)
        {
            if (propertyId.Equals(ROOT_TYPE_DEF, StringComparison.Ordinal)) {
                if (value == null) {
                    fRootTypeQName = null;
                    fRootTypeDefinition = null;
                }
                else if (value is LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName) {
                    fRootTypeQName = (LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName) value;
                    fRootTypeDefinition = null;
                }
                else {
                    fRootTypeDefinition = (XSTypeDefinition) value;
                    fRootTypeQName = null;
                }
            }
            else if (propertyId.Equals(ROOT_ELEMENT_DECL, StringComparison.Ordinal)) {
                if (value == null) {
                    fRootElementDeclQName = null;
                    fRootElementDeclaration = null;
                }
                else if (value is LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName) {
                    fRootElementDeclQName = (LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName) value;
                    fRootElementDeclaration = null;
                }
                else {
                    fRootElementDeclaration = (XSElementDecl) value;
                    fRootElementDeclQName = null;
                }
            }
            else if (propertyId.Equals(XML_SCHEMA_VERSION, StringComparison.Ordinal)) {
                fSchemaLoader.SetProperty(XML_SCHEMA_VERSION, value);
                fSchemaVersion = fSchemaLoader.SchemaVersion;
                fXSConstraints = fSchemaLoader.XSConstraints;
                if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    if (fIDContext == null) {
                        fIDContext = new IDContext();
                    }
                    fValidationState.SetIDContext(fIDContext);
                }
                else {
                    fValidationState.SetIDContext(null);
                    fValidationState.DatatypeXMLVersion = Constants.XML_VERSION_1_0;
                }
            }
        }

        // setProperty(String,Object)
        /// <summary>
        /// Returns the default state for a feature, or null if this
        /// component does not want to report a default value for this
        /// feature.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        public virtual bool? GetFeatureDefault(string featureId)
        {
            for (int i = 0; i < RECOGNIZED_FEATURES.Length; i++) {
                if (RECOGNIZED_FEATURES[i].Equals(featureId, StringComparison.Ordinal)) {
                    return FEATURE_DEFAULTS[i];
                }
            }
            return null;
        }

        // getFeatureDefault(String):Boolean
        /// <summary>
        /// Returns the default state for a property, or null if this
        /// component does not want to report a default value for this
        /// property.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        public virtual object GetPropertyDefault(string propertyId)
        {
            for (int i = 0; i < RECOGNIZED_PROPERTIES.Length; i++) {
                if (RECOGNIZED_PROPERTIES[i].Equals(propertyId, StringComparison.Ordinal)) {
                    return PROPERTY_DEFAULTS[i];
                }
            }
            return null;
        }

        // setDocumentHandler(XMLDocumentHandler)
        /// <summary>Returns the document handler</summary>
        public virtual XMLDocumentHandler DocumentHandler
        {
            get
            {
                return fDocumentHandler;
            }
            // <summary>Sets the document handler to receive information about the document.</summary>
            set
            {
                fDocumentHandler = value;
            }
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
        /// <summary>The start of the document.</summary>
        /// <param name="locator">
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
        /// <param name="namespaceContext">
        /// The namespace context in effect at the
        ///                 start of this document.
        ///                 This object represents the current context.
        ///                 Implementors of this class are responsible
        ///                 for copying the namespace bindings from the
        ///                 the current context (and its parent contexts)
        ///                 if that information is important.
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {

            fValidationState.SetNamespaceSupport(namespaceContext);
            fState4XsiType.SetNamespaceSupport(namespaceContext);
            fState4ApplyDefault.SetNamespaceSupport(namespaceContext);
            fLocator = locator;

            HandleStartDocument(locator, encoding);
            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.StartDocument(locator, encoding, namespaceContext, augs);
            }

            fNamespaceContext = namespaceContext;
            fAssertionValidator = new XSDAssertionValidator(this);
        }

        // startDocument(XMLLocator,String)
        /// <summary>
        /// Notifies of the presence of an XMLDecl line in the document. If
        /// present, this method will be called immediately following the
        /// startDocument call.
        /// </summary>
        /// <param name="version">The XML version.</param>
        /// <param name="encoding">
        /// The IANA encoding name of the document, or null if
        ///                   not specified.
        /// </param>
        /// <param name="standalone">The standalone value, or null if not specified.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {

            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.XmlDecl(version, encoding, standalone, augs);
            }

            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                if (fDatatypeXMLVersion == null) {
                    fValidationState.DatatypeXMLVersion = "1.0".Equals(version, StringComparison.Ordinal)
                            ? Constants.XML_VERSION_1_0 : Constants.XML_VERSION_1_1;
                }
            }
        }

        // xmlDecl(String,String,String)
        /// <summary>Notifies of the presence of the DOCTYPE line in the document.</summary>
        /// <param name="rootElement">The name of the root element.</param>
        /// <param name="publicId">
        /// The public identifier if an external DTD or null
        ///                    if the external DTD is specified using SYSTEM.
        /// </param>
        /// <param name="systemId">
        /// The system identifier if an external DTD, null
        ///                    otherwise.
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {

            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.DoctypeDecl(rootElement, publicId, systemId, augs);
            }
        }

        // doctypeDecl(String,String,String)
        /// <summary>The start of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            Augmentations modifiedAugs = HandleStartElement(element, attributes, augs);
            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.StartElement(element, attributes, modifiedAugs);
            }
        }

        // startElement(QName,XMLAttributes, Augmentations)
        /// <summary>An empty element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            Augmentations modifiedAugs = HandleStartElement(element, attributes, augs);

            // in the case where there is a {value constraint}, and the element
            // doesn't have any text content, change emptyElement call to
            // start + characters + end
            fDefaultValue = null;
            // fElementDepth == -2 indicates that the schema validator was removed
            // from the pipeline. then we don't need to call handleEndElement.
            if (fElementDepth != -2)
                modifiedAugs = HandleEndElement(element, modifiedAugs);

            // call handlers
            if (fDocumentHandler != null) {
                if (!fSchemaElementDefault || fDefaultValue == null) {
                    fDocumentHandler.EmptyElement(element, attributes, modifiedAugs);
                } else {
                    fDocumentHandler.StartElement(element, attributes, modifiedAugs);
                    fDocumentHandler.Characters(fDefaultValue, null);
                    fDocumentHandler.EndElement(element, modifiedAugs);
                }
            }
        }

        // emptyElement(QName,XMLAttributes, Augmentations)
        /// <summary>Character content.</summary>
        /// <param name="text">The content.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void Characters(XMLString text, Augmentations augs)
        {

            text = HandleCharacters(text);
            // call handlers
            if (fDocumentHandler != null) {
                if (fNormalizeData && fUnionType) {
                    // for union types we can't normalize data
                    // thus we only need to send augs information if any;
                    // the normalized data for union will be send
                    // after normalization is performed (at the endElement())
                    if (augs != null)
                        fDocumentHandler.Characters(fEmptyXMLStr, augs);
                } else {
                    fDocumentHandler.Characters(text, augs);
                }
            }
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
        /// <param name="text">The ignorable whitespace.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void IgnorableWhitespace(XMLString text, Augmentations augs)
        {

            HandleIgnorableWhitespace(text);
            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.IgnorableWhitespace(text, augs);
            }
        }

        // ignorableWhitespace(XMLString)
        /// <summary>The end of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndElement(QName element, Augmentations augs)
        {

            // in the case where there is a {value constraint}, and the element
            // doesn't have any text content, add a characters call.
            fDefaultValue = null;
            Augmentations modifiedAugs = HandleEndElement(element, augs);
            // call handlers
            if (fDocumentHandler != null) {
                if (!fSchemaElementDefault || fDefaultValue == null) {
                    fDocumentHandler.EndElement(element, modifiedAugs);
                } else {
                    fDocumentHandler.Characters(fDefaultValue, null);
                    fDocumentHandler.EndElement(element, modifiedAugs);
                }
            }
        }

        // endElement(QName, Augmentations)
        /// <summary>The start of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartCDATA(Augmentations augs)
        {

            // REVISIT: what should we do here if schema normalization is on??
            fInCDATA = true;
            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.StartCDATA(augs);
            }
        }

        // startCDATA()
        /// <summary>The end of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndCDATA(Augmentations augs)
        {

            // call handlers
            fInCDATA = false;
            if (fDocumentHandler != null) {
                fDocumentHandler.EndCDATA(augs);
            }
        }

        // endCDATA()
        /// <summary>The end of the document.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndDocument(Augmentations augs)
        {

            HandleEndDocument();

            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.EndDocument(augs);
            }
            fLocator = null;
            fAssertionValidator = null;
        }

        // endDocument(Augmentations)
        
        //
        // DOMRevalidationHandler methods
        //
        public virtual bool CharacterData(string data, Augmentations augs)
        {

            fSawText = fSawText || data.Length > 0;

            // REVISIT: this methods basically duplicates implementation of
            //          handleCharacters(). We should be able to reuse some code

            // if whitespace == -1 skip normalization, because it is a complexType
            // or a union type.
            if (fNormalizeData && fWhiteSpace != -1 && fWhiteSpace != XSSimpleTypeConstants.WS_PRESERVE) {
                // normalize data
                NormalizeWhitespace(data, fWhiteSpace == XSSimpleTypeConstants.WS_COLLAPSE);
                fBuffer.Append(fNormalizedStr.ch, fNormalizedStr.offset, fNormalizedStr.length);
            } else {
                if (fAppendBuffer)
                    fBuffer.Append(data);
            }

            // When it's a complex type with element-only content, we need to
            // find out whether the content contains any non-whitespace character.
            bool allWhiteSpace = true;
            if (fCurrentType != null
                && fCurrentType.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                XSComplexTypeDecl ctype = (XSComplexTypeDecl) fCurrentType;
                if (ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_ELEMENT) {
                    // data outside of element content
                    for (int i = 0; i < data.Length; i++) {
                        if (!XMLChar.IsSpace(data[i])) {
                            allWhiteSpace = false;
                            fSawCharacters = true;
                            break;
                        }
                    }
                }
            }

            return allWhiteSpace;
        }

        public virtual void ElementDefault(string data)
        {
            // no-op
        }

        //
        // XMLDocumentHandler and XMLDTDHandler methods
        //
        /// <summary>
        /// This method notifies the start of a general entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">The name of the general entity.</param>
        /// <param name="identifier">The resource identifier.</param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {

            // REVISIT: what should happen if normalize_data_ is on??
            fEntityRef = true;
            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.StartGeneralEntity(name, identifier, encoding, augs);
            }
        }

        // startEntity(String,String,String,String,String)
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
        /// <param name="version">The XML version, or null if not specified.</param>
        /// <param name="encoding">The IANA encoding name of the entity.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void TextDecl(string version, string encoding, Augmentations augs)
        {

            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.TextDecl(version, encoding, augs);
            }
        }

        // textDecl(String,String)
        /// <summary>A comment.</summary>
        /// <param name="text">The text in the comment.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by application to signal an error.</exception>
        public virtual void Comment(XMLString text, Augmentations augs)
        {

            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1 && fCommentsAndPIsForAssert) {
                fAssertionValidator.Comment(text);
            }

            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.Comment(text, augs);
            }
        }

        // comment(XMLString)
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
        /// <param name="target">The target.</param>
        /// <param name="data">The data or null if none specified.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {

            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1 && fCommentsAndPIsForAssert) {
                fAssertionValidator.ProcessingInstruction(target, data);
            }

            // call handlers
            if (fDocumentHandler != null) {
                fDocumentHandler.ProcessingInstruction(target, data, augs);
            }
        }

        // processingInstruction(String,XMLString)
        /// <summary>
        /// This method notifies the end of a general entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndGeneralEntity(string name, Augmentations augs)
        {

            // call handlers
            fEntityRef = false;
            if (fDocumentHandler != null) {
                fDocumentHandler.EndGeneralEntity(name, augs);
            }
        }

        // endEntity(String)
        
        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLSchemaValidatorImpl()
        {
            fState4XsiType.SetExtraChecking(false);
            fState4ApplyDefault.SetFacetChecking(false);
            fSchemaVersion = fSchemaLoader.SchemaVersion;
            fXSConstraints = fSchemaLoader.XSConstraints;
            fTypeAlternativeValidator = new XSDTypeAlternativeValidator(this);
        }

        // <init>()
        
        /*
        * Resets the component. The component can query the component manager
        * about any features and properties that affect the operation of the
        * component.
        *
        * @param componentManager The component manager.
        *
        * @throws XMLConfigurationException
        */
        public virtual void Reset(XMLComponentManager componentManager)
        {

            fIdConstraint = false;
            //reset XSDDescription
            fLocationPairs.Clear();
            fExpandedLocationPairs.Clear();

            // cleanup id table
            fValidationState.ResetIDTables();

            // reset schema loader
            fSchemaLoader.Reset(componentManager);

            // initialize state
            fCurrentElemDecl = null;
            fCurrentCM = null;
            fCurrCMState = null;
            fSkipValidationDepth = -1;
            fNFullValidationDepth = -1;
            fNNoneValidationDepth = -1;
            fElementDepth = -1;
            fSubElement = false;
            fSchemaDynamicValidation = false;

            // datatype normalization
            fEntityRef = false;
            fInCDATA = false;

            fMatcherStack.Clear();

            // get error reporter
            fXSIErrorReporter.Reset((XMLErrorReporter) componentManager.GetProperty(ERROR_REPORTER));

            try {
                bool parser_settings = componentManager.GetFeature(PARSER_SETTINGS);

                if (!parser_settings) {
                    // parser settings feature is not supported

                    fValidationManager.AddValidationState(fValidationState);
                    // the node limit on the SecurityManager may have changed so need to refresh
                    nodeFactory.Reset();
                    // Re-parse external schema location properties
                    XMLSchemaLoader.ProcessExternalHints(
                                               fExternalSchemas,
                                               fExternalNoNamespaceSchema,
                                               fLocationPairs,
                                               fXSIErrorReporter.fErrorReporter);
                }
            }
            catch (XMLConfigurationException){
               // NO OP
            }

            // pass the component manager to the factory..
            nodeFactory.Reset(componentManager);

            // get symbol table. if it's a new one, add symbols to it.
            SymbolTable symbolTable = (SymbolTable) componentManager.GetProperty(SYMBOL_TABLE);
            if (symbolTable != fSymbolTable) {
                fSymbolTable = symbolTable;
            }

            try {
                fNamespaceGrowth = componentManager.GetFeature(NAMESPACE_GROWTH);
            } catch (XMLConfigurationException) {
                fNamespaceGrowth = false;
            }

            try {
                fDynamicValidation = componentManager.GetFeature(DYNAMIC_VALIDATION);
            } catch (XMLConfigurationException) {
                fDynamicValidation = false;
            }

            if (fDynamicValidation) {
                fDoValidation = true;
            } else {
                try {
                    fDoValidation = componentManager.GetFeature(VALIDATION);
                } catch (XMLConfigurationException) {
                    fDoValidation = false;
                }
            }

            if (fDoValidation) {
                try {
                    fDoValidation = componentManager.GetFeature(XMLSchemaValidatorImpl.SCHEMA_VALIDATION);
                } catch (XMLConfigurationException) {
                }
            }

            try {
                fFullChecking = componentManager.GetFeature(SCHEMA_FULL_CHECKING);
            } catch (XMLConfigurationException) {
                fFullChecking = false;
            }

            try {
                fNormalizeData = componentManager.GetFeature(NORMALIZE_DATA);
            } catch (XMLConfigurationException) {
                fNormalizeData = false;
            }

            try {
                fSchemaElementDefault = componentManager.GetFeature(SCHEMA_ELEMENT_DEFAULT);
            } catch (XMLConfigurationException) {
                fSchemaElementDefault = false;
            }

            try {
                fAugPSVI = componentManager.GetFeature(SCHEMA_AUGMENT_PSVI);
            } catch (XMLConfigurationException) {
                fAugPSVI = true;
            }
            try {
                fSchemaType =
                    (string) componentManager.GetProperty(
                        Constants.JAXP_PROPERTY_PREFIX + Constants.SCHEMA_LANGUAGE);
            } catch (XMLConfigurationException) {
                fSchemaType = null;
            }

            try {
                fUseGrammarPoolOnly = componentManager.GetFeature(USE_GRAMMAR_POOL_ONLY);
            }
            catch (XMLConfigurationException) {
                fUseGrammarPoolOnly = false;
            }

            fEntityResolver = (XMLEntityResolver) componentManager.GetProperty(ENTITY_MANAGER);

            // reset ID Context
            if (fIDContext != null) {
                fIDContext.Clear();
            }

            TypeValidatorHelper typeValidatorHelper = TypeValidatorHelper.GetInstance(fSchemaVersion);

            fValidationManager = (ValidationManager) componentManager.GetProperty(VALIDATION_MANAGER);
            fValidationManager.AddValidationState(fValidationState);
            fValidationState.SetSymbolTable(fSymbolTable);
            fValidationState.TypeValidatorHelper = typeValidatorHelper;

            try {
                object rootType = componentManager.GetProperty(ROOT_TYPE_DEF);
                if (rootType == null) {
                    fRootTypeQName = null;
                    fRootTypeDefinition = null;
                }
                else if (rootType is LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName) {
                    fRootTypeQName = (LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName) rootType;
                    fRootTypeDefinition = null;
                }
                else {
                    fRootTypeDefinition = (XSTypeDefinition) rootType;
                    fRootTypeQName = null;
                }
            }
            catch (XMLConfigurationException) {
                fRootTypeQName = null;
                fRootTypeDefinition = null;
            }

            try {
                object rootDecl = componentManager.GetProperty(ROOT_ELEMENT_DECL);
                if (rootDecl == null) {
                    fRootElementDeclQName = null;
                    fRootElementDeclaration = null;
                }
                else if (rootDecl is LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName) {
                    fRootElementDeclQName = (LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName) rootDecl;
                    fRootElementDeclaration = null;
                }
                else {
                    fRootElementDeclaration = (XSElementDecl) rootDecl;
                    fRootElementDeclQName = null;
                }
            }
            catch (XMLConfigurationException) {
                fRootElementDeclQName = null;
                fRootElementDeclaration = null;
            }

            bool ignoreXSIType;
            try {
                ignoreXSIType = componentManager.GetFeature(IGNORE_XSI_TYPE);
            }
            catch (XMLConfigurationException) {
                ignoreXSIType = false;
            }
            // An initial value of -1 means that the root element considers itself
            // below the depth where xsi:type stopped being ignored (which means that
            // xsi:type attributes will not be ignored for the entire document)
            fIgnoreXSITypeDepth = ignoreXSIType ? 0 : -1;

            try {
                fIDCChecking = componentManager.GetFeature(IDENTITY_CONSTRAINT_CHECKING);
            }
            catch (XMLConfigurationException) {
                fIDCChecking = true;
            }

            try {
                fValidationState.SetIdIdrefChecking(componentManager.GetFeature(ID_IDREF_CHECKING));
            }
            catch (XMLConfigurationException) {
                fValidationState.SetIdIdrefChecking(true);
            }

            try {
                fValidationState.SetUnparsedEntityChecking(componentManager.GetFeature(UNPARSED_ENTITY_CHECKING));
            }
            catch (XMLConfigurationException) {
                fValidationState.SetUnparsedEntityChecking(true);
            }

            try {
                fTypeAlternativesChecking = componentManager.GetFeature(TYPE_ALTERNATIVES_CHECKING);
            }
            catch (XMLConfigurationException) {
                fTypeAlternativesChecking = true;
            }

            try {
                fCommentsAndPIsForAssert = componentManager.GetFeature(ASSERT_COMMENT_PI_CHECKING);
            }
            catch (XMLConfigurationException) {
                fCommentsAndPIsForAssert = true;
            }

            // get schema location properties
            try {
                fExternalSchemas = (string) componentManager.GetProperty(SCHEMA_LOCATION);
                fExternalNoNamespaceSchema =
                    (string) componentManager.GetProperty(SCHEMA_NONS_LOCATION);
            } catch (XMLConfigurationException) {
                fExternalSchemas = null;
                fExternalNoNamespaceSchema = null;
            }

            // get datatype xml version
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                try {
                    object xmlVer = componentManager.GetProperty(DATATYPE_XML_VERSION);
                    if (xmlVer is string) {
                        fDatatypeXMLVersion = (string) xmlVer;
                        if ("1.1".Equals(xmlVer)) {
                            fValidationState.DatatypeXMLVersion = Constants.XML_VERSION_1_1;
                        }
                        else {
                            fValidationState.DatatypeXMLVersion = Constants.XML_VERSION_1_0;
                        }
                    }
                }
                catch (XMLConfigurationException) {
                    fDatatypeXMLVersion = null;
                    fValidationState.DatatypeXMLVersion = Constants.XML_VERSION_1_0;
                }
            }

            // store the external schema locations. they are set when reset is called,
            // so any other schemaLocation declaration for the same namespace will be
            // effectively ignored. becuase we choose to take first location hint
            // available for a particular namespace.
            XMLSchemaLoader.ProcessExternalHints(
                fExternalSchemas,
                fExternalNoNamespaceSchema,
                fLocationPairs,
                fXSIErrorReporter.fErrorReporter);

            try {
                fJaxpSchemaSource = componentManager.GetProperty(JAXP_SCHEMA_SOURCE);
            } catch (XMLConfigurationException) {
                fJaxpSchemaSource = null;

            }

            // clear grammars, and put the one for schema namespace there
            try {
                fGrammarPool = (XMLGrammarPool) componentManager.GetProperty(XMLGRAMMAR_POOL);
            } catch (XMLConfigurationException) {
                fGrammarPool = null;
            }

            fState4XsiType.SetSymbolTable(symbolTable);
            fState4ApplyDefault.SetSymbolTable(symbolTable);

            fState4XsiType.TypeValidatorHelper = typeValidatorHelper;
            fState4ApplyDefault.TypeValidatorHelper = typeValidatorHelper;
        }

        // reset(XMLComponentManager)
        
        //
        // Protected methods
        //
        /// <summary>ensure element stack capacity</summary>
        internal virtual void EnsureStackCapacity()
        {

            if (fElementDepth == fElemDeclStack.Length) {
                int newSize = fElementDepth + INC_STACK_SIZE;
                bool[] newArrayB = new bool[newSize];
                Array.Copy(fSubElementStack, 0, newArrayB, 0, fElementDepth);
                fSubElementStack = newArrayB;

                XSElementDecl[] newArrayE = new XSElementDecl[newSize];
                Array.Copy(fElemDeclStack, 0, newArrayE, 0, fElementDepth);
                fElemDeclStack = newArrayE;

                newArrayB = new bool[newSize];
                Array.Copy(fNilStack, 0, newArrayB, 0, fElementDepth);
                fNilStack = newArrayB;

                XSNotationDecl[] newArrayN = new XSNotationDecl[newSize];
                Array.Copy(fNotationStack, 0, newArrayN, 0, fElementDepth);
                fNotationStack = newArrayN;

                XSTypeDefinition[] newArrayT = new XSTypeDefinition[newSize];
                Array.Copy(fTypeStack, 0, newArrayT, 0, fElementDepth);
                fTypeStack = newArrayT;

                XSCMValidator[] newArrayC = new XSCMValidator[newSize];
                Array.Copy(fCMStack, 0, newArrayC, 0, fElementDepth);
                fCMStack = newArrayC;

                newArrayB = new bool[newSize];
                Array.Copy(fSawTextStack, 0, newArrayB, 0, fElementDepth);
                fSawTextStack = newArrayB;

                newArrayB = new bool[newSize];
                Array.Copy(fStringContent, 0, newArrayB, 0, fElementDepth);
                fStringContent = newArrayB;

                newArrayB = new bool[newSize];
                Array.Copy(fStrictAssessStack, 0, newArrayB, 0, fElementDepth);
                fStrictAssessStack = newArrayB;

                int[][] newArrayIA = new int[newSize][];
                Array.Copy(fCMStateStack, 0, newArrayIA, 0, fElementDepth);
                fCMStateStack = newArrayIA;
            }
        }

        // ensureStackCapacity
        
        // handle start document
        internal virtual void HandleStartDocument(XMLLocator locator, string encoding)
        {
            if (fIDCChecking) {
                fValueStoreCache.StartDocument();
            }
            if (fAugPSVI) {
                fCurrentPSVI.fGrammars = null;
                fCurrentPSVI.fSchemaInformation = null;
            }
        }

        // handleStartDocument(XMLLocator,String)
        internal virtual void HandleEndDocument()
        {
            if (fIDCChecking) {
                fValueStoreCache.EndDocument();
            }
        }

        // handleEndDocument()
        
        // handle character contents
        // returns the normalized string if possible, otherwise the original string
        internal virtual XMLString HandleCharacters(XMLString text)
        {

            if (fSkipValidationDepth >= 0) {
                // delegate to assertions validator subcomponent
                if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    fAssertionValidator.CharacterDataHandler(text);
                }
                return text;
            }

            fSawText = fSawText || text.length > 0;

            // Note: data in EntityRef and CDATA is normalized as well
            // if whitespace == -1 skip normalization, because it is a complexType
            // or a union type.
            if (fNormalizeData && fWhiteSpace != -1 && fWhiteSpace != XSSimpleTypeConstants.WS_PRESERVE) {
                // normalize data
                NormalizeWhitespace(text, fWhiteSpace == XSSimpleTypeConstants.WS_COLLAPSE);
                text = fNormalizedStr;
            }
            if (fAppendBuffer)
                fBuffer.Append(text.ch, text.offset, text.length);

            // When it's a complex type with element-only content, we need to
            // find out whether the content contains any non-whitespace character.
            if (fCurrentType != null
                && fCurrentType.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                XSComplexTypeDecl ctype = (XSComplexTypeDecl) fCurrentType;
                if (ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_ELEMENT) {
                    // data outside of element content
                    for (int i = text.offset; i < text.offset + text.length; i++) {
                        if (!XMLChar.IsSpace(text.ch[i])) {
                            fSawCharacters = true;
                            break;
                        }
                    }
                }
            }

            // delegate to assertions validator subcomponent
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                fAssertionValidator.CharacterDataHandler(text);
            }

            return text;
        }

        // handleCharacters(XMLString)
        /// <summary>
        /// Normalize whitespace in an XMLString according to the rules defined
        /// in XML Schema specifications.
        /// </summary>
        /// <param name="value">The string to normalize.</param>
        /// <param name="collapse">replace or collapse</param>
        private void NormalizeWhitespace(XMLString value, bool collapse)
        {
            bool skipSpace = collapse;
            bool sawNonWS = false;
            bool leading = false;
            bool trailing = false;
            char c;
            int size = value.offset + value.length;

            // ensure the ch array is big enough
            if (fNormalizedStr.ch == null || fNormalizedStr.ch.Length < value.length + 1) {
                fNormalizedStr.ch = new char[value.length + 1];
            }
            // don't include the leading ' ' for now. might include it later.
            fNormalizedStr.offset = 1;
            fNormalizedStr.length = 1;

            for (int i = value.offset; i < size; i++) {
                c = value.ch[i];
                if (XMLChar.IsSpace(c)) {
                    if (!skipSpace) {
                        // take the first whitespace as a space and skip the others
                        fNormalizedStr.ch[fNormalizedStr.length++] = ' ';
                        skipSpace = collapse;
                    }
                    if (!sawNonWS) {
                        // this is a leading whitespace, record it
                        leading = true;
                    }
                } else {
                    fNormalizedStr.ch[fNormalizedStr.length++] = c;
                    skipSpace = false;
                    sawNonWS = true;
                }
            }
            if (skipSpace) {
                if (fNormalizedStr.length > 1) {
                    // if we finished on a space trim it but also record it
                    fNormalizedStr.length--;
                    trailing = true;
                } else if (leading && !fFirstChunk) {
                    // if all we had was whitespace we skipped record it as
                    // trailing whitespace as well
                    trailing = true;
                }
            }

            if (fNormalizedStr.length > 1) {
                if (!fFirstChunk && (fWhiteSpace == XSSimpleTypeConstants.WS_COLLAPSE)) {
                    if (fTrailing) {
                        // previous chunk ended on whitespace
                        // insert whitespace
                        fNormalizedStr.offset = 0;
                        fNormalizedStr.ch[0] = ' ';
                    } else if (leading) {
                        // previous chunk ended on character,
                        // this chunk starts with whitespace
                        fNormalizedStr.offset = 0;
                        fNormalizedStr.ch[0] = ' ';
                    }
                }
            }

            // The length includes the leading ' '. Now removing it.
            fNormalizedStr.length -= fNormalizedStr.offset;

            fTrailing = trailing;

            if (trailing || sawNonWS)
                fFirstChunk = false;
        }

        private void NormalizeWhitespace(string value, bool collapse)
        {
            bool skipSpace = collapse;
            char c;
            int size = value.Length;

            // ensure the ch array is big enough
            if (fNormalizedStr.ch == null || fNormalizedStr.ch.Length < size) {
                fNormalizedStr.ch = new char[size];
            }
            fNormalizedStr.offset = 0;
            fNormalizedStr.length = 0;

            for (int i = 0; i < size; i++) {
                c = value[i];
                if (XMLChar.IsSpace(c)) {
                    if (!skipSpace) {
                        // take the first whitespace as a space and skip the others
                        fNormalizedStr.ch[fNormalizedStr.length++] = ' ';
                        skipSpace = collapse;
                    }
                } else {
                    fNormalizedStr.ch[fNormalizedStr.length++] = c;
                    skipSpace = false;
                }
            }
            if (skipSpace) {
                if (fNormalizedStr.length != 0)
                    // if we finished on a space trim it but also record it
                    fNormalizedStr.length--;
            }
        }

        // handle ignorable whitespace
        internal virtual void HandleIgnorableWhitespace(XMLString text)
        {

            if (fSkipValidationDepth >= 0)
                return;

            // REVISIT: the same process needs to be performed as handleCharacters.
            // only it's simpler here: we know all characters are whitespaces.
        }

        // handleIgnorableWhitespace(XMLString)
        /// <summary>Handle element.</summary>
        internal virtual Augmentations HandleStartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            if (DEBUG) {
                Console.Out.WriteLine("==>handleStartElement: " + element);
            }

            // root element
            if (fElementDepth == -1 && fValidationManager.IsGrammarFound) {
                if (fSchemaType == null) {
                    // schemaType is not specified
                    // if a DTD grammar is found, we do the same thing as Dynamic:
                    // if a schema grammar is found, validation is performed;
                    // otherwise, skip the whole document.
                    fSchemaDynamicValidation = true;
                } else {
                    // [1] Either schemaType is DTD, and in this case validate/schema is turned off
                    // [2] Validating against XML Schemas only
                    //   [a] dynamic validation is false: report error if SchemaGrammar is not found
                    //   [b] dynamic validation is true: if grammar is not found ignore.
                }

            }

            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
               // reset the list for next element
               fIsAssertProcessingNeededForSTUnionAttrs.Clear();
            }

            // get xsi:schemaLocation and xsi:noNamespaceSchemaLocation attributes,
            // parse them to get the grammars. But only do this if the grammar can grow.
            if (!fUseGrammarPoolOnly) {
                string sLocation =
                    attributes.GetValue(SchemaSymbols.URI_XSI, SchemaSymbols.XSI_SCHEMALOCATION);
                string nsLocation =
                    attributes.GetValue(SchemaSymbols.URI_XSI, SchemaSymbols.XSI_NONAMESPACESCHEMALOCATION);
                //store the location hints..  we need to do it so that we can defer the loading of grammar until
                //there is a reference to a component from that namespace. To provide location hints to the
                //application for a namespace
                StoreLocations(sLocation, nsLocation);
            }

            // if we are in the content of "skip", then just skip this element
            // REVISIT:  is this the correct behaviour for ID constraints?  -NG
            if (fSkipValidationDepth >= 0) {
                fElementDepth++;
                if (fAugPSVI)
                    augs = GetEmptyAugs(augs);
                if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    AssertionValidatorStartElementDelegate(element, attributes, augs);
                }
                return augs;
            }

            // if we are not skipping this element, and there is a content model,
            // we try to find the corresponding decl object for this element.
            // the reason we move this part of code here is to make sure the
            // error reported here (if any) is stored within the parent element's
            // context, instead of that of the current element.
            object decl = null;
            if (fCurrentCM != null) {
                decl = fCurrentCM.OneTransition(element, fCurrCMState, fSubGroupHandler, this);
                // it could be an element decl or a wildcard decl
                if (fCurrCMState[0] == XSCMValidatorConstants.FIRST_ERROR) {
                    XSComplexTypeDecl ctype = (XSComplexTypeDecl) fCurrentType;
                    //REVISIT: is it the only case we will have particle = null?
                    ArrayList next;
                    if (ctype.fParticle != null
                        && (next = fCurrentCM.WhatCanGoHere(fCurrCMState)).Count > 0) {
                        string expected = ExpectedStr(next);
                        int[] occurenceInfo = fCurrentCM.OccurenceInfo(fCurrCMState);
                        string elemExpandedQname = (element.uri != null) ? "{"+'"'+element.uri+'"'+":"+element.localpart+"}" : element.localpart;
                        if (occurenceInfo != null) {
                            int minOccurs = occurenceInfo[0];
                            int maxOccurs = occurenceInfo[1];
                            int count2 = occurenceInfo[2];
                            // Check if this is a violation of minOccurs
                            if (count2 < minOccurs) {
                                int required = minOccurs - count2;
                                if (required > 1) {
                                    ReportSchemaError("cvc-complex-type.2.4.h", new object[] { element.rawname,
                                            fCurrentCM.GetTermName(occurenceInfo[3]), JavaInteger.ToString(minOccurs), JavaInteger.ToString(required) });
                                }
                                else {
                                    ReportSchemaError("cvc-complex-type.2.4.g", new object[] { element.rawname,
                                                       fCurrentCM.GetTermName(occurenceInfo[3]), JavaInteger.ToString(minOccurs) });
                                }
                            }
                            // Check if this is a violation of maxOccurs
                            else if (count2 >= maxOccurs && maxOccurs != SchemaSymbols.OCCURRENCE_UNBOUNDED) {
                                ReportSchemaError("cvc-complex-type.2.4.e", new object[] { element.rawname,
                                                   expected, JavaInteger.ToString(maxOccurs) });
                            }
                            else {
                                ReportSchemaError("cvc-complex-type.2.4.a", new object[] { elemExpandedQname, expected });
                            }
                        }
                        else {
                            ReportSchemaError("cvc-complex-type.2.4.a", new object[] { elemExpandedQname, expected });
                        }
                    }
                    else {
                        int[] occurenceInfo = fCurrentCM.OccurenceInfo(fCurrCMState);
                        if (occurenceInfo != null) {
                            int maxOccurs = occurenceInfo[1];
                            int count1 = occurenceInfo[2];
                            // Check if this is a violation of maxOccurs
                            if (count1 >= maxOccurs && maxOccurs != SchemaSymbols.OCCURRENCE_UNBOUNDED) {
                                ReportSchemaError("cvc-complex-type.2.4.f", new object[] { fCurrentCM.GetTermName(occurenceInfo[3]), JavaInteger.ToString(maxOccurs) });
                            }
                            else {
                                ReportSchemaError("cvc-complex-type.2.4.d", new object[] { element.rawname });
                            }
                        }
                        else {
                            ReportSchemaError("cvc-complex-type.2.4.d", new object[] { element.rawname });
                        }
                    }
                }
            }

            // if it's not the root element, we push the current states in the stacks
            if (fElementDepth != -1) {
                EnsureStackCapacity();
                fSubElementStack[fElementDepth] = true;
                fSubElement = false;
                fElemDeclStack[fElementDepth] = fCurrentElemDecl;
                fNilStack[fElementDepth] = fNil;
                fNotationStack[fElementDepth] = fNotation;
                fTypeStack[fElementDepth] = fCurrentType;
                fStrictAssessStack[fElementDepth] = fStrictAssess;
                fCMStack[fElementDepth] = fCurrentCM;
                fCMStateStack[fElementDepth] = fCurrCMState;
                fSawTextStack[fElementDepth] = fSawText;
                fStringContent[fElementDepth] = fSawCharacters;
            }

            // increase the element depth after we've saved
            // all states for the parent element
            fElementDepth++;
            fCurrentElemDecl = null;
            XSWildcardDecl wildcard = null;
            fCurrentType = null;
            fStrictAssess = true;
            fNil = false;
            fNotation = null;

            // and the buffer to hold the value of the element
            fBuffer.Length = 0;
            fSawText = false;
            fSawCharacters = false;

            // check what kind of declaration the "decl" from
            // oneTransition() maps to
            if (decl != null) {
                if (decl is XSElementDecl) {
                    fCurrentElemDecl = (XSElementDecl) decl;
                } else if (decl is XSOpenContentDecl) {
                    wildcard = (XSWildcardDecl) ((XSOpenContentDecl)decl).Wildcard;
                } else {
                    wildcard = (XSWildcardDecl) decl;
                }
            }

            // if the wildcard is skip
            if (wildcard != null && wildcard.fProcessContents == XSWildcardConstants.PC_SKIP) {
                fSkipValidationDepth = fElementDepth;
                if (fAugPSVI)
                    augs = GetEmptyAugs(augs);
                if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    AssertionValidatorStartElementDelegate(element, attributes, augs);
                }
                return augs;
            }

            if (fElementDepth == 0) {
                // 1.1.1.1 An element declaration was stipulated by the processor
                if (fRootElementDeclaration != null) {
                    fCurrentElemDecl = fRootElementDeclaration;
                    CheckElementMatchesRootElementDecl(fCurrentElemDecl, element);
                }
                else if (fRootElementDeclQName != null) {
                    ProcessRootElementDeclQName(fRootElementDeclQName, element);
                }
                // 1.2.1.1 A type definition was stipulated by the processor
                else if (fRootTypeDefinition != null) {
                    fCurrentType = fRootTypeDefinition;
                }
                else if (fRootTypeQName != null) {
                    ProcessRootTypeQName(fRootTypeQName);
                }
            }

            // if there was no processor stipulated type
            if (fCurrentType == null) {
                // try again to get the element decl:
                // case 1: find declaration for root element
                // case 2: find declaration for element from another namespace
                if (fCurrentElemDecl == null) {
                    // try to find schema grammar by different means..
                    SchemaGrammar sGrammar =
                        FindSchemaGrammar(
                            XSDDescription.CONTEXT_ELEMENT,
                            element.uri,
                            null,
                            element,
                            attributes);
                    if (sGrammar != null) {
                        fCurrentElemDecl = sGrammar.GetGlobalElementDecl(element.localpart);
                    }
                }

                if (fCurrentElemDecl != null) {
                    // then get the type
                    fCurrentType = fCurrentElemDecl.fType;
                }
            }

            //process type alternatives
            if (fTypeAlternativesChecking && fCurrentElemDecl != null) {
               fTypeAlternative = fTypeAlternativeValidator.GetTypeAlternative(fCurrentElemDecl, element, attributes, fInheritableAttrList, fNamespaceContext, fLocator.ExpandedSystemId);
               if (fTypeAlternative != null) {
                   fCurrentType = fTypeAlternative.TypeDefinition;
               }
            }

            // check if we should be ignoring xsi:type on this element
            if (fElementDepth == fIgnoreXSITypeDepth && fCurrentElemDecl == null) {
                fIgnoreXSITypeDepth++;
            }

            // process xsi:type attribute information
            string xsiType = null;
            if (fElementDepth >= fIgnoreXSITypeDepth) {
                xsiType = attributes.GetValue(SchemaSymbols.URI_XSI, SchemaSymbols.XSI_TYPE);
            }

            // if no decl/type found for the current element
            bool isSchema11 = (fSchemaVersion == Constants.SCHEMA_VERSION_1_1);
            bool needToPushErrorContext = false;

            if (fCurrentType == null && xsiType == null) {
                // if this is the validation root, report an error, because
                // we can't find eith decl or type for this element
                // REVISIT: should we report error, or warning?
                if (fElementDepth == 0) {
                    // for dynamic validation, skip the whole content,
                    // because no grammar was found.
                    if (fDynamicValidation || fSchemaDynamicValidation) {
                        // no schema grammar was found, but it's either dynamic
                        // validation, or another kind of grammar was found (DTD,
                        // for example). The intended behavior here is to skip
                        // the whole document. To improve performance, we try to
                        // remove the validator from the pipeline, since it's not
                        // supposed to do anything.
                        if (fDocumentSource != null) {
                            fDocumentSource.DocumentHandler = fDocumentHandler;
                            if (fDocumentHandler != null)
                                fDocumentHandler.DocumentSource = fDocumentSource;
                            // indicate that the validator was removed.
                            fElementDepth = -2;
                            return augs;
                        }

                        fSkipValidationDepth = fElementDepth;
                        if (fAugPSVI)
                            augs = GetEmptyAugs(augs);
                        return augs;
                    }
                    // We don't call reportSchemaError here, because the spec
                    // doesn't think it's invalid not to be able to find a
                    // declaration or type definition for an element. Xerces is
                    // reporting it as an error for historical reasons, but in
                    // PSVI, we shouldn't mark this element as invalid because
                    // of this. - SG
                    fXSIErrorReporter.fErrorReporter.ReportError(
                        XSMessageFormatter.SCHEMA_DOMAIN,
                        "cvc-elt.1.a",
                        new object[] { element.rawname },
                        XMLErrorReporter.SEVERITY_ERROR);
                }
                // if wildcard = strict, report error.
                // needs to be called before fXSIErrorReporter.pushContext()
                // so that the error belongs to the parent element.
                else if (wildcard != null && wildcard.fProcessContents == XSWildcardConstants.PC_STRICT) {
                    // report error, because wilcard = strict
                    ReportSchemaError("cvc-complex-type.2.4.c", new object[] { element.rawname });
                }

                // no element decl or type found for this element.
                // Allowed by the spec, we can choose to either laxly assess this
                // element, or to skip it. Now we choose lax assessment.
                fCurrentType = SchemaGrammar.GetXSAnyType(fSchemaVersion);
                fStrictAssess = false;
                fNFullValidationDepth = fElementDepth;
                // any type has mixed content, so we don't need to append buffer
                fAppendBuffer = false;

                // push error reporter context: record the current position
                // This has to happen after we process skip contents,
                // otherwise push and pop won't be correctly paired.
                if (isSchema11) {
                    needToPushErrorContext = true;
                }
                else {
                    fXSIErrorReporter.PushContext();
                }
            } else {
                // push error reporter context: record the current position
                // This has to happen after we process skip contents,
                // otherwise push and pop won't be correctly paired.
                if (isSchema11) {
                    needToPushErrorContext = true;
                }
                else {
                    fXSIErrorReporter.PushContext();
                }

                // get xsi:type
                if (xsiType != null) {
                    XSTypeDefinition oldType = fCurrentType;
                    if (isSchema11) {
                        if (fXSITypeErrors.Count > 0) {
                            fXSITypeErrors.Clear();
                        }
                        fCurrentType = GetAndCheckXsiType(element, xsiType, attributes, fXSITypeErrors);
                    }
                    else {
                        fCurrentType = GetAndCheckXsiType(element, xsiType, attributes);
                    }
                    // If it fails, use the old type. Use anyType if ther is no old type.
                    if (fCurrentType == null) {
                        if (oldType == null)
                            fCurrentType = SchemaGrammar.GetXSAnyType(fSchemaVersion);
                        else
                            fCurrentType = oldType;
                    }
                }

                fNNoneValidationDepth = fElementDepth;
                // if the element has a fixed value constraint, we need to append
                if (fCurrentElemDecl != null
                    && fCurrentElemDecl.ConstraintType == XSConstants.VC_FIXED) {
                    fAppendBuffer = true;
                }
                // if the type is simple, we need to append
                else if (fCurrentType.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                    fAppendBuffer = true;
                } else {
                    // if the type is simple content complex type, we need to append
                    XSComplexTypeDecl ctype = (XSComplexTypeDecl) fCurrentType;
                    fAppendBuffer = (ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE);
                }
            }

            // EDC rule
            if (isSchema11) {
                if (wildcard != null && fCurrentCM != null) {
                    XSElementDecl elemDecl = FindLocallyDeclaredType(element, fCurrentCM, fTypeStack[fElementDepth-1].BaseType);
                    if (elemDecl != null) {
                        XSTypeDefinition elemType = elemDecl.TypeDefinition;
                        // types need to be equivalent
                        if (fCurrentType != elemType) {
                            short block = elemDecl.fBlock;
                            if (elemType.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                                block |= ((XSComplexTypeDecl) elemType).fBlock;
                            }
                            if (!fXSConstraints.CheckTypeDerivationOk(fCurrentType, elemType, block)) {
                                ReportSchemaError(
                                        "cos-element-consistent.4.a",
                                        new object[] { element.rawname, fCurrentType, elemType.Name});
                            }
                        }
                    }
                }

                if (needToPushErrorContext) {
                    fXSIErrorReporter.PushContext();
                    int errorSize = fXSITypeErrors.Count;
                    if (errorSize > 0) {
                        for (int i=0; i<errorSize; ++i) {
                            ReportSchemaError((string)fXSITypeErrors[i], (object[])fXSITypeErrors[++i]);
                        }
                        fXSITypeErrors.Clear();
                    }
                }
            }

            // Element Locally Valid (Element)
            // 2 Its {abstract} must be false.
            if (fCurrentElemDecl != null && fCurrentElemDecl.Abstract)
                ReportSchemaError("cvc-elt.2", new object[] { element.rawname });

            // make the current element validation root
            if (fElementDepth == 0) {
                fValidationRoot = element.rawname;
            }

            // update normalization flags
            if (fNormalizeData) {
                // reset values
                fFirstChunk = true;
                fTrailing = false;
                fUnionType = false;
                fWhiteSpace = -1;
            }

            // Element Locally Valid (Type)
            // 2 Its {abstract} must be false.
            if (fCurrentType.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                XSComplexTypeDecl ctype = (XSComplexTypeDecl) fCurrentType;
                if (ctype.Abstract) {
                    ReportSchemaError("cvc-type.2", new object[] { element.rawname });
                }
                if (fNormalizeData) {
                    // find out if the content type is simple and if variety is union
                    // to be able to do character normalization
                    if (ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE) {
                        if (ctype.fXSSimpleType.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                            fUnionType = true;
                        } else {
                            try {
                                fWhiteSpace = ctype.fXSSimpleType.Whitespace;
                            } catch (DatatypeException) {
                                // do nothing
                            }
                        }
                    }
                }
            }
            // normalization: simple type
            else if (fNormalizeData) {
                // if !union type
                XSSimpleType dv = (XSSimpleType) fCurrentType;
                if (dv.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                    fUnionType = true;
                } else {
                    try {
                        fWhiteSpace = dv.Whitespace;
                    } catch (DatatypeException) {
                        // do nothing
                    }
                }
            }

            // then try to get the content model
            fCurrentCM = null;
            if (fCurrentType.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                fCurrentCM = ((XSComplexTypeDecl) fCurrentType).GetContentModel(fCMBuilder);
            }

            // and get the initial content model state
            fCurrCMState = null;
            if (fCurrentCM != null)
                fCurrCMState = fCurrentCM.StartContentModel();

            // get information about xsi:nil
            string xsiNil = attributes.GetValue(SchemaSymbols.URI_XSI, SchemaSymbols.XSI_NIL);
            // only deal with xsi:nil when there is an element declaration
            if (xsiNil != null && fCurrentElemDecl != null)
                fNil = GetXsiNil(element, xsiNil);

            // now validate everything related with the attributes
            // first, get the attribute group
            XSAttributeGroupDecl attrGrp = null;
            if (fCurrentType.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                XSComplexTypeDecl ctype = (XSComplexTypeDecl) fCurrentType;
                attrGrp = ctype.AttrGrp;
            }

            if (fIDCChecking) {
                // activate identity constraints
                fValueStoreCache.StartElement();
                fMatcherStack.PushContext();
                //if (fCurrentElemDecl != null && fCurrentElemDecl.fIDCPos > 0 && !fIgnoreIDC) {
                if (fCurrentElemDecl != null && fCurrentElemDecl.fIDCPos > 0) {
                    fIdConstraint = true;
                    // initialize when identity constrains are defined for the elem
                    fValueStoreCache.InitValueStoresFor(fCurrentElemDecl, this);
                }
            }

            // Push the ID context
            // attributes of type ID identifies the current element
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                fIDContext.PushContext();
            }

            ProcessAttributes(element, attributes, attrGrp);

            // add default attributes
            if (attrGrp != null) {
                AddDefaultAttributes(element, attributes, attrGrp);
            }

            // assert check for union types, for attributes
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                fAssertionValidator.ExtraCheckForSTUnionAssertsAttrs(attributes);
            }

            // Set ID scope to parent
            // simple content of an element identifies the parent of the element
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                fIDContext.SetCurrentScopeToParent();
            }

            // call all active identity constraints
            int count = fMatcherStack.MatcherCount;
            for (int i = 0; i < count; i++) {
                XPathMatcher matcher = fMatcherStack.GetMatcherAt(i);
                matcher.StartElement( element, attributes);
            }

            if (fAugPSVI) {
                augs = GetEmptyAugs(augs);

                // PSVI: add validation context
                fCurrentPSVI.fValidationContext = fValidationRoot;
                // PSVI: add element declaration
                fCurrentPSVI.fDeclaration = fCurrentElemDecl;
                // PSVI: add element type
                fCurrentPSVI.fTypeDecl = fCurrentType;
                // PSVI: add notation attribute
                fCurrentPSVI.fNotation = fNotation;
                // PSVI: add nil
                fCurrentPSVI.fNil = fNil;
                if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                   // PSVI: add type alternative
                   fCurrentPSVI.fTypeAlternative = fTypeAlternative;
                   // PSVI: add inherited attributes
                   fInhrAttrCountStack.Push(fInheritableAttrList.Count);
                   fCurrentPSVI.fInheritedAttributes = fTypeAlternativeValidator.InheritedAttributesForPSVI;
                   // PSVI: add failed assertions
                   fCurrentPSVI.fFailedAssertions = fFailedAssertions;
                }
            }

            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                // find attributes among the attributes of the current element which are declared inheritable, and store them for later processing
                fTypeAlternativeValidator.SaveInheritableAttributes(fCurrentElemDecl, attributes);
                // for each attribute, update its augmentation information to tell if its simpleType->union requires assertion evaluations
                XMLAttributesImpl attrsImpl = (XMLAttributesImpl)attributes;
                for (int attrIdx = 0; attrIdx < attrsImpl.Length; attrIdx++) {
                    Augmentations attrAugs = attrsImpl.GetAugmentations(attrIdx);
                    attrAugs.PutItem(XSAssertConstants.isAssertProcNeededForUnionAttr, fIsAssertProcessingNeededForSTUnionAttrs[attrIdx]);
                }
                AssertionValidatorStartElementDelegate(element, attributes, augs);
            }

            return augs;
        }

        // handleStartElement(QName,XMLAttributes,boolean)
        private XSElementDecl FindLocallyDeclaredType(QName element, XSCMValidator currentCM, XSTypeDefinition baseType)
        {
            XSElementDecl elemDecl = null;
            if (currentCM != null) {
               elemDecl = currentCM.FindMatchingElemDecl(element, fSubGroupHandler);
            }
            if (elemDecl == null) {
                if (baseType.TypeCategory != XSTypeDefinitionConstants.SIMPLE_TYPE &&
                        baseType != SchemaGrammar.GetXSAnyType(fSchemaVersion)) {
                    currentCM = ((XSComplexTypeDecl) baseType).GetContentModel(fCMBuilder);
                    return FindLocallyDeclaredType(element, currentCM, baseType.BaseType);
                }
            }
            return elemDecl;
        }

        /*
        * Delegate to assertions validator startElement handler.
        */
        private void AssertionValidatorStartElementDelegate(QName element, XMLAttributes attributes, Augmentations augs)
        {
            try {
                fAssertionValidator.HandleStartElement(element, attributes);
            }
            catch(Exception ex) {
                throw new XMLParseException(fLocator, ex.Message);
            }
        }

        // assertionValidatorStartElementDelegate
        /// <summary>
        /// Handle end element. If there is not text content, and there is a
        ///  {value constraint} on the corresponding element decl, then
        /// set the fDefaultValue XMLString representing the default value.
        /// </summary>
        internal virtual Augmentations HandleEndElement(QName element, Augmentations augs)
        {

            if (DEBUG) {
                Console.Out.WriteLine("==>handleEndElement:" + element);
            }

            // if we are skipping, return
            if (fSkipValidationDepth >= 0) {
                // but if this is the top element that we are skipping,
                // restore the states.
                if (fSkipValidationDepth == fElementDepth && fSkipValidationDepth > 0) {
                    // set the partial validation depth to the depth of parent
                    fNFullValidationDepth = fSkipValidationDepth - 1;
                    fSkipValidationDepth = -1;
                    fElementDepth--;
                    fSubElement = fSubElementStack[fElementDepth];
                    fCurrentElemDecl = fElemDeclStack[fElementDepth];
                    fNil = fNilStack[fElementDepth];
                    fNotation = fNotationStack[fElementDepth];
                    fCurrentType = fTypeStack[fElementDepth];
                    fCurrentCM = fCMStack[fElementDepth];
                    fStrictAssess = fStrictAssessStack[fElementDepth];
                    fCurrCMState = fCMStateStack[fElementDepth];
                    fSawText = fSawTextStack[fElementDepth];
                    fSawCharacters = fStringContent[fElementDepth];
                }
                else {
                    fElementDepth--;
                }

                // PSVI: validation attempted:
                // use default values in psvi item for
                // validation attempted, validity, and error codes

                // check extra schema constraints on root element
                if (fElementDepth == -1 && fFullChecking && !fUseGrammarPoolOnly) {
                    fXSConstraints.FullSchemaChecking(
                        fGrammarBucket,
                        fSubGroupHandler,
                        fCMBuilder,
                        fXSIErrorReporter.fErrorReporter);
                }

                if (fAugPSVI)
                    augs = GetEmptyAugs(augs);

                // delegate to assertions validator subcomponent
                if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    AssertionValidatorEndElementDelegate(element);
                }

                return augs;
            }

            // now validate the content of the element
            ProcessElementContent(element);

            // Pop the ID context
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                fIDContext.PopContext();
            }

            if (fIDCChecking) {
                // Element Locally Valid (Element)
                // 6 The element information item must be valid with respect to each of the {identity-constraint definitions} as per Identity-constraint Satisfied (3.11.4).

                // call matchers and de-activate context
                int oldCount = fMatcherStack.MatcherCount;
                for (int i = oldCount - 1; i >= 0; i--) {
                    XPathMatcher matcher = fMatcherStack.GetMatcherAt(i);
                    if (fCurrentElemDecl == null) {
                        matcher.EndElement(element, fCurrentType, false, fValidatedInfo.actualValue, fValidatedInfo.actualValueType, fValidatedInfo.itemValueTypes);
                    }
                    else {
                        matcher.EndElement(
                                element,
                                fCurrentType,
                                fCurrentElemDecl.Nillable,
                                fDefaultValue == null
                                    ? fValidatedInfo.actualValue
                                    : fCurrentElemDecl.fDefault.actualValue,
                                fDefaultValue == null
                                    ? fValidatedInfo.actualValueType
                                    : fCurrentElemDecl.fDefault.actualValueType,
                                fDefaultValue == null
                                    ? fValidatedInfo.itemValueTypes
                                    : fCurrentElemDecl.fDefault.itemValueTypes);
                    }
                }

                if (fMatcherStack.Size() > 0) {
                    fMatcherStack.PopContext();
                }

                int newCount = fMatcherStack.MatcherCount;
                // handle everything *but* keyref's.
                for (int i = oldCount - 1; i >= newCount; i--) {
                    XPathMatcher matcher = fMatcherStack.GetMatcherAt(i);
                    if (matcher is Selector.Matcher) {
                        Selector.Matcher selMatcher = (Selector.Matcher) matcher;
                        IdentityConstraint id;
                        if ((id = selMatcher.IdentityConstraint) != null
                                && id.Category != XSIDCDefinitionConstants.IC_KEYREF) {
                            fValueStoreCache.Transplant(id, selMatcher.InitialDepth);
                        }
                    }
                }

                // now handle keyref's/...
                for (int i = oldCount - 1; i >= newCount; i--) {
                    XPathMatcher matcher = fMatcherStack.GetMatcherAt(i);
                    if (matcher is Selector.Matcher) {
                        Selector.Matcher selMatcher = (Selector.Matcher) matcher;
                        IdentityConstraint id;
                        if ((id = selMatcher.IdentityConstraint) != null
                                && id.Category == XSIDCDefinitionConstants.IC_KEYREF) {
                            ValueStoreBase values =
                                fValueStoreCache.GetValueStoreFor(id, selMatcher.InitialDepth);
                            // nothing to do if nothing matched, or if not all
                            // fields are present.
                            if (values != null && values.fHasValue)
                                values.EndDocumentFragment();
                        }
                    }
                }
                fValueStoreCache.EndElement();
            }

            // delegate to assertions validator subcomponent
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                try {
                   AssertionValidatorEndElementDelegate(element);
                }
                catch(Exception ex) {
                   throw new XMLParseException(fLocator, ex.Message);
                }
            }

            // Check if we should modify the xsi:type ignore depth
            // This check is independent of whether this is the validation root,
            // and should be done before the element depth is decremented.
            if (fElementDepth < fIgnoreXSITypeDepth) {
                fIgnoreXSITypeDepth--;
            }

            SchemaGrammar[] grammars = null;
            // have we reached the end tag of the validation root?
            if (fElementDepth == 0) {
                // 7 If the element information item is the validation root, it must be valid per Validation Root Valid (ID/IDREF) (3.3.4).
                Iterator invIdRefs = fValidationState.CheckIDRefID();
                fValidationState.ResetIDTables();
                if (invIdRefs != null) {
                    while (invIdRefs.HasNext()) {
                        ReportSchemaError("cvc-id.1", new object[] { invIdRefs.Next() });
                    }
                }
                // check extra schema constraints
                if (fFullChecking && !fUseGrammarPoolOnly) {
                    fXSConstraints.FullSchemaChecking(
                        fGrammarBucket,
                        fSubGroupHandler,
                        fCMBuilder,
                        fXSIErrorReporter.fErrorReporter);
                }

                grammars = fGrammarBucket.Grammars;
                // return the final set of grammars validator ended up with
                if (fGrammarPool != null) {
                    // Set grammars as immutable
                    for (int k=0; k < grammars.Length; k++) {
                        grammars[k].IsImmutable = true;
                    }
                    fGrammarPool.CacheGrammars(XMLGrammarDescriptionConstants.XML_SCHEMA, grammars);
                }
                augs = EndElementPSVI(true, grammars, augs);
            } else {
                augs = EndElementPSVI(false, grammars, augs);

                // decrease element depth and restore states
                fElementDepth--;

                // get the states for the parent element.
                fSubElement = fSubElementStack[fElementDepth];
                fCurrentElemDecl = fElemDeclStack[fElementDepth];
                fNil = fNilStack[fElementDepth];
                fNotation = fNotationStack[fElementDepth];
                fCurrentType = fTypeStack[fElementDepth];
                fCurrentCM = fCMStack[fElementDepth];
                fStrictAssess = fStrictAssessStack[fElementDepth];
                fCurrCMState = fCMStateStack[fElementDepth];
                fSawText = fSawTextStack[fElementDepth];
                fSawCharacters = fStringContent[fElementDepth];

                // We should have a stack for whitespace value, and pop it up here.
                // But when fWhiteSpace != -1, and we see a sub-element, it must be
                // an error (at least for Schema 1.0). So for valid documents, the
                // only value we are going to push/pop in the stack is -1.
                // Here we just mimic the effect of popping -1. -SG
                fWhiteSpace = -1;
                // Same for append buffer. Simple types and elements with fixed
                // value constraint don't allow sub-elements. -SG
                fAppendBuffer = false;
                // same here.
                fUnionType = false;
            }

            return augs;
        }

        // handleEndElement(QName,boolean)*/
        
        /*
        * Delegate to assertions validator endElement handler.
        */
        private void AssertionValidatorEndElementDelegate(QName element)
        {

            // initialize augmentation information to be passed to assertions processor
            Augmentations assertAugs = new AugmentationsImpl();
            ElementPSVImpl assertElemPSVI = new ElementPSVImpl();
            assertElemPSVI.fDeclaration = fCurrentElemDecl;
            assertElemPSVI.fTypeDecl = fCurrentType;
            assertElemPSVI.fNotation = fNotation;
            assertElemPSVI.fGrammars = fGrammarBucket.Grammars;
            assertAugs.PutItem(Constants.ELEMENT_PSVI, assertElemPSVI);
            assertAugs.PutItem(XSAssertConstants.isAssertProcNeededForUnionElem, JavaBoolean.ValueOf(fIsAssertProcessingNeededForSTUnionElem));
            fAssertionValidator.HandleEndElement(element, assertAugs);
            fFailedAssertions = assertElemPSVI.fFailedAssertions;
            if (fAugPSVI && fIsAssertProcessingNeededForSTUnionElem) {
                // update PSVI
                fValidatedInfo.memberType = assertElemPSVI.fValue.memberType;
            }
            fIsAssertProcessingNeededForSTUnionElem = true;
        }

        // assertionValidatorEndElementDelegate
        internal Augmentations EndElementPSVI(bool root, SchemaGrammar[] grammars, Augmentations augs)
        {

            if (fAugPSVI) {
                augs = GetEmptyAugs(augs);

                // the 5 properties sent on startElement calls
                fCurrentPSVI.fDeclaration = this.fCurrentElemDecl;
                fCurrentPSVI.fTypeDecl = this.fCurrentType;
                fCurrentPSVI.fNotation = this.fNotation;
                fCurrentPSVI.fValidationContext = this.fValidationRoot;
                fCurrentPSVI.fNil = this.fNil;
                if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    fCurrentPSVI.fTypeAlternative = this.fTypeAlternative;
                    ObjectList inheritedAttributesForPsvi = null;
                    if (fInhrAttrCountStack.Size() > 0) {
                        fInheritableAttrList.SetSize(fInhrAttrCountStack.Pop());
                        inheritedAttributesForPsvi = fTypeAlternativeValidator.InheritedAttributesForPSVI;
                    }
                    fCurrentPSVI.fInheritedAttributes = inheritedAttributesForPsvi;
                    fCurrentPSVI.fFailedAssertions = this.fFailedAssertions;
                }
                // PSVI: validation attempted
                // nothing below or at the same level has none or partial
                // (which means this level is strictly assessed, and all chidren
                // are full), so this one has full
                if (fElementDepth > fNFullValidationDepth) {
                    fCurrentPSVI.fValidationAttempted = ItemPSVIConstants.VALIDATION_FULL;
                }
                // nothing below or at the same level has full or partial
                // (which means this level is not strictly assessed, and all chidren
                // are none), so this one has none
                else if (fElementDepth > fNNoneValidationDepth) {
                    fCurrentPSVI.fValidationAttempted = ItemPSVIConstants.VALIDATION_NONE;
                }
                // otherwise partial, and anything above this level will be partial
                else {
                    fCurrentPSVI.fValidationAttempted = ItemPSVIConstants.VALIDATION_PARTIAL;
                }

                // this guarantees that depth settings do not cross-over between sibling nodes
                if (fNFullValidationDepth == fElementDepth) {
                    fNFullValidationDepth = fElementDepth - 1;
                }
                if (fNNoneValidationDepth == fElementDepth) {
                    fNNoneValidationDepth = fElementDepth - 1;
                }

                if (fDefaultValue != null)
                    fCurrentPSVI.fSpecified = true;
                fCurrentPSVI.fValue.CopyFrom(fValidatedInfo);

                if (fStrictAssess) {
                    // get all errors for the current element, its attribute,
                    // and subelements (if they were strictly assessed).
                    // any error would make this element invalid.
                    // and we merge these errors to the parent element.
                    string[] errors = fXSIErrorReporter.MergeContext();

                    // PSVI: error codes
                    fCurrentPSVI.fErrors = errors;
                    // PSVI: validity
                    fCurrentPSVI.fValidity =
                        (errors == null) ? ItemPSVIConstants.VALIDITY_VALID : ItemPSVIConstants.VALIDITY_INVALID;
                } else {
                    // PSVI: validity
                    fCurrentPSVI.fValidity = ItemPSVIConstants.VALIDITY_NOTKNOWN;
                    // Discard the current context: ignore any error happened within
                    // the sub-elements/attributes of this element, because those
                    // errors won't affect the validity of the parent elements.
                    fXSIErrorReporter.PopContext();
                }

                if (root) {
                    // store [schema information] in the PSVI
                    fCurrentPSVI.fGrammars = grammars;
                    fCurrentPSVI.fSchemaInformation = null;
                }
            }

            return augs;
        }

        internal virtual Augmentations GetEmptyAugs(Augmentations augs)
        {
            if (augs == null) {
                augs = fAugmentations;
                augs.RemoveAllItems();
            }
            augs.PutItem(Constants.ELEMENT_PSVI, fCurrentPSVI);
            fCurrentPSVI.Reset();

            return augs;
        }

        internal virtual void StoreLocations(string sLocation, string nsLocation)
        {
            if (sLocation != null) {
                if (!XMLSchemaLoader.TokenizeSchemaLocationStr(sLocation, fLocationPairs, fLocator == null ? null : fLocator.ExpandedSystemId)) {
                    // error!
                    fXSIErrorReporter.ReportError(
                        XSMessageFormatter.SCHEMA_DOMAIN,
                        "SchemaLocation",
                        new object[] { sLocation },
                        XMLErrorReporter.SEVERITY_WARNING);
                }
            }
            if (nsLocation != null) {
                XMLSchemaLoader.LocationArray la =
                    ((XMLSchemaLoader.LocationArray) fLocationPairs.Get(XMLSymbols.EMPTY_STRING));
                if (la == null) {
                    la = new XMLSchemaLoader.LocationArray();
                    fLocationPairs.Put(XMLSymbols.EMPTY_STRING, la);
                }
                if (fLocator != null) {
                    try {
                        nsLocation = XMLEntityManager.ExpandSystemId(nsLocation, fLocator.ExpandedSystemId, false);
                    } catch (MalformedURIException) {
                    }
                }
                la.AddLocation(nsLocation);
            }
        }

        //storeLocations
        private bool IsValidBuiltInTypeName(string localpart)
        {
            if (fSchemaVersion == Constants.SCHEMA_VERSION_1_0_EXTENDED) {
                if (localpart.Equals("duration", StringComparison.Ordinal) ||
                        localpart.Equals("yearMonthDuration", StringComparison.Ordinal) ||
                        localpart.Equals("dayTimeDuration", StringComparison.Ordinal)) {
                    return false;
                }
            }
            return true;
        }

        internal virtual XSTypeDefinition GetAndCheckXsiType(QName element, string xsiType, XMLAttributes attributes)
        {
            // This method also deals with clause 1.2.1.2 of the constraint
            // Validation Rule: Schema-Validity Assessment (Element)

            // Element Locally Valid (Element)
            // 4 If there is an attribute information item among the element information item's [attributes] whose [namespace name] is identical to http://www.w3.org/2001/XMLSchema-instance and whose [local name] is type, then all of the following must be true:
            // 4.1 The normalized value of that attribute information item must be valid with respect to the built-in QName simple type, as defined by String Valid (3.14.4);
            QName typeName = null;
            try {
                typeName = (QName) fQNameDV.Validate(xsiType, fValidationState, null);
            } catch (InvalidDatatypeValueException e) {
                ReportSchemaError(e.Key, e.Args);
                ReportSchemaError(
                    "cvc-elt.4.1",
                    new object[] {
                        element.rawname,
                        SchemaSymbols.URI_XSI + "," + SchemaSymbols.XSI_TYPE,
                        xsiType });
                return null;
            }

            // 4.2 The local name and namespace name (as defined in QName Interpretation (3.15.3)), of the actual value of that attribute information item must resolve to a type definition, as defined in QName resolution (Instance) (3.15.4)
            XSTypeDefinition type = null;
            // if the namespace is schema namespace, first try built-in types
            if (typeName.uri == SchemaSymbols.URI_SCHEMAFORSCHEMA) {
                if (IsValidBuiltInTypeName(typeName.localpart)) {
                    SchemaGrammar s4s = SchemaGrammar.GetS4SGrammar(fSchemaVersion);
                    type = s4s.GetGlobalTypeDecl(typeName.localpart);
                }
            }
            // if it's not schema built-in types, then try to get a grammar
            if (type == null) {
                //try to find schema grammar by different means....
                SchemaGrammar grammar =
                    FindSchemaGrammar(
                        XSDDescription.CONTEXT_XSITYPE,
                        typeName.uri,
                        element,
                        typeName,
                        attributes);

                if (grammar != null)
                    type = grammar.GetGlobalTypeDecl(typeName.localpart);
            }
            // still couldn't find the type, report an error
            if (type == null) {
                ReportSchemaError("cvc-elt.4.2", new object[] { element.rawname, xsiType });
                return null;
            }

            // if there is no current type, set this one as current.
            // and we don't need to do extra checking
            if (fCurrentType != null) {
                short block = XSConstants.DERIVATION_NONE;
                // 4.3 The local type definition must be validly derived from the {type definition} given the union of the {disallowed substitutions} and the {type definition}'s {prohibited substitutions}, as defined in Type Derivation OK (Complex) (3.4.6) (if it is a complex type definition), or given {disallowed substitutions} as defined in Type Derivation OK (Simple) (3.14.6) (if it is a simple type definition).
                // Note: It's possible to have fCurrentType be non-null and fCurrentElemDecl
                // be null, if the current type is set using the property "root-type-definition".
                // In that case, we don't disallow any substitutions. -PM
                if (fCurrentElemDecl != null) {
                    block = fCurrentElemDecl.fBlock;
                }
                if (fCurrentType.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                    block |= ((XSComplexTypeDecl) fCurrentType).fBlock;
                }
                if (!fXSConstraints.CheckTypeDerivationOk(type, fCurrentType, block)) {
                    ReportSchemaError(
                            "cvc-elt.4.3",
                            new object[] { element.rawname, xsiType, XS11TypeHelper.GetSchemaTypeName(fCurrentType)});
                }
            }

            return type;
        }

        //getAndCheckXsiType
        internal virtual XSTypeDefinition GetAndCheckXsiType(QName element, string xsiType, XMLAttributes attributes, IList errorList)
        {
            // This method also deals with clause 1.2.1.2 of the constraint
            // Validation Rule: Schema-Validity Assessment (Element)

            // Element Locally Valid (Element)
            // 4 If there is an attribute information item among the element information item's [attributes] whose [namespace name] is identical to http://www.w3.org/2001/XMLSchema-instance and whose [local name] is type, then all of the following must be true:
            // 4.1 The normalized value of that attribute information item must be valid with respect to the built-in QName simple type, as defined by String Valid (3.14.4);
            QName typeName = null;
            try {
                typeName = (QName) fQNameDV.Validate(xsiType, fValidationState, null);
            } catch (InvalidDatatypeValueException e) {
                errorList.Add(e.Key);
                errorList.Add(e.Args);
                errorList.Add("cvc-elt.4.1");
                errorList.Add(new object[] {
                        element.rawname,
                        SchemaSymbols.URI_XSI + "," + SchemaSymbols.XSI_TYPE,
                        xsiType });
                return null;
            }

            // 4.2 The local name and namespace name (as defined in QName Interpretation (3.15.3)), of the actual value of that attribute information item must resolve to a type definition, as defined in QName resolution (Instance) (3.15.4)
            XSTypeDefinition type = null;
            // if the namespace is schema namespace, first try built-in types
            if (typeName.uri == SchemaSymbols.URI_SCHEMAFORSCHEMA) {
                if (IsValidBuiltInTypeName(typeName.localpart)) {
                    SchemaGrammar s4s = SchemaGrammar.GetS4SGrammar(fSchemaVersion);
                    type = s4s.GetGlobalTypeDecl(typeName.localpart);
                }
            }
            // if it's not schema built-in types, then try to get a grammar
            if (type == null) {
                //try to find schema grammar by different means....
                SchemaGrammar grammar =
                    FindSchemaGrammar(
                        XSDDescription.CONTEXT_XSITYPE,
                        typeName.uri,
                        element,
                        typeName,
                        attributes);

                if (grammar != null)
                    type = grammar.GetGlobalTypeDecl(typeName.localpart);
            }
            // still couldn't find the type, report an error
            if (type == null) {
                errorList.Add("cvc-elt.4.2");
                errorList.Add(new object[] { element.rawname, xsiType });
                return null;
            }

            // if there is no current type, set this one as current.
            // and we don't need to do extra checking
            if (fCurrentType != null) {
                short block = XSConstants.DERIVATION_NONE;
                // 4.3 The local type definition must be validly derived from the {type definition} given the union of the {disallowed substitutions} and the {type definition}'s {prohibited substitutions}, as defined in Type Derivation OK (Complex) (3.4.6) (if it is a complex type definition), or given {disallowed substitutions} as defined in Type Derivation OK (Simple) (3.14.6) (if it is a simple type definition).
                // Note: It's possible to have fCurrentType be non-null and fCurrentElemDecl
                // be null, if the current type is set using the property "root-type-definition".
                // In that case, we don't disallow any substitutions. -PM
                if (fCurrentElemDecl != null) {
                    block = fCurrentElemDecl.fBlock;
                }
                if (fCurrentType.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                    block |= ((XSComplexTypeDecl) fCurrentType).fBlock;
                }
                if (!fXSConstraints.CheckTypeDerivationOk(type, fCurrentType, block)) {
                    errorList.Add("cvc-elt.4.3");
                    errorList.Add(new object[] { element.rawname, xsiType, XS11TypeHelper.GetSchemaTypeName(fCurrentType)});
                }
            }

            return type;
        }

        //getAndCheckXsiType
        internal virtual bool GetXsiNil(QName element, string xsiNil)
        {
            // Element Locally Valid (Element)
            // 3 The appropriate case among the following must be true:
            // 3.1 If {nillable} is false, then there must be no attribute information item among the element information item's [attributes] whose [namespace name] is identical to http://www.w3.org/2001/XMLSchema-instance and whose [local name] is nil.
            if (fCurrentElemDecl != null && !fCurrentElemDecl.Nillable) {
                ReportSchemaError(
                    "cvc-elt.3.1",
                    new object[] {
                        element.rawname,
                        SchemaSymbols.URI_XSI + "," + SchemaSymbols.XSI_NIL });
            }
            // 3.2 If {nillable} is true and there is such an attribute information item and its actual value is true , then all of the following must be true:
            // 3.2.2 There must be no fixed {value constraint}.
            else {
                string value = XMLChar.Trim(xsiNil);
                if (value.Equals(SchemaSymbols.ATTVAL_TRUE, StringComparison.Ordinal)
                    || value.Equals(SchemaSymbols.ATTVAL_TRUE_1, StringComparison.Ordinal)) {
                    if (fCurrentElemDecl != null
                        && fCurrentElemDecl.ConstraintType == XSConstants.VC_FIXED) {
                        ReportSchemaError(
                            "cvc-elt.3.2.2",
                            new object[] {
                                element.rawname,
                                SchemaSymbols.URI_XSI + "," + SchemaSymbols.XSI_NIL });
                    }
                    return true;
                }
            }
            return false;
        }

        internal virtual bool AllowAttribute(XSWildcardDecl attrWildcard, QName name, SchemaGrammar grammar)
        {
            if (attrWildcard.AllowQName(name)) {
                if (grammar == null || !attrWildcard.fDisallowedDefined) {
                    return true;
                }
                return (grammar.GetGlobalAttributeDecl(name.localpart) == null);
            }
            return false;
        }

        internal virtual void ProcessAttributes(QName element, XMLAttributes attributes, XSAttributeGroupDecl attrGrp)
        {

            if (DEBUG) {
                Console.Out.WriteLine("==>processAttributes: " + attributes.Length);
            }

            // whether we have seen a Wildcard ID.
            string wildcardIDName = null;

            // for each present attribute
            int attCount = attributes.Length;

            Augmentations augs = null;
            AttributePSVImpl attrPSVI = null;

            bool isSimple =
                fCurrentType == null || fCurrentType.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE;

            XSObjectList attrUses = null;
            int useCount = 0;
            XSWildcardDecl attrWildcard = null;
            if (!isSimple) {
                attrUses = attrGrp.AttributeUses;
                useCount = attrUses.Length;
                attrWildcard = attrGrp.fAttributeWC;
            }

            // Element Locally Valid (Complex Type)
            // 3 For each attribute information item in the element information item's [attributes] excepting
            // those whose [namespace name] is identical to http://www.w3.org/2001/XMLSchema-instance and whose
            // [local name] is one of type, nil, schemaLocation or noNamespaceSchemaLocation, the appropriate
            // case among the following must be true:
            // get the corresponding attribute decl
            for (int index = 0; index < attCount; index++) {

                attributes.GetName(index, fTempQName);

                if (DEBUG) {
                    Console.Out.WriteLine("==>process attribute: " + fTempQName);
                }

                if (fAugPSVI || fIdConstraint) {
                    augs = attributes.GetAugmentations(index);
                    attrPSVI = (AttributePSVImpl) augs.GetItem(Constants.ATTRIBUTE_PSVI);
                    if (attrPSVI != null) {
                        attrPSVI.Reset();
                    } else {
                        attrPSVI = new AttributePSVImpl();
                        augs.PutItem(Constants.ATTRIBUTE_PSVI, attrPSVI);
                    }
                    // PSVI attribute: validation context
                    attrPSVI.fValidationContext = fValidationRoot;
                }

                // Element Locally Valid (Type)
                // 3.1.1 The element information item's [attributes] must be empty, excepting those
                // whose [namespace name] is identical to http://www.w3.org/2001/XMLSchema-instance and
                // whose [local name] is one of type, nil, schemaLocation or noNamespaceSchemaLocation.

                // for the 4 xsi attributes, get appropriate decl, and validate
                if (fTempQName.uri == SchemaSymbols.URI_XSI) {
                    XSAttributeDecl attrDecl = null;
                    if (fTempQName.localpart == SchemaSymbols.XSI_TYPE) {
                        attrDecl = XSI_TYPE;
                    }
                    else if (fTempQName.localpart == SchemaSymbols.XSI_NIL) {
                        attrDecl = XSI_NIL;
                    }
                    else if (fTempQName.localpart == SchemaSymbols.XSI_SCHEMALOCATION) {
                        attrDecl = XSI_SCHEMALOCATION;
                    }
                    else if (fTempQName.localpart == SchemaSymbols.XSI_NONAMESPACESCHEMALOCATION) {
                        attrDecl = XSI_NONAMESPACESCHEMALOCATION;
                    }
                    if (attrDecl != null) {
                        ProcessOneAttribute(element, attributes, index, attrDecl, null, attrPSVI);
                        continue;
                    }
                }

                // for namespace attributes, no_validation/unknow_validity
                if (fTempQName.rawname == XMLSymbols.PREFIX_XMLNS
                    || fTempQName.rawname.StartsWith("xmlns:", StringComparison.Ordinal)) {
                    continue;
                }

                // simple type doesn't allow any other attributes
                if (isSimple) {
                    ReportSchemaError(
                        "cvc-type.3.1.1",
                        new object[] { element.rawname, fTempQName.rawname });
                    continue;
                }

                // it's not xmlns, and not xsi, then we need to find a decl for it
                XSAttributeUseImpl currUse = null, oneUse;
                for (int i = 0; i < useCount; i++) {
                    oneUse = (XSAttributeUseImpl) attrUses.Item(i);
                    if (oneUse.fAttrDecl.fName == fTempQName.localpart
                        && oneUse.fAttrDecl.fTargetNamespace == fTempQName.uri) {
                        currUse = oneUse;
                        break;
                    }
                }

                // 3.2 otherwise all of the following must be true:
                // 3.2.1 There must be an {attribute wildcard}.
                // 3.2.2 The attribute information item must be valid with respect to it as defined in Item Valid (Wildcard) (3.10.4).

                // if failed, get it from wildcard
                if (currUse == null) {
                    //if (attrWildcard == null)
                    //    reportSchemaError("cvc-complex-type.3.2.1", new Object[]{element.rawname, fTempQName.rawname});
                    SchemaGrammar grammar = (fSchemaVersion < Constants.SCHEMA_VERSION_1_1)
                        ? null : FindSchemaGrammar(
                            XSDDescription.CONTEXT_ATTRIBUTE, fTempQName.uri, element, fTempQName, attributes);
                    if (attrWildcard == null || !AllowAttribute(attrWildcard, fTempQName, grammar)) {
                        // so this attribute is not allowed
                        ReportSchemaError(
                            "cvc-complex-type.3.2.2",
                            new object[] { element.rawname, fTempQName.rawname });

                        // We have seen an attribute that was not declared
                        fNFullValidationDepth = fElementDepth;

                        continue;
                    }
                }

                XSAttributeDecl currDecl = null;
                if (currUse != null) {
                    currDecl = currUse.fAttrDecl;
                } else {
                    // which means it matches a wildcard
                    // skip it if processContents is skip
                    if (attrWildcard.fProcessContents == XSWildcardConstants.PC_SKIP)
                        continue;

                    //try to find grammar by different means...
                    SchemaGrammar grammar =
                        FindSchemaGrammar(
                            XSDDescription.CONTEXT_ATTRIBUTE,
                            fTempQName.uri,
                            element,
                            fTempQName,
                            attributes);

                    if (grammar != null) {
                        currDecl = grammar.GetGlobalAttributeDecl(fTempQName.localpart);
                    }

                    // if can't find
                    if (currDecl == null) {
                        // if strict, report error
                        if (attrWildcard.fProcessContents == XSWildcardConstants.PC_STRICT) {
                            ReportSchemaError(
                               "cvc-complex-type.3.2.2",
                               new object[] { element.rawname, fTempQName.rawname });
                         }

                        // then continue to the next attribute
                        continue;
                    } else {
                        // 5 Let [Definition:]  the wild IDs be the set of all attribute information item to which clause 3.2 applied and whose validation resulted in a context-determined declaration of mustFind or no context-determined declaration at all, and whose [local name] and [namespace name] resolve (as defined by QName resolution (Instance) (3.15.4)) to an attribute declaration whose {type definition} is or is derived from ID. Then all of the following must be true:
                        // 5.1 There must be no more than one item in wild IDs.
                        //
                        // Only applies to XML Schema 1.0
                        if (fSchemaVersion < Constants.SCHEMA_VERSION_1_1
                            && currDecl.fType.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE
                            && ((XSSimpleType) currDecl.fType).IsIDType) {
                            if (wildcardIDName != null) {
                                ReportSchemaError(
                                    "cvc-complex-type.5.1",
                                    new object[] { element.rawname, currDecl.fName, wildcardIDName });
                            } else
                                wildcardIDName = currDecl.fName;
                        }
                    }
                }

                ProcessOneAttribute(element, attributes, index, currDecl, currUse, attrPSVI);
            } // end of for (all attributes)

            // 5.2 If wild IDs is non-empty, there must not be any attribute uses among the {attribute uses} whose {attribute declaration}'s {type definition} is or is derived from ID.
            //
            // Only applies to XML Schema 1.0
            // Since we do not set the wildcardIDName if it's 1.1, no need to explicitly check for the version
            if (!isSimple && attrGrp.fIDAttrName != null && wildcardIDName != null) {
                ReportSchemaError(
                    "cvc-complex-type.5.2",
                    new object[] { element.rawname, wildcardIDName, attrGrp.fIDAttrName });
            }
        }

        //processAttributes
        internal virtual void ProcessOneAttribute(QName element, XMLAttributes attributes, int index, XSAttributeDecl currDecl, XSAttributeUseImpl currUse, AttributePSVImpl attrPSVI)
        {

            string attrValue = attributes.GetValue(index);
            fXSIErrorReporter.PushContext();

            // Attribute Locally Valid
            // For an attribute information item to be locally valid with respect to an attribute declaration all of the following must be true:
            // 1 The declaration must not be absent (see Missing Sub-components (5.3) for how this can fail to be the case).
            // 2 Its {type definition} must not be absent.
            // 3 The item's normalized value must be locally valid with respect to that {type definition} as per String Valid (3.14.4).
            // get simple type
            XSSimpleType attDV = currDecl.fType;

            object actualValue = null;
            try {
                actualValue = attDV.Validate(attrValue, fValidationState, fValidatedInfo);

                // store the normalized value
                if (fNormalizeData) {
                    attributes.SetValue(index, fValidatedInfo.normalizedValue);
                }
                // PSVI: element notation
                if (attDV.Variety == XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC
                    && attDV.PrimitiveKind == XSSimpleTypeConstants.PRIMITIVE_NOTATION) {
                    QName qName = (QName) actualValue;
                    SchemaGrammar grammar = fGrammarBucket.GetGrammar(qName.uri);

                    //REVISIT: is it possible for the notation to be in different namespace than the attribute
                    //with which it is associated, CHECK !!  <fof n1:att1 = "n2:notation1" ..>
                    // should we give chance to the application to be able to  retrieve a grammar - nb
                    //REVISIT: what would be the triggering component here.. if it is attribute value that
                    // triggered the loading of grammar ?? -nb

                    if (grammar != null) {
                        fNotation = grammar.GetGlobalNotationDecl(qName.localpart);
                    }
                }
            }
            catch (InvalidDatatypeValueException idve) {
                ReportSchemaError(idve.Key, idve.Args);
                ReportSchemaError(
                    "cvc-attribute.3",
                    new object[] { element.rawname, fTempQName.rawname, attrValue,
                            (attDV is XSSimpleTypeDecl) ?
                                    ((XSSimpleTypeDecl) attDV).TypeName : attDV.Name});
            }

            // get the value constraint from use or decl
            // 4 The item's actual value must match the value of the {value constraint}, if it is present and fixed.                 // now check the value against the simpleType
            if (actualValue != null && currDecl.ConstraintType == XSConstants.VC_FIXED) {
                if (!EqualityHelper.IsEqual(fValidatedInfo, currDecl.fDefault, fSchemaVersion)) {
                    ReportSchemaError(
                        "cvc-attribute.4",
                        new object[] {
                            element.rawname,
                            fTempQName.rawname,
                            attrValue,
                            currDecl.fDefault.StringValue()});
                }
            }

            // 3.1 If there is among the {attribute uses} an attribute use with an {attribute declaration} whose {name} matches the attribute information item's [local name] and whose {target namespace} is identical to the attribute information item's [namespace name] (where an absent {target namespace} is taken to be identical to a [namespace name] with no value), then the attribute information must be valid with respect to that attribute use as per Attribute Locally Valid (Use) (3.5.4). In this case the {attribute declaration} of that attribute use is the context-determined declaration for the attribute information item with respect to Schema-Validity Assessment (Attribute) (3.2.4) and Assessment Outcome (Attribute) (3.2.5).
            if (actualValue != null
                && currUse != null
                && currUse.fConstraintType == XSConstants.VC_FIXED) {
                if (!EqualityHelper.IsEqual(fValidatedInfo, currUse.fDefault, fSchemaVersion)) {
                    ReportSchemaError(
                        "cvc-complex-type.3.1",
                        new object[] {
                            element.rawname,
                            fTempQName.rawname,
                            attrValue,
                            currUse.fDefault.StringValue()});
                }
            }
            if (fIdConstraint) {
                attrPSVI.fValue.CopyFrom(fValidatedInfo);
            }

            if (fAugPSVI) {
                // PSVI: attribute declaration
                attrPSVI.fDeclaration = currDecl;
                // PSVI: attribute type
                attrPSVI.fTypeDecl = attDV;

                // PSVI: attribute normalized value
                // NOTE: we always store the normalized value, even if it's invlid,
                // because it might still be useful to the user. But when the it's
                // not valid, the normalized value is not trustable.
                attrPSVI.fValue.CopyFrom(fValidatedInfo);

                // PSVI: validation attempted:
                attrPSVI.fValidationAttempted = ItemPSVIConstants.VALIDATION_FULL;

                // We have seen an attribute that was declared.
                fNNoneValidationDepth = fElementDepth;

                string[] errors = fXSIErrorReporter.MergeContext();
                // PSVI: error codes
                attrPSVI.fErrors = errors;
                // PSVI: validity
                attrPSVI.fValidity =
                    (errors == null) ? ItemPSVIConstants.VALIDITY_VALID : ItemPSVIConstants.VALIDITY_INVALID;
            }
        }

        internal virtual void AddDefaultAttributes(QName element, XMLAttributes attributes, XSAttributeGroupDecl attrGrp)
        {
            // Check after all specified attrs are scanned
            // (1) report error for REQUIRED attrs that are missing (V_TAGc)
            // REVISIT: should we check prohibited attributes?
            // (2) report error for PROHIBITED attrs that are present (V_TAGc)
            // (3) add default attrs (FIXED and NOT_FIXED)
            //
            if (DEBUG) {
                Console.Out.WriteLine("==>addDefaultAttributes: " + element);
            }
            XSObjectList attrUses = attrGrp.AttributeUses;
            int useCount = attrUses.Length;
            XSAttributeUseImpl currUse;
            XSAttributeDecl currDecl;
            short constType;
            ValidatedInfo defaultValue;
            bool isSpecified;
            QName attName;
            // for each attribute use
            for (int i = 0; i < useCount; i++) {

                currUse = (XSAttributeUseImpl) attrUses.Item(i);
                currDecl = currUse.fAttrDecl;
                // get value constraint
                constType = currUse.fConstraintType;
                defaultValue = currUse.fDefault;
                if (constType == XSConstants.VC_NONE) {
                    constType = currDecl.ConstraintType;
                    defaultValue = currDecl.fDefault;
                }
                // whether this attribute is specified
                isSpecified = attributes.GetValue(currDecl.fTargetNamespace, currDecl.fName) != null;

                // Element Locally Valid (Complex Type)
                // 4 The {attribute declaration} of each attribute use in the {attribute uses} whose
                // {required} is true matches one of the attribute information items in the element
                // information item's [attributes] as per clause 3.1 above.
                if (currUse.fUse == SchemaSymbols.USE_REQUIRED) {
                    if (!isSpecified) {
                        if (currDecl.fTargetNamespace != null) {
                           ReportSchemaError(
                                    "cvc-complex-type.4_ns",
                                    new object[] { element.rawname, currDecl.fName, currDecl.fTargetNamespace });
                        }
                        else {
                           ReportSchemaError(
                                    "cvc-complex-type.4",
                                    new object[] { element.rawname, currDecl.fName });
                        }
                    }
                }
                // if the attribute is not specified, then apply the value constraint
                if (!isSpecified && constType != XSConstants.VC_NONE) {

                    // Apply extra checking rules (ID/IDREF/ENTITY)
                    XSSimpleType attDV = currDecl.fType;
                    bool facetChecking = fValidationState.NeedFacetChecking();
                    try {
                        fValidationState.SetFacetChecking(false);
                        attDV.Validate(fValidationState, defaultValue);
                    }
                    catch (InvalidDatatypeValueException idve) {
                        ReportSchemaError(idve.Key, idve.Args);
                    }
                    fValidationState.SetFacetChecking(facetChecking);

                    attName =
                        new QName(null, currDecl.fName, currDecl.fName, currDecl.fTargetNamespace);
                    string normalized = (defaultValue != null) ? defaultValue.StringValue() : "";
                    int attrIndex;
                    if (attributes is XMLAttributesImpl) {
                        XMLAttributesImpl attrs = (XMLAttributesImpl) attributes;
                        attrIndex = attrs.Length;
                        attrs.AddAttributeNS(attName, "CDATA", normalized);
                    }
                    else {
                        attrIndex = attributes.AddAttribute(attName, "CDATA", normalized);
                    }

                    if (fAugPSVI) {

                        // PSVI: attribute is "schema" specified
                        Augmentations augs = attributes.GetAugmentations(attrIndex);
                        AttributePSVImpl attrPSVI = new AttributePSVImpl();
                        augs.PutItem(Constants.ATTRIBUTE_PSVI, attrPSVI);

                        attrPSVI.fDeclaration = currDecl;
                        attrPSVI.fTypeDecl = currDecl.fType;
                        attrPSVI.fValue.CopyFrom(defaultValue);
                        attrPSVI.fValidationContext = fValidationRoot;
                        attrPSVI.fValidity = ItemPSVIConstants.VALIDITY_VALID;
                        attrPSVI.fValidationAttempted = ItemPSVIConstants.VALIDATION_FULL;
                        attrPSVI.fSpecified = true;
                    }
                }

            } // for
        }

        // addDefaultAttributes
        /// <summary>
        /// If there is not text content, and there is a
        ///  {value constraint} on the corresponding element decl, then return
        ///  an XMLString representing the default value.
        /// </summary>
        internal virtual void ProcessElementContent(QName element)
        {
            // 1 If the item is ?valid? with respect to an element declaration as per Element Locally Valid (Element) (?3.3.4) and the {value constraint} is present, but clause 3.2 of Element Locally Valid (Element) (?3.3.4) above is not satisfied and the item has no element or character information item [children], then schema. Furthermore, the post-schema-validation infoset has the canonical lexical representation of the {value constraint} value as the item's [schema normalized value] property.
            if (fCurrentElemDecl != null
                && fCurrentElemDecl.fDefault != null
                && !fSawText
                && !fSubElement
                && !fNil) {

                string strv = fCurrentElemDecl.fDefault.StringValue();
                int bufLen = strv.Length;
                if (fNormalizedStr.ch == null || fNormalizedStr.ch.Length < bufLen) {
                    fNormalizedStr.ch = new char[bufLen];
                }
                strv.GetChars(0, bufLen, fNormalizedStr.ch, 0);
                fNormalizedStr.offset = 0;
                fNormalizedStr.length = bufLen;
                fDefaultValue = fNormalizedStr;
            }
            // fixed values are handled later, after xsi:type determined.

            fValidatedInfo.normalizedValue = null;

            // Element Locally Valid (Element)
            // 3.2.1 The element information item must have no character or element information item [children].
            if (fNil) {
                if (fSubElement || fSawText) {
                    ReportSchemaError(
                        "cvc-elt.3.2.1",
                        new object[] {
                            element.rawname,
                            SchemaSymbols.URI_XSI + "," + SchemaSymbols.XSI_NIL });
                }
            }

            this.fValidatedInfo.Reset();

            // 5 The appropriate case among the following must be true:
            // 5.1 If the declaration has a {value constraint}, the item has neither element nor character [children] and clause 3.2 has not applied, then all of the following must be true:
            if (fCurrentElemDecl != null
                && fCurrentElemDecl.ConstraintType != XSConstants.VC_NONE
                && !fSubElement
                && !fSawText
                && !fNil) {
                // 5.1.1 If the actual type definition is a local type definition then the canonical lexical representation of the {value constraint} value must be a valid default for the actual type definition as defined in Element Default Valid (Immediate) (3.3.6).
                if (fCurrentType != fCurrentElemDecl.fType) {
                    //REVISIT:we should pass ValidatedInfo here.
                    if (fXSConstraints
                        .ElementDefaultValidImmediate(
                            fCurrentType,
                            fCurrentElemDecl.fDefault.StringValue(),
                            fState4XsiType,
                            null)
                        == null)
                        ReportSchemaError(
                            "cvc-elt.5.1.1",
                            new object[] {
                                element.rawname,
                                fCurrentType.Name,
                                fCurrentElemDecl.fDefault.StringValue()});
                }
                // 5.1.2 The element information item with the canonical lexical representation of the {value constraint} value used as its normalized value must be valid with respect to the actual type definition as defined by Element Locally Valid (Type) (3.3.4).
                // REVISIT: don't use toString, but validateActualValue instead
                //          use the fState4ApplyDefault
                ElementLocallyValidType(element, fCurrentElemDecl.fDefault.StringValue());
            } else {
                // The following method call also deal with clause 1.2.2 of the constraint
                // Validation Rule: Schema-Validity Assessment (Element)

                // 5.2 If the declaration has no {value constraint} or the item has either element or character [children] or clause 3.2 has applied, then all of the following must be true:
                // 5.2.1 The element information item must be valid with respect to the actual type definition as defined by Element Locally Valid (Type) (3.3.4).
                object actualValue = ElementLocallyValidType(element, fBuffer);
                // 5.2.2 If there is a fixed {value constraint} and clause 3.2 has not applied, all of the following must be true:
                if (fCurrentElemDecl != null
                    && fCurrentElemDecl.ConstraintType == XSConstants.VC_FIXED
                    && !fNil) {
                    string content = fBuffer.ToString();
                    // 5.2.2.1 The element information item must have no element information item [children].
                    if (fSubElement)
                        ReportSchemaError("cvc-elt.5.2.2.1", new object[] { element.rawname });
                    // 5.2.2.2 The appropriate case among the following must be true:
                    if (fCurrentType.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                        XSComplexTypeDecl ctype = (XSComplexTypeDecl) fCurrentType;
                        // 5.2.2.2.1 If the {content type} of the actual type definition is mixed, then the initial value of the item must match the canonical lexical representation of the {value constraint} value.
                        if (ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED) {
                            // REVISIT: how to get the initial value, does whiteSpace count?
                            if (!fCurrentElemDecl.fDefault.normalizedValue.Equals(content, StringComparison.Ordinal))
                                ReportSchemaError(
                                    "cvc-elt.5.2.2.2.1",
                                    new object[] {
                                        element.rawname,
                                        content,
                                        fCurrentElemDecl.fDefault.normalizedValue });
                        }
                        // 5.2.2.2.2 If the {content type} of the actual type definition is a simple type definition, then the actual value of the item must match the canonical lexical representation of the {value constraint} value.
                        else if (ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE) {
                            if (actualValue != null &&
                                    !EqualityHelper.IsEqual(fValidatedInfo, fCurrentElemDecl.fDefault, fSchemaVersion)) {
                                ReportSchemaError(
                                    "cvc-elt.5.2.2.2.2",
                                    new object[] {
                                        element.rawname,
                                        content,
                                        fCurrentElemDecl.fDefault.StringValue()});
                            }
                        }
                    } else if (fCurrentType.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                        if (actualValue != null &&
                                !EqualityHelper.IsEqual(fValidatedInfo, fCurrentElemDecl.fDefault, fSchemaVersion)) {
                            // REVISIT: the spec didn't mention this case: fixed
                            //          value with simple type
                            ReportSchemaError(
                                "cvc-elt.5.2.2.2.2",
                                new object[] {
                                    element.rawname,
                                    content,
                                    fCurrentElemDecl.fDefault.StringValue()});
                        }
                    }
                }
            }

            if (fDefaultValue == null && fNormalizeData && fDocumentHandler != null && fUnionType) {
                // for union types we need to send data because we delayed sending
                // this data when we received it in the characters() call.
                string content = fValidatedInfo.normalizedValue;
                if (content == null)
                    content = fBuffer.ToString();

                int bufLen = content.Length;
                if (fNormalizedStr.ch == null || fNormalizedStr.ch.Length < bufLen) {
                    fNormalizedStr.ch = new char[bufLen];
                }
                content.GetChars(0, bufLen, fNormalizedStr.ch, 0);
                fNormalizedStr.offset = 0;
                fNormalizedStr.length = bufLen;
                fDocumentHandler.Characters(fNormalizedStr, null);
            }
        }

        // processElementContent
        internal virtual object ElementLocallyValidType(QName element, object textContent)
        {
            if (fCurrentType == null)
                return null;

            object retValue = null;
            // Element Locally Valid (Type)
            // 3 The appropriate case among the following must be true:
            // 3.1 If the type definition is a simple type definition, then all of the following must be true:
            if (fCurrentType.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                // 3.1.2 The element information item must have no element information item [children].
                if (fSubElement) {
                    ReportSchemaError("cvc-type.3.1.2", new object[] { element.rawname, XS11TypeHelper.GetSchemaTypeName(fCurrentType) });
                }
                else if (!fNil) {
                    // 3.1.3 If clause 3.2 of Element Locally Valid (Element) (3.3.4) did not apply, then the normalized value must be valid with respect to the type definition as defined by String Valid (3.14.4).
                    XSSimpleType dv = (XSSimpleType) fCurrentType;
                    try {
                        if (!fNormalizeData || fUnionType) {
                            fValidationState.SetNormalizationRequired(true);
                        }
                        retValue = dv.Validate(textContent, fValidationState, fValidatedInfo);

                        // additional check for assertions processing, for simple type having variety 'union'
                        if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                            fAssertionValidator.ExtraCheckForSTUnionAssertsElem(dv, JavaString.ValueOf(textContent), fValidatedInfo);
                        }
                    } catch (InvalidDatatypeValueException e) {
                        fIsAssertProcessingNeededForSTUnionElem = false;
                        ReportSchemaError(e.Key, e.Args);
                        ReportSchemaError(
                            "cvc-type.3.1.3",
                            new object[] { element.rawname, textContent });
                    }
                }
            } else {
                // 3.2 If the type definition is a complex type definition, then the element information item must be valid with respect to the type definition as per Element Locally Valid (Complex Type) (3.4.4);
                retValue = ElementLocallyValidComplexType(element, textContent);
            }

            return retValue;
        }

        // elementLocallyValidType
        internal virtual object ElementLocallyValidComplexType(QName element, object textContent)
        {
            object actualValue = null;
            XSComplexTypeDecl ctype = (XSComplexTypeDecl) fCurrentType;

            // Element Locally Valid (Complex Type)
            // For an element information item to be locally valid with respect to a complex type definition all of the following must be true:
            // 1 {abstract} is false.
            // 2 If clause 3.2 of Element Locally Valid (Element) (3.3.4) did not apply, then the appropriate case among the following must be true:
            if (!fNil) {
                // 2.1 If the {content type} is empty, then the element information item has no character or element information item [children].
                if (ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_EMPTY
                    && (fSubElement || fSawText)) {
                    ReportSchemaError("cvc-complex-type.2.1", new object[] { element.rawname });
                }
                // 2.2 If the {content type} is a simple type definition, then the element information item has no element information item [children], and the normalized value of the element information item is valid with respect to that simple type definition as defined by String Valid (3.14.4).
                else if (ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE) {
                    if (fSubElement)
                        ReportSchemaError("cvc-complex-type.2.2", new object[] { element.rawname });
                    XSSimpleType dv = ctype.fXSSimpleType;
                    try {
                        if (!fNormalizeData || fUnionType) {
                            fValidationState.SetNormalizationRequired(true);
                        }
                        actualValue = dv.Validate(textContent, fValidationState, fValidatedInfo);

                        // additional check for assertions processing, for simple type having variety 'union'
                        if (fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                            fAssertionValidator.ExtraCheckForSTUnionAssertsElem(dv, JavaString.ValueOf(textContent), fValidatedInfo);
                        }
                    } catch (InvalidDatatypeValueException e) {
                        fIsAssertProcessingNeededForSTUnionElem = false;
                        ReportSchemaError(e.Key, e.Args);
                        ReportSchemaError("cvc-complex-type.2.2", new object[] { element.rawname });
                    }
                    // REVISIT: eventually, this method should return the same actualValue as elementLocallyValidType...
                    // obviously it'll return null when the content is complex.
                }
                // 2.3 If the {content type} is element-only, then the element information item has no character information item [children] other than those whose [character code] is defined as a white space in [XML 1.0 (Second Edition)].
                else if (ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_ELEMENT) {
                    if (fSawCharacters) {
                        ReportSchemaError("cvc-complex-type.2.3", new object[] { element.rawname });
                    }
                }
                // 2.4 If the {content type} is element-only or mixed, then the sequence of the element information item's element information item [children], if any, taken in order, is valid with respect to the {content type}'s particle, as defined in Element Sequence Locally Valid (Particle) (3.9.4).
                if (ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_ELEMENT
                    || ctype.fContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED) {
                    // if the current state is a valid state, check whether
                    // it's one of the final states.
                    if (DEBUG) {
                        Console.Out.WriteLine(fCurrCMState);
                    }
                    if (fCurrCMState[0] >= 0 && !fCurrentCM.EndContentModel(fCurrCMState)) {
                        string expected = ExpectedStr(fCurrentCM.WhatCanGoHere(fCurrCMState));
                        int[] occurenceInfo = fCurrentCM.OccurenceInfo(fCurrCMState);
                        if (occurenceInfo != null) {
                            int minOccurs = occurenceInfo[0];
                            int count = occurenceInfo[2];
                            // Check if this is a violation of minOccurs
                            if (count < minOccurs) {
                                int required = minOccurs - count;
                                if (required > 1) {
                                    ReportSchemaError("cvc-complex-type.2.4.j", new object[] { element.rawname,
                                            fCurrentCM.GetTermName(occurenceInfo[3]), JavaInteger.ToString(minOccurs), JavaInteger.ToString(required) });
                                }
                                else {
                                    ReportSchemaError("cvc-complex-type.2.4.i", new object[] { element.rawname,
                                            fCurrentCM.GetTermName(occurenceInfo[3]), JavaInteger.ToString(minOccurs) });
                                }
                            }
                            else {
                                ReportSchemaError("cvc-complex-type.2.4.b", new object[] { element.rawname, expected });
                            }
                        }
                        else {
                            ReportSchemaError("cvc-complex-type.2.4.b", new object[] { element.rawname, expected });
                        }
                    }
                }
            }
            return actualValue;
        }

        // elementLocallyValidComplexType
        internal virtual void ProcessRootTypeQName(LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName rootTypeQName)
        {
            string rootTypeNamespace = rootTypeQName.NamespaceURI;
            // Add namespace to symbol table, to make sure it's interned.
            // This namespace may be later compared with other values using ==.
            rootTypeNamespace = fSymbolTable.AddSymbol(rootTypeNamespace);
            if (rootTypeNamespace != null && rootTypeNamespace.Equals(XMLConstants.NULL_NS_URI, StringComparison.Ordinal)) {
                rootTypeNamespace = null;
            }
            if (SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(rootTypeNamespace, StringComparison.Ordinal)) {
                string rootLocalPart = rootTypeQName.LocalPart;
                if (IsValidBuiltInTypeName(rootLocalPart)) {
                    SchemaGrammar s4s = SchemaGrammar.GetS4SGrammar(fSchemaVersion);
                    fCurrentType = s4s.GetGlobalTypeDecl(rootLocalPart);
                }
            }
            else {
                SchemaGrammar grammarForRootType = FindSchemaGrammar(
                        XSDDescription.CONTEXT_ELEMENT, rootTypeNamespace, null, null, null);
                if (grammarForRootType != null) {
                    fCurrentType = grammarForRootType.GetGlobalTypeDecl(rootTypeQName.LocalPart);
                }
            }
            if (fCurrentType == null) {
                string typeName = (rootTypeQName.Prefix.Equals(XMLConstants.DEFAULT_NS_PREFIX, StringComparison.Ordinal)) ?
                        rootTypeQName.LocalPart :
                            rootTypeQName.Prefix+":"+rootTypeQName.LocalPart;
                        ReportSchemaError("cvc-type.1", new object[] {typeName});
            }
        }

        // processRootTypeQName
        internal virtual void ProcessRootElementDeclQName(LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace.QName rootElementDeclQName, QName element)
        {
            string rootElementDeclNamespace = rootElementDeclQName.NamespaceURI;
            // Add namespace to symbol table, to make sure it's interned.
            // This namespace may be later compared with other values using ==.
            rootElementDeclNamespace = fSymbolTable.AddSymbol(rootElementDeclNamespace);
            if (rootElementDeclNamespace != null && rootElementDeclNamespace.Equals(XMLConstants.NULL_NS_URI, StringComparison.Ordinal)) {
                rootElementDeclNamespace = null;
            }
            SchemaGrammar grammarForRootElement = FindSchemaGrammar(
                    XSDDescription.CONTEXT_ELEMENT, rootElementDeclNamespace, null, null, null);
            if (grammarForRootElement != null) {
                fCurrentElemDecl = grammarForRootElement.GetGlobalElementDecl(rootElementDeclQName.LocalPart);
            }
            if (fCurrentElemDecl == null) {
                string declName = (rootElementDeclQName.Prefix.Equals(XMLConstants.DEFAULT_NS_PREFIX, StringComparison.Ordinal)) ?
                        rootElementDeclQName.LocalPart :
                            rootElementDeclQName.Prefix+":"+rootElementDeclQName.LocalPart;
                        ReportSchemaError("cvc-elt.1.a", new object[] {declName});
            }
            else {
                CheckElementMatchesRootElementDecl(fCurrentElemDecl, element);
            }
        }

        // processRootElementDeclQName
        internal virtual void CheckElementMatchesRootElementDecl(XSElementDecl rootElementDecl, QName element)
        {
            // Report an error if the name of the element does
            // not match the name of the specified element declaration.
            if (element.localpart != rootElementDecl.fName ||
                element.uri != rootElementDecl.fTargetNamespace) {
                ReportSchemaError("cvc-elt.1.b", new object[] {element.rawname, rootElementDecl.fName});
            }
        }

        // checkElementMatchesRootElementDecl
        private string ExpectedStr(IList expected)
        {
            StringBuilder ret = new StringBuilder("{");
            int size = expected.Count;
            for (int i = 0; i < size; i++) {
                if (i > 0)
                    ret.Append(", ");
                ret.Append(expected[i].ToString());
            }
            ret.Append('}');
            return ret.ToString();
        }
    }
}
