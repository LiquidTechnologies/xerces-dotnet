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
// (org/apache/xerces/dom/ElementNSImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfoConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// ElementNSImpl inherits from ElementImpl and adds namespace support.
    ///
    /// The qualified name is the node name, and we store localName which is also
    /// used in all queries. On the other hand we recompute the prefix when
    /// necessary.
    ///
    /// </summary>
    public class ElementNSImpl : ElementImpl
    {
        internal static readonly string xmlURI = "http://www.w3.org/XML/1998/namespace";

        //
        // Data
        //
        /// <summary>DOM2: Namespace URI.</summary>
        protected internal string namespaceURI;

        /// <summary>DOM2: localName.</summary>
        protected internal string localName;

        // REVISIT: we are losing the type information in DOM during serialization
        /// <summary>DOM3: type information</summary>
        internal XSTypeDefinition type;

        protected internal ElementNSImpl() : base()
        {
        }

        /// <summary>DOM2: Constructor for Namespace implementation.</summary>
        protected internal ElementNSImpl(CoreDocumentImpl ownerDocument, string namespaceURI, string qualifiedName) : base(ownerDocument, qualifiedName)
        {

            SetName(namespaceURI, qualifiedName);
        }

        private void SetName(string namespaceURI, string qname)
        {

            string prefix;
            // DOM Level 3: namespace URI is never empty string.
            this.namespaceURI = namespaceURI;
            if (namespaceURI != null) {
                //convert the empty string to 'null'
                this.namespaceURI = (namespaceURI.Length == 0) ? null : namespaceURI;
            }

            int colon1, colon2 ;

            //NAMESPACE_ERR:
            //1. if the qualified name is 'null' it is malformed.
            //2. or if the qualifiedName is null and the namespaceURI is different from null,
            // We dont need to check for namespaceURI != null, if qualified name is null throw DOMException.
            if(qname == null){
                    string msg =
                        DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "NAMESPACE_ERR",
                            null);
                    throw new DOMException(DOMException.NAMESPACE_ERR, msg);
            }
            else{
                colon1 = qname.IndexOf(':');
                colon2 = qname.LastIndexOf(':');
            }

            ownerDocument.CheckNamespaceWF(qname, colon1, colon2);
            if (colon1 < 0) {
                // there is no prefix
                localName = qname;
                if (ownerDocument.errorChecking) {
                    ownerDocument.CheckQName(null, localName);
                    if (qname.Equals("xmlns", StringComparison.Ordinal)
                        && (namespaceURI == null
                        || !namespaceURI.Equals(NamespaceContextConstants.XMLNS_URI, StringComparison.Ordinal))
                        || (namespaceURI!=null && namespaceURI.Equals(NamespaceContextConstants.XMLNS_URI, StringComparison.Ordinal)
                        && !qname.Equals("xmlns", StringComparison.Ordinal))) {
                        string msg =
                            DOMMessageFormatter.FormatMessage(
                                    DOMMessageFormatter.DOM_DOMAIN,
                                    "NAMESPACE_ERR",
                                    null);
                        throw new DOMException(DOMException.NAMESPACE_ERR, msg);
                    }
                }
            }//there is a prefix
            else {
                prefix = qname.Substring(0, colon1);
                localName = qname.Substring(colon2 + 1);

                //NAMESPACE_ERR:
                //1. if the qualifiedName has a prefix and the namespaceURI is null,

                //2. or if the qualifiedName has a prefix that is "xml" and the namespaceURI
                //is different from " http://www.w3.org/XML/1998/namespace"

                if (ownerDocument.errorChecking) {
                    if( namespaceURI == null || ( prefix.Equals("xml", StringComparison.Ordinal) && !namespaceURI.Equals(NamespaceContextConstants.XML_URI, StringComparison.Ordinal) )){
                        string msg =
                            DOMMessageFormatter.FormatMessage(
                                    DOMMessageFormatter.DOM_DOMAIN,
                                    "NAMESPACE_ERR",
                                    null);
                        throw new DOMException(DOMException.NAMESPACE_ERR, msg);
                    }

                    ownerDocument.CheckQName(prefix, localName);
                    ownerDocument.CheckDOMNSErr(prefix, namespaceURI);
                }
            }
        }

        // when local name is known
        protected internal ElementNSImpl(CoreDocumentImpl ownerDocument, string namespaceURI, string qualifiedName, string localName) : base(ownerDocument, qualifiedName)
        {


            this.localName = localName;
            this.namespaceURI = namespaceURI;
        }

        // for DeferredElementImpl
        protected internal ElementNSImpl(CoreDocumentImpl ownerDocument, string value) : base(ownerDocument, value)
        {
        }

        // Support for DOM Level 3 renameNode method.
        // Note: This only deals with part of the pb. CoreDocumentImpl
        // does all the work.
        internal virtual void Rename(string namespaceURI, string qualifiedName)
        {
            if (NeedsSyncData()) {
                SynchronizeData();
            }
            this.name = qualifiedName;
            SetName(namespaceURI, qualifiedName);
            ReconcileDefaultAttributes();
        }

        //
        // Node methods
        //
        
        
        
        //
        //DOM2: Namespace methods.
        //
        /// <summary>
        /// Introduced in DOM Level 2. 
        ///
        /// The namespace URI of this node, or null if it is unspecified.
        ///
        /// This is not a computed value that is the result of a namespace lookup based on
        /// an examination of the namespace declarations in scope. It is merely the
        /// namespace URI given at creation time.
        ///
        /// For nodes created with a DOM Level 1 method, such as createElement
        /// from the Document interface, this is null.
        /// </summary>
        public override string NamespaceURI
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return namespaceURI;
            }
        }

        /// <summary>
        /// Introduced in DOM Level 2.
        /// The namespace prefix of this node, or null if it is unspecified.
        /// For nodes created with a DOM Level 1 method, such as createElement
        /// from the Document interface, this is null.
        /// </summary>
        public override string Prefix
        {
            get
            {

                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                int index = name.IndexOf(':');
                return index < 0 ? null : name.Substring(0, index);
            }
            // <summary>
            // Introduced in DOM Level 2.
            // Note that setting this attribute changes the nodeName attribute, which holds the qualified name,
            // as well as the tagName and name attributes of the Element and Attr interfaces, when applicable.
            // </summary>
            // <param name="prefix">the namespace prefix of this node, or null(empty string) if it is unspecified</param>
            // <exception cref="DOMException">
            // INVALID_CHARACTER_ERR
            //                   Raised if the specified
            //                   prefix contains an invalid character.
            // </exception>
            set
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                if (ownerDocument.errorChecking) {
                    if (IsReadOnly) {
                        string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NO_MODIFICATION_ALLOWED_ERR", null);
                        throw new DOMException(
                                             DOMException.NO_MODIFICATION_ALLOWED_ERR,
                                             msg);
                    }
                    if (value != null && value.Length != 0) {
                        if (!CoreDocumentImpl.IsXMLName(value,ownerDocument.IsXML11Version)) {
                            string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "INVALID_CHARACTER_ERR", null);
                            throw new DOMException(DOMException.INVALID_CHARACTER_ERR, msg);
                        }
                        if (namespaceURI == null || value.IndexOf(':') >=0) {
                            string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NAMESPACE_ERR", null);
                            throw new DOMException(DOMException.NAMESPACE_ERR, msg);
                        } else if (value.Equals("xml", StringComparison.Ordinal)) {
                             if (!namespaceURI.Equals(xmlURI, StringComparison.Ordinal)) {
                                 string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN, "NAMESPACE_ERR", null);
                                 throw new DOMException(DOMException.NAMESPACE_ERR, msg);
                             }
                        }
                    }

                }
                // update node name with new qualifiedName
                if (value !=null && value.Length != 0) {
                    name = value + ":" + localName;
                }
                else {
                    name = localName;
                }
            }
        }

        /// <summary>
        /// Introduced in DOM Level 2. 
        ///
        /// Returns the local part of the qualified name of this node.
        /// </summary>
        public override string LocalName
        {
            get
            {
                if (NeedsSyncData()) {
                    SynchronizeData();
                }
                return localName;
            }
        }

        /// <summary>
        /// NON-DOM
        /// Returns the xml:base attribute.
        /// </summary>
        protected internal override Attr XMLBaseAttribute
        {
            get
            {
                return (Attr) attributes.GetNamedItemNS("http://www.w3.org/XML/1998/namespace", "base");
            }
        }

        // getXMLBaseAttribute():Attr
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfo.TypeName"/>
        public override string TypeName
        {
            get
            {
                if (type !=null){
                    if (type is XSSimpleTypeDecl) {
                        return ((XSSimpleTypeDecl) type).TypeName;
                    } else if (type is XSComplexTypeDecl) {
                        return ((XSComplexTypeDecl) type).TypeName;
                    }
                }
                return null;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfo.TypeNamespace"/>
        public override string TypeNamespace
        {
            get
            {
                if (type !=null){
                    return type.Namespace;
                }
                return null;
            }
        }

        /// <summary>
        /// Introduced in DOM Level 2. 
        /// Checks if a type is derived from another by restriction. See:
        /// http://www.w3.org/TR/DOM-Level-3-Core/core.html#TypeInfo-isDerivedFrom
        /// </summary>
        /// <param name="typeNamespaceArg">The namespace of the ancestor type declaration</param>
        /// <param name="typeNameArg">The name of the ancestor type declaration</param>
        /// <param name="derivationMethod">The derivation method</param>
        /// <returns>
        /// boolean True if the type is derived by restriction for the
        ///         reference type
        /// </returns>
        public override bool IsDerivedFrom(string typeNamespaceArg, string typeNameArg, int derivationMethod)
        {
            if(NeedsSyncData()) {
                SynchronizeData();
            }
            if (type != null) {
                if (type is XSSimpleTypeDecl) {
                    return ((XSSimpleTypeDecl) type).IsDOMDerivedFrom(
                            typeNamespaceArg, typeNameArg, derivationMethod);
                } else if (type is XSComplexTypeDecl) {
                    return ((XSComplexTypeDecl) type).IsDOMDerivedFrom(
                            typeNamespaceArg, typeNameArg, derivationMethod);
                }
            }
            return false;
        }

        /// <summary>NON-DOM: setting type used by the DOM parser</summary>
        /// <seealso cref="NodeImpl.SetReadOnly"/>
        public virtual void SetType(XSTypeDefinition type)
        {
            this.type = type;
        }
    }
}
