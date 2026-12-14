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
// (org/apache/xerces/impl/xs/opti/SchemaDOM.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    public class SchemaDOM : DefaultDocument
    {
        internal const int relationsRowResizeFactor = 15;

        internal const int relationsColResizeFactor = 10;

        internal NodeImpl[][] relations;

        // parent must be an element in this scheme
        internal ElementImpl parent;

        internal int currLoc;

        internal int nextFreeLoc;

        internal new bool hidden;

        internal bool inCDATA;

        // for annotation support:
        private StringBuilder fAnnotationBuffer = null;

        public SchemaDOM()
        {
            Reset();
        }

        public virtual ElementImpl StartElement(QName element, XMLAttributes attributes, int line, int column, int offset)
        {
            ElementImpl node = new ElementImpl(line, column, offset);
            ProcessElement(element, attributes, node);
            // now the current node added, becomes the parent
            parent = node;
            return node;
        }

        public virtual ElementImpl EmptyElement(QName element, XMLAttributes attributes, int line, int column, int offset)
        {
            ElementImpl node = new ElementImpl(line, column, offset);
            ProcessElement(element, attributes, node);
            return node;
        }

        public virtual ElementImpl StartElement(QName element, XMLAttributes attributes, int line, int column)
        {
            return StartElement(element, attributes, line, column, -1);
        }

        public virtual ElementImpl EmptyElement(QName element, XMLAttributes attributes, int line, int column)
        {
            return EmptyElement(element, attributes, line, column, -1);
        }

        private void ProcessElement(QName element, XMLAttributes attributes, ElementImpl node)
        {

            // populate node
            node.prefix = element.prefix;
            node.localpart = element.localpart;
            node.rawname = element.rawname;
            node.uri = element.uri;
            node.schemaDOM = this;

            // set the attributes
            Attr[] attrs = new Attr[attributes.Length];
            for (int i1=0; i1<attributes.Length; i1++) {
                attrs[i1] = new AttrImpl(node,
                        attributes.GetPrefix(i1),
                        attributes.GetLocalName(i1),
                        attributes.GetQName(i1),
                        attributes.GetURI(i1),
                        attributes.GetValue(i1));
            }
            node.attrs = attrs;

            // check if array needs to be resized
            if (nextFreeLoc == relations.Length) {
                ResizeRelations();
            }

            // store the current parent
            //if (relations[currLoc][0] == null || relations[currLoc][0] != parent) {
            if (relations[currLoc][0] != parent) {
                relations[nextFreeLoc][0] = parent;
                currLoc = nextFreeLoc++;
            }

            // add the current node as child of parent
            bool foundPlace = false;
            int i = 1;
            for (i = 1; i<relations[currLoc].Length; i++) {
                if (relations[currLoc][i] == null) {
                    foundPlace = true;
                    break;
                }
            }

            if (!foundPlace) {
                ResizeRelations(currLoc);
            }
            relations[currLoc][i] = node;

            parent.parentRow = currLoc;
            node.row = currLoc;
            node.col = i;
        }

        public virtual void EndElement()
        {
            // the parent of current parent node becomes the parent
            // for the next node.
            currLoc = parent.row;
            parent = (ElementImpl)relations[currLoc][0];
        }

        // note that this will only be called within appinfo/documentation
        internal virtual void Comment(XMLString text)
        {
            fAnnotationBuffer.Append("<!--");
            if (text.length > 0) {
                fAnnotationBuffer.Append(text.ch, text.offset, text.length);
            }
            fAnnotationBuffer.Append("-->");
        }

        // note that this will only be called within appinfo/documentation
        internal virtual void ProcessingInstruction(string target, XMLString data)
        {
            fAnnotationBuffer.Append("<?").Append(target);
            if (data.length > 0) {
                fAnnotationBuffer.Append(' ').Append(data.ch, data.offset, data.length);
            }
            fAnnotationBuffer.Append("?>");
        }

        // note that this will only be called within appinfo/documentation
        internal virtual void Characters(XMLString text)
        {

            // escape characters if necessary
            if (!inCDATA) {
                StringBuilder annotationBuffer = fAnnotationBuffer;
                for (int i = text.offset; i < text.offset+text.length; ++i) {
                    char ch = text.ch[i];
                    if (ch == '&') {
                        annotationBuffer.Append("&amp;");
                    }
                    else if (ch == '<') {
                        annotationBuffer.Append("&lt;");
                    }
                    // character sequence "]]>" cannot appear in content,
                    // therefore we should escape '>'.
                    else if (ch == '>') {
                        annotationBuffer.Append("&gt;");
                    }
                    // If CR is part of the document's content, it
                    // must not be printed as a literal otherwise
                    // it would be normalized to LF when the document
                    // is reparsed.
                    else if (ch == '\r') {
                        annotationBuffer.Append("&#xD;");
                    }
                    else {
                        annotationBuffer.Append(ch);
                    }
                }
            }
            else {
                fAnnotationBuffer.Append(text.ch, text.offset, text.length);
            }
        }

        // note that this will only be called within appinfo/documentation
        internal virtual void CharactersRaw(string text)
        {
            fAnnotationBuffer.Append(text);
        }

        internal virtual void EndAnnotation(QName elemName, ElementImpl annotation)
        {
            fAnnotationBuffer.Append("\n</").Append(elemName.rawname).Append(">");
            annotation.fAnnotation = fAnnotationBuffer.ToString();
            // apparently, there is no sensible way of resetting these things
            fAnnotationBuffer = null;
        }

        internal virtual void EndAnnotationElement(QName elemName)
        {
            EndAnnotationElement(elemName.rawname);
        }

        internal virtual void EndAnnotationElement(string elemRawName)
        {
            fAnnotationBuffer.Append("</").Append(elemRawName).Append(">");
        }

        internal virtual void EndSyntheticAnnotationElement(QName elemName, bool complete)
        {
            EndSyntheticAnnotationElement(elemName.rawname, complete);
        }

        internal virtual void EndSyntheticAnnotationElement(string elemRawName, bool complete)
        {
            if(complete) {
                fAnnotationBuffer.Append("\n</").Append(elemRawName).Append(">");
                // note that this is always called after endElement on <annotation>'s
                // child and before endElement on annotation.
                // hence, we must make this the child of the current
                // parent's only child.
                parent.fSyntheticAnnotation = fAnnotationBuffer.ToString();

                // apparently, there is no sensible way of resetting
                // these things
                fAnnotationBuffer = null;
            } else      //capturing character calls
                fAnnotationBuffer.Append("</").Append(elemRawName).Append(">");
        }

        internal virtual void StartAnnotationCDATA()
        {
            inCDATA = true;
            fAnnotationBuffer.Append("<![CDATA[");
        }

        internal virtual void EndAnnotationCDATA()
        {
            fAnnotationBuffer.Append("]]>");
            inCDATA = false;
        }

        private void ResizeRelations()
        {
            NodeImpl[][] temp = new NodeImpl[relations.Length+relationsRowResizeFactor][];
            Array.Copy(relations, 0, temp, 0, relations.Length);
            for (int i = relations.Length ; i < temp.Length ; i++) {
                temp[i] = new NodeImpl[relationsColResizeFactor];
            }
            relations = temp;
        }

        private void ResizeRelations(int i)
        {
            NodeImpl[] temp = new NodeImpl[relations[i].Length+relationsColResizeFactor];
            Array.Copy(relations[i], 0, temp, 0, relations[i].Length);
            relations[i] = temp;
        }

        public virtual void Reset()
        {

            // help out the garbage collector
            if(relations != null)
                for(int i=0; i<relations.Length; i++)
                    for(int j=0; j<relations[i].Length; j++)
                        relations[i][j] = null;
            relations = new NodeImpl[relationsRowResizeFactor][];
            parent = new ElementImpl(0, 0, 0);
            parent.rawname = "DOCUMENT_NODE";
            currLoc = 0;
            nextFreeLoc = 1;
            inCDATA = false;
            for (int i=0; i<relationsRowResizeFactor; i++) {
                relations[i] = new NodeImpl[relationsColResizeFactor];
            }
            relations[currLoc][0] = parent;
        }

        public virtual void PrintDOM()
        {
            /*
             for (int i=0; i<relations.length; i++) {
             if (relations[i][0] != null) {
             for (int j=0; j<relations[i].length; j++) {
             if (relations[i][j] != null) {
             System.out.print(relations[i][j].nodeType+"-"+relations[i][j].parentRow+"  ");
             }
             }
             System.out.println("");
             }
             }
             */
            //traverse(getDocumentElement(), 0);
        }

        // debug methods
        public static void Traverse(Node node, int depth)
        {
            Indent(depth);
            Console.Out.Write("<"+node.NodeName);

            if (node.HasAttributes()) {
                NamedNodeMap attrs = node.Attributes;
                for (int i=0; i<attrs.Length; i++) {
                    Console.Out.Write("  "+((Attr)attrs.Item(i)).Name+"=\""+((Attr)attrs.Item(i)).Value+"\"");
                }
            }

            if (node.HasChildNodes()) {
                Console.Out.WriteLine(">");
                depth+=4;
                for (Node child = node.FirstChild; child != null; child = child.NextSibling) {
                    Traverse(child, depth);
                }
                depth-=4;
                Indent(depth);
                Console.Out.WriteLine("</"+node.NodeName+">");
            }
            else {
                Console.Out.WriteLine("/>");
            }
        }

        public static void Indent(int amount)
        {
            for (int i = 0; i < amount; i++) {
                Console.Out.Write(' ');
            }
        }

        // org.w3c.dom methods
        public override Element DocumentElement
        {
            get
            {
                // this returns a parent node, known to be an ElementImpl
                return (ElementImpl)relations[0][1];
            }
        }

        public override DOMImplementation Implementation
        {
            get
            {
                return SchemaDOMImplementation.GetDOMImplementation();
            }
        }

        // commence the serialization of an annotation
        internal virtual void StartAnnotation(QName elemName, XMLAttributes attributes, NamespaceContext namespaceContext)
        {
            StartAnnotation(elemName.rawname, attributes, namespaceContext);
        }

        internal virtual void StartAnnotation(string elemRawName, XMLAttributes attributes, NamespaceContext namespaceContext)
        {
            if(fAnnotationBuffer == null) fAnnotationBuffer = new StringBuilder(256);
            fAnnotationBuffer.Append("<").Append(elemRawName).Append(" ");

            // attributes are a bit of a pain.  To get this right, we have to keep track
            // of the namespaces we've seen declared, then examine the namespace context
            // for other namespaces so that we can also include them.
            // optimized for simplicity and the case that not many
            // namespaces are declared on this annotation...
            ArrayList namespaces = new ArrayList();
            for (int i = 0; i < attributes.Length; ++i) {
                string aValue = attributes.GetValue(i);
                string aPrefix = attributes.GetPrefix(i);
                string aQName = attributes.GetQName(i);
                // if it's xmlns:* or xmlns, must be a namespace decl
                if (aPrefix == XMLSymbols.PREFIX_XMLNS || aQName == XMLSymbols.PREFIX_XMLNS) {
                    namespaces.Add(aPrefix == XMLSymbols.PREFIX_XMLNS ?
                            attributes.GetLocalName(i) : XMLSymbols.EMPTY_STRING);
                }
                fAnnotationBuffer.Append(aQName).Append("=\"").Append(ProcessAttValue(aValue)).Append("\" ");
            }
            // now we have to look through currently in-scope namespaces to see what
            // wasn't declared here
            Enumeration currPrefixes = namespaceContext.AllPrefixes;
            while(currPrefixes.HasMoreElements()) {
                string prefix = (string)currPrefixes.NextElement();
                string uri = namespaceContext.GetURI(prefix);
                if (uri == null) {
                    uri = XMLSymbols.EMPTY_STRING;
                }
                if (!namespaces.Contains(prefix)) {
                    // have to declare this one
                    if(prefix == XMLSymbols.EMPTY_STRING) {
                        fAnnotationBuffer.Append("xmlns").Append("=\"").Append(ProcessAttValue(uri)).Append("\" ");
                    }
                    else {
                        fAnnotationBuffer.Append("xmlns:").Append(prefix).Append("=\"").Append(ProcessAttValue(uri)).Append("\" ");
                    }
                }
            }
            fAnnotationBuffer.Append(">\n");
        }

        internal virtual void StartAnnotationElement(QName elemName, XMLAttributes attributes)
        {
            StartAnnotationElement(elemName.rawname, attributes);
        }

        internal virtual void StartAnnotationElement(string elemRawName, XMLAttributes attributes)
        {
            fAnnotationBuffer.Append("<").Append(elemRawName);
            for(int i=0; i<attributes.Length; i++) {
                string aValue = attributes.GetValue(i);
                fAnnotationBuffer.Append(" ").Append(attributes.GetQName(i)).Append("=\"").Append(ProcessAttValue(aValue)).Append("\"");
            }
            fAnnotationBuffer.Append(">");
        }

        private static string ProcessAttValue(string original)
        {
            int length = original.Length;
            // normally, nothing will happen
            for (int i = 0; i < length; ++i) {
                char currChar = original[i];
                if (currChar == '"' || currChar == '<' || currChar == '&' ||
                        currChar == 0x09 || currChar == 0x0A || currChar == 0x0D) {
                    return EscapeAttValue(original, i);
                }
            }
            return original;
        }

        private static string EscapeAttValue(string original, int from)
        {
            int i;
            int length = original.Length;
            StringBuilder newVal = new StringBuilder(length);
            newVal.Append(original.Substring(0, from));
            for (i = from; i < length; ++i) {
                char currChar = original[i];
                if (currChar == '"') {
                    newVal.Append("&quot;");
                }
                else if (currChar == '<') {
                    newVal.Append("&lt;");
                }
                else if (currChar == '&') {
                    newVal.Append("&amp;");
                }
                // Must escape 0x09, 0x0A and 0x0D if they appear in attribute
                // value so that they may be round-tripped. They would otherwise
                // be transformed to a 0x20 during attribute value normalization.
                else if (currChar == 0x09) {
                    newVal.Append("&#x9;");
                }
                else if (currChar == 0x0A) {
                    newVal.Append("&#xA;");
                }
                else if (currChar == 0x0D) {
                    newVal.Append("&#xD;");
                }
                else {
                    newVal.Append(currChar);
                }
            }
            return newVal.ToString();
        }
    }
}
