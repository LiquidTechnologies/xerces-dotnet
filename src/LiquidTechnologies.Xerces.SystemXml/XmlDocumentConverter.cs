/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Dom;

namespace LiquidTechnologies.Xerces.SystemXml
{
    /// <summary>
    /// Copies between <see cref="System.Xml.XmlDocument"/> trees and Xerces DOM (W3C DOM) trees.
    /// </summary>
    /// <remarks>
    /// The copy is deep and keeps namespaces (prefixes, namespace URIs and <c>xmlns</c> attributes),
    /// comments, processing instructions, CDATA sections, whitespace and the XML declaration's
    /// version, encoding and standalone values. The document type keeps its name, public id, system
    /// id and internal subset; into Xerces, the entities and notations System.Xml parsed are copied
    /// too, so entity references keep their content. An entity reference whose entity is not declared
    /// in the target document is replaced by copies of its children. Only attributes present in the
    /// source tree are copied: XmlDocument's DTD defaulted attributes are copied as specified ones.
    /// Schema type information (PSVI) is not copied. A Xerces element keeps its attributes in name
    /// order (as in Java), so attribute order is not kept through a Xerces DOM.
    /// </remarks>
    public static class XmlDocumentConverter
    {
        // ---- Xerces DOM -> System.Xml ----

        /// <summary>A new <see cref="XmlDocument"/> holding a copy of <paramref name="document"/>.</summary>
        public static XmlDocument ToXmlDocument(Document document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }
            var target = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
            string version = document.XmlVersion ?? "1.0";
            if (document.XmlEncoding != null || document.XmlStandalone || version != "1.0")
            {
                target.AppendChild(target.CreateXmlDeclaration(version, document.XmlEncoding, document.XmlStandalone ? "yes" : null));
            }
            for (Node? child = document.FirstChild; child != null; child = child.NextSibling)
            {
                AppendTo(target, target, child);
            }
            return target;
        }

