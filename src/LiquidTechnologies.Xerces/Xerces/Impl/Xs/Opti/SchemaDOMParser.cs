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
// (org/apache/xerces/impl/xs/opti/SchemaDOMParser.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    public class SchemaDOMParser : DefaultXMLDocumentHandler
    {
        //
        // Data
        //
        /// <summary>Property identifier: error reporter.</summary>
        public static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Feature identifier: generate synthetic annotations.</summary>
        public static readonly string GENERATE_SYNTHETIC_ANNOTATION = Constants.XERCES_FEATURE_PREFIX + Constants.GENERATE_SYNTHETIC_ANNOTATIONS_FEATURE;

        // the locator containing line/column information
        protected internal XMLLocator fLocator;

        // namespace context, needed for producing
        // representations of annotations
        protected internal NamespaceContext fNamespaceContext = null;

        internal SchemaDOM schemaDOM;

        internal XMLParserConfiguration config;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public SchemaDOMParser(XMLParserConfiguration config)
        {
            this.config = config;
            config.DocumentHandler = this;
            config.DTDHandler = this;
            config.DTDContentModelHandler = this;
        }

        // Reference to the current annotation element.
        private ElementImpl fCurrentAnnotationElement;

        // where an annotation element itself begins
        // -1 means not in an annotation's scope
        private int fAnnotationDepth = -1;

        // Where xs:appinfo or xs:documentation starts;
        // -1 means not in the scope of either of the two elements.
        private int fInnerAnnotationDepth = -1;

        // The current element depth
        private int fDepth = -1;

        // Use to report the error when characters are not allowed.
        internal XMLErrorReporter fErrorReporter;

        // fields for generate-synthetic annotations feature
        private bool fGenerateSyntheticAnnotation = false;

        private BooleanStack fHasNonSchemaAttributes = new BooleanStack();

        private BooleanStack fSawAnnotation = new BooleanStack();

        private XMLAttributes fEmptyAttr = new XMLAttributesImpl();

        // fields for conditional inclusion
        private XSDecimal fSupportedVersion;

        private int fIgnoreDepth = -1;

        private bool fPerformConditionalInclusion = true;

        //REVISIT: use feature
        
        // instance variable to support XML Schema 1.1 conditional include processing.
        private SchemaConditionalIncludeHelper schemaCondlInclHelper = new SchemaConditionalIncludeHelper();

        //
        // XMLDocumentHandler methods
        //
        public override void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {
            fErrorReporter = (XMLErrorReporter)config.GetProperty(ERROR_REPORTER);
            fGenerateSyntheticAnnotation = config.GetFeature(GENERATE_SYNTHETIC_ANNOTATION);
            fHasNonSchemaAttributes.Clear();
            fSawAnnotation.Clear();
            schemaDOM = new SchemaDOM();
            fCurrentAnnotationElement = null;
            fAnnotationDepth = -1;
            fInnerAnnotationDepth = -1;
            fDepth = -1;
            fIgnoreDepth = -1;
            fLocator = locator;
            fNamespaceContext = namespaceContext;
            schemaDOM.DocumentURI = locator.ExpandedSystemId;
        }

        // startDocument(XMLLocator,String,NamespaceContext, Augmentations)
        /// <summary>The end of the document.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void EndDocument(Augmentations augs)
        {
            // To debug the DOM created uncomment the line below
            // schemaDOM.printDOM();
        }

        // endDocument()
        /// <summary>A comment.</summary>
        /// <param name="text">The text in the comment.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by application to signal an error.</exception>
        public override void Comment(XMLString text, Augmentations augs)
        {
            if(fAnnotationDepth > -1 && fIgnoreDepth == -1) {
                schemaDOM.Comment(text);
            }
        }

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
        public override void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
            if (fAnnotationDepth > -1 && fIgnoreDepth == -1) {
                schemaDOM.ProcessingInstruction(target, data);
            }
        }

        /// <summary>Character content.</summary>
        /// <param name="text">The content.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void Characters(XMLString text, Augmentations augs)
        {
            if (fIgnoreDepth > -1) {
                return;
            }
            // when it's not within xs:appinfo or xs:documentation
            if (fInnerAnnotationDepth == -1 ) {
                for (int i=text.offset; i<text.offset+text.length; i++) {
                    // and there is a non-whitespace character
                    if (!XMLChar.IsSpace(text.ch[i])) {
                        // the string we saw: starting from the first non-whitespace character.
                        string txt = new string(text.ch, i, text.length+text.offset-i);
                        // report an error
                        fErrorReporter.ReportError(fLocator,
                                XSMessageFormatter.SCHEMA_DOMAIN,
                                "s4s-elt-character",
                                new object[]{txt},
                                XMLErrorReporter.SEVERITY_ERROR);
                        break;
                    }
                }
                // don't call super.characters() when it's not within one of the 2
                // annotation elements: the traversers ignore them anyway. We can
                // save time/memory creating the text nodes.
            }
            // when it's within either of the 2 elements, characters are allowed
            // and we need to store them.
            else {
                schemaDOM.Characters(text);
            }
        }

        /// <summary>The start of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            fDepth++;

            // conditional inclusion
            // We ignore descendants if parent is being ignored
            if (fPerformConditionalInclusion) {
                if (fIgnoreDepth > -1) {
                    fIgnoreDepth++;
                    return;
                }

                // perform conditional exclusion checks for schema versioning namespace
                // (does not apply to <schema> element).
                if (fDepth > -1) {
                    CheckVersionControlAttributes(element, attributes);
                    if (fIgnoreDepth > -1) {
                        return;
                    }
                }
            }

            // while it is true that non-whitespace character data
            // may only occur in appInfo or documentation
            // elements, it's certainly legal for comments and PI's to
            // occur as children of annotation; we need
            // to account for these here.
            if (fAnnotationDepth == -1) {
                if (element.uri == SchemaSymbols.URI_SCHEMAFORSCHEMA &&
                        element.localpart == SchemaSymbols.ELT_ANNOTATION) {
                    if (fGenerateSyntheticAnnotation) {
                        if (fSawAnnotation.Size() > 0) {
                            fSawAnnotation.Pop();
                        }
                        fSawAnnotation.Push(true);
                    }
                    fAnnotationDepth = fDepth;
                    schemaDOM.StartAnnotation(element, attributes, fNamespaceContext);
                    fCurrentAnnotationElement = schemaDOM.StartElement(element, attributes,
                            fLocator.LineNumber,
                            fLocator.ColumnNumber,
                            fLocator.CharacterOffset);
                    return;
                }
                else if (element.uri == SchemaSymbols.URI_SCHEMAFORSCHEMA && fGenerateSyntheticAnnotation) {
                    fSawAnnotation.Push(false);
                    fHasNonSchemaAttributes.Push(HasNonSchemaAttributes(element, attributes));
                }
            }
            else if (fDepth == fAnnotationDepth + 1) {
                fInnerAnnotationDepth = fDepth;
                schemaDOM.StartAnnotationElement(element, attributes);
            }
            else {
                schemaDOM.StartAnnotationElement(element, attributes);
                // avoid falling through; don't call startElement in this case
                return;
            }
            schemaDOM.StartElement(element, attributes,
                    fLocator.LineNumber,
                    fLocator.ColumnNumber,
                    fLocator.CharacterOffset);
        }

        /// <summary>An empty element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {

            if (fPerformConditionalInclusion) {
                if (fIgnoreDepth > -1) {
                    return;
                }

                if (fDepth > -1) {
                    // perform conditional exclusion checks for schema versioning
                    // namespace.
                    bool vcExclude = CheckVersionControlAttributes(element, attributes);
                    if (fIgnoreDepth > -1) {
                        if (vcExclude) {
                           fIgnoreDepth--;
                        }
                        return;
                    }
                }
            }

            if (fGenerateSyntheticAnnotation && fAnnotationDepth == -1 &&
                    element.uri == SchemaSymbols.URI_SCHEMAFORSCHEMA && element.localpart != SchemaSymbols.ELT_ANNOTATION && HasNonSchemaAttributes(element, attributes)) {

                schemaDOM.StartElement(element, attributes,
                        fLocator.LineNumber,
                        fLocator.ColumnNumber,
                        fLocator.CharacterOffset);

                attributes.RemoveAllAttributes();
                string schemaPrefix = fNamespaceContext.GetPrefix(SchemaSymbols.URI_SCHEMAFORSCHEMA);
                string annRawName = (schemaPrefix.Length == 0) ? SchemaSymbols.ELT_ANNOTATION : (schemaPrefix + ':' + SchemaSymbols.ELT_ANNOTATION);
                schemaDOM.StartAnnotation(annRawName, attributes, fNamespaceContext);
                string elemRawName = (schemaPrefix.Length == 0) ? SchemaSymbols.ELT_DOCUMENTATION : (schemaPrefix + ':' + SchemaSymbols.ELT_DOCUMENTATION);
                schemaDOM.StartAnnotationElement(elemRawName, attributes);
                schemaDOM.CharactersRaw("SYNTHETIC_ANNOTATION");
                schemaDOM.EndSyntheticAnnotationElement(elemRawName, false);
                schemaDOM.EndSyntheticAnnotationElement(annRawName, true);

                schemaDOM.EndElement();

                return;
            }
            // the order of events that occurs here is:
            //   schemaDOM.startAnnotation/startAnnotationElement (if applicable)
            //   schemaDOM.emptyElement  (basically the same as startElement then endElement)
            //   schemaDOM.endAnnotationElement (if applicable)
            // the order of events that would occur if this was <element></element>:
            //   schemaDOM.startAnnotation/startAnnotationElement (if applicable)
            //   schemaDOM.startElement
            //   schemaDOM.endAnnotationElement (if applicable)
            //   schemaDOM.endElementElement
            // Thus, we can see that the order of events isn't the same.  However, it doesn't
            // seem to matter.  -- PJM
            if (fAnnotationDepth == -1) {
                // this is messed up, but a case to consider:
                if (element.uri == SchemaSymbols.URI_SCHEMAFORSCHEMA &&
                        element.localpart == SchemaSymbols.ELT_ANNOTATION) {
                    schemaDOM.StartAnnotation(element, attributes, fNamespaceContext);
                }
            }
            else {
                schemaDOM.StartAnnotationElement(element, attributes);
            }

            ElementImpl newElem = schemaDOM.EmptyElement(element, attributes,
                    fLocator.LineNumber,
                    fLocator.ColumnNumber,
                    fLocator.CharacterOffset);

            if (fAnnotationDepth == -1) {
                // this is messed up, but a case to consider:
                if (element.uri == SchemaSymbols.URI_SCHEMAFORSCHEMA &&
                        element.localpart == SchemaSymbols.ELT_ANNOTATION) {
                    schemaDOM.EndAnnotation(element, newElem);
                }
            }
            else {
                schemaDOM.EndAnnotationElement(element);
            }
        }

        /// <summary>The end of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void EndElement(QName element, Augmentations augs)
        {

            // when we reach the endElement of xs:appinfo or xs:documentation,
            // change fInnerAnnotationDepth to -1
            if (fIgnoreDepth == -1) {
                if(fAnnotationDepth > -1) {
                    if (fInnerAnnotationDepth == fDepth) {
                        fInnerAnnotationDepth = -1;
                        schemaDOM.EndAnnotationElement(element);
                        schemaDOM.EndElement();
                    } else if (fAnnotationDepth == fDepth) {
                        fAnnotationDepth = -1;
                        schemaDOM.EndAnnotation(element, fCurrentAnnotationElement);
                        schemaDOM.EndElement();
                    } else { // inside a child of annotation
                        schemaDOM.EndAnnotationElement(element);
                    }
                } else { // not in an annotation at all
                    if(element.uri == SchemaSymbols.URI_SCHEMAFORSCHEMA && fGenerateSyntheticAnnotation) {
                        bool value = fHasNonSchemaAttributes.Pop();
                        bool sawann = fSawAnnotation.Pop();
                        if (value && !sawann) {
                            string schemaPrefix = fNamespaceContext.GetPrefix(SchemaSymbols.URI_SCHEMAFORSCHEMA);
                            string annRawName = (schemaPrefix.Length == 0) ? SchemaSymbols.ELT_ANNOTATION : (schemaPrefix + ':' + SchemaSymbols.ELT_ANNOTATION);
                            schemaDOM.StartAnnotation(annRawName, fEmptyAttr, fNamespaceContext);
                            string elemRawName = (schemaPrefix.Length == 0) ? SchemaSymbols.ELT_DOCUMENTATION : (schemaPrefix + ':' + SchemaSymbols.ELT_DOCUMENTATION);
                            schemaDOM.StartAnnotationElement(elemRawName, fEmptyAttr);
                            schemaDOM.CharactersRaw("SYNTHETIC_ANNOTATION");
                            schemaDOM.EndSyntheticAnnotationElement(elemRawName, false);
                            schemaDOM.EndSyntheticAnnotationElement(annRawName, true);
                        }
                    }
                    schemaDOM.EndElement();
                }
            }
            else {
                fIgnoreDepth--;
            }
            fDepth--;
        }

        /// <param name="attributes"></param>
        /// <returns></returns>
        private bool HasNonSchemaAttributes(QName element, XMLAttributes attributes)
        {
            int length = attributes.Length;
            for (int i = 0; i < length; ++i) {
                string uri = attributes.GetURI(i);
                if (uri != null && uri != SchemaSymbols.URI_SCHEMAFORSCHEMA &&
                        uri != NamespaceContextConstants.XMLNS_URI &&
                        !(uri == NamespaceContextConstants.XML_URI &&
                                attributes.GetQName(i) == SchemaSymbols.ATT_XML_LANG && element.localpart == SchemaSymbols.ELT_SCHEMA)) {
                    return true;
                }
            }
            return false;
        }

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
        public override void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            // unlikely to be called, but you never know...
            if (fAnnotationDepth != -1 && fIgnoreDepth == -1) {
                schemaDOM.Characters(text);
            }
        }

        /// <summary>The start of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void StartCDATA(Augmentations augs)
        {
            // only deal with CDATA boundaries within an annotation.
            if (fAnnotationDepth != -1 && fIgnoreDepth == -1) {
                schemaDOM.StartAnnotationCDATA();
            }
        }

        /// <summary>The end of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void EndCDATA(Augmentations augs)
        {
            // only deal with CDATA boundaries within an annotation.
            if (fAnnotationDepth != -1 && fIgnoreDepth == -1) {
                schemaDOM.EndAnnotationCDATA();
            }
        }

        //
        // other methods
        //
        /// <summary>Returns the DOM document object.</summary>
        public virtual Document Document
        {
            get
            {
                return schemaDOM;
            }
        }

        /// <summary>Delegates to SchemaParsingConfig.setFeature</summary>
        /// <param name="featureId"></param>
        /// <param name="state"></param>
        public virtual void SetFeature(string featureId, bool state)
        {
            config.SetFeature(featureId, state);
        }

        /// <summary>Delegates to SchemaParsingConfig.getFeature</summary>
        /// <param name="featureId"></param>
        /// <returns>boolean</returns>
        public virtual bool GetFeature(string featureId)
        {
            return config.GetFeature(featureId);
        }

        /// <summary>Delegates to SchemaParsingConfig.setProperty.</summary>
        /// <param name="propertyId"></param>
        /// <param name="value"></param>
        public virtual void SetProperty(string propertyId, object value)
        {
            config.SetProperty(propertyId, value);
        }

        /// <summary>Delegates to SchemaParsingConfig.getProperty.</summary>
        /// <param name="propertyId"></param>
        /// <returns>Object</returns>
        public virtual object GetProperty(string propertyId)
        {
            return config.GetProperty(propertyId);
        }

        /// <summary>Delegates to SchemaParsingConfig.setEntityResolver.</summary>
        /// <param name="er">XMLEntityResolver</param>
        public virtual void SetEntityResolver(XMLEntityResolver er)
        {
            config.EntityResolver = er;
        }

        /// <summary>Delegates parsing to SchemaParsingConfig</summary>
        /// <param name="inputSource"></param>
        /// <exception cref="IOException"></exception>
        public virtual void Parse(XMLInputSource inputSource)
        {
            config.Parse(inputSource);
        }

        /// <summary>Reset SchemaParsingConfig</summary>
        public virtual void Reset()
        {
            ((SchemaParsingConfig)config).Reset();
        }

        /// <summary>ResetNodePool on SchemaParsingConfig</summary>
        public virtual void ResetNodePool()
        {
            ((SchemaParsingConfig)config).ResetNodePool();
        }

        public virtual void SetSupportedVersion(XSDecimal version)
        {
            fSupportedVersion = version;
        }

        /*
        *  Method to check if any of attributes of schema versioning namespace should cause exclusion of a schema component along
        *  with it's descendant instructions.
        */
        private bool CheckVersionControlAttributes(QName element, XMLAttributes attributes)
        {

            bool isIgnoreSchemaComponent = false;

            // variables holding schema versioning attribute values
            BigDecimal minVer = null;
            BigDecimal maxVer = null;
            IList typeAvailableList = null;
            IList typeUnavailableList = null;
            IList facetAvailableList = null;
            IList facetUnavailableList = null;

            // iterate all attributes of an element, and get values of schema versioning attributes.
            for (int attrIdx = 0; attrIdx < attributes.Length; ++attrIdx) {
                if (SchemaSymbols.URI_SCHEMAVERSION.Equals(attributes.GetURI(attrIdx), StringComparison.Ordinal)) {
                    string attrLocalName = attributes.GetLocalName(attrIdx);
                    string attrValue = attributes.GetValue(attrIdx);
                    if (SchemaSymbols.ATT_MINVERSION.Equals(attrLocalName, StringComparison.Ordinal)) {
                        try {
                            minVer = new BigDecimal(attrValue);
                        }
                        catch (FormatException) {
                            fErrorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN, "s4s-att-invalid-value",
                                                       new object[] {element.localpart, attrLocalName, attrValue}, XMLErrorReporter.SEVERITY_ERROR);
                        }
                    }
                    else if (SchemaSymbols.ATT_MAXVERSION.Equals(attrLocalName, StringComparison.Ordinal)) {
                        try {
                            maxVer = new BigDecimal(attrValue);
                        }
                        catch (FormatException) {
                            fErrorReporter.ReportError(XSMessageFormatter.SCHEMA_DOMAIN, "s4s-att-invalid-value",
                                                       new object[] {element.localpart, attrLocalName, attrValue}, XMLErrorReporter.SEVERITY_ERROR);
                        }
                    }
                    else if (SchemaSymbols.ATT_TYPEAVAILABLE.Equals(attrLocalName, StringComparison.Ordinal)) {
                        typeAvailableList = TokenizeQNameListString(attrValue);
                    }
                    else if (SchemaSymbols.ATT_TYPEUNAVAILABLE.Equals(attrLocalName, StringComparison.Ordinal)) {
                        typeUnavailableList = TokenizeQNameListString(attrValue);
                    }
                    else if (SchemaSymbols.ATT_FACETAVAILABLE.Equals(attrLocalName, StringComparison.Ordinal)) {
                        facetAvailableList = TokenizeQNameListString(attrValue);
                    }
                    else if (SchemaSymbols.ATT_FACETUNAVAILABLE.Equals(attrLocalName, StringComparison.Ordinal)) {
                        facetUnavailableList = TokenizeQNameListString(attrValue);
                    }
                    else {
                        // report a warning
                        fErrorReporter.ReportError(fLocator, XSMessageFormatter.SCHEMA_DOMAIN, "src-cip.1", new object[]{attrLocalName}, XMLErrorReporter.SEVERITY_WARNING);
                    }
                }
            }

            // perform checks for attributes vc:minVersion, vc:maxVersion, vc:typeAvailable, vc:typeUnavailable, vc:facetAvailable & vc:facetUnavailable
            bool minMaxSchemaVerAllowsIgnore = (minVer == null && maxVer == null) ? false : IsSchemaLangVersionAllowsExclude(minVer, maxVer);
            bool typeAvlAllowsIgnore = (typeAvailableList == null) ? false : IsTypeAndFacetAvailableAllowsExclude(
                                                                                     typeAvailableList, Constants.IS_TYPE,
                                                                                     Constants.TYPE_AND_FACET_AVAILABILITY);
            bool typeUnavlAllowsIgnore = (typeUnavailableList == null) ? false : IsTypeAndFacetAvailableAllowsExclude(
                                                                                     typeUnavailableList, Constants.IS_TYPE,
                                                                                     Constants.TYPE_AND_FACET_UNAVAILABILITY);
            bool facetAvlAllowsIgnore = (facetAvailableList == null) ? false : IsTypeAndFacetAvailableAllowsExclude(
                                                                                     facetAvailableList,Constants.IS_FACET,
                                                                                     Constants.TYPE_AND_FACET_AVAILABILITY);
            bool facetUnavlAllowsIgnore = (facetUnavailableList == null) ? false : IsTypeAndFacetAvailableAllowsExclude(
                                                                                     facetUnavailableList, Constants.IS_FACET,
                                                                                     Constants.TYPE_AND_FACET_UNAVAILABILITY);

            if (minMaxSchemaVerAllowsIgnore || typeAvlAllowsIgnore || typeUnavlAllowsIgnore || facetAvlAllowsIgnore || facetUnavlAllowsIgnore) {
                isIgnoreSchemaComponent =  true;
            }
            else {
                isIgnoreSchemaComponent = false;
            }

            return isIgnoreSchemaComponent;
        }

        // checkVersionControlAttributes
        
        
        /*
        * Method to determine whether a schema component and it's descendant instructions should be excluded
        * from schema processing, depending on the values of vc:minVersion & vc:maxVersion attributes from
        * schema versioning namespace.
        */
        private bool IsSchemaLangVersionAllowsExclude(BigDecimal minVer, BigDecimal maxVer)
        {

            bool minMaxSchemaVerAllowsIgnore = false;

            // The condition "vc:minVersion <= V < vc:maxVersion" needs to be true for a schema component to be
            // included in a validation episode. Here value of "V" is an instance variable fSupportedVersion.

            if (minVer != null && maxVer != null) {
               // if both vc:minVersion & vc:maxVersion attributes are present on a schema component.
               if (!(minVer.CompareTo(fSupportedVersion.BigDecimal) <= 0 &&
                     maxVer.CompareTo(fSupportedVersion.BigDecimal) == 1)) {
                   fIgnoreDepth++;
                   minMaxSchemaVerAllowsIgnore = true;
               }
            }
            else if (minVer != null && maxVer == null) {
              // only vc:minVersion attribute is present
              if (!(minVer.CompareTo(fSupportedVersion.BigDecimal) <= 0)) {
                  fIgnoreDepth++;
                  minMaxSchemaVerAllowsIgnore = true;
              }
            }
            else if (minVer == null && maxVer != null) {
              // only vc:maxVersion attribute is present
              if (!(maxVer.CompareTo(fSupportedVersion.BigDecimal) == 1)) {
                  fIgnoreDepth++;
                  minMaxSchemaVerAllowsIgnore = true;
              }
            }

            return minMaxSchemaVerAllowsIgnore;
        }

        // isSchemaLangVersionAllowsExclude
        
        
        /*
        * Method to determine whether a schema component and it's descendant instructions should be excluded from schema processing,
        * depending on values of vc:typeAvailable, vc:typeUnavailable, vc:facetAvailable and vc:facetUnavailable attributes from
        * schema versioning namespace.
        */
        private bool IsTypeAndFacetAvailableAllowsExclude(IList typeOrFacetList, short typeOrFacet, short availaibilityUnavlCheck)
        {

            // either of the following boolean values would be returned from this method, depending on whether availability or
            // unavailability check is asked for.
            bool typeOrFacetAvlAllowsIgnore = false;
            bool typeOrFacetUnavlAllowsIgnore = true;

            // iterate all the items of type/facet list
            for (Iterator iter = typeOrFacetList.ToIterator(); iter.HasNext(); ) {
                string typeOrFacetRawValue = (string) iter.Next();
                string typeOrFacetLocalName = null;
                string typeOrFacetUri = null;
                if (typeOrFacetRawValue.IndexOf(':') != -1) {
                    typeOrFacetLocalName = typeOrFacetRawValue.Substring(typeOrFacetRawValue.IndexOf(':') + 1);
                    string typeOrFacetPrefix = typeOrFacetRawValue.Substring(0, typeOrFacetRawValue.IndexOf(':'));
                    typeOrFacetUri = fNamespaceContext.GetURI(typeOrFacetPrefix.Intern());
                }
                else {
                    typeOrFacetLocalName = typeOrFacetRawValue;
                }

                if (typeOrFacet == Constants.IS_TYPE) {
                    // check for availability of schema types
                    if (availaibilityUnavlCheck == Constants.TYPE_AND_FACET_AVAILABILITY && !schemaCondlInclHelper.IsTypeSupported(typeOrFacetLocalName, typeOrFacetUri)) {
                        typeOrFacetAvlAllowsIgnore = true;
                        break;
                    }
                    else if (availaibilityUnavlCheck == Constants.TYPE_AND_FACET_UNAVAILABILITY && !schemaCondlInclHelper.IsTypeSupported(typeOrFacetLocalName, typeOrFacetUri)) {
                        typeOrFacetUnavlAllowsIgnore = false;
                        break;
                    }
                }
                else if (typeOrFacet == Constants.IS_FACET) {
                    // check for availability of schema facets
                    if (availaibilityUnavlCheck == Constants.TYPE_AND_FACET_AVAILABILITY && !schemaCondlInclHelper.IsFacetSupported(typeOrFacetLocalName, typeOrFacetUri)) {
                        typeOrFacetAvlAllowsIgnore = true;
                        break;
                    }
                    else if (availaibilityUnavlCheck == Constants.TYPE_AND_FACET_UNAVAILABILITY && !schemaCondlInclHelper.IsFacetSupported(typeOrFacetLocalName, typeOrFacetUri)) {
                        typeOrFacetUnavlAllowsIgnore = false;
                        break;
                    }
                }

            }

            if (availaibilityUnavlCheck == Constants.TYPE_AND_FACET_AVAILABILITY) {
                if (typeOrFacetAvlAllowsIgnore) {
                    fIgnoreDepth++;
                }
                return typeOrFacetAvlAllowsIgnore;
            }
            else {
                if (typeOrFacetUnavlAllowsIgnore) {
                    fIgnoreDepth++;
                }
                return typeOrFacetUnavlAllowsIgnore;
            }
        }

        // isTypeAndFacetAvailableAllowsExclude
        
        
        /*
        * Method to tokenize a QName list specified as a string value (with XML white spaces as the delimiter) and return a List
        * containing the string tokens.
        */
        private IList TokenizeQNameListString(string strValue)
        {

            StringTokenizer st = new StringTokenizer(strValue, " \n\t\r");
            IList stringTokens = new ArrayList(st.CountTokens());

            while (st.HasMoreTokens()) {
                string QNameStr = st.NextToken();
                XS11TypeHelper.ValidateQNameValue(QNameStr, fNamespaceContext, fErrorReporter);
                stringTokens.Add(QNameStr);
            }

            return stringTokens;
        }

        // tokenizeQNameListString
        /// <summary>A simple boolean based stack.</summary>
        private sealed class BooleanStack
        {
            //
            // Data
            //
            /// <summary>Stack depth.</summary>
            private int fDepth;

            /// <summary>Stack data.</summary>
            private bool[] fData;

            //
            // Constructor
            //
            public BooleanStack()
            {
            }

            //
            // Public methods
            //
            /// <summary>Returns the size of the stack.</summary>
            public int Size()
            {
                return fDepth;
            }

            /// <summary>Pushes a value onto the stack.</summary>
            public void Push(bool value)
            {
                EnsureCapacity(fDepth + 1);
                fData[fDepth++] = value;
            }

            /// <summary>Pops a value off of the stack.</summary>
            public bool Pop()
            {
                return fData[--fDepth];
            }

            /// <summary>Clears the stack.</summary>
            public void Clear()
            {
                fDepth = 0;
            }

            //
            // Private methods
            //
            /// <summary>Ensures capacity.</summary>
            private void EnsureCapacity(int size)
            {
                if (fData == null) {
                    fData = new bool[32];
                }
                else if (fData.Length <= size) {
                    bool[] newdata = new bool[fData.Length * 2];
                    Array.Copy(fData, 0, newdata, 0, fData.Length);
                    fData = newdata;
                }
            }
        }
    }
}
