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
// (org/apache/xerces/dom/DeferredDocumentImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Dom.DeferredNodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// The Document interface represents the entire HTML or XML document.
    /// Conceptually, it is the root of the document tree, and provides the
    /// primary access to the document's data.
    ///
    /// Since elements, text nodes, comments, processing instructions,
    /// etc. cannot exist outside the context of a Document, the Document
    /// interface also contains the factory methods needed to create these
    /// objects. The Node objects created have a ownerDocument attribute
    /// which associates them with the Document within whose context they
    /// were created.
    ///
    /// </summary>
    public class DeferredDocumentImpl : DocumentImpl, DeferredNode
    {
        // debugging
        /// <summary>To include code for printing the ref count tables.</summary>
        private static readonly bool DEBUG_PRINT_REF_COUNTS = false;

        /// <summary>To include code for printing the internal tables.</summary>
        private static readonly bool DEBUG_PRINT_TABLES = false;

        /// <summary>To debug identifiers set to true and recompile.</summary>
        private static readonly bool DEBUG_IDS = false;

        // protected
        /// <summary>Chunk shift.</summary>
        protected internal const int CHUNK_SHIFT = 11;

        // 2^11 = 2k
        /// <summary>Chunk size.</summary>
        protected internal const int CHUNK_SIZE = (1 << CHUNK_SHIFT);

        /// <summary>Chunk mask.</summary>
        protected internal const int CHUNK_MASK = CHUNK_SIZE - 1;

        /// <summary>Initial chunk size.</summary>
        protected internal const int INITIAL_CHUNK_COUNT = (1 << (16 - CHUNK_SHIFT));

        // 2^16 = 64k
        
        //
        // Data
        //
        
        // lazy-eval information
        // To maximize memory consumption the actual semantic of these fields vary
        // depending on the node type.
        /// <summary>Node count.</summary>
        protected internal int fNodeCount = 0;

        /// <summary>Node types.</summary>
        protected internal int[][] fNodeType;

        /// <summary>Node names.</summary>
        protected internal object[][] fNodeName;

        /// <summary>Node values.</summary>
        protected internal object[][] fNodeValue;

        /// <summary>Node parents.</summary>
        protected internal int[][] fNodeParent;

        /// <summary>Node first children.</summary>
        protected internal int[][] fNodeLastChild;

        /// <summary>Node prev siblings.</summary>
        protected internal int[][] fNodePrevSib;

        /// <summary>Node namespace URI.</summary>
        protected internal object[][] fNodeURI;

        /// <summary>Extra data.</summary>
        protected internal int[][] fNodeExtra;

        /// <summary>Identifier count.</summary>
        protected internal int fIdCount;

        /// <summary>Identifier name indexes.</summary>
        protected internal string[] fIdName;

        /// <summary>Identifier element indexes.</summary>
        protected internal int[] fIdElement;

        // Implementation Note: The deferred element and attribute must know how to
        // interpret the int representing the qname.
        /// <summary>DOM2: For namespace support in the deferred case.</summary>
        protected internal bool fNamespacesEnabled = false;

        //
        // private data
        //
        private readonly StringBuilder fBufferStr = new StringBuilder();

        private readonly ArrayList fStrChunks = new ArrayList();

        //
        // Constructors
        //
        /// <summary>
        /// NON-DOM: Actually creating a Document is outside the DOM's spec,
        /// since it has to operate in terms of a particular implementation.
        /// </summary>
        public DeferredDocumentImpl() : this(false)
        {
        }

        // <init>()
        /// <summary>
        /// NON-DOM: Actually creating a Document is outside the DOM's spec,
        /// since it has to operate in terms of a particular implementation.
        /// </summary>
        public DeferredDocumentImpl(bool namespacesEnabled) : this(namespacesEnabled, false)
        {
        }

        // <init>(boolean)
        /// <summary>Experimental constructor.</summary>
        public DeferredDocumentImpl(bool namespaces, bool grammarAccess) : base(grammarAccess)
        {


            NeedsSyncData(true);
            NeedsSyncChildren(true);

            fNamespacesEnabled = namespaces;
        }

        // <init>(boolean,boolean)
        
        //
        // Public methods
        //
        /// <summary>
        /// Retrieve information describing the abilities of this particular
        /// DOM implementation. Intended to support applications that may be
        /// using DOMs retrieved from several different sources, potentially
        /// with different underlying representations.
        /// </summary>
        public override DOMImplementation Implementation
        {
            get
            {
                // Currently implemented as a singleton, since it's hardcoded
                // information anyway.
                return DeferredDOMImplementationImpl.GetDOMImplementation();
            }
        }

        /// <summary>Returns the cached parser.getNamespaces() value.</summary>
        internal virtual bool NamespacesEnabled
        {
            get
            {
                return fNamespacesEnabled;
            }
            set
            {
                fNamespacesEnabled = value;
            }
        }

        // internal factory methods
        /// <summary>Creates a document node in the table.</summary>
        public virtual int CreateDeferredDocument()
        {
            int nodeIndex = CreateNode(NodeConstants.DOCUMENT_NODE);
            return nodeIndex;
        }

        /// <summary>Creates a doctype.</summary>
        public virtual int CreateDeferredDocumentType(string rootElementName, string publicId, string systemId)
        {

            // create node
            int nodeIndex = CreateNode(NodeConstants.DOCUMENT_TYPE_NODE);
            int chunk     = nodeIndex >> CHUNK_SHIFT;
            int index     = nodeIndex & CHUNK_MASK;

            // save name, public id, system id
            SetChunkValue(fNodeName, rootElementName, chunk, index);
            SetChunkValue(fNodeValue, publicId, chunk, index);
            SetChunkValue(fNodeURI, systemId, chunk, index);

            // return node index
            return nodeIndex;
        }

        // createDeferredDocumentType(String,String,String):int
        public virtual void SetInternalSubset(int doctypeIndex, string subset)
        {
            int chunk     = doctypeIndex >> CHUNK_SHIFT;
            int index     = doctypeIndex & CHUNK_MASK;

            // create extra data node to store internal subset
            int extraDataIndex = CreateNode(NodeConstants.DOCUMENT_TYPE_NODE);
            int echunk = extraDataIndex >> CHUNK_SHIFT;
            int eindex = extraDataIndex & CHUNK_MASK;
            SetChunkIndex(fNodeExtra, extraDataIndex, chunk, index);
            SetChunkValue(fNodeValue, subset, echunk, eindex);
        }

        /// <summary>Creates a notation in the table.</summary>
        public virtual int CreateDeferredNotation(string notationName, string publicId, string systemId, string baseURI)
        {

            // create node
            int nodeIndex = CreateNode(NodeConstants.NOTATION_NODE);
            int chunk     = nodeIndex >> CHUNK_SHIFT;
            int index     = nodeIndex & CHUNK_MASK;


            // create extra data node
            int extraDataIndex = CreateNode(NodeConstants.NOTATION_NODE);
            int echunk = extraDataIndex >> CHUNK_SHIFT;
            int eindex = extraDataIndex & CHUNK_MASK;

            // save name, public id, system id, and notation name
            SetChunkValue(fNodeName, notationName, chunk, index);
            SetChunkValue(fNodeValue, publicId, chunk, index);
            SetChunkValue(fNodeURI, systemId, chunk, index);

            // in extra data node set baseURI value
            SetChunkIndex(fNodeExtra, extraDataIndex, chunk, index);
            SetChunkValue(fNodeName, baseURI, echunk, eindex);

            // return node index
            return nodeIndex;
        }

        // createDeferredNotation(String,String,String):int
        /// <summary>Creates an entity in the table.</summary>
        public virtual int CreateDeferredEntity(string entityName, string publicId, string systemId, string notationName, string baseURI)
        {
            // create node
            int nodeIndex = CreateNode(NodeConstants.ENTITY_NODE);
            int chunk     = nodeIndex >> CHUNK_SHIFT;
            int index     = nodeIndex & CHUNK_MASK;

            // create extra data node
            int extraDataIndex = CreateNode(NodeConstants.ENTITY_NODE);
            int echunk = extraDataIndex >> CHUNK_SHIFT;
            int eindex = extraDataIndex & CHUNK_MASK;

            // save name, public id, system id, and notation name
            SetChunkValue(fNodeName, entityName, chunk, index);
            SetChunkValue(fNodeValue, publicId, chunk, index);
            SetChunkValue(fNodeURI, systemId, chunk, index);
            SetChunkIndex(fNodeExtra, extraDataIndex, chunk, index);
            // set other values in the extra chunk
            // notation
            SetChunkValue(fNodeName, notationName, echunk, eindex);
            // version  L3
            SetChunkValue(fNodeValue, null, echunk, eindex);
            // encoding L3
            SetChunkValue(fNodeURI, null, echunk, eindex);


            int extraDataIndex2 = CreateNode(NodeConstants.ENTITY_NODE);
            int echunk2 = extraDataIndex2 >> CHUNK_SHIFT;
            int eindex2 = extraDataIndex2 & CHUNK_MASK;

            SetChunkIndex(fNodeExtra, extraDataIndex2, echunk, eindex);

            // baseURI
            SetChunkValue(fNodeName, baseURI, echunk2, eindex2);

            // return node index
            return nodeIndex;
        }

        // createDeferredEntity(String,String,String,String):int
        public virtual string GetDeferredEntityBaseURI(int entityIndex)
        {
            if (entityIndex != -1) {
                int extraDataIndex = GetNodeExtra(entityIndex, false);
                extraDataIndex = GetNodeExtra(extraDataIndex, false);
                return GetNodeName(extraDataIndex, false);
            }
            return null;
        }

        // DOM Level 3: setting encoding and version
        public virtual void SetEntityInfo(int currentEntityDecl, string version, string encoding)
        {
            int eNodeIndex = GetNodeExtra(currentEntityDecl, false);
            if (eNodeIndex !=-1) {
                int echunk = eNodeIndex >> CHUNK_SHIFT;
                int eindex = eNodeIndex & CHUNK_MASK;
                SetChunkValue(fNodeValue, version, echunk, eindex);
                SetChunkValue(fNodeURI, encoding, echunk, eindex);
            }
        }

        // DOM Level 3: sets element TypeInfo
        public virtual void SetTypeInfo(int elementNodeIndex, object type)
        {
            int elementChunk     = elementNodeIndex >> CHUNK_SHIFT;
            int elementIndex     = elementNodeIndex & CHUNK_MASK;
            SetChunkValue(fNodeValue, type, elementChunk, elementIndex);
        }

        /// <summary>
        /// DOM Internal
        ///
        /// An attribute specifying the actual encoding of this document. This is
        /// <c>null</c> otherwise.
        /// <br> This attribute represents the property [character encoding scheme]
        /// defined in .
        /// </summary>
        public virtual void SetInputEncoding(int currentEntityDecl, string value)
        {
            // get first extra data chunk
            int nodeIndex = GetNodeExtra(currentEntityDecl, false);
            // get second extra data chunk
            int extraDataIndex = GetNodeExtra(nodeIndex, false);

            int echunk = extraDataIndex >> CHUNK_SHIFT;
            int eindex = extraDataIndex & CHUNK_MASK;

            SetChunkValue(fNodeValue, value, echunk, eindex);
        }

        /// <summary>Creates an entity reference node in the table.</summary>
        public virtual int CreateDeferredEntityReference(string name, string baseURI)
        {

            // create node
            int nodeIndex = CreateNode(NodeConstants.ENTITY_REFERENCE_NODE);
            int chunk     = nodeIndex >> CHUNK_SHIFT;
            int index     = nodeIndex & CHUNK_MASK;
            SetChunkValue(fNodeName, name, chunk, index);
            SetChunkValue(fNodeValue, baseURI, chunk, index);

            // return node index
            return nodeIndex;
        }

        // createDeferredEntityReference(String):int
        /// <summary>Creates an element node with a URI in the table and type information.</summary>
        [Obsolete("Deprecated.")]
        public virtual int CreateDeferredElement(string elementURI, string elementName, object type)
        {

            // create node
            int elementNodeIndex = CreateNode(NodeConstants.ELEMENT_NODE);
            int elementChunk     = elementNodeIndex >> CHUNK_SHIFT;
            int elementIndex     = elementNodeIndex & CHUNK_MASK;
            SetChunkValue(fNodeName, elementName, elementChunk, elementIndex);
            SetChunkValue(fNodeURI, elementURI, elementChunk, elementIndex);
            SetChunkValue(fNodeValue, type, elementChunk, elementIndex);

            // return node index
            return elementNodeIndex;
        }

        // createDeferredElement(String,String,Object):int
        /// <summary>Creates an element node in the table.</summary>
        [Obsolete("Deprecated.")]
        public virtual int CreateDeferredElement(string elementName)
        {
            return CreateDeferredElement(null, elementName);
        }

        /// <summary>Creates an element node with a URI in the table.</summary>
        public virtual int CreateDeferredElement(string elementURI, string elementName)
        {

            // create node
            int elementNodeIndex = CreateNode(NodeConstants.ELEMENT_NODE);
            int elementChunk     = elementNodeIndex >> CHUNK_SHIFT;
            int elementIndex     = elementNodeIndex & CHUNK_MASK;
            SetChunkValue(fNodeName, elementName, elementChunk, elementIndex);
            SetChunkValue(fNodeURI, elementURI, elementChunk, elementIndex);

            // return node index
            return elementNodeIndex;
        }

        // createDeferredElement(String,String):int
        /// <summary>This method is used by the DOMParser to create attributes.</summary>
        /// <param name="elementNodeIndex"></param>
        /// <param name="attrName"></param>
        /// <param name="attrURI"></param>
        /// <param name="attrValue"></param>
        /// <param name="specified"></param>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns>int</returns>
        public virtual int SetDeferredAttribute(int elementNodeIndex, string attrName, string attrURI, string attrValue, bool specified, bool id, object type)
        {

            // create attribute
            int attrNodeIndex = CreateDeferredAttribute(attrName, attrURI, attrValue, specified);
            int attrChunk = attrNodeIndex >> CHUNK_SHIFT;
            int attrIndex = attrNodeIndex & CHUNK_MASK;
            // set attribute's parent to element
            SetChunkIndex(fNodeParent, elementNodeIndex, attrChunk, attrIndex);

            int elementChunk = elementNodeIndex >> CHUNK_SHIFT;
            int elementIndex = elementNodeIndex & CHUNK_MASK;

            // get element's last attribute
            int lastAttrNodeIndex = GetChunkIndex(fNodeExtra, elementChunk, elementIndex);
            if (lastAttrNodeIndex != 0) {
                // add link from new attribute to last attribute
                SetChunkIndex(fNodePrevSib, lastAttrNodeIndex, attrChunk, attrIndex);
            }
            // add link from element to new last attribute
            SetChunkIndex(fNodeExtra, attrNodeIndex, elementChunk, elementIndex);

            int extra = GetChunkIndex(fNodeExtra, attrChunk, attrIndex);
            if (id) {
                extra = extra | ID;
                SetChunkIndex(fNodeExtra, extra, attrChunk, attrIndex);
                string value = GetChunkValue(fNodeValue, attrChunk, attrIndex);
                PutIdentifier(value, elementNodeIndex);
            }
            // store type information
            if (type != null) {
                int extraDataIndex = CreateNode(DeferredNodeConstants.TYPE_NODE);
                int echunk = extraDataIndex >> CHUNK_SHIFT;
                int eindex = extraDataIndex & CHUNK_MASK;

                SetChunkIndex(fNodeLastChild, extraDataIndex, attrChunk, attrIndex);
                SetChunkValue(fNodeValue, type, echunk, eindex);
            }

            // return node index
            return attrNodeIndex;
        }

        /// <summary>Sets an attribute on an element node.</summary>
        [Obsolete("Deprecated.")]
        public virtual int SetDeferredAttribute(int elementNodeIndex, string attrName, string attrURI, string attrValue, bool specified)
        {
            // create attribute
            int attrNodeIndex = CreateDeferredAttribute(attrName, attrURI,
                                                        attrValue, specified);
            int attrChunk = attrNodeIndex >> CHUNK_SHIFT;
            int attrIndex  = attrNodeIndex & CHUNK_MASK;
            // set attribute's parent to element
            SetChunkIndex(fNodeParent, elementNodeIndex, attrChunk, attrIndex);

            int elementChunk     = elementNodeIndex >> CHUNK_SHIFT;
            int elementIndex     = elementNodeIndex & CHUNK_MASK;

            // get element's last attribute
            int lastAttrNodeIndex = GetChunkIndex(fNodeExtra,
                                                  elementChunk, elementIndex);
            if (lastAttrNodeIndex != 0) {
                // add link from new attribute to last attribute
                SetChunkIndex(fNodePrevSib, lastAttrNodeIndex,
                              attrChunk, attrIndex);
            }
            // add link from element to new last attribute
            SetChunkIndex(fNodeExtra, attrNodeIndex,
                          elementChunk, elementIndex);

            // return node index
            return attrNodeIndex;
        }

        // setDeferredAttribute(int,String,String,String,boolean):int
        /// <summary>Creates an attribute in the table.</summary>
        public virtual int CreateDeferredAttribute(string attrName, string attrValue, bool specified)
        {
            return CreateDeferredAttribute(attrName, null, attrValue, specified);
        }

        /// <summary>Creates an attribute with a URI in the table.</summary>
        public virtual int CreateDeferredAttribute(string attrName, string attrURI, string attrValue, bool specified)
        {

            // create node
            int nodeIndex = CreateNode(NodeConstants.ATTRIBUTE_NODE);
            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            SetChunkValue(fNodeName, attrName, chunk, index);
            SetChunkValue(fNodeURI, attrURI, chunk, index);
            SetChunkValue(fNodeValue, attrValue, chunk, index);
            int extra = specified ? SPECIFIED : 0;
            SetChunkIndex(fNodeExtra, extra, chunk, index);

            // return node index
            return nodeIndex;
        }

        // createDeferredAttribute(String,String,String,boolean):int
        /// <summary>Creates an element definition in the table.</summary>
        public virtual int CreateDeferredElementDefinition(string elementName)
        {

            // create node
            int nodeIndex = CreateNode(NodeImpl.ELEMENT_DEFINITION_NODE);
            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            SetChunkValue(fNodeName, elementName, chunk, index);

            // return node index
            return nodeIndex;
        }

        // createDeferredElementDefinition(String):int
        /// <summary>Creates a text node in the table.</summary>
        public virtual int CreateDeferredTextNode(string data, bool ignorableWhitespace)
        {

            // create node
            int nodeIndex = CreateNode(NodeConstants.TEXT_NODE);
            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            SetChunkValue(fNodeValue, data, chunk, index);
            // use extra to store ignorableWhitespace info
            SetChunkIndex(fNodeExtra, ignorableWhitespace ?  1 : 0, chunk, index);

            // return node index
            return nodeIndex;
        }

        // createDeferredTextNode(String,boolean):int
        /// <summary>Creates a CDATA section node in the table.</summary>
        public virtual int CreateDeferredCDATASection(string data)
        {

            // create node
            int nodeIndex = CreateNode(NodeConstants.CDATA_SECTION_NODE);
            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            SetChunkValue(fNodeValue, data, chunk, index);

            // return node index
            return nodeIndex;
        }

        // createDeferredCDATASection(String):int
        /// <summary>Creates a processing instruction node in the table.</summary>
        public virtual int CreateDeferredProcessingInstruction(string target, string data)
        {
            // create node
            int nodeIndex = CreateNode(NodeConstants.PROCESSING_INSTRUCTION_NODE);
            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            SetChunkValue(fNodeName, target, chunk, index);
            SetChunkValue(fNodeValue, data, chunk, index);
            // return node index
            return nodeIndex;
        }

        // createDeferredProcessingInstruction(String,String):int
        /// <summary>Creates a comment node in the table.</summary>
        public virtual int CreateDeferredComment(string data)
        {

            // create node
            int nodeIndex = CreateNode(NodeConstants.COMMENT_NODE);
            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            SetChunkValue(fNodeValue, data, chunk, index);

            // return node index
            return nodeIndex;
        }

        // createDeferredComment(String):int
        /// <summary>Creates a clone of the specified node.</summary>
        public virtual int CloneNode(int nodeIndex, bool deep)
        {

            // clone immediate node

            int nchunk = nodeIndex >> CHUNK_SHIFT;
            int nindex = nodeIndex & CHUNK_MASK;
            int nodeType = fNodeType[nchunk][nindex];
            int cloneIndex = CreateNode((short)nodeType);
            int cchunk = cloneIndex >> CHUNK_SHIFT;
            int cindex = cloneIndex & CHUNK_MASK;
            SetChunkValue(fNodeName, fNodeName[nchunk][nindex], cchunk, cindex);
            SetChunkValue(fNodeValue, fNodeValue[nchunk][nindex], cchunk, cindex);
            SetChunkValue(fNodeURI, fNodeURI[nchunk][nindex], cchunk, cindex);
            int extraIndex = fNodeExtra[nchunk][nindex];
            if (extraIndex != -1) {
                if (nodeType != NodeConstants.ATTRIBUTE_NODE && nodeType != NodeConstants.TEXT_NODE) {
                    extraIndex = CloneNode(extraIndex, false);
                }
                SetChunkIndex(fNodeExtra, extraIndex, cchunk, cindex);
            }

            // clone and attach children
            if (deep) {
                int prevIndex = -1;
                int childIndex = GetLastChild(nodeIndex, false);
                while (childIndex != -1) {
                    int clonedChildIndex = CloneNode(childIndex, deep);
                    InsertBefore(cloneIndex, clonedChildIndex, prevIndex);
                    prevIndex = clonedChildIndex;
                    childIndex = GetRealPrevSibling(childIndex, false);
                }


            }

            // return cloned node index
            return cloneIndex;
        }

        // cloneNode(int,boolean):int
        /// <summary>Appends a child to the specified parent in the table.</summary>
        public virtual void AppendChild(int parentIndex, int childIndex)
        {

            // append parent index
            int pchunk = parentIndex >> CHUNK_SHIFT;
            int pindex = parentIndex & CHUNK_MASK;
            int cchunk = childIndex >> CHUNK_SHIFT;
            int cindex = childIndex & CHUNK_MASK;
            SetChunkIndex(fNodeParent, parentIndex, cchunk, cindex);

            // set previous sibling of new child
            int olast = GetChunkIndex(fNodeLastChild, pchunk, pindex);
            SetChunkIndex(fNodePrevSib, olast, cchunk, cindex);

            // update parent's last child
            SetChunkIndex(fNodeLastChild, childIndex, pchunk, pindex);
        }

        // appendChild(int,int)
        /// <summary>Adds an attribute node to the specified element.</summary>
        public virtual int SetAttributeNode(int elemIndex, int attrIndex)
        {

            int echunk = elemIndex >> CHUNK_SHIFT;
            int eindex = elemIndex & CHUNK_MASK;
            int achunk = attrIndex >> CHUNK_SHIFT;
            int aindex = attrIndex & CHUNK_MASK;

            // see if this attribute is already here
            string attrName = GetChunkValue(fNodeName, achunk, aindex);
            int oldAttrIndex = GetChunkIndex(fNodeExtra, echunk, eindex);
            int nextIndex = -1;
            int oachunk = -1;
            int oaindex = -1;
            while (oldAttrIndex != -1) {
                oachunk = oldAttrIndex >> CHUNK_SHIFT;
                oaindex = oldAttrIndex & CHUNK_MASK;
                string oldAttrName = GetChunkValue(fNodeName, oachunk, oaindex);
                if (oldAttrName.Equals(attrName, StringComparison.Ordinal)) {
                    break;
                }
                nextIndex = oldAttrIndex;
                oldAttrIndex = GetChunkIndex(fNodePrevSib, oachunk, oaindex);
            }

            // remove old attribute
            if (oldAttrIndex != -1) {

                // patch links
                int prevIndex1 = GetChunkIndex(fNodePrevSib, oachunk, oaindex);
                if (nextIndex == -1) {
                    SetChunkIndex(fNodeExtra, prevIndex1, echunk, eindex);
                }
                else {
                    int pchunk = nextIndex >> CHUNK_SHIFT;
                    int pindex = nextIndex & CHUNK_MASK;
                    SetChunkIndex(fNodePrevSib, prevIndex1, pchunk, pindex);
                }

                // remove connections to siblings
                ClearChunkIndex(fNodeType, oachunk, oaindex);
                ClearChunkValue(fNodeName, oachunk, oaindex);
                ClearChunkValue(fNodeValue, oachunk, oaindex);
                ClearChunkIndex(fNodeParent, oachunk, oaindex);
                ClearChunkIndex(fNodePrevSib, oachunk, oaindex);
                int attrTextIndex =
                    ClearChunkIndex(fNodeLastChild, oachunk, oaindex);
                int atchunk = attrTextIndex >> CHUNK_SHIFT;
                int atindex = attrTextIndex & CHUNK_MASK;
                ClearChunkIndex(fNodeType, atchunk, atindex);
                ClearChunkValue(fNodeValue, atchunk, atindex);
                ClearChunkIndex(fNodeParent, atchunk, atindex);
                ClearChunkIndex(fNodeLastChild, atchunk, atindex);
            }

            // add new attribute
            int prevIndex = GetChunkIndex(fNodeExtra, echunk, eindex);
            SetChunkIndex(fNodeExtra, attrIndex, echunk, eindex);
            SetChunkIndex(fNodePrevSib, prevIndex, achunk, aindex);

            // return
            return oldAttrIndex;
        }

        // setAttributeNode(int,int):int
        /// <summary>Adds an attribute node to the specified element.</summary>
        public virtual void SetIdAttributeNode(int elemIndex, int attrIndex)
        {

            int chunk = attrIndex >> CHUNK_SHIFT;
            int index = attrIndex & CHUNK_MASK;
            int extra = GetChunkIndex(fNodeExtra, chunk, index);
            extra = extra | ID;
            SetChunkIndex(fNodeExtra, extra, chunk, index);

            string value = GetChunkValue(fNodeValue, chunk, index);
            PutIdentifier(value, elemIndex);
        }

        /// <summary>Sets type of attribute</summary>
        public virtual void SetIdAttribute(int attrIndex)
        {

            int chunk = attrIndex >> CHUNK_SHIFT;
            int index = attrIndex & CHUNK_MASK;
            int extra = GetChunkIndex(fNodeExtra, chunk, index);
            extra = extra | ID;
            SetChunkIndex(fNodeExtra, extra, chunk, index);
        }

        /// <summary>Inserts a child before the specified node in the table.</summary>
        public virtual int InsertBefore(int parentIndex, int newChildIndex, int refChildIndex)
        {

            if (refChildIndex == -1) {
                AppendChild(parentIndex, newChildIndex);
                return newChildIndex;
            }

            int nchunk = newChildIndex >> CHUNK_SHIFT;
            int nindex = newChildIndex & CHUNK_MASK;
            int rchunk = refChildIndex >> CHUNK_SHIFT;
            int rindex = refChildIndex & CHUNK_MASK;
            int previousIndex = GetChunkIndex(fNodePrevSib, rchunk, rindex);
            SetChunkIndex(fNodePrevSib, newChildIndex, rchunk, rindex);
            SetChunkIndex(fNodePrevSib, previousIndex, nchunk, nindex);

            return newChildIndex;
        }

        // insertBefore(int,int,int):int
        /// <summary>Sets the last child of the parentIndex to childIndex.</summary>
        public virtual void SetAsLastChild(int parentIndex, int childIndex)
        {
            int pchunk = parentIndex >> CHUNK_SHIFT;
            int pindex = parentIndex & CHUNK_MASK;
            SetChunkIndex(fNodeLastChild, childIndex, pchunk, pindex);
        }

        // setAsLastChild(int,int)
        /// <summary>
        /// Returns the parent node of the given node.
        /// <em>Calling this method does not free the parent index.</em>
        /// </summary>
        public virtual int GetParentNode(int nodeIndex)
        {
            return GetParentNode(nodeIndex, false);
        }

        /// <summary>Returns the parent node of the given node.</summary>
        /// <param name="free">True to free parent node.</param>
        public virtual int GetParentNode(int nodeIndex, bool free)
        {

            if (nodeIndex == -1) {
                return -1;
            }

            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            return free ? ClearChunkIndex(fNodeParent, chunk, index)
                        : GetChunkIndex(fNodeParent, chunk, index);
        }

        // getParentNode(int):int
        /// <summary>Returns the last child of the given node.</summary>
        public virtual int GetLastChild(int nodeIndex)
        {
            return GetLastChild(nodeIndex, true);
        }

        /// <summary>Returns the last child of the given node.</summary>
        /// <param name="free">True to free child index.</param>
        public virtual int GetLastChild(int nodeIndex, bool free)
        {

            if (nodeIndex == -1) {
                return -1;
            }

            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            return free ? ClearChunkIndex(fNodeLastChild, chunk, index)
                        : GetChunkIndex(fNodeLastChild, chunk, index);
        }

        // getLastChild(int,boolean):int
        /// <summary>
        /// Returns the prev sibling of the given node.
        /// This is post-normalization of Text Nodes.
        /// </summary>
        public virtual int GetPrevSibling(int nodeIndex)
        {
            return GetPrevSibling(nodeIndex, true);
        }

        /// <summary>Returns the prev sibling of the given node.</summary>
        /// <param name="free">True to free sibling index.</param>
        public virtual int GetPrevSibling(int nodeIndex, bool free)
        {

            if (nodeIndex == -1) {
                return -1;
            }

            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            int type = GetChunkIndex(fNodeType, chunk, index);
            if (type == NodeConstants.TEXT_NODE) {
                do {
                    nodeIndex = GetChunkIndex(fNodePrevSib, chunk, index);
                    if (nodeIndex == -1) {
                        break;
                    }
                    chunk = nodeIndex >> CHUNK_SHIFT;
                    index = nodeIndex & CHUNK_MASK;
                    type = GetChunkIndex(fNodeType, chunk, index);
                } while (type == NodeConstants.TEXT_NODE);
            }
            else {
                nodeIndex = GetChunkIndex(fNodePrevSib, chunk, index);
            }

            return nodeIndex;
        }

        // getPrevSibling(int,boolean):int
        /// <summary>
        /// Returns the <i>real</i> prev sibling of the given node,
        /// directly from the data structures. Used by TextImpl#getNodeValue()
        /// to normalize values.
        /// </summary>
        public virtual int GetRealPrevSibling(int nodeIndex)
        {
            return GetRealPrevSibling(nodeIndex, true);
        }

        /// <summary>Returns the <i>real</i> prev sibling of the given node.</summary>
        /// <param name="free">True to free sibling index.</param>
        public virtual int GetRealPrevSibling(int nodeIndex, bool free)
        {

            if (nodeIndex == -1) {
                return -1;
            }

            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            return free ? ClearChunkIndex(fNodePrevSib, chunk, index)
                        : GetChunkIndex(fNodePrevSib, chunk, index);
        }

        // getReadPrevSibling(int,boolean):int
        /// <summary>
        /// Returns the index of the element definition in the table
        /// with the specified name index, or -1 if no such definition
        /// exists.
        /// </summary>
        public virtual int LookupElementDefinition(string elementName)
        {

            if (fNodeCount > 1) {

                // find doctype
                int docTypeIndex = -1;
                int nchunk = 0;
                int nindex = 0;
                for (int index = GetChunkIndex(fNodeLastChild, nchunk, nindex);
                     index != -1;
                     index = GetChunkIndex(fNodePrevSib, nchunk, nindex)) {

                    nchunk = index >> CHUNK_SHIFT;
                    nindex = index  & CHUNK_MASK;
                    if (GetChunkIndex(fNodeType, nchunk, nindex) == NodeConstants.DOCUMENT_TYPE_NODE) {
                        docTypeIndex = index;
                        break;
                    }
                }

                // find element definition
                if (docTypeIndex == -1) {
                    return -1;
                }
                nchunk = docTypeIndex >> CHUNK_SHIFT;
                nindex = docTypeIndex & CHUNK_MASK;
                for (int index = GetChunkIndex(fNodeLastChild, nchunk, nindex);
                     index != -1;
                     index = GetChunkIndex(fNodePrevSib, nchunk, nindex)) {

                    nchunk = index >> CHUNK_SHIFT;
                    nindex = index & CHUNK_MASK;
                    if (GetChunkIndex(fNodeType, nchunk, nindex) ==
                                               NodeImpl.ELEMENT_DEFINITION_NODE
                     && GetChunkValue(fNodeName, nchunk, nindex) == elementName) {
                        return index;
                    }
                }
            }

            return -1;
        }

        // lookupElementDefinition(String):int
        /// <summary>Instantiates the requested node object.</summary>
        public virtual DeferredNode GetNodeObject(int nodeIndex)
        {

            // is there anything to do?
            if (nodeIndex == -1) {
                return null;
            }

            // get node type
            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            int type = GetChunkIndex(fNodeType, chunk, index);
            if (type != NodeConstants.TEXT_NODE && type != NodeConstants.CDATA_SECTION_NODE) {
                ClearChunkIndex(fNodeType, chunk, index);
            }

            // create new node
            DeferredNode node = null;
            switch (type) {

                //
                // Standard DOM node types
                //

                case NodeConstants.ATTRIBUTE_NODE: {
                    if (fNamespacesEnabled) {
                        node = new DeferredAttrNSImpl(this, nodeIndex);
                    } else {
                        node = new DeferredAttrImpl(this, nodeIndex);
                    }
                    break;
                }

                case NodeConstants.CDATA_SECTION_NODE: {
                    node = new DeferredCDATASectionImpl(this, nodeIndex);
                    break;
                }

                case NodeConstants.COMMENT_NODE: {
                    node = new DeferredCommentImpl(this, nodeIndex);
                    break;
                }

                // NOTE: Document fragments can never be "fast".
                //
                //       The parser will never ask to create a document
                //       fragment during the parse. Document fragments
                //       are used by the application *after* the parse.
                //
                // case Node.DOCUMENT_FRAGMENT_NODE: { break; }
                case NodeConstants.DOCUMENT_NODE: {
                    // this node is never "fast"
                    node = this;
                    break;
                }

                case NodeConstants.DOCUMENT_TYPE_NODE: {
                    node = new DeferredDocumentTypeImpl(this, nodeIndex);
                    // save the doctype node
                    docType = (DocumentTypeImpl)node;
                    break;
                }

                case NodeConstants.ELEMENT_NODE: {

                    if (DEBUG_IDS) {
                        Console.Out.WriteLine("getNodeObject(ELEMENT_NODE): "+nodeIndex);
                    }

                    // create node
                    if (fNamespacesEnabled) {
                        node = new DeferredElementNSImpl(this, nodeIndex);
                    } else {
                        node = new DeferredElementImpl(this, nodeIndex);
                    }

                    // check to see if this element needs to be
                    // registered for its ID attributes
                    if (fIdElement != null) {
                        int idIndex = BinarySearch(fIdElement, 0,
                                                   fIdCount-1, nodeIndex);
                        while (idIndex != -1) {

                            if (DEBUG_IDS) {
                                Console.Out.WriteLine("  id index: "+idIndex);
                                Console.Out.WriteLine("  fIdName["+idIndex+
                                                   "]: "+fIdName[idIndex]);
                            }

                            // register ID
                            string name = fIdName[idIndex];
                            if (name != null) {
                                if (DEBUG_IDS) {
                                    Console.Out.WriteLine("  name: "+name);
                                    Console.Out.Write("getNodeObject()#");
                                }
                                PutIdentifier0(name, (Element)node);
                                fIdName[idIndex] = null;
                            }

                            // continue if there are more IDs for
                            // this element
                            if (idIndex + 1 < fIdCount &&
                                fIdElement[idIndex + 1] == nodeIndex) {
                                idIndex++;
                            }
                            else {
                                idIndex = -1;
                            }
                        }
                    }
                    break;
                }

                case NodeConstants.ENTITY_NODE: {
                    node = new DeferredEntityImpl(this, nodeIndex);
                    break;
                }

                case NodeConstants.ENTITY_REFERENCE_NODE: {
                    node = new DeferredEntityReferenceImpl(this, nodeIndex);
                    break;
                }

                case NodeConstants.NOTATION_NODE: {
                    node = new DeferredNotationImpl(this, nodeIndex);
                    break;
                }

                case NodeConstants.PROCESSING_INSTRUCTION_NODE: {
                    node = new DeferredProcessingInstructionImpl(this, nodeIndex);
                    break;
                }

                case NodeConstants.TEXT_NODE: {
                    node = new DeferredTextImpl(this, nodeIndex);
                    break;
                }

                //
                // non-standard DOM node types
                //

                case NodeImpl.ELEMENT_DEFINITION_NODE: {
                    node = new DeferredElementDefinitionImpl(this, nodeIndex);
                    break;
                }

                default: {
                    throw new ArgumentException("type: "+type);
                }

            } // switch node type

            // store and return
            if (node != null) {
                return node;
            }

            // error
            throw new ArgumentException();
        }

        // createNodeObject(int):Node
        /// <summary>Returns the name of the given node.</summary>
        public virtual string GetNodeName(int nodeIndex)
        {
            return GetNodeName(nodeIndex, true);
        }

        // getNodeNameString(int):String
        /// <summary>Returns the name of the given node.</summary>
        /// <param name="free">True to free the string index.</param>
        public virtual string GetNodeName(int nodeIndex, bool free)
        {

            if (nodeIndex == -1) {
                return null;
            }

            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            return free ? ClearChunkValue(fNodeName, chunk, index)
                        : GetChunkValue(fNodeName, chunk, index);
        }

        // getNodeName(int,boolean):String
        /// <summary>Returns the real value of the given node.</summary>
        public virtual string GetNodeValueString(int nodeIndex)
        {
            return GetNodeValueString(nodeIndex, true);
        }

        // getNodeValueString(int):String
        /// <summary>Returns the real value of the given node.</summary>
        /// <param name="free">True to free the string index.</param>
        public virtual string GetNodeValueString(int nodeIndex, bool free)
        {

            if (nodeIndex == -1) {
                return null;
            }

            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            string value = free ? ClearChunkValue(fNodeValue, chunk, index)
                                : GetChunkValue(fNodeValue, chunk, index);
            if (value == null) {
                return null;
            }

            int type  = GetChunkIndex(fNodeType, chunk, index);
            if (type == NodeConstants.TEXT_NODE) {
                int prevSib = GetRealPrevSibling(nodeIndex);
                if (prevSib != -1 &&
                    GetNodeType(prevSib, false) == NodeConstants.TEXT_NODE) {
                    // append data that is stored in fNodeValue
                    // REVISIT: for text nodes it works differently than for CDATA
                    //          nodes.
                    fStrChunks.Add(value);
                    do {
                        // go in reverse order: find last child, then
                        // its previous sibling, etc
                        chunk = prevSib >> CHUNK_SHIFT;
                        index = prevSib & CHUNK_MASK;
                        value = GetChunkValue(fNodeValue, chunk, index);
                        fStrChunks.Add(value);
                        prevSib = GetChunkIndex(fNodePrevSib, chunk, index);
                        if (prevSib == -1) {
                            break;
                        }
                    } while (GetNodeType(prevSib, false) == NodeConstants.TEXT_NODE);

                    int chunkCount = fStrChunks.Count;

                    // add to the buffer in the correct order.
                    for (int i = chunkCount - 1; i >= 0; i--) {
                        fBufferStr.Append((string)fStrChunks[i]);
                    }

                    value = fBufferStr.ToString();
                    fStrChunks.Clear();
                    fBufferStr.Length = 0;
                    return value;
                }
            }
            else if (type == NodeConstants.CDATA_SECTION_NODE) {
                // find if any other data stored in children
                int child = GetLastChild(nodeIndex, false);
                if (child !=-1) {
                    // append data that is stored in fNodeValue
                    fBufferStr.Append(value);
                    while (child !=-1) {
                        // go in reverse order: find last child, then
                        // its previous sibling, etc
                       chunk = child >> CHUNK_SHIFT;
                        index = child & CHUNK_MASK;
                        value = GetChunkValue(fNodeValue, chunk, index);
                        fStrChunks.Add(value);
                        child = GetChunkIndex(fNodePrevSib, chunk, index);
                    }
                    // add to the buffer in the correct order.
                    for (int i=fStrChunks.Count-1; i>=0; i--) {
                         fBufferStr.Append((string)fStrChunks[i]);
                    }

                    value = fBufferStr.ToString();
                    fStrChunks.Clear();
                    fBufferStr.Length = 0;
                    return value;
                }
            }

            return value;
        }

        // getNodeValueString(int,boolean):String
        /// <summary>Returns the value of the given node.</summary>
        public virtual string GetNodeValue(int nodeIndex)
        {
            return GetNodeValue(nodeIndex, true);
        }

        /// <summary>Clears the type info that is stored in the fNodeValue array</summary>
        /// <param name="nodeIndex"></param>
        /// <returns>Object - type information for the attribute/element node</returns>
        public virtual object GetTypeInfo(int nodeIndex)
        {
            if (nodeIndex == -1) {
                return null;
            }

            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;


            object value = fNodeValue[chunk] != null ? fNodeValue[chunk][index] : null;
            if (value != null) {
                fNodeValue[chunk][index] = null;
                RefCount c = (RefCount) fNodeValue[chunk][CHUNK_SIZE];
                c.fCount--;
                if (c.fCount == 0) {
                    fNodeValue[chunk] = null;
                }
            }
            return value;
        }

        /// <summary>Returns the value of the given node.</summary>
        /// <param name="free">True to free the value index.</param>
        public virtual string GetNodeValue(int nodeIndex, bool free)
        {

            if (nodeIndex == -1) {
                return null;
            }

            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            return free ? ClearChunkValue(fNodeValue, chunk, index)
                        : GetChunkValue(fNodeValue, chunk, index);
        }

        // getNodeValue(int,boolean):String
        /// <summary>
        /// Returns the extra info of the given node.
        /// Used by AttrImpl to store specified value (1 == true).
        /// </summary>
        public virtual int GetNodeExtra(int nodeIndex)
        {
            return GetNodeExtra(nodeIndex, true);
        }

        /// <summary>Returns the extra info of the given node.</summary>
        /// <param name="free">True to free the value index.</param>
        public virtual int GetNodeExtra(int nodeIndex, bool free)
        {

            if (nodeIndex == -1) {
                return -1;
            }

            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            return free ? ClearChunkIndex(fNodeExtra, chunk, index)
                        : GetChunkIndex(fNodeExtra, chunk, index);
        }

        // getNodeExtra(int,boolean):int
        /// <summary>Returns the type of the given node.</summary>
        public virtual short GetNodeType(int nodeIndex)
        {
            return GetNodeType(nodeIndex, true);
        }

        /// <summary>Returns the type of the given node.</summary>
        /// <param name="free">True to free type index.</param>
        public virtual short GetNodeType(int nodeIndex, bool free)
        {

            if (nodeIndex == -1) {
                return -1;
            }

            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            return free ? (short)ClearChunkIndex(fNodeType, chunk, index)
                        : (short)GetChunkIndex(fNodeType, chunk, index);
        }

        // getNodeType(int):int
        /// <summary>Returns the attribute value of the given name.</summary>
        public virtual string GetAttribute(int elemIndex, string name)
        {
            if (elemIndex == -1 || name == null) {
                return null;
            }
            int echunk = elemIndex >> CHUNK_SHIFT;
            int eindex = elemIndex & CHUNK_MASK;
            int attrIndex = GetChunkIndex(fNodeExtra, echunk, eindex);
            while (attrIndex != -1) {
                int achunk = attrIndex >> CHUNK_SHIFT;
                int aindex = attrIndex & CHUNK_MASK;
                if (GetChunkValue(fNodeName, achunk, aindex) == name) {
                    return GetChunkValue(fNodeValue, achunk, aindex);
                }
                attrIndex = GetChunkIndex(fNodePrevSib, achunk, aindex);
            }
            return null;
        }

        /// <summary>Returns the URI of the given node.</summary>
        public virtual string GetNodeURI(int nodeIndex)
        {
            return GetNodeURI(nodeIndex, true);
        }

        /// <summary>Returns the URI of the given node.</summary>
        /// <param name="free">True to free URI index.</param>
        public virtual string GetNodeURI(int nodeIndex, bool free)
        {

            if (nodeIndex == -1) {
                return null;
            }

            int chunk = nodeIndex >> CHUNK_SHIFT;
            int index = nodeIndex & CHUNK_MASK;
            return free ? ClearChunkValue(fNodeURI, chunk, index)
                        : GetChunkValue(fNodeURI, chunk, index);
        }

        // getNodeURI(int,int):String
        
        // identifier maintenance
        /// <summary>Registers an identifier name with a specified element node.</summary>
        public virtual void PutIdentifier(string name, int elementNodeIndex)
        {

            if (DEBUG_IDS) {
                Console.Out.WriteLine("putIdentifier(" + name + ", "
                                   + elementNodeIndex + ')' + " // " +
                                   GetChunkValue(fNodeName,
                                                 elementNodeIndex >> CHUNK_SHIFT,
                                                 elementNodeIndex & CHUNK_MASK));
            }

            // initialize arrays
            if (fIdName == null) {
                fIdName    = new string[64];
                fIdElement = new int[64];
            }

            // resize arrays
            if (fIdCount == fIdName.Length) {
                string[] idName= new string[fIdCount * 2];
                Array.Copy(fIdName, 0, idName, 0, fIdCount);
                fIdName = idName;

                int[] idElement= new int[idName.Length];
                Array.Copy(fIdElement, 0, idElement, 0, fIdCount);
                fIdElement = idElement;
            }

            // store identifier
            fIdName[fIdCount] = name;
            fIdElement[fIdCount] = elementNodeIndex;
            fIdCount++;
        }

        // putIdentifier(String,int)
        
        //
        // DEBUG
        //
        /// <summary>Prints out the tables.</summary>
        public virtual void Print()
        {

            if (DEBUG_PRINT_REF_COUNTS) {
                Console.Out.Write("num\t");
                Console.Out.Write("type\t");
                Console.Out.Write("name\t");
                Console.Out.Write("val\t");
                Console.Out.Write("par\t");
                Console.Out.Write("lch\t");
                Console.Out.Write("psib");
                Console.Out.WriteLine();
                for (int i = 0; i < fNodeType.Length; i++) {
                    if (fNodeType[i] != null) {
                        // separator
                        Console.Out.Write("--------");
                        Console.Out.Write("--------");
                        Console.Out.Write("--------");
                        Console.Out.Write("--------");
                        Console.Out.Write("--------");
                        Console.Out.Write("--------");
                        Console.Out.Write("--------");
                        Console.Out.WriteLine();

                        // ref count
                        Console.Out.Write(i);
                        Console.Out.Write('\t');
                        switch (fNodeType[i][CHUNK_SIZE]) {
                            case DocumentImpl.ELEMENT_DEFINITION_NODE: { Console.Out.Write("EDef"); break; }
                            case NodeConstants.DOCUMENT_NODE: { Console.Out.Write("Doc"); break; }
                            case NodeConstants.DOCUMENT_TYPE_NODE: { Console.Out.Write("DType"); break; }
                            case NodeConstants.COMMENT_NODE: { Console.Out.Write("Com"); break; }
                            case NodeConstants.PROCESSING_INSTRUCTION_NODE: { Console.Out.Write("PI"); break; }
                            case NodeConstants.ELEMENT_NODE: { Console.Out.Write("Elem"); break; }
                            case NodeConstants.ENTITY_NODE: { Console.Out.Write("Ent"); break; }
                            case NodeConstants.ENTITY_REFERENCE_NODE: { Console.Out.Write("ERef"); break; }
                            case NodeConstants.TEXT_NODE: { Console.Out.Write("Text"); break; }
                            case NodeConstants.ATTRIBUTE_NODE: { Console.Out.Write("Attr"); break; }
                            case DeferredNodeConstants.TYPE_NODE: { Console.Out.Write("TypeInfo"); break; }
                            default: { Console.Out.Write("?"+fNodeType[i][CHUNK_SIZE]); }
                                break; // PORT: Java falls out of the switch
                        }
                        Console.Out.Write('\t');
                        Console.Out.Write(fNodeName[i][CHUNK_SIZE]);
                        Console.Out.Write('\t');
                        Console.Out.Write(fNodeValue[i][CHUNK_SIZE]);
                        Console.Out.Write('\t');
                        Console.Out.Write(fNodeURI[i][CHUNK_SIZE]);
                        Console.Out.Write('\t');
                        Console.Out.Write(fNodeParent[i][CHUNK_SIZE]);
                        Console.Out.Write('\t');
                        Console.Out.Write(fNodeLastChild[i][CHUNK_SIZE]);
                        Console.Out.Write('\t');
                        Console.Out.Write(fNodePrevSib[i][CHUNK_SIZE]);
                        Console.Out.Write('\t');
                        Console.Out.Write(fNodeExtra[i][CHUNK_SIZE]);
                        Console.Out.WriteLine();
                    }
                }
            }

            if (DEBUG_PRINT_TABLES) {
                // This assumes that the document is small
                Console.Out.WriteLine("# start table");
                for (int i = 0; i < fNodeCount; i++) {
                    int chunk = i >> CHUNK_SHIFT;
                    int index = i & CHUNK_MASK;
                    if (i % 10 == 0) {
                        Console.Out.Write("num\t");
                        Console.Out.Write("type\t");
                        Console.Out.Write("name\t");
                        Console.Out.Write("val\t");
                        Console.Out.Write("uri\t");
                        Console.Out.Write("par\t");
                        Console.Out.Write("lch\t");
                        Console.Out.Write("psib\t");
                        Console.Out.Write("xtra");
                        Console.Out.WriteLine();
                    }
                    Console.Out.Write(i);
                    Console.Out.Write('\t');
                    switch (GetChunkIndex(fNodeType, chunk, index)) {
                        case DocumentImpl.ELEMENT_DEFINITION_NODE: { Console.Out.Write("EDef"); break; }
                        case NodeConstants.DOCUMENT_NODE: { Console.Out.Write("Doc"); break; }
                        case NodeConstants.DOCUMENT_TYPE_NODE: { Console.Out.Write("DType"); break; }
                        case NodeConstants.COMMENT_NODE: { Console.Out.Write("Com"); break; }
                        case NodeConstants.PROCESSING_INSTRUCTION_NODE: { Console.Out.Write("PI"); break; }
                        case NodeConstants.ELEMENT_NODE: { Console.Out.Write("Elem"); break; }
                        case NodeConstants.ENTITY_NODE: { Console.Out.Write("Ent"); break; }
                        case NodeConstants.ENTITY_REFERENCE_NODE: { Console.Out.Write("ERef"); break; }
                        case NodeConstants.TEXT_NODE: { Console.Out.Write("Text"); break; }
                        case NodeConstants.ATTRIBUTE_NODE: { Console.Out.Write("Attr"); break; }
                        case DeferredNodeConstants.TYPE_NODE: { Console.Out.Write("TypeInfo"); break; }
                        default: { Console.Out.Write("?"+GetChunkIndex(fNodeType, chunk, index)); }
                            break; // PORT: Java falls out of the switch
                    }
                    Console.Out.Write('\t');
                    Console.Out.Write(GetChunkValue(fNodeName, chunk, index));
                    Console.Out.Write('\t');
                    Console.Out.Write(GetNodeValue(chunk, index));
                    Console.Out.Write('\t');
                    Console.Out.Write(GetChunkValue(fNodeURI, chunk, index));
                    Console.Out.Write('\t');
                    Console.Out.Write(GetChunkIndex(fNodeParent, chunk, index));
                    Console.Out.Write('\t');
                    Console.Out.Write(GetChunkIndex(fNodeLastChild, chunk, index));
                    Console.Out.Write('\t');
                    Console.Out.Write(GetChunkIndex(fNodePrevSib, chunk, index));
                    Console.Out.Write('\t');
                    Console.Out.Write(GetChunkIndex(fNodeExtra, chunk, index));
                    Console.Out.WriteLine();
                }
                Console.Out.WriteLine("# end table");
            }
        }

        // print()
        
        //
        // DeferredNode methods
        //
        /// <summary>Returns the node index.</summary>
        public virtual int NodeIndex
        {
            get
            {
                return 0;
            }
        }

        //
        // Protected methods
        //
        /// <summary>Synchronizes the node's data.</summary>
        protected internal override void SynchronizeData()
        {

            // no need to sync in the future
            NeedsSyncData(false);

            // fluff up enough nodes to fill identifiers hash
            if (fIdElement != null) {

                // REVISIT: There has to be a more efficient way of
                //          doing this. But keep in mind that the
                //          tree can have been altered and re-ordered
                //          before all of the element nodes with ID
                //          attributes have been registered. For now
                //          this is reasonable and safe. -Ac

                IntVector path = new IntVector();
                for (int i = 0; i < fIdCount; i++) {

                    // ignore if it's already been registered
                    int elementNodeIndex = fIdElement[i];
                    string idName      = fIdName[i];
                    if (idName == null) {
                        continue;
                    }

                    // find path from this element to the root
                    path.RemoveAllElements();
                    int index = elementNodeIndex;
                    do {
                        path.AddElement(index);
                        int pchunk = index >> CHUNK_SHIFT;
                        int pindex = index & CHUNK_MASK;
                        index = GetChunkIndex(fNodeParent, pchunk, pindex);
                    } while (index != -1);

                    // Traverse path (backwards), fluffing the elements
                    // along the way. When this loop finishes, "place"
                    // will contain the reference to the element node
                    // we're interested in. -Ac
                    Node place = this;
                    for (int j = path.Size() - 2; j >= 0; j--) {
                        index = path.ElementAt(j);
                        Node child = place.LastChild;
                        while (child != null) {
                            if (child is DeferredNode) {
                                int nodeIndex =
                                    ((DeferredNode)child).NodeIndex;
                                if (nodeIndex == index) {
                                    place = child;
                                    break;
                                }
                            }
                            child = child.PreviousSibling;
                        }
                    }

                    // register the element
                    Element element = (Element)place;
                    PutIdentifier0(idName, element);
                    fIdName[i] = null;

                    // see if there are more IDs on this element
                    while (i + 1 < fIdCount &&
                        fIdElement[i + 1] == elementNodeIndex) {
                        idName = fIdName[++i];
                        if (idName == null) {
                            continue;
                        }
                        PutIdentifier0(idName, element);
                    }
                }

            } // if identifiers
        }

        // synchronizeData()
        /// <summary>
        /// Synchronizes the node's children with the internal structure.
        /// Fluffing the children at once solves a lot of work to keep
        /// the two structures in sync. The problem gets worse when
        /// editing the tree -- this makes it a lot easier.
        /// </summary>
        protected internal override void SynchronizeChildren()
        {

            if (NeedsSyncData()) {
                SynchronizeData();
                /*
                 * when we have elements with IDs this method is being recursively
                 * called from synchronizeData, in which case we've already gone
                 * through the following and we can now simply stop here.
                 */
                if (!NeedsSyncChildren()) {
                    return;
                }
            }

            // we don't want to generate any event for this so turn them off
            bool orig = mutationEvents;
            mutationEvents = false;

            // no need to sync in the future
            NeedsSyncChildren(false);

            GetNodeType(0);

            // create children and link them as siblings
            ChildNode first = null;
            ChildNode last = null;
            for (int index = GetLastChild(0);
                 index != -1;
                 index = GetPrevSibling(index)) {

                ChildNode node = (ChildNode)GetNodeObject(index);
                if (last == null) {
                    last = node;
                }
                else {
                    first.previousSibling = node;
                }
                node.ownerNode = this;
                node.IsOwned = true;
                node.nextSibling = first;
                first = node;

                // save doctype and document type
                int type = node.NodeType;
                if (type == NodeConstants.ELEMENT_NODE) {
                    docElement = (ElementImpl)node;
                }
                else if (type == NodeConstants.DOCUMENT_TYPE_NODE) {
                    docType = (DocumentTypeImpl)node;
                }
            }

            if (first != null) {
                firstChild = first;
                first.IsFirstChild = true;
                LastChildImpl(last);
            }

            // set mutation events flag back to its original value
            mutationEvents = orig;
        }

        // synchronizeChildren()
        /// <summary>
        /// Synchronizes the node's children with the internal structure.
        /// Fluffing the children at once solves a lot of work to keep
        /// the two structures in sync. The problem gets worse when
        /// editing the tree -- this makes it a lot easier.
        /// This is not directly used in this class but this method is
        /// here so that it can be shared by all deferred subclasses of AttrImpl.
        /// </summary>
        protected internal void SynchronizeChildren(AttrImpl a, int nodeIndex)
        {

            // we don't want to generate any event for this so turn them off
            bool orig = MutationEvents;
            MutationEvents = false;

            // no need to sync in the future
            a.NeedsSyncChildren(false);

            // create children and link them as siblings or simply store the value
            // as a String if all we have is one piece of text
            int last = GetLastChild(nodeIndex);
            int prev = GetPrevSibling(last);
            if (prev == -1) {
                a.value = GetNodeValueString(nodeIndex);
                a.HasStringValue(true);
            }
            else {
                ChildNode firstNode = null;
                ChildNode lastNode = null;
                for (int index = last; index != -1;
                     index = GetPrevSibling(index)) {

                    ChildNode node = (ChildNode) GetNodeObject(index);
                    if (lastNode == null) {
                        lastNode = node;
                    }
                    else {
                        firstNode.previousSibling = node;
                    }
                    node.ownerNode = a;
                    node.IsOwned = true;
                    node.nextSibling = firstNode;
                    firstNode = node;
                }
                if (lastNode != null) {
                    a.value = firstNode; // firstChild = firstNode
                    firstNode.IsFirstChild = true;
                    a.LastChildImpl(lastNode);
                }
                a.HasStringValue(false);
            }

            // set mutation events flag back to its original value
            MutationEvents = orig;
        }

        // synchronizeChildren(AttrImpl,int):void
        /// <summary>
        /// Synchronizes the node's children with the internal structure.
        /// Fluffing the children at once solves a lot of work to keep
        /// the two structures in sync. The problem gets worse when
        /// editing the tree -- this makes it a lot easier.
        /// This is not directly used in this class but this method is
        /// here so that it can be shared by all deferred subclasses of ParentNode.
        /// </summary>
        protected internal void SynchronizeChildren(ParentNode p, int nodeIndex)
        {

            // we don't want to generate any event for this so turn them off
            bool orig = MutationEvents;
            MutationEvents = false;

            // no need to sync in the future
            p.NeedsSyncChildren(false);

            // create children and link them as siblings
            ChildNode firstNode = null;
            ChildNode lastNode = null;
            for (int index = GetLastChild(nodeIndex);
                 index != -1;
                 index = GetPrevSibling(index)) {

                ChildNode node = (ChildNode) GetNodeObject(index);
                if (lastNode == null) {
                    lastNode = node;
                }
                else {
                    firstNode.previousSibling = node;
                }
                node.ownerNode = p;
                node.IsOwned = true;
                node.nextSibling = firstNode;
                firstNode = node;
            }
            if (lastNode != null) {
                p.firstChild = firstNode;
                firstNode.IsFirstChild = true;
                p.LastChildImpl(lastNode);
            }

            // set mutation events flag back to its original value
            MutationEvents = orig;
        }

        // synchronizeChildren(ParentNode,int):void
        
        // utility methods
        /// <summary>Ensures that the internal tables are large enough.</summary>
        protected internal virtual void EnsureCapacity(int chunk)
        {
            if (fNodeType == null) {
                // create buffers
                fNodeType       = new int[INITIAL_CHUNK_COUNT][];
                fNodeName       = new object[INITIAL_CHUNK_COUNT][];
                fNodeValue      = new object[INITIAL_CHUNK_COUNT][];
                fNodeParent     = new int[INITIAL_CHUNK_COUNT][];
                fNodeLastChild  = new int[INITIAL_CHUNK_COUNT][];
                fNodePrevSib    = new int[INITIAL_CHUNK_COUNT][];
                fNodeURI        = new object[INITIAL_CHUNK_COUNT][];
                fNodeExtra      = new int[INITIAL_CHUNK_COUNT][];
            }
            else if (fNodeType.Length <= chunk) {
                // resize the tables
                int newsize = chunk * 2;

                int[][] newArray = new int[newsize][];
                Array.Copy(fNodeType, 0, newArray, 0, chunk);
                fNodeType = newArray;

                object[][] newStrArray = new object[newsize][];
                Array.Copy(fNodeName, 0, newStrArray, 0, chunk);
                fNodeName = newStrArray;

                newStrArray = new object[newsize][];
                Array.Copy(fNodeValue, 0, newStrArray, 0, chunk);
                fNodeValue = newStrArray;

                newArray = new int[newsize][];
                Array.Copy(fNodeParent, 0, newArray, 0, chunk);
                fNodeParent = newArray;

                newArray = new int[newsize][];
                Array.Copy(fNodeLastChild, 0, newArray, 0, chunk);
                fNodeLastChild = newArray;

                newArray = new int[newsize][];
                Array.Copy(fNodePrevSib, 0, newArray, 0, chunk);
                fNodePrevSib = newArray;

                newStrArray = new object[newsize][];
                Array.Copy(fNodeURI, 0, newStrArray, 0, chunk);
                fNodeURI = newStrArray;

                newArray = new int[newsize][];
                Array.Copy(fNodeExtra, 0, newArray, 0, chunk);
                fNodeExtra = newArray;
            }
            else if (fNodeType[chunk] != null) {
                // Done - there's sufficient capacity
                return;
            }

            // create new chunks
            CreateChunk(fNodeType, chunk);
            CreateChunk(fNodeName, chunk);
            CreateChunk(fNodeValue, chunk);
            CreateChunk(fNodeParent, chunk);
            CreateChunk(fNodeLastChild, chunk);
            CreateChunk(fNodePrevSib, chunk);
            CreateChunk(fNodeURI, chunk);
            CreateChunk(fNodeExtra, chunk);

            // Done
            return;
        }

        // ensureCapacity(int,int)
        /// <summary>Creates a node of the specified type.</summary>
        protected internal virtual int CreateNode(short nodeType)
        {
            // ensure tables are large enough
            int chunk = fNodeCount >> CHUNK_SHIFT;
            int index = fNodeCount & CHUNK_MASK;
            EnsureCapacity(chunk);

            // initialize node
            SetChunkIndex(fNodeType, nodeType, chunk, index);

            // return node index number
            return fNodeCount++;
        }

        // createNode(short):int
        /// <summary>
        /// Performs a binary search for a target value in an array of
        /// values. The array of values must be in ascending sorted order
        /// before calling this method and all array values must be
        /// non-negative.
        /// </summary>
        /// <param name="values">The array of values to search.</param>
        /// <param name="start">The starting offset of the search.</param>
        /// <param name="end">The ending offset of the search.</param>
        /// <param name="target">The target value.</param>
        /// <returns>
        /// This function will return the <i>first</i> occurrence
        ///         of the target value, or -1 if the target value cannot
        ///         be found.
        /// </returns>
        protected internal static int BinarySearch(int[] values, int start, int end, int target)
        {

            if (DEBUG_IDS) {
                Console.Out.WriteLine("binarySearch(), target: "+target);
            }

            // look for target value
            while (start <= end) {

                // is this the one we're looking for?
                int middle = (start + end) >>> 1;
                int value  = values[middle];
                if (DEBUG_IDS) {
                    Console.Out.Write("  value: "+value+", target: "+target+" // ");
                    Print(values, start, end, middle, target);
                }
                if (value == target) {
                    while (middle > 0 && values[middle - 1] == target) {
                        middle--;
                    }
                    if (DEBUG_IDS) {
                        Console.Out.WriteLine("FOUND AT "+middle);
                    }
                    return middle;
                }

                // is this point higher or lower?
                if (value > target) {
                    end = middle - 1;
                }
                else {
                    start = middle + 1;
                }

            } // while

            // not found
            if (DEBUG_IDS) {
                Console.Out.WriteLine("NOT FOUND!");
            }
            return -1;
        }

        // binarySearch(int[],int,int,int):int
        
        //
        // Private methods
        //
        private static readonly int[] INIT_ARRAY = new int[CHUNK_SIZE + 1];

        static DeferredDocumentImpl()
        {
            for (int i = 0; i < CHUNK_SIZE; i++) {
                INIT_ARRAY[i] = -1;
            }
        }

        /// <summary>Creates the specified chunk in the given array of chunks.</summary>
        private void CreateChunk(int[][] data, int chunk)
        {
            data[chunk] = new int[CHUNK_SIZE + 1];
            Array.Copy(INIT_ARRAY, 0, data[chunk], 0, CHUNK_SIZE);
        }

        internal sealed class RefCount
        {
            internal int fCount;
        }

        private void CreateChunk(object[][] data, int chunk)
        {
            data[chunk] = new object[CHUNK_SIZE + 1];
            data[chunk][CHUNK_SIZE] = new RefCount();
        }

        /// <summary>Sets the specified value in the given of data at the chunk and index.</summary>
        /// <returns>Returns the old value.</returns>
        private int SetChunkIndex(int[][] data, int value, int chunk, int index)
        {
            if (value == -1) {
                return ClearChunkIndex(data, chunk, index);
            }
            int [] dataChunk = data[chunk];
            // Re-create chunk if it was deleted.
            if (dataChunk == null) {
                CreateChunk(data, chunk);
                dataChunk = data[chunk];
            }
            int ovalue = dataChunk[index];
            if (ovalue == -1) {
                dataChunk[CHUNK_SIZE]++;
            }
            dataChunk[index] = value;
            return ovalue;
        }

        private string SetChunkValue(object[][] data, object value, int chunk, int index)
        {
            if (value == null) {
                return ClearChunkValue(data, chunk, index);
            }
            object [] dataChunk = data[chunk];
            // Re-create chunk if it was deleted.
            if (dataChunk == null) {
                CreateChunk(data, chunk);
                dataChunk = data[chunk];
            }
            string ovalue = (string) dataChunk[index];
            if (ovalue == null) {
                RefCount c = (RefCount) dataChunk[CHUNK_SIZE];
                c.fCount++;
            }
            dataChunk[index] = value;
            return ovalue;
        }

        /// <summary>Returns the specified value in the given data at the chunk and index.</summary>
        private int GetChunkIndex(int[][] data, int chunk, int index)
        {
            return data[chunk] != null ? data[chunk][index] : -1;
        }

        private string GetChunkValue(object[][] data, int chunk, int index)
        {
            return data[chunk] != null ? (string) data[chunk][index] : null;
        }

        private string GetNodeValue(int chunk, int index)
        {
            object data = fNodeValue[chunk][index];
            if (data == null){
                return null;
            }
            else if (data is string){
                return (string)data;
            }
            else {
                // type information
                return data.ToString();
            }
        }

        /// <summary>
        /// Clears the specified value in the given data at the chunk and index.
        /// Note that this method will clear the given chunk if the reference
        /// count becomes zero.
        /// </summary>
        /// <returns>Returns the old value.</returns>
        private int ClearChunkIndex(int[][] data, int chunk, int index)
        {
            int value = data[chunk] != null ? data[chunk][index] : -1;
            if (value != -1) {
                data[chunk][CHUNK_SIZE]--;
                data[chunk][index] = -1;
                if (data[chunk][CHUNK_SIZE] == 0) {
                    data[chunk] = null;
                }
            }
            return value;
        }

        private string ClearChunkValue(object[][] data, int chunk, int index)
        {
            string value = data[chunk] != null ? (string)data[chunk][index] : null;
            if (value != null) {
                data[chunk][index] = null;
                RefCount c = (RefCount) data[chunk][CHUNK_SIZE];
                c.fCount--;
                if (c.fCount == 0) {
                    data[chunk] = null;
                }
            }
            return value;
        }

        /// <summary>
        /// This version of putIdentifier is needed to avoid fluffing
        /// all of the paths to ID attributes when a node object is
        /// created that contains an ID attribute.
        /// </summary>
        private void PutIdentifier0(string idName, Element element)
        {

            if (DEBUG_IDS) {
                Console.Out.WriteLine("putIdentifier0("+
                                   idName+", "+
                                   element+')');
            }

            // create hashtable
            if (identifiers == null) {
                identifiers = new Hashtable();
            }

            // save ID and its associated element
            identifiers[idName] = element;
        }

        // putIdentifier0(String,Element)
        /// <summary>Prints the ID array.</summary>
        private static void Print(int[] values, int start, int end, int middle, int target)
        {

            if (DEBUG_IDS) {
                Console.Out.Write(start);
                Console.Out.Write(" [");
                for (int i = start; i < end; i++) {
                    if (middle == i) {
                        Console.Out.Write("!");
                    }
                    Console.Out.Write(values[i]);
                    if (values[i] == target) {
                        Console.Out.Write("*");
                    }
                    if (i < end - 1) {
                        Console.Out.Write(" ");
                    }
                }
                Console.Out.WriteLine("] "+end);
            }
        }

        // print(int[],int,int,int,int)
        
        //
        // Classes
        //
        /// <summary>A simple integer vector.</summary>
        internal sealed class IntVector
        {
            //
            // Data
            //
            /// <summary>Data.</summary>
            private int[] data;

            /// <summary>Size.</summary>
            private int size;

            //
            // Public methods
            //
            /// <summary>Returns the length of this vector.</summary>
            public int Size()
            {
                return size;
            }

            /// <summary>Returns the element at the specified index.</summary>
            public int ElementAt(int index)
            {
                return data[index];
            }

            /// <summary>Appends an element to the end of the vector.</summary>
            public void AddElement(int element)
            {
                EnsureCapacity(size + 1);
                data[size++] = element;
            }

            /// <summary>Clears the vector.</summary>
            public void RemoveAllElements()
            {
                size = 0;
            }

            //
            // Private methods
            //
            /// <summary>Makes sure that there is enough storage.</summary>
            private void EnsureCapacity(int newsize)
            {

                if (data == null) {
                    data = new int[newsize + 15];
                }
                else if (newsize > data.Length) {
                    int[] newdata= new int[newsize + 15];
                    Array.Copy(data, 0, newdata, 0, data.Length);
                    data = newdata;
                }
            }

            // ensureCapacity(int)
        }

        // class IntVector
    }
}