        /// <summary>A copy of <paramref name="node"/> owned by <paramref name="owner"/> (not yet inserted).</summary>
        public static XmlNode ToXmlNode(Node node, XmlDocument owner)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }
            if (owner == null)
            {
                throw new ArgumentNullException(nameof(owner));
            }
            if (node.NodeType == NodeConstants.DOCUMENT_NODE)
            {
                throw new ArgumentException("Use ToXmlDocument for a document node.", nameof(node));
            }
            XmlDocumentFragment fragment = owner.CreateDocumentFragment();
            AppendTo(owner, fragment, node);
            return fragment.ChildNodes.Count == 1 && node.NodeType != NodeConstants.DOCUMENT_FRAGMENT_NODE
                ? fragment.RemoveChild(fragment.FirstChild!)
                : fragment;
        }

        private static void AppendTo(XmlDocument owner, XmlNode parent, Node node)
        {
            switch (node.NodeType)
            {
                case NodeConstants.ELEMENT_NODE:
                    {
                        XmlElement element = node.LocalName == null
                            ? owner.CreateElement(node.NodeName)
                            : owner.CreateElement(node.Prefix ?? "", node.LocalName, node.NamespaceURI ?? "");
                        NamedNodeMap attributes = node.Attributes!; // an element always has an attribute map
                        for (int i = 0; i < attributes.Length; i++)
                        {
                            Node attribute = attributes.Item(i)!;
                            XmlAttribute copy = attribute.LocalName == null
                                ? owner.CreateAttribute(attribute.NodeName)
                                : owner.CreateAttribute(attribute.Prefix ?? "", attribute.LocalName, attribute.NamespaceURI ?? "");
                            copy.Value = attribute.NodeValue;
                            element.Attributes.Append(copy);
                        }
                        parent.AppendChild(element);
                        AppendChildren(owner, element, node);
                        break;
                    }
                case NodeConstants.ATTRIBUTE_NODE:
                    {
                        XmlAttribute copy = node.LocalName == null
                            ? owner.CreateAttribute(node.NodeName)
                            : owner.CreateAttribute(node.Prefix ?? "", node.LocalName, node.NamespaceURI ?? "");
                        copy.Value = node.NodeValue;
                        parent.AppendChild(copy);
                        break;
                    }
                case NodeConstants.TEXT_NODE:
                    parent.AppendChild(owner.CreateTextNode(node.NodeValue));
                    break;
                case NodeConstants.CDATA_SECTION_NODE:
                    parent.AppendChild(owner.CreateCDataSection(node.NodeValue));
                    break;
                case NodeConstants.COMMENT_NODE:
                    parent.AppendChild(owner.CreateComment(node.NodeValue));
                    break;
                case NodeConstants.PROCESSING_INSTRUCTION_NODE:
                    {
                        var pi = (ProcessingInstruction)node;
                        parent.AppendChild(owner.CreateProcessingInstruction(pi.Target, pi.Data));
                        break;
                    }
                case NodeConstants.ENTITY_REFERENCE_NODE:
                    if (owner.DocumentType?.Entities.GetNamedItem(node.NodeName) != null)
                    {
                        parent.AppendChild(owner.CreateEntityReference(node.NodeName));
                    }
                    else
                    {
                        AppendChildren(owner, parent, node);
                    }
                    break;
                case NodeConstants.DOCUMENT_TYPE_NODE:
                    {
                        var doctype = (DocumentType)node;
                        parent.AppendChild(owner.CreateDocumentType(doctype.Name, doctype.PublicId, doctype.SystemId,
                            string.IsNullOrEmpty(doctype.InternalSubset) ? null : doctype.InternalSubset));
                        break;
                    }
                case NodeConstants.DOCUMENT_FRAGMENT_NODE:
                    AppendChildren(owner, parent, node);
                    break;
                default:
                    // entities and notations are part of the document type
                    break;
            }
        }

        private static void AppendChildren(XmlDocument owner, XmlNode parent, Node node)
        {
            for (Node? child = node.FirstChild; child != null; child = child.NextSibling)
            {
                AppendTo(owner, parent, child);
            }
        }

        // ---- System.Xml -> Xerces DOM ----

        /// <summary>A new Xerces <see cref="Document"/> holding a copy of <paramref name="document"/>.</summary>
        public static Document ToXercesDocument(XmlDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }
            var target = new DocumentImpl();
            target.StrictErrorChecking = false;
            if (!string.IsNullOrEmpty(document.BaseURI))
            {
                target.DocumentURI = document.BaseURI;
            }
            for (XmlNode child = document.FirstChild; child != null; child = child.NextSibling)
            {
                AppendTo(target, target, child);
            }
            target.StrictErrorChecking = true;
            return target;
        }

        /// <summary>A copy of <paramref name="node"/> owned by <paramref name="owner"/> (not yet inserted).</summary>
        public static Node ToXercesNode(XmlNode node, Document owner)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }
            if (owner == null)
            {
                throw new ArgumentNullException(nameof(owner));
            }
            if (node.NodeType == XmlNodeType.Document)
            {
                throw new ArgumentException("Use ToXercesDocument for a document node.", nameof(node));
            }
            DocumentFragment fragment = owner.CreateDocumentFragment();
            AppendTo(owner, fragment, node);
            return fragment.ChildNodes.Length == 1 && node.NodeType != XmlNodeType.DocumentFragment
                ? fragment.RemoveChild(fragment.FirstChild!)
                : fragment;
        }

        private static void AppendTo(Document owner, Node parent, XmlNode node)
        {
            switch (node.NodeType)
            {
                case XmlNodeType.XmlDeclaration:
                    {
                        var declaration = (XmlDeclaration)node;
                        if (owner is CoreDocumentImpl core)
                        {
                            core.XmlVersion = string.IsNullOrEmpty(declaration.Version) ? "1.0" : declaration.Version;
                            core.XmlEncoding = string.IsNullOrEmpty(declaration.Encoding) ? null : declaration.Encoding;
                            core.XmlStandalone = declaration.Standalone == "yes";
                        }
                        break;
                    }
                case XmlNodeType.Element:
                    {
                        Element element = owner.CreateElementNS(Uri(node.NamespaceURI), node.Name);
                        foreach (XmlAttribute attribute in node.Attributes)
                        {
                            element.SetAttributeNS(Uri(attribute.NamespaceURI), attribute.Name, attribute.Value);
                        }
                        parent.AppendChild(element);
                        AppendChildren(owner, element, node);
                        break;
                    }
                case XmlNodeType.Attribute:
                    {
                        Attr attribute = owner.CreateAttributeNS(Uri(node.NamespaceURI), node.Name);
                        attribute.Value = node.Value;
                        parent.AppendChild(attribute);
                        break;
                    }
                case XmlNodeType.Text:
                case XmlNodeType.Whitespace:
                case XmlNodeType.SignificantWhitespace:
                    parent.AppendChild(owner.CreateTextNode(node.Value));
                    break;
                case XmlNodeType.CDATA:
                    parent.AppendChild(owner.CreateCDATASection(node.Value));
                    break;
                case XmlNodeType.Comment:
                    parent.AppendChild(owner.CreateComment(node.Value));
                    break;
                case XmlNodeType.ProcessingInstruction:
                    {
                        var pi = (XmlProcessingInstruction)node;
                        parent.AppendChild(owner.CreateProcessingInstruction(pi.Target, pi.Data));
                        break;
                    }
                case XmlNodeType.EntityReference:
                    if (owner.Doctype?.Entities.GetNamedItem(node.Name) is EntityImpl entity)
                    {
                        if (!entity.HasChildNodes() && node.HasChildNodes)
                        {
                            // the entity's content could not be copied (see CopyDocumentType): take it
                            // from this reference, which XmlDocument loaded with its expansion
                            entity.SetReadOnly(false, true);
                            AppendChildren(owner, entity, node);
                            entity.SetReadOnly(true, true);
                        }
                        parent.AppendChild(owner.CreateEntityReference(node.Name));
                    }
                    else
                    {
                        AppendChildren(owner, parent, node);
                    }
                    break;
                case XmlNodeType.DocumentType:
                    parent.AppendChild(CopyDocumentType(owner, (XmlDocumentType)node));
                    break;
                case XmlNodeType.DocumentFragment:
                    AppendChildren(owner, parent, node);
                    break;
                default:
                    break;
            }
        }

        private static string? Uri(string? namespaceURI)
        {
            return string.IsNullOrEmpty(namespaceURI) ? null : namespaceURI;
        }

        private static void AppendChildren(Document owner, Node parent, XmlNode node)
        {
            for (XmlNode? child = node.FirstChild; child != null; child = child.NextSibling)
            {
                AppendTo(owner, parent, child);
            }
        }

        private static DocumentType CopyDocumentType(Document owner, XmlDocumentType source)
        {
            var core = (CoreDocumentImpl)owner;
            var doctype = (DocumentTypeImpl)core.CreateDocumentType(source.Name, source.PublicId, source.SystemId);
            if (!string.IsNullOrEmpty(source.InternalSubset))
            {
                doctype.InternalSubset = source.InternalSubset;
            }
            foreach (XmlNode node in source.Notations)
            {
                var notation = (XmlNotation)node;
                var copy = (NotationImpl)core.CreateNotation(notation.Name);
                copy.PublicId = notation.PublicId;
                copy.SystemId = notation.SystemId;
                copy.SetReadOnly(true, true);
                doctype.Notations.SetNamedItem(copy);
            }
            foreach (XmlNode node in source.Entities)
            {
                var entity = (XmlEntity)node;
                var copy = (EntityImpl)core.CreateEntity(entity.Name);
                copy.PublicId = entity.PublicId;
                copy.SystemId = entity.SystemId;
                copy.NotationName = entity.NotationName;
                XmlNode? first;
                try
                {
                    // XmlEntity expands its content on first use, which fails in System.Xml for some
                    // documents (a NullReferenceException in XmlLoader); the content is then taken from
                    // the first reference to the entity
                    first = entity.NotationName == null ? entity.FirstChild : null;
                }
                catch (Exception e) when (e is NullReferenceException || e is XmlException || e is InvalidOperationException)
                {
                    first = null;
                }
                for (XmlNode? child = first; child != null; child = child.NextSibling)
                {
                    AppendTo(owner, copy, child);
                }
                copy.SetReadOnly(true, true);
                doctype.Entities.SetNamedItem(copy);
            }
            return doctype;
        }
    }
}
