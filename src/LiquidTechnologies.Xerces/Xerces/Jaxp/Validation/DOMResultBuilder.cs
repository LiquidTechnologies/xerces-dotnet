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
// (org/apache/xerces/jaxp/validation/DOMResultBuilder.java, commit 12a1d295).

using System;
using System.Collections;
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
    /// <summary>DOM result builder.</summary>
    internal sealed class DOMResultBuilder : DOMDocumentHandler
    {
        /// <summary>Table for quick check of child insertion.</summary>
        private static readonly int[] kidOK;

        static DOMResultBuilder()
        {
            kidOK = new int[13];
            kidOK[NodeConstants.DOCUMENT_NODE] =
                1 << NodeConstants.ELEMENT_NODE | 1 << NodeConstants.PROCESSING_INSTRUCTION_NODE |
                1 << NodeConstants.COMMENT_NODE | 1 << NodeConstants.DOCUMENT_TYPE_NODE;
            kidOK[NodeConstants.DOCUMENT_FRAGMENT_NODE] =
            kidOK[NodeConstants.ENTITY_NODE] =
            kidOK[NodeConstants.ENTITY_REFERENCE_NODE] =
            kidOK[NodeConstants.ELEMENT_NODE] =
                1 << NodeConstants.ELEMENT_NODE | 1 << NodeConstants.PROCESSING_INSTRUCTION_NODE |
                1 << NodeConstants.COMMENT_NODE | 1 << NodeConstants.TEXT_NODE |
                1 << NodeConstants.CDATA_SECTION_NODE | 1 << NodeConstants.ENTITY_REFERENCE_NODE ;
            kidOK[NodeConstants.ATTRIBUTE_NODE] = 1 << NodeConstants.TEXT_NODE | 1 << NodeConstants.ENTITY_REFERENCE_NODE;
            kidOK[NodeConstants.DOCUMENT_TYPE_NODE] = 0;
            kidOK[NodeConstants.PROCESSING_INSTRUCTION_NODE] = 0;
            kidOK[NodeConstants.COMMENT_NODE] = 0;
            kidOK[NodeConstants.TEXT_NODE] = 0;
            kidOK[NodeConstants.CDATA_SECTION_NODE] = 0;
            kidOK[NodeConstants.NOTATION_NODE] = 0;
        }

        // static
        
        //
        // Data
        //
        private Document fDocument;

        private CoreDocumentImpl fDocumentImpl;

        private bool fStorePSVI;

        private Node fTarget;

        private Node fNextSibling;

        private Node fCurrentNode;

        private Node fFragmentRoot;

        private readonly ArrayList fTargetChildren = new ArrayList();

        private bool fIgnoreChars;

        private readonly QName fAttributeQName = new QName();

        public DOMResultBuilder()
        {
        }

        /*
        * DOMDocumentHandler methods
        */
        public void SetDOMResult(DOMResult result)
        {
            fCurrentNode = null;
            fFragmentRoot = null;
            fIgnoreChars = false;
            fTargetChildren.Clear();
            if (result != null) {
                fTarget = result.Node;
                fNextSibling = result.NextSibling;
                fDocument = (fTarget.NodeType == NodeConstants.DOCUMENT_NODE) ? (Document) fTarget : fTarget.OwnerDocument;
                fDocumentImpl = (fDocument is CoreDocumentImpl) ? (CoreDocumentImpl) fDocument : null;
                fStorePSVI = (fDocument is PSVIDocumentImpl);
                return;
            }
            fTarget = null;
            fNextSibling = null;
            fDocument = null;
            fDocumentImpl = null;
            fStorePSVI = false;
        }

        public void DoctypeDecl(DocumentType node)
        {
            /** Create new DocumentType node for the target. */
            if (fDocumentImpl != null) {
                DocumentType docType = fDocumentImpl.CreateDocumentType(node.Name, node.PublicId, node.SystemId);
                string internalSubset = node.InternalSubset;
                /** Copy internal subset. */
                if (internalSubset != null) {
                    ((DocumentTypeImpl) docType).InternalSubset = internalSubset;
                }
                /** Copy entities. */
                NamedNodeMap oldMap = node.Entities;
                NamedNodeMap newMap = docType.Entities;
                int length = oldMap.Length;
                for (int i = 0; i < length; ++i) {
                    Entity oldEntity = (Entity) oldMap.Item(i);
                    EntityImpl newEntity = (EntityImpl) fDocumentImpl.CreateEntity(oldEntity.NodeName);
                    newEntity.PublicId = oldEntity.PublicId;
                    newEntity.SystemId = oldEntity.SystemId;
                    newEntity.NotationName = oldEntity.NotationName;
                    newMap.SetNamedItem(newEntity);
                }
                /** Copy notations. */
                oldMap = node.Notations;
                newMap = docType.Notations;
                length = oldMap.Length;
                for (int i = 0; i < length; ++i) {
                    Notation oldNotation = (Notation) oldMap.Item(i);
                    NotationImpl newNotation = (NotationImpl) fDocumentImpl.CreateNotation(oldNotation.NodeName);
                    newNotation.PublicId = oldNotation.PublicId;
                    newNotation.SystemId = oldNotation.SystemId;
                    newMap.SetNamedItem(newNotation);
                }
                Append(docType);
            }
        }

        public void Characters(Text node)
        {
            /** Create new Text node for the target. */
            Append(fDocument.CreateTextNode(node.NodeValue));
        }

        public void Cdata(CDATASection node)
        {
            /** Create new CDATASection node for the target. */
            Append(fDocument.CreateCDATASection(node.NodeValue));
        }

        public void Comment(Comment node)
        {
            /** Create new Comment node for the target. */
            Append(fDocument.CreateComment(node.NodeValue));
        }

        public void ProcessingInstruction(ProcessingInstruction node)
        {
            /** Create new ProcessingInstruction node for the target. */
            Append(fDocument.CreateProcessingInstruction(node.Target, node.Data));
        }

        public void SetIgnoringCharacters(bool ignore)
        {
            fIgnoreChars = ignore;
        }

        /*
        * XMLDocumentHandler methods
        */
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
            Element elem;
            int attrCount = attributes.Length;
            if (fDocumentImpl == null) {
                elem = fDocument.CreateElementNS(element.uri, element.rawname);
                for (int i = 0; i < attrCount; ++i) {
                    attributes.GetName(i, fAttributeQName);
                    elem.SetAttributeNS(fAttributeQName.uri, fAttributeQName.rawname, attributes.GetValue(i));
                }
            }
            // If it's a Xerces DOM store type information for attributes, set idness, etc..
            else {
                elem = fDocumentImpl.CreateElementNS(element.uri, element.rawname, element.localpart);
                for (int i = 0; i < attrCount; ++i) {
                    attributes.GetName(i, fAttributeQName);
                    AttrImpl attr = (AttrImpl) fDocumentImpl.CreateAttributeNS(fAttributeQName.uri,
                            fAttributeQName.rawname, fAttributeQName.localpart);
                    attr.Value = attributes.GetValue(i);
                    elem.SetAttributeNodeNS(attr);

                    // write type information to this attribute
                    AttributePSVI attrPSVI = (AttributePSVI) attributes.GetAugmentations(i).GetItem(Constants.ATTRIBUTE_PSVI);
                    if (attrPSVI != null) {
                        if (fStorePSVI) {
                            ((PSVIAttrNSImpl) attr).SetPSVI(attrPSVI);
                        }
                        object type = attrPSVI.MemberTypeDefinition;
                        if (type == null) {
                            type = attrPSVI.TypeDefinition;
                            if (type != null) {
                                attr.SetType(type);
                                if (((XSSimpleType) type).IsIDType) {
                                    ((ElementImpl) elem).SetIdAttributeNode(attr, true);
                                }
                            }
                        }
                        else {
                            attr.SetType(type);
                            if (((XSSimpleType) type).IsIDType) {
                                ((ElementImpl) elem).SetIdAttributeNode(attr, true);
                            }
                        }
                    }
                    attr.Specified = attributes.IsSpecified(i);
                }
            }
            Append(elem);
            fCurrentNode = elem;
            if (fFragmentRoot == null) {
                fFragmentRoot = elem;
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
                Append(fDocument.CreateTextNode(text.ToString()));
            }
        }

        public void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            Characters(text, augs);
        }

        public void EndElement(QName element, Augmentations augs)
        {
            // write type information to this element
            if (augs != null && fDocumentImpl != null) {
                ElementPSVI elementPSVI = (ElementPSVI)augs.GetItem(Constants.ELEMENT_PSVI);
                if (elementPSVI != null) {
                    if (fStorePSVI) {
                        ((PSVIElementNSImpl)fCurrentNode).SetPSVI(elementPSVI);
                    }
                    XSTypeDefinition type = elementPSVI.MemberTypeDefinition;
                    if (type == null) {
                        type = elementPSVI.TypeDefinition;
                    }
                    ((ElementNSImpl)fCurrentNode).SetType(type);
                }
            }

            // adjust current node reference
            if (fCurrentNode == fFragmentRoot) {
                fCurrentNode = null;
                fFragmentRoot = null;
                return;
            }
            fCurrentNode = fCurrentNode.ParentNode;
        }

        public void StartCDATA(Augmentations augs)
        {
        }

        public void EndCDATA(Augmentations augs)
        {
        }

        public void EndDocument(Augmentations augs)
        {
            int length = fTargetChildren.Count;
            if (fNextSibling == null) {
                for (int i = 0; i < length; ++i) {
                    fTarget.AppendChild((Node) fTargetChildren[i]);
                }
            }
            else {
                for (int i = 0; i < length; ++i) {
                    fTarget.InsertBefore((Node) fTargetChildren[i], fNextSibling);
                }
            }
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

        /*
        * Other methods
        */
        private void Append(Node node)
        {
            if (fCurrentNode != null) {
                fCurrentNode.AppendChild(node);
            }
            else {
                /** Check if this node can be attached to the target. */
                if ((kidOK[fTarget.NodeType] & (1 << node.NodeType)) == 0) {
                    string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "HIERARCHY_REQUEST_ERR", null);
                    throw new XNIException(msg);
                }
                fTargetChildren.Add(node);
            }
        }
    }
}
