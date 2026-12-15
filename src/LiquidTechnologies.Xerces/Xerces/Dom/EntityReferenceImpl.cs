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
// (org/apache/xerces/dom/EntityReferenceImpl.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Util;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// EntityReference models the XML <c>&amp;entityname;</c> syntax, when used for
    /// entities defined by the DOM. Entities hardcoded into XML, such as
    /// character entities, should instead have been translated into text
    /// by the code which generated the DOM tree.
    ///
    /// An XML processor has the alternative of fully expanding Entities
    /// into the normal document tree. If it does so, no EntityReference nodes
    /// will appear.
    ///
    ///
    /// Similarly, non-validating XML processors are not required to read
    /// or process entity declarations made in the external subset or
    /// declared in external parameter entities. Hence, some applications
    /// may not make the replacement value available for Parsed Entities
    /// of these types.
    ///
    ///
    /// EntityReference behaves as a read-only node, and the children of
    /// the EntityReference (which reflect those of the Entity, and should
    /// also be read-only) give its replacement value, if any. They are
    /// supposed to automagically stay in sync if the DocumentType is
    /// updated with new values for the Entity.
    ///
    ///
    /// The defined behavior makes efficient storage difficult for the DOM
    /// implementor. We can't just look aside to the Entity's definition
    /// in the DocumentType since those nodes have the wrong parent (unless
    /// we can come up with a clever "imaginary parent" mechanism). We
    /// must at least appear to clone those children... which raises the
    /// issue of keeping the reference synchronized with its parent.
    /// This leads me back to the "cached image of centrally defined data"
    /// solution, much as I dislike it.
    ///
    ///
    /// For now I have decided, since REC-DOM-Level-1-19980818 doesn't
    /// cover this in much detail, that synchronization doesn't have to be
    /// considered while the user is deep in the tree. That is, if you're
    /// looking within one of the EntityReference's children and the Entity
    /// changes, you won't be informed; instead, you will continue to access
    /// the same object -- which may or may not still be part of the tree.
    /// This is the same behavior that obtains elsewhere in the DOM if the
    /// subtree you're looking at is deleted from its parent, so it's
    /// acceptable here. (If it really bothers folks, we could set things
    /// up so deleted subtrees are walked and marked invalid, but that's
    /// not part of the DOM's defined behavior.)
    ///
    ///
    /// As a result, only the EntityReference itself has to be aware of
    /// changes in the Entity. And it can take advantage of the same
    /// structure-change-monitoring code I implemented to support
    /// DeepNodeList.
    ///
    /// </summary>
    public class EntityReferenceImpl : ParentNode, EntityReference
    {
        //
        // Data
        //
        /// <summary>Name of Entity referenced</summary>
        protected internal string name;

        /// <summary>Base URI</summary>
        protected internal string baseURI;

        /** Entity changes. */
        //protected int entityChanges = -1;
        
        /** Enable synchronize. */
        //protected boolean fEnableSynchronize = false;
        
        //
        // Constructors
        //
        /// <summary>Factory constructor.</summary>
        public EntityReferenceImpl(CoreDocumentImpl ownerDoc, string name) : base(ownerDoc)
        {

            this.name = name;
            IsReadOnly = true;
            NeedsSyncChildren(true);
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
                return NodeConstants.ENTITY_REFERENCE_NODE;
            }
        }

        /// <summary>Returns the name of the entity referenced</summary>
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
            EntityReferenceImpl er = (EntityReferenceImpl)base.CloneNode(deep);
            er.SetReadOnly(true, deep);
            return er;
        }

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
                if (baseURI == null) {
                    DocumentType doctype;
                    NamedNodeMap entities;
                    EntityImpl entDef;
                    if (null != (doctype = OwnerDocument.Doctype) &&
                        null != (entities = doctype.Entities)) {

                        entDef = (EntityImpl)entities.GetNamedItem(NodeName);
                        if (entDef !=null) {
                            return entDef.BaseURI;
                        }
                    }
                } else if (baseURI != null && baseURI.Length != 0 ) {// attribute value is always empty string
                    try {
                        return new URI(baseURI).ToString();
                    }
                    catch (LiquidTechnologies.Xerces.Util.URI.MalformedURIException){
                        // REVISIT: what should happen in this case?
                        return null;
                    }
                }
                return baseURI;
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

        /// <summary>
        /// NON-DOM: compute string representation of the entity reference.
        /// This method is used to retrieve a string value for an attribute node that has child nodes.
        /// </summary>
        /// <returns>
        /// String representing a value of this entity ref. or
        ///          null if any node other than EntityReference, Text is encountered
        ///          during computation
        /// </returns>
        protected internal virtual string EntityRefValue
        {
            get
            {
                if (NeedsSyncChildren()){
                    SynchronizeChildren();
                }

                string value = "";
                if (firstChild != null){
                  if (firstChild.NodeType == NodeConstants.ENTITY_REFERENCE_NODE){
                      value = ((EntityReferenceImpl)firstChild).EntityRefValue;
                  }
                  else if (firstChild.NodeType == NodeConstants.TEXT_NODE){
                    value = firstChild.NodeValue;
                  }
                  else {
                     // invalid to have other types of nodes in attr value
                    return null;
                  }

                  if (firstChild.nextSibling == null){
                    return value;
                  }
                  else {
                    StringBuilder buff = new StringBuilder(value);
                    ChildNode next = firstChild.nextSibling;
                    while (next != null){

                        if (next.NodeType == NodeConstants.ENTITY_REFERENCE_NODE){
                           value = ((EntityReferenceImpl)next).EntityRefValue;
                        }
                        else if (next.NodeType == NodeConstants.TEXT_NODE){
                          value = next.NodeValue;
                        }
                        else {
                            // invalid to have other types of nodes in attr value
                            return null;
                        }
                        buff.Append(value);
                        next = next.nextSibling;

                    }
                    return buff.ToString();
                  }
                }
                return "";
            }
        }

        /// <summary>
        /// EntityReference's children are a reflection of those defined in the
        /// named Entity. This method creates them if they haven't been created yet.
        /// This doesn't support editing the Entity though, since this only called
        /// once for all.
        /// </summary>
        protected internal override void SynchronizeChildren()
        {
            // no need to synchronize again
            NeedsSyncChildren(false);

            DocumentType doctype;
            NamedNodeMap entities;
            EntityImpl entDef;
            if (null != (doctype = OwnerDocument.Doctype) &&
                null != (entities = doctype.Entities)) {

                entDef = (EntityImpl)entities.GetNamedItem(NodeName);

                // No Entity by this name, stop here.
                if (entDef == null)
                    return;

                // If entity's definition exists, clone its kids
                IsReadOnly = false;
                for (Node defkid = entDef.FirstChild;
                    defkid != null;
                    defkid = defkid.NextSibling) {
                    Node newkid = defkid.CloneNode(true);
                    InsertBefore(newkid, null);
                }
                SetReadOnly(true, true);
            }
        }

        /// <summary>
        /// NON-DOM: sets the node and its children value.
        ///
        /// Note: make sure that entity reference and its kids could be set readonly.
        ///
        /// </summary>
        public override void SetReadOnly(bool readOnly, bool deep)
        {

            if (NeedsSyncData()) {
                SynchronizeData();
            }
            if (deep) {

                if (NeedsSyncChildren()) {
                    SynchronizeChildren();
                }
                // Recursively set kids
                for (ChildNode mykid = firstChild;
                     mykid != null;
                     mykid = mykid.nextSibling) {

                    mykid.SetReadOnly(readOnly,true);

                }
            }
            IsReadOnly = readOnly;
        }

        // setReadOnly(boolean,boolean)
        
        
        /**
        * Enable the synchronize method which may do cloning. This method is enabled
        * when the parser is done with an EntityReference.
        /***
        // revisit: enable editing of Entity
        public void enableSynchronize(boolean enableSynchronize) {
        fEnableSynchronize= enableSynchronize;
        }
        /***/
        
        /**
        * EntityReference's children are a reflection of those defined in the
        * named Entity. This method updates them if the Entity is changed.
        * <p>
        * It is unclear what the least-cost resynch mechanism is.
        * If we expect the kids to be shallow, and/or expect changes
        * to the Entity contents to be rare, wiping them all out
        * and recloning is simplest.
        * </p>
        * <p>
        * If we expect them to be deep,
        * it might be better to first decide which kids (if any)
        * persist, and keep the ones (if any) that are unchanged
        * rather than doing all the work of cloning them again.
        * But that latter gets into having to convolve the two child lists,
        * insert new information in the right order (and possibly reorder
        * the existing kids), and a few other complexities that I really
        * don't want to deal with in this implementation.
        * </p>
        * <p>
        * Note that if we decide that we need to update the EntityReference's
        * contents, we have to turn off the readOnly flag temporarily to do so.
        * When we get around to adding multitasking support, this whole method
        * should probably be an atomic operation.
        * </p>
        *
        * @see DocumentTypeImpl
        * @see EntityImpl
        */
        // The Xerces parser invokes callbacks for startEnityReference
        // the parsed value of the entity EACH TIME, so it is actually
        // easier to create the nodes through the callbacks rather than
        // clone the Entity.
        /***
        // revisit: enable editing of Entity
        private void synchronize() {
        if (!fEnableSynchronize) {
        return;
        }
        DocumentType doctype;
        NamedNodeMap entities;
        EntityImpl entDef;
        if (null != (doctype = getOwnerDocument().getDoctype()) &&
        null != (entities = doctype.getEntities())) {
        
        entDef = (EntityImpl)entities.getNamedItem(getNodeName());
        
        // No Entity by this name. If we had a change count, reset it.
        if(null==entDef)
        entityChanges=-1;
        
        // If no kids availalble, wipe any pre-existing children.
        // (See discussion above.)
        // Note that we have to use the superclass to avoid recursion
        // through Synchronize.
        readOnly=false;
        if(null==entDef || !entDef.hasChildNodes())
        for(Node kid=super.getFirstChild();
        kid!=null;
        kid=super.getFirstChild())
        removeChild(kid);
        
        // If entity's definition changed, clone its kids
        // (See discussion above.)
        if(null!=entDef && entDef.changes!=entityChanges) {
        for(Node defkid=entDef.getFirstChild();
        defkid!=null;
        defkid=defkid.getNextSibling()) {
        
        NodeImpl newkid=(NodeImpl) defkid.cloneNode(true);
        newkid.setReadOnly(true,true);
        insertBefore(newkid,null);
        }
        entityChanges=entDef.changes;
        }
        readOnly=true;
        }
        }
        /***/
    }
}
