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
// (org/apache/xerces/dom/NotationImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Util;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Notations are how the Document Type Description (DTD) records hints
    /// about the format of an XML "unparsed entity" -- in other words,
    /// non-XML data bound to this document type, which some applications
    /// may wish to consult when manipulating the document. A Notation
    /// represents a name-value pair, with its nodeName being set to the
    /// declared name of the notation.
    ///
    /// Notations are also used to formally declare the "targets" of
    /// Processing Instructions.
    ///
    ///
    /// Note that the Notation's data is non-DOM information; the DOM only
    /// records what and where it is.
    ///
    ///
    /// See the XML 1.0 spec, sections 4.7 and 2.6, for more info.
    ///
    ///
    /// Level 1 of the DOM does not support editing Notation contents.
    ///
    /// </summary>
    public class NotationImpl : NodeImpl, Notation
    {
        //
        // Data
        //
        /// <summary>Notation name.</summary>
        protected internal string name;

        /// <summary>Public identifier.</summary>
        protected internal string publicId;

        /// <summary>System identifier.</summary>
        protected internal string systemId;

        /// <summary>Base URI</summary>
        protected internal string baseURI;

        //
        // Constructors
        //
        /// <summary>Factory constructor.</summary>
        public NotationImpl(CoreDocumentImpl ownerDoc, string name) : base(ownerDoc)
        {

            this.name = name;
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
                return NodeConstants.NOTATION_NODE;
            }
        }

        /// <summary>Returns the notation name</summary>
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

        //
        // Notation methods
        //
        /// <summary>
        /// The Public Identifier for this Notation. If no public identifier
        /// was specified, this will be null.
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
            // NON-DOM: The Public Identifier for this Notation. If no public
            // identifier was specified, this will be null.
            // </summary>
            set
            {

                if (IsReadOnly) {
                    throw new DOMException(
                    DOMException.NO_MODIFICATION_ALLOWED_ERR,
                        DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null));
                }
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                publicId = value;
            }
        }

        // getPublicId():String
        /// <summary>
        /// The System Identifier for this Notation. If no system identifier
        /// was specified, this will be null.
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
            // NON-DOM: The System Identifier for this Notation. If no system
            // identifier was specified, this will be null.
            // </summary>
            set
            {

                if(IsReadOnly) {
                    throw new DOMException(
                    DOMException.NO_MODIFICATION_ALLOWED_ERR,
                        DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null));
                }
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                systemId = value;
            }
        }

        // setSystemId(String)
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
                if (baseURI != null && baseURI.Length != 0 ) {// attribute value is always empty string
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
    }
}
