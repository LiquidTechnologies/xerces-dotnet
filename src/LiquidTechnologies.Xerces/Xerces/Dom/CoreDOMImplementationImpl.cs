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
// (org/apache/xerces/dom/CoreDOMImplementationImpl.java, commit 12a1d295).

using System;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xml.Serialize;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.DOMImplementationLSConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// The DOMImplementation class is description of a particular
    /// implementation of the Document Object Model. As such its data is
    /// static, shared by all instances of this implementation.
    ///
    /// The DOM API requires that it be a real object rather than static
    /// methods. However, there's nothing that says it can't be a singleton,
    /// so that's how I've implemented it.
    ///
    ///
    /// This particular class, along with CoreDocumentImpl, supports the DOM
    /// Core and Load/Save (Experimental). Optional modules are supported by
    /// the more complete DOMImplementation class along with DocumentImpl.
    ///
    /// </summary>
    public class CoreDOMImplementationImpl : DOMImplementation, DOMImplementationLS
    {
        //
        // Data
        //
        
        // validator pools
        private const int SIZE = 2;

        private SoftReference[] schemaValidators = new SoftReference[SIZE];

        private SoftReference[] xml10DTDValidators = new SoftReference[SIZE];

        private SoftReference[] xml11DTDValidators = new SoftReference[SIZE];

        private int freeSchemaValidatorIndex = -1;

        private int freeXML10DTDValidatorIndex = -1;

        private int freeXML11DTDValidatorIndex = -1;

        private int schemaValidatorsCurrentSize = SIZE;

        private int xml10DTDValidatorsCurrentSize = SIZE;

        private int xml11DTDValidatorsCurrentSize = SIZE;

        private SoftReference[] xml10DTDLoaders = new SoftReference[SIZE];

        private SoftReference[] xml11DTDLoaders = new SoftReference[SIZE];

        private int freeXML10DTDLoaderIndex = -1;

        private int freeXML11DTDLoaderIndex = -1;

        private int xml10DTDLoaderCurrentSize = SIZE;

        private int xml11DTDLoaderCurrentSize = SIZE;

        // Document and doctype counter.  Used to assign order to documents and
        // doctypes without owners, on an demand basis.   Used for
        // compareDocumentPosition
        private int docAndDoctypeCounter = 0;

        // static
        /// <summary>Dom implementation singleton.</summary>
        internal static readonly CoreDOMImplementationImpl singleton = new CoreDOMImplementationImpl();

        [Obsolete("Use <see cref=\"DOMImplementation\"/> instead.")]
        public CoreDOMImplementationImpl()
        {
        }

        //
        // Public methods
        //
        /// <summary>NON-DOM: Obtain and return the single shared object</summary>
        public static DOMImplementation GetDOMImplementation()
        {
            return singleton;
        }

        //
        // DOMImplementation methods
        //
        /// <summary>
        /// Test if the DOM implementation supports a specific "feature" --
        /// currently meaning language and level thereof.
        /// </summary>
        /// <param name="feature">
        /// the package name of the feature to test.
        /// In Level 1, supported values are "HTML" and "XML" (case-insensitive).
        /// At this writing, org.apache.xerces.dom supports only XML.
        /// </param>
        /// <param name="version">
        /// the version number of the feature being tested.
        /// This is interpreted as "Version of the DOM API supported for the
        /// specified Feature", and in Level 1 should be "1.0"
        /// </param>
        /// <returns>
        /// true iff this implementation is compatible with the specified
        /// feature and version.
        /// </returns>
        public virtual bool HasFeature(string feature, string version)
        {

            bool anyVersion = version == null || version.Length == 0;

            // check if Xalan implementation is around and if yes report true for supporting
            // XPath API
            // if a plus sign "+" is prepended to any feature name, implementations
            // are considered in which the specified feature may not be directly
            // castable DOMImplementation.getFeature(feature, version). Without a
            // plus, only features whose interfaces are directly castable are considered.
            if ((feature.EqualsIgnoreCase("+XPath"))
                && (anyVersion || version.Equals("3.0", StringComparison.Ordinal))) {
                try {
                    Type xpathClass = ObjectFactory.FindProviderClass(
                        "org.apache.xpath.domapi.XPathEvaluatorImpl",
                        ObjectFactory.FindClassLoader(), true);

                    // Check if the DOM XPath implementation implements
                    // the interface org.w3c.dom.XPathEvaluator
                    Type[] interfaces= xpathClass.GetInterfaces();
                    for (int i = 0; i < interfaces.Length; i++) {
                        if (interfaces[i].Name.Equals("org.w3c.dom.xpath.XPathEvaluator", StringComparison.Ordinal)) {
                            return true;
                        }
                    }
                } catch (Exception) {
                    return false;
                }
                return true;
            }
            if (feature.StartsWith("+", StringComparison.Ordinal)) {
                feature = feature.Substring(1);
            }
            return (
                feature.EqualsIgnoreCase("Core")
                    && (anyVersion
                        || version.Equals("1.0", StringComparison.Ordinal)
                        || version.Equals("2.0", StringComparison.Ordinal)
                        || version.Equals("3.0", StringComparison.Ordinal)))
                        || (feature.EqualsIgnoreCase("XML")
                    && (anyVersion
                        || version.Equals("1.0", StringComparison.Ordinal)
                        || version.Equals("2.0", StringComparison.Ordinal)
                        || version.Equals("3.0", StringComparison.Ordinal)))
                        || (feature.EqualsIgnoreCase("XMLVersion")
                    && (anyVersion
                        || version.Equals("1.0", StringComparison.Ordinal)
                        || version.Equals("1.1", StringComparison.Ordinal)))
                        || (feature.EqualsIgnoreCase("LS")
                    && (anyVersion
                        || version.Equals("3.0", StringComparison.Ordinal)))
                        || (feature.EqualsIgnoreCase("ElementTraversal")
                    && (anyVersion
                        || version.Equals("1.0", StringComparison.Ordinal)));
        }

        // hasFeature(String,String):boolean
        /// <summary>
        /// Introduced in DOM Level 2. 
        ///
        /// Creates an empty DocumentType node.
        /// </summary>
        /// <param name="qualifiedName">The qualified name of the document type to be created.</param>
        /// <param name="publicID">The document type public identifier.</param>
        /// <param name="systemID">The document type system identifier.</param>
        public virtual DocumentType CreateDocumentType(string qualifiedName, string publicID, string systemID)
        {
            // REVISIT: this might allow creation of invalid name for DOCTYPE
            //          xmlns prefix.
            //          also there is no way for a user to turn off error checking.
            CheckQName(qualifiedName);
            return new DocumentTypeImpl(null, qualifiedName, publicID, systemID);
        }

        internal void CheckQName(string qname)
        {
            int index = qname.IndexOf(':');
            int lastIndex = qname.LastIndexOf(':');
            int length = qname.Length;

            // it is an error for NCName to have more than one ':'
            // check if it is valid QName [Namespace in XML production 6]
            if (index == 0 || index == length - 1 || lastIndex != index) {
                string msg =
                    DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "NAMESPACE_ERR",
                        null);
                throw new DOMException(DOMException.NAMESPACE_ERR, msg);
            }
            int start = 0;
            // Namespace in XML production [6]
            if (index > 0) {
                // check that prefix is NCName
                if (!XMLChar.IsNCNameStart(qname[start])) {
                    string msg =
                        DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "INVALID_CHARACTER_ERR",
                            null);
                    throw new DOMException(DOMException.INVALID_CHARACTER_ERR, msg);
                }
                for (int i = 1; i < index; i++) {
                    if (!XMLChar.IsNCName(qname[i])) {
                        string msg =
                            DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN,
                                "INVALID_CHARACTER_ERR",
                                null);
                        throw new DOMException(
                            DOMException.INVALID_CHARACTER_ERR,
                            msg);
                    }
                }
                start = index + 1;
            }

            // check local part
            if (!XMLChar.IsNCNameStart(qname[start])) {
                // REVISIT: add qname parameter to the message
                string msg =
                    DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "INVALID_CHARACTER_ERR",
                        null);
                throw new DOMException(DOMException.INVALID_CHARACTER_ERR, msg);
            }
            for (int i = start + 1; i < length; i++) {
                if (!XMLChar.IsNCName(qname[i])) {
                    string msg =
                        DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "INVALID_CHARACTER_ERR",
                            null);
                    throw new DOMException(DOMException.INVALID_CHARACTER_ERR, msg);
                }
            }
        }

        /// <summary>
        /// Introduced in DOM Level 2. 
        ///
        /// Creates an XML Document object of the specified type with its document
        /// element.
        /// </summary>
        /// <param name="namespaceURI">
        /// The namespace URI of the document
        ///                         element to create, or null.
        /// </param>
        /// <param name="qualifiedName">
        /// The qualified name of the document
        ///                         element to create.
        /// </param>
        /// <param name="doctype">
        /// The type of document to be created or null.
        ///
        ///                         When doctype is not null, its
        ///                         Node.ownerDocument attribute is set to
        ///                         the document being created.
        /// </param>
        /// <returns>Document        A new Document object.</returns>
        /// <exception cref="DOMException">
        /// WRONG_DOCUMENT_ERR: Raised if doctype has
        ///                         already been used with a different document.
        /// </exception>
        public virtual Document CreateDocument(string namespaceURI, string qualifiedName, DocumentType doctype)
        {
            if (doctype != null && doctype.OwnerDocument != null) {
                string msg =
                    DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "WRONG_DOCUMENT_ERR",
                        null);
                throw new DOMException(DOMException.WRONG_DOCUMENT_ERR, msg);
            }
            CoreDocumentImpl doc = CreateDocument(doctype);
            // If namespaceURI and qualifiedName are null return a Document with no document element.
            if (qualifiedName != null || namespaceURI != null) {
                Element e = doc.CreateElementNS(namespaceURI, qualifiedName);
                doc.AppendChild(e);
            }
            return doc;
        }

        protected internal virtual CoreDocumentImpl CreateDocument(DocumentType doctype)
        {
            return new CoreDocumentImpl(doctype);
        }

        /// <summary>DOM Level 3 WD - Experimental.</summary>
        public virtual object GetFeature(string feature, string version)
        {
            if (singleton.HasFeature(feature, version)) {
                if ((feature.EqualsIgnoreCase("+XPath"))) {
                    try {
                        Type xpathClass = ObjectFactory.FindProviderClass(
                            "org.apache.xpath.domapi.XPathEvaluatorImpl",
                            ObjectFactory.FindClassLoader(), true);

                        // Check if the DOM XPath implementation implements
                        // the interface org.w3c.dom.XPathEvaluator
                        Type[] interfaces= xpathClass.GetInterfaces();
                        for (int i = 0; i < interfaces.Length; i++) {
                            if (interfaces[i].Name.Equals("org.w3c.dom.xpath.XPathEvaluator", StringComparison.Ordinal)) {
                                return JavaClass.NewInstance(xpathClass);
                            }
                        }
                    } catch (Exception) {
                        return null;
                    }
                } else {
                    return singleton;
                }
            }
            return null;
        }

        // DOM L3 LS
        /// <summary>
        /// DOM Level 3 LS CR - Experimental.
        /// Create a new <c>LSParser</c>. The newly constructed parser may
        /// then be configured by means of its <c>DOMConfiguration</c>
        /// object, and used to parse documents by means of its <c>parse</c>
        ///  method.
        /// </summary>
        /// <param name="mode">
        /// The <c>mode</c> argument is either
        ///   <c>MODE_SYNCHRONOUS</c> or <c>MODE_ASYNCHRONOUS</c>, if
        ///   <c>mode</c> is <c>MODE_SYNCHRONOUS</c> then the
        ///   <c>LSParser</c> that is created will operate in synchronous
        ///   mode, if it's <c>MODE_ASYNCHRONOUS</c> then the
        ///   <c>LSParser</c> that is created will operate in asynchronous
        ///   mode.
        /// </param>
        /// <param name="schemaType">
        /// An absolute URI representing the type of the schema
        ///   language used during the load of a <c>Document</c> using the
        ///   newly created <c>LSParser</c>. Note that no lexical checking
        ///   is done on the absolute URI. In order to create a
        ///   <c>LSParser</c> for any kind of schema types (i.e. the
        ///   LSParser will be free to use any schema found), use the value
        ///   <c>null</c>.
        /// <p ><b>Note:</b>    For W3C XML Schema [<a href='http://www.w3.org/TR/2001/REC-xmlschema-1-20010502/'>XML Schema Part 1</a>]
        ///   , applications must use the value
        ///   <c>"http://www.w3.org/2001/XMLSchema"</c>. For XML DTD [<a href='http://www.w3.org/TR/2000/REC-xml-20001006'>XML 1.0</a>],
        ///   applications must use the value
        ///   <c>"http://www.w3.org/TR/REC-xml"</c>. Other Schema languages
        ///   are outside the scope of the W3C and therefore should recommend an
        ///   absolute URI in order to use this method.
        /// </param>
        /// <returns>
        /// The newly created <c>LSParser</c> object. This
        ///   <c>LSParser</c> is either synchronous or asynchronous
        ///   depending on the value of the <c>mode</c> argument.
        /// <p ><b>Note:</b>    By default, the newly created <c>LSParser</c>
        ///    does not contain a <c>DOMErrorHandler</c>, i.e. the value of
        ///   the "<a href='http://www.w3.org/TR/2003/WD-DOM-Level-3-Core-20030609/core.html#parameter-error-handler'>
        ///   error-handler</a>" configuration parameter is <c>null</c>. However, implementations
        ///   may provide a default error handler at creation time. In that case,
        ///   the initial value of the <c>"error-handler"</c> configuration
        ///   parameter on the new created <c>LSParser</c> contains a
        ///   reference to the default error handler.
        /// </returns>
        /// <exception cref="DOMException">
        /// NOT_SUPPORTED_ERR: Raised if the requested mode or schema type is
        ///   not supported.
        /// </exception>
        public virtual LSParser CreateLSParser(short mode, string schemaType)
        {
            if (mode != DOMImplementationLSConstants.MODE_SYNCHRONOUS || (schemaType !=null &&
               !"http://www.w3.org/2001/XMLSchema".Equals(schemaType, StringComparison.Ordinal) &&
                !"http://www.w3.org/TR/REC-xml".Equals(schemaType, StringComparison.Ordinal))) {
                string msg =
                    DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "NOT_SUPPORTED_ERR",
                        null);
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
            }
            if (schemaType != null
                && schemaType.Equals("http://www.w3.org/TR/REC-xml", StringComparison.Ordinal)) {
                return new DOMParserImpl(
                    "org.apache.xerces.parsers.XML11DTDConfiguration",
                    schemaType);
            }
            else {
                // create default parser configuration validating against XMLSchemas
                return new DOMParserImpl(
                    "org.apache.xerces.parsers.XIncludeAwareParserConfiguration",
                    schemaType);
            }
        }

        /// <summary>
        /// DOM Level 3 LS CR - Experimental.
        /// Create a new <c>LSSerializer</c> object.
        /// Xerces uses Xalan's <c>org.apache.xml.serializer.dom3.LSSerializerImpl</c>
        /// if it can load and instantiate it. Otherwise, it falls back to
        /// <see cref="DOMSerializerImpl"/>.
        /// </summary>
        /// <returns>
        /// The newly created <c>LSSerializer</c> object.
        /// <p ><b>Note:</b>    By default, the newly created
        /// <c>LSSerializer</c> has no <c>DOMErrorHandler</c>,
        /// i.e. the value of the <c>"error-handler"</c> configuration
        /// parameter is <c>null</c>. However, implementations may
        /// provide a default error handler at creation time. In that case, the
        /// initial value of the <c>"error-handler"</c> configuration
        /// parameter on the new created <c>LSSerializer</c> contains a
        /// reference to the default error handler.
        /// </returns>
        public virtual LSSerializer CreateLSSerializer()
        {
            try {
                Type serializerClass = ObjectFactory.FindProviderClass(
                    "org.apache.xml.serializer.dom3.LSSerializerImpl",
                    ObjectFactory.FindClassLoader(), true);
                return (LSSerializer) JavaClass.NewInstance(serializerClass);
            }
            catch (Exception) {}
            // Fall back to Xerces' deprecated serializer if
            // the Xalan based serializer is unavailable.
            return new DOMSerializerImpl();
        }

        /// <summary>
        /// DOM Level 3 LS CR - Experimental.
        /// Create a new empty input source.
        /// </summary>
        /// <returns>The newly created input object.</returns>
        public virtual LSInput CreateLSInput()
        {
            return new DOMInputImpl();
        }

        //
        // Protected methods
        //
        /// <summary>NON-DOM: retrieve validator.</summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        internal virtual RevalidationHandler GetValidator(string schemaType, string xmlVersion)
        {
            if (schemaType == XMLGrammarDescriptionConstants.XML_SCHEMA) {
                // create new validator - we should not attempt
                // to restrict the number of validation handlers being
                // requested
                while (freeSchemaValidatorIndex >= 0) {
                    // return first available validator
                    SoftReference @ref = schemaValidators[freeSchemaValidatorIndex];
                    RevalidationHandlerHolder holder = (RevalidationHandlerHolder) @ref.Get();
                    if (holder != null && holder.handler != null) {
                        RevalidationHandler val = holder.handler;
                        holder.handler = null;
                        --freeSchemaValidatorIndex;
                        return val;
                    }
                    schemaValidators[freeSchemaValidatorIndex--] = null;
                }
                return (RevalidationHandler) (ObjectFactory
                        .NewInstance(
                            "org.apache.xerces.impl.xs.XMLSchemaValidatorImpl",
                            ObjectFactory.FindClassLoader(),
                            true));
            }
            else if(schemaType == XMLGrammarDescriptionConstants.XML_DTD) {
                // return an instance of XML11DTDValidator
                if ("1.1".Equals(xmlVersion, StringComparison.Ordinal)) {
                    while (freeXML11DTDValidatorIndex >= 0) {
                        // return first available validator
                        SoftReference @ref = xml11DTDValidators[freeXML11DTDValidatorIndex];
                        RevalidationHandlerHolder holder = (RevalidationHandlerHolder) @ref.Get();
                        if (holder != null && holder.handler != null) {
                            RevalidationHandler val = holder.handler;
                            holder.handler = null;
                            --freeXML11DTDValidatorIndex;
                            return val;
                        }
                        xml11DTDValidators[freeXML11DTDValidatorIndex--] = null;
                    }
                    return (RevalidationHandler) (ObjectFactory
                            .NewInstance(
                                    "org.apache.xerces.impl.dtd.XML11DTDValidator",
                                    ObjectFactory.FindClassLoader(),
                                    true));
                }
                // return an instance of XMLDTDValidator
                else {
                    while (freeXML10DTDValidatorIndex >= 0) {
                        // return first available validator
                        SoftReference @ref = xml10DTDValidators[freeXML10DTDValidatorIndex];
                        RevalidationHandlerHolder holder = (RevalidationHandlerHolder) @ref.Get();
                        if (holder != null && holder.handler != null) {
                            RevalidationHandler val = holder.handler;
                            holder.handler = null;
                            --freeXML10DTDValidatorIndex;
                            return val;
                        }
                        xml10DTDValidators[freeXML10DTDValidatorIndex--] = null;
                    }
                    return (RevalidationHandler) (ObjectFactory
                            .NewInstance(
                                "org.apache.xerces.impl.dtd.XMLDTDValidator",
                                ObjectFactory.FindClassLoader(),
                                true));
                }
            }
            return null;
        }

        /// <summary>NON-DOM: release validator</summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        internal virtual void ReleaseValidator(string schemaType, string xmlVersion, RevalidationHandler validator)
        {
            if (schemaType == XMLGrammarDescriptionConstants.XML_SCHEMA) {
                ++freeSchemaValidatorIndex;
                if (schemaValidators.Length == freeSchemaValidatorIndex) {
                    // resize size of the validators
                    schemaValidatorsCurrentSize += SIZE;
                    SoftReference[] newarray=  new SoftReference[schemaValidatorsCurrentSize];
                    Array.Copy(schemaValidators, 0, newarray, 0, schemaValidators.Length);
                    schemaValidators = newarray;
                }
                SoftReference @ref = schemaValidators[freeSchemaValidatorIndex];
                if (@ref != null) {
                    RevalidationHandlerHolder holder = (RevalidationHandlerHolder) @ref.Get();
                    if (holder != null) {
                        holder.handler = validator;
                        return;
                    }
                }
                schemaValidators[freeSchemaValidatorIndex] = new SoftReference(new RevalidationHandlerHolder(validator));
            }
            else if (schemaType == XMLGrammarDescriptionConstants.XML_DTD) {
                // release an instance of XML11DTDValidator
                if ("1.1".Equals(xmlVersion, StringComparison.Ordinal)) {
                    ++freeXML11DTDValidatorIndex;
                    if (xml11DTDValidators.Length == freeXML11DTDValidatorIndex) {
                        // resize size of the validators
                        xml11DTDValidatorsCurrentSize += SIZE;
                        SoftReference [] newarray = new SoftReference[xml11DTDValidatorsCurrentSize];
                        Array.Copy(xml11DTDValidators, 0, newarray, 0, xml11DTDValidators.Length);
                        xml11DTDValidators = newarray;
                    }
                    SoftReference @ref = xml11DTDValidators[freeXML11DTDValidatorIndex];
                    if (@ref != null) {
                        RevalidationHandlerHolder holder = (RevalidationHandlerHolder) @ref.Get();
                        if (holder != null) {
                            holder.handler = validator;
                            return;
                        }
                    }
                    xml11DTDValidators[freeXML11DTDValidatorIndex] = new SoftReference(new RevalidationHandlerHolder(validator));
                }
                // release an instance of XMLDTDValidator
                else {
                    ++freeXML10DTDValidatorIndex;
                    if (xml10DTDValidators.Length == freeXML10DTDValidatorIndex) {
                        // resize size of the validators
                        xml10DTDValidatorsCurrentSize += SIZE;
                        SoftReference [] newarray = new SoftReference[xml10DTDValidatorsCurrentSize];
                        Array.Copy(xml10DTDValidators, 0, newarray, 0, xml10DTDValidators.Length);
                        xml10DTDValidators = newarray;
                    }
                    SoftReference @ref = xml10DTDValidators[freeXML10DTDValidatorIndex];
                    if (@ref != null) {
                        RevalidationHandlerHolder holder = (RevalidationHandlerHolder) @ref.Get();
                        if (holder != null) {
                            holder.handler = validator;
                            return;
                        }
                    }
                    xml10DTDValidators[freeXML10DTDValidatorIndex] = new SoftReference(new RevalidationHandlerHolder(validator));
                }
            }
        }

        /// <summary>NON-DOM: retrieve DTD loader</summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        internal XMLDTDLoader GetDTDLoader(string xmlVersion)
        {
            // return an instance of XML11DTDProcessor
            if ("1.1".Equals(xmlVersion, StringComparison.Ordinal)) {
                while (freeXML11DTDLoaderIndex >= 0) {
                    // return first available DTD loader
                    SoftReference @ref = xml11DTDLoaders[freeXML11DTDLoaderIndex];
                    XMLDTDLoaderHolder holder = (XMLDTDLoaderHolder) @ref.Get();
                    if (holder != null && holder.loader != null) {
                        XMLDTDLoader val = holder.loader;
                        holder.loader = null;
                        --freeXML11DTDLoaderIndex;
                        return val;
                    }
                    xml11DTDLoaders[freeXML11DTDLoaderIndex--] = null;
                }
                return (XMLDTDLoader) (ObjectFactory
                        .NewInstance(
                            "org.apache.xerces.impl.dtd.XML11DTDProcessor",
                            ObjectFactory.FindClassLoader(),
                            true));
            }
            // return an instance of XMLDTDLoader
            else {
                while (freeXML10DTDLoaderIndex >= 0) {
                    // return first available DTD loader
                    SoftReference @ref = xml10DTDLoaders[freeXML10DTDLoaderIndex];
                    XMLDTDLoaderHolder holder = (XMLDTDLoaderHolder) @ref.Get();
                    if (holder != null && holder.loader != null) {
                        XMLDTDLoader val = holder.loader;
                        holder.loader = null;
                        --freeXML10DTDLoaderIndex;
                        return val;
                    }
                    xml10DTDLoaders[freeXML10DTDLoaderIndex--] = null;
                }
                return new XMLDTDLoader();
            }
        }

        /// <summary>NON-DOM: release DTD loader</summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        internal void ReleaseDTDLoader(string xmlVersion, XMLDTDLoader loader)
        {
            // release an instance of XMLDTDLoader
            if ("1.1".Equals(xmlVersion, StringComparison.Ordinal)) {
                ++freeXML11DTDLoaderIndex;
                if (xml11DTDLoaders.Length == freeXML11DTDLoaderIndex) {
                    // resize size of the DTD loaders
                    xml11DTDLoaderCurrentSize += SIZE;
                    SoftReference [] newarray = new SoftReference[xml11DTDLoaderCurrentSize];
                    Array.Copy(xml11DTDLoaders, 0, newarray, 0, xml11DTDLoaders.Length);
                    xml11DTDLoaders = newarray;
                }
                SoftReference @ref = xml11DTDLoaders[freeXML11DTDLoaderIndex];
                if (@ref != null) {
                    XMLDTDLoaderHolder holder = (XMLDTDLoaderHolder) @ref.Get();
                    if (holder != null) {
                        holder.loader = loader;
                        return;
                    }
                }
                xml11DTDLoaders[freeXML11DTDLoaderIndex] = new SoftReference(new XMLDTDLoaderHolder(loader));
            }
            // release an instance of XMLDTDLoader
            else {
                ++freeXML10DTDLoaderIndex;
                if (xml10DTDLoaders.Length == freeXML10DTDLoaderIndex) {
                    // resize size of the DTD loaders
                    xml10DTDLoaderCurrentSize += SIZE;
                    SoftReference [] newarray = new SoftReference[xml10DTDLoaderCurrentSize];
                    Array.Copy(xml10DTDLoaders, 0, newarray, 0, xml10DTDLoaders.Length);
                    xml10DTDLoaders = newarray;
                }
                SoftReference @ref = xml10DTDLoaders[freeXML10DTDLoaderIndex];
                if (@ref != null) {
                    XMLDTDLoaderHolder holder = (XMLDTDLoaderHolder) @ref.Get();
                    if (holder != null) {
                        holder.loader = loader;
                        return;
                    }
                }
                xml10DTDLoaders[freeXML10DTDLoaderIndex] = new SoftReference(new XMLDTDLoaderHolder(loader));
            }
        }

        /// <summary>NON-DOM:  increment document/doctype counter</summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        protected internal virtual int AssignDocumentNumber()
        {
            return ++docAndDoctypeCounter;
        }

        /// <summary>NON-DOM:  increment document/doctype counter</summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        protected internal virtual int AssignDocTypeNumber()
        {
            return ++docAndDoctypeCounter;
        }

        /// <summary>
        /// DOM Level 3 LS CR - Experimental.
        ///
        /// Create a new empty output destination object where
        /// <c>LSOutput.characterStream</c>,
        /// <c>LSOutput.byteStream</c>, <c>LSOutput.systemId</c>,
        /// <c>LSOutput.encoding</c> are null.
        /// </summary>
        /// <returns>The newly created output object.</returns>
        public virtual LSOutput CreateLSOutput()
        {
            return new DOMOutputImpl();
        }

        /// <summary>
        /// A holder for RevalidationHandlers. This allows us to reuse
        /// SoftReferences which haven't yet been cleared by the garbage
        /// collector.
        /// </summary>
        internal sealed class RevalidationHandlerHolder
        {
            internal RevalidationHandlerHolder(RevalidationHandler handler)
            {
                this.handler = handler;
            }

            internal RevalidationHandler handler;
        }

        /// <summary>
        /// A holder for XMLDTDLoaders. This allows us to reuse SoftReferences
        /// which haven't yet been cleared by the garbage collector.
        /// </summary>
        internal sealed class XMLDTDLoaderHolder
        {
            internal XMLDTDLoaderHolder(XMLDTDLoader loader)
            {
                this.loader = loader;
            }

            internal XMLDTDLoader loader;
        }
    }
}
