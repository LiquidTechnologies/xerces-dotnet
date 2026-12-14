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
// (org/apache/xml/serialize/DOMSerializerImpl.java, commit 12a1d295).

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// EXPERIMENTAL: Implemenatation of DOM Level 3 org.w3c.ls.LSSerializer  by delegating serialization
    /// calls to <c>XMLSerializer</c>.
    /// LSSerializer provides an API for serializing (writing) a DOM document out in an
    /// XML document. The XML data is written to an output stream.
    /// During serialization of XML data, namespace fixup is done when possible as
    /// defined in DOM Level 3 Core, Appendix B.
    /// </summary>
    [Obsolete("Obtain an <see cref=\"LSSerializer\"/> through <see cref=\"LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.DOMImplementationLS.CreateLSSerializer\"/>. Since Xerces 2.9.0, the factory has preferred Xalan's <c>org.apache.xml.serializer.dom3.LSSerializerImpl</c> and uses this class as a fallback if it cannot load or instantiate that implementation.")]
    public class DOMSerializerImpl : LSSerializer, DOMConfiguration
    {
        // TODO: When DOM Level 3 goes to REC replace method calls using
        // reflection for: getXmlEncoding, getInputEncoding and getXmlEncoding
        // with regular static calls on the Document object.
        
        // data
        // serializer
        private XMLSerializer serializer;

        // XML 1.1 serializer
        private XML11Serializer xml11Serializer;

        //Recognized parameters
        private DOMStringList fRecognizedParameters;

        /// <summary>
        /// REVISIT: Currently we handle 3 different configurations, would be nice just have one configuration
        /// that has different recognized parameters depending if it is used in Core/LS.
        /// </summary>
        protected internal short features = 0;

        protected internal const short NAMESPACES = 0x1<<0;

        protected internal const short WELLFORMED = 0x1<<1;

        protected internal const short ENTITIES = 0x1<<2;

        protected internal const short CDATA = 0x1<<3;

        protected internal const short SPLITCDATA = 0x1<<4;

        protected internal const short COMMENTS = 0x1<<5;

        protected internal const short DISCARDDEFAULT = 0x1<<6;

        protected internal const short INFOSET = 0x1<<7;

        protected internal const short XMLDECL = 0x1<<8;

        protected internal const short NSDECL = 0x1<<9;

        protected internal const short DOM_ELEMENT_CONTENT_WHITESPACE = 0x1<<10;

        protected internal const short PRETTY_PRINT = 0x1<<11;

        // well-formness checking
        private DOMErrorHandler fErrorHandler = null;

        private readonly DOMErrorImpl fError = new DOMErrorImpl();

        private readonly DOMLocatorImpl fLocator = new DOMLocatorImpl();

        /// <summary>
        /// Constructs a new LSSerializer.
        /// The constructor turns on the namespace support in <c>XMLSerializer</c> and
        /// initializes the following fields: fNSBinder, fLocalNSBinder, fSymbolTable,
        /// fEmptySymbol, fXmlSymbol, fXmlnsSymbol, fNamespaceCounter, fFeatures.
        /// </summary>
        public DOMSerializerImpl()
        {
            // set default features
            features |= NAMESPACES;
            features |= ENTITIES;
            features |= COMMENTS;
            features |= CDATA;
            features |= SPLITCDATA;
            features |= WELLFORMED;
            features |= NSDECL;
            features |= DOM_ELEMENT_CONTENT_WHITESPACE;
            features |= DISCARDDEFAULT;
            features |= XMLDECL;

            serializer = new XMLSerializer();
            InitSerializer(serializer);
        }

        //
        // LSSerializer methods
        //
        public virtual DOMConfiguration DomConfig
        {
            get
            {
                return this;
            }
        }

        /// <summary>
        /// DOM L3-EXPERIMENTAL:
        /// Setter for boolean and object parameters
        /// </summary>
        public virtual void SetParameter(string name, object value)
        {
            if (value is bool) {
                bool state = ((bool?) value).Value;
                if (name.EqualsIgnoreCase(Constants.DOM_INFOSET)){
                    if (state){
                        features &= ~ENTITIES;
                        features &= ~CDATA;
                        features |= NAMESPACES;
                        features |= NSDECL;
                        features |= WELLFORMED;
                        features |= COMMENTS;
                    }
                    // false does not have any effect
                } else if (name.EqualsIgnoreCase(Constants.DOM_XMLDECL)) {
                    features =
                        (short) (state ? features | XMLDECL : features & ~XMLDECL);
                } else if (name.EqualsIgnoreCase(Constants.DOM_NAMESPACES)) {
                    features =
                        (short) (state
                            ? features | NAMESPACES
                            : features & ~NAMESPACES);
                    serializer.fNamespaces = state;
                } else if (name.EqualsIgnoreCase(Constants.DOM_SPLIT_CDATA)) {
                    features =
                        (short) (state
                            ? features | SPLITCDATA
                            : features & ~SPLITCDATA);
                } else if (name.EqualsIgnoreCase(Constants.DOM_DISCARD_DEFAULT_CONTENT)) {
                    features =
                        (short) (state
                            ? features | DISCARDDEFAULT
                            : features & ~DISCARDDEFAULT);
                } else if (name.EqualsIgnoreCase(Constants.DOM_WELLFORMED)) {
                    features =
                        (short) (state
                            ? features | WELLFORMED
                            : features & ~WELLFORMED);
                } else if (name.EqualsIgnoreCase(Constants.DOM_ENTITIES)){
                    features =
                        (short) (state
                            ? features | ENTITIES
                            : features & ~ENTITIES);
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_CDATA_SECTIONS)){
                    features =
                        (short) (state
                            ? features | CDATA
                            : features & ~CDATA);
                            }
                else if (name.EqualsIgnoreCase(Constants.DOM_COMMENTS)){
                    features =
                         (short) (state
                             ? features | COMMENTS
                             : features & ~COMMENTS);
                } else if (name.EqualsIgnoreCase(Constants.DOM_FORMAT_PRETTY_PRINT)) {
                    features =
                         (short) (state
                             ? features | PRETTY_PRINT
                             : features & ~PRETTY_PRINT);
                }
                    else if (name.EqualsIgnoreCase(Constants.DOM_CANONICAL_FORM)
                        || name.EqualsIgnoreCase(Constants.DOM_VALIDATE_IF_SCHEMA)
                        || name.EqualsIgnoreCase(Constants.DOM_VALIDATE)
                        || name.EqualsIgnoreCase(Constants.DOM_CHECK_CHAR_NORMALIZATION)
                        || name.EqualsIgnoreCase(Constants.DOM_DATATYPE_NORMALIZATION)
                        || name.EqualsIgnoreCase(Constants.DOM_NORMALIZE_CHARACTERS)) {
                    // true is not supported
                    if (state) {
                        string msg =
                            DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN,
                                "FEATURE_NOT_SUPPORTED",
                                new object[] { name });
                        throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                    }
                }else if (
                name.EqualsIgnoreCase(Constants.DOM_NAMESPACE_DECLARATIONS)) {
                    //namespace-declaration has effect only if namespaces is true
                    features =
                        (short) (state
                            ? features | NSDECL
                            : features & ~NSDECL);
                    serializer.fNamespacePrefixes = state;
                } else if (name.EqualsIgnoreCase(Constants.DOM_ELEMENT_CONTENT_WHITESPACE)
                        || name.EqualsIgnoreCase(Constants.DOM_IGNORE_UNKNOWN_CHARACTER_DENORMALIZATIONS)) {
                    // false is not supported
                    if (!state) {
                        string msg =
                            DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN,
                                "FEATURE_NOT_SUPPORTED",
                                new object[] { name });
                        throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                    }
                } else {
                    string msg =
                        DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "FEATURE_NOT_FOUND",
                            new object[] { name });
                    throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
                }
            } else if (name.EqualsIgnoreCase(Constants.DOM_ERROR_HANDLER)) {
                if (value == null || value is DOMErrorHandler) {
                    fErrorHandler = (DOMErrorHandler)value;
                } else {
                    string msg =
                        DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "TYPE_MISMATCH_ERR",
                            new object[] { name });
                    throw new DOMException(DOMException.TYPE_MISMATCH_ERR, msg);
                }
            } else if (
                name.EqualsIgnoreCase(Constants.DOM_RESOURCE_RESOLVER)
                    || name.EqualsIgnoreCase(Constants.DOM_SCHEMA_LOCATION)
                    || name.EqualsIgnoreCase(Constants.DOM_SCHEMA_TYPE)
                    && value != null) {
                string msg =
                    DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "FEATURE_NOT_SUPPORTED",
                        new object[] { name });
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
            } else {
                string msg =
                    DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "FEATURE_NOT_FOUND",
                        new object[] { name });
                throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
            }
        }

        /// <summary>
        /// DOM L3-EXPERIMENTAL:
        /// Check if parameter can be set
        /// </summary>
        public virtual bool CanSetParameter(string name, object state)
        {
            if (state == null){
                return true;
            }

            if (state is bool){
                bool value = ((bool?)state).Value;
                if (name.EqualsIgnoreCase(Constants.DOM_NAMESPACES)
                || name.EqualsIgnoreCase(Constants.DOM_SPLIT_CDATA)
                || name.EqualsIgnoreCase(Constants.DOM_DISCARD_DEFAULT_CONTENT)
                || name.EqualsIgnoreCase(Constants.DOM_XMLDECL)
                || name.EqualsIgnoreCase(Constants.DOM_WELLFORMED)
                || name.EqualsIgnoreCase(Constants.DOM_INFOSET)
                || name.EqualsIgnoreCase(Constants.DOM_ENTITIES)
                || name.EqualsIgnoreCase(Constants.DOM_CDATA_SECTIONS)
                || name.EqualsIgnoreCase(Constants.DOM_COMMENTS)
                || name.EqualsIgnoreCase(Constants.DOM_FORMAT_PRETTY_PRINT)
                || name.EqualsIgnoreCase(Constants.DOM_NAMESPACE_DECLARATIONS)){
                    // both values supported
                    return true;
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_CANONICAL_FORM)
                    || name.EqualsIgnoreCase(Constants.DOM_VALIDATE_IF_SCHEMA)
                    || name.EqualsIgnoreCase(Constants.DOM_VALIDATE)
                    || name.EqualsIgnoreCase(Constants.DOM_CHECK_CHAR_NORMALIZATION)
                    || name.EqualsIgnoreCase(Constants.DOM_DATATYPE_NORMALIZATION)
                    || name.EqualsIgnoreCase(Constants.DOM_NORMALIZE_CHARACTERS)) {
                    // true is not supported
                    return !value;
                }
                else if (name.EqualsIgnoreCase(Constants.DOM_ELEMENT_CONTENT_WHITESPACE)
                        || name.EqualsIgnoreCase(Constants.DOM_IGNORE_UNKNOWN_CHARACTER_DENORMALIZATIONS)) {
                    // false is not supported
                    return value;
                        }
            }
            else if (name.EqualsIgnoreCase(Constants.DOM_ERROR_HANDLER) &&
                    state == null || state is DOMErrorHandler){
                return true;
            }
            return false;
        }

        /// <summary>
        /// DOM Level 3 Core CR - Experimental.
        ///
        ///  The list of the parameters supported by this
        /// <c>DOMConfiguration</c> object and for which at least one value
        /// can be set by the application. Note that this list can also contain
        /// parameter names defined outside this specification.
        /// </summary>
        public virtual DOMStringList ParameterNames
        {
            get
            {

                if (fRecognizedParameters == null){
                    List<string> parameters = new();

                    //Add DOM recognized parameters
                    //REVISIT: Would have been nice to have a list of
                    //recognized parameters.
                    parameters.Add(Constants.DOM_NAMESPACES);
                    parameters.Add(Constants.DOM_SPLIT_CDATA);
                    parameters.Add(Constants.DOM_DISCARD_DEFAULT_CONTENT);
                    parameters.Add(Constants.DOM_XMLDECL);
                    parameters.Add(Constants.DOM_CANONICAL_FORM);
                    parameters.Add(Constants.DOM_VALIDATE_IF_SCHEMA);
                    parameters.Add(Constants.DOM_VALIDATE);
                    parameters.Add(Constants.DOM_CHECK_CHAR_NORMALIZATION);
                    parameters.Add(Constants.DOM_DATATYPE_NORMALIZATION);
                    parameters.Add(Constants.DOM_FORMAT_PRETTY_PRINT);
                    parameters.Add(Constants.DOM_NORMALIZE_CHARACTERS);
                    parameters.Add(Constants.DOM_WELLFORMED);
                    parameters.Add(Constants.DOM_INFOSET);
                    parameters.Add(Constants.DOM_NAMESPACE_DECLARATIONS);
                    parameters.Add(Constants.DOM_ELEMENT_CONTENT_WHITESPACE);
                    parameters.Add(Constants.DOM_ENTITIES);
                    parameters.Add(Constants.DOM_CDATA_SECTIONS);
                    parameters.Add(Constants.DOM_COMMENTS);
                    parameters.Add(Constants.DOM_IGNORE_UNKNOWN_CHARACTER_DENORMALIZATIONS);
                    parameters.Add(Constants.DOM_ERROR_HANDLER);
                    //parameters.add(Constants.DOM_SCHEMA_LOCATION);
                    //parameters.add(Constants.DOM_SCHEMA_TYPE);

                    //Add recognized xerces features and properties

                    fRecognizedParameters = new DOMStringListImpl(parameters);

                }

                return fRecognizedParameters;
            }
        }

        /// <summary>
        /// DOM L3-EXPERIMENTAL:
        /// Getter for boolean and object parameters
        /// </summary>
        public virtual object GetParameter(string name)
        {
            if (name.EqualsIgnoreCase(Constants.DOM_COMMENTS)) {
                return ((features & COMMENTS) != 0) ? true : false;
            } else if (name.EqualsIgnoreCase(Constants.DOM_NAMESPACES)) {
                return (features & NAMESPACES) != 0 ? true : false;
            } else if (name.EqualsIgnoreCase(Constants.DOM_XMLDECL)) {
                return (features & XMLDECL) != 0 ? true : false;
            } else if (name.EqualsIgnoreCase(Constants.DOM_CDATA_SECTIONS)) {
                return (features & CDATA) != 0 ? true : false;
            } else if (name.EqualsIgnoreCase(Constants.DOM_ENTITIES)) {
                return (features & ENTITIES) != 0 ? true : false;
            } else if (name.EqualsIgnoreCase(Constants.DOM_SPLIT_CDATA)) {
                return (features & SPLITCDATA) != 0 ? true : false;
            } else if (name.EqualsIgnoreCase(Constants.DOM_WELLFORMED)) {
                return (features & WELLFORMED) != 0 ? true : false;
            } else if (name.EqualsIgnoreCase(Constants.DOM_NAMESPACE_DECLARATIONS)) {
                return (features & NSDECL) != 0 ? true : false;
            } else if (name.EqualsIgnoreCase(Constants.DOM_ELEMENT_CONTENT_WHITESPACE) ||
                       name.EqualsIgnoreCase(Constants.DOM_IGNORE_UNKNOWN_CHARACTER_DENORMALIZATIONS)) {
                return true;
            }else if (name.EqualsIgnoreCase(Constants.DOM_DISCARD_DEFAULT_CONTENT)){
                return ((features & DISCARDDEFAULT)!=0)?true:false;
            }else if (name.EqualsIgnoreCase(Constants.DOM_FORMAT_PRETTY_PRINT)){
              return ((features & PRETTY_PRINT)!=0)?true:false;
            }else if (name.EqualsIgnoreCase(Constants.DOM_INFOSET)){
                if ((features & ENTITIES) == 0 &&
                     (features & CDATA) == 0 &&
                     (features & NAMESPACES) != 0 &&
                     (features & NSDECL) != 0 &&
                     (features & WELLFORMED) != 0 &&
                     (features & COMMENTS) != 0) {
                         return true;
                     }
                     return false;
            } else if (name.EqualsIgnoreCase(Constants.DOM_NORMALIZE_CHARACTERS)
                    || name.EqualsIgnoreCase(Constants.DOM_CANONICAL_FORM)
                    || name.EqualsIgnoreCase(Constants.DOM_VALIDATE_IF_SCHEMA)
                    || name.EqualsIgnoreCase(Constants.DOM_CHECK_CHAR_NORMALIZATION)
                    || name.EqualsIgnoreCase(Constants.DOM_VALIDATE)
                    || name.EqualsIgnoreCase(Constants.DOM_VALIDATE_IF_SCHEMA)
                    || name.EqualsIgnoreCase(Constants.DOM_DATATYPE_NORMALIZATION)) {
                return false;
            } else if (name.EqualsIgnoreCase(Constants.DOM_ERROR_HANDLER)) {
                return fErrorHandler;
            } else if (
                name.EqualsIgnoreCase(Constants.DOM_RESOURCE_RESOLVER)
                    || name.EqualsIgnoreCase(Constants.DOM_SCHEMA_LOCATION)
                    || name.EqualsIgnoreCase(Constants.DOM_SCHEMA_TYPE)) {
                string msg =
                    DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "FEATURE_NOT_SUPPORTED",
                        new object[] { name });
                throw new DOMException(DOMException.NOT_SUPPORTED_ERR, msg);
            } else {
                string msg =
                    DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.DOM_DOMAIN,
                        "FEATURE_NOT_FOUND",
                        new object[] { name });
                throw new DOMException(DOMException.NOT_FOUND_ERR, msg);
            }
        }

        /// <summary>
        /// DOM L3 EXPERIMENTAL:
        ///  Serialize the specified node as described above in the description of
        /// <c>LSSerializer</c>. The result of serializing the node is
        /// returned as a string. Writing a Document or Entity node produces a
        /// serialized form that is well-formed XML. Writing other node types
        /// produces a fragment of text in a form that is not fully defined by
        /// this document, but that should be useful to a human for debugging or
        /// diagnostic purposes.
        /// </summary>
        /// <param name="wnode">the node to be written</param>
        /// <returns>returns the serialized data</returns>
        /// <exception cref="DOMException">
        /// DOMSTRING_SIZE_ERR: The resulting string is too long to fit in a
        ///   <c>DOMString</c>.
        /// </exception>
        /// <exception cref="LSException">
        /// SERIALIZE_ERR: Unable to serialize the node.  DOM applications should
        ///    attach a <c>DOMErrorHandler</c> using the parameter
        ///    &quot;<i>error-handler</i>&quot; to get details on error.
        /// </exception>
        public virtual string WriteToString(Node wnode)
        {
            // determine which serializer to use:
            XMLSerializer ser = null;
            string ver = _getXmlVersion(wnode);
            if (ver != null && ver.Equals("1.1", StringComparison.Ordinal)) {
                if(xml11Serializer == null) {
                    xml11Serializer = new XML11Serializer();
                    InitSerializer(xml11Serializer);
                }
                // copy setting from "main" serializer to XML 1.1 serializer
                CopySettings(serializer, xml11Serializer);
                ser = xml11Serializer;
            }
            else {
                ser = serializer;
            }

            StringWriter destination = new StringWriter();
            try {
                PrepareForSerialization(ser, wnode);
                ser._format.Encoding = "UTF-16";
                ser.SetOutputCharStream(destination);
                if (wnode.NodeType == NodeConstants.DOCUMENT_NODE) {
                    ser.Serialize((Document)wnode);
                }
                else if (wnode.NodeType == NodeConstants.DOCUMENT_FRAGMENT_NODE) {
                    ser.Serialize((DocumentFragment)wnode);
                }
                else if (wnode.NodeType == NodeConstants.ELEMENT_NODE) {
                    ser.Serialize((Element)wnode);
                }
                else {
                    string msg = DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.SERIALIZER_DOMAIN,
                        "unable-to-serialize-node", null);
                    if (ser.fDOMErrorHandler != null) {
                        DOMErrorImpl error = new DOMErrorImpl();
                        error.fType = "unable-to-serialize-node";
                        error.fMessage = msg;
                        error.fSeverity = DOMErrorConstants.SEVERITY_FATAL_ERROR;
                        ser.fDOMErrorHandler.HandleError(error);
                    }
                    throw new LSException(LSException.SERIALIZE_ERR, msg);
                }
            }
            catch (LSException) {
                // Rethrow LSException.
                throw;
            }
            catch (Exception e) {
                if (e == DOMNormalizer.abort){
                    // stopped at user request
                    return null;
                }
                throw (LSException) DOMUtil.CreateLSException(LSException.SERIALIZE_ERR, e);
            }
            // PORT: Java catch for checked exceptions; RuntimeException maps to Exception, so the clause above covers it.
            finally {
                ser.ClearDocumentState();
            }
            return destination.ToString();
        }

        /// <summary>
        /// DOM L3 EXPERIMENTAL:
        /// The end-of-line sequence of characters to be used in the XML being
        /// written out. The only permitted values are these:
        /// <dl>
        /// <dt><c>null</c></dt>
        /// <dd>
        /// Use a default end-of-line sequence. DOM implementations should choose
        /// the default to match the usual convention for text files in the
        /// environment being used. Implementations must choose a default
        /// sequence that matches one of those allowed by  2.11 "End-of-Line
        /// Handling". </dd>
        /// <dt>CR</dt>
        /// <dd>The carriage-return character (#xD).</dd>
        /// <dt>CR-LF</dt>
        /// <dd> The
        /// carriage-return and line-feed characters (#xD #xA). </dd>
        /// <dt>LF</dt>
        /// <dd> The line-feed
        /// character (#xA). </dd>
        /// </dl>
        /// <br>The default value for this attribute is <c>null</c>.
        /// </summary>
        public virtual string NewLine
        {
            get
            {
                return serializer._format.LineSeparator;
            }
            // <summary>
            // DOM L3 EXPERIMENTAL:
            // The end-of-line sequence of characters to be used in the XML being
            // written out. The only permitted values are these:
            // <dl>
            // <dt><c>null</c></dt>
            // <dd>
            // Use a default end-of-line sequence. DOM implementations should choose
            // the default to match the usual convention for text files in the
            // environment being used. Implementations must choose a default
            // sequence that matches one of those allowed by  2.11 "End-of-Line
            // Handling". </dd>
            // <dt>CR</dt>
            // <dd>The carriage-return character (#xD).</dd>
            // <dt>CR-LF</dt>
            // <dd> The
            // carriage-return and line-feed characters (#xD #xA). </dd>
            // <dt>LF</dt>
            // <dd> The line-feed
            // character (#xA). </dd>
            // </dl>
            // <br>The default value for this attribute is <c>null</c>.
            // </summary>
            set
            {
                serializer._format.LineSeparator = value;
            }
        }

        /// <summary>
        /// When the application provides a filter, the serializer will call out
        /// to the filter before serializing each Node. Attribute nodes are never
        /// passed to the filter. The filter implementation can choose to remove
        /// the node from the stream or to terminate the serialization early.
        /// </summary>
        public virtual LSSerializerFilter Filter
        {
            get
            {
                return serializer.fDOMFilter;
            }
            // <summary>
            // When the application provides a filter, the serializer will call out
            // to the filter before serializing each Node. Attribute nodes are never
            // passed to the filter. The filter implementation can choose to remove
            // the node from the stream or to terminate the serialization early.
            // </summary>
            set
            {
                serializer.fDOMFilter = value;
            }
        }

        // this initializes a newly-created serializer
        private void InitSerializer(XMLSerializer ser)
        {
            ser.fNSBinder = new NamespaceSupport();
            ser.fLocalNSBinder = new NamespaceSupport();
            ser.fSymbolTable = new SymbolTable();
        }

        // copies all settings that could have been modified
        // by calls to LSSerializer methods from one serializer to another.
        // IMPORTANT:  if new methods are implemented or more settings of
        // the serializer are made alterable, this must be
        // reflected in this method!
        private void CopySettings(XMLSerializer src, XMLSerializer dest)
        {
            dest.fDOMErrorHandler = fErrorHandler;
            dest._format.Encoding = src._format.Encoding;
            dest._format.LineSeparator = src._format.LineSeparator;
            dest.fDOMFilter = src.fDOMFilter;
        }

        //copysettings
        /// <summary>
        /// Serialize the specified node as described above in the general
        /// description of the <c>LSSerializer</c> interface. The output
        /// is written to the supplied <c>LSOutput</c>.
        /// <br> When writing to a <c>LSOutput</c>, the encoding is found by
        /// looking at the encoding information that is reachable through the
        /// <c>LSOutput</c> and the item to be written (or its owner
        /// document) in this order:
        /// <ol>
        /// <li> <c>LSOutput.encoding</c>,
        /// </li>
        /// <li>
        /// <c>Document.actualEncoding</c>,
        /// </li>
        /// <li>
        /// <c>Document.xmlEncoding</c>.
        /// </li>
        /// </ol>
        /// <br> If no encoding is reachable through the above properties, a
        /// default encoding of "UTF-8" will be used.
        /// <br> If the specified encoding is not supported an
        /// "unsupported-encoding" error is raised.
        /// <br> If no output is specified in the <c>LSOutput</c>, a
        /// "no-output-specified" error is raised.
        /// </summary>
        /// <param name="node">the node to serialize</param>
        /// <param name="destination">the destination for the serialized DOM</param>
        /// <returns>
        /// <c>true</c> if <c>node</c> was successfully serialized
        ///    and <c>false</c> in case the node couldn't be serialized
        /// </returns>
        /// <exception cref="LSException">SERIALIZE_ERR: if unable to serialize the node</exception>
        public virtual bool Write(Node node, LSOutput destination)
        {

            if (node == null)
                return false;

            XMLSerializer ser = null;
            string ver = _getXmlVersion(node);
            //determine which serializer to use:
            if (ver != null && ver.Equals("1.1", StringComparison.Ordinal)) {
                if (xml11Serializer == null) {
                    xml11Serializer = new XML11Serializer();
                    InitSerializer(xml11Serializer);
                }
                //copy setting from "main" serializer to XML 1.1 serializer
                CopySettings(serializer, xml11Serializer);
                ser = xml11Serializer;
            }
            else {
                ser = serializer;
            }

            string encoding = null;
            if ((encoding = destination.Encoding) == null) {
                encoding = _getInputEncoding(node);
                if (encoding == null) {
                    encoding = _getXmlEncoding(node);
                    if (encoding == null) {
                        encoding = "UTF-8";
                    }
                }
            }
            try {
                PrepareForSerialization(ser, node);
                ser._format.Encoding = encoding;
                Stream outputStream = destination.ByteStream;
                TextWriter writer = destination.CharacterStream;
                string uri =  destination.SystemId;
                if (writer == null) {
                    if (outputStream == null) {
                        if (uri == null) {
                            string msg = DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.SERIALIZER_DOMAIN,
                                "no-output-specified", null);
                            if (ser.fDOMErrorHandler != null) {
                                DOMErrorImpl error = new DOMErrorImpl();
                                error.fType = "no-output-specified";
                                error.fMessage = msg;
                                error.fSeverity = DOMErrorConstants.SEVERITY_FATAL_ERROR;
                                ser.fDOMErrorHandler.HandleError(error);
                            }
                            throw new LSException(LSException.SERIALIZE_ERR, msg);
                        }
                        else {
                            ser.SetOutputByteStream(XMLEntityManager.CreateOutputStream(uri));
                        }
                    }
                    else {
                        // byte stream was specified
                        ser.SetOutputByteStream(outputStream);
                    }
                }
                else {
                    // character stream is specified
                    ser.SetOutputCharStream(writer);
                }

                if (node.NodeType == NodeConstants.DOCUMENT_NODE)
                    ser.Serialize((Document) node);
                else if (node.NodeType == NodeConstants.DOCUMENT_FRAGMENT_NODE)
                    ser.Serialize((DocumentFragment) node);
                else if (node.NodeType == NodeConstants.ELEMENT_NODE)
                    ser.Serialize((Element) node);
                else
                    return false;
            }
            catch( ArgumentException ue) {
                if (ser.fDOMErrorHandler != null) {
                    DOMErrorImpl error = new DOMErrorImpl();
                    error.fException = ue;
                    error.fType = "unsupported-encoding";
                    error.fMessage = ue.Message;
                    error.fSeverity = DOMErrorConstants.SEVERITY_FATAL_ERROR;
                    ser.fDOMErrorHandler.HandleError(error);
                }
                throw new LSException(LSException.SERIALIZE_ERR,
                    DOMMessageFormatter.FormatMessage(
                        DOMMessageFormatter.SERIALIZER_DOMAIN,
                        "unsupported-encoding", null));
                //return false;
            }
            catch (LSException) {
                // Rethrow LSException.
                throw;
            }
            catch (Exception e) {
                if (e == DOMNormalizer.abort){
                    // stopped at user request
                    return false;
                }
                throw (LSException) DOMUtil.CreateLSException(LSException.SERIALIZE_ERR, e);
            }
            // PORT: Java catch for checked exceptions; RuntimeException maps to Exception, so the clause above covers it.
            finally {
                ser.ClearDocumentState();
            }
            return true;
        }

        //write
        /// <summary>
        /// Serialize the specified node as described above in the general
        /// description of the <c>LSSerializer</c> interface. The output
        /// is written to the supplied URI.
        /// <br> When writing to a URI, the encoding is found by looking at the
        /// encoding information that is reachable through the item to be written
        /// (or its owner document) in this order:
        /// <ol>
        /// <li>
        /// <c>Document.inputEncoding</c>,
        /// </li>
        /// <li>
        /// <c>Document.xmlEncoding</c>.
        /// </li>
        /// </ol>
        /// <br> If no encoding is reachable through the above properties, a
        /// default encoding of "UTF-8" will be used.
        /// <br> If the specified encoding is not supported an
        /// "unsupported-encoding" error is raised.
        /// </summary>
        /// <param name="node">the node to serialize</param>
        /// <param name="URI">the URI to write to</param>
        /// <returns>
        /// <c>true</c> if <c>node</c> was successfully serialized
        ///    and <c>false</c> in case the node couldn't be serialized
        /// </returns>
        /// <exception cref="LSException">SERIALIZE_ERR: if unable to serialize the node</exception>
        public virtual bool WriteToURI(Node node, string URI)
        {
            if (node == null){
                return false;
            }

            XMLSerializer ser = null;
            string ver = _getXmlVersion(node);

            if (ver != null && ver.Equals("1.1", StringComparison.Ordinal)) {
                if (xml11Serializer == null) {
                    xml11Serializer = new XML11Serializer();
                    InitSerializer(xml11Serializer);
                }
                // copy setting from "main" serializer to XML 1.1 serializer
                CopySettings(serializer, xml11Serializer);
                ser = xml11Serializer;
            }
            else {
                ser = serializer;
            }

            string encoding = _getInputEncoding(node);
            if (encoding == null) {
                encoding = _getXmlEncoding(node);
                if (encoding == null) {
                    encoding = "UTF-8";
                }
            }

            try {
                PrepareForSerialization(ser, node);
                ser._format.Encoding = encoding;
                ser.SetOutputByteStream(XMLEntityManager.CreateOutputStream(URI));

                if (node.NodeType == NodeConstants.DOCUMENT_NODE)
                    ser.Serialize((Document) node);
                else if (node.NodeType == NodeConstants.DOCUMENT_FRAGMENT_NODE)
                    ser.Serialize((DocumentFragment) node);
                else if (node.NodeType == NodeConstants.ELEMENT_NODE)
                    ser.Serialize((Element) node);
                else
                    return false;
            }
            catch (LSException) {
                // Rethrow LSException.
                throw;
            }
            catch (Exception e) {
                if (e == DOMNormalizer.abort){
                    // stopped at user request
                    return false;
                }
                throw (LSException) DOMUtil.CreateLSException(LSException.SERIALIZE_ERR, e);
            }
            // PORT: Java catch for checked exceptions; RuntimeException maps to Exception, so the clause above covers it.
            finally {
                ser.ClearDocumentState();
            }
            return true;
        }

        //writeURI
        
        
        //
        //  Private methods
        //
        private void PrepareForSerialization(XMLSerializer ser, Node node)
        {
            ser.Reset();
            ser.features = features;
            ser.fDOMErrorHandler = fErrorHandler;
            ser.fNamespaces = (features & NAMESPACES) != 0;
            ser.fNamespacePrefixes = (features & NSDECL) != 0;
            ser._format.Indenting = (features & PRETTY_PRINT) != 0;
            ser._format.OmitComments = (features & COMMENTS)==0;
            ser._format.OmitXMLDeclaration = (features & XMLDECL) == 0;

            if ((features & WELLFORMED) != 0) {
                // REVISIT: this is inefficient implementation of well-formness. Instead, we should check
                // well-formness as we serialize the tree
                Node next, root;
                root = node;
                // PORT: Java looks up a method named "isXMLVersionChanged()" (parentheses included) by
                // reflection; no such method exists, so the lookup always fails and verifyNames stays true.
                bool verifyNames = true;
                if (node.FirstChild != null) {
                    while (node != null) {
                        Verify(node, verifyNames, false);
                        // Move down to first child
                        next = node.FirstChild;
                        // No child nodes, so walk tree
                        while (next == null) {
                          // Move to sibling if possible.
                          next = node.NextSibling;
                          if (next == null) {
                              node = node.ParentNode;
                              if (root == node){
                                  next = null;
                                  break;
                              }
                              next = node.NextSibling;
                          }
                        }
                        node = next;
                    }
                }
                else {
                    Verify(node, verifyNames, false);
                }
            }
        }

        private void Verify(Node node, bool verifyNames, bool xml11Version)
        {

            int type = node.NodeType;
            fLocator.fRelatedNode = node;
            bool wellformed;
            switch (type) {
                case NodeConstants.DOCUMENT_NODE:{
                    break;
                }
                case NodeConstants.DOCUMENT_TYPE_NODE:{
                    break;
                }
                case NodeConstants.ELEMENT_NODE:{
                    if (verifyNames){
                        if((features & NAMESPACES) != 0){
                            wellformed = CoreDocumentImpl.IsValidQName(node.Prefix , node.LocalName, xml11Version) ;
                        }
                        else{
                            wellformed = CoreDocumentImpl.IsXMLName(node.NodeName , xml11Version);
                        }
                        if (!wellformed){
                            if (fErrorHandler != null) {
                                string msg = DOMMessageFormatter.FormatMessage(
                                        DOMMessageFormatter.DOM_DOMAIN,
                                        "wf-invalid-character-in-node-name",
                                        new object[]{"Element", node.NodeName});
                                DOMNormalizer.ReportDOMError(fErrorHandler, fError, fLocator, msg, DOMErrorConstants.SEVERITY_FATAL_ERROR,
                                "wf-invalid-character-in-node-name");
                            }
                        }
                    }

                    NamedNodeMap attributes = (node.HasAttributes()) ? node.Attributes : null;
                    if (attributes != null) {
                        for (int i = 0; i < attributes.Length; ++i) {
                            Attr attr = (Attr) attributes.Item(i);
                            fLocator.fRelatedNode = attr;
                            DOMNormalizer.IsAttrValueWF( fErrorHandler, fError, fLocator,
                                          attributes, attr, attr.Value, xml11Version);
                            if (verifyNames) {
                                wellformed = CoreDocumentImpl.IsXMLName( attr.NodeName, xml11Version);
                                if (!wellformed) {
                                        string msg =
                                            DOMMessageFormatter.FormatMessage(
                                                DOMMessageFormatter.DOM_DOMAIN,
                                                "wf-invalid-character-in-node-name",
                                                new object[] { "Attr", node.NodeName});
                                        DOMNormalizer.ReportDOMError( fErrorHandler, fError, fLocator, msg, DOMErrorConstants.SEVERITY_FATAL_ERROR,
                                            "wf-invalid-character-in-node-name");
                                }
                            }
                        }

                    }

                    break;
                }

            case NodeConstants.COMMENT_NODE: {
                // only verify well-formness if comments included in the tree
                if ((features & COMMENTS) != 0)
                    DOMNormalizer.IsCommentWF(fErrorHandler, fError, fLocator, ((Comment)node).Data, xml11Version);
                break;
            }
            case NodeConstants.ENTITY_REFERENCE_NODE: {
                // only if entity is preserved in the tree
                if (verifyNames && (features & ENTITIES) != 0){
                    CoreDocumentImpl.IsXMLName(node.NodeName , xml11Version);
                }
                break;

            }
            case NodeConstants.CDATA_SECTION_NODE: {
                // verify content
                DOMNormalizer.IsXMLCharWF(fErrorHandler, fError, fLocator, node.NodeValue, xml11Version);
                // the ]]> string will be checked during serialization
                break;
            }
            case NodeConstants.TEXT_NODE:{
                DOMNormalizer.IsXMLCharWF(fErrorHandler, fError, fLocator, node.NodeValue, xml11Version);
                break;
            }
            case NodeConstants.PROCESSING_INSTRUCTION_NODE:{
                ProcessingInstruction pinode = (ProcessingInstruction)node ;
                string target = pinode.Target;
                if (verifyNames) {
                    if (xml11Version) {
                        wellformed = XML11Char.IsXML11ValidName(target);
                    } else {
                        wellformed = XMLChar.IsValidName(target);
                    }

                    if (!wellformed) {
                        string msg =
                            DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN,
                                "wf-invalid-character-in-node-name",
                                new object[] { "Element", node.NodeName});
                        DOMNormalizer.ReportDOMError(
                            fErrorHandler,
                            fError,
                            fLocator,
                            msg,
                            DOMErrorConstants.SEVERITY_FATAL_ERROR,
                            "wf-invalid-character-in-node-name");
                    }
                }
                DOMNormalizer.IsXMLCharWF(fErrorHandler, fError, fLocator, pinode.Data, xml11Version);
                break;
            }
            }
            fLocator.fRelatedNode = null;
        }

        private string _getXmlVersion(Node node)
        {
            Document doc = (node.NodeType == NodeConstants.DOCUMENT_NODE) ?
                    (Document) node : node.OwnerDocument;
            // PORT: Java calls Document.getXmlVersion() by reflection (DOM Level 2 documents lack it).
            if (doc != null) {
                return doc.XmlVersion;
            }
            return null;
        }

        private string _getInputEncoding(Node node)
        {
            Document doc = (node.NodeType == NodeConstants.DOCUMENT_NODE) ?
                    (Document) node : node.OwnerDocument;
            // PORT: Java calls Document.getInputEncoding() by reflection (DOM Level 2 documents lack it).
            if (doc != null) {
                return doc.InputEncoding;
            }
            return null;
        }

        private string _getXmlEncoding(Node node)
        {
            Document doc = (node.NodeType == NodeConstants.DOCUMENT_NODE) ?
                    (Document) node : node.OwnerDocument;
            // PORT: Java calls Document.getXmlEncoding() by reflection (DOM Level 2 documents lack it).
            if (doc != null) {
                return doc.XmlEncoding;
            }
            return null;
        }
    }
}
