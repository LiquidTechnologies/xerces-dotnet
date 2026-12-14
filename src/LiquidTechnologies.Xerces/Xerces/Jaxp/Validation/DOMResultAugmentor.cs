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
// (org/apache/xerces/jaxp/validation/DOMResultAugmentor.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>DOM result augmentor.</summary>
    internal sealed class DOMResultAugmentor : DOMDocumentHandler
    {
        //
        // Data
        //
        private readonly DOMValidatorHelper fDOMValidatorHelper;

        private Document fDocument;

        private CoreDocumentImpl fDocumentImpl;

        private bool fStorePSVI;

        private bool fIgnoreChars;

        private readonly QName fAttributeQName = new QName();

        public DOMResultAugmentor(DOMValidatorHelper helper)
        {
            fDOMValidatorHelper = helper;
        }

        public void SetDOMResult(DOMResult result)
        {
            fIgnoreChars = false;
            if (result != null) {
                Node target = result.Node;
                fDocument = (target.NodeType == NodeConstants.DOCUMENT_NODE) ? (Document) target : target.OwnerDocument;
                fDocumentImpl = (fDocument is CoreDocumentImpl) ? (CoreDocumentImpl) fDocument : null;
                fStorePSVI = (fDocument is PSVIDocumentImpl);
                return;
            }
            fDocument = null;
            fDocumentImpl = null;
            fStorePSVI = false;
        }

        public void DoctypeDecl(DocumentType node)
        {
        }

        public void Characters(Text node)
        {
        }

        public void Cdata(CDATASection node)
        {
        }

        public void Comment(Comment node)
        {
        }

        public void ProcessingInstruction(ProcessingInstruction node)
        {
        }

        public void SetIgnoringCharacters(bool ignore)
        {
            fIgnoreChars = ignore;
        }

        public void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {
        }

        public void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {
        }

        public void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {
        }

        public void Comment(XMLString text, Augmentations augs)
        {
        }

        public void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
        }

        public void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            Element currentElement = (Element) fDOMValidatorHelper.CurrentElement;
            NamedNodeMap attrMap = currentElement.Attributes;

            int oldLength = attrMap.Length;
            // If it's a Xerces DOM store type information for attributes, set idness, etc..
            if (fDocumentImpl != null) {
                AttrImpl attr;
                for (int i = 0; i < oldLength; ++i) {
                    attr = (AttrImpl) attrMap.Item(i);

                    // write type information to this attribute
                    AttributePSVI attrPSVI = (AttributePSVI) attributes.GetAugmentations(i).GetItem(Constants.ATTRIBUTE_PSVI);
                    if (attrPSVI != null) {
                        if (ProcessAttributePSVI(attr, attrPSVI)) {
                            ((ElementImpl) currentElement).SetIdAttributeNode(attr, true);
                        }
                    }
                }
            }

            int newLength = attributes.Length;
            // Add default/fixed attributes
            if (newLength > oldLength) {
                if (fDocumentImpl == null) {
                    for (int i = oldLength; i < newLength; ++i) {
                        attributes.GetName(i, fAttributeQName);
                        currentElement.SetAttributeNS(fAttributeQName.uri, fAttributeQName.rawname, attributes.GetValue(i));
                    }
                }
                // If it's a Xerces DOM store type information for attributes, set idness, etc..
                else {
                    for (int i = oldLength; i < newLength; ++i) {
                        attributes.GetName(i, fAttributeQName);
                        AttrImpl attr = (AttrImpl) fDocumentImpl.CreateAttributeNS(fAttributeQName.uri,
                                fAttributeQName.rawname, fAttributeQName.localpart);
                        attr.Value = attributes.GetValue(i);
                        currentElement.SetAttributeNodeNS(attr);

                        // write type information to this attribute
                        AttributePSVI attrPSVI = (AttributePSVI) attributes.GetAugmentations(i).GetItem(Constants.ATTRIBUTE_PSVI);
                        if (attrPSVI != null) {
                            if (ProcessAttributePSVI(attr, attrPSVI)) {
                                ((ElementImpl) currentElement).SetIdAttributeNode(attr, true);
                            }
                        }
                        attr.Specified = false;
                    }
                }
            }
        }

        public void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            StartElement(element, attributes, augs);
            EndElement(element, augs);
        }

        public void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
        }

        public void TextDecl(string version, string encoding, Augmentations augs)
        {
        }

        public void EndGeneralEntity(string name, Augmentations augs)
        {
        }

        public void Characters(XMLString text, Augmentations augs)
        {
            if (!fIgnoreChars) {
                Element currentElement = (Element) fDOMValidatorHelper.CurrentElement;
                currentElement.AppendChild(fDocument.CreateTextNode(text.ToString()));
            }
        }

        public void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            Characters(text, augs);
        }

        public void EndElement(QName element, Augmentations augs)
        {
            Node currentElement = fDOMValidatorHelper.CurrentElement;
            // Write type information to this element
            if (augs != null && fDocumentImpl != null) {
                ElementPSVI elementPSVI = (ElementPSVI)augs.GetItem(Constants.ELEMENT_PSVI);
                if (elementPSVI != null) {
                    if (fStorePSVI) {
                        ((PSVIElementNSImpl) currentElement).SetPSVI(elementPSVI);
                    }
                    XSTypeDefinition type = elementPSVI.MemberTypeDefinition;
                    if (type == null) {
                        type = elementPSVI.TypeDefinition;
                    }
                    ((ElementNSImpl) currentElement).SetType(type);
                }
            }
        }

        public void StartCDATA(Augmentations augs)
        {
        }

        public void EndCDATA(Augmentations augs)
        {
        }

        public void EndDocument(Augmentations augs)
        {
        }

        public XMLDocumentSource DocumentSource
        {
            get
            {
                return null;
            }
            set
            {
            }
        }

        /// <summary>Returns whether the given attribute is an ID type. *</summary>
        private bool ProcessAttributePSVI(AttrImpl attr, AttributePSVI attrPSVI)
        {
            if (fStorePSVI) {
                ((PSVIAttrNSImpl) attr).SetPSVI(attrPSVI);
            }
            object type = attrPSVI.MemberTypeDefinition;
            if (type == null) {
                type = attrPSVI.TypeDefinition;
                if (type != null) {
                    attr.SetType(type);
                    return ((XSSimpleType) type).IsIDType;
                }
            }
            else {
                attr.SetType(type);
                return ((XSSimpleType) type).IsIDType;
            }
            return false;
        }
    }
}
