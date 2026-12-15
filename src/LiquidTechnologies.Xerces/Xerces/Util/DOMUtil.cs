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
// (org/apache/xerces/util/DOMUtil.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl.Xs.Opti;
using AttrImpl = LiquidTechnologies.Xerces.Dom.AttrImpl;
using ElementImpl = LiquidTechnologies.Xerces.Impl.Xs.Opti.ElementImpl;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// Some useful utility methods.
    /// This class was modified in Xerces2 with a view to abstracting as
    /// much as possible away from the representation of the underlying
    /// parsed structure (i.e., the DOM).  This was done so that, if Xerces
    /// ever adopts an in-memory representation more efficient than the DOM
    /// (such as a DTM), we should easily be able to convert our schema
    /// parsing to utilize it.
    /// </summary>
    public class DOMUtil
    {
        //
        // Constructors
        //
        /// <summary>This class cannot be instantiated.</summary>
        protected internal DOMUtil()
        {
        }

        //
        // Public static methods
        //
        /// <summary>
        /// Copies the source tree into the specified place in a destination
        /// tree. The source node and its children are appended as children
        /// of the destination node.
        ///
        /// <em>Note:</em> This is an iterative implementation.
        /// </summary>
        public static void CopyInto(Node src, Node dest)
        {

            // get node factory
            Document factory = dest.OwnerDocument;
            bool domimpl = factory is DocumentImpl;

            // placement variables
            Node start  = src;
            Node parent = src;
            Node place  = src;

            // traverse source tree
            while (place != null) {

                // copy this node
                Node node = null;
                int  type = place.NodeType;
                switch (type) {
                case NodeConstants.CDATA_SECTION_NODE: {
                    node = factory.CreateCDATASection(place.NodeValue);
                    break;
                }
                case NodeConstants.COMMENT_NODE: {
                    node = factory.CreateComment(place.NodeValue);
                    break;
                }
                case NodeConstants.ELEMENT_NODE: {
                    Element element = factory.CreateElement(place.NodeName);
                    node = element;
                    NamedNodeMap attrs  = place.Attributes;
                    int attrCount = attrs.Length;
                    for (int i = 0; i < attrCount; i++) {
                        Attr attr = (Attr)attrs.Item(i);
                        string attrName = attr.NodeName;
                        string attrValue = attr.NodeValue;
                        element.SetAttribute(attrName, attrValue);
                        if (domimpl && !attr.Specified) {
                            ((AttrImpl)element.GetAttributeNode(attrName)).Specified = false;
                        }
                    }
                    break;
                }
                case NodeConstants.ENTITY_REFERENCE_NODE: {
                    node = factory.CreateEntityReference(place.NodeName);
                    break;
                }
                case NodeConstants.PROCESSING_INSTRUCTION_NODE: {
                    node = factory.CreateProcessingInstruction(place.NodeName,
                            place.NodeValue);
                    break;
                }
                case NodeConstants.TEXT_NODE: {
                    node = factory.CreateTextNode(place.NodeValue);
                    break;
                }
                default: {
                    throw new ArgumentException("can't copy node type, "+
                            type+" ("+
                            place.NodeName+')');
                }
                }
                dest.AppendChild(node);

                // iterate over children
                if (place.HasChildNodes()) {
                    parent = place;
                    place  = place.FirstChild;
                    dest   = node;
                }

                // advance
                else if (place != start) {
                    place = place.NextSibling;
                    while (place == null && parent != start) {
                        place  = parent.NextSibling;
                        parent = parent.ParentNode;
                        dest   = dest.ParentNode;
                    }
                }
                else {
                    place = null;
                }

            }
        }

        // copyInto(Node,Node)
        /// <summary>Finds and returns the first child element node.</summary>
        public static Element GetFirstChildElement(Node parent)
        {

            // search for node
            Node child = parent.FirstChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    return (Element)child;
                }
                child = child.NextSibling;
            }

            // not found
            return null;
        }

        // getFirstChildElement(Node):Element
        /// <summary>Finds and returns the first visible child element node.</summary>
        public static Element GetFirstVisibleChildElement(Node parent)
        {

            // search for node
            Node child = parent.FirstChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE &&
                        !IsHidden(child)) {
                    return (Element)child;
                }
                child = child.NextSibling;
            }

            // not found
            return null;
        }

        // getFirstChildElement(Node):Element
        /// <summary>Finds and returns the first visible child element node.</summary>
        /// <param name="parent">the parent node</param>
        /// <param name="hiddenNodes">a hash table of Node to Object</param>
        /// <returns>the first visible child element</returns>
        public static Element GetFirstVisibleChildElement(Node parent, IDictionary hiddenNodes)
        {

            // search for node
            Node child = parent.FirstChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE &&
                        !IsHidden(child, (System.Collections.Generic.Dictionary<LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Node, object>) hiddenNodes)) {
                    return (Element)child;
                }
                child = child.NextSibling;
            }

            // not found
            return null;
        }

        // getFirstChildElement(Node):Element
        /// <summary>
        /// Finds and returns the last child element node.
        ///  Overload previous method for non-Xerces node impl.
        /// </summary>
        public static Element GetLastChildElement(Node parent)
        {

            // search for node
            Node child = parent.LastChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    return (Element)child;
                }
                child = child.PreviousSibling;
            }

            // not found
            return null;
        }

        // getLastChildElement(Node):Element
        /// <summary>Finds and returns the last visible child element node.</summary>
        public static Element GetLastVisibleChildElement(Node parent)
        {

            // search for node
            Node child = parent.LastChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE &&
                        !IsHidden(child)) {
                    return (Element)child;
                }
                child = child.PreviousSibling;
            }

            // not found
            return null;
        }

        // getLastChildElement(Node):Element
        /// <summary>
        /// Finds and returns the last visible child element node.
        /// Overload previous method for non-Xerces node impl.
        /// </summary>
        /// <param name="parent">the parent node</param>
        /// <param name="hiddenNodes">a hash table of Node to Object</param>
        /// <returns>the last visible child element</returns>
        public static Element GetLastVisibleChildElement(Node parent, IDictionary hiddenNodes)
        {

            // search for node
            Node child = parent.LastChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE &&
                        !IsHidden(child, (System.Collections.Generic.Dictionary<LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Node, object>) hiddenNodes)) {
                    return (Element)child;
                }
                child = child.PreviousSibling;
            }

            // not found
            return null;
        }

        // getLastChildElement(Node):Element
        /// <summary>Finds and returns the next sibling element node.</summary>
        public static Element GetNextSiblingElement(Node node)
        {

            // search for node
            Node sibling = node.NextSibling;
            while (sibling != null) {
                if (sibling.NodeType == NodeConstants.ELEMENT_NODE) {
                    return (Element)sibling;
                }
                sibling = sibling.NextSibling;
            }

            // not found
            return null;
        }

        // getNextSiblingElement(Node):Element
        
        // get next visible (un-hidden) node.
        public static Element GetNextVisibleSiblingElement(Node node)
        {

            // search for node
            Node sibling = node.NextSibling;
            while (sibling != null) {
                if (sibling.NodeType == NodeConstants.ELEMENT_NODE &&
                        !IsHidden(sibling)) {
                    return (Element)sibling;
                }
                sibling = sibling.NextSibling;
            }

            // not found
            return null;
        }

        // getNextSiblingdElement(Node):Element
        
        // get next visible (un-hidden) node, overload previous method for non Xerces node impl
        public static Element GetNextVisibleSiblingElement(Node node, Dictionary<Node, object> hiddenNodes)
        {

            // search for node
            Node sibling = node.NextSibling;
            while (sibling != null) {
                if (sibling.NodeType == NodeConstants.ELEMENT_NODE &&
                        !IsHidden(sibling, hiddenNodes)) {
                    return (Element)sibling;
                }
                sibling = sibling.NextSibling;
            }

            // not found
            return null;
        }

        // getNextSiblingdElement(Node):Element
        
        // set this Node as being hidden
        public static void SetHidden(Node node)
        {
            if (node is LiquidTechnologies.Xerces.Impl.Xs.Opti.NodeImpl)
                ((LiquidTechnologies.Xerces.Impl.Xs.Opti.NodeImpl)node).SetReadOnly(true, false);
            else if (node is LiquidTechnologies.Xerces.Dom.NodeImpl)
                ((LiquidTechnologies.Xerces.Dom.NodeImpl)node).SetReadOnly(true, false);
        }

        // setHidden(node):void
        
        // set this Node as being hidden, overloaded method
        public static void SetHidden(Node node, Dictionary<Node, object> hiddenNodes)
        {
            if (node is LiquidTechnologies.Xerces.Impl.Xs.Opti.NodeImpl) {
                ((LiquidTechnologies.Xerces.Impl.Xs.Opti.NodeImpl)node).SetReadOnly(true, false);
            }
            else {
                hiddenNodes[node] = "";
            }
        }

        // setHidden(node):void
        
        // set this Node as being visible
        public static void SetVisible(Node node)
        {
            if (node is LiquidTechnologies.Xerces.Impl.Xs.Opti.NodeImpl)
                ((LiquidTechnologies.Xerces.Impl.Xs.Opti.NodeImpl)node).SetReadOnly(false, false);
            else if (node is LiquidTechnologies.Xerces.Dom.NodeImpl)
                ((LiquidTechnologies.Xerces.Dom.NodeImpl)node).SetReadOnly(false, false);
        }

        // setVisible(node):void
        
        // set this Node as being visible, overloaded method
        public static void SetVisible(Node node, Dictionary<Node, object> hiddenNodes)
        {
            if (node is LiquidTechnologies.Xerces.Impl.Xs.Opti.NodeImpl) {
                ((LiquidTechnologies.Xerces.Impl.Xs.Opti.NodeImpl)node).SetReadOnly(false, false);
            }
            else {
                hiddenNodes.Remove(node);
            }
        }

        // setVisible(node):void
        
        // is this node hidden?
        public static bool IsHidden(Node node)
        {
            if (node is LiquidTechnologies.Xerces.Impl.Xs.Opti.NodeImpl)
                return ((LiquidTechnologies.Xerces.Impl.Xs.Opti.NodeImpl)node).ReadOnly;
            else if (node is LiquidTechnologies.Xerces.Dom.NodeImpl)
                return ((LiquidTechnologies.Xerces.Dom.NodeImpl)node).ReadOnly;
            return false;
        }

        // isHidden(Node):boolean
        
        // is this node hidden? overloaded method
        public static bool IsHidden(Node node, Dictionary<Node, object> hiddenNodes)
        {
            if (node is LiquidTechnologies.Xerces.Impl.Xs.Opti.NodeImpl) {
                return ((LiquidTechnologies.Xerces.Impl.Xs.Opti.NodeImpl)node).ReadOnly;
            }
            else {
                return hiddenNodes.ContainsKey(node);
            }
        }

        // isHidden(Node):boolean
        /// <summary>Finds and returns the first child node with the given name.</summary>
        public static Element GetFirstChildElement(Node parent, string elemName)
        {

            // search for node
            Node child = parent.FirstChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    if (child.NodeName.Equals(elemName, StringComparison.Ordinal)) {
                        return (Element)child;
                    }
                }
                child = child.NextSibling;
            }

            // not found
            return null;
        }

        // getFirstChildElement(Node,String):Element
        /// <summary>Finds and returns the last child node with the given name.</summary>
        public static Element GetLastChildElement(Node parent, string elemName)
        {

            // search for node
            Node child = parent.LastChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    if (child.NodeName.Equals(elemName, StringComparison.Ordinal)) {
                        return (Element)child;
                    }
                }
                child = child.PreviousSibling;
            }

            // not found
            return null;
        }

        // getLastChildElement(Node,String):Element
        /// <summary>Finds and returns the next sibling node with the given name.</summary>
        public static Element GetNextSiblingElement(Node node, string elemName)
        {

            // search for node
            Node sibling = node.NextSibling;
            while (sibling != null) {
                if (sibling.NodeType == NodeConstants.ELEMENT_NODE) {
                    if (sibling.NodeName.Equals(elemName, StringComparison.Ordinal)) {
                        return (Element)sibling;
                    }
                }
                sibling = sibling.NextSibling;
            }

            // not found
            return null;
        }

        // getNextSiblingdElement(Node,String):Element
        /// <summary>Finds and returns the first child node with the given qualified name.</summary>
        public static Element GetFirstChildElementNS(Node parent, string uri, string localpart)
        {

            // search for node
            Node child = parent.FirstChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    string childURI = child.NamespaceURI;
                    if (childURI != null && childURI.Equals(uri, StringComparison.Ordinal) &&
                            child.LocalName.Equals(localpart, StringComparison.Ordinal)) {
                        return (Element)child;
                    }
                }
                child = child.NextSibling;
            }

            // not found
            return null;
        }

        // getFirstChildElementNS(Node,String,String):Element
        /// <summary>Finds and returns the last child node with the given qualified name.</summary>
        public static Element GetLastChildElementNS(Node parent, string uri, string localpart)
        {

            // search for node
            Node child = parent.LastChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    string childURI = child.NamespaceURI;
                    if (childURI != null && childURI.Equals(uri, StringComparison.Ordinal) &&
                            child.LocalName.Equals(localpart, StringComparison.Ordinal)) {
                        return (Element)child;
                    }
                }
                child = child.PreviousSibling;
            }

            // not found
            return null;
        }

        // getLastChildElementNS(Node,String,String):Element
        /// <summary>Finds and returns the next sibling node with the given qualified name.</summary>
        public static Element GetNextSiblingElementNS(Node node, string uri, string localpart)
        {

            // search for node
            Node sibling = node.NextSibling;
            while (sibling != null) {
                if (sibling.NodeType == NodeConstants.ELEMENT_NODE) {
                    string siblingURI = sibling.NamespaceURI;
                    if (siblingURI != null && siblingURI.Equals(uri, StringComparison.Ordinal) &&
                            sibling.LocalName.Equals(localpart, StringComparison.Ordinal)) {
                        return (Element)sibling;
                    }
                }
                sibling = sibling.NextSibling;
            }

            // not found
            return null;
        }

        // getNextSiblingdElementNS(Node,String,String):Element
        /// <summary>Finds and returns the first child node with the given name.</summary>
        public static Element GetFirstChildElement(Node parent, string[] elemNames)
        {

            // search for node
            Node child = parent.FirstChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    for (int i = 0; i < elemNames.Length; i++) {
                        if (child.NodeName.Equals(elemNames[i], StringComparison.Ordinal)) {
                            return (Element)child;
                        }
                    }
                }
                child = child.NextSibling;
            }

            // not found
            return null;
        }

        // getFirstChildElement(Node,String[]):Element
        /// <summary>Finds and returns the last child node with the given name.</summary>
        public static Element GetLastChildElement(Node parent, string[] elemNames)
        {

            // search for node
            Node child = parent.LastChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    for (int i = 0; i < elemNames.Length; i++) {
                        if (child.NodeName.Equals(elemNames[i], StringComparison.Ordinal)) {
                            return (Element)child;
                        }
                    }
                }
                child = child.PreviousSibling;
            }

            // not found
            return null;
        }

        // getLastChildElement(Node,String[]):Element
        /// <summary>Finds and returns the next sibling node with the given name.</summary>
        public static Element GetNextSiblingElement(Node node, string[] elemNames)
        {

            // search for node
            Node sibling = node.NextSibling;
            while (sibling != null) {
                if (sibling.NodeType == NodeConstants.ELEMENT_NODE) {
                    for (int i = 0; i < elemNames.Length; i++) {
                        if (sibling.NodeName.Equals(elemNames[i], StringComparison.Ordinal)) {
                            return (Element)sibling;
                        }
                    }
                }
                sibling = sibling.NextSibling;
            }

            // not found
            return null;
        }

        // getNextSiblingdElement(Node,String[]):Element
        /// <summary>Finds and returns the first child node with the given qualified name.</summary>
        public static Element GetFirstChildElementNS(Node parent, string[][] elemNames)
        {

            // search for node
            Node child = parent.FirstChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    for (int i = 0; i < elemNames.Length; i++) {
                        string uri = child.NamespaceURI;
                        if (uri != null && uri.Equals(elemNames[i][0], StringComparison.Ordinal) &&
                                child.LocalName.Equals(elemNames[i][1], StringComparison.Ordinal)) {
                            return (Element)child;
                        }
                    }
                }
                child = child.NextSibling;
            }

            // not found
            return null;
        }

        // getFirstChildElementNS(Node,String[][]):Element
        /// <summary>Finds and returns the last child node with the given qualified name.</summary>
        public static Element GetLastChildElementNS(Node parent, string[][] elemNames)
        {

            // search for node
            Node child = parent.LastChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    for (int i = 0; i < elemNames.Length; i++) {
                        string uri = child.NamespaceURI;
                        if (uri != null && uri.Equals(elemNames[i][0], StringComparison.Ordinal) &&
                                child.LocalName.Equals(elemNames[i][1], StringComparison.Ordinal)) {
                            return (Element)child;
                        }
                    }
                }
                child = child.PreviousSibling;
            }

            // not found
            return null;
        }

        // getLastChildElementNS(Node,String[][]):Element
        /// <summary>Finds and returns the next sibling node with the given qualified name.</summary>
        public static Element GetNextSiblingElementNS(Node node, string[][] elemNames)
        {

            // search for node
            Node sibling = node.NextSibling;
            while (sibling != null) {
                if (sibling.NodeType == NodeConstants.ELEMENT_NODE) {
                    for (int i = 0; i < elemNames.Length; i++) {
                        string uri = sibling.NamespaceURI;
                        if (uri != null && uri.Equals(elemNames[i][0], StringComparison.Ordinal) &&
                                sibling.LocalName.Equals(elemNames[i][1], StringComparison.Ordinal)) {
                            return (Element)sibling;
                        }
                    }
                }
                sibling = sibling.NextSibling;
            }

            // not found
            return null;
        }

        // getNextSiblingdElementNS(Node,String[][]):Element
        /// <summary>
        /// Finds and returns the first child node with the given name and
        /// attribute name, value pair.
        /// </summary>
        public static Element GetFirstChildElement(Node parent, string elemName, string attrName, string attrValue)
        {

            // search for node
            Node child = parent.FirstChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    Element element = (Element)child;
                    if (element.NodeName.Equals(elemName, StringComparison.Ordinal) &&
                            element.GetAttribute(attrName).Equals(attrValue, StringComparison.Ordinal)) {
                        return element;
                    }
                }
                child = child.NextSibling;
            }

            // not found
            return null;
        }

        // getFirstChildElement(Node,String,String,String):Element
        /// <summary>
        /// Finds and returns the last child node with the given name and
        /// attribute name, value pair.
        /// </summary>
        public static Element GetLastChildElement(Node parent, string elemName, string attrName, string attrValue)
        {

            // search for node
            Node child = parent.LastChild;
            while (child != null) {
                if (child.NodeType == NodeConstants.ELEMENT_NODE) {
                    Element element = (Element)child;
                    if (element.NodeName.Equals(elemName, StringComparison.Ordinal) &&
                            element.GetAttribute(attrName).Equals(attrValue, StringComparison.Ordinal)) {
                        return element;
                    }
                }
                child = child.PreviousSibling;
            }

            // not found
            return null;
        }

        // getLastChildElement(Node,String,String,String):Element
        /// <summary>
        /// Finds and returns the next sibling node with the given name and
        /// attribute name, value pair. Since only elements have attributes,
        /// the node returned will be of type Node.ELEMENT_NODE.
        /// </summary>
        public static Element GetNextSiblingElement(Node node, string elemName, string attrName, string attrValue)
        {

            // search for node
            Node sibling = node.NextSibling;
            while (sibling != null) {
                if (sibling.NodeType == NodeConstants.ELEMENT_NODE) {
                    Element element = (Element)sibling;
                    if (element.NodeName.Equals(elemName, StringComparison.Ordinal) &&
                            element.GetAttribute(attrName).Equals(attrValue, StringComparison.Ordinal)) {
                        return element;
                    }
                }
                sibling = sibling.NextSibling;
            }

            // not found
            return null;
        }

        // getNextSiblingElement(Node,String,String,String):Element
        /// <summary>
        /// Returns the concatenated child text of the specified node.
        /// This method only looks at the immediate children of type
        /// <c>Node.TEXT_NODE</c> or the children of any child
        /// node that is of type <c>Node.CDATA_SECTION_NODE</c>
        /// for the concatenation.
        /// </summary>
        /// <param name="node">The node to look at.</param>
        public static string GetChildText(Node node)
        {

            // is there anything to do?
            if (node == null) {
                return null;
            }

            // concatenate children text
            StringBuilder str = new StringBuilder();
            Node child = node.FirstChild;
            while (child != null) {
                short type = child.NodeType;
                if (type == NodeConstants.TEXT_NODE) {
                    str.Append(child.NodeValue);
                }
                else if (type == NodeConstants.CDATA_SECTION_NODE) {
                    str.Append(GetChildText(child));
                }
                child = child.NextSibling;
            }

            // return text value
            return str.ToString();
        }

        // getChildText(Node):String
        
        // return the name of this element
        public static string GetName(Node node)
        {
            return node.NodeName;
        }

        // getLocalName(Element):  String
        /// <summary>
        /// returns local name of this element if not null, otherwise
        /// returns the name of the node
        /// </summary>
        public static string GetLocalName(Node node)
        {
            string name = node.LocalName;
            return (name!=null)? name:node.NodeName;
        }

        // getLocalName(Element):  String
        public static Element GetParent(Element elem)
        {
            Node parent = elem.ParentNode;
            if (parent is Element)
                return (Element)parent;
            return null;
        }

        // getParent(Element):Element
        
        // get the Document of which this Node is a part
        public static Document GetDocument(Node node)
        {
            return node.OwnerDocument;
        }

        // getDocument(Node):Document
        
        // return this Document's root node
        public static Element GetRoot(Document doc)
        {
            return doc.DocumentElement;
        }

        // getRoot(Document(:  Element
        
        // some methods for handling attributes:
        
        // return the right attribute node
        public static Attr GetAttr(Element elem, string name)
        {
            return elem.GetAttributeNode(name);
        }

        // getAttr(Element, String):Attr
        
        // return the right attribute node
        public static Attr GetAttrNS(Element elem, string nsUri, string localName)
        {
            return elem.GetAttributeNodeNS(nsUri, localName);
        }

        // getAttrNS(Element, String):Attr
        
        // get all the attributes for an Element
        public static Attr[] GetAttrs(Element elem)
        {
            NamedNodeMap attrMap = elem.Attributes;
            Attr [] attrArray = new Attr[attrMap.Length];
            for (int i=0; i<attrMap.Length; i++)
                attrArray[i] = (Attr)attrMap.Item(i);
            return attrArray;
        }

        // getAttrs(Element):  Attr[]
        
        // get attribute's value
        public static string GetValue(Attr attribute)
        {
            return attribute.Value;
        }

        // getValue(Attr):String
        
        // It is noteworthy that, because of the way the DOM specs
        // work, the next two methods return the empty string (not
        // null!) when the attribute with the specified name does not
        // exist on an element.  Beware!
        
        // return the value of the attribute of the given element
        // with the given name
        public static string GetAttrValue(Element elem, string name)
        {
            return elem.GetAttribute(name);
        }

        // getAttr(Element, String):Attr
        
        // return the value of the attribute of the given element
        // with the given name
        public static string GetAttrValueTrimmed(Element elem, string name)
        {
            return XMLChar.Trim(elem.GetAttribute(name));
        }

        // getAttr(Element, String):Attr
        
        // return the value of the attribute of the given element
        // with the given name
        public static string GetAttrValueNS(Element elem, string nsUri, string localName)
        {
            return elem.GetAttributeNS(nsUri, localName);
        }

        // getAttrValueNS(Element, String):Attr
        
        // return the prefix
        public static string GetPrefix(Node node)
        {
            return node.Prefix;
        }

        // return the namespace URI
        public static string GetNamespaceURI(Node node)
        {
            return node.NamespaceURI;
        }

        // return annotation
        public static string GetAnnotation(Node node)
        {
            if (node is ElementImpl) {
                return ((ElementImpl)node).Annotation;
            }
            return null;
        }

        // return synthetic annotation
        public static string GetSyntheticAnnotation(Node node)
        {
            if (node is ElementImpl) {
                return ((ElementImpl)node).SyntheticAnnotation;
            }
            return null;
        }

        /// <summary>Creates a DOMException. On J2SE 1.4 and above the cause for the exception will be set.</summary>
        /// <remarks>PORT: Java calls Throwable.initCause through reflection; the cause is passed to the constructor.</remarks>
        public static DOMException CreateDOMException(short code, Exception cause)
        {
            return new DOMException(code, cause != null ? cause.Message : null, cause);
        }

        /// <summary>Creates an LSException. On J2SE 1.4 and above the cause for the exception will be set.</summary>
        /// <remarks>PORT: Java calls Throwable.initCause through reflection; the cause is passed to the constructor.</remarks>
        public static LSException CreateLSException(short code, Exception cause)
        {
            return new LSException(code, cause != null ? cause.Message : null, cause);
        }
    }
}
