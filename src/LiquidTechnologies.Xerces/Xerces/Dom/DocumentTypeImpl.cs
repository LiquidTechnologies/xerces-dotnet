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
// (org/apache/xerces/dom/DocumentTypeImpl.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// This class represents a Document Type <em>declaraction</em> in
    /// the document itself, <em>not</em> a Document Type Definition (DTD).
    /// An XML document may (or may not) have such a reference.
    ///
    /// DocumentType is an Extended DOM feature, used in XML documents but
    /// not in HTML.
    ///
    ///
    /// Note that Entities and Notations are no longer children of the
    /// DocumentType, but are parentless nodes hung only in their
    /// appropriate NamedNodeMaps.
    ///
    ///
    /// This area is UNDERSPECIFIED IN REC-DOM-Level-1-19981001
    /// Most notably, absolutely no provision was made for storing
    /// and using Element and Attribute information. Nor was the linkage
    /// between Entities and Entity References nailed down solidly.
    ///
    /// </summary>
    public class DocumentTypeImpl : ParentNode, DocumentType
    {
        //
        // Data
        //
        /// <summary>Document type name.</summary>
        protected internal string name;

        /// <summary>Entities.</summary>
        protected internal NamedNodeMapImpl entities;

        /// <summary>Notations.</summary>
        protected internal NamedNodeMapImpl notations;

        // NON-DOM
        /// <summary>Elements.</summary>
        protected internal NamedNodeMapImpl elements;

        // DOM2: support public ID.
        protected internal string publicID;

        // DOM2: support system ID.
        protected internal string systemID;

        // DOM2: support internal subset.
        protected internal string internalSubset;

        // Doctype number.   Doc types which have no owner may be assigned
        // a number, on demand, for ordering purposes for compareDocumentPosition
        /// <summary>The following are required for compareDocumentPosition</summary>
        private int doctypeNumber = 0;

        //
        // Constructors
        //
        private Hashtable userData = null;

        /// <summary>Factory method for creating a document type node.</summary>
        public DocumentTypeImpl(CoreDocumentImpl ownerDocument, string name) : base(ownerDocument)
        {


            this.name = name;
            // DOM
            entities  = new NamedNodeMapImpl(this);
            notations = new NamedNodeMapImpl(this);

            // NON-DOM
            elements = new NamedNodeMapImpl(this);
        }

        // <init>(CoreDocumentImpl,String)
        /// <summary>Factory method for creating a document type node.</summary>
        public DocumentTypeImpl(CoreDocumentImpl ownerDocument, string qualifiedName, string publicID, string systemID) : this(ownerDocument, qualifiedName)
        {

            this.publicID = publicID;
            this.systemID = systemID;
        }

        // <init>(CoreDocumentImpl,String)
        
        //
        // DOM2: methods.
        //
        /// <summary>
        /// Introduced in DOM Level 2.
        ///
        /// Return the public identifier of this Document type.
        /// </summary>
        public virtual string PublicId
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return publicID;
            }
        }

        /// <summary>
        /// Introduced in DOM Level 2.
        ///
        /// Return the system identifier of this Document type.
        /// </summary>
        public virtual string SystemId
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return systemID;
            }
        }

        /// <summary>
        /// Introduced in DOM Level 2.
        ///
        /// Return the internalSubset given as a string.
        /// </summary>
        public virtual string InternalSubset
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return internalSubset;
            }
            // <summary>
            // NON-DOM.
            //
            // Set the internalSubset given as a string.
            // </summary>
            set
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                this.internalSubset = value;
            }
        }

        //
        // Node methods
        //
        /// <summary>
        /// A short integer indicating what type of node this is. The named
        /// constants for this value are defined in the org.w3c.dom.Node interface.
        /// </summary>
        public override short NodeType
        {
            get
            {
                return NodeConstants.DOCUMENT_TYPE_NODE;
            }
        }

        /// <summary>Returns the document type name</summary>
        public override string NodeName
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return name;
            }
        }

        /// <summary>Clones the node.</summary>
        public override Node CloneNode(bool deep)
        {

            DocumentTypeImpl newnode = (DocumentTypeImpl)base.CloneNode(deep);
            // NamedNodeMaps must be cloned explicitly, to avoid sharing them.
            newnode.entities  = entities.CloneMap(newnode);
            newnode.notations = notations.CloneMap(newnode);
            newnode.elements  = elements.CloneMap(newnode);

            return newnode;
        }

        // cloneNode(boolean):Node
        
        /*
        * Get Node text content
        * @since DOM Level 3
        */
        public override string TextContent
        {
            get
            {
                return null;
            }
            set
            {
                // no-op
            }
        }

        /// <summary>
        /// DOM Level 3 WD- Experimental.
        /// Override inherited behavior from ParentNodeImpl to support deep equal.
        /// </summary>
        public override bool IsEqualNode(Node arg)
        {

            if (!base.IsEqualNode(arg)) {
                return false;
            }

            if (NeedsSyncData()) {
                SynchronizeData();
            }
            DocumentTypeImpl argDocType = (DocumentTypeImpl) arg;

            //test if the following string attributes are equal: publicId,
            //systemId, internalSubset.
            if ((PublicId == null && argDocType.PublicId != null)
                || (PublicId != null && argDocType.PublicId == null)
                || (SystemId == null && argDocType.SystemId != null)
                || (SystemId != null && argDocType.SystemId == null)
                || (InternalSubset == null
                    && argDocType.InternalSubset != null)
                || (InternalSubset != null
                    && argDocType.InternalSubset == null)) {
                return false;
            }

            if (PublicId != null) {
                if (!PublicId.Equals(argDocType.PublicId, StringComparison.Ordinal)) {
                    return false;
                }
            }

            if (SystemId != null) {
                if (!SystemId.Equals(argDocType.SystemId, StringComparison.Ordinal)) {
                    return false;
                }
            }

            if (InternalSubset != null) {
                if (!InternalSubset.Equals(argDocType.InternalSubset, StringComparison.Ordinal)) {
                    return false;
                }
            }

            //test if NamedNodeMaps entities and notations are equal
            NamedNodeMapImpl argEntities = argDocType.entities;

            if ((entities == null && argEntities != null)
                || (entities != null && argEntities == null))
                return false;

            if (entities != null && argEntities != null) {
                if (entities.Length != argEntities.Length)
                    return false;

                for (int index = 0; entities.Item(index) != null; index++) {
                    Node entNode1 = entities.Item(index);
                    Node entNode2 =
                        argEntities.GetNamedItem(entNode1.NodeName);

                    if (!((NodeImpl) entNode1).IsEqualNode(entNode2))
                        return false;
                }
            }

            NamedNodeMapImpl argNotations = argDocType.notations;

            if ((notations == null && argNotations != null)
                || (notations != null && argNotations == null))
                return false;

            if (notations != null && argNotations != null) {
                if (notations.Length != argNotations.Length)
                    return false;

                for (int index = 0; notations.Item(index) != null; index++) {
                    Node noteNode1 = notations.Item(index);
                    Node noteNode2 =
                        argNotations.GetNamedItem(noteNode1.NodeName);

                    if (!((NodeImpl) noteNode1).IsEqualNode(noteNode2))
                        return false;
                }
            }

            return true;
        }

        //end isEqualNode
        /// <summary>
        /// NON-DOM
        /// set the ownerDocument of this node and its children
        /// </summary>
        protected internal override void SetOwnerDocument(CoreDocumentImpl doc)
        {
            base.SetOwnerDocument(doc);
            entities.SetOwnerDocument(doc);
            notations.SetOwnerDocument(doc);
            elements.SetOwnerDocument(doc);
        }

        /// <summary>
        /// NON-DOM
        /// Get the number associated with this doctype.
        /// </summary>
        protected internal override int NodeNumber
        {
            get
            {
                // If the doctype has a document owner, get the node number
                // relative to the owner doc
                if (OwnerDocument!=null)
                   return base.NodeNumber;

                // The doctype is disconnected and not associated with any document.
                // Assign the doctype a number relative to the implementation.
                if (doctypeNumber==0) {

                   CoreDOMImplementationImpl cd = (CoreDOMImplementationImpl)CoreDOMImplementationImpl.GetDOMImplementation();
                   doctypeNumber = cd.AssignDocTypeNumber();
                }
                return doctypeNumber;
            }
        }

        //
        // DocumentType methods
        //
        /// <summary>
        /// Name of this document type. If we loaded from a DTD, this should
        /// be the name immediately following the DOCTYPE keyword.
        /// </summary>
        public virtual string Name
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return name;
            }
        }

        // getName():String
        /// <summary>
        /// Access the collection of general Entities, both external and
        /// internal, defined in the DTD. For example, in:
        /// <pre>
        ///   &lt;!doctype example SYSTEM "ex.dtd" [
        ///     &lt;!ENTITY foo "foo"&gt;
        ///     &lt;!ENTITY bar "bar"&gt;
        ///     &lt;!ENTITY % baz "baz"&gt;
        ///     ]&gt;
        /// </pre>
        ///
        /// The Entities map includes foo and bar, but not baz. It is promised that
        /// only Nodes which are Entities will exist in this NamedNodeMap.
        ///
        ///
        /// For HTML, this will always be null.
        ///
        ///
        /// Note that "built in" entities such as &amp; and &lt; should be
        /// converted to their actual characters before being placed in the DOM's
        /// contained text, and should be converted back when the DOM is rendered
        /// as XML or HTML, and hence DO NOT appear here.
        ///
        /// </summary>
        public virtual NamedNodeMap Entities
        {
            get
            {
                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                    }
                return entities;
            }
        }

        /// <summary>
        /// Access the collection of Notations defined in the DTD.  A
        /// notation declares, by name, the format of an XML unparsed entity
        /// or is used to formally declare a Processing Instruction target.
        /// </summary>
        public virtual NamedNodeMap Notations
        {
            get
            {
                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                    }
                return notations;
            }
        }

        //
        // Public methods
        //
        /// <summary>
        /// NON-DOM: Subclassed to flip the entities' and notations' readonly switch
        /// as well.
        /// </summary>
        /// <seealso cref="NodeImpl.SetReadOnly"/>
        public override void SetReadOnly(bool readOnly, bool deep)
        {

            if (NeedsSyncChildren()) {
                SynchronizeChildren();
            }
            base.SetReadOnly(readOnly, deep);

            // set read-only property
            elements.SetReadOnly(readOnly, true);
            entities.SetReadOnly(readOnly, true);
            notations.SetReadOnly(readOnly, true);
        }

        // setReadOnly(boolean,boolean)
        /// <summary>NON-DOM: Access the collection of ElementDefinitions.</summary>
        /// <seealso cref="ElementDefinitionImpl"/>
        public virtual NamedNodeMap Elements
        {
            get
            {
                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                return elements;
            }
        }

        public override object SetUserData(string key, object data, UserDataHandler handler)
        {
            if(userData == null)
                userData = new Hashtable();
            if (data == null) {
                if (userData != null) {
                    object o = userData.JavaRemove(key);
                    if (o != null) {
                        UserDataRecord r = (UserDataRecord) o;
                        return r.fData;
                    }
                }
                return null;
            }
            else {
                object o = userData.JavaPut(key, new UserDataRecord(this, data, handler));
                if (o != null) {
                    UserDataRecord r = (UserDataRecord) o;
                    return r.fData;
                }
            }
            return null;
        }

        public override object GetUserData(string key)
        {
            if (userData == null) {
                return null;
            }
            object o = userData[key];
            if (o != null) {
                UserDataRecord r = (UserDataRecord) o;
                return r.fData;
            }
            return null;
        }

        protected internal override Hashtable GetUserDataRecord()
        {
            return userData;
        }
    }
}
