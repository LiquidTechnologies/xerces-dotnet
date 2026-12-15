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
// (org/apache/xerces/dom/DOMNormalizer.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// This class adds implementation for normalizeDocument method.
    /// It acts as if the document was going through a save and load cycle, putting
    /// the document in a "normal" form. The actual result depends on the features being set
    /// and governing what operations actually take place. See setNormalizationFeature for details.
    /// Noticeably this method normalizes Text nodes, makes the document "namespace wellformed",
    /// according to the algorithm described below in pseudo code, by adding missing namespace
    /// declaration attributes and adding or changing namespace prefixes, updates the replacement
    /// tree of EntityReference nodes, normalizes attribute values, etc.
    /// Mutation events, when supported, are generated to reflect the changes occuring on the
    /// document.
    /// See Namespace normalization for details on how namespace declaration attributes and prefixes
    /// are normalized.
    ///
    /// NOTE: There is an initial support for DOM revalidation with XML Schema as a grammar.
    /// Read-only replacement content of retained entity references is checked without
    /// applying validator augmentations to those nodes. The PSVI information is not exposed.
    /// Normalized data (including element default content) is not available.
    ///
    /// </summary>
    public class DOMNormalizer : XMLDocumentHandler
    {
        //
        // constants
        //
        /// <summary>Debug normalize document</summary>
        protected internal static readonly bool DEBUG_ND = false;

        /// <summary>Debug namespace fix up algorithm</summary>
        protected internal static readonly bool DEBUG = false;

        /// <summary>Debug document handler events</summary>
        protected internal static readonly bool DEBUG_EVENTS = false;

        /// <summary>prefix added by namespace fixup algorithm should follow a pattern "NS" + index</summary>
        protected internal const string PREFIX = "NS";

        //
        // Data
        //
        protected internal DOMConfigurationImpl fConfiguration = null;

        protected internal CoreDocumentImpl fDocument = null;

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal readonly XMLAttributesProxy fAttrProxy;

        protected internal readonly QName fQName = new QName();

        /// <summary>Validation handler represents validator instance.</summary>
        protected internal RevalidationHandler fValidationHandler;

        /// <summary>symbol table</summary>
        protected internal SymbolTable fSymbolTable;

        /// <summary>error handler. may be null.</summary>
        protected internal DOMErrorHandler fErrorHandler;

        /// <summary>
        /// Cached <see cref="DOMError"/> impl.
        /// The same object is re-used to report multiple errors.
        /// </summary>
        private readonly DOMErrorImpl fError = new DOMErrorImpl();

        // Validation against namespace aware grammar
        protected internal bool fNamespaceValidation = false;

        // Update PSVI information in the tree
        protected internal bool fPSVI = false;

        /// <summary>The namespace context of this document: stores namespaces in scope</summary>
        protected internal readonly NamespaceContext fNamespaceContext = new NamespaceSupport();

        /// <summary>Stores all namespace bindings on the current element</summary>
        protected internal readonly NamespaceContext fLocalNSBinder = new NamespaceSupport();

        /// <summary>list of attributes</summary>
        protected internal readonly ArrayList fAttributeList = new ArrayList(5);

        /// <summary>DOM Locator -  for namespace fixup algorithm</summary>
        protected internal readonly DOMLocatorImpl fLocator = new DOMLocatorImpl();

        /// <summary>for setting the PSVI</summary>
        protected internal Node fCurrentNode = null;

        private readonly QName fAttrQName = new QName();

        // attribute value normalization
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        internal readonly XMLString fNormalizedValue;

        /// <summary>If the user stops the process, this exception will be thrown.</summary>
        // PORT: Java uses an anonymous RuntimeException with a no-op fillInStackTrace() (performance
        // only); .NET exceptions cannot opt out of stack traces.
        public static readonly Exception abort = new Exception();

        /// <summary>Empty string to pass to the validator. *</summary>
        public static readonly XMLString EMPTY_STRING = new XMLString();

        // Check if element content is all "ignorable whitespace"
        private bool fAllWhitespace = false;

        // Constructor
        //
        public DOMNormalizer()
        {
            fAttrProxy = new XMLAttributesProxy(this);
            fNormalizedValue = new XMLString(new char[16], 0, 0);
        }

        /// <summary>
        /// Normalizes document.
        /// Note: reset() must be called before this method.
        /// </summary>
        protected internal virtual void NormalizeDocument(CoreDocumentImpl document, DOMConfigurationImpl config)
        {

            fDocument = document;
            fConfiguration = config;
            fAllWhitespace = false;
            fNamespaceValidation = false;

            string xmlVersion = fDocument.XmlVersion;
            string schemaType = null;
            string [] schemaLocations = null;

            // intialize and reset DOMNormalizer component
            //
            fSymbolTable = (SymbolTable) fConfiguration.GetProperty(DOMConfigurationImpl.SYMBOL_TABLE);
            // reset namespace context
            fNamespaceContext.Reset();
            fNamespaceContext.DeclarePrefix(XMLSymbols.EMPTY_STRING, null);

            if ((fConfiguration.features & DOMConfigurationImpl.VALIDATE) != 0) {
                string schemaLang = (string)fConfiguration.GetProperty(DOMConfigurationImpl.JAXP_SCHEMA_LANGUAGE);

                if (schemaLang != null && schemaLang.Equals(Constants.NS_XMLSCHEMA, StringComparison.Ordinal)) {
                    schemaType = XMLGrammarDescriptionConstants.XML_SCHEMA;
                    fValidationHandler = CoreDOMImplementationImpl.singleton.GetValidator(schemaType, xmlVersion);
                    fConfiguration.SetFeature(DOMConfigurationImpl.SCHEMA, true);
                    fConfiguration.SetFeature(DOMConfigurationImpl.SCHEMA_FULL_CHECKING, true);
                    // report fatal error on DOM Level 1 nodes
                    fNamespaceValidation = true;

                    // check if we need to fill in PSVI
                    fPSVI = ((fConfiguration.features & DOMConfigurationImpl.PSVI) !=0)?true:false;
                }
                else {
                    schemaType = XMLGrammarDescriptionConstants.XML_DTD;
                    if (schemaLang != null) {
                        schemaLocations = (string []) fConfiguration.GetProperty(DOMConfigurationImpl.JAXP_SCHEMA_SOURCE);
                    }
                    fConfiguration.SetDTDValidatorFactory(xmlVersion);
                    fValidationHandler = CoreDOMImplementationImpl.singleton.GetValidator(schemaType, xmlVersion);
                    fPSVI = false;
                }

                fConfiguration.SetFeature(DOMConfigurationImpl.XERCES_VALIDATION, true);

                // reset ID table
                fDocument.ClearIdentifiers();

                if (fValidationHandler != null) {
                    // reset the validation handler
                    ((XMLComponent) fValidationHandler).Reset(fConfiguration);
                }
            }
            else {
                fValidationHandler = null;
            }

            fErrorHandler = (DOMErrorHandler) fConfiguration.GetParameter(Constants.DOM_ERROR_HANDLER);
            if (fValidationHandler != null) {
                fValidationHandler.DocumentHandler = this;
                fValidationHandler.StartDocument(
                        new SimpleLocator(fDocument.fDocumentURI, fDocument.fDocumentURI,
                                -1, -1 ), fDocument.encoding, fNamespaceContext, null);
                fValidationHandler.XmlDecl(fDocument.XmlVersion,
                        fDocument.XmlEncoding, fDocument.XmlStandalone ? "yes" : "no", null);
            }
            try {
                if (schemaType == XMLGrammarDescriptionConstants.XML_DTD) {
                    ProcessDTD(xmlVersion, schemaLocations != null ? schemaLocations[0] : null);
                }

                Node kid, next;
                for (kid = fDocument.FirstChild; kid != null; kid = next) {
                    next = kid.NextSibling;
                    kid = NormalizeNode(kid);
                    if (kid != null) { // don't advance
                        next = kid;
                    }
                }

                // release resources
                if (fValidationHandler != null) {
                    fValidationHandler.EndDocument(null);
                    fValidationHandler.DocumentHandler = null;
                    CoreDOMImplementationImpl.singleton.ReleaseValidator(schemaType, xmlVersion, fValidationHandler);
                    fValidationHandler = null;
                }
            }
            catch (Exception e) {
                // release resources
                if (fValidationHandler != null) {
                    fValidationHandler.DocumentHandler = null;
                    CoreDOMImplementationImpl.singleton.ReleaseValidator(schemaType, xmlVersion, fValidationHandler);
                    fValidationHandler = null;
                }
                if (e == abort) {
                    return; // processing aborted by the user
                }
                throw; // otherwise re-throw.
            }
        }

        /// <summary>
        /// This method acts as if the document was going through a save
        /// and load cycle, putting the document in a "normal" form. The actual result
        /// depends on the features being set and governing what operations actually
        /// take place. See setNormalizationFeature for details. Noticeably this method
        /// normalizes Text nodes, makes the document "namespace wellformed",
        /// according to the algorithm described below in pseudo code, by adding missing
        /// namespace declaration attributes and adding or changing namespace prefixes, updates
        /// the replacement tree of EntityReference nodes,normalizes attribute values, etc.
        /// </summary>
        /// <param name="node">
        /// Modified node or null. If node is returned, we need
        ///               to normalize again starting on the node returned.
        /// </param>
        /// <returns>the normalized Node</returns>
        protected internal virtual Node NormalizeNode(Node node)
        {

            int type = node.NodeType;
            bool wellformed;
            fLocator.fRelatedNode=node;

            switch (type) {
            case NodeConstants.DOCUMENT_TYPE_NODE: {
                    if (DEBUG_ND) {
                        Console.Out.WriteLine("==>normalizeNode:{doctype}");
                    }
                    // REVISIT: well-formedness encoding info
                    break;
                }

            case NodeConstants.ELEMENT_NODE: {
                    if (DEBUG_ND) {
                        Console.Out.WriteLine("==>normalizeNode:{element} "+node.NodeName);
                    }

                    //do the name check only when version of the document was changed &
                    //application has set the value of well-formed features to true
                    if (fDocument.errorChecking) {
                        if ( ((fConfiguration.features & DOMConfigurationImpl.WELLFORMED) != 0) &&
                                fDocument.IsXMLVersionChanged){
                            if (fNamespaceValidation){
                                wellformed = CoreDocumentImpl.IsValidQName(node.Prefix , node.LocalName, fDocument.IsXML11Version);
                            }
                            else {
                                wellformed = CoreDocumentImpl.IsXMLName(node.NodeName , fDocument.IsXML11Version);
                            }
                            if (!wellformed){
                                string msg = DOMMessageFormatter.FormatMessage(
                                        DOMMessageFormatter.DOM_DOMAIN,
                                        "wf-invalid-character-in-node-name",
                                        new object[]{"Element", node.NodeName});
                                ReportDOMError(fErrorHandler, fError, fLocator, msg, DOMErrorConstants.SEVERITY_ERROR,
                                "wf-invalid-character-in-node-name");
                            }
                        }
                    }
                    // push namespace context
                    fNamespaceContext.PushContext();
                    fLocalNSBinder.Reset();

                    ElementImpl elem = (ElementImpl)node;
                    if (elem.NeedsSyncChildren()) {
                        elem.SynchronizeChildren();
                    }
                    AttributeMap attributes = (elem.HasAttributes()) ? (AttributeMap) elem.Attributes : null;

                    // fix namespaces and remove default attributes
                    if ((fConfiguration.features & DOMConfigurationImpl.NAMESPACES) !=0) {
                        // fix namespaces
                        // normalize attribute values
                        // remove default attributes
                        NamespaceFixUp(elem, attributes);

                        if ((fConfiguration.features & DOMConfigurationImpl.NSDECL) == 0) {
                            // Namespace declarations may have been added by namespace fix-up. Need
                            // to fetch the AttributeMap again if it contained no attributes prior
                            // to namespace fix-up.
                            if (attributes == null) {
                                attributes = (elem.HasAttributes()) ? (AttributeMap) elem.Attributes : null;
                            }
                            if (attributes != null) {
                                for (int i = 0; i < attributes.Length; ++i) {
                                    Attr att = (Attr)attributes.GetItem(i);
                                    if (XMLSymbols.PREFIX_XMLNS.Equals(att.Prefix, StringComparison.Ordinal) ||
                                            XMLSymbols.PREFIX_XMLNS.Equals(att.Name, StringComparison.Ordinal)) {
                                        elem.RemoveAttributeNode(att);
                                        --i;
                                    }
                                }
                            }
                        }

                    } else {
                        if ( attributes!=null ) {
                            for ( int i=0; i<attributes.Length; ++i ) {
                                Attr attr = (Attr)attributes.Item(i);
                                //removeDefault(attr, attributes);
                                attr.Normalize();
                                if (fDocument.errorChecking && ((fConfiguration.features & DOMConfigurationImpl.WELLFORMED) != 0)){
                                        IsAttrValueWF(fErrorHandler, fError, fLocator, attributes, attr, attr.Value, fDocument.IsXML11Version);
                                    if (fDocument.IsXMLVersionChanged) {
                                        if (fNamespaceValidation){
                                            wellformed = CoreDocumentImpl.IsValidQName(node.Prefix, node.LocalName, fDocument.IsXML11Version);
                                        }
                                        else {
                                            wellformed = CoreDocumentImpl.IsXMLName(node.NodeName, fDocument.IsXML11Version);
                                        }
                                        if (!wellformed) {
                                                string msg = DOMMessageFormatter.FormatMessage(
                                                  DOMMessageFormatter.DOM_DOMAIN,
                                                  "wf-invalid-character-in-node-name",
                                                   new object[]{"Attr",node.NodeName});
                                                ReportDOMError(fErrorHandler, fError, fLocator, msg, DOMErrorConstants.SEVERITY_ERROR,
                                                    "wf-invalid-character-in-node-name");
                                        }
                                    }
                                }
                            }
                        }
                    }


                    if (fValidationHandler != null) {
                        // REVISIT: possible solutions to discard default content are:
                        //         either we pass some flag to XML Schema validator
                        //         or rely on the PSVI information.
                        fAttrProxy.SetAttributes(attributes, fDocument, elem);
                        UpdateQName(elem, fQName); // updates global qname
                        // set error node in the dom error wrapper
                        // so if error occurs we can report an error node
                        fConfiguration.fErrorHandlerWrapper.fCurrentNode = node;
                        fCurrentNode = node;
                        // call re-validation handler
                        fValidationHandler.StartElement(fQName, fAttrProxy, null);
                    }

                    // normalize children
                    Node kid, next;
                    for (kid = elem.FirstChild; kid != null; kid = next) {
                        next = kid.NextSibling;
                        kid = NormalizeNode(kid);
                        if (kid != null) {
                            next = kid;  // don't advance
                        }
                    }
                    if (DEBUG_ND) {
                        // normalized subtree
                        Console.Out.WriteLine("***The children of {"+node.NodeName+"} are normalized");
                        for (kid = elem.FirstChild; kid != null; kid = next) {
                            next = kid.NextSibling;
                            Console.Out.WriteLine(kid.NodeName +"["+kid.NodeValue+"]");
                        }

                    }

                    if (fValidationHandler != null) {
                        UpdateQName(elem, fQName); // updates global qname
                        //
                        // set error node in the dom error wrapper
                        // so if error occurs we can report an error node
                        fConfiguration.fErrorHandlerWrapper.fCurrentNode = node;
                        fCurrentNode = node;
                        fValidationHandler.EndElement(fQName, null);
                    }

                    // pop namespace context
                    fNamespaceContext.PopContext();

                    break;
                }

            case NodeConstants.COMMENT_NODE: {
                    if (DEBUG_ND) {
                        Console.Out.WriteLine("==>normalizeNode:{comments}");
                    }

                    if ((fConfiguration.features & DOMConfigurationImpl.COMMENTS) == 0) {
                        Node prevSibling = node.PreviousSibling;
                        Node parent = node.ParentNode;
                        // remove the comment node
                        parent.RemoveChild(node);
                        if (prevSibling != null && prevSibling.NodeType == NodeConstants.TEXT_NODE) {
                            Node nextSibling = prevSibling.NextSibling;
                            if (nextSibling != null && nextSibling.NodeType == NodeConstants.TEXT_NODE) {
                                ((TextImpl)nextSibling).InsertData(0, prevSibling.NodeValue);
                                parent.RemoveChild(prevSibling);
                                return nextSibling;
                            }
                        }
                    }//if comment node need not be removed
                    else {
                        if (fDocument.errorChecking && ((fConfiguration.features & DOMConfigurationImpl.WELLFORMED) != 0)){
                            string commentdata = ((Comment)node).Data;
                            // check comments for invalid xml chracter as per the version
                            // of the document
                            IsCommentWF(fErrorHandler, fError, fLocator, commentdata, fDocument.IsXML11Version);
                        }
                        if (fValidationHandler != null) {
                            // Don't bother filling an XMLString with the text of the comment.
                            // We only send the comment event to the validator handler so that
                            // when  the schema-type is DTD an error will be reported for a
                            // comment appearing in EMPTY content.
                            fValidationHandler.Comment(EMPTY_STRING, null);
                        }
                    }//end-else if comment node is not to be removed.
                    break;
                }
            case NodeConstants.ENTITY_REFERENCE_NODE: {
                    if (DEBUG_ND) {
                        Console.Out.WriteLine("==>normalizeNode:{entityRef} "+node.NodeName);
                    }

                    if ((fConfiguration.features & DOMConfigurationImpl.ENTITIES) == 0) {
                        Node prevSibling = node.PreviousSibling;
                        Node parent = node.ParentNode;
                        ((EntityReferenceImpl)node).SetReadOnly(false, true);
                        ExpandEntityRef(parent, node);
                        parent.RemoveChild(node);
                        Node next = (prevSibling != null)?prevSibling.NextSibling:parent.FirstChild;
                        // The list of children #text -> &ent;
                        // and entity has a first child as a text
                        // we should not advance
                        if (prevSibling != null && next != null && prevSibling.NodeType == NodeConstants.TEXT_NODE &&
                            next.NodeType == NodeConstants.TEXT_NODE) {
                            return prevSibling;  // Don't advance
                        }
                        return next;
                    }
                    bool checkWellFormed = fDocument.errorChecking
                            && (fConfiguration.features & DOMConfigurationImpl.WELLFORMED) != 0;
                    if (fValidationHandler != null) {
                        // Validator callbacks can write defaults and normalized values into the DOM.
                        fValidationHandler.DocumentHandler = null;
                        try {
                            CheckRetainedNode(node, checkWellFormed);
                        }
                        finally {
                            fValidationHandler.DocumentHandler = this;
                        }
                    }
                    else if (checkWellFormed) {
                        CheckRetainedNode(node, true);
                    }
                    break;
                }

            case NodeConstants.CDATA_SECTION_NODE: {
                    if (DEBUG_ND) {
                        Console.Out.WriteLine("==>normalizeNode:{cdata}");
                    }

                    if ((fConfiguration.features & DOMConfigurationImpl.CDATA) == 0) {
                        // convert CDATA to TEXT nodes
                        Node prevSibling = node.PreviousSibling;
                        if (prevSibling != null && prevSibling.NodeType == NodeConstants.TEXT_NODE){
                            ((Text)prevSibling).AppendData(node.NodeValue);
                            node.ParentNode.RemoveChild(node);
                            return prevSibling; //don't advance
                        }
                        else {
                            Text text = fDocument.CreateTextNode(node.NodeValue);
                            Node parent = node.ParentNode;
                            node = parent.ReplaceChild(text, node);
                            return text;  //don't advance

                        }
                    }

                    // send characters call for CDATA
                    if (fValidationHandler != null) {
                        // set error node in the dom error wrapper
                        // so if error occurs we can report an error node
                        fConfiguration.fErrorHandlerWrapper.fCurrentNode = node;
                        fCurrentNode = node;
                        fValidationHandler.StartCDATA(null);
                        fValidationHandler.CharacterData(node.NodeValue, null);
                        fValidationHandler.EndCDATA(null);
                    }
                    string value = node.NodeValue;

                    if ((fConfiguration.features & DOMConfigurationImpl.SPLITCDATA) != 0) {
                        int index;
                        Node parent = node.ParentNode;
                        if (fDocument.errorChecking) {
                            IsXMLCharWF(fErrorHandler, fError, fLocator, node.NodeValue, fDocument.IsXML11Version);
                        }
                        while ( (index=value.IndexOf("]]>", StringComparison.Ordinal)) >= 0 ) {
                            node.NodeValue = value.Substring(0, index+2);
                            value = value.Substring(index +2);

                            Node firstSplitNode = node;
                            Node newChild = fDocument.CreateCDATASection(value);
                            parent.InsertBefore(newChild, node.NextSibling);
                            node = newChild;
                            // issue warning
                            fLocator.fRelatedNode = firstSplitNode;
                            string msg = DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN,
                                "cdata-sections-splitted",
                                 null);
                            ReportDOMError(fErrorHandler, fError, fLocator, msg, DOMErrorConstants.SEVERITY_WARNING,
                                "cdata-sections-splitted");
                        }

                    }
                    else if (fDocument.errorChecking) {
                        // check well-formedness
                        IsCDataWF(fErrorHandler, fError, fLocator, value, fDocument.IsXML11Version);
                    }
                    break;
                }

            case NodeConstants.TEXT_NODE: {
                    if (DEBUG_ND) {
                        Console.Out.WriteLine("==>normalizeNode(text):{"+node.NodeValue+"}");
                    }
                    // If node is a text node, we need to check for one of two
                    // conditions:
                    //   1) There is an adjacent text node
                    //   2) There is no adjacent text node, but node is
                    //      an empty text node.
                    Node next = node.NextSibling;
                    // If an adjacent text node, merge it with this node
                    if ( next!=null && next.NodeType == NodeConstants.TEXT_NODE ) {
                        ((Text)node).AppendData(next.NodeValue);
                        node.ParentNode.RemoveChild( next );
                        // We don't need to check well-formness here since we are not yet
                        // done with this node.

                        return node; // Don't advance;
                    } else if (node.NodeValue.Length==0) {
                        // If kid is empty, remove it
                        node.ParentNode.RemoveChild( node );
                    } else {
                        // validator.characters() call and well-formness
                        // Don't send characters or check well-formness in the following cases:
                        // 1. entities is false, next child is entity reference: expand tree first
                        // 2. comments is false, and next child is comment
                        // 3. cdata is false, and next child is cdata

                        short nextType = unchecked((short)((next != null)?next.NodeType:-1));
                        if (nextType == -1 || !(((fConfiguration.features & DOMConfigurationImpl.ENTITIES) == 0 &&
                                nextType == NodeConstants.ENTITY_NODE) ||
                                ((fConfiguration.features & DOMConfigurationImpl.COMMENTS) == 0 &&
                                        nextType == NodeConstants.COMMENT_NODE) ||
                                        ((fConfiguration.features & DOMConfigurationImpl.CDATA) == 0) &&
                                        nextType == NodeConstants.CDATA_SECTION_NODE)) {
                            if (fDocument.errorChecking && ((fConfiguration.features & DOMConfigurationImpl.WELLFORMED) != 0) ){
                                IsXMLCharWF(fErrorHandler, fError, fLocator, node.NodeValue, fDocument.IsXML11Version);
                            }
                            if (fValidationHandler != null) {
                                fConfiguration.fErrorHandlerWrapper.fCurrentNode = node;
                                fCurrentNode = node;
                                fValidationHandler.CharacterData(node.NodeValue, null);
                                if (!fNamespaceValidation) {
                                    if (fAllWhitespace) {
                                        fAllWhitespace = false;
                                        ((TextImpl)node).IsIgnorableWhitespace = true;
                                    }
                                    else {
                                        ((TextImpl)node).IsIgnorableWhitespace = false;
                                    }
                                }
                                if (DEBUG_ND) {
                                    Console.Out.WriteLine("=====>characterData(),"+nextType);
                                }
                            }
                        }
                        else {
                            if (DEBUG_ND) {
                                Console.Out.WriteLine("=====>don't send characters(),"+nextType);

                            }
                        }
                    }
                    break;
                }
            case NodeConstants.PROCESSING_INSTRUCTION_NODE: {

                //do the well-formed valid PI target name , data check when application has set the value of well-formed feature to true
                if (fDocument.errorChecking && (fConfiguration.features & DOMConfigurationImpl.WELLFORMED) != 0 ) {
                    ProcessingInstruction pinode = (ProcessingInstruction)node ;

                    string target = pinode.Target;
                    //1.check PI target name
                    if(fDocument.IsXML11Version){
                        wellformed = XML11Char.IsXML11ValidName(target);
                    }
                    else{
                        wellformed = XMLChar.IsValidName(target);
                    }

                    if (!wellformed) {
                        string msg = DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "wf-invalid-character-in-node-name",
                            new object[]{"Element", node.NodeName});
                        ReportDOMError(fErrorHandler, fError, fLocator, msg, DOMErrorConstants.SEVERITY_ERROR,
                            "wf-invalid-character-in-node-name");
                    }

                    //2. check PI data
                    //processing isntruction data may have certain characters
                    //which may not be valid XML character
                    IsXMLCharWF(fErrorHandler, fError, fLocator, pinode.Data, fDocument.IsXML11Version);
                }

                if (fValidationHandler != null) {
                    // Don't bother filling an XMLString with the data section of the
                    // processing instruction. We only send the processing instruction
                    // event to the validator handler so that when the schema-type is
                    // DTD an error will be reported for a processing instruction
                    // appearing in EMPTY content.
                    fValidationHandler.ProcessingInstruction(((ProcessingInstruction) node).Target, EMPTY_STRING, null);
                }
            }//end case Node.PROCESSING_INSTRUCTION_NODE

                break; // PORT: Java falls out of the switch
            }//end of switch
            return null;
        }

        //normalizeNode
        /// <summary>Check read-only entity replacement content without normalizing its nodes.</summary>
        private void CheckRetainedNode(Node node, bool checkWellFormed)
        {
            fLocator.fRelatedNode = node;
            fConfiguration.fErrorHandlerWrapper.fCurrentNode = node;
            bool xml11 = fDocument.IsXML11Version;

            switch (node.NodeType) {
            case NodeConstants.ENTITY_REFERENCE_NODE:
                if (checkWellFormed && fDocument.IsXMLVersionChanged) {
                    CheckRetainedName(node, "EntityReference", false);
                }
                if (fValidationHandler != null) {
                    fValidationHandler.StartGeneralEntity(node.NodeName, null, null, null);
                }
                CheckRetainedChildren(node, checkWellFormed);
                if (fValidationHandler != null) {
                    fValidationHandler.EndGeneralEntity(node.NodeName, null);
                }
                break;
            case NodeConstants.ELEMENT_NODE:
                CheckRetainedElement(node, checkWellFormed);
                break;
            case NodeConstants.CDATA_SECTION_NODE:
            case NodeConstants.TEXT_NODE:
                string value = node.NodeValue;
                bool cdata = node.NodeType == NodeConstants.CDATA_SECTION_NODE
                        && (fConfiguration.features & DOMConfigurationImpl.CDATA) != 0;
                if (checkWellFormed) {
                    if (cdata && (fConfiguration.features & DOMConfigurationImpl.SPLITCDATA) == 0) {
                        IsCDataWF(fErrorHandler, fError, fLocator, value, xml11);
                    }
                    else {
                        IsXMLCharWF(fErrorHandler, fError, fLocator, value, xml11);
                    }
                }
                if (fValidationHandler != null) {
                    if (cdata) {
                        fValidationHandler.StartCDATA(null);
                    }
                    fValidationHandler.CharacterData(value, null);
                    if (cdata) {
                        fValidationHandler.EndCDATA(null);
                    }
                }
                break;
            case NodeConstants.COMMENT_NODE:
                if (checkWellFormed) {
                    IsCommentWF(fErrorHandler, fError, fLocator, node.NodeValue, xml11);
                }
                if (fValidationHandler != null) {
                    fValidationHandler.Comment(EMPTY_STRING, null);
                }
                break;
            case NodeConstants.PROCESSING_INSTRUCTION_NODE:
                // The ordinary PI path only checks well-formedness and reports the event.
                NormalizeNode(node);
                break;
            }
        }

        private void CheckRetainedChildren(Node node, bool checkWellFormed)
        {
            for (Node child = node.FirstChild; child != null; child = child.NextSibling) {
                CheckRetainedNode(child, checkWellFormed);
            }
            fLocator.fRelatedNode = node;
            fConfiguration.fErrorHandlerWrapper.fCurrentNode = node;
        }

        private void CheckRetainedElement(Node element, bool checkWellFormed)
        {
            bool checkNames = checkWellFormed && fDocument.IsXMLVersionChanged;
            if (checkNames) {
                CheckRetainedName(element, "Element", fNamespaceValidation);
            }

            // The validator may add defaults to this list without changing the DOM.
            XMLAttributesImpl validatorAttributes = fValidationHandler != null ? new XMLAttributesImpl() : null;
            NamedNodeMap attributes = element.Attributes;
            fNamespaceContext.PushContext();
            try {
                for (int i = 0; i < attributes.Length; i++) {
                    Attr attr = (Attr) attributes.Item(i);
                    string value = attr.Value;
                    if (checkWellFormed) {
                        fLocator.fRelatedNode = attr;
                        IsAttrValueWF(fErrorHandler, fError, fLocator, attributes, attr, value, fDocument.IsXML11Version);
                        if (checkNames) {
                            CheckRetainedName(attr, "Attr", fNamespaceValidation);
                        }
                    }
                    if (validatorAttributes != null) {
                        UpdateQName(attr, fAttrQName);
                        validatorAttributes.AddAttributeNS(fAttrQName, XMLSymbols.fCDATASymbol, value);
                        validatorAttributes.SetSpecified(i, attr.Specified);
                        if (fAttrQName.uri == NamespaceContextConstants.XMLNS_URI) {
                            string prefix = fAttrQName.prefix == XMLSymbols.PREFIX_XMLNS
                                    ? fAttrQName.localpart : XMLSymbols.EMPTY_STRING;
                            fNamespaceContext.DeclarePrefix(prefix, value.Length == 0 ? null : fSymbolTable.AddSymbol(value));
                        }
                    }
                }
                fLocator.fRelatedNode = element;
                if (fValidationHandler != null) {
                    UpdateQName(element, fQName);
                    fValidationHandler.StartElement(fQName, validatorAttributes, null);
                }
                CheckRetainedChildren(element, checkWellFormed);
                if (fValidationHandler != null) {
                    UpdateQName(element, fQName);
                    fValidationHandler.EndElement(fQName, null);
                }
            }
            finally {
                fNamespaceContext.PopContext();
            }
        }

        private void CheckRetainedName(Node node, string kind, bool qualified)
        {
            bool valid = qualified
                    ? CoreDocumentImpl.IsValidQName(node.Prefix, node.LocalName, fDocument.IsXML11Version)
                    : CoreDocumentImpl.IsXMLName(node.NodeName, fDocument.IsXML11Version);
            if (!valid) {
                string key = "wf-invalid-character-in-node-name";
                string message = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.DOM_DOMAIN,
                        key, new object[]{kind, node.NodeName});
                ReportDOMError(fErrorHandler, fError, fLocator, message, DOMErrorConstants.SEVERITY_ERROR, key);
            }
        }

        private void ProcessDTD(string xmlVersion, string schemaLocation)
        {

            string rootName = null;
            string publicId = null;
            string systemId = schemaLocation;
            string baseSystemId = fDocument.DocumentURI;
            string internalSubset = null;

            DocumentType docType = fDocument.Doctype;
            if (docType != null) {
                rootName = docType.Name;
                publicId = docType.PublicId;
                if (systemId == null || systemId.Length == 0) {
                    systemId = docType.SystemId;
                }
                internalSubset = docType.InternalSubset;
            }
            // If the DOM doesn't have a DocumentType node we may still
            // be able to fetch a DTD if the application provided a URI
            else {
                Element elem = fDocument.DocumentElement;
                if (elem == null) return;
                rootName = elem.NodeName;
                if (systemId == null || systemId.Length == 0) return;
            }

            XMLDTDLoader loader = null;
            try {
                fValidationHandler.DoctypeDecl(rootName, publicId, systemId, null);
                loader = CoreDOMImplementationImpl.singleton.GetDTDLoader(xmlVersion);
                loader.SetFeature(DOMConfigurationImpl.XERCES_VALIDATION, true);
                loader.EntityResolver = fConfiguration.EntityResolver;
                loader.ErrorHandler = fConfiguration.ErrorHandler;
                loader.LoadGrammarWithContext((XMLDTDValidator) fValidationHandler, rootName,
                        publicId, systemId, baseSystemId, internalSubset);
            }
            // REVISIT: Should probably report this exception to the error handler.
            catch (IOException) {
            }
            finally {
                if (loader != null) {
                    CoreDOMImplementationImpl.singleton.ReleaseDTDLoader(xmlVersion, loader);
                }
            }
        }

        // processDTD(String, String)
        protected internal void ExpandEntityRef(Node parent, Node reference)
        {
            Node kid, next;
            for (kid = reference.FirstChild; kid != null; kid = next) {
                next = kid.NextSibling;
                parent.InsertBefore(kid, reference);
            }
        }

        // fix namespaces
        // normalize attribute values
        // remove default attributes
        // check attribute names if the version of the document changed.
        protected internal void NamespaceFixUp(ElementImpl element, AttributeMap attributes)
        {
            if (DEBUG) {
                Console.Out.WriteLine("[ns-fixup] element:" +element.NodeName+
                                   " uri: "+element.NamespaceURI);
            }

            // ------------------------------------
            // pick up local namespace declarations
            // <xsl:stylesheet xmlns:xsl="http://xslt">
            //   <!-- add the following via DOM
            //          body is bound to http://xslt
            //    -->
            //   <xsl:body xmlns:xsl="http://bound"/>
            //
            // ------------------------------------

            string value, uri, prefix;
            if (attributes != null) {

                // Record all valid local declarations
                for (int k = 0; k < attributes.Length; ++k) {
                    Attr attr = (Attr)attributes.GetItem(k);
                    uri = attr.NamespaceURI;
                    if (uri != null && uri.Equals(NamespaceContextConstants.XMLNS_URI, StringComparison.Ordinal)) {
                        // namespace attribute
                        value = attr.NodeValue;
                        if (value == null) {
                            value=XMLSymbols.EMPTY_STRING;
                        }

                        // Check for invalid namespace declaration:
                        if (fDocument.errorChecking && value.Equals(NamespaceContextConstants.XMLNS_URI, StringComparison.Ordinal)) {
                            //A null value for locale is passed to formatMessage,
                            //which means that the default locale will be used
                            fLocator.fRelatedNode = attr;
                            string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.XML_DOMAIN,"CantBindXMLNS",null );
                            ReportDOMError(fErrorHandler, fError, fLocator, msg, DOMErrorConstants.SEVERITY_ERROR, "CantBindXMLNS");
                        } else {
                            // XML 1.0 Attribute value normalization
                            // value = normalizeAttributeValue(value, attr);
                            prefix = attr.Prefix;
                            prefix = (prefix == null ||
                                      prefix.Length == 0) ? XMLSymbols.EMPTY_STRING :fSymbolTable.AddSymbol(prefix);
                            string localpart = fSymbolTable.AddSymbol( attr.LocalName);
                            if (prefix == XMLSymbols.PREFIX_XMLNS) { //xmlns:prefix

                                value = fSymbolTable.AddSymbol(value);
                                if (value.Length != 0) {
                                    fNamespaceContext.DeclarePrefix(localpart, value);
                                } else {
                                    // REVISIT: issue error on invalid declarations
                                    //          xmlns:foo = ""

                                }
                                //removeDefault (attr, attributes);
                                continue;
                            } else { // (localpart == fXmlnsSymbol && prefix == fEmptySymbol)  -- xmlns
                                // empty prefix is always bound ("" or some string)
                                value = fSymbolTable.AddSymbol(value);
                                fNamespaceContext.DeclarePrefix(XMLSymbols.EMPTY_STRING, value.Length != 0 ? value : null);
                                //removeDefault (attr, attributes);
                                continue;
                            }
                        }  // end-else: valid declaration
                    } // end-if: namespace attribute
                }
            }



            // ---------------------------------------------------------
            // Fix up namespaces for element: per DOM L3
            // Need to consider the following cases:
            //
            // case 1: <xsl:stylesheet xmlns:xsl="http://xsl">
            // We create another element body bound to the "http://xsl" namespace
            // as well as namespace attribute rebounding xsl to another namespace.
            // <xsl:body xmlns:xsl="http://another">
            // Need to make sure that the new namespace decl value is changed to
            // "http://xsl"
            //
            // ---------------------------------------------------------
            // check if prefix/namespace is correct for current element
            // ---------------------------------------------------------

            uri = element.NamespaceURI;
            prefix = element.Prefix;
            if (uri != null) {  // Element has a namespace
                uri = fSymbolTable.AddSymbol(uri);
                prefix = (prefix == null ||
                          prefix.Length == 0) ? XMLSymbols.EMPTY_STRING :fSymbolTable.AddSymbol(prefix);
                if (fNamespaceContext.GetURI(prefix) == uri) {
                    // The xmlns:prefix=namespace or xmlns="default" was declared at parent.
                    // The binder always stores mapping of empty prefix to "".
                } else {
                    // the prefix is either undeclared
                    // or
                    // conflict: the prefix is bound to another URI
                    AddNamespaceDecl(prefix, uri, element);
                    fLocalNSBinder.DeclarePrefix(prefix, uri);
                    fNamespaceContext.DeclarePrefix(prefix, uri);
                }
            } else { // Element has no namespace
                if (element.LocalName == null) {

                    //  Error: DOM Level 1 node!
                    if (fNamespaceValidation) {
                        string msg = DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN, "NullLocalElementName",
                                new object[]{element.NodeName});
                        ReportDOMError(fErrorHandler, fError, fLocator, msg, DOMErrorConstants.SEVERITY_FATAL_ERROR,
                        "NullLocalElementName");
                    } else {
                        string msg = DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN, "NullLocalElementName",
                                new object[]{element.NodeName});
                        ReportDOMError(fErrorHandler, fError, fLocator, msg, DOMErrorConstants.SEVERITY_ERROR,
                        "NullLocalElementName");
                    }

                } else { // uri=null and no colon (DOM L2 node)
                    uri = fNamespaceContext.GetURI(XMLSymbols.EMPTY_STRING);
                    if (uri !=null && uri.Length > 0) {
                        // undeclare default namespace declaration (before that element
                        // bound to non-zero length uir), but adding xmlns="" decl
                        AddNamespaceDecl(XMLSymbols.EMPTY_STRING, XMLSymbols.EMPTY_STRING, element);
                        fLocalNSBinder.DeclarePrefix(XMLSymbols.EMPTY_STRING, null);
                        fNamespaceContext.DeclarePrefix(XMLSymbols.EMPTY_STRING, null);
                    }
                }
            }

            // -----------------------------------------
            // Fix up namespaces for attributes: per DOM L3
            // check if prefix/namespace is correct the attributes
            // -----------------------------------------
            if (attributes != null) {

                // clone content of the attributes
                attributes.CloneMap(fAttributeList);

                for (int i = 0; i < fAttributeList.Count; i++) {
                    Attr attr = (Attr) fAttributeList[i];
                    fLocator.fRelatedNode = attr;

                    if (DEBUG) {
                        Console.Out.WriteLine("==>[ns-fixup] process attribute: "+attr.NodeName);
                    }
                    // normalize attribute value
                    attr.Normalize();
                    value = attr.Value;
                    uri = attr.NamespaceURI;

                    // make sure that value is never null.
                    if (value == null) {
                        value = XMLSymbols.EMPTY_STRING;
                    }

                    //---------------------------------------
                    // check if value of the attribute is namespace well-formed
                    //---------------------------------------
                    if (fDocument.errorChecking && ((fConfiguration.features & DOMConfigurationImpl.WELLFORMED) != 0)) {
                        IsAttrValueWF(fErrorHandler, fError, fLocator, attributes, attr, value, fDocument.IsXML11Version);
                        if (fDocument.IsXMLVersionChanged) {
                            bool wellformed;
                            if (fNamespaceValidation){
                                wellformed = CoreDocumentImpl.IsValidQName(attr.Prefix, attr.LocalName, fDocument.IsXML11Version);
                            }
                            else {
                                wellformed = CoreDocumentImpl.IsXMLName(attr.NodeName, fDocument.IsXML11Version);
                            }
                            if (!wellformed) {
                                string msg = DOMMessageFormatter.FormatMessage(
                                        DOMMessageFormatter.DOM_DOMAIN,
                                        "wf-invalid-character-in-node-name",
                                        new object[]{"Attr", attr.NodeName});
                                ReportDOMError(fErrorHandler, fError, fLocator, msg, DOMErrorConstants.SEVERITY_ERROR,
                                "wf-invalid-character-in-node-name");
                            }
                        }
                    }

                    if (uri != null) {  // attribute has namespace !=null
                        prefix = attr.Prefix;
                        prefix = (prefix == null ||
                                  prefix.Length == 0) ? XMLSymbols.EMPTY_STRING :fSymbolTable.AddSymbol(prefix);
                        /*String localpart =*/ fSymbolTable.AddSymbol( attr.LocalName);

                        // ---------------------------------------
                        // skip namespace declarations
                        // ---------------------------------------
                        // REVISIT: can we assume that "uri" is from some symbol
                        // table, and compare by reference? -SG
                        if (uri != null && uri.Equals(NamespaceContextConstants.XMLNS_URI, StringComparison.Ordinal)) {
                            continue;
                        }

                        // ---------------------------------------
                        // remove default attributes
                        // ---------------------------------------
                        /*
                        if (removeDefault(attr, attributes)) {
                            continue;
                        }
                        */
                        // XML 1.0 Attribute value normalization
                        //value = normalizeAttributeValue(value, attr);

                        // reset id-attributes
                        ((AttrImpl)attr).SetIdAttribute(false);

                        uri = fSymbolTable.AddSymbol(uri);

                        // find if for this prefix a URI was already declared
                        string declaredURI =  fNamespaceContext.GetURI(prefix);

                        if (prefix == XMLSymbols.EMPTY_STRING || declaredURI != uri) {
                            // attribute has no prefix (default namespace decl does not apply to attributes)
                            // OR
                            // attribute prefix is not declared
                            // OR
                            // conflict: attribute has a prefix that conficlicts with a binding
                            //           already active in scope

                            // Find if any prefix for attributes namespace URI is available
                            // in the scope
                            string declaredPrefix = fNamespaceContext.GetPrefix(uri);
                            if (declaredPrefix !=null && declaredPrefix !=XMLSymbols.EMPTY_STRING) {

                                // use the prefix that was found (declared previously for this URI
                                prefix = declaredPrefix;
                            } else {
                                if (prefix != XMLSymbols.EMPTY_STRING && fLocalNSBinder.GetURI(prefix) == null) {
                                    // the current prefix is not null and it has no in scope declaration

                                    // use this prefix
                                } else {

                                    // find a prefix following the pattern "NS" +index (starting at 1)
                                    // make sure this prefix is not declared in the current scope.
                                    int counter = 1;
                                    prefix = fSymbolTable.AddSymbol(PREFIX +counter++);
                                    while (fLocalNSBinder.GetURI(prefix)!=null) {
                                        prefix = fSymbolTable.AddSymbol(PREFIX +counter++);
                                    }

                                }
                                // add declaration for the new prefix
                                AddNamespaceDecl(prefix, uri, element);
                                value = fSymbolTable.AddSymbol(value);
                                fLocalNSBinder.DeclarePrefix(prefix, value);
                                fNamespaceContext.DeclarePrefix(prefix, uri);
                            }

                            // change prefix for this attribute
                            attr.Prefix = prefix;
                        }
                    } else { // attribute uri == null

                        // XML 1.0 Attribute value normalization
                        //value = normalizeAttributeValue(value, attr);

                        // reset id-attributes
                        ((AttrImpl)attr).SetIdAttribute(false);

                        if (attr.LocalName == null) {
                            // It is an error if document has DOM L1 nodes.
                            if (fNamespaceValidation) {
                                string msg = DOMMessageFormatter.FormatMessage(
                                    DOMMessageFormatter.DOM_DOMAIN,
                                    "NullLocalAttrName", new object[]{attr.NodeName});
                                ReportDOMError(fErrorHandler, fError, fLocator, msg, DOMErrorConstants.SEVERITY_FATAL_ERROR,
                                    "NullLocalAttrName");
                            } else {
                                string msg = DOMMessageFormatter.FormatMessage(
                                    DOMMessageFormatter.DOM_DOMAIN,
                                    "NullLocalAttrName", new object[]{attr.NodeName});
                                ReportDOMError(fErrorHandler, fError, fLocator, msg, DOMErrorConstants.SEVERITY_ERROR,
                                    "NullLocalAttrName");
                            }
                        } else {
                            // uri=null and no colon
                            // no fix up is needed: default namespace decl does not

                            // ---------------------------------------
                            // remove default attributes
                            // ---------------------------------------
                            // removeDefault(attr, attributes);
                        }
                    }
                }
            } // end loop for attributes
        }

        /// <summary>
        /// Adds a namespace attribute or replaces the value of existing namespace
        /// attribute with the given prefix and value for URI.
        /// In case prefix is empty will add/update default namespace declaration.
        /// </summary>
        /// <param name="prefix">the text to use as a namespace</param>
        /// <param name="uri">the URI that is being namespaced</param>
        /// <param name="element">the element that is having the namespace attribute applied</param>
        protected internal void AddNamespaceDecl(string prefix, string uri, ElementImpl element)
        {
            if (DEBUG) {
                Console.Out.WriteLine("[ns-fixup] addNamespaceDecl ["+prefix+"]");
            }
            if (prefix == XMLSymbols.EMPTY_STRING) {
                if (DEBUG) {
                    Console.Out.WriteLine("=>add xmlns=\""+uri+"\" declaration");
                }
                element.SetAttributeNS(NamespaceContextConstants.XMLNS_URI, XMLSymbols.PREFIX_XMLNS, uri);
            } else {
                if (DEBUG) {
                    Console.Out.WriteLine("=>add xmlns:"+prefix+"=\""+uri+"\" declaration");
                }
                element.SetAttributeNS(NamespaceContextConstants.XMLNS_URI, "xmlns:"+prefix, uri);
            }
        }

        //
        // Methods for well-formness checking
        //
        /// <summary>Check if CDATA section is well-formed</summary>
        /// <param name="datavalue"></param>
        /// <param name="isXML11Version">= true if XML 1.1</param>
        public static void IsCDataWF(DOMErrorHandler errorHandler, DOMErrorImpl error, DOMLocatorImpl locator, string datavalue, bool isXML11Version)
        {
            if (datavalue == null || (datavalue.Length == 0) ) {
                return;
            }

            char [] dataarray = datavalue.ToCharArray();
            int datalength = dataarray.Length;

            // version of the document is XML 1.1
            if (isXML11Version) {
                // we need to check all chracters as per production rules of XML11
                int i = 0;
                while(i < datalength){
                    char c = dataarray[i++];
                    if ( XML11Char.IsXML11Invalid(c) ) {
                        // check if this is a supplemental character
                        if (XMLChar.IsHighSurrogate(c) && i < datalength) {
                            char c2 = dataarray[i++];
                            if (XMLChar.IsLowSurrogate(c2) &&
                                XMLChar.IsSupplemental(XMLChar.Supplemental(c, c2))) {
                                continue;
                            }
                        }
                        string msg = DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.XML_DOMAIN,
                            "InvalidCharInCDSect",
                            new object[] { JavaInteger.ToString(c, 16)});
                        ReportDOMError(
                            errorHandler,
                            error,
                            locator,
                            msg,
                            DOMErrorConstants.SEVERITY_ERROR,
                            "wf-invalid-character");
                    }
                    else if (c == ']') {
                        int count = i;
                        if (count < datalength && dataarray[count] == ']') {
                            while (++count < datalength && dataarray[count] == ']') {
                                // do nothing
                            }
                            if (count < datalength && dataarray[count] == '>') {
                                // CDEndInContent
                                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.XML_DOMAIN, "CDEndInContent", null);
                                ReportDOMError(errorHandler, error, locator,msg, DOMErrorConstants.SEVERITY_ERROR, "wf-invalid-character");
                            }
                        }

                    }
                }
            } // version of the document is XML 1.0
            else {
                // we need to check all chracters as per production rules of XML 1.0
                int i = 0;
                while (i < datalength) {
                    char c = dataarray[i++];
                    if( XMLChar.IsInvalid(c) ) {
                        // check if this is a supplemental character
                        if (XMLChar.IsHighSurrogate(c) && i < datalength) {
                            char c2 = dataarray[i++];
                            if (XMLChar.IsLowSurrogate(c2) &&
                                XMLChar.IsSupplemental(XMLChar.Supplemental(c, c2))) {
                                continue;
                            }
                        }
                        // Note:  The key InvalidCharInCDSect from XMLMessages.properties
                        // is being used to obtain the message and DOM error type
                        // "wf-invalid-character" is used.  Also per DOM it is error but
                        // as per XML spec. it is fatal error
                        string msg = DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.XML_DOMAIN,
                            "InvalidCharInCDSect",
                            new object[]{JavaInteger.ToString(c, 16)});
                        ReportDOMError(errorHandler, error, locator, msg, DOMErrorConstants.SEVERITY_ERROR, "wf-invalid-character");
                    }
                    else if (c==']') {
                        int count = i;
                        if ( count< datalength && dataarray[count]==']' ) {
                            while (++count < datalength && dataarray[count]==']' ) {
                                // do nothing
                            }
                            if ( count < datalength && dataarray[count]=='>' ) {
                                string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.XML_DOMAIN, "CDEndInContent", null);
                                ReportDOMError(errorHandler, error, locator, msg, DOMErrorConstants.SEVERITY_ERROR, "wf-invalid-character");
                            }
                        }

                    }
                }
            } // end-else fDocument.isXMLVersion()
        }

        // isCDataWF
        /// <summary>NON-DOM: check for valid XML characters as per the XML version</summary>
        /// <param name="datavalue"></param>
        /// <param name="isXML11Version">= true if XML 1.1</param>
        public static void IsXMLCharWF(DOMErrorHandler errorHandler, DOMErrorImpl error, DOMLocatorImpl locator, string datavalue, bool isXML11Version)
        {
            if ( datavalue == null || (datavalue.Length == 0) ) {
                return;
            }

            char [] dataarray = datavalue.ToCharArray();
            int datalength = dataarray.Length;

            // version of the document is XML 1.1
            if(isXML11Version){
                //we need to check all characters as per production rules of XML11
                int i = 0 ;
                while (i < datalength) {
                    if(XML11Char.IsXML11Invalid(dataarray[i++])){
                        // check if this is a supplemental character
                        char ch = dataarray[i-1];
                        if (XMLChar.IsHighSurrogate(ch) && i < datalength) {
                            char ch2 = dataarray[i++];
                            if (XMLChar.IsLowSurrogate(ch2) &&
                                XMLChar.IsSupplemental(XMLChar.Supplemental(ch, ch2))) {
                                continue;
                            }
                        }
                        string msg = DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN, "InvalidXMLCharInDOM",
                            new object[]{JavaInteger.ToString(dataarray[i-1], 16)});
                        ReportDOMError(errorHandler, error, locator, msg, DOMErrorConstants.SEVERITY_ERROR,
                        "wf-invalid-character");
                    }
                }
            } // version of the document is XML 1.0
            else{
                // we need to check all characters as per production rules of XML 1.0
                int i = 0 ;
                while (i < datalength) {
                    if( XMLChar.IsInvalid(dataarray[i++]) ) {
                        // check if this is a supplemental character
                        char ch = dataarray[i-1];
                        if (XMLChar.IsHighSurrogate(ch) && i < datalength) {
                            char ch2 = dataarray[i++];
                            if (XMLChar.IsLowSurrogate(ch2) &&
                                XMLChar.IsSupplemental(XMLChar.Supplemental(ch, ch2))) {
                                continue;
                            }
                        }
                        string msg = DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN, "InvalidXMLCharInDOM",
                            new object[]{JavaInteger.ToString(dataarray[i-1], 16)});
                        ReportDOMError(errorHandler, error, locator, msg, DOMErrorConstants.SEVERITY_ERROR,
                        "wf-invalid-character");
                    }
                }
            } // end-else fDocument.isXMLVersion()
        }

        // isXMLCharWF
        /// <summary>NON-DOM: check if value of the comment is well-formed</summary>
        /// <param name="datavalue"></param>
        /// <param name="isXML11Version">= true if XML 1.1</param>
        public static void IsCommentWF(DOMErrorHandler errorHandler, DOMErrorImpl error, DOMLocatorImpl locator, string datavalue, bool isXML11Version)
        {
            if ( datavalue == null || (datavalue.Length == 0) ) {
                return;
            }

            char [] dataarray = datavalue.ToCharArray();
            int datalength = dataarray.Length ;

            // version of the document is XML 1.1
            if (isXML11Version) {
                // we need to check all chracters as per production rules of XML11
                int i = 0 ;
                while (i < datalength){
                    char c = dataarray[i++];
                    if ( XML11Char.IsXML11Invalid(c) ) {
                        // check if this is a supplemental character
                        if (XMLChar.IsHighSurrogate(c) && i < datalength) {
                            char c2 = dataarray[i++];
                            if (XMLChar.IsLowSurrogate(c2) &&
                                XMLChar.IsSupplemental(XMLChar.Supplemental(c, c2))) {
                                continue;
                            }
                        }
                        string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.XML_DOMAIN,
                            "InvalidCharInComment",
                            new object [] {JavaInteger.ToString(dataarray[i-1], 16)});
                        ReportDOMError(errorHandler, error, locator, msg, DOMErrorConstants.SEVERITY_ERROR, "wf-invalid-character");
                    }
                    else if (c == '-' && i < datalength && dataarray[i] == '-') {
                        string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.XML_DOMAIN,
                            "DashDashInComment", null);
                        // invalid: '--' in comment
                        ReportDOMError(errorHandler, error, locator, msg, DOMErrorConstants.SEVERITY_ERROR, "wf-invalid-character");
                    }
                }
            } // version of the document is XML 1.0
            else {
                // we need to check all chracters as per production rules of XML 1.0
                int i = 0;
                while (i < datalength){
                    char c = dataarray[i++];
                    if( XMLChar.IsInvalid(c) ){
                        // check if this is a supplemental character
                        if (XMLChar.IsHighSurrogate(c) && i < datalength) {
                            char c2 = dataarray[i++];
                            if (XMLChar.IsLowSurrogate(c2) &&
                                XMLChar.IsSupplemental(XMLChar.Supplemental(c, c2))) {
                                continue;
                            }
                        }
                        string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.XML_DOMAIN,
                            "InvalidCharInComment", new object [] {JavaInteger.ToString(dataarray[i-1], 16)});
                        ReportDOMError(errorHandler, error, locator, msg, DOMErrorConstants.SEVERITY_ERROR, "wf-invalid-character");
                    }
                    else if (c == '-' && i<datalength && dataarray[i]=='-'){
                        string msg = DOMMessageFormatter.FormatMessage(DOMMessageFormatter.XML_DOMAIN,
                            "DashDashInComment", null);
                        // invalid: '--' in comment
                        ReportDOMError(errorHandler, error, locator, msg, DOMErrorConstants.SEVERITY_ERROR, "wf-invalid-character");
                    }
                }

            } // end-else fDocument.isXMLVersion()
        }

        // isCommentWF
        /// <summary>NON-DOM: check if attribute value is well-formed</summary>
        /// <param name="attributes"></param>
        /// <param name="a"></param>
        /// <param name="value"></param>
        public static void IsAttrValueWF(DOMErrorHandler errorHandler, DOMErrorImpl error, DOMLocatorImpl locator, NamedNodeMap attributes, Attr a, string value, bool xml11Version)
        {
            if (a is AttrImpl && ((AttrImpl)a).HasStringValue()) {
                IsXMLCharWF(errorHandler, error, locator, value, xml11Version);
            } else {
                NodeList children = a.ChildNodes;
                //check each child node of the attribute's value
                for (int j = 0; j < children.Length; j++) {
                    Node child = children.Item(j);
                    //If the attribute's child is an entity refernce
                    if (child.NodeType == NodeConstants.ENTITY_REFERENCE_NODE) {
                        Document owner = a.OwnerDocument;
                        Entity ent = null;
                        //search for the entity in the docType
                        //of the attribute's ownerDocument
                        if (owner != null) {
                            DocumentType docType = owner.Doctype;
                            if (docType != null) {
                                NamedNodeMap entities = docType.Entities;
                                ent = (Entity) entities.GetNamedItemNS(
                                        "*",
                                        child.NodeName);
                            }
                        }
                        //If the entity was not found issue a fatal error
                        if (ent == null) {
                            string msg = DOMMessageFormatter.FormatMessage(
                                DOMMessageFormatter.DOM_DOMAIN, "UndeclaredEntRefInAttrValue",
                                new object[]{a.NodeName});
                            ReportDOMError(errorHandler, error, locator, msg, DOMErrorConstants.SEVERITY_ERROR,
                                "UndeclaredEntRefInAttrValue");
                        }
                    }
                    else {
                        // Text node
                        IsXMLCharWF(errorHandler, error, locator, child.NodeValue, xml11Version);
                    }
                }
            }
        }

        /// <summary>
        /// Reports a DOM error to the user handler.
        ///
        /// If the error is fatal, the processing will be always aborted.
        /// </summary>
        public static void ReportDOMError(DOMErrorHandler errorHandler, DOMErrorImpl error, DOMLocatorImpl locator, string message, short severity, string type)
        {
            if( errorHandler!=null ) {
                error.Reset();
                error.fMessage = message;
                error.fSeverity = severity;
                error.fLocator = locator;
                error.fType = type;
                error.fRelatedData = locator.fRelatedNode;

                if(!errorHandler.HandleError(error))
                    throw abort;
            }
            if( severity==DOMErrorConstants.SEVERITY_FATAL_ERROR )
                throw abort;
        }

        protected internal void UpdateQName(Node node, QName qname)
        {

            string prefix    = node.Prefix;
            string @namespace = node.NamespaceURI;
            string localName = node.LocalName;
            // REVISIT: the symbols are added too often: start/endElement
            //          and in the namespaceFixup. Should reduce number of calls to symbol table.
            qname.prefix = (prefix!=null && prefix.Length!=0)?fSymbolTable.AddSymbol(prefix):null;
            qname.localpart = (localName != null)?fSymbolTable.AddSymbol(localName):null;
            qname.rawname = fSymbolTable.AddSymbol(node.NodeName);
            qname.uri =  (@namespace != null)?fSymbolTable.AddSymbol(@namespace):null;
        }

        /* REVISIT: remove this method if DOM does not change spec.
        * Performs partial XML 1.0 attribute value normalization and replaces
        * attribute value if the value is changed after the normalization.
        * DOM defines that normalizeDocument acts as if the document was going
        * through a save and load cycle, given that serializer will not escape
        * any '\n' or '\r' characters on load those will be normalized.
        * Thus during normalize document we need to do the following:
        * - perform "2.11 End-of-Line Handling"
        * - replace #xD, #xA, #x9 with #x20 (white space).
        * Note: This alg. won't attempt to resolve entity references or character entity
        * references, since '&' will be escaped during serialization and during loading
        * this won't be recognized as entity reference, i.e. attribute value "&foo;" will
        * be serialized as "&amp;foo;" and thus after loading will be "&foo;" again.
        * @param value current attribute value
        * @param attr current attribute
        * @return String the value (could be original if normalization did not change
        * the string)
        */
        internal string NormalizeAttributeValue(string value, Attr attr)
        {
            if (!attr.Specified){
                // specified attributes should already have a normalized form
                // since those were added by validator
                return value;
            }
            int end = value.Length;
            // ensure capacity
            if (fNormalizedValue.ch.Length < end) {
                fNormalizedValue.ch = new char[end];
            }
            fNormalizedValue.length = 0;
            bool normalized = false;
            for (int i = 0; i < end; i++) {
                char c = value[i];
                if (c==0x0009 || c==0x000A) {
                   fNormalizedValue.ch[fNormalizedValue.length++] = ' ';
                   normalized = true;
                }
                else if(c==0x000D){
                   normalized = true;
                   fNormalizedValue.ch[fNormalizedValue.length++] = ' ';
                   int next = i+1;
                   if (next < end && value[next]==0x000A) i=next; // skip following xA
                }
                else {
                    fNormalizedValue.ch[fNormalizedValue.length++] = c;
                }
            }
            if (normalized){
               value = fNormalizedValue.ToString();
               attr.Value = value;
            }
            return value;
        }

        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal sealed class XMLAttributesProxy : XMLAttributes
        {
            private readonly DOMNormalizer outer;

            internal AttributeMap fAttributes;

            internal CoreDocumentImpl fDocument;

            internal ElementImpl fElement;

            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            internal readonly ArrayList fDTDTypes;

            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            internal readonly ArrayList fAugmentations;

            internal XMLAttributesProxy(DOMNormalizer outer)
            {
                this.outer = outer;
                fDTDTypes = new ArrayList(5);
                fAugmentations = new ArrayList(5);
            }

            public void SetAttributes(AttributeMap attributes, CoreDocumentImpl doc, ElementImpl elem)
            {
                fDocument = doc;
                fAttributes = attributes;
                fElement = elem;
                if (attributes != null) {
                    int length = attributes.Length;
                    fDTDTypes.SetSize(length);
                    fAugmentations.SetSize(length);
                    // REVISIT: this implementation does not store any value in augmentations
                    //          and basically not keeping augs in parallel to attributes map
                    //          untill all attributes are added (default attributes)
                    for (int i = 0; i < length; i++) {
                        fAugmentations[i] = new AugmentationsImpl();
                    }
                }
                else {
                    fDTDTypes.SetSize(0);
                    fAugmentations.SetSize(0);
                }
            }

            /// <summary>This method adds default declarations</summary>
            /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLAttributes.AddAttribute"/>
            public int AddAttribute(QName qname, string attrType, string attrValue)
            {
                int index = fElement.GetXercesAttribute(qname.uri, qname.localpart);
                // add defaults to the tree
                if (index < 0) {
                    // the default attribute was removed by a user and needed to
                    // be added back
                    AttrImpl attr = (AttrImpl)
                        ((CoreDocumentImpl) fElement.OwnerDocument).CreateAttributeNS(
                            qname.uri,
                            qname.rawname,
                            qname.localpart);
                    // REVISIT: the following should also update ID table
                    attr.NodeValue = attrValue;
                    index = fElement.SetXercesAttributeNode(attr);
                    fDTDTypes.Insert(index, attrType);
                    fAugmentations.Insert(index, new AugmentationsImpl());
                    attr.Specified = false;
                }
                else {
                    // default attribute is in the tree
                    // we don't need to do anything since prefix was already fixed
                    // at the namespace fixup time and value must be same value, otherwise
                    // attribute will be treated as specified and we will never reach
                    // this method.

                }
                return index;
            }

            public void RemoveAllAttributes()
            {
                // REVISIT: implement
            }

            public void RemoveAttributeAt(int attrIndex)
            {
                // REVISIT: implement
            }

            public int Length
            {
                get
                {
                    return(fAttributes != null)?fAttributes.Length:0;
                }
            }

            public int GetIndex(string qName)
            {
                // REVISIT: implement
                return -1;
            }

            public int GetIndex(string uri, string localPart)
            {
                // REVISIT: implement
                return -1;
            }

            public void SetName(int attrIndex, QName attrName)
            {
                // REVISIT: implement
            }

            public void GetName(int attrIndex, QName attrName)
            {
                if (fAttributes != null) {
                    outer.UpdateQName((Node)fAttributes.GetItem(attrIndex), attrName);
                }
            }

            public string GetPrefix(int index)
            {
                if (fAttributes != null) {
                    Node node = (Node) fAttributes.GetItem(index);
                    string prefix = node.Prefix;
                    prefix = (prefix != null && prefix.Length != 0) ? outer.fSymbolTable.AddSymbol(prefix) : null;
                    return prefix;
                }
                return null;
            }

            public string GetURI(int index)
            {
                if (fAttributes != null) {
                    Node node = (Node) fAttributes.GetItem(index);
                    string @namespace = node.NamespaceURI;
                    @namespace = (@namespace != null) ? outer.fSymbolTable.AddSymbol(@namespace) : null;
                    return @namespace;
                }
                return null;
            }

            public string GetLocalName(int index)
            {
                if (fAttributes != null) {
                    Node node = (Node) fAttributes.GetItem(index);
                    string localName = node.LocalName;
                    localName = (localName != null) ? outer.fSymbolTable.AddSymbol(localName) : null;
                    return localName;
                }
                return null;
            }

            public string GetQName(int index)
            {
                if (fAttributes != null) {
                    Node node = (Node) fAttributes.GetItem(index);
                    string rawname = outer.fSymbolTable.AddSymbol(node.NodeName);
                    return rawname;
                }
                return null;
            }

            public void SetType(int attrIndex, string attrType)
            {
                fDTDTypes[attrIndex] = attrType;
            }

            public string GetType(int index)
            {
                string type = (string) fDTDTypes[index];
                return (type != null) ? GetReportableType(type) : "CDATA";
            }

            public string GetType(string qName)
            {
                return "CDATA";
            }

            public string GetType(string uri, string localName)
            {
                return "CDATA";
            }

            private string GetReportableType(string type)
            {
                if (type[0] == '(') {
                    return "NMTOKEN";
                }
                return type;
            }

            public void SetValue(int attrIndex, string attrValue)
            {
                // REVISIT: is this desired behaviour?
                // The values are updated in the case datatype-normalization is turned on
                // in this case we need to make sure that specified attributes stay specified

                if (fAttributes != null){
                    AttrImpl attr = (AttrImpl)fAttributes.GetItem(attrIndex);
                    bool specified = attr.Specified;
                    attr.Value = attrValue;
                    attr.Specified = specified;

                }
            }

            public string GetValue(int index)
            {
                return (fAttributes !=null)?fAttributes.Item(index).NodeValue:"";
            }

            public string GetValue(string qName)
            {
                // REVISIT: implement
                return null;
            }

            public string GetValue(string uri, string localName)
            {
                if (fAttributes != null) {
                    Node node =  fAttributes.GetNamedItemNS(uri, localName);
                    return(node != null)? node.NodeValue:null;
                }
                return null;
            }

            public void SetNonNormalizedValue(int attrIndex, string attrValue)
            {
                // REVISIT: implement
            }

            public string GetNonNormalizedValue(int attrIndex)
            {
                // REVISIT: implement
                return null;
            }

            public void SetSpecified(int attrIndex, bool specified)
            {
                AttrImpl attr = (AttrImpl)fAttributes.GetItem(attrIndex);
                attr.Specified = specified;
            }

            public bool IsSpecified(int attrIndex)
            {
                return((Attr)fAttributes.GetItem(attrIndex)).Specified;
            }

            public Augmentations GetAugmentations(int attributeIndex)
            {
                return(Augmentations)fAugmentations[attributeIndex];
            }

            public Augmentations GetAugmentations(string uri, string localPart)
            {
                // REVISIT: implement
                return null;
            }

            public Augmentations GetAugmentations(string qName)
            {
                // REVISIT: implement
                return null;
            }

            /// <summary>Sets the augmentations of the attribute at the specified index.</summary>
            /// <param name="attrIndex">The attribute index.</param>
            /// <param name="augs">The augmentations.</param>
            public void SetAugmentations(int attrIndex, Augmentations augs)
            {
                fAugmentations[attrIndex] = augs;
            }
        }

        //
        // XMLDocumentHandler methods
        //
        /// <summary>The start of the document.</summary>
        /// <param name="locator">
        /// The document locator, or null if the document
        ///                 location cannot be reported during the parsing
        ///                 of this document. However, it is <em>strongly</em>
        ///                 recommended that a locator be supplied that can
        ///                 at least report the system identifier of the
        ///                 document.
        /// </param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <param name="namespaceContext">
        /// The namespace context in effect at the
        ///                 start of this document.
        ///                 This object represents the current context.
        ///                 Implementors of this class are responsible
        ///                 for copying the namespace bindings from the
        ///                 the current context (and its parent contexts)
        ///                 if that information is important.
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {
        }

        /// <summary>
        /// Notifies of the presence of an XMLDecl line in the document. If
        /// present, this method will be called immediately following the
        /// startDocument call.
        /// </summary>
        /// <param name="version">The XML version.</param>
        /// <param name="encoding">
        /// The IANA encoding name of the document, or null if
        ///                   not specified.
        /// </param>
        /// <param name="standalone">The standalone value, or null if not specified.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {
        }

        /// <summary>Notifies of the presence of the DOCTYPE line in the document.</summary>
        /// <param name="rootElement">The name of the root element.</param>
        /// <param name="publicId">
        /// The public identifier if an external DTD or null
        ///                 if the external DTD is specified using SYSTEM.
        /// </param>
        /// <param name="systemId">
        /// The system identifier if an external DTD, null
        ///                 otherwise.
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {
        }

        /// <summary>A comment.</summary>
        /// <param name="text">The text in the comment.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by application to signal an error.</exception>
        public virtual void Comment(XMLString text, Augmentations augs)
        {
        }

        /// <summary>
        /// A processing instruction. Processing instructions consist of a
        /// target name and, optionally, text data. The data is only meaningful
        /// to the application.
        ///
        /// Typically, a processing instruction's data will contain a series
        /// of pseudo-attributes. These pseudo-attributes follow the form of
        /// element attributes but are <strong>not</strong> parsed or presented
        /// to the application as anything other than text. The application is
        /// responsible for parsing the data.
        /// </summary>
        /// <param name="target">The target.</param>
        /// <param name="data">The data or null if none specified.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
        }

        /// <summary>The start of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            Element currentElement = (Element) fCurrentNode;
            int attrCount = attributes.Length;
            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>startElement: " +element+
                        " attrs.length="+attrCount);
            }

            for (int i = 0; i < attrCount; i++) {
                attributes.GetName(i, fAttrQName);
                Attr attr = null;

                attr = currentElement.GetAttributeNodeNS(fAttrQName.uri, fAttrQName.localpart);
                if (attr == null) {
                    // Must be a non-namespace aware DOM Level 1 node.
                    attr = currentElement.GetAttributeNode(fAttrQName.rawname);
                }
                AttributePSVI attrPSVI =
                    (AttributePSVI) attributes.GetAugmentations(i).GetItem(Constants.ATTRIBUTE_PSVI);

                if (attrPSVI != null) {
                    //REVISIT: instead we should be using augmentations:
                    // to set/retrieve Id attributes
                    XSTypeDefinition decl = attrPSVI.MemberTypeDefinition;
                    bool id = false;
                    if (decl != null) {
                        id = ((XSSimpleType)decl).IsIDType;
                    }
                    else {
                        decl = attrPSVI.TypeDefinition;
                        if (decl != null) {
                            id = ((XSSimpleType)decl).IsIDType;
                        }
                    }
                    if (id) {
                        ((ElementImpl)currentElement).SetIdAttributeNode(attr, true);
                    }

                    if (fPSVI) {
                        ((PSVIAttrNSImpl) attr).SetPSVI(attrPSVI);
                    }

                    // Updating the TypeInfo for this attribute.
                    ((AttrImpl) attr).SetType(decl);

                    if ((fConfiguration.features & DOMConfigurationImpl.DTNORMALIZATION) != 0) {
                        // datatype-normalization
                        // NOTE: The specified value MUST be set after we set
                        //       the node value because that turns the "specified"
                        //       flag to "true" which may overwrite a "false"
                        //       value from the attribute list.
                        string normalizedValue = attrPSVI.SchemaNormalizedValue;
                        if (normalizedValue != null) {
                            bool specified = attr.Specified;
                            attr.Value = normalizedValue;
                            if (!specified) {
                                ((AttrImpl) attr).Specified = specified;
                            }
                        }
                    }
                }
                else { // DTD
                    string type = null;
                    bool isDeclared = true.Equals(attributes.GetAugmentations(i).GetItem(Constants.ATTRIBUTE_DECLARED));
                    // For DOM Level 3 TypeInfo, the type name must
                    // be null if this attribute has not been declared
                    // in the DTD.
                    if (isDeclared) {
                        type = attributes.GetType(i);
                        if ("ID".Equals(type, StringComparison.Ordinal)) {
                            ((ElementImpl) currentElement).SetIdAttributeNode(attr, true);
                        }
                    }
                    // Updating the TypeInfo for this attribute.
                    ((AttrImpl) attr).SetType(type);
                }
            }
        }

        /// <summary>An empty element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>emptyElement: " +element);
            }

            StartElement(element, attributes, augs);
            EndElement(element, augs);
        }

        /// <summary>
        /// This method notifies the start of a general entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">The name of the general entity.</param>
        /// <param name="identifier">The resource identifier.</param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">if an error occurs. This should be handled by implementations of <see cref="LiquidTechnologies.Xerces.Xni.XMLDocumentHandler"/>.</exception>
        public virtual void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
        }

        /// <summary>
        /// Notifies of the presence of a TextDecl line in an entity. If present,
        /// this method will be called immediately following the startEntity call.
        ///
        /// <strong>Note:</strong> This method will never be called for the
        /// document entity; it is only called for external general entities
        /// referenced in document content.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="version">The XML version, or null if not specified.</param>
        /// <param name="encoding">The IANA encoding name of the entity.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void TextDecl(string version, string encoding, Augmentations augs)
        {
        }

        /// <summary>
        /// This method notifies the end of a general entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndGeneralEntity(string name, Augmentations augs)
        {
        }

        /// <summary>Character content.</summary>
        /// <param name="text">The content.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void Characters(XMLString text, Augmentations augs)
        {
        }

        /// <summary>
        /// Ignorable whitespace. For this method to be called, the document
        /// source must have some way of determining that the text containing
        /// only whitespace characters should be considered ignorable. For
        /// example, the validator can determine if a length of whitespace
        /// characters in the document are ignorable based on the element
        /// content model.
        /// </summary>
        /// <param name="text">The ignorable whitespace.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            fAllWhitespace = true;
        }

        /// <summary>The end of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndElement(QName element, Augmentations augs)
        {
            if (DEBUG_EVENTS) {
                Console.Out.WriteLine("==>endElement: " + element);
            }

            if (augs != null) {
                ElementPSVI elementPSVI = (ElementPSVI) augs.GetItem(Constants.ELEMENT_PSVI);
                if (elementPSVI != null) {
                    ElementImpl elementNode = (ElementImpl) fCurrentNode;
                    if (fPSVI) {
                        ((PSVIElementNSImpl) fCurrentNode).SetPSVI(elementPSVI);
                    }
                    // Updating the TypeInfo for this element.
                    if (elementNode is ElementNSImpl) {
                        XSTypeDefinition type = elementPSVI.MemberTypeDefinition;
                        if (type == null) {
                            type = elementPSVI.TypeDefinition;
                        }
                        ((ElementNSImpl) elementNode).SetType(type);
                    }
                    // include element default content (if one is available)
                    string normalizedValue = elementPSVI.SchemaNormalizedValue;
                    if ((fConfiguration.features & DOMConfigurationImpl.DTNORMALIZATION) != 0) {
                        if (normalizedValue !=null)
                            elementNode.TextContent = normalizedValue;
                    }
                    else {
                        // NOTE: this is a hack: it is possible that DOM had an empty element
                        // and validator sent default value using characters(), which we don't
                        // implement. Thus, here we attempt to add the default value.
                        string text = elementNode.TextContent;
                        if (text.Length == 0) {
                            // default content could be provided
                            if (normalizedValue !=null)
                                elementNode.TextContent = normalizedValue;
                        }
                    }
                    return;
                }
            }
            // DTD; elements have no type.
            if (fCurrentNode is ElementNSImpl) {
                ((ElementNSImpl) fCurrentNode).SetType(null);
            }
        }

        /// <summary>The start of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartCDATA(Augmentations augs)
        {
        }

        /// <summary>The end of a CDATA section.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndCDATA(Augmentations augs)
        {
        }

        /// <summary>The end of the document.</summary>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndDocument(Augmentations augs)
        {
        }

        /// <summary>Returns the document source.</summary>
        public virtual XMLDocumentSource DocumentSource
        {
            get
            {
                return null;
            }
            // <summary>Sets the document source.</summary>
            set
            {
            }
        }
    }
}
