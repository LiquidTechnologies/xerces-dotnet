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
// (org/apache/xerces/impl/dtd/XMLNSDTDValidator.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    /// <summary>
    /// The DTD validator. The validator implements a document
    /// filter: receiving document events from the scanner; validating
    /// the content and structure; augmenting the InfoSet, if applicable;
    /// and notifying the parser of the information resulting from the
    /// validation process.
    ///  Formerly, this component also handled DTD events and grammar construction.
    /// To facilitate the development of a meaningful DTD grammar caching/preparsing
    /// framework, this functionality has been moved into the XMLDTDLoader
    /// class.  Therefore, this class no longer implements the DTDFilter
    /// or DTDContentModelFilter interfaces.
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://xml.org/sax/features/namespaces</li>
    ///  <li>http://xml.org/sax/features/validation</li>
    ///  <li>http://apache.org/xml/features/validation/dynamic</li>
    ///  <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///  <li>http://apache.org/xml/properties/internal/grammar-pool</li>
    ///  <li>http://apache.org/xml/properties/internal/datatype-validator-factory</li>
    /// </ul>
    /// </summary>
    public class XMLNSDTDValidator : XMLDTDValidator
    {
        /// <summary>Attribute QName.</summary>
        private readonly QName fAttributeQName = new QName();

        /// <summary>Bind namespaces</summary>
        protected internal sealed override void StartNamespaceScope(QName element, XMLAttributes attributes, Augmentations augs)
        {

            // add new namespace context
            fNamespaceContext.PushContext();

            if (element.prefix == XMLSymbols.PREFIX_XMLNS) {
                fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                           "ElementXMLNSPrefix",
                                           new object[]{element.rawname},
                                           XMLErrorReporter.SEVERITY_FATAL_ERROR);
            }

            // search for new namespace bindings
            int length = attributes.Length;
            for (int i = 0; i < length; i++) {
                string localpart = attributes.GetLocalName(i);
                string prefix1 = attributes.GetPrefix(i);
                // when it's of form xmlns="..." or xmlns:prefix1="...",
                // it's a namespace declaration. but prefix1:xmlns="..." isn't.
                if (prefix1 == XMLSymbols.PREFIX_XMLNS ||
                    prefix1 == XMLSymbols.EMPTY_STRING && localpart == XMLSymbols.PREFIX_XMLNS) {

                    // get the internalized value of this attribute
                    string uri = fSymbolTable.AddSymbol(attributes.GetValue(i));

                    // 1. "xmlns" can't be bound to any namespace
                    if (prefix1 == XMLSymbols.PREFIX_XMLNS && localpart == XMLSymbols.PREFIX_XMLNS) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                   "CantBindXMLNS",
                                                   new object[]{attributes.GetQName(i)},
                                                   XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    }

                    // 2. the namespace for "xmlns" can't be bound to any prefix1
                    if (uri == NamespaceContextConstants.XMLNS_URI) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                   "CantBindXMLNS",
                                                   new object[]{attributes.GetQName(i)},
                                                   XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    }

                    // 3. "xml" can't be bound to any other namespace than it's own
                    if (localpart == XMLSymbols.PREFIX_XML) {
                        if (uri != NamespaceContextConstants.XML_URI) {
                            fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                       "CantBindXML",
                                                       new object[]{attributes.GetQName(i)},
                                                       XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        }
                    }
                    // 4. the namespace for "xml" can't be bound to any other prefix1
                    else {
                        if (uri ==NamespaceContextConstants.XML_URI) {
                            fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                       "CantBindXML",
                                                       new object[]{attributes.GetQName(i)},
                                                       XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        }
                    }

                    prefix1 = localpart != XMLSymbols.PREFIX_XMLNS ? localpart : XMLSymbols.EMPTY_STRING;

                    // http://www.w3.org/TR/1999/REC-xml-names-19990114/#dt-prefix1
                    // We should only report an error if there is a prefix1,
                    // that is, the local part is not "xmlns". -SG
                    if (uri == XMLSymbols.EMPTY_STRING && localpart != XMLSymbols.PREFIX_XMLNS) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                   "EmptyPrefixedAttName",
                                                   new object[]{attributes.GetQName(i)},
                                                   XMLErrorReporter.SEVERITY_FATAL_ERROR);
                        continue;
                    }

                    // declare prefix1 in context
                    fNamespaceContext.DeclarePrefix(prefix1, uri.Length != 0 ? uri : null);
                }
            }

            // bind the element
            string prefix = element.prefix != null
                          ? element.prefix : XMLSymbols.EMPTY_STRING;
            element.uri = fNamespaceContext.GetURI(prefix);
            if (element.prefix == null && element.uri != null) {
                element.prefix = XMLSymbols.EMPTY_STRING;
            }
            if (element.prefix != null && element.uri == null) {
                fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                           "ElementPrefixUnbound",
                                           new object[]{element.prefix, element.rawname},
                                           XMLErrorReporter.SEVERITY_FATAL_ERROR);
            }

            // bind the attributes
            for (int i = 0; i < length; i++) {
                attributes.GetName(i, fAttributeQName);
                string aprefix = fAttributeQName.prefix != null
                               ? fAttributeQName.prefix : XMLSymbols.EMPTY_STRING;
                string arawname = fAttributeQName.rawname;
                if (arawname == XMLSymbols.PREFIX_XMLNS) {
                    fAttributeQName.uri = fNamespaceContext.GetURI(XMLSymbols.PREFIX_XMLNS);
                    attributes.SetName(i, fAttributeQName);
                }
                else if (aprefix != XMLSymbols.EMPTY_STRING) {
                    fAttributeQName.uri = fNamespaceContext.GetURI(aprefix);
                    if (fAttributeQName.uri == null) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                   "AttributePrefixUnbound",
                                                   new object[]{element.rawname,arawname,aprefix},
                                                   XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    }
                    attributes.SetName(i, fAttributeQName);
                }
            }

            // verify that duplicate attributes don't exist
            // Example: <foo xmlns:a='NS' xmlns:b='NS' a:attr='v1' b:attr='v2'/>
            int attrCount = attributes.Length;
            for (int i = 0; i < attrCount - 1; i++) {
                string auri = attributes.GetURI(i);
                if (auri == null || auri == NamespaceContextConstants.XMLNS_URI) {
                    continue;
                }
                string alocalpart = attributes.GetLocalName(i);
                for (int j = i + 1; j < attrCount; j++) {
                    string blocalpart = attributes.GetLocalName(j);
                    string buri = attributes.GetURI(j);
                    if (alocalpart == blocalpart && auri == buri) {
                        fErrorReporter.ReportError(XMLMessageFormatter.XMLNS_DOMAIN,
                                                   "AttributeNSNotUnique",
                                                   new object[]{element.rawname,alocalpart, auri},
                                                   XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    }
                }
            }
        }

        // startNamespaceScope(QName,XMLAttributes)
        /// <summary>Handles end element.</summary>
        protected internal override void EndNamespaceScope(QName element, Augmentations augs, bool isEmpty)
        {

            // bind element
            string eprefix = element.prefix != null ? element.prefix : XMLSymbols.EMPTY_STRING;
            element.uri = fNamespaceContext.GetURI(eprefix);
            if (element.uri != null) {
                element.prefix = eprefix;
            }

            // call handlers
            if (fDocumentHandler != null) {
                if (!isEmpty) {
                    fDocumentHandler.EndElement(element, augs);
                }
            }

            // pop context
            fNamespaceContext.PopContext();
        }

        // endNamespaceScope(QName,boolean)
    }
}
