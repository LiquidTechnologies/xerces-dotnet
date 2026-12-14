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
// (org/apache/xerces/dom/EntityImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Entity nodes hold the reference data for an XML Entity -- either
    /// parsed or unparsed. The nodeName (inherited from Node) will contain
    /// the name (if any) of the Entity. Its data will be contained in the
    /// Entity's children, in exactly the structure which an
    /// EntityReference to this name will present within the document's
    /// body.
    ///
    /// Note that this object models the actual entity, _not_ the entity
    /// declaration or the entity reference.
    ///
    ///
    /// An XML processor may choose to completely expand entities before
    /// the structure model is passed to the DOM; in this case, there will
    /// be no EntityReferences in the DOM tree.
    ///
    /// Quoting the 10/01 DOM Proposal,
    /// <blockquote>
    /// "The DOM Level 1 does not support editing Entity nodes; if a user
    /// wants to make changes to the contents of an Entity, every related
    /// EntityReference node has to be replaced in the structure model by
    /// a clone of the Entity's contents, and then the desired changes
    /// must be made to each of those clones instead. All the
    /// descendants of an Entity node are readonly."
    /// </blockquote>
    ///
    /// I'm interpreting this as: It is the parser's responsibility to call
    /// the non-DOM operation setReadOnly(true,true) after it constructs
    /// the Entity. Since the DOM explicitly decided not to deal with this,
    /// _any_ answer will involve a non-DOM operation, and this is the
    /// simplest solution.
    ///
    /// </summary>
    public class EntityImpl : ParentNode, Entity
    {
        //
        // Data
        //
        /// <summary>Entity name.</summary>
        protected internal string name;

        /// <summary>Public identifier.</summary>
        protected internal string publicId;

        /// <summary>System identifier.</summary>
        protected internal string systemId;

        /// <summary>Encoding</summary>
        protected internal string encoding;

        /// <summary>Input Encoding</summary>
        protected internal string inputEncoding;

        /// <summary>Version</summary>
        protected internal string version;

        /// <summary>Notation name.</summary>
        protected internal string notationName;

        /// <summary>base uri</summary>
        protected internal string baseURI;

        //
        // Constructors
        //
        /// <summary>Factory constructor.</summary>
        public EntityImpl(CoreDocumentImpl ownerDoc, string name) : base(ownerDoc)
        {

            this.name = name;
            IsReadOnly = true;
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
                return NodeConstants.ENTITY_NODE;
            }
        }

        /// <summary>Returns the entity name</summary>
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

        /// <summary>Clone node.</summary>
        public override Node CloneNode(bool deep)
        {
            EntityImpl newentity = (EntityImpl)base.CloneNode(deep);
            newentity.SetReadOnly(true, deep);
            return newentity;
        }

        //
        // Entity methods
        //
        /// <summary>
        /// The public identifier associated with the entity. If not specified,
        /// this will be null.
        /// </summary>
        public virtual string PublicId
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return publicId;
            }
            // <summary>
            // DOM Level 2: The public identifier associated with the entity. If not specified,
            // this will be null.
            // </summary>
            set
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                publicId = value;
            }
        }

        // getPublicId():String
        /// <summary>
        /// The system identifier associated with the entity. If not specified,
        /// this will be null.
        /// </summary>
        public virtual string SystemId
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return systemId;
            }
            // <summary>
            // DOM Level 2: The system identifier associated with the entity. If not
            // specified, this will be null.
            // </summary>
            set
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                systemId = value;
            }
        }

        // getSystemId():String
        /// <summary>
        /// DOM Level 3 WD - experimental
        /// the version number of this entity, when it is an external parsed entity.
        /// </summary>
        public virtual string XmlVersion
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return version;
            }
            // <summary>
            // NON-DOM
            // version - An attribute specifying, as part of the text declaration,
            // the version number of this entity, when it is an external parsed entity.
            // This is null otherwise
            // </summary>
            set
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                version = value;
            }
        }

        // getVersion():String
        /// <summary>
        /// DOM Level 3 WD - experimental
        /// the encoding of this entity, when it is an external parsed entity.
        /// </summary>
        public virtual string XmlEncoding
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }

                return encoding;
            }
            // <summary>
            // NON-DOM
            // encoding - An attribute specifying, as part of the text declaration,
            // the encoding of this entity, when it is an external parsed entity.
            // This is null otherwise
            // </summary>
            set
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                encoding = value;
            }
        }

        // getVersion():String
        /// <summary>
        /// Unparsed entities -- which contain non-XML data -- have a
        /// "notation name" which tells applications how to deal with them.
        /// Parsed entities, which <em>are</em> in XML format, don't need this and
        /// set it to null.
        /// </summary>
        public virtual string NotationName
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return notationName;
            }
            // <summary>
            // DOM Level 2: Unparsed entities -- which contain non-XML data -- have a
            // "notation name" which tells applications how to deal with them.
            // Parsed entities, which <em>are</em> in XML format, don't need this and
            // set it to null.
            // </summary>
            set
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                notationName = value;
            }
        }

        // setEncoding (String)
        /// <summary>
        /// An attribute specifying the encoding used for this entity at the tiome
        /// of parsing, when it is an external parsed entity. This is
        /// <c>null</c> if it an entity from the internal subset or if it
        /// is not known..
        /// </summary>
        public virtual string InputEncoding
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return inputEncoding;
            }
            // <summary>NON-DOM, used to set the input encoding.</summary>
            set
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                this.inputEncoding = value;
            }
        }

        // setNotationName(String)
        /// <summary>
        /// Returns the absolute base URI of this node or null if the implementation
        /// wasn't able to obtain an absolute URI. Note: If the URI is malformed, a
        /// null is returned.
        /// </summary>
        /// <returns>The absolute base URI of this node or null.</returns>
        public override string BaseURI
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return (baseURI!=null)?baseURI:((CoreDocumentImpl)OwnerDocument).BaseURI;
            }
        }

        /// <summary>NON-DOM: set base uri</summary>
        public virtual void SetBaseURI(string uri)
        {
            if (NeedsSyncData()) {
                SynchronizeData();
            }
            baseURI = uri;
        }
    }
}
