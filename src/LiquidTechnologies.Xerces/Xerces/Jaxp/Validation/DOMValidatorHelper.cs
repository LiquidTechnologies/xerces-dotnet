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
// (org/apache/xerces/jaxp/validation/DOMValidatorHelper.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.NamespaceContextConstants;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>A validator helper for <c>DOMSource</c>s.</summary>
    internal sealed class DOMValidatorHelper : ValidatorHelper, EntityState
    {
        //
        // Constants
        //
        /// <summary>Chunk size (1024).</summary>
        private const int CHUNK_SIZE = (1 << 10);

        /// <summary>Chunk mask (CHUNK_SIZE - 1).</summary>
        private const int CHUNK_MASK = CHUNK_SIZE - 1;

        // property identifiers
        /// <summary>Property identifier: error reporter.</summary>
        private static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: namespace context.</summary>
        private static readonly string NAMESPACE_CONTEXT = Constants.XERCES_PROPERTY_PREFIX + Constants.NAMESPACE_CONTEXT_PROPERTY;

        /// <summary>Property identifier: XML Schema validator.</summary>
        private static readonly string SCHEMA_VALIDATOR = Constants.XERCES_PROPERTY_PREFIX + Constants.SCHEMA_VALIDATOR_PROPERTY;

        /// <summary>Property identifier: symbol table.</summary>
        private static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: validation manager.</summary>
        private static readonly string VALIDATION_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.VALIDATION_MANAGER_PROPERTY;

        /// <summary>Property identifier: xml schema version.</summary>
        private static readonly string XML_SCHEMA_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.XML_SCHEMA_VERSION_PROPERTY;

        //
        // Data
        //
        /// <summary>Error reporter.</summary>
        private readonly XMLErrorReporter fErrorReporter;

        /// <summary>The namespace context of this document: stores namespaces in scope. *</summary>
        private readonly NamespaceSupport fNamespaceContext;

        /// <summary>The namespace context of the DOMSource, includes context from ancestor nodes. *</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly DOMNamespaceContext fDOMNamespaceContext;

        /// <summary>Schema validator. *</summary>
        private readonly XMLSchemaValidatorImpl fSchemaValidator;

        /// <summary>Symbol table *</summary>
        private readonly SymbolTable fSymbolTable;

        /// <summary>Validation manager. *</summary>
        private readonly ValidationManager fValidationManager;

        /// <summary>Component manager. *</summary>
        private readonly XMLSchemaValidatorComponentManager fComponentManager;

        /// <summary>Simple Locator. *</summary>
        private readonly SimpleLocator fXMLLocator = new SimpleLocator(null, null, -1, -1, -1);

        /// <summary>DOM document handler. *</summary>
        private DOMDocumentHandler fDOMValidatorHandler;

        /// <summary>DOM result augmentor. *</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly DOMResultAugmentor fDOMResultAugmentor;

        /// <summary>DOM result builder. *</summary>
        private readonly DOMResultBuilder fDOMResultBuilder = new DOMResultBuilder();

        /// <summary>Map for tracking unparsed entities. *</summary>
        private NamedNodeMap fEntities = null;

        /// <summary>Array for holding character data. *</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly char[] fCharBuffer;

        /// <summary>Root node. *</summary>
        private Node fRoot;

        /// <summary>Current element. *</summary>
        private Node fCurrentElement;

        /// <summary>Fields for start element, end element, characters, comments and processing instructions. *</summary>
        internal readonly QName fElementQName = new QName();

        internal readonly QName fAttributeQName = new QName();

        internal readonly XMLAttributesImpl fAttributes = new XMLAttributesImpl();

        internal readonly XMLString fTempString = new XMLString();

        /// <summary>Flag indicating whether the schema version is 1.1.</summary>
        private readonly bool fIsXSD11;

        public DOMValidatorHelper(XMLSchemaValidatorComponentManager componentManager)
        {
            fDOMNamespaceContext = new DOMNamespaceContext(this);
            fDOMResultAugmentor = new DOMResultAugmentor(this);
            fCharBuffer = new char[CHUNK_SIZE];
                    fComponentManager = componentManager;
                    fErrorReporter = (XMLErrorReporter) fComponentManager.GetProperty(ERROR_REPORTER);
                    fNamespaceContext = (NamespaceSupport) fComponentManager.GetProperty(NAMESPACE_CONTEXT);
                    fSchemaValidator = (XMLSchemaValidatorImpl) fComponentManager.GetProperty(SCHEMA_VALIDATOR);
                    fSymbolTable = (SymbolTable) fComponentManager.GetProperty(SYMBOL_TABLE);
                    fValidationManager = (ValidationManager) fComponentManager.GetProperty(VALIDATION_MANAGER);
                    fIsXSD11 = Constants.W3C_XML_SCHEMA11_NS_URI.Equals(fComponentManager.GetProperty(XML_SCHEMA_VERSION));
        }

        /*
        * ValidatorHelper methods
        */
        public void Validate(Source source, Result result)
        {
            if (result is DOMResult || result == null) {
                DOMSource domSource = (DOMSource) source;
                DOMResult domResult = (DOMResult) result;
                Node node = domSource.Node;
                fRoot = node;
                if (node != null) {
                    fComponentManager.Reset();
                    fValidationManager.SetEntityState(this);
                    fDOMNamespaceContext.Reset();
                    string systemId = domSource.SystemId;
                    fXMLLocator.LiteralSystemId = systemId;
                    fXMLLocator.ExpandedSystemId = systemId;
                    fErrorReporter.SetDocumentLocator(fXMLLocator);
                    try {
                        Document document = node.NodeType == NodeConstants.DOCUMENT_NODE ? (Document) node : node.OwnerDocument;
                        if (node.NodeType == NodeConstants.DOCUMENT_TYPE_NODE
                                || (document != null && document.Doctype != null)) {
                            fComponentManager.CheckDoctype(fXMLLocator);
                        }
                        // regardless of what type of node this is, fire start and end document events
                        SetupEntityMap(document);
                        SetupDOMResultHandler(domSource, domResult);
                        fSchemaValidator.StartDocument(fXMLLocator, null, fDOMNamespaceContext, null);
                        Validate(node);
                        fSchemaValidator.EndDocument(null);
                    }
                    catch (XMLParseException e) {
                        throw Util.ToSAXParseException(e);
                    }
                    catch (XNIException e) {
                        throw Util.ToSAXException(e);
                    }
                    finally {
                        // Release references to application objects
                        fRoot = null;
                        fCurrentElement = null;
                        fEntities = null;
                        if (fDOMValidatorHandler != null) {
                            fDOMValidatorHandler.SetDOMResult(null);
                        }
                    }
                }
                return;
            }
            throw new ArgumentException(JAXPValidationMessageFormatter.FormatMessage(fComponentManager.Locale,
                    "SourceResultMismatch",
                    new object [] {source.GetType().Name, result.GetType().Name}));
        }

        /*
        * EntityState methods
        */
        public bool IsEntityDeclared(string name)
        {
            return false;
        }

        public bool IsEntityUnparsed(string name)
        {
            if (fEntities != null) {
                Entity entity = (Entity) fEntities.GetNamedItem(name);
                if (entity != null) {
                    return (entity.NotationName != null);
                }
            }
            return false;
        }

        /*
        * Other methods
        */
        /// <summary>Traverse the DOM and fire events to the schema validator.</summary>
        private void Validate(Node node)
        {
            Node top = node;
            bool useIsSameNode = UseIsSameNode(top);
            // Performs a non-recursive traversal of the DOM. This
            // will avoid a stack overflow for DOMs with high depth.
            while (node != null) {
                BeginNode(node);
                Node next = node.FirstChild;
                while (next == null) {
                    FinishNode(node);
                    if (top == node) {
                        break;
                    }
                    next = node.NextSibling;
                    if (next == null) {
                        node = node.ParentNode;
                        if (node == null || ((useIsSameNode) ?
                            top.IsSameNode(node) : top == node)) {
                            if (node != null) {
                                FinishNode(node);
                            }
                            next = null;
                            break;
                        }
                    }
                }
                node = next;
            }
        }

        /// <summary>Do processing for the start of a node.</summary>
        private void BeginNode(Node node)
        {
            switch (node.NodeType) {
                case NodeConstants.ELEMENT_NODE:
                    fCurrentElement = node;
                    // push namespace context
                    fNamespaceContext.PushContext();
                    // start element
                    FillQName(fElementQName, node);
                    ProcessAttributes(node.Attributes);
                    fSchemaValidator.StartElement(fElementQName, fAttributes, null);
                    break;
                case NodeConstants.TEXT_NODE:
                    if (fDOMValidatorHandler != null) {
                        fDOMValidatorHandler.SetIgnoringCharacters(true);
                        SendCharactersToValidator(node.NodeValue);
                        fDOMValidatorHandler.SetIgnoringCharacters(false);
                        fDOMValidatorHandler.Characters((Text) node);
                    }
                    else {
                        SendCharactersToValidator(node.NodeValue);
                    }
                    break;
                case NodeConstants.CDATA_SECTION_NODE:
                    if (fDOMValidatorHandler != null) {
                        fDOMValidatorHandler.SetIgnoringCharacters(true);
                        fSchemaValidator.StartCDATA(null);
                        SendCharactersToValidator(node.NodeValue);
                        fSchemaValidator.EndCDATA(null);
                        fDOMValidatorHandler.SetIgnoringCharacters(false);
                        fDOMValidatorHandler.Cdata((CDATASection) node);
                    }
                    else {
                        fSchemaValidator.StartCDATA(null);
                        SendCharactersToValidator(node.NodeValue);
                        fSchemaValidator.EndCDATA(null);
                    }
                    break;
                case NodeConstants.PROCESSING_INSTRUCTION_NODE:
                    // The XSD 1.0 validator does nothing with processing instructions so bypass it unless it's 1.1.
                    if (fIsXSD11) {
                        FillXMLString(fTempString, node.NodeValue);
                        fSchemaValidator.ProcessingInstruction(node.NodeName, fTempString, null);
                    }
                    // Send the ProcessingInstruction node directly to the result builder.
                    if (fDOMValidatorHandler != null) {
                        fDOMValidatorHandler.ProcessingInstruction((ProcessingInstruction) node);
                    }
                    break;
                case NodeConstants.COMMENT_NODE:
                    // The XSD 1.0 validator does nothing with comments so bypass it unless it's 1.1.
                    if (fIsXSD11) {
                        FillXMLString(fTempString, node.NodeValue);
                        fSchemaValidator.Comment(fTempString, null);
                    }
                    // Send the Comment node directly to the result builder.
                    if (fDOMValidatorHandler != null) {
                        fDOMValidatorHandler.Comment((Comment) node);
                    }
                    break;
                case NodeConstants.DOCUMENT_TYPE_NODE:
                    /**
                     * Send the DocumentType node directly to the result builder.
                     */
                    if (fDOMValidatorHandler != null) {
                        fDOMValidatorHandler.DoctypeDecl((DocumentType) node);
                    }
                    break;
                default: // Ignore other node types.
                    break;
            }
        }

        /// <summary>Do processing for the end of a node.</summary>
        private void FinishNode(Node node)
        {
            if (node.NodeType == NodeConstants.ELEMENT_NODE) {
                fCurrentElement = node;
                // end element
                FillQName(fElementQName, node);
                fSchemaValidator.EndElement(fElementQName, null);
                // pop namespace context
                fNamespaceContext.PopContext();
            }
        }

        /// <summary>
        /// Extracts NamedNodeMap of entities. We need this to validate
        /// elements and attributes of type xs:ENTITY, xs:ENTITIES or
        /// types dervied from them.
        /// </summary>
        private void SetupEntityMap(Document doc)
        {
            if (doc != null) {
                DocumentType docType = doc.Doctype;
                if (docType != null) {
                    fEntities = docType.Entities;
                    return;
                }
            }
            fEntities = null;
        }

        /// <summary>Sets up handler for <c>DOMResult</c>.</summary>
        private void SetupDOMResultHandler(DOMSource source, DOMResult result)
        {
            // If there's no DOMResult, unset the validator handler
            if (result == null) {
                fDOMValidatorHandler = null;
                fSchemaValidator.DocumentHandler = null;
                return;
            }
            Node nodeResult = result.Node;
            // If the source node and result node are the same use the DOMResultAugmentor.
            // Otherwise use the DOMResultBuilder.
            if (source.Node == nodeResult) {
                fDOMValidatorHandler = fDOMResultAugmentor;
                fDOMResultAugmentor.SetDOMResult(result);
                fSchemaValidator.DocumentHandler = fDOMResultAugmentor;
                return;
            }
            if (result.Node == null) {
                try {
                    DocumentBuilderFactory factory = DocumentBuilderFactory.NewInstance();
                    factory.IsNamespaceAware = true;
                    DocumentBuilder builder = factory.NewDocumentBuilder();
                    result.Node = builder.NewDocument();
                }
                catch (ParserConfigurationException e) {
                    throw new SAXException(e);
                }
            }
            fDOMValidatorHandler = fDOMResultBuilder;
            fDOMResultBuilder.SetDOMResult(result);
            fSchemaValidator.DocumentHandler = fDOMResultBuilder;
        }

        private void FillQName(QName toFill, Node node)
        {
            string prefix = node.Prefix;
            string localName = node.LocalName;
            string rawName = node.NodeName;
            string @namespace = node.NamespaceURI;
            toFill.prefix = (prefix != null) ? fSymbolTable.AddSymbol(prefix) : XMLSymbols.EMPTY_STRING;
            toFill.localpart = (localName != null) ? fSymbolTable.AddSymbol(localName) : XMLSymbols.EMPTY_STRING;
            toFill.rawname = (rawName != null) ? fSymbolTable.AddSymbol(rawName) : XMLSymbols.EMPTY_STRING;
            toFill.uri = (@namespace != null && @namespace.Length > 0) ? fSymbolTable.AddSymbol(@namespace) : null;
        }

        private void ProcessAttributes(NamedNodeMap attrMap)
        {
            int attrCount = attrMap.Length;
            fAttributes.RemoveAllAttributes();
            for (int i = 0; i < attrCount; ++i) {
                Attr attr = (Attr) attrMap.Item(i);
                string value = attr.Value;
                if (value == null) {
                    value = XMLSymbols.EMPTY_STRING;
                }
                FillQName(fAttributeQName, attr);
                // REVISIT: Assuming all attributes are of type CDATA. The actual type may not matter. -- mrglavas
                fAttributes.AddAttributeNS(fAttributeQName, XMLSymbols.fCDATASymbol, value);
                fAttributes.SetSpecified(i, attr.Specified);
                // REVISIT: Should we be looking at non-namespace attributes
                // for additional mappings? Should we detect illegal namespace
                // declarations and exclude them from the context? -- mrglavas
                if (fAttributeQName.uri == NamespaceContextConstants.XMLNS_URI) {
                    // process namespace attribute
                    if (fAttributeQName.prefix == XMLSymbols.PREFIX_XMLNS) {
                        fNamespaceContext.DeclarePrefix(fAttributeQName.localpart, value.Length != 0 ? fSymbolTable.AddSymbol(value) : null);
                    }
                    else {
                        fNamespaceContext.DeclarePrefix(XMLSymbols.EMPTY_STRING, value.Length != 0 ? fSymbolTable.AddSymbol(value) : null);
                    }
                }
            }
        }

        private void SendCharactersToValidator(string str)
        {
            if (str != null) {
                int length = str.Length;
                int remainder = length & CHUNK_MASK;
                if (remainder > 0) {
                    str.GetChars(0, remainder, fCharBuffer, 0);
                    fTempString.SetValues(fCharBuffer, 0, remainder);
                    fSchemaValidator.Characters(fTempString, null);
                }
                int i = remainder;
                while (i < length) {
                    str.GetChars(i, i += CHUNK_SIZE, fCharBuffer, 0);
                    fTempString.SetValues(fCharBuffer, 0, CHUNK_SIZE);
                    fSchemaValidator.Characters(fTempString, null);
                }
            }
        }

        private void FillXMLString(XMLString toFill, string str)
        {
            int length = str.Length;
            char[] strArray;
            if (length <= fCharBuffer.Length) {
                str.GetChars(0, length, fCharBuffer, 0);
                strArray = fCharBuffer;
            }
            else {
                strArray = str.ToCharArray();
            }
            toFill.SetValues(strArray, 0, length);
        }

        /// <summary>
        /// Use isSameNode() for testing node identity if the DOM implementation
        /// supports DOM Level 3 core and it isn't the Xerces implementation.
        /// </summary>
        private bool UseIsSameNode(Node node)
        {
            if (node is NodeImpl) {
                return false;
            }
            Document doc = node.NodeType == NodeConstants.DOCUMENT_NODE
                ? (Document) node : node.OwnerDocument;
            return (doc != null && doc.Implementation.HasFeature("Core", "3.0"));
        }

        /// <summary>Returns the current element node.</summary>
        internal Node CurrentElement
        {
            get
            {
                return fCurrentElement;
            }
        }

        /// <summary>NamespaceContext for the DOMSource, includes context for ancestor nodes.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        internal sealed class DOMNamespaceContext : NamespaceContext
        {
            private readonly DOMValidatorHelper outer;

            //
            // Data
            //
            /// <summary>
            /// Namespace binding information. This array is composed of a
            /// series of tuples containing the namespace binding information:
            /// &lt;prefix, uri&gt;.
            /// </summary>
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            internal string[] fNamespace;

            /// <summary>The size of the namespace information array.</summary>
            internal int fNamespaceSize = 0;

            /// <summary>
            /// Flag indicating whether the namespace context
            /// has been from the root node's ancestors.
            /// </summary>
            internal bool fDOMContextBuilt = false;

            internal DOMNamespaceContext(DOMValidatorHelper outer)
            {
                this.outer = outer;
                fNamespace = new string[16 * 2];
            }

            //
            // Methods
            //
            public void PushContext()
            {
                outer.fNamespaceContext.PushContext();
            }

            public void PopContext()
            {
                outer.fNamespaceContext.PopContext();
            }

            public bool DeclarePrefix(string prefix, string uri)
            {
                return outer.fNamespaceContext.DeclarePrefix(prefix, uri);
            }

            public bool DeletePrefix(string prefix)
            {
                return outer.fNamespaceContext.DeletePrefix(prefix);
            }

            public string GetURI(string prefix)
            {
                string uri = outer.fNamespaceContext.GetURI(prefix);
                if (uri == null) {
                    if (!fDOMContextBuilt) {
                        FillNamespaceContext();
                        fDOMContextBuilt = true;
                    }
                    if (fNamespaceSize > 0 &&
                        !outer.fNamespaceContext.ContainsPrefix(prefix)) {
                        uri = GetURI0(prefix);
                    }
                }
                return uri;
            }

            public string GetPrefix(string uri)
            {
                return outer.fNamespaceContext.GetPrefix(uri);
            }

            public int DeclaredPrefixCount
            {
                get
                {
                    return outer.fNamespaceContext.DeclaredPrefixCount;
                }
            }

            public string GetDeclaredPrefixAt(int index)
            {
                return outer.fNamespaceContext.GetDeclaredPrefixAt(index);
            }

            public Enumeration AllPrefixes
            {
                get
                {
                    return outer.fNamespaceContext.AllPrefixes;
                }
            }

            public void Reset()
            {
                fDOMContextBuilt = false;
                fNamespaceSize = 0;
            }

            private void FillNamespaceContext()
            {
                if (outer.fRoot != null) {
                    Node currentNode = outer.fRoot.ParentNode;
                    while (currentNode != null) {
                        if (NodeConstants.ELEMENT_NODE == currentNode.NodeType) {
                            NamedNodeMap attributes = currentNode.Attributes;
                            int attrCount = attributes.Length;
                            for (int i = 0; i < attrCount; ++i) {
                                Attr attr = (Attr) attributes.Item(i);
                                string value = attr.Value;
                                if (value == null) {
                                    value = XMLSymbols.EMPTY_STRING;
                                }
                                outer.FillQName(outer.fAttributeQName, attr);
                                // REVISIT: Should we be looking at non-namespace attributes
                                // for additional mappings? Should we detect illegal namespace
                                // declarations and exclude them from the context? -- mrglavas
                                if (outer.fAttributeQName.uri == NamespaceContextConstants.XMLNS_URI) {
                                    // process namespace attribute
                                    if (outer.fAttributeQName.prefix == XMLSymbols.PREFIX_XMLNS) {
                                        DeclarePrefix0(outer.fAttributeQName.localpart, value.Length != 0 ? outer.fSymbolTable.AddSymbol(value) : null);
                                    }
                                    else {
                                        DeclarePrefix0(XMLSymbols.EMPTY_STRING, value.Length != 0 ? outer.fSymbolTable.AddSymbol(value) : null);
                                    }
                                }
                            }

                        }
                        currentNode = currentNode.ParentNode;
                    }
                }
            }

            private void DeclarePrefix0(string prefix, string uri)
            {
                // resize array, if needed
                if (fNamespaceSize == fNamespace.Length) {
                    string[] namespacearray = new string[fNamespaceSize * 2];
                    Array.Copy(fNamespace, 0, namespacearray, 0, fNamespaceSize);
                    fNamespace = namespacearray;
                }

                // bind prefix to uri in current context
                fNamespace[fNamespaceSize++] = prefix;
                fNamespace[fNamespaceSize++] = uri;
            }

            private string GetURI0(string prefix)
            {
                // find prefix in the DOM context
                for (int i = 0; i < fNamespaceSize; i += 2) {
                    if (fNamespace[i] == prefix) {
                        return fNamespace[i + 1];
                    }
                }
                // prefix not found
                return null;
            }
        }
    }
}
