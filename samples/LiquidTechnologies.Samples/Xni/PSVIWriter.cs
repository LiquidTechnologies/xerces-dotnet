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
// (xni/PSVIWriter.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Samples.Xni
{
    /// <summary>
    /// This class is a intersepts XNI events and serialized
    /// XML infoset and Post Schema Validation Infoset.
    /// </summary>
    public class PSVIWriter : XMLComponent, XMLDocumentFilter
    {
        public static readonly string XERCES_PSVI_NS = "http://apache.org/xml/2001/PSVInfosetExtension";

        /// <summary>Feature id: augment Post-Schema-Validation-Infoset</summary>
        protected internal static readonly string PSVINFOSET = Constants.XERCES_FEATURE_PREFIX + Constants.SCHEMA_AUGMENT_PSVI;

        /// <summary>Feature id: include ignorable whitespace.</summary>
        protected internal static readonly string INCLUDE_IGNORABLE_WHITESPACE = "http://apache.org/xml/features/dom/include-ignorable-whitespace";

        /// <summary>Include ignorable whitespace.</summary>
        protected internal bool fIncludeIgnorableWhitespace;

        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = { INCLUDE_IGNORABLE_WHITESPACE, PSVINFOSET, };

        /// <summary>Feature defaults.</summary>
        private static readonly bool?[] FEATURE_DEFAULTS = { null, null, };

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
    };

        /// <summary>Property defaults.</summary>
        private static readonly object[] PROPERTY_DEFAULTS = {
    };

        /// <summary>PSVInfoset</summary>
        protected internal bool fPSVInfoset;

        /// <summary>Document handler.</summary>
        protected internal XMLDocumentHandler fDocumentHandler;

        /// <summary>Document source</summary>
        protected internal XMLDocumentSource fDocumentSource;

        /// <summary>The namespace context for the received event stream</summary>
        protected internal NamespaceContext fNamespaceContext;

        /// <summary>The namespace context for the new event stream</summary>
        protected internal NamespaceContext fPSVINamespaceContext;

        /// <summary>Document Location</summary>
        protected internal XMLLocator fDocumentLocation;

        /// <summary>Attributes and Element Info  is  cached in stack</summary>
        private JavaStack _elementState = new JavaStack();

        /// <summary>The number used for anonymous types</summary>
        protected internal int fAnonNum;

        /// <summary>The number that stores the indent level</summary>
        protected internal int fIndent;

        /// <summary>The map used to store IDs for types and elements</summary>
        protected internal IDictionary fIDMap;

        /// <summary>A list of ids for defined XSObjects</summary>
        protected internal IList fDefined;

        private char[] fIndentChars = { '\t', '\t', '\t', '\t', '\t', '\t', '\t', '\t' };

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private XMLString newLine;

        public PSVIWriter()
        {
            newLine = new XMLString(new char[] { '\n' }, 0, 1);
            /*
            System.out.println(
                "Generating Schema Information Set Contribution (PSVI) \n"
                    + "which follow as a consequence of validation and/or assessment.");

            System.out.println("NOTE: Requires use of -s and -v");
            System.out.println("Output: generated in " + PSVI_OUTPUT);
            */
        }

        // <init>()
        public virtual void Reset(XMLComponentManager componentManager)
        {

            try {
                fPSVInfoset = componentManager.GetFeature(PSVINFOSET);
            }
            catch (XMLConfigurationException) {
                fPSVInfoset = false;
            }
            fIncludeIgnorableWhitespace =
                componentManager.GetFeature(INCLUDE_IGNORABLE_WHITESPACE);

            fAnonNum = 1000;
            fIDMap = new Hashtable();
            fDefined = new ArrayList();
            fIndent = 0;
            fPSVINamespaceContext = new NamespaceSupport();
        }

        // reset(XMLComponentManager)
        /// <summary>
        /// Returns a list of feature identifiers that are recognized by
        /// this component. This method may return null if no features
        /// are recognized by this component.
        /// </summary>
        public virtual string[] RecognizedFeatures
        {
            get
            {
                return RECOGNIZED_FEATURES;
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
                return RECOGNIZED_PROPERTIES;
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
        /// <summary>
        /// This method notifies the start of an entity. General entities are just
        /// specified by their name.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">the name of the entity</param>
        /// <param name="encoding">
        /// the auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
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
        }

        // textDecl(String,String)
        /// <summary>The start of the document.</summary>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {
            fNamespaceContext = namespaceContext;
            fDocumentLocation = locator;

            fPSVINamespaceContext.DeclarePrefix(
                "xsi",
                "http://www.w3.org/2001/XMLSchema-instance");
            fPSVINamespaceContext.DeclarePrefix("psv", XERCES_PSVI_NS);
            fPSVINamespaceContext.DeclarePrefix(
                "",
                "http://www.w3.org/2001/05/XMLInfoset");

            if (fDocumentHandler == null)
                return;

            fDocumentHandler.StartDocument(
                locator,
                "UTF-8",
                fPSVINamespaceContext,
                null);

            IList attributes = new ArrayList();
            attributes.Add("xmlns:xsi");
            attributes.Add("http://www.w3.org/2001/XMLSchema-instance");
            attributes.Add(XMLSymbols.fCDATASymbol);
            attributes.Add("xmlns:psv");
            attributes.Add(XERCES_PSVI_NS);
            attributes.Add(XMLSymbols.fCDATASymbol);
            attributes.Add("xmlns");
            attributes.Add("http://www.w3.org/2001/05/XMLInfoset");
            attributes.Add(XMLSymbols.fCDATASymbol);
            SendIndentedElement("document", attributes);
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
            if (fDocumentHandler == null)
                return;

            SendElementEvent("characterEncodingScheme", encoding);
            SendElementEvent("standalone", standalone);
            SendElementEvent("version", version);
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
            if (fDocumentHandler == null)
                return;

            CheckForChildren();
            SendIndentedElement("docTypeDeclaration");
            if (publicId != null)
                SendElementEvent("publicIdentifier", publicId);
            if (systemId != null)
                SendElementEvent("systemIdentifier", systemId);
            SendUnIndentedElement("docTypeDeclaration");
        }

        // doctypeDecl(String,String,String)
        /// <summary>A comment.</summary>
        /// <param name="text">The text in the comment.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by application to signal an error.</exception>
        public virtual void Comment(XMLString text, Augmentations augs)
        {
            if (fDocumentHandler == null)
                return;

            CheckForChildren();
            SendIndentedElement("comment");
            SendElementEvent("content", text);
            SendUnIndentedElement("comment");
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
            if (fDocumentHandler == null)
                return;

            CheckForChildren();
            SendIndentedElement("processingInstruction");
            SendElementEvent("target", target);
            SendElementEvent("content", data);
            SendUnIndentedElement("processingInstruction");
        }

        // processingInstruction(String,XMLString)
        /// <summary>
        /// Binds the namespaces. This method will handle calling the
        /// document handler to start the prefix mappings.
        ///
        /// <strong>Note:</strong> This method makes use of the
        /// fAttributeQName variable. Any contents of the variable will
        /// be destroyed. Caller should copy the values out of this
        /// temporary variable before calling this method.
        /// </summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            if (fDocumentHandler == null)
                return;

            CheckForChildren();

            _elementState.Push(new ElementState(true));

            SendIndentedElement("element");
            SendElementEvent("namespaceName", element.uri);
            SendElementEvent("localName", element.localpart);
            SendElementEvent("prefix", element.prefix);
            ProcessAttributes(attributes);
            ProcessInScopeNamespaces();
            SendElementEvent("baseURI", fDocumentLocation.BaseSystemId);
            if (fPSVInfoset) {
                ProcessPSVIStartElement(augs);
            }
        }

        // startElement(QName,XMLAttributes)
        /// <summary>An empty element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            if (fDocumentHandler == null)
                return;

            CheckForChildren();
            SendIndentedElement("element");
            SendElementEvent("namespaceName", element.uri);
            SendElementEvent("localName", element.localpart);
            SendElementEvent("prefix", element.prefix);
            ProcessAttributes(attributes);
            ProcessInScopeNamespaces();
            SendElementEvent("baseURI", fDocumentLocation.BaseSystemId);
            if (fPSVInfoset) {
                ProcessPSVIStartElement(augs);
            }
            SendEmptyElementEvent("children");
            if (fPSVInfoset) {
                ProcessPSVIEndElement(augs);
            }
            SendUnIndentedElement("element");
        }

        // emptyElement(QName,XMLAttributes)
        /// <summary>Character content.</summary>
        /// <param name="text">The content.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void Characters(XMLString text, Augmentations augs)
        {
            if (fDocumentHandler == null)
                return;

            CheckForChildren();
            SendIndentedElement("character");
            SendElementEvent("textContent", text);
            // detecting whitespace is not relevant here
            // this is only useful if characters are output individually
            SendUnIndentedElement("character");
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
            if (fDocumentHandler == null)
                return;

            if (fIncludeIgnorableWhitespace) {
                this.Characters(text, augs);
            }
        }

        // ignorableWhitespace(XMLString)
        /// <summary>The end of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndElement(QName element, Augmentations augs)
        {
            if (fDocumentHandler == null)
                return;

            ElementState fElementState = (ElementState)_elementState.Peek();
            if (fElementState.isEmpty) {
                SendEmptyElementEvent("children");
            }
            else {
                SendUnIndentedElement("children");
            }
            _elementState.Pop();
            if (fPSVInfoset) {
                ProcessPSVIStartElement(augs);
                ProcessPSVIEndElement(augs);
            }
            SendUnIndentedElement("element");
        }

        // endElement(QName)
        /// <summary>The start of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartCDATA(Augmentations augs)
        {
        }

        // startCDATA()
        /// <summary>The end of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndCDATA(Augmentations augs)
        {
        }

        // endCDATA()
        /// <summary>The end of the document.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndDocument(Augmentations augs)
        {
            if (fDocumentHandler == null)
                return;

            SendUnIndentedElement("children");
            SendElementEvent("documentElement");
            // these aren't relevent for PSVI
            SendEmptyElementEvent("notations");
            SendEmptyElementEvent("unparsedEntities");

            SendElementEvent("baseURI", fDocumentLocation.BaseSystemId);

            // do we ALWAYS process all declarations?  I think so - PJM
            // this isn't relevant to PSVI
            SendElementEvent("allDeclarationsProcessed", "true");
            SendUnIndentedElement("document");
            fDocumentHandler.EndDocument(null);
        }

        // endDocument()
        /// <summary>
        /// This method notifies the end of an entity. General entities are just
        /// specified by their name.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndGeneralEntity(string name, Augmentations augs)
        {
        }

        // endEntity(String)
        /// <summary>
        /// Write an unordered set of attribute information items, one for each of
        /// the attributes (specified or defaulted from the DTD) of this element.
        /// Namespace declarations do not appear in this set. If the element has no
        /// attributes, this set has no members.
        /// </summary>
        private void ProcessAttributes(XMLAttributes attributes)
        {
            bool namespaceAttribute = false;
            bool attrElement = false;

             int attrCount = attributes == null ? 0 : attributes.Length;

            if (attrCount == 0) {
                SendEmptyElementEvent("attributes");
                SendEmptyElementEvent("namespaceAttributes");
                return;
            }

            for (int i = 0; i < attrCount; i++) {
                string localpart = attributes.GetLocalName(i);
                string prefix = attributes.GetPrefix(i);
                if (prefix.Equals(XMLSymbols.PREFIX_XMLNS, StringComparison.Ordinal)
                    || localpart.Equals(XMLSymbols.PREFIX_XMLNS, StringComparison.Ordinal)) {
                    namespaceAttribute = true;
                    continue;
                }
                if (!attrElement)
                    SendIndentedElement("attributes");

                SendIndentedElement("attribute");
                SendElementEvent("namespaceName", attributes.GetURI(i));
                SendElementEvent("localName", attributes.GetLocalName(i));
                SendElementEvent("prefix", attributes.GetPrefix(i));
                SendElementEvent("normalizedValue", attributes.GetValue(i));
                SendElementEvent(
                    "specified",
                    JavaString.ValueOf(attributes.IsSpecified(i)));
                SendElementEvent("attributeType", attributes.GetType(i));

                // this property isn't relevent to PSVI
                SendElementEvent("references");

                if (fPSVInfoset) {
                    ProcessPSVIAttribute(attributes.GetAugmentations(i));
                }
                SendUnIndentedElement("attribute");
                attrElement = true;
            }
            if (attrElement) {
                SendUnIndentedElement("attributes");
            }
            else {
                SendEmptyElementEvent("attributes");
            }

            if (namespaceAttribute) {
                ProcessNamespaceAttributes(attributes);
            }
            else {
                SendEmptyElementEvent("namespaceAttributes");
            }
        }

        //printAttributes
        /// <summary>
        /// Write an unordered set of attribute information items, one for each of
        /// the namespace declarations (specified or defaulted from the DTD) of this
        /// element. A declaration of the form xmlns="", which undeclares the default
        /// namespace, counts as a namespace declaration. By definition, all
        /// namespace attributes (including those named xmlns, whose [prefix]
        /// property has no value) have a namespace URI of
        /// http://www.w3.org/2000/xmlns/. If the element has no namespace
        /// declarations, this set has no members
        /// </summary>
        private void ProcessNamespaceAttributes(XMLAttributes attributes)
        {

            // we don't need to check for null, since that was checked for in processAttributes()
            int attrCount = attributes.Length;

            SendIndentedElement("namespaceAttributes");
            for (int i = 0; i < attrCount; i++) {
                string localpart = attributes.GetLocalName(i);
                string prefix = attributes.GetPrefix(i);
                if (!(prefix.Equals(XMLSymbols.PREFIX_XMLNS, StringComparison.Ordinal)
                    || localpart.Equals(XMLSymbols.PREFIX_XMLNS, StringComparison.Ordinal)))
                    continue;
                SendIndentedElement("attribute");
                SendElementEvent("namespaceName", NamespaceContextConstants.XMLNS_URI);
                SendElementEvent("localName", localpart);
                SendElementEvent("prefix", prefix);
                SendElementEvent("normalizedValue", attributes.GetValue(i));
                SendElementEvent(
                    "specified",
                    JavaString.ValueOf(attributes.IsSpecified(i)));
                SendElementEvent("attributeType", attributes.GetType(i));
                // this property isn't relevent to PSVI
                SendElementEvent("references");
                if (fPSVInfoset) {
                    ProcessPSVIAttribute(attributes.GetAugmentations(i));
                }
                SendUnIndentedElement("attribute");
            }
            SendUnIndentedElement("namespaceAttributes");
        }

        //printNamespacesAttributes()
        /// <summary>
        /// Write an unordered set of namespace information items, one for each of the
        /// namespaces in effect for this element. This set always contains an item
        /// with the prefix xml which is implicitly bound to the namespace name
        /// http://www.w3.org/XML/1998/namespace. It does not contain an item with the
        /// prefix xmlns (used for declaring namespaces), since an application can
        /// never encounter an element or attribute with that prefix. The set will
        /// include namespace items corresponding to all of the members of
        /// [namespace attributes], except for any representing a declaration of the
        /// form xmlns="", which does not declare a namespace but rather undeclares
        /// the default namespace
        /// </summary>
        private void ProcessInScopeNamespaces()
        {
            SendIndentedElement("inScopeNamespaces");
            SendIndentedElement("namespace");
            // print 'xml' binding
            SendElementEvent("prefix", "xml");
            SendElementEvent("namespaceName", NamespaceContextConstants.XML_URI);
            SendUnIndentedElement("namespace");
            Enumeration prefixes = fNamespaceContext.AllPrefixes;
            while (prefixes.HasMoreElements()) {
                SendIndentedElement("namespace");

                string prefix = (string)prefixes.NextElement();
                string uri = fNamespaceContext.GetURI(prefix);
                SendElementEvent("prefix", prefix);
                SendElementEvent("namespaceName", uri);
                SendUnIndentedElement("namespace");

            }
            SendUnIndentedElement("inScopeNamespaces");
        }

        //printinScopeNamespaces()
        
        /* The following information will be available at the startElement call:
        * name, namespace, type, notation, validation context
        *
        * The following information will be available at the endElement call:
        * nil, specified, normalized value, member type, validity, error codes,
        * default
        */
        private void ProcessPSVIStartElement(Augmentations augs)
        {
            if (augs == null)
                return;
            ElementPSVI elemPSVI =
                (ElementPSVI)augs.GetItem(Constants.ELEMENT_PSVI);
            if (elemPSVI != null) {
                // Should we store the values till end element call? -- AY
                // I don't think so -- PJM
            }
        }

        /* The following information will be available at the startElement call:
        * name, namespace, type, notation, validation context
        *
        * The following information will be available at the endElement call:
        * nil, specified, normalized value, member type, validity, error codes,
        * default
        */
        private void ProcessPSVIEndElement(Augmentations augs)
        {
            if (augs == null)
                return;
            ElementPSVI elemPSVI =
                (ElementPSVI)augs.GetItem(Constants.ELEMENT_PSVI);
            if (elemPSVI != null) {

                ProcessPSVISchemaInformation(elemPSVI);
                SendElementEvent(
                    "psv:validationAttempted",
                    this.TranslateValidationAttempted(
                        elemPSVI.ValidationAttempted));
                // Would rather getValidationContext() return element info item.
                // This is non the same as XSV.
                SendElementEvent(
                    "psv:validationContext",
                    elemPSVI.ValidationContext);

                SendElementEvent(
                    "psv:validity",
                    this.TranslateValidity(elemPSVI.Validity));

                ProcessPSVISchemaErrorCode(elemPSVI.ErrorCodes);
                SendElementEvent(
                    "psv:schemaNormalizedValue",
                    GetSchemaNormalizedValue(elemPSVI));
                SendElementEvent(
                    "psv:schemaSpecified",
                    elemPSVI.IsSchemaSpecified ? "schema" : "infoset");
                SendElementEvent("psv:schemaDefault", elemPSVI.SchemaDefault);

                ProcessPSVITypeDefinitionRef(
                    "psv:typeDefinition",
                    elemPSVI.TypeDefinition);
                ProcessPSVITypeDefinitionRef(
                    "psv:memberTypeDefinition",
                    elemPSVI.MemberTypeDefinition);
                // A value for nil is not necessary, since we output declaration, instead.
                // See http://www.w3.org/TR/xmlschema-1/#section-Element-Declaration-Information-Set-Contributions.
                SendElementEvent("psv:nil");

                SendIndentedElement("psv:declaration");
                ProcessPSVIElementRef(
                    "psv:elementDeclaration",
                    elemPSVI.ElementDeclaration);
                SendUnIndentedElement("psv:declaration");
                ProcessPSVIElementRef("psv:notation", elemPSVI.Notation);
                // idref table does not have to be exposed, and is not exposed
                SendElementEvent("psv:idIdrefTable");
                // identity constraint table does not have to be exposed, and is not exposed
                SendElementEvent("psv:identityConstraintTable");
            }
        }

        private void ProcessPSVIAttribute(Augmentations augs)
        {
            if (augs == null)
                return;
            AttributePSVI attrPSVI =
                (AttributePSVI)augs.GetItem(Constants.ATTRIBUTE_PSVI);
            if (attrPSVI != null) {
                SendElementEvent(
                    "psv:validationAttempted",
                    this.TranslateValidationAttempted(
                        attrPSVI.ValidationAttempted));
                // Would rather getValidationContext() return element info item.
                // This is not the same as XSV.
                SendElementEvent(
                    "psv:validationContext",
                    attrPSVI.ValidationContext);

                SendElementEvent(
                    "psv:validity",
                    this.TranslateValidity(attrPSVI.Validity));

                ProcessPSVISchemaErrorCode(attrPSVI.ErrorCodes);
                SendElementEvent(
                    "psv:schemaNormalizedValue",
                    GetSchemaNormalizedValue(attrPSVI));
                SendElementEvent(
                    "psv:schemaSpecified",
                    attrPSVI.IsSchemaSpecified ? "schema" : "infoset");
                SendElementEvent("psv:schemaDefault", attrPSVI.SchemaDefault);

                ProcessPSVITypeDefinitionRef(
                    "psv:typeDefinition",
                    attrPSVI.TypeDefinition);
                ProcessPSVITypeDefinitionRef(
                    "psv:memberTypeDefinition",
                    attrPSVI.MemberTypeDefinition);

                if (attrPSVI.AttributeDeclaration == null) {
                    SendElementEvent("psv:declaration");
                }
                else {
                    SendIndentedElement("psv:declaration");
                    ProcessPSVIAttributeDeclarationRef(
                        attrPSVI.AttributeDeclaration);
                    SendUnIndentedElement("psv:declaration");
                }
            }
        }

        private void ProcessPSVISchemaErrorCode(StringList errorCodes)
        {
            StringBuilder errorBuffer = new StringBuilder();
            if (errorCodes != null && errorCodes.Length > 0) {
                for (int i = 0; i < errorCodes.Length - 1; i++) {
                    errorBuffer.Append(errorCodes.Item(i));
                    errorBuffer.Append(" ");
                }
                errorBuffer.Append(errorCodes.Item(errorCodes.Length - 1));
            }
            SendElementEvent("psv:schemaErrorCode", errorBuffer.ToString());
        }

        private void ProcessPSVISchemaInformation(ElementPSVI elemPSVI)
        {
            if (elemPSVI == null)
                return;
            XSModel schemaInfo = elemPSVI.SchemaInformation;
            XSNamespaceItemList schemaNamespaces =
                schemaInfo == null ? null : schemaInfo.NamespaceItems;
            if (schemaNamespaces == null || schemaNamespaces.Length == 0) {
                SendElementEvent("psv:schemaInformation");
            }
            else {
                SendIndentedElement("psv:schemaInformation");
                for (int i = 0; i < schemaNamespaces.Length; i++) {
                    ProcessPSVINamespaceItem(schemaNamespaces.Item(i));
                }
                SendUnIndentedElement("psv:schemaInformation");
            }
        }

        private void ProcessPSVINamespaceItem(XSNamespaceItem item)
        {
            if (item == null)
                return;

            string @namespace = item.SchemaNamespace;
            if (@namespace != null && @namespace.Equals(Constants.NS_XMLSCHEMA, StringComparison.Ordinal)) {
                // we don't want to output information for schema for schemas
                return;
            }

            SendIndentedElement("psv:namespaceSchemaInformation");
            SendElementEvent("psv:schemaNamespace", @namespace);

            // print out schema components
            ProcessPSVISchemaComponents(item);

            // print out schema document information
            ProcessPSVISchemaDocuments(item);

            // print out schema annotations
            ProcessPSVISchemaAnnotations(item.Annotations);
            SendUnIndentedElement("psv:namespaceSchemaInformation");
        }

        private void ProcessPSVISchemaDocuments(XSNamespaceItem item)
        {
            StringList locations =
                item == null ? null : item.DocumentLocations;
            if (locations == null || locations.Length == 0) {
                SendEmptyElementEvent("psv:schemaDocuments");
                return;
            }
            SendIndentedElement("psv:schemaDocuments");
            for (int i = 0; i < locations.Length; i++) {
                SendIndentedElement("psv:schemaDocument");
                SendElementEvent("psv:documentLocation", locations.Item(i));
                // It's supposed to point to a <document> element, and we're not really
                // dealing with those (except for the one at the root)
                SendElementEvent("psv:document");
                SendUnIndentedElement("psv:schemaDocument");
            }
            SendUnIndentedElement("psv:schemaDocuments");
        }

        private void ProcessPSVISchemaComponents(XSNamespaceItem item)
        {
            if (item == null) {
                SendEmptyElementEvent("psv:schemaComponents");
                return;
            }

            // it we happen to not get any components, this will output a start tag
            // and a close tag, instead of an empty element tag.  This isn't a big
            // deal, though
            SendIndentedElement("psv:schemaComponents");

            // typeDefinitions
            XSNamedMap components = item.GetComponents(XSConstants.TYPE_DEFINITION);
            for (int i = 0; i < components.Length; i++) {
                ProcessPSVITypeDefinition((XSTypeDefinition)components.Item(i));
            }
            // elementDeclarations
            components = item.GetComponents(XSConstants.ELEMENT_DECLARATION);
            for (int i = 0; i < components.Length; i++) {
                ProcessPSVIElementDeclaration(
                    (XSElementDeclaration)components.Item(i));
            }
            // attributeDeclarations
            components = item.GetComponents(XSConstants.ATTRIBUTE_DECLARATION);
            for (int i = 0; i < components.Length; i++) {
                ProcessPSVIAttributeDeclaration(
                    (XSAttributeDeclaration)components.Item(i));
            }
            // modelGroupDefinitions
            components = item.GetComponents(XSConstants.MODEL_GROUP_DEFINITION);
            for (int i = 0; i < components.Length; i++) {
                ProcessPSVIModelGroupDefinition(
                    (XSModelGroupDefinition)components.Item(i));
            }
            // attributeGroupDefinitions
            components = item.GetComponents(XSConstants.ATTRIBUTE_GROUP);
            for (int i = 0; i < components.Length; i++) {
                ProcessPSVIAttributeGroupDefinition(
                    (XSAttributeGroupDefinition)components.Item(i));
            }
            // notationDeclarations
            components = item.GetComponents(XSConstants.NOTATION_DECLARATION);
            for (int i = 0; i < components.Length; i++) {
                ProcessPSVINotationDeclaration(
                    (XSNotationDeclaration)components.Item(i));
            }
            SendUnIndentedElement("psv:schemaComponents");
        }

        private void ProcessPSVITypeDefinition(XSTypeDefinition type)
        {
            if (type == null)
                return;
            if (type.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                ProcessPSVIComplexTypeDefinition((XSComplexTypeDefinition)type);
            }
            else if (type.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                ProcessPSVISimpleTypeDefinition((XSSimpleTypeDefinition)type);
            }
            else {
                throw new ArgumentException(
                    "Unknown type definition value: " + type.Type);
            }
        }

        private void ProcessPSVIComplexTypeDefinition(XSComplexTypeDefinition type)
        {
            if (type == null)
                return;
            SendIndentedElementWithID("psv:complexTypeDefinition", type);
            SendElementEvent("psv:name", type.Name);
            SendElementEvent("psv:targetNamespace", type.Namespace);
            ProcessPSVITypeDefinitionOrRef(
                "psv:baseTypeDefinition",
                type.BaseType);
            SendElementEvent(
                "psv:derivationMethod",
                this.TranslateDerivation(type.DerivationMethod));
            SendElementEvent("psv:final", this.TranslateBlockOrFinal(type.Final));
            SendElementEvent("psv:abstract", JavaString.ValueOf(type.Abstract));
            ProcessPSVIAttributeUses(type.AttributeUses);
            ProcessPSVIAttributeWildcard(type.AttributeWildcard);
            SendIndentedElement("psv:contentType");
            SendElementEvent(
                "psv:variety",
                this.TranslateContentType(type.ContentType));
            XSSimpleTypeDefinition simpleType = type.SimpleType;
            if(simpleType == null || (!simpleType.Anonymous || fDefined.Contains(this.GetID(simpleType)))) {
                ProcessPSVIElementRef("psv:simpleTypeDefinition", simpleType);
            }
            else {
                ProcessPSVISimpleTypeDefinition(simpleType);
            }
            ProcessPSVIParticle(type.Particle);
            SendUnIndentedElement("psv:contentType");
            SendElementEvent(
                "psv:prohibitedSubstitutions",
                this.TranslateBlockOrFinal(type.ProhibitedSubstitutions));
            ProcessPSVIAnnotations(type.Annotations);
            SendUnIndentedElement("psv:complexTypeDefinition");
        }

        private void ProcessPSVISimpleTypeDefinition(XSSimpleTypeDefinition type)
        {
            if (type == null) {
                SendElementEvent("psv:simpleTypeDefinition");
                return;
            }

            SendIndentedElementWithID("psv:simpleTypeDefinition", type);
            SendElementEvent("psv:name", type.Name);
            SendElementEvent("psv:targetNamespace", type.Namespace);
            ProcessPSVITypeDefinitionOrRef(
                "psv:baseTypeDefinition",
                type.BaseType);
            ProcessPSVITypeDefinitionOrRef(
                "psv:primitiveTypeDefinition",
                type.PrimitiveType);
            ProcessPSVIFacets(type);

            SendIndentedElement("psv:fundamentalFacets");
            SendIndentedElement("psv:ordered");
            SendElementEvent("psv:value", this.TranslateOrdered(type.Ordered));
            SendUnIndentedElement("psv:ordered");
            SendIndentedElement("psv:bounded");
            SendElementEvent("psv:value", JavaString.ValueOf(type.Bounded));
            SendUnIndentedElement("psv:bounded");
            SendIndentedElement("psv:cardinality");
            SendElementEvent("psv:value", JavaString.ValueOf(type.Finite));
            SendUnIndentedElement("psv:cardinality");
            SendIndentedElement("psv:numeric");
            SendElementEvent("psv:value", JavaString.ValueOf(type.Numeric));
            SendUnIndentedElement("psv:numeric");
            SendUnIndentedElement("psv:fundamentalFacets");

            SendElementEvent("psv:final", this.TranslateBlockOrFinal(type.Final));
            SendElementEvent(
                "psv:variety",
                this.TranslateVariety(type.Variety));
            ProcessPSVITypeDefinitionOrRef(
                "psv:itemTypeDefinition",
                type.ItemType);
            ProcessPSVIMemberTypeDefinitions(type.MemberTypes);
            ProcessPSVIAnnotations(type.Annotations);
            SendUnIndentedElement("psv:simpleTypeDefinition");
        }

        private void ProcessPSVIFacets(XSSimpleTypeDefinition type)
        {
            if (type == null)
                return;
            XSObjectList facets = type.Facets;
            XSObjectList multiValueFacets = type.MultiValueFacets;
            if ((facets == null || facets.Length == 0)
                && (multiValueFacets == null || multiValueFacets.Length == 0)) {
                SendElementEvent("psv:facets");
            }
            else {
                SendIndentedElement("psv:facets");
                if (facets != null) {
                    for (int i = 0; i < facets.Length; i++) {
                        XSFacet facet = (XSFacet)facets.Item(i);
                        string name = this.TranslateFacetKind(facet.FacetKind);
                        SendIndentedElement("psv:" + name);
                        SendElementEvent("psv:value", facet.LexicalFacetValue);
                        SendElementEvent(
                            "psv:fixed",
                            JavaString.ValueOf(facet.Fixed));
                        ProcessPSVIAnnotation(facet.Annotation);
                        SendUnIndentedElement("psv:" + name);
                    }
                }
                if (multiValueFacets != null) {
                    for (int i = 0; i < multiValueFacets.Length; i++) {
                        XSMultiValueFacet facet =
                            (XSMultiValueFacet)multiValueFacets.Item(i);
                        string name = this.TranslateFacetKind(facet.FacetKind);
                        SendIndentedElement("psv:" + name);
                        StringList values = facet.LexicalFacetValues;
                        for (int j = 0; j < values.Length; j++) {
                            SendElementEvent("psv:value", values.Item(j));
                        }
                        SendElementEvent("psv:fixed", "false");
                        ProcessPSVIAnnotations(facet.Annotations);
                        SendUnIndentedElement("psv:" + name);
                    }
                }
                SendUnIndentedElement("psv:facets");
            }
        }

        private void ProcessPSVIMemberTypeDefinitions(XSObjectList memTypes)
        {
            if (memTypes == null || memTypes.Length == 0) {
                SendElementEvent("psv:memberTypeDefinitions");
            }
            else {
                SendIndentedElement("psv:memberTypeDefinitions");
                for (int i = 0; i < memTypes.Length; i++) {
                    ProcessPSVITypeDefinitionOrRef(
                        "psv:memberTypeDefinition",
                        (XSTypeDefinition)memTypes.Item(i));
                }
                SendUnIndentedElement("psv:memberTypeDefinitions");
            }
        }

        /* It's possible that this method will send events for null annotations, i.e.
        * <psv:annotations>
        *     <psv:annotation xsi:nil="true"/>
        *     <psv:annotation>...</psv:annotation>
        * </psv:annotations>
        *
        * This is because of the way multi-value facet is implemented.  It represents
        * the annotation on each value of the facet, and if a value doesn't have one,
        * it's corresponding annotation is null.  Thus, it's possible for the first
        * annotation to be null, but the second one to be exist.
        *
        * An exception to this is if all of the annotations are null; then I output
        * <psv:annotations xsi:nil="true"/>
        */
        private void ProcessPSVIAnnotations(XSObjectList annotations)
        {
            bool empty = true;
            if (annotations != null && annotations.Length > 0) {
                for (int i = 0; i < annotations.Length; i++) {
                    if (annotations.Item(i) != null) {
                        empty = false;
                        break;
                    }
                }
            }

            if (empty) {
                SendElementEvent("psv:annotations");
            }
            else {
                SendIndentedElement("psv:annotations");
                for (int i = 0; i < annotations.Length; i++) {
                    ProcessPSVIAnnotation((XSAnnotation)annotations.Item(i));
                }
                SendUnIndentedElement("psv:annotations");
            }
        }

        private void ProcessPSVISchemaAnnotations(XSObjectList annotations)
        {
            if (annotations == null || annotations.Length == 0) {
                SendElementEvent("psv:schemaAnnotations");
            }
            else {
                SendIndentedElement("psv:schemaAnnotations");
                for (int i = 0; i < annotations.Length; i++) {
                    ProcessPSVIAnnotation((XSAnnotation)annotations.Item(i));
                }
                SendUnIndentedElement("psv:schemaAnnotations");
            }
        }

        private void ProcessPSVIAttributeUses(XSObjectList uses)
        {
            if (uses == null || uses.Length == 0) {
                SendElementEvent("psv:attributeUses");
            }
            else {
                SendIndentedElement("psv:attributeUses");
                for (int i = 0; i < uses.Length; i++) {
                    XSAttributeUse use = (XSAttributeUse)uses.Item(i);
                    SendIndentedElement("psv:attributeUse");
                    SendElementEvent("psv:required", JavaString.ValueOf(use.Required));
                    ProcessPSVIAttributeDeclarationOrRef(use.AttrDeclaration);
                    ProcessPSVIValueConstraint(use.ConstraintType, GetConstraintValue(use));
                    SendUnIndentedElement("psv:attributeUse");
                }
                SendUnIndentedElement("psv:attributeUses");
            }
        }

        private void ProcessPSVIAttributeWildcard(XSWildcard wildcard)
        {
            if (wildcard == null) {
                SendElementEvent("psv:attributeWildcard");
            }
            else {
                SendIndentedElement("psv:attributeWildcard");
                ProcessPSVIWildcard(wildcard);
                SendUnIndentedElement("psv:attributeWildcard");
            }
        }

        private void ProcessPSVIWildcard(XSWildcard wildcard)
        {
            if (wildcard == null)
                return;
            SendIndentedElement("psv:wildcard");
            SendIndentedElement("psv:namespaceConstraint");
            SendElementEvent(
                "psv:variety",
                this.TranslateConstraintType(wildcard.ConstraintType));

            StringBuilder constraintBuffer = new StringBuilder();
            StringList constraints = wildcard.NsConstraintList;
            if (constraints != null && constraints.Length > 0) {
                for (int i = 0; i < constraints.Length - 1; i++) {
                    constraintBuffer.Append(constraints.Item(i));
                    constraintBuffer.Append(" ");
                }
                constraintBuffer.Append(
                    constraints.Item(constraints.Length - 1));
            }
            SendElementEvent("psv:namespaces", constraintBuffer.ToString());

            SendUnIndentedElement("psv:namespaceConstraint");
            SendElementEvent(
                "psv:processContents",
                this.TranslateProcessContents(wildcard.ProcessContents));
            ProcessPSVIAnnotation(wildcard.Annotation);
            SendUnIndentedElement("psv:wildcard");
        }

        private void ProcessPSVIAnnotation(XSAnnotation ann)
        {
            if (ann == null) {
                SendElementEvent("psv:annotation");
            }
            else {
                SendIndentedElement("psv:annotation");
                // We can't get all the information from DOM, but I've outputed what
                // we can get -- PJM
                Node dom = new DocumentImpl();
                ann.WriteAnnotation(dom, XSAnnotationConstants.W3C_DOM_DOCUMENT);

                // this child will be the annotation element
                Element annot = DOMUtil.GetFirstChildElement(dom);

                ProcessDOMElement(
                    annot,
                    SchemaSymbols.ELT_APPINFO,
                    "psv:applicationInformation");
                ProcessDOMElement(
                    annot,
                    SchemaSymbols.ELT_DOCUMENTATION,
                    "psv:userInformation");
                ProcessDOMAttributes(annot);
                SendUnIndentedElement("psv:annotation");
            }
        }

        private void ProcessDOMElement(Node node, string elementName, string tagName)
        {
            if (node == null)
                return;
            bool foundElem = false;
            for (Element child = DOMUtil.GetFirstChildElement(node);
                child != null;
                child = DOMUtil.GetNextSiblingElement(child)) {
                if (DOMUtil.GetLocalName(child).Equals(elementName, StringComparison.Ordinal)) {
                    if (!foundElem) {
                        SendIndentedElement(tagName);
                        foundElem = true;
                    }
                    SendIndentedElement("element");
                    SendElementEvent(
                        "namespaceName",
                        DOMUtil.GetNamespaceURI(child));
                    SendElementEvent("localName", DOMUtil.GetLocalName(child));
                    SendElementEvent("prefix", child.Prefix);
                    SendIndentedElement("children");
                    SendIndentedElement("character");
                    SendElementEvent("textContent", DOMUtil.GetChildText(child));
                    SendUnIndentedElement("character");
                    SendUnIndentedElement("children");

                    //Create XMLAttributes from DOM
                    Attr[] atts = (Element) child == null ? null : DOMUtil.GetAttrs((Element) child);
                    XMLAttributes attrs = new XMLAttributesImpl();
                    for (int i=0; i<atts.Length; i++) {
                        Attr att = (Attr)atts[i];
                        attrs.AddAttribute(
                                new QName(att.Prefix, att.LocalName, att.Name, att.NamespaceURI),
                                "CDATA" ,att.Value
                                );
                    }

                    ProcessAttributes(attrs);
                    SendUnIndentedElement("element");
                }
            }
            if (foundElem) {
                SendUnIndentedElement(tagName);
            }
            else {
                SendEmptyElementEvent(tagName);
            }
        }

        private void ProcessDOMAttributes(Element elem)
        {
            Attr[] atts = elem == null ? null : DOMUtil.GetAttrs(elem);

            bool namespaceAttribute = false;
            bool attrElement = false;

            int attrCount = atts == null ? 0 : atts.Length;

            if (attrCount == 0) {
                SendEmptyElementEvent("attributes");
                SendEmptyElementEvent("namespaceAttributes");
                return;
            }

            for (int i = 0; i < attrCount; i++) {
                Attr att = (Attr)atts[i];
                string localpart = DOMUtil.GetLocalName(att);
                string prefix = att.Prefix;
                if (localpart.Equals(XMLSymbols.PREFIX_XMLNS, StringComparison.Ordinal)
                    || prefix.Equals(XMLSymbols.PREFIX_XMLNS, StringComparison.Ordinal)) {
                    namespaceAttribute = true;
                    continue;
                }
                if (!attrElement)
                    SendIndentedElement("attributes");

                SendIndentedElement("attribute");
                SendElementEvent("namespaceName", DOMUtil.GetNamespaceURI(att));
                SendElementEvent("localName", DOMUtil.GetLocalName(att));
                SendElementEvent("prefix", att.Prefix);
                SendElementEvent("normalizedValue", att.Value);
                SendElementEvent(
                    "specified",
                    JavaString.ValueOf(att.Specified));
                SendElementEvent("attributeType");

                // this property isn't relevent to PSVI
                SendElementEvent("references");

                SendUnIndentedElement("attribute");
                attrElement = true;
            }
            if (attrElement) {
                SendUnIndentedElement("attributes");
            }
            else {
                SendEmptyElementEvent("attributes");
            }

            if (namespaceAttribute) {
                SendIndentedElement("namespaceAttributes");
                for (int i = 0; i < attrCount; i++) {
                    Attr att = (Attr)atts[i];
                    string localpart = DOMUtil.GetLocalName(att);
                    string prefix = att.Prefix;
                    if (localpart.Equals(XMLSymbols.PREFIX_XMLNS, StringComparison.Ordinal)
                        || prefix.Equals(XMLSymbols.PREFIX_XMLNS, StringComparison.Ordinal)) {

                        SendIndentedElement("attribute");
                        SendElementEvent("namespaceName", DOMUtil.GetNamespaceURI(att));
                        SendElementEvent("localName", DOMUtil.GetLocalName(att));
                        SendElementEvent("prefix", att.Prefix);
                        SendElementEvent("normalizedValue", att.Value);
                        SendElementEvent(
                            "specified",
                            JavaString.ValueOf(att.Specified));
                        SendElementEvent("attributeType");

                        // this property isn't relevent to PSVI
                        SendElementEvent("references");

                        SendUnIndentedElement("attribute");
                    }
                }
                SendUnIndentedElement("namespaceAttributes");
            }
            else {
                SendEmptyElementEvent("namespaceAttributes");
            }
        }

        private void ProcessPSVIElementDeclaration(XSElementDeclaration elem)
        {
            if (elem == null)
                return;
            SendIndentedElementWithID("psv:elementDeclaration", elem);
            SendElementEvent("psv:name", elem.Name);
            SendElementEvent("psv:targetNamespace", elem.Namespace);
            ProcessPSVITypeDefinitionOrRef(
                "psv:typeDefinition",
                elem.TypeDefinition);
            ProcessPSVIScope("psv:scope", elem.EnclosingCTDefinition, elem.Scope);
            ProcessPSVIValueConstraint(elem.ConstraintType, GetConstraintValue(elem));
            SendElementEvent("psv:nillable", JavaString.ValueOf(elem.Nillable));
            ProcessPSVIIdentityConstraintDefinitions(elem.IdentityConstraints);
            ProcessPSVISubstitutionGroupAffiliation(elem);

            SendElementEvent(
                "psv:substitutionGroupExclusions",
                this.TranslateBlockOrFinal(elem.SubstitutionGroupExclusions));
            SendElementEvent(
                "psv:disallowedSubstitutions",
                this.TranslateBlockOrFinal(elem.DisallowedSubstitutions));
            SendElementEvent("psv:abstract", JavaString.ValueOf(elem.Abstract));
            ProcessPSVIAnnotation(elem.Annotation);
            SendUnIndentedElement("psv:elementDeclaration");
        }

        private void ProcessPSVIAttributeDeclaration(XSAttributeDeclaration attr)
        {
            if (attr == null)
                return;
            SendIndentedElementWithID("psv:attributeDeclaration", attr);
            SendElementEvent("psv:name", attr.Name);
            SendElementEvent("psv:targetNamespace", attr.Namespace);
            ProcessPSVITypeDefinitionOrRef(
                "psv:typeDefinition",
                attr.TypeDefinition);
            ProcessPSVIScope("psv:scope", attr.EnclosingCTDefinition, attr.Scope);
            ProcessPSVIValueConstraint(attr.ConstraintType, GetConstraintValue(attr));
            ProcessPSVIAnnotation(attr.Annotation);
            SendUnIndentedElement("psv:attributeDeclaration");
        }

        private void ProcessPSVIAttributeGroupDefinition(XSAttributeGroupDefinition ag)
        {
            if (ag == null)
                return;
            SendIndentedElementWithID("psv:attributeGroupDefinition", ag);
            SendElementEvent("psv:name", ag.Name);
            SendElementEvent("psv:targetNamespace", ag.Namespace);
            ProcessPSVIAttributeUses(ag.AttributeUses);
            ProcessPSVIAttributeWildcard(ag.AttributeWildcard);
            ProcessPSVIAnnotation(ag.Annotation);
            SendUnIndentedElement("psv:attributeGroupDefinition");
        }

        private void ProcessPSVIModelGroupDefinition(XSModelGroupDefinition mgd)
        {
            if (mgd == null) {
                SendElementEvent("psv:modelGroupDefinition");
            }
            else {
                SendIndentedElementWithID("psv:modelGroupDefinition", mgd);
                SendElementEvent("psv:name", mgd.Name);
                SendElementEvent("psv:targetNamespace", mgd.Namespace);
                ProcessPSVIModelGroup(mgd.ModelGroup);
                ProcessPSVIAnnotation(mgd.Annotation);
                SendUnIndentedElement("psv:modelGroupDefinition");
            }
        }

        private void ProcessPSVIModelGroup(XSModelGroup mg)
        {
            if (mg == null) {
                SendElementEvent("psv:modelGroup");
            }
            else {
                SendIndentedElement("psv:modelGroup");
                SendElementEvent(
                    "psv:compositor",
                    this.TranslateCompositor(mg.Compositor));
                ProcessPSVIParticles(mg.Particles);
                ProcessPSVIAnnotation(mg.Annotation);
                SendUnIndentedElement("psv:modelGroup");
            }
        }

        private void ProcessPSVINotationDeclaration(XSNotationDeclaration not)
        {
            if (not == null) {
                SendElementEvent("psv:notationDeclaration");
            }
            else {
                SendIndentedElementWithID("psv:notationDeclaration", not);
                SendElementEvent("psv:name", not.Name);
                SendElementEvent("psv:targetNamespace", not.Namespace);
                SendElementEvent("systemIdentifier", not.SystemId);
                SendElementEvent("publicIdentifier", not.PublicId);
                ProcessPSVIAnnotation(not.Annotation);
                SendUnIndentedElement("psv:notationDeclaration");
            }
        }

        private void ProcessPSVIIdentityConstraintDefinitions(XSNamedMap constraints)
        {
            if (constraints == null || constraints.Length == 0) {
                SendElementEvent("psv:identityConstraintDefinitions");
            }
            else {
                SendIndentedElement("psv:identityConstraintDefinitions");
                for (int i = 0; i < constraints.Length; i++) {
                    XSIDCDefinition constraint =
                        (XSIDCDefinition)constraints.Item(i);
                    SendIndentedElementWithID(
                        "psv:identityConstraintDefinition",
                        constraint);
                    SendElementEvent("psv:name", constraint.Name);
                    SendElementEvent(
                        "psv:targetNamespace",
                        constraint.Namespace);
                    SendElementEvent(
                        "psv:identityConstraintCategory",
                        this.TranslateCategory(constraint.Category));
                    SendIndentedElement("psv:selector");
                    ProcessPSVIXPath(constraint.SelectorStr);
                    SendUnIndentedElement("psv:selector");
                    ProcessPSVIFields(constraint.FieldStrs);
                    ProcessPSVIElementRef(
                        "psv:referencedKey",
                        constraint.RefKey);
                    ProcessPSVIAnnotations(constraint.Annotations);
                    SendUnIndentedElement("psv:identityConstraintDefinition");
                }
                SendUnIndentedElement("psv:identityConstraintDefinitions");
            }
        }

        private void ProcessPSVIFields(StringList fields)
        {
            if (fields == null || fields.Length == 0) {
                SendElementEvent("psv:fields");
            }
            else {
                SendIndentedElement("psv:fields");
                for (int i = 0; i < fields.Length; i++) {
                    ProcessPSVIXPath(fields.Item(i));
                }
                SendUnIndentedElement("psv:fields");
            }
        }

        private void ProcessPSVIXPath(string path)
        {
            SendIndentedElement("psv:xpath");
            SendElementEvent("psv:xpath", path);
            SendUnIndentedElement("psv:xpath");
        }

        private void ProcessPSVIParticles(XSObjectList particles)
        {
            if (particles == null || particles.Length == 0) {
                SendElementEvent("psv:particles");
            }
            else {
                SendIndentedElement("psv:particles");
                for (int i = 0; i < particles.Length; i++) {
                    ProcessPSVIParticle((XSParticle)particles.Item(i));
                }
                SendUnIndentedElement("psv:particles");
            }
        }

        private void ProcessPSVIParticle(XSParticle part)
        {
            if (part == null) {
                SendElementEvent("psv:particle");
            }
            else {
                SendIndentedElement("psv:particle");
                SendElementEvent(
                    "psv:minOccurs",
                    JavaString.ValueOf(part.MinOccurs));
                SendElementEvent(
                    "psv:maxOccurs",
                    part.MaxOccurs == SchemaSymbols.OCCURRENCE_UNBOUNDED
                        ? "unbounded"
                        : JavaString.ValueOf(part.MaxOccurs));
                SendIndentedElement("psv:term");
                switch (part.Term.Type) {
                    case XSConstants.ELEMENT_DECLARATION :
                        ProcessPSVIElementDeclarationOrRef(
                            (XSElementDeclaration)part.Term);
                        break;
                    case XSConstants.MODEL_GROUP :
                        ProcessPSVIModelGroup((XSModelGroup)part.Term);
                        break;
                    case XSConstants.WILDCARD :
                        ProcessPSVIWildcard((XSWildcard)part.Term);
                        break;
                }
                SendUnIndentedElement("psv:term");
                SendUnIndentedElement("psv:particle");
            }
        }

        private void ProcessPSVIElementRef(string elementName, XSObject obj)
        {
            this.ProcessPSVIElementRef(elementName, null, obj);
        }

        private void ProcessPSVIElementRef(string elementName, IList attributes, XSObject obj)
        {
            if (attributes == null) {
                attributes = new ArrayList();
            }
            string @ref = this.GetID(obj);
            if (@ref != null) {
                attributes.Add("ref");
                attributes.Add(@ref);
                attributes.Add(XMLSymbols.fIDREFSymbol);
            }
            SendElementEvent(elementName, attributes, (XMLString) null);
        }

        private void ProcessPSVIAttributeDeclarationOrRef(XSAttributeDeclaration att)
        {
            if (att == null)
                return;
            // for global attributes, and attributes that have already been printed,
            // we always want to print references
            if (att.Scope == XSConstants.SCOPE_GLOBAL
                || fDefined.Contains(this.GetID(att))) {
                ProcessPSVIAttributeDeclarationRef(att);
            }
            else {
                ProcessPSVIAttributeDeclaration(att);
            }
        }

        private void ProcessPSVIAttributeDeclarationRef(XSAttributeDeclaration att)
        {
            if (att == null)
                return;
            IList attributes = new ArrayList();
            attributes.Add("name");
            attributes.Add(att.Name);
            attributes.Add(XMLSymbols.fCDATASymbol);
            if (att.Namespace != null) {
                attributes.Add("tns");
                attributes.Add(att.Namespace);
                attributes.Add(XMLSymbols.fCDATASymbol);
            }
            ProcessPSVIElementRef("psv:attributeDeclaration", attributes, att);
        }

        // always prints a reference
        private void ProcessPSVITypeDefinitionRef(string enclose, XSTypeDefinition type)
        {
            if (type == null) {
                SendElementEvent(enclose);
                return;
            }

            SendIndentedElement(enclose);
            if (type.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                ProcessPSVIElementRef("psv:complexTypeDefinition", type);
            }
            else if (type.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                ProcessPSVIElementRef("psv:simpleTypeDefinition", type);
            }
            else {
                throw new ArgumentException(
                    "Unknown type definition value: " + type.TypeCategory);
            }
            SendUnIndentedElement(enclose);
        }

        // prints a reference if the type is anonymous and hasn't already been defined,
        // otherwise prints a definition
        private void ProcessPSVITypeDefinitionOrRef(string enclose, XSTypeDefinition type)
        {
            if (type == null){
                SendElementEvent(enclose);
                return;
            }

            // we'll check for anonymous types here, since they only occur in places where
            // a reference would be appropriate
            if (type.Anonymous && !fDefined.Contains(this.GetID(type))) {
                SendIndentedElement(enclose);
                ProcessPSVITypeDefinition(type);
                SendUnIndentedElement(enclose);
            }
            else {
                ProcessPSVITypeDefinitionRef(enclose, type);
            }
        }

        private void ProcessPSVIElementDeclarationRef(XSElementDeclaration elem)
        {
            if (elem == null)
                return;
            ProcessPSVIElementRef("psv:elementDeclaration", elem);
        }

        private void ProcessPSVIElementDeclarationOrRef(XSElementDeclaration elem)
        {
            if (elem == null)
                return;
            // for global attributes, and attributes that have already been printed,
            // we always want to print references
            if (elem.Scope == XSConstants.SCOPE_GLOBAL
                || fDefined.Contains(this.GetID(elem))) {
                ProcessPSVIElementDeclarationRef(elem);
            }
            else {
                ProcessPSVIElementDeclaration(elem);
            }
        }

        private void ProcessPSVIScope(string enclose, XSComplexTypeDefinition enclosingCTD, short scope)
        {
            if (scope == XSConstants.SCOPE_ABSENT || scope == XSConstants.SCOPE_GLOBAL) {
                SendElementEvent(enclose, this.TranslateScope(scope));
            } else {  // XSConstants.SCOPE_LOCAL
                ProcessPSVITypeDefinitionRef(enclose, enclosingCTD);
            }
        }

        private void ProcessPSVIValueConstraint(short constraintType, string constraintValue)
        {
            if (constraintType == XSConstants.VC_NONE) {
                SendElementEvent("psv:valueConstraint");
            } else {
                SendIndentedElement("psv:valueConstraint");
                SendElementEvent("psv:variety", TranslateValueConstraintType(constraintType));
                SendElementEvent("psv:value", constraintValue);
                SendUnIndentedElement("psv:valueConstraint");
            }
        }

        private void ProcessPSVISubstitutionGroupAffiliation(XSElementDeclaration elem)
        {
                    if (elem.SubstitutionGroupAffiliation == null) {
                        SendElementEvent("psv:substitutionGroupAffiliation");
                    } else {
                        SendIndentedElement("psv:substitutionGroupAffiliation");
                        ProcessPSVIElementRef("psv:elementDeclaration", elem.SubstitutionGroupAffiliation);
            //            XSElementDeclaration[] subgroups = elem.getSubstitutionGroupAffiliations();
            //            for (int i=0; i<subgroups.length; i++) {
            //                XSElementDeclaration subgroup = subgroups[i];
            //                processPSVIElementRef("psv:elementDeclaration", subgroup);
            //            }
                        SendUnIndentedElement("psv:substitutionGroupAffiliation");
                    }
        }

        /// <summary>This method writes an empty element at the current indent level.</summary>
        /// <param name="tagname">The name of the Element.</param>
        /// <exception cref="IOEXception"></exception>
        private void SendEmptyElementEvent(string tagname)
        {
            this.SendEmptyElementEvent(tagname, null);
        }

        //sendEmptyElementEvent
        private void SendEmptyElementEvent(string tagname, IList attributes)
        {
            this.SendIndent();
            fDocumentHandler.EmptyElement(
                CreateQName(tagname),
                CreateAttributes(attributes),
                null);
            this.SendNewLine();
        }

        //sendEmptyElementEvent
        /// <summary>This method writes an empty element at the current indent level.</summary>
        /// <param name="tagname">The name of the Element.</param>
        /// <exception cref="IOEXception"></exception>
        private void SendStartElementEvent(string tagname, IList attributes)
        {
            fDocumentHandler.StartElement(
                CreateQName(tagname),
                CreateAttributes(attributes),
                null);
        }

        //sendStartElementEvent
        /// <summary>This method writes a closing tag at the current indent level.</summary>
        /// <param name="tagname">The name of the Element.</param>
        /// <exception cref="IOEXception"></exception>
        private void SendEndElementEvent(string tagname)
        {
            fDocumentHandler.EndElement(this.CreateQName(tagname), null);
        }

        //sendEndElementEvent
        /// <summary>
        /// This method write the element at the current indent level and increase
        /// the one level of indentation.
        /// </summary>
        /// <param name="The">name of the Element.</param>
        /// <exception cref="IOException"></exception>
        private void SendIndentedElement(string tagName)
        {
            this.SendIndentedElement(tagName, null);
        }

        //sendIndentedElement
        private void SendIndentedElement(string tagName, IList attributes)
        {
            this.SendIndent();
            this.SendStartElementEvent(tagName, attributes);
            this.SendNewLine();
            fIndent++;
        }

        //sendIndentedElement
        /// <summary>
        /// This method write the element at the current indent level and decrease
        /// one level of indentation.
        /// </summary>
        /// <param name="the">name of the Element.</param>
        private void SendUnIndentedElement(string tagName)
        {
            fIndent--;
            this.SendIndent();
            this.SendEndElementEvent(tagName);
            this.SendNewLine();
        }

        //sendUnIndentedElement
        /// <summary>
        /// Write the Element Information Item for each element appearing in the XML
        /// document. One of the element information items is the value of the
        /// [document element] property of the document information item, corresponding
        /// to the root of the element tree, and all other element information items
        /// are accessible by recursively following its [children] property.
        /// </summary>
        private void SendElementEvent(string elementName)
        {
            this.SendElementEvent(elementName, null, (XMLString) null);
        }

        //sendElementEvents
        private void SendElementEvent(string elementName, string elementValue)
        {
            this.SendElementEvent(elementName, null, elementValue);
        }

        //sendElementEvents
        private void SendElementEvent(string elementName, XMLString elementValue)
        {
            this.SendElementEvent(elementName, null, elementValue);
        }

        //sendElementEvents
        private void SendElementEvent(string elementName, IList attributes, string elementValue)
        {
            XMLString text =
                elementValue == null
                    ? null
                    : new XMLString(
                        elementValue.ToCharArray(),
                        0,
                        elementValue.Length);
            this.SendElementEvent(elementName, attributes, text);
        }

        private void SendElementEvent(string elementName, IList attributes, XMLString elementValue)
        {
            if (elementValue == null || elementValue.length == 0) {
                if (attributes == null) {
                    attributes = new ArrayList();
                }
                attributes.Add("xsi:nil");
                attributes.Add("true");
                attributes.Add(XMLSymbols.fCDATASymbol);
                this.SendEmptyElementEvent(elementName, attributes);
            }
            else {
                this.SendIndent();
                this.SendStartElementEvent(elementName, attributes);
                fDocumentHandler.Characters(elementValue, null);
                this.SendEndElementEvent(elementName);
                this.SendNewLine();
            }
        }

        //sendElementEvents
        private void SendIndentedElementWithID(string elementName, XSObject obj)
        {
            string id = this.GetID(obj);
            // since this method is called everytime we define something with an ID,
            // may as well mark the ID as defined here
            fDefined.Add(id);
            IList attributes = new ArrayList();
            attributes.Add("id");
            attributes.Add(id);
            attributes.Add(XMLSymbols.fIDSymbol);
            SendIndentedElement(elementName, attributes);
        }

        private void SendIndent()
        {
            if (fIndent > fIndentChars.Length) {
                fIndentChars = new char[fIndentChars.Length * 2];
                for (int i = 0; i < fIndentChars.Length; i++) {
                    fIndentChars[i] = '\t';
                }
            }
            XMLString text = new XMLString(fIndentChars, 0, fIndent);
            fDocumentHandler.Characters(text, null);
        }

        private void SendNewLine()
        {
            fDocumentHandler.Characters(newLine, null);
        }

        private QName CreateQName(string rawname)
        {
            int index = rawname.IndexOf(":", StringComparison.Ordinal);
            string prefix, localpart;
            if (index == -1) {
                prefix = "";
                localpart = rawname;
            }
            else {
                prefix = rawname.Substring(0, index);
                localpart = rawname.Substring(index + 1);
            }
            string uri = fPSVINamespaceContext.GetURI(prefix);
            return new QName(prefix, localpart, rawname, uri);
        }

        private XMLAttributes CreateAttributes(IList atts)
        {
            XMLAttributes attributes = new XMLAttributesImpl();
            if (atts != null) {
                for (int i = 0; i < atts.Count; i += 3) {
                    string rawname = (string)atts[i];
                    string value = (string)atts[i + 1];
                    string type = (string)atts[i + 2];
                    attributes.AddAttribute(CreateQName(rawname), type, value);
                }
            }
            return attributes;
        }

        private string CreateID(XSObject obj)
        {
            string @namespace = obj.Namespace;
            string prefix = fNamespaceContext.GetPrefix(obj.Namespace);
            string name = obj.Name;
            string type = this.TranslateType(obj.Type);

            // must be anonymous
            if (name == null) {
                name = "anon_" + fAnonNum++;
            }
            // no namespace
            else if (@namespace == null || @namespace == XMLSymbols.EMPTY_STRING) {
                name = name + "." + fAnonNum++;
            }

            if (@namespace == Constants.NS_XMLSCHEMA) {
                return name;
            }
            else {
                return (prefix == null ? "" : prefix + ".") + type + "." + name;
            }
        }

        private string GetID(XSObject obj)
        {
            if (obj == null)
                return null;
            string id = (string)fIDMap[obj];
            if (id == null) {
                id = CreateID(obj);
                fIDMap[obj] = id;
            }
            return id;
        }

        private string TranslateType(short type)
        {
            switch (type) {
                case XSConstants.TYPE_DEFINITION :
                    return "type";
                case XSConstants.ANNOTATION :
                    return "annot";
                case XSConstants.ATTRIBUTE_DECLARATION :
                    return "attr";
                case XSConstants.ATTRIBUTE_GROUP :
                    return "ag";
                case XSConstants.ATTRIBUTE_USE :
                    return "au";
                case XSConstants.ELEMENT_DECLARATION :
                    return "elt";
                case XSConstants.MODEL_GROUP_DEFINITION :
                    return "mg";
                case XSConstants.NOTATION_DECLARATION :
                    return "not";
                case XSConstants.IDENTITY_CONSTRAINT :
                    return "idc";
                default :
                    return "unknown";
            }
        }

        private string TranslateFacetKind(short kind)
        {
            switch (kind) {
                case XSSimpleTypeDefinitionConstants.FACET_WHITESPACE :
                    return SchemaSymbols.ELT_WHITESPACE;
                case XSSimpleTypeDefinitionConstants.FACET_LENGTH :
                    return SchemaSymbols.ELT_LENGTH;
                case XSSimpleTypeDefinitionConstants.FACET_MINLENGTH :
                    return SchemaSymbols.ELT_MINLENGTH;
                case XSSimpleTypeDefinitionConstants.FACET_MAXLENGTH :
                    return SchemaSymbols.ELT_MAXLENGTH;
                case XSSimpleTypeDefinitionConstants.FACET_TOTALDIGITS :
                    return SchemaSymbols.ELT_TOTALDIGITS;
                case XSSimpleTypeDefinitionConstants.FACET_FRACTIONDIGITS :
                    return SchemaSymbols.ELT_FRACTIONDIGITS;
                case XSSimpleTypeDefinitionConstants.FACET_PATTERN :
                    return SchemaSymbols.ELT_PATTERN;
                case XSSimpleTypeDefinitionConstants.FACET_ENUMERATION :
                    return SchemaSymbols.ELT_ENUMERATION;
                case XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE :
                    return SchemaSymbols.ELT_MAXINCLUSIVE;
                case XSSimpleTypeDefinitionConstants.FACET_MAXEXCLUSIVE :
                    return SchemaSymbols.ELT_MAXEXCLUSIVE;
                case XSSimpleTypeDefinitionConstants.FACET_MINEXCLUSIVE :
                    return SchemaSymbols.ELT_MINEXCLUSIVE;
                case XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE :
                    return SchemaSymbols.ELT_MININCLUSIVE;
                default :
                    return "unknown";
            }
        }

        private string TranslateVariety(short var)
        {
            switch (var) {
                case XSSimpleTypeDefinitionConstants.VARIETY_LIST :
                    return "list";
                case XSSimpleTypeDefinitionConstants.VARIETY_UNION :
                    return "union";
                case XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC :
                    return "atomic";
                case XSSimpleTypeDefinitionConstants.VARIETY_ABSENT :
                    return null;
                default :
                    return "unknown";
            }
        }

        private string TranslateConstraintType(short type)
        {
            switch (type) {
                case XSWildcardConstants.NSCONSTRAINT_ANY :
                    return "any";
                    // the spec says that when it's a list, the "type" shouldn't be there
                case XSWildcardConstants.NSCONSTRAINT_LIST :
                    return null;
                case XSWildcardConstants.NSCONSTRAINT_NOT :
                    return "not";
                default :
                    return "unknown";
            }
        }

        private string TranslateValueConstraintType(short type)
        {
            switch (type) {
                case XSConstants.VC_DEFAULT :
                    return "default";
                case XSConstants.VC_FIXED :
                    return "fixed";
                default :
                    return "unknown";
            }
        }

        private string TranslateBlockOrFinal(short val)
        {
            string ret = "";
            if ((val & XSConstants.DERIVATION_EXTENSION) != 0) {
                ret += SchemaSymbols.ATTVAL_EXTENSION;
            }
            if ((val & XSConstants.DERIVATION_LIST) != 0) {
                if (ret.Length != 0)
                    ret += " ";
                ret += SchemaSymbols.ATTVAL_LIST;
            }
            if ((val & XSConstants.DERIVATION_RESTRICTION) != 0) {
                if (ret.Length != 0)
                    ret += " ";
                ret += SchemaSymbols.ATTVAL_RESTRICTION;
            }
            if ((val & XSConstants.DERIVATION_UNION) != 0) {
                if (ret.Length != 0)
                    ret += " ";
                ret += SchemaSymbols.ATTVAL_UNION;
            }
            if ((val & XSConstants.DERIVATION_SUBSTITUTION) != 0) {
                if (ret.Length != 0)
                    ret += " ";
                ret += SchemaSymbols.ATTVAL_SUBSTITUTION;
            }
            return ret;
        }

        private string TranslateScope(short scope)
        {
            switch (scope) {
                case XSConstants.SCOPE_ABSENT :
                    return null;
                case XSConstants.SCOPE_GLOBAL :
                    return "global";
                case XSConstants.SCOPE_LOCAL :
                    return "local";
                default :
                    return "unknown";
            }
        }

        private string TranslateCompositor(short comp)
        {
            switch (comp) {
                case XSModelGroupConstants.COMPOSITOR_SEQUENCE :
                    return SchemaSymbols.ELT_SEQUENCE;
                case XSModelGroupConstants.COMPOSITOR_CHOICE :
                    return SchemaSymbols.ELT_CHOICE;
                case XSModelGroupConstants.COMPOSITOR_ALL :
                    return SchemaSymbols.ELT_ALL;
                default :
                    return "unknown";
            }
        }

        private string TranslateContentType(short contentType)
        {
            switch (contentType) {
                case XSComplexTypeDefinitionConstants.CONTENTTYPE_ELEMENT :
                    return "elementOnly";
                case XSComplexTypeDefinitionConstants.CONTENTTYPE_EMPTY :
                    return "empty";
                case XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED :
                    return "mixed";
                case XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE :
                    return "simple";
                default :
                    return "unknown";
            }
        }

        private string TranslateProcessContents(short process)
        {
            switch (process) {
                case XSWildcardConstants.PC_LAX :
                    return SchemaSymbols.ATTVAL_LAX;
                case XSWildcardConstants.PC_SKIP :
                    return SchemaSymbols.ATTVAL_SKIP;
                case XSWildcardConstants.PC_STRICT :
                    return SchemaSymbols.ATTVAL_STRICT;
                default :
                    return "unknown";
            }
        }

        private string TranslateDerivation(short deriv)
        {
            switch (deriv) {
                case XSConstants.DERIVATION_EXTENSION :
                    return SchemaSymbols.ELT_EXTENSION;
                case XSConstants.DERIVATION_LIST :
                    return SchemaSymbols.ELT_LIST;
                case XSConstants.DERIVATION_RESTRICTION :
                    return SchemaSymbols.ELT_RESTRICTION;
                case XSConstants.DERIVATION_SUBSTITUTION :
                    return SchemaSymbols.ATTVAL_SUBSTITUTION;
                case XSConstants.DERIVATION_UNION :
                    return SchemaSymbols.ELT_UNION;
                case XSConstants.DERIVATION_NONE :
                    return null;
                default :
                    return "unknown";
            }
        }

        private string TranslateCategory(short cat)
        {
            switch (cat) {
                case XSIDCDefinitionConstants.IC_KEY :
                    return SchemaSymbols.ELT_KEY;
                case XSIDCDefinitionConstants.IC_KEYREF :
                    return SchemaSymbols.ELT_KEYREF;
                case XSIDCDefinitionConstants.IC_UNIQUE :
                    return SchemaSymbols.ELT_UNIQUE;
                default :
                    return "unknown";
            }
        }

        private string TranslateOrdered(short ordered)
        {
            switch (ordered) {
                case XSSimpleTypeDefinitionConstants.ORDERED_FALSE :
                    return "false";
                case XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL :
                    return "partial";
                case XSSimpleTypeDefinitionConstants.ORDERED_TOTAL :
                    return "total";
                default :
                    return "unknown";
            }
        }

        private string TranslateValidationAttempted(short val)
        {
            switch (val) {
                case ItemPSVIConstants.VALIDATION_NONE :
                    return "none";
                case ItemPSVIConstants.VALIDATION_PARTIAL :
                    return "partial";
                case ItemPSVIConstants.VALIDATION_FULL :
                    return "full";
                default :
                    return "unknown";
            }
        }

        private string TranslateValidity(short val)
        {
            switch (val) {
                case ItemPSVIConstants.VALIDITY_NOTKNOWN :
                    return "notKnown";
                case ItemPSVIConstants.VALIDITY_VALID :
                    return "valid";
                case ItemPSVIConstants.VALIDITY_INVALID :
                    return "invalid";
                default :
                    return "unknown";
            }
        }

        /// <summary>
        /// Check whether the calling event is  first in children list ,
        /// if yes print the <children>.
        /// </summary>
        private void CheckForChildren()
        {
            if (!_elementState.Empty()) {
                ElementState fElementState = (ElementState)_elementState.Peek();
                if (fElementState.isEmpty == true) {
                    SendIndentedElement("children");
                    fElementState.isEmpty = false;
                }
            }
            else {
                SendIndentedElement("children");
                _elementState.Push(new ElementState(false));
            }
        }

        //checkForChildren
        private string GetConstraintValue(XSElementDeclaration elemDecl)
        {
            return GetConstraintValue(elemDecl.ValueConstraintValue);
        }

        // getConstraintValue(XSElementDeclaration)
        private string GetConstraintValue(XSAttributeDeclaration attrDecl)
        {
            return GetConstraintValue(attrDecl.ValueConstraintValue);
        }

        // getConstraintValue(XSAttributeDeclaration)
        private string GetConstraintValue(XSAttributeUse attrUse)
        {
            return GetConstraintValue(attrUse.ValueConstraintValue);
        }

        // getConstraintValue(XSAttributeUse)
        private string GetConstraintValue(XSValue vcValue)
        {
            return (vcValue != null) ? vcValue.NormalizedValue : null;
        }

        // getConstraintValue(XSValue)
        private string GetSchemaNormalizedValue(ItemPSVI itemPSVI)
        {
            XSValue schemaValue = itemPSVI.SchemaValue;
            return (schemaValue != null) ? schemaValue.NormalizedValue : null;
        }

        // getSchemaNormalizedValue(ItemPSVI)
        internal sealed class ElementState
        {
            public bool isEmpty;

            internal XMLAttributes fAttributes;

            public ElementState(XMLAttributes attributes)
            {
                fAttributes = attributes;
                isEmpty = true;
            }

            public ElementState(bool value)
            {
                isEmpty = value;
            }

            public XMLAttributes Attributes
            {
                get
                {
                    return fAttributes;
                }
            }

            public void IsEmpty(bool value)
            {
                isEmpty = value;
            }
        }

        //class ElementState
    }
}
