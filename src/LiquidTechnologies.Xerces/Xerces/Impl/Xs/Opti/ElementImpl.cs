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
// (org/apache/xerces/impl/xs/opti/ElementImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    public class ElementImpl : DefaultElement
    {
        internal SchemaDOM schemaDOM;

        internal Attr[] attrs;

        internal int row;

        internal int col;

        internal int parentRow;

        internal int line;

        internal int column;

        internal int charOffset;

        internal string fAnnotation;

        internal string fSyntheticAnnotation;

        public ElementImpl(int line, int column, int offset)
        {
            row = -1;
            col = -1;
            parentRow = -1;
            nodeType = NodeConstants.ELEMENT_NODE;

            this.line = line;
            this.column = column;
            charOffset = offset;
        }

        public ElementImpl(int line, int column) : this(line, column, -1)
        {
        }

        public ElementImpl(string prefix, string localpart, string rawname, string uri, int line, int column, int offset) : base(prefix, localpart, rawname, uri, NodeConstants.ELEMENT_NODE)
        {

            row = -1;
            col = -1;
            parentRow = -1;

            this.line = line;
            this.column = column;
            charOffset = offset;
        }

        public ElementImpl(string prefix, string localpart, string rawname, string uri, int line, int column) : this(prefix, localpart, rawname, uri, line, column, -1)
        {
        }

        //
        // org.w3c.dom.Node methods
        //
        public override Document OwnerDocument
        {
            get
            {
                return schemaDOM;
            }
        }

        public override Node ParentNode
        {
            get
            {
                return schemaDOM.relations[row][0];
            }
        }

        public override bool HasChildNodes()
        {
            if (parentRow == -1) {
                return false;
            }
            else {
                return true;
            }
        }

        public override Node FirstChild
        {
            get
            {
                if (parentRow == -1) {
                    return null;
                }
                return schemaDOM.relations[parentRow][1];
            }
        }

        public override Node LastChild
        {
            get
            {
                if (parentRow == -1) {
                    return null;
                }
                int i=1;
                for (; i<schemaDOM.relations[parentRow].Length; i++) {
                    if (schemaDOM.relations[parentRow][i] == null) {
                        return schemaDOM.relations[parentRow][i-1];
                    }
                }
                if (i ==1) {
                    i++;
                }
                return schemaDOM.relations[parentRow][i-1];
            }
        }

        public override Node PreviousSibling
        {
            get
            {
                if (col == 1) {
                    return null;
                }
                return schemaDOM.relations[row][col-1];
            }
        }

        public override Node NextSibling
        {
            get
            {
                if (col == schemaDOM.relations[row].Length-1) {
                    return null;
                }
                return schemaDOM.relations[row][col+1];
            }
        }

        public override NamedNodeMap Attributes
        {
            get
            {
                return new NamedNodeMapImpl(attrs);
            }
        }

        public override bool HasAttributes()
        {
            return (attrs.Length == 0 ? false : true);
        }

        //
        // org.w3c.dom.Element methods
        //
        public override string TagName
        {
            get
            {
                return rawname;
            }
        }

        public override string GetAttribute(string name)
        {

            for (int i=0; i<attrs.Length; i++) {
                if (attrs[i].Name.Equals(name, StringComparison.Ordinal)) {
                    return attrs[i].Value;
                }
            }
            return "";
        }

        public override Attr GetAttributeNode(string name)
        {
            for (int i=0; i<attrs.Length; i++) {
                if (attrs[i].Name.Equals(name, StringComparison.Ordinal)) {
                    return attrs[i];
                }
            }
            return null;
        }

        public override string GetAttributeNS(string namespaceURI, string localName)
        {
            for (int i=0; i<attrs.Length; i++) {
                if (attrs[i].LocalName.Equals(localName, StringComparison.Ordinal) && NsEquals(attrs[i].NamespaceURI, namespaceURI)) {
                    return attrs[i].Value;
                }
            }
            return "";
        }

        public override Attr GetAttributeNodeNS(string namespaceURI, string localName)
        {
            for (int i=0; i<attrs.Length; i++) {
                if (attrs[i].Name.Equals(localName, StringComparison.Ordinal) && NsEquals(attrs[i].NamespaceURI, namespaceURI)) {
                    return attrs[i];
                }
            }
            return null;
        }

        public override bool HasAttribute(string name)
        {
            for (int i=0; i<attrs.Length; i++) {
                if (attrs[i].Name.Equals(name, StringComparison.Ordinal)) {
                    return true;
                }
            }
            return false;
        }

        public override bool HasAttributeNS(string namespaceURI, string localName)
        {
            for (int i=0; i<attrs.Length; i++) {
                if (attrs[i].Name.Equals(localName, StringComparison.Ordinal) && NsEquals(attrs[i].NamespaceURI, namespaceURI)) {
                    return true;
                }
            }
            return false;
        }

        public override void SetAttribute(string name, string value)
        {
            for (int i=0; i<attrs.Length; i++) {
                if (attrs[i].Name.Equals(name, StringComparison.Ordinal)) {
                    attrs[i].Value = value;
                    return;
                }
            }
        }

        /// <summary>Returns the line number.</summary>
        public virtual int LineNumber
        {
            get
            {
                return line;
            }
        }

        /// <summary>Returns the column number.</summary>
        public virtual int ColumnNumber
        {
            get
            {
                return column;
            }
        }

        /// <summary>Returns the character offset.</summary>
        public virtual int CharacterOffset
        {
            get
            {
                return charOffset;
            }
        }

        public virtual string Annotation
        {
            get
            {
                return fAnnotation;
            }
        }

        public virtual string SyntheticAnnotation
        {
            get
            {
                return fSyntheticAnnotation;
            }
        }

        /// <summary>Compares two namespace URIs with an extra case for null entries</summary>
        private static bool NsEquals(string nsURI_1, string nsURI_2)
        {
            if (nsURI_1 == null) {
                return (nsURI_2 == null);
            }
            else {
                return nsURI_1.Equals(nsURI_2, StringComparison.Ordinal);
            }
        }
    }
}
