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
// (org/apache/xerces/impl/dtd/DTDGrammar.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dtd.Models;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    /// <summary>
    /// A DTD grammar. This class implements the XNI handler interfaces
    /// for DTD information so that it can build the appropriate validation
    /// structures automatically from the callbacks.
    /// </summary>
    public class DTDGrammar : XMLDTDHandler, XMLDTDContentModelHandler, EntityState, Grammar, XMLContentSpec.Provider
    {
        //
        // Constants
        //
        /// <summary>Top level scope (-1).</summary>
        public const int TOP_LEVEL_SCOPE = -1;

        // private
        /// <summary>Chunk shift (8).</summary>
        private const int CHUNK_SHIFT = 8;

        // 2^8 = 256
        /// <summary>Chunk size (1 << CHUNK_SHIFT).</summary>
        private const int CHUNK_SIZE = (1 << CHUNK_SHIFT);

        /// <summary>Chunk mask (CHUNK_SIZE - 1).</summary>
        private const int CHUNK_MASK = CHUNK_SIZE - 1;

        /// <summary>Initial chunk count (1 << (10 - CHUNK_SHIFT)).</summary>
        private const int INITIAL_CHUNK_COUNT = (1 << (10 - CHUNK_SHIFT));

        // 2^10 = 1k
        /// <summary>List flag (0x80).</summary>
        private const short LIST_FLAG = 0x80;

        /// <summary>List mask (~LIST_FLAG).</summary>
        private const short LIST_MASK = ~LIST_FLAG;

        // debugging
        /// <summary>Debug DTDGrammar.</summary>
        private static readonly bool DEBUG = false;

        //
        // Data
        //
        protected internal XMLDTDSource fDTDSource = null;

        protected internal XMLDTDContentModelSource fDTDContentModelSource = null;

        /// <summary>Current element index.</summary>
        protected internal int fCurrentElementIndex;

        /// <summary>Current attribute index.</summary>
        protected internal int fCurrentAttributeIndex;

        /// <summary>fReadingExternalDTD</summary>
        protected internal bool fReadingExternalDTD = false;

        /// <summary>Symbol table.</summary>
        private SymbolTable fSymbolTable;

        // The XMLDTDDescription with which this Grammar is associated
        protected internal XMLDTDDescription fGrammarDescription = null;

        // element declarations
        /// <summary>Number of element declarations.</summary>
        private int fElementDeclCount = 0;

        /// <summary>Element declaration name.</summary>
        private QName[][] fElementDeclName = new QName[INITIAL_CHUNK_COUNT][];

        /// <summary>Element declaration type.</summary>
        /// <seealso cref="XMLElementDecl"/>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private short[][] fElementDeclType;

        /// <summary>
        /// Element declaration content spec index. This index value is used
        /// to refer to the content spec information tables.
        /// </summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[][] fElementDeclContentSpecIndex;

        /// <summary>
        /// Element declaration content model validator. This validator is
        /// constructed from the content spec nodes.
        /// </summary>
        private ContentModelValidator[][] fElementDeclContentModelValidator = new ContentModelValidator[INITIAL_CHUNK_COUNT][];

        /// <summary>First attribute declaration of an element declaration.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[][] fElementDeclFirstAttributeDeclIndex;

        /// <summary>Last attribute declaration of an element declaration.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[][] fElementDeclLastAttributeDeclIndex;

        // attribute declarations
        /// <summary>Number of attribute declarations.</summary>
        private int fAttributeDeclCount = 0;

        /// <summary>Attribute declaration name.</summary>
        private QName[][] fAttributeDeclName = new QName[INITIAL_CHUNK_COUNT][];

        // is this grammar immutable?  (fully constructed and not changeable)
        private bool fIsImmutable = false;

        /// <summary>Attribute declaration type.</summary>
        /// <seealso cref="XMLAttributeDecl"/>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private short[][] fAttributeDeclType;

        /// <summary>Attribute declaration enumeration values.</summary>
        private string[][][] fAttributeDeclEnumeration = new string[INITIAL_CHUNK_COUNT][][];

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private short[][] fAttributeDeclDefaultType;

        private DatatypeValidator[][] fAttributeDeclDatatypeValidator = new DatatypeValidator[INITIAL_CHUNK_COUNT][];

        private string[][] fAttributeDeclDefaultValue = new string[INITIAL_CHUNK_COUNT][];

        private string[][] fAttributeDeclNonNormalizedDefaultValue = new string[INITIAL_CHUNK_COUNT][];

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[][] fAttributeDeclNextAttributeDeclIndex;

        // content specs
        
        // here saves the content spec binary trees for element decls,
        // each element with a content model will hold a pointer which is
        // the index of the head node of the content spec tree.
        private int fContentSpecCount = 0;

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private short[][] fContentSpecType;

        private object[][] fContentSpecValue = new object[INITIAL_CHUNK_COUNT][];

        private object[][] fContentSpecOtherValue = new object[INITIAL_CHUNK_COUNT][];

        // entities
        private int fEntityCount = 0;

        private string[][] fEntityName = new string[INITIAL_CHUNK_COUNT][];

        private string[][] fEntityValue = new string[INITIAL_CHUNK_COUNT][];

        private string[][] fEntityPublicId = new string[INITIAL_CHUNK_COUNT][];

        private string[][] fEntitySystemId = new string[INITIAL_CHUNK_COUNT][];

        private string[][] fEntityBaseSystemId = new string[INITIAL_CHUNK_COUNT][];

        private string[][] fEntityNotation = new string[INITIAL_CHUNK_COUNT][];

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private sbyte[][] fEntityIsPE;

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private sbyte[][] fEntityInExternal;

        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[][] fEntityParamEntityRefs;

        private bool fHasInternalSubset;

        internal virtual void SetHasInternalSubset(bool hasInternalSubset)
        {
            fHasInternalSubset = hasInternalSubset;
        }

        internal virtual bool HasInternalSubset()
        {
            return fHasInternalSubset;
        }

        // notations
        private int fNotationCount = 0;

        private string[][] fNotationName = new string[INITIAL_CHUNK_COUNT][];

        private string[][] fNotationPublicId = new string[INITIAL_CHUNK_COUNT][];

        private string[][] fNotationSystemId = new string[INITIAL_CHUNK_COUNT][];

        private string[][] fNotationBaseSystemId = new string[INITIAL_CHUNK_COUNT][];

        // other information
        /// <summary>Element index mapping table.</summary>
        private QNameHashtable fElementIndexMap = new QNameHashtable();

        /// <summary>Entity index mapping table.</summary>
        private QNameHashtable fEntityIndexMap = new QNameHashtable();

        /// <summary>Notation index mapping table.</summary>
        private QNameHashtable fNotationIndexMap = new QNameHashtable();

        // temp variables
        /// <summary>Mixed.</summary>
        private bool fMixed;

        /// <summary>Temporary qualified name.</summary>
        private readonly QName fQName = new QName();

        /// <summary>Temporary qualified name.</summary>
        private readonly QName fQName2 = new QName();

        /// <summary>Temporary Attribute decl.</summary>
        protected internal readonly XMLAttributeDecl fAttributeDecl = new XMLAttributeDecl();

        // for buildSyntaxTree method
        private int fLeafCount = 0;

        #pragma warning disable CS0414 // PORT: assigned but never read, kept from Java
        private int fEpsilonIndex = -1;
        #pragma warning restore CS0414

        /// <summary>Element declaration.</summary>
        private XMLElementDecl fElementDecl = new XMLElementDecl();

        /// <summary>Entity declaration.</summary>
        private XMLEntityDecl fEntityDecl = new XMLEntityDecl();

        /// <summary>Simple type.</summary>
        private XMLSimpleType fSimpleType = new XMLSimpleType();

        /// <summary>Content spec node.</summary>
        private XMLContentSpec fContentSpec = new XMLContentSpec();

        /// <summary>table of XMLElementDecl</summary>
        internal Hashtable fElementDeclTab = new Hashtable();

        /// <summary>Children content model operation stack.</summary>
        private short[] fOpStack = null;

        /// <summary>Children content model index stack.</summary>
        private int[] fNodeIndexStack = null;

        /// <summary>Children content model previous node index stack.</summary>
        private int[] fPrevNodeIndexStack = null;

        /// <summary>Stack depth</summary>
        private int fDepth = 0;

        /// <summary>Entity stack.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private bool[] fPEntityStack;

        private int fPEDepth = 0;

        // additional fields(columns) for the element Decl pool in the Grammar
        /// <summary>flag if the elementDecl is External.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[][] fElementDeclIsExternal;

        // additional fields(columns) for the attribute Decl pool in the Grammar
        /// <summary>flag if the AttributeDecl is External.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[][] fAttributeDeclIsExternal;

        // for mixedElement method
        internal int valueIndex = -1;

        internal int prevNodeIndex = -1;

        internal int nodeIndex = -1;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public DTDGrammar(SymbolTable symbolTable, XMLDTDDescription desc)
        {
            fElementDeclType = new short[INITIAL_CHUNK_COUNT][];
            fElementDeclContentSpecIndex = new int[INITIAL_CHUNK_COUNT][];
            fElementDeclFirstAttributeDeclIndex = new int[INITIAL_CHUNK_COUNT][];
            fElementDeclLastAttributeDeclIndex = new int[INITIAL_CHUNK_COUNT][];
            fAttributeDeclType = new short[INITIAL_CHUNK_COUNT][];
            fAttributeDeclDefaultType = new short[INITIAL_CHUNK_COUNT][];
            fAttributeDeclNextAttributeDeclIndex = new int[INITIAL_CHUNK_COUNT][];
            fContentSpecType = new short[INITIAL_CHUNK_COUNT][];
            fEntityIsPE = new sbyte[INITIAL_CHUNK_COUNT][];
            fEntityInExternal = new sbyte[INITIAL_CHUNK_COUNT][];
            fEntityParamEntityRefs = new int[INITIAL_CHUNK_COUNT][];
            fPEntityStack = new bool[4];
            fElementDeclIsExternal = new int[INITIAL_CHUNK_COUNT][];
            fAttributeDeclIsExternal = new int[INITIAL_CHUNK_COUNT][];
                    fSymbolTable = symbolTable;
                    fGrammarDescription = desc;
        }

        // <init>(SymbolTable)
        
        // Grammar methods
        
        // return the XMLDTDDescription object with which this is associated
        public virtual XMLGrammarDescription GrammarDescription
        {
            get
            {
                return fGrammarDescription;
            }
        }

        // getGrammarDescription():  XMLGrammarDescription
        
        //
        // Public methods
        //
        /// <summary>Returns true if the specified element declaration is external.</summary>
        /// <param name="elementDeclIndex">The element declaration index.</param>
        public virtual bool GetElementDeclIsExternal(int elementDeclIndex)
        {

            if (elementDeclIndex < 0) {
                return false;
            }

            int chunk = elementDeclIndex >> CHUNK_SHIFT;
            int index = elementDeclIndex & CHUNK_MASK;
            return (fElementDeclIsExternal[chunk][index] != 0);
        }

        // getElementDeclIsExternal(int):boolean
        /// <summary>Returns true if the specified attribute declaration is external.</summary>
        /// <param name="attributeDeclIndex">Attribute declaration index.</param>
        public virtual bool GetAttributeDeclIsExternal(int attributeDeclIndex)
        {

            if (attributeDeclIndex < 0) {
                return false;
            }

            int chunk = attributeDeclIndex >> CHUNK_SHIFT;
            int index = attributeDeclIndex & CHUNK_MASK;
            return (fAttributeDeclIsExternal[chunk][index] != 0);
        }

        public virtual int GetAttributeDeclIndex(int elementDeclIndex, string attributeDeclName)
        {
            if (elementDeclIndex == -1) {
                return -1;
            }
            int attDefIndex = GetFirstAttributeDeclIndex(elementDeclIndex);
            while (attDefIndex != -1) {
                GetAttributeDecl(attDefIndex, fAttributeDecl);

                if (fAttributeDecl.name.rawname == attributeDeclName
                    || attributeDeclName.Equals(fAttributeDecl.name.rawname, StringComparison.Ordinal) ) {
                    return attDefIndex;
                }
                attDefIndex = GetNextAttributeDeclIndex(attDefIndex);
            }
            return -1;
        }

        // getAttributeDeclIndex (int,QName)
        
        //
        // XMLDTDHandler methods
        //
        /// <summary>The start of the DTD.</summary>
        /// <param name="locator">
        /// The document locator, or null if the document
        ///                 location cannot be reported during the parsing of
        ///                 the document DTD. However, it is <em>strongly</em>
        ///                 recommended that a locator be supplied that can
        ///                 at least report the base URI of the DTD.
        /// </param>
        /// <param name="augs">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        public virtual void StartDTD(XMLLocator locator, Augmentations augs)
        {
            //Initialize stack
            fOpStack = null;
            fNodeIndexStack = null;
            fPrevNodeIndexStack = null;
        }

        // startDTD(XMLLocator)
        /// <summary>
        /// This method notifies of the start of an entity. The DTD has the
        /// pseudo-name of "[dtd]" and parameter entity names start with '%'.
        ///
        /// <strong>Note:</strong> Since the DTD is an entity, the handler
        /// will be notified of the start of the DTD entity by calling the
        /// startParameterEntity method with the entity name "[dtd]" <em>before</em> calling
        /// the startDTD method.
        /// </summary>
        /// <param name="name">The name of the parameter entity.</param>
        /// <param name="identifier">The resource identifier.</param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal parameter entities).
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartParameterEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {

            // keep track of this entity before fEntityDepth is increased
            if (fPEDepth == fPEntityStack.Length) {
                bool[] entityarray = new bool[fPEntityStack.Length * 2];
                Array.Copy(fPEntityStack, 0, entityarray, 0, fPEntityStack.Length);
                fPEntityStack = entityarray;
            }
            fPEntityStack[fPEDepth] = fReadingExternalDTD;
            fPEDepth++;
        }

        // startParameterEntity(String,XMLResourceIdentifier,String,Augmentations)
        /// <summary>The start of the DTD external subset.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartExternalSubset(XMLResourceIdentifier identifier, Augmentations augs)
        {
            fReadingExternalDTD = true;
        }

        // startExternalSubset(Augmentations)
        /// <summary>
        /// This method notifies the end of an entity. The DTD has the pseudo-name
        /// of "[dtd]" and parameter entity names start with '%'.
        ///
        /// <strong>Note:</strong> Since the DTD is an entity, the handler
        /// will be notified of the end of the DTD entity by calling the
        /// endEntity method with the entity name "[dtd]" <em>after</em> calling
        /// the endDTD method.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndParameterEntity(string name, Augmentations augs)
        {

            fPEDepth--;
            fReadingExternalDTD = fPEntityStack[fPEDepth];
        }

        // endParameterEntity(String,Augmentations)
        /// <summary>The end of the DTD external subset.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndExternalSubset(Augmentations augs)
        {
            fReadingExternalDTD = false;
        }

        // endExternalSubset(Augmentations)
        /// <summary>An element declaration.</summary>
        /// <param name="name">The name of the element.</param>
        /// <param name="contentModel">The element content model.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ElementDecl(string name, string contentModel, Augmentations augs)
        {

            XMLElementDecl tmpElementDecl = (XMLElementDecl) fElementDeclTab[name] ;

            // check if it is already defined
            if ( tmpElementDecl != null ) {
                if (tmpElementDecl.type == -1) {
                    fCurrentElementIndex = GetElementDeclIndex(name);
                }
                else {
                    // duplicate element, ignored.
                    return;
                }
            }
            else {
                fCurrentElementIndex = CreateElementDecl();//create element decl
            }

            XMLElementDecl elementDecl       = new XMLElementDecl();

            fQName.SetValues(null, name, name, null);

            elementDecl.name.SetValues(fQName);

            elementDecl.contentModelValidator = null;
            elementDecl.scope= -1;
            if (contentModel.Equals("EMPTY", StringComparison.Ordinal)) {
                elementDecl.type = XMLElementDecl.TYPE_EMPTY;
            }
            else if (contentModel.Equals("ANY", StringComparison.Ordinal)) {
                elementDecl.type = XMLElementDecl.TYPE_ANY;
            }
            else if (contentModel.StartsWith("(", StringComparison.Ordinal) ) {
                if (contentModel.IndexOf("#PCDATA", StringComparison.Ordinal) > 0 ) {
                    elementDecl.type = XMLElementDecl.TYPE_MIXED;
                }
                else {
                    elementDecl.type = XMLElementDecl.TYPE_CHILDREN;
                }
            }


            //add(or set) this elementDecl to the local cache
            this.fElementDeclTab[name] = elementDecl;

            fElementDecl = elementDecl;
            AddContentSpecToElement(elementDecl);

            if ( DEBUG ) {
                Console.Out.WriteLine(  "name = " + fElementDecl.name.localpart );
                Console.Out.WriteLine(  "Type = " + fElementDecl.type );
            }

            SetElementDecl(fCurrentElementIndex, fElementDecl );//set internal structure

            int chunk = fCurrentElementIndex >> CHUNK_SHIFT;
            int index = fCurrentElementIndex & CHUNK_MASK;
            EnsureElementDeclCapacity(chunk);
            fElementDeclIsExternal[chunk][index] = (fReadingExternalDTD || fPEDepth > 0) ? 1 : 0;
        }

        // elementDecl(String,String)
        /// <summary>An attribute declaration.</summary>
        /// <param name="elementName">
        /// The name of the element that this attribute
        ///                      is associated with.
        /// </param>
        /// <param name="attributeName">The name of the attribute.</param>
        /// <param name="type">
        /// The attribute type. This value will be one of
        ///                      the following: "CDATA", "ENTITY", "ENTITIES",
        ///                      "ENUMERATION", "ID", "IDREF", "IDREFS",
        ///                      "NMTOKEN", "NMTOKENS", or "NOTATION".
        /// </param>
        /// <param name="enumeration">
        /// If the type has the value "ENUMERATION", this
        ///                      array holds the allowed attribute values;
        ///                      otherwise, this array is null.
        /// </param>
        /// <param name="defaultType">
        /// The attribute default type. This value will be
        ///                      one of the following: "#FIXED", "#IMPLIED",
        ///                      "#REQUIRED", or null.
        /// </param>
        /// <param name="defaultValue">
        /// The attribute default value, or null if no
        ///                      default value is specified.
        /// </param>
        /// <param name="nonNormalizedDefaultValue">
        /// The attribute default value with no normalization
        ///                      performed, or null if no default value is specified.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void AttributeDecl(string elementName, string attributeName, string type, string[] enumeration, string defaultType, XMLString defaultValue, XMLString nonNormalizedDefaultValue, Augmentations augs)
        {

            if ( this.fElementDeclTab.ContainsKey( (string) elementName) ) {
                //if ElementDecl has already being created in the Grammar then remove from table,
                //this.fElementDeclTab.remove( (String) elementName );
            }
            // then it is forward reference to a element decl, create the elementDecl first.
            else {
                fCurrentElementIndex = CreateElementDecl();//create element decl

                XMLElementDecl elementDecl       = new XMLElementDecl();
                elementDecl.name.SetValues(null, elementName, elementName, null);

                elementDecl.scope= -1;

                //add(or set) this elementDecl to the local cache
                this.fElementDeclTab[elementName] = elementDecl;

                //set internal structure
                SetElementDecl(fCurrentElementIndex, elementDecl );
            }

            //Get Grammar index to grammar array
            int elementIndex       = GetElementDeclIndex(elementName);

            //return, when more than one definition is provided for the same attribute of given element type
            //only the first declaration is binding and later declarations are ignored
            if (GetAttributeDeclIndex(elementIndex, attributeName) != -1) {
                return;
            }

            fCurrentAttributeIndex = CreateAttributeDecl();// Create current Attribute Decl

            fSimpleType.Clear();
            if ( defaultType != null ) {
                if ( defaultType.Equals( "#FIXED", StringComparison.Ordinal) ) {
                    fSimpleType.defaultType = XMLSimpleType.DEFAULT_TYPE_FIXED;
                } else if ( defaultType.Equals( "#IMPLIED", StringComparison.Ordinal) ) {
                    fSimpleType.defaultType = XMLSimpleType.DEFAULT_TYPE_IMPLIED;
                } else if ( defaultType.Equals( "#REQUIRED", StringComparison.Ordinal) ) {
                    fSimpleType.defaultType = XMLSimpleType.DEFAULT_TYPE_REQUIRED;
                }
            }
            if ( DEBUG ) {
                Console.Out.WriteLine("defaultvalue = " + defaultValue.ToString() );
            }
            fSimpleType.defaultValue      = defaultValue!=null ?  defaultValue.ToString() : null;
            fSimpleType.nonNormalizedDefaultValue      = nonNormalizedDefaultValue!=null ?  nonNormalizedDefaultValue.ToString() : null;
            fSimpleType.enumeration       = enumeration;

            if (type.Equals("CDATA", StringComparison.Ordinal)) {
                fSimpleType.type = XMLSimpleType.TYPE_CDATA;
            }
            else if ( type.Equals("ID", StringComparison.Ordinal) ) {
                fSimpleType.type = XMLSimpleType.TYPE_ID;
            }
            else if ( type.StartsWith("IDREF", StringComparison.Ordinal) ) {
                fSimpleType.type = XMLSimpleType.TYPE_IDREF;
                if (type.IndexOf("S", StringComparison.Ordinal) > 0) {
                    fSimpleType.list = true;
                }
            }
            else if (type.Equals("ENTITIES", StringComparison.Ordinal)) {
                fSimpleType.type = XMLSimpleType.TYPE_ENTITY;
                fSimpleType.list = true;
            }
            else if (type.Equals("ENTITY", StringComparison.Ordinal)) {
                fSimpleType.type = XMLSimpleType.TYPE_ENTITY;
            }
            else if (type.Equals("NMTOKENS", StringComparison.Ordinal)) {
                fSimpleType.type = XMLSimpleType.TYPE_NMTOKEN;
                fSimpleType.list = true;
            }
            else if (type.Equals("NMTOKEN", StringComparison.Ordinal)) {
                fSimpleType.type = XMLSimpleType.TYPE_NMTOKEN;
            }
            else if (type.StartsWith("NOTATION", StringComparison.Ordinal) ) {
                fSimpleType.type = XMLSimpleType.TYPE_NOTATION;
            }
            else if (type.StartsWith("ENUMERATION", StringComparison.Ordinal) ) {
                fSimpleType.type = XMLSimpleType.TYPE_ENUMERATION;
            }
            else {
                // REVISIT: Report error message. -Ac
                Console.Error.WriteLine("!!! unknown attribute type "+type);
            }
            // REVISIT: The datatype should be stored with the attribute value
            //          and not special-cased in the XMLValidator. -Ac
            //fSimpleType.datatypeValidator = fDatatypeValidatorFactory.createDatatypeValidator(type, null, facets, fSimpleType.list);

            fQName.SetValues(null, attributeName, attributeName, null);
            fAttributeDecl.SetValues( fQName, fSimpleType, false );

            SetAttributeDecl(elementIndex, fCurrentAttributeIndex, fAttributeDecl);

            int chunk = fCurrentAttributeIndex >> CHUNK_SHIFT;
            int index = fCurrentAttributeIndex & CHUNK_MASK;
            EnsureAttributeDeclCapacity(chunk);
            fAttributeDeclIsExternal[chunk][index] = (fReadingExternalDTD || fPEDepth > 0) ?  1 : 0;
        }

        // attributeDecl(String,String,String,String[],String,XMLString,XMLString, Augmentations)
        /// <summary>An internal entity declaration.</summary>
        /// <param name="name">
        /// The name of the entity. Parameter entity names start with
        ///             '%', whereas the name of a general entity is just the
        ///             entity name.
        /// </param>
        /// <param name="text">The value of the entity.</param>
        /// <param name="nonNormalizedText">
        /// The non-normalized value of the entity. This
        ///             value contains the same sequence of characters that was in
        ///             the internal entity declaration, without any entity
        ///             references expanded.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void InternalEntityDecl(string name, XMLString text, XMLString nonNormalizedText, Augmentations augs)
        {

            int entityIndex = GetEntityDeclIndex(name);
            if( entityIndex == -1){
                entityIndex = CreateEntityDecl();
                bool isPE = name.StartsWith("%", StringComparison.Ordinal);
                bool inExternal = (fReadingExternalDTD || fPEDepth > 0);
                XMLEntityDecl  entityDecl = new XMLEntityDecl();
                entityDecl.SetValues(name,null,null, null, null,
                                     text.ToString(), isPE, inExternal);
                if (augs != null) {
                    int? count = (int?) augs.GetItem(Constants.PARAMETER_ENTITY_REFERENCE_COUNT);
                    if (count != null) {
                        entityDecl.paramEntityRefs = count.Value;
                    }
                }

                SetEntityDecl(entityIndex, entityDecl);
            }
        }

        // internalEntityDecl(String,XMLString,XMLString)
        /// <summary>An external entity declaration.</summary>
        /// <param name="name">
        /// The name of the entity. Parameter entity names start
        ///                 with '%', whereas the name of a general entity is just
        ///                 the entity name.
        /// </param>
        /// <param name="identifier">
        /// An object containing all location information
        ///                      pertinent to this external entity declaration.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ExternalEntityDecl(string name, XMLResourceIdentifier identifier, Augmentations augs)
        {

            int entityIndex = GetEntityDeclIndex(name);
            if( entityIndex == -1){
                entityIndex = CreateEntityDecl();
                bool isPE = name.StartsWith("%", StringComparison.Ordinal);
                bool inExternal = (fReadingExternalDTD || fPEDepth > 0);

                XMLEntityDecl  entityDecl = new XMLEntityDecl();
                entityDecl.SetValues(name, identifier.PublicId, identifier.LiteralSystemId,
                                    identifier.BaseSystemId,
                                    null, null, isPE, inExternal);

                SetEntityDecl(entityIndex, entityDecl);
            }
        }

        // externalEntityDecl(String, XMLResourceIdentifier, Augmentations)
        /// <summary>An unparsed entity declaration.</summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="identifier">
        /// An object containing all location information
        ///                      pertinent to this entity.
        /// </param>
        /// <param name="notation">The name of the notation.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void UnparsedEntityDecl(string name, XMLResourceIdentifier identifier, string notation, Augmentations augs)
        {

            XMLEntityDecl  entityDecl = new XMLEntityDecl();
            bool isPE = name.StartsWith("%", StringComparison.Ordinal);
            bool inExternal = (fReadingExternalDTD || fPEDepth > 0);

            entityDecl.SetValues(name,identifier.PublicId,identifier.LiteralSystemId,
                                identifier.BaseSystemId, notation,
                                null, isPE, inExternal);
            int entityIndex = GetEntityDeclIndex(name);
            if (entityIndex == -1) {
                entityIndex = CreateEntityDecl();
                SetEntityDecl(entityIndex, entityDecl);
            }
        }

        // unparsedEntityDecl(String,StringXMLResourceIdentifier,Augmentations)
        /// <summary>A notation declaration</summary>
        /// <param name="name">The name of the notation.</param>
        /// <param name="identifier">
        /// An object containing all location information
        ///                      pertinent to this notation.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void NotationDecl(string name, XMLResourceIdentifier identifier, Augmentations augs)
        {

            XMLNotationDecl  notationDecl = new XMLNotationDecl();
            notationDecl.SetValues(name,identifier.PublicId,identifier.LiteralSystemId,
                    identifier.BaseSystemId);
            int notationIndex = GetNotationDeclIndex(name);
            if (notationIndex == -1) {
                notationIndex = CreateNotationDecl();
                SetNotationDecl(notationIndex, notationDecl);
            }
        }

        // notationDecl(String,XMLResourceIdentifier,Augmentations)
        /// <summary>The end of the DTD.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndDTD(Augmentations augs)
        {
            fIsImmutable = true;
            // make sure our description contains useful stuff...
            if (fGrammarDescription.RootName == null) {
                // we don't know what the root is; so use possibleRoots...
                int chunk, index = 0;
                string currName = null;
                int size = fElementDeclCount;
                ArrayList elements = new ArrayList(size); // PORT: Java ArrayList<String>; setPossibleRoots takes the raw list

                for (int i = 0; i < size; ++i) {
                    chunk = i >> CHUNK_SHIFT;
                    index = i & CHUNK_MASK;
                    currName = fElementDeclName[chunk][index].rawname;
                    elements.Add(currName);
                }
                fGrammarDescription.SetPossibleRoots(elements);
            }
        }

        // setDTDSource(XMLDTDSource)
        
        // returns the source of this handler
        public virtual XMLDTDSource DTDSource
        {
            get
            {
                return fDTDSource;
            }
            set
            {
                fDTDSource = value;
            }
        }

        // getDTDSource():  XMLDTDSource
        
        // no-op methods
        /// <summary>
        /// Notifies of the presence of a TextDecl line in an entity. If present,
        /// this method will be called immediately following the startEntity call.
        ///
        /// <strong>Note:</strong> This method is only called for external
        /// parameter entities referenced in the DTD.
        /// </summary>
        /// <param name="version">The XML version, or null if not specified.</param>
        /// <param name="encoding">The IANA encoding name of the entity.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void TextDecl(string version, string encoding, Augmentations augs)
        {
        }

        /// <summary>A comment.</summary>
        /// <param name="text">The text in the comment.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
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
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
        }

        /// <summary>The start of an attribute list.</summary>
        /// <param name="elementName">
        /// The name of the element that this attribute
        ///                    list is associated with.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartAttlist(string elementName, Augmentations augs)
        {
        }

        /// <summary>The end of an attribute list.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndAttlist(Augmentations augs)
        {
        }

        /// <summary>The start of a conditional section.</summary>
        /// <param name="type">
        /// The type of the conditional section. This value will
        ///             either be CONDITIONAL_INCLUDE or CONDITIONAL_IGNORE.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="XMLDTDHandler.CONDITIONAL_INCLUDE"/>
        /// <seealso cref="XMLDTDHandler.CONDITIONAL_IGNORE"/>
        public virtual void StartConditional(short type, Augmentations augs)
        {
        }

        /// <summary>Characters within an IGNORE conditional section.</summary>
        /// <param name="text">The ignored text.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        public virtual void IgnoredCharacters(XMLString text, Augmentations augs)
        {
        }

        /// <summary>The end of a conditional section.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndConditional(Augmentations augs)
        {
        }

        // get content model source
        public virtual XMLDTDContentModelSource DTDContentModelSource
        {
            get
            {
                return fDTDContentModelSource;
            }
            set
            {
                fDTDContentModelSource = value;
            }
        }

        /// <summary>
        /// The start of a content model. Depending on the type of the content
        /// model, specific methods may be called between the call to the
        /// startContentModel method and the call to the endContentModel method.
        /// </summary>
        /// <param name="elementName">The name of the element.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartContentModel(string elementName, Augmentations augs)
        {

            XMLElementDecl elementDecl = (XMLElementDecl) this.fElementDeclTab[elementName];
            if ( elementDecl != null ) {
                fElementDecl = elementDecl;
            }
            fDepth = 0;
            InitializeContentModelStack();
        }

        // startContentModel(String)
        /// <summary>
        /// A start of either a mixed or children content model. A mixed
        /// content model will immediately be followed by a call to the
        /// <c>pcdata()</c> method. A children content model will
        /// contain additional groups and/or elements.
        /// </summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="Any"/>
        /// <seealso cref="Empty"/>
        public virtual void StartGroup(Augmentations augs)
        {
            fDepth++;
            InitializeContentModelStack();
            fMixed = false;
        }

        // startGroup()
        /// <summary>
        /// The appearance of "#PCDATA" within a group signifying a
        /// mixed content model. This method will be the first called
        /// following the content model's <c>startGroup()</c>.
        /// </summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="StartGroup"/>
        public virtual void Pcdata(Augmentations augs)
        {
            fMixed = true;
        }

        // pcdata()
        /// <summary>A referenced element in a mixed or children content model.</summary>
        /// <param name="elementName">The name of the referenced element.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void Element(string elementName, Augmentations augs)
        {
            if (fMixed) {
                if (fNodeIndexStack[fDepth] == -1 ) {
                    fNodeIndexStack[fDepth] = AddUniqueLeafNode(elementName);
                }
                else {
                    fNodeIndexStack[fDepth] = AddContentSpecNode(XMLContentSpec.CONTENTSPECNODE_CHOICE,
                                                                 fNodeIndexStack[fDepth],
                                                                 AddUniqueLeafNode(elementName));
                }
            }
            else {
                fNodeIndexStack[fDepth] = AddContentSpecNode(XMLContentSpec.CONTENTSPECNODE_LEAF, elementName);
            }
        }

        // element(String)
        /// <summary>
        /// The separator between choices or sequences of a mixed or children
        /// content model.
        /// </summary>
        /// <param name="separator">The type of children separator.</param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandler.SEPARATOR_CHOICE"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandler.SEPARATOR_SEQUENCE"/>
        public virtual void Separator(short separator, Augmentations augs)
        {

            if (!fMixed) {
                if (fOpStack[fDepth] != XMLContentSpec.CONTENTSPECNODE_SEQ && separator == XMLDTDContentModelHandlerConstants.SEPARATOR_CHOICE ) {
                    if (fPrevNodeIndexStack[fDepth] != -1) {
                        fNodeIndexStack[fDepth] = AddContentSpecNode(fOpStack[fDepth], fPrevNodeIndexStack[fDepth], fNodeIndexStack[fDepth]);
                    }
                    fPrevNodeIndexStack[fDepth] = fNodeIndexStack[fDepth];
                    fOpStack[fDepth] = XMLContentSpec.CONTENTSPECNODE_CHOICE;
                } else if (fOpStack[fDepth] != XMLContentSpec.CONTENTSPECNODE_CHOICE && separator == XMLDTDContentModelHandlerConstants.SEPARATOR_SEQUENCE) {
                    if (fPrevNodeIndexStack[fDepth] != -1) {
                        fNodeIndexStack[fDepth] = AddContentSpecNode(fOpStack[fDepth], fPrevNodeIndexStack[fDepth], fNodeIndexStack[fDepth]);
                    }
                    fPrevNodeIndexStack[fDepth] = fNodeIndexStack[fDepth];
                    fOpStack[fDepth] = XMLContentSpec.CONTENTSPECNODE_SEQ;
                }
            }
        }

        // separator(short)
        /// <summary>
        /// The occurrence count for a child in a children content model or
        /// for the mixed content model group.
        /// </summary>
        /// <param name="occurrence">
        /// The occurrence count for the last element
        ///                   or group.
        /// </param>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandler.OCCURS_ZERO_OR_ONE"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandler.OCCURS_ZERO_OR_MORE"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandler.OCCURS_ONE_OR_MORE"/>
        public virtual void Occurrence(short occurrence, Augmentations augs)
        {

            if (!fMixed) {
                if (occurrence == XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_ONE ) {
                    fNodeIndexStack[fDepth] = AddContentSpecNode(XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE, fNodeIndexStack[fDepth], -1);
                } else if ( occurrence == XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_MORE ) {
                    fNodeIndexStack[fDepth] = AddContentSpecNode(XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE, fNodeIndexStack[fDepth], -1 );
                } else if ( occurrence == XMLDTDContentModelHandlerConstants.OCCURS_ONE_OR_MORE) {
                    fNodeIndexStack[fDepth] = AddContentSpecNode(XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE, fNodeIndexStack[fDepth], -1 );
                }
            }
        }

        // occurrence(short)
        /// <summary>The end of a group for mixed or children content models.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndGroup(Augmentations augs)
        {

            if (!fMixed) {
                if (fPrevNodeIndexStack[fDepth] != -1) {
                    fNodeIndexStack[fDepth] = AddContentSpecNode(fOpStack[fDepth], fPrevNodeIndexStack[fDepth], fNodeIndexStack[fDepth]);
                }
                int nodeIndex = fNodeIndexStack[fDepth--];
                fNodeIndexStack[fDepth] = nodeIndex;
            }
        }

        // endGroup()
        
        // no-op methods
        /// <summary>A content model of ANY.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="Empty"/>
        /// <seealso cref="StartGroup"/>
        public virtual void Any(Augmentations augs)
        {
        }

        /// <summary>A content model of EMPTY.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="Any"/>
        /// <seealso cref="StartGroup"/>
        public virtual void Empty(Augmentations augs)
        {
        }

        /// <summary>The end of a content model.</summary>
        /// <param name="augs">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndContentModel(Augmentations augs)
        {
        }

        //
        // Grammar methods
        //
        /// <summary>Returns true if this grammar is namespace aware.</summary>
        public virtual bool IsNamespaceAware
        {
            get
            {
                return false;
            }
        }

        // isNamespaceAware():boolean
        /// <summary>Returns the symbol table.</summary>
        public virtual SymbolTable SymbolTable
        {
            get
            {
                return fSymbolTable;
            }
        }

        // getSymbolTable():SymbolTable
        /// <summary>
        /// Returns the index of the first element declaration. This index
        /// is then used to query more information about the element declaration.
        /// </summary>
        /// <seealso cref="GetNextElementDeclIndex"/>
        /// <seealso cref="ElementDecl"/>
        public virtual int FirstElementDeclIndex
        {
            get
            {
                return fElementDeclCount >= 0 ? 0 : -1;
            }
        }

        // getFirstElementDeclIndex():int
        /// <summary>
        /// Returns the next index of the element declaration following the
        /// specified element declaration.
        /// </summary>
        /// <param name="elementDeclIndex">The element declaration index.</param>
        public virtual int GetNextElementDeclIndex(int elementDeclIndex)
        {
            return elementDeclIndex < fElementDeclCount - 1
                 ? elementDeclIndex + 1 : -1;
        }

        // getNextElementDeclIndex(int):int
        /// <summary>getElementDeclIndex</summary>
        /// <param name="elementDeclName"></param>
        /// <returns>index of the elementDeclName in scope</returns>
        public virtual int GetElementDeclIndex(string elementDeclName)
        {
            int mapping = fElementIndexMap.Get(elementDeclName);
            //System.out.println("getElementDeclIndex("+elementDeclName+") -> "+mapping);
            return mapping;
        }

        // getElementDeclIndex(String):int
        /// <summary>Returns the element decl index.</summary>
        /// <param name="elementDeclQName">qualilfied name of the element</param>
        public virtual int GetElementDeclIndex(QName elementDeclQName)
        {
            return GetElementDeclIndex(elementDeclQName.rawname);
        }

        // getElementDeclIndex(QName):int
        /// <summary>
        /// make separate function for getting contentSpecType of element.
        /// we can avoid setting of the element values.
        /// </summary>
        public virtual short GetContentSpecType(int elementIndex)
        {
            if (elementIndex < 0 || elementIndex >= fElementDeclCount) {
                return -1 ;
            }

            int chunk = elementIndex >> CHUNK_SHIFT;
            int index = elementIndex &  CHUNK_MASK;

            if(fElementDeclType[chunk][index] == -1){
                return -1 ;
                    }
            else{
                           return (short) (fElementDeclType[chunk][index] & LIST_MASK);
                    }
        }

        //getContentSpecType
        /// <summary>getElementDecl</summary>
        /// <param name="elementDeclIndex"></param>
        /// <param name="elementDecl">The values of this structure are set by this call.</param>
        /// <returns>True if find the element, False otherwise.</returns>
        public virtual bool GetElementDecl(int elementDeclIndex, XMLElementDecl elementDecl)
        {

            if (elementDeclIndex < 0 || elementDeclIndex >= fElementDeclCount) {
                return false;
            }

            int chunk = elementDeclIndex >> CHUNK_SHIFT;
            int index = elementDeclIndex &  CHUNK_MASK;

            elementDecl.name.SetValues(fElementDeclName[chunk][index]);

            if (fElementDeclType[chunk][index] == -1) {
                elementDecl.type                    = -1;
                elementDecl.simpleType.list = false;
            } else {
                elementDecl.type            = (short) (fElementDeclType[chunk][index] & LIST_MASK);
                elementDecl.simpleType.list = (fElementDeclType[chunk][index] & LIST_FLAG) != 0;
            }

            /* Validators are null until we add that code */
            if (elementDecl.type == XMLElementDecl.TYPE_CHILDREN || elementDecl.type == XMLElementDecl.TYPE_MIXED) {
                elementDecl.contentModelValidator = GetElementContentModelValidator(elementDeclIndex);
            }

            elementDecl.simpleType.datatypeValidator = null;
            elementDecl.simpleType.defaultType       = -1;
            elementDecl.simpleType.defaultValue      = null;

            return true;
        }

        // getElementDecl(int,XMLElementDecl):boolean
        internal virtual QName GetElementDeclName(int elementDeclIndex)
        {
            if (elementDeclIndex < 0 || elementDeclIndex >= fElementDeclCount) {
                return null;
            }
            int chunk = elementDeclIndex >> CHUNK_SHIFT;
            int index = elementDeclIndex &  CHUNK_MASK;
            return fElementDeclName[chunk][index];
        }

        // REVISIT: Make this getAttributeDeclCount/getAttributeDeclAt. -Ac
        /// <summary>getFirstAttributeDeclIndex</summary>
        /// <param name="elementDeclIndex"></param>
        /// <returns>index of the first attribute for element declaration elementDeclIndex</returns>
        public virtual int GetFirstAttributeDeclIndex(int elementDeclIndex)
        {
            int chunk = elementDeclIndex >> CHUNK_SHIFT;
            int index = elementDeclIndex &  CHUNK_MASK;

            return  fElementDeclFirstAttributeDeclIndex[chunk][index];
        }

        // getFirstAttributeDeclIndex
        /// <summary>getNextAttributeDeclIndex</summary>
        /// <param name="attributeDeclIndex"></param>
        /// <returns>index of the next attribute of the attribute at attributeDeclIndex</returns>
        public virtual int GetNextAttributeDeclIndex(int attributeDeclIndex)
        {
            int chunk = attributeDeclIndex >> CHUNK_SHIFT;
            int index = attributeDeclIndex &  CHUNK_MASK;

            return fAttributeDeclNextAttributeDeclIndex[chunk][index];
        }

        // getNextAttributeDeclIndex
        /// <summary>getAttributeDecl</summary>
        /// <param name="attributeDeclIndex"></param>
        /// <param name="attributeDecl">The values of this structure are set by this call.</param>
        /// <returns>true if getAttributeDecl was able to fill in the value of attributeDecl</returns>
        public virtual bool GetAttributeDecl(int attributeDeclIndex, XMLAttributeDecl attributeDecl)
        {
            if (attributeDeclIndex < 0 || attributeDeclIndex >= fAttributeDeclCount) {
                return false;
            }
            int chunk = attributeDeclIndex >> CHUNK_SHIFT;
            int index = attributeDeclIndex & CHUNK_MASK;

            attributeDecl.name.SetValues(fAttributeDeclName[chunk][index]);

            short attributeType;
            bool isList;

            if (fAttributeDeclType[chunk][index] == -1) {

                attributeType = -1;
                isList = false;
            } else {
                attributeType = (short) (fAttributeDeclType[chunk][index] & LIST_MASK);
                isList = (fAttributeDeclType[chunk][index] & LIST_FLAG) != 0;
            }
            attributeDecl.simpleType.SetValues(attributeType,fAttributeDeclName[chunk][index].localpart,
                                               fAttributeDeclEnumeration[chunk][index],
                                               isList, fAttributeDeclDefaultType[chunk][index],
                                               fAttributeDeclDefaultValue[chunk][index],
                                               fAttributeDeclNonNormalizedDefaultValue[chunk][index],
                                               fAttributeDeclDatatypeValidator[chunk][index]);
            return true;
        }

        // getAttributeDecl
        /// <summary>Returns whether the given attribute is of type CDATA or not</summary>
        /// <param name="elName">The element name.</param>
        /// <param name="atName">The attribute name.</param>
        /// <returns>true if the attribute is of type CDATA</returns>
        public virtual bool IsCDATAAttribute(QName elName, QName atName)
        {
            int elDeclIdx = GetElementDeclIndex(elName);
            if (GetAttributeDecl(elDeclIdx, fAttributeDecl)
                && fAttributeDecl.simpleType.type != XMLSimpleType.TYPE_CDATA){
                return false;
            }
            return true;
        }

        /// <summary>getEntityDeclIndex</summary>
        /// <param name="entityDeclName"></param>
        /// <returns>the index of the EntityDecl</returns>
        public virtual int GetEntityDeclIndex(string entityDeclName)
        {
            if (entityDeclName == null) {
                return -1;
            }

            return fEntityIndexMap.Get(entityDeclName);
        }

        // getEntityDeclIndex
        /// <summary>getEntityDecl</summary>
        /// <param name="entityDeclIndex"></param>
        /// <param name="entityDecl"></param>
        /// <returns>
        /// true if getEntityDecl was able to fill entityDecl with the contents of the entity
        /// with index entityDeclIndex
        /// </returns>
        public virtual bool GetEntityDecl(int entityDeclIndex, XMLEntityDecl entityDecl)
        {
            if (entityDeclIndex < 0 || entityDeclIndex >= fEntityCount) {
                return false;
            }
            int chunk = entityDeclIndex >> CHUNK_SHIFT;
            int index = entityDeclIndex & CHUNK_MASK;

            entityDecl.SetValues(fEntityName[chunk][index],
                                 fEntityPublicId[chunk][index],
                                 fEntitySystemId[chunk][index],
                                 fEntityBaseSystemId[chunk][index],
                                 fEntityNotation[chunk][index],
                                 fEntityValue[chunk][index],
                                 fEntityIsPE[chunk][index] == 0 ? false : true ,
                                 fEntityInExternal[chunk][index] == 0 ? false : true );
            entityDecl.paramEntityRefs = fEntityParamEntityRefs[chunk][index];

            return true;
        }

        // getEntityDecl
        /// <summary>getNotationDeclIndex</summary>
        /// <param name="notationDeclName"></param>
        /// <returns>the index if found a notation with the name, otherwise -1.</returns>
        public virtual int GetNotationDeclIndex(string notationDeclName)
        {
            if (notationDeclName == null) {
                return -1;
            }

            return fNotationIndexMap.Get(notationDeclName);
        }

        // getNotationDeclIndex
        /// <summary>getNotationDecl</summary>
        /// <param name="notationDeclIndex"></param>
        /// <param name="notationDecl"></param>
        /// <returns>
        /// return true of getNotationDecl can fill notationDecl with information about
        /// the notation at notationDeclIndex.
        /// </returns>
        public virtual bool GetNotationDecl(int notationDeclIndex, XMLNotationDecl notationDecl)
        {
            if (notationDeclIndex < 0 || notationDeclIndex >= fNotationCount) {
                return false;
            }
            int chunk = notationDeclIndex >> CHUNK_SHIFT;
            int index = notationDeclIndex & CHUNK_MASK;

            notationDecl.SetValues(fNotationName[chunk][index],
                                   fNotationPublicId[chunk][index],
                                   fNotationSystemId[chunk][index],
                                   fNotationBaseSystemId[chunk][index]);

            return true;
        }

        // getNotationDecl
        /// <summary>getContentSpec</summary>
        /// <param name="contentSpecIndex"></param>
        /// <param name="contentSpec"></param>
        /// <returns>true if find the requested contentSpec node, false otherwise</returns>
        public virtual bool GetContentSpec(int contentSpecIndex, XMLContentSpec contentSpec)
        {
            if (contentSpecIndex < 0 || contentSpecIndex >= fContentSpecCount )
                return false;

            int chunk = contentSpecIndex >> CHUNK_SHIFT;
            int index = contentSpecIndex & CHUNK_MASK;

            contentSpec.type       = fContentSpecType[chunk][index];
            contentSpec.value      = fContentSpecValue[chunk][index];
            contentSpec.otherValue = fContentSpecOtherValue[chunk][index];
            return true;
        }

        /// <summary>
        /// Returns the index to the content spec for the given element
        /// declaration, or <c>-1</c> if the element declaration
        /// index was invalid.
        /// </summary>
        public virtual int GetContentSpecIndex(int elementDeclIndex)
        {
            if (elementDeclIndex < 0 || elementDeclIndex >= fElementDeclCount) {
                return -1;
            }
            int chunk = elementDeclIndex >> CHUNK_SHIFT;
            int index = elementDeclIndex & CHUNK_MASK;
            return fElementDeclContentSpecIndex[chunk][index];
        }

        /// <summary>getContentSpecAsString</summary>
        /// <param name="elementDeclIndex"></param>
        /// <returns>String</returns>
        public virtual string GetContentSpecAsString(int elementDeclIndex)
        {

            if (elementDeclIndex < 0 || elementDeclIndex >= fElementDeclCount) {
                return null;
            }

            int chunk = elementDeclIndex >> CHUNK_SHIFT;
            int index = elementDeclIndex &  CHUNK_MASK;

            int contentSpecIndex = fElementDeclContentSpecIndex[chunk][index];

            // lookup content spec node
            XMLContentSpec contentSpec = new XMLContentSpec();

            if (GetContentSpec(contentSpecIndex, contentSpec)) {

                // build string
                StringBuilder str = new StringBuilder();
                int    parentContentSpecType = contentSpec.type & 0x0f;
                int    nextContentSpec;
                switch (parentContentSpecType) {
                    case XMLContentSpec.CONTENTSPECNODE_LEAF: {
                        str.Append('(');
                        if (contentSpec.value == null && contentSpec.otherValue == null) {
                            str.Append("#PCDATA");
                        }
                        else {
                            str.Append(contentSpec.value);
                        }
                        str.Append(')');
                        break;
                    }
                    case XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE: {
                        GetContentSpec(((int[])contentSpec.value)[0], contentSpec);
                        nextContentSpec = contentSpec.type;

                        if (nextContentSpec == XMLContentSpec.CONTENTSPECNODE_LEAF) {
                            str.Append('(');
                            str.Append(contentSpec.value);
                            str.Append(')');
                        } else if( nextContentSpec == XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE  ||
                            nextContentSpec == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE  ||
                            nextContentSpec == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE ) {
                            str.Append('(' );
                            AppendContentSpec(contentSpec, str,
                                              true, parentContentSpecType );
                            str.Append(')');
                        } else {
                            AppendContentSpec(contentSpec, str,
                                              true, parentContentSpecType );
                        }
                        str.Append('?');
                        break;
                    }
                    case XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE: {
                        GetContentSpec(((int[])contentSpec.value)[0], contentSpec);
                        nextContentSpec = contentSpec.type;

                        if ( nextContentSpec == XMLContentSpec.CONTENTSPECNODE_LEAF) {
                            str.Append('(');
                            if (contentSpec.value == null && contentSpec.otherValue == null) {
                                str.Append("#PCDATA");
                            }
                            else if (contentSpec.otherValue != null) {
                                str.Append("##any:uri=").Append(contentSpec.otherValue);
                            }
                            else if (contentSpec.value == null) {
                                str.Append("##any");
                            }
                            else {
                                AppendContentSpec(contentSpec, str,
                                                  true, parentContentSpecType );
                            }
                            str.Append(')');
                        } else if( nextContentSpec == XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE  ||
                            nextContentSpec == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE  ||
                            nextContentSpec == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE ) {
                            str.Append('(' );
                            AppendContentSpec(contentSpec, str,
                                              true, parentContentSpecType );
                            str.Append(')');
                        } else {
                            AppendContentSpec(contentSpec, str,
                                              true, parentContentSpecType );
                        }
                        str.Append('*');
                        break;
                    }
                    case XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE: {
                        GetContentSpec(((int[])contentSpec.value)[0], contentSpec);
                        nextContentSpec = contentSpec.type;

                        if ( nextContentSpec == XMLContentSpec.CONTENTSPECNODE_LEAF) {
                            str.Append('(');
                            if (contentSpec.value == null && contentSpec.otherValue == null) {
                                str.Append("#PCDATA");
                            }
                            else if (contentSpec.otherValue != null) {
                                str.Append("##any:uri=").Append(contentSpec.otherValue);
                            }
                            else if (contentSpec.value == null) {
                                str.Append("##any");
                            }
                            else {
                                str.Append(contentSpec.value);
                            }
                            str.Append(')');
                        } else if( nextContentSpec == XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE  ||
                            nextContentSpec == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE  ||
                            nextContentSpec == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE ) {
                            str.Append('(' );
                            AppendContentSpec(contentSpec, str,
                                              true, parentContentSpecType );
                            str.Append(')');
                        } else {
                            AppendContentSpec(contentSpec, str,
                                              true, parentContentSpecType);
                        }
                        str.Append('+');
                        break;
                    }
                    case XMLContentSpec.CONTENTSPECNODE_CHOICE:
                    case XMLContentSpec.CONTENTSPECNODE_SEQ: {
                        AppendContentSpec(contentSpec, str,
                                          true, parentContentSpecType );
                        break;
                    }
                    case XMLContentSpec.CONTENTSPECNODE_ANY: {
                        str.Append("##any");
                        if (contentSpec.otherValue != null) {
                            str.Append(":uri=");
                            str.Append(contentSpec.otherValue);
                        }
                        break;
                    }
                    case XMLContentSpec.CONTENTSPECNODE_ANY_OTHER: {
                        str.Append("##other:uri=");
                        str.Append(contentSpec.otherValue);
                        break;
                    }
                    case XMLContentSpec.CONTENTSPECNODE_ANY_LOCAL: {
                        str.Append("##local");
                        break;
                    }
                    default: {
                        str.Append("???");
                    }

                        break; // PORT: Java falls out of the switch
                } // switch type

                // return string
                return str.ToString();
            }

            // not found
            return null;
        }

        // getContentSpecAsString(int):String
        
        // debugging
        public virtual void PrintElements()
        {
            int elementDeclIndex = 0;
            XMLElementDecl elementDecl = new XMLElementDecl();
            while (GetElementDecl(elementDeclIndex++, elementDecl)) {

                Console.Out.WriteLine("element decl: "+elementDecl.name+
                                   ", "+ elementDecl.name.rawname  );

                //                   ", "+ elementDecl.contentModelValidator.toString());
            }
        }

        public virtual void PrintAttributes(int elementDeclIndex)
        {
            int attributeDeclIndex = GetFirstAttributeDeclIndex(elementDeclIndex);
            Console.Out.Write(elementDeclIndex);
            Console.Out.Write(" [");
            while (attributeDeclIndex != -1) {
                Console.Out.Write(' ');
                Console.Out.Write(attributeDeclIndex);
                PrintAttribute(attributeDeclIndex);
                attributeDeclIndex = GetNextAttributeDeclIndex(attributeDeclIndex);
                if (attributeDeclIndex != -1) {
                    Console.Out.Write(",");
                }
            }
            Console.Out.WriteLine(" ]");
        }

        //
        // Protected methods
        //
        /// <summary>Adds the content spec to the given element declaration.</summary>
        protected internal virtual void AddContentSpecToElement(XMLElementDecl elementDecl)
        {
            if ((fDepth == 0 || (fDepth == 1 && elementDecl.type == XMLElementDecl.TYPE_MIXED)) &&
                    fNodeIndexStack != null) {
                if (elementDecl.type == XMLElementDecl.TYPE_MIXED) {
                    int pcdata = AddUniqueLeafNode(null);
                    if (fNodeIndexStack[0] == -1) {
                        fNodeIndexStack[0] = pcdata;
                    }
                    else {
                        fNodeIndexStack[0] = AddContentSpecNode(XMLContentSpec.CONTENTSPECNODE_CHOICE,
                                pcdata, fNodeIndexStack[0]);
                    }
                }
                SetContentSpecIndex(fCurrentElementIndex, fNodeIndexStack[fDepth]);
            }
        }

        /// <summary>getElementContentModelValidator</summary>
        /// <param name="elementDeclIndex"></param>
        /// <returns>its ContentModelValidator if any.</returns>
        protected internal virtual ContentModelValidator GetElementContentModelValidator(int elementDeclIndex)
        {

            int chunk = elementDeclIndex >> CHUNK_SHIFT;
            int index = elementDeclIndex & CHUNK_MASK;

            ContentModelValidator contentModel    =  fElementDeclContentModelValidator[chunk][index];

            // If we have one, just return that. Otherwise, gotta create one
            if (contentModel != null) {
                return contentModel;
            }

            int contentType = fElementDeclType[chunk][index];
            if (contentType == XMLElementDecl.TYPE_SIMPLE) {
                return null;
            }

            // Get the type of content this element has
            int contentSpecIndex = fElementDeclContentSpecIndex[chunk][index];

            /***
            if ( contentSpecIndex == -1 )
                return null;
            /***/

            XMLContentSpec  contentSpec = new XMLContentSpec();
            GetContentSpec( contentSpecIndex, contentSpec );

            // And create the content model according to the spec type
            if ( contentType == XMLElementDecl.TYPE_MIXED ) {
                //
                //  Just create a mixel content model object. This type of
                //  content model is optimized for mixed content validation.
                //
                ChildrenList children = new ChildrenList();
                ContentSpecTree(contentSpecIndex, contentSpec, children);
                contentModel = new MixedContentModel(children.qname,
                                                     children.type,
                                                     0, children.length,
                                                     false);
            } else if (contentType == XMLElementDecl.TYPE_CHILDREN) {
                //  This method will create an optimal model for the complexity
                //  of the element's defined model. If its simple, it will create
                //  a SimpleContentModel object. If its a simple list, it will
                //  create a SimpleListContentModel object. If its complex, it
                //  will create a DFAContentModel object.
                //
                contentModel = CreateChildModel(contentSpecIndex);
            } else {
                throw new Exception("Unknown content type for a element decl "
                                         + "in getElementContentModelValidator() in AbstractDTDGrammar class");
            }

            // Add the new model to the content model for this element
            fElementDeclContentModelValidator[chunk][index] = contentModel;

            return contentModel;
        }

        // getElementContentModelValidator(int):ContentModelValidator
        protected internal virtual int CreateElementDecl()
        {
            int chunk = fElementDeclCount >> CHUNK_SHIFT;
            int index = fElementDeclCount & CHUNK_MASK;
            EnsureElementDeclCapacity(chunk);
            fElementDeclName[chunk][index]                    = new QName();
            fElementDeclType[chunk][index]                    = -1;
            fElementDeclContentModelValidator[chunk][index]   = null;
            fElementDeclFirstAttributeDeclIndex[chunk][index] = -1;
            fElementDeclLastAttributeDeclIndex[chunk][index]  = -1;
            return fElementDeclCount++;
        }

        protected internal virtual void SetElementDecl(int elementDeclIndex, XMLElementDecl elementDecl)
        {
            if (elementDeclIndex < 0 || elementDeclIndex >= fElementDeclCount) {
               return;
            }
            int     chunk       = elementDeclIndex >> CHUNK_SHIFT;
            int     index       = elementDeclIndex &  CHUNK_MASK;

            fElementDeclName[chunk][index].SetValues(elementDecl.name);
            fElementDeclType[chunk][index]                  = elementDecl.type;

            fElementDeclContentModelValidator[chunk][index] = elementDecl.contentModelValidator;

            if (elementDecl.simpleType.list  == true ) {
               fElementDeclType[chunk][index] |= LIST_FLAG;
            }

            fElementIndexMap.Put(elementDecl.name.rawname, elementDeclIndex);
        }

        protected internal virtual void PutElementNameMapping(QName name, int scope, int elementDeclIndex)
        {
        }

        protected internal virtual void SetFirstAttributeDeclIndex(int elementDeclIndex, int newFirstAttrIndex)
        {

            if (elementDeclIndex < 0 || elementDeclIndex >= fElementDeclCount) {
               return;
            }

            int chunk = elementDeclIndex >> CHUNK_SHIFT;
            int index = elementDeclIndex &  CHUNK_MASK;

            fElementDeclFirstAttributeDeclIndex[chunk][index] = newFirstAttrIndex;
        }

        protected internal virtual void SetContentSpecIndex(int elementDeclIndex, int contentSpecIndex)
        {

            if (elementDeclIndex < 0 || elementDeclIndex >= fElementDeclCount) {
               return;
            }

            int chunk = elementDeclIndex >> CHUNK_SHIFT;
            int index = elementDeclIndex &  CHUNK_MASK;

            fElementDeclContentSpecIndex[chunk][index] = contentSpecIndex;
        }

        protected internal virtual int CreateAttributeDecl()
        {
            int chunk = fAttributeDeclCount >> CHUNK_SHIFT;
            int index = fAttributeDeclCount & CHUNK_MASK;

            EnsureAttributeDeclCapacity(chunk);
            fAttributeDeclName[chunk][index]                    = new QName();
            fAttributeDeclType[chunk][index]                    = -1;
            fAttributeDeclDatatypeValidator[chunk][index]       = null;
            fAttributeDeclEnumeration[chunk][index]             = null;
            fAttributeDeclDefaultType[chunk][index]             = XMLSimpleType.DEFAULT_TYPE_IMPLIED;
            fAttributeDeclDefaultValue[chunk][index]            = null;
            fAttributeDeclNonNormalizedDefaultValue[chunk][index]            = null;
            fAttributeDeclNextAttributeDeclIndex[chunk][index]  = -1;
            return fAttributeDeclCount++;
        }

        protected internal virtual void SetAttributeDecl(int elementDeclIndex, int attributeDeclIndex, XMLAttributeDecl attributeDecl)
        {
            int attrChunk = attributeDeclIndex >> CHUNK_SHIFT;
            int attrIndex = attributeDeclIndex &  CHUNK_MASK;
            fAttributeDeclName[attrChunk][attrIndex].SetValues(attributeDecl.name);
            fAttributeDeclType[attrChunk][attrIndex]  =  attributeDecl.simpleType.type;

            if (attributeDecl.simpleType.list) {
               fAttributeDeclType[attrChunk][attrIndex] |= LIST_FLAG;
            }
            fAttributeDeclEnumeration[attrChunk][attrIndex]  =  attributeDecl.simpleType.enumeration;
            fAttributeDeclDefaultType[attrChunk][attrIndex]  =  attributeDecl.simpleType.defaultType;
            fAttributeDeclDatatypeValidator[attrChunk][attrIndex] =  attributeDecl.simpleType.datatypeValidator;

            fAttributeDeclDefaultValue[attrChunk][attrIndex] = attributeDecl.simpleType.defaultValue;
            fAttributeDeclNonNormalizedDefaultValue[attrChunk][attrIndex] = attributeDecl.simpleType.nonNormalizedDefaultValue;

            int elemChunk     = elementDeclIndex >> CHUNK_SHIFT;
            int elemIndex     = elementDeclIndex &  CHUNK_MASK;
            int index         = fElementDeclFirstAttributeDeclIndex[elemChunk][elemIndex];
            while (index != -1) {
               if (index == attributeDeclIndex) {
                  break;
               }
               attrChunk = index >> CHUNK_SHIFT;
               attrIndex = index & CHUNK_MASK;
               index = fAttributeDeclNextAttributeDeclIndex[attrChunk][attrIndex];
            }
            if (index == -1) {
               if (fElementDeclFirstAttributeDeclIndex[elemChunk][elemIndex] == -1) {
                  fElementDeclFirstAttributeDeclIndex[elemChunk][elemIndex] = attributeDeclIndex;
               } else {
                  index = fElementDeclLastAttributeDeclIndex[elemChunk][elemIndex];
                  attrChunk = index >> CHUNK_SHIFT;
                  attrIndex = index & CHUNK_MASK;
                  fAttributeDeclNextAttributeDeclIndex[attrChunk][attrIndex] = attributeDeclIndex;
               }
               fElementDeclLastAttributeDeclIndex[elemChunk][elemIndex] = attributeDeclIndex;
            }
        }

        protected internal virtual int CreateContentSpec()
        {
            int chunk = fContentSpecCount >> CHUNK_SHIFT;
            int index = fContentSpecCount & CHUNK_MASK;

            EnsureContentSpecCapacity(chunk);
            fContentSpecType[chunk][index]       = -1;
            fContentSpecValue[chunk][index]      = null;
            fContentSpecOtherValue[chunk][index] = null;

            return fContentSpecCount++;
        }

        protected internal virtual void SetContentSpec(int contentSpecIndex, XMLContentSpec contentSpec)
        {
            int   chunk = contentSpecIndex >> CHUNK_SHIFT;
            int   index = contentSpecIndex & CHUNK_MASK;

            fContentSpecType[chunk][index]       = contentSpec.type;
            fContentSpecValue[chunk][index]      = contentSpec.value;
            fContentSpecOtherValue[chunk][index] = contentSpec.otherValue;
        }

        protected internal virtual int CreateEntityDecl()
        {
             int chunk = fEntityCount >> CHUNK_SHIFT;
             int index = fEntityCount & CHUNK_MASK;

            EnsureEntityDeclCapacity(chunk);
            fEntityIsPE[chunk][index] = 0;
            fEntityInExternal[chunk][index] = 0;

            return fEntityCount++;
        }

        protected internal virtual void SetEntityDecl(int entityDeclIndex, XMLEntityDecl entityDecl)
        {
            int chunk = entityDeclIndex >> CHUNK_SHIFT;
            int index = entityDeclIndex & CHUNK_MASK;

            fEntityName[chunk][index] = entityDecl.name;
            fEntityValue[chunk][index] = entityDecl.value;
            fEntityPublicId[chunk][index] = entityDecl.publicId;
            fEntitySystemId[chunk][index] = entityDecl.systemId;
            fEntityBaseSystemId[chunk][index] = entityDecl.baseSystemId;
            fEntityNotation[chunk][index] = entityDecl.notation;
            fEntityIsPE[chunk][index] = entityDecl.isPE ? (sbyte)1 : (sbyte)0;
            fEntityInExternal[chunk][index] = entityDecl.inExternal ? (sbyte)1 : (sbyte)0;

            fEntityParamEntityRefs[chunk][index] = entityDecl.paramEntityRefs;

            fEntityIndexMap.Put(entityDecl.name, entityDeclIndex);
        }

        protected internal virtual int CreateNotationDecl()
        {
            int chunk = fNotationCount >> CHUNK_SHIFT;
            EnsureNotationDeclCapacity(chunk);
            return fNotationCount++;
        }

        protected internal virtual void SetNotationDecl(int notationDeclIndex, XMLNotationDecl notationDecl)
        {
            int chunk = notationDeclIndex >> CHUNK_SHIFT;
            int index = notationDeclIndex & CHUNK_MASK;

            fNotationName[chunk][index] = notationDecl.name;
            fNotationPublicId[chunk][index] = notationDecl.publicId;
            fNotationSystemId[chunk][index] = notationDecl.systemId;
            fNotationBaseSystemId[chunk][index] = notationDecl.baseSystemId;

            fNotationIndexMap.Put(notationDecl.name, notationDeclIndex);
        }

        /// <summary>Create an XMLContentSpec for a single non-leaf</summary>
        /// <param name="nodeType">the type of XMLContentSpec to create - from XMLContentSpec.CONTENTSPECNODE_*</param>
        /// <param name="nodeValue">handle to an XMLContentSpec</param>
        /// <returns>handle to the newly create XMLContentSpec</returns>
        protected internal virtual int AddContentSpecNode(short nodeType, string nodeValue)
        {

            // create content spec node
            int contentSpecIndex = CreateContentSpec();

            // set content spec node values
            fContentSpec.SetValues(nodeType, nodeValue, null);
            SetContentSpec(contentSpecIndex, fContentSpec);

            // return index
            return contentSpecIndex;
        }

        // addContentSpecNode(short,String):int
        /// <summary>create an XMLContentSpec for a leaf</summary>
        /// <param name="elementName">the name (Element) for the node</param>
        /// <returns>handle to the newly create XMLContentSpec</returns>
        protected internal virtual int AddUniqueLeafNode(string elementName)
        {

            // create content spec node
            int contentSpecIndex = CreateContentSpec();

            // set content spec node values
            fContentSpec.SetValues( XMLContentSpec.CONTENTSPECNODE_LEAF,
                                    elementName, null);
            SetContentSpec(contentSpecIndex, fContentSpec);

            // return index
            return contentSpecIndex;
        }

        // addUniqueLeafNode(String):int
        /// <summary>Create an XMLContentSpec for a two child leaf</summary>
        /// <param name="nodeType">the type of XMLContentSpec to create - from XMLContentSpec.CONTENTSPECNODE_*</param>
        /// <param name="leftNodeIndex">handle to an XMLContentSpec</param>
        /// <param name="rightNodeIndex">handle to an XMLContentSpec</param>
        /// <returns>handle to the newly create XMLContentSpec</returns>
        protected internal virtual int AddContentSpecNode(short nodeType, int leftNodeIndex, int rightNodeIndex)
        {

            // create content spec node
            int contentSpecIndex = CreateContentSpec();

            // set content spec node values
            int[] leftIntArray  = new int[1];
            int[] rightIntArray = new int[1];

            leftIntArray[0]      = leftNodeIndex;
            rightIntArray[0]    = rightNodeIndex;
            fContentSpec.SetValues(nodeType, leftIntArray, rightIntArray);
            SetContentSpec(contentSpecIndex, fContentSpec);

            // return index
            return contentSpecIndex;
        }

        // addContentSpecNode(short,int,int):int
        /// <summary>Initialize content model stack.</summary>
        protected internal virtual void InitializeContentModelStack()
        {

            if (fOpStack == null) {
                fOpStack = new short[8];
                fNodeIndexStack = new int[8];
                fPrevNodeIndexStack = new int[8];
            } else if (fDepth == fOpStack.Length) {
                short[] newStack = new short[fDepth * 2];
                Array.Copy(fOpStack, 0, newStack, 0, fDepth);
                fOpStack = newStack;
                int[]   newIntStack = new int[fDepth * 2];
                Array.Copy(fNodeIndexStack, 0, newIntStack, 0, fDepth);
                fNodeIndexStack = newIntStack;
                newIntStack = new int[fDepth * 2];
                Array.Copy(fPrevNodeIndexStack, 0, newIntStack, 0, fDepth);
                fPrevNodeIndexStack = newIntStack;
            }
            fOpStack[fDepth] = -1;
            fNodeIndexStack[fDepth] = -1;
            fPrevNodeIndexStack[fDepth] = -1;
        }

        // initializeContentModelStack()
        internal virtual bool IsImmutable
        {
            get
            {
                return fIsImmutable;
            }
        }

        //
        // Private methods
        //
        private void AppendContentSpec(XMLContentSpec contentSpec, StringBuilder str, bool parens, int parentContentSpecType)
        {

            int thisContentSpec = contentSpec.type & 0x0f;
            switch (thisContentSpec) {
                case XMLContentSpec.CONTENTSPECNODE_LEAF: {
                    if (contentSpec.value == null && contentSpec.otherValue == null) {
                        str.Append("#PCDATA");
                    }
                    else if (contentSpec.value == null && contentSpec.otherValue != null) {
                        str.Append("##any:uri=").Append(contentSpec.otherValue);
                    }
                    else if (contentSpec.value == null) {
                        str.Append("##any");
                    }
                    else {
                        str.Append(contentSpec.value);
                    }
                    break;
                }
                case XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE: {
                    if (parentContentSpecType == XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE  ||
                        parentContentSpecType == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE ||
                        parentContentSpecType == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE ) {
                        GetContentSpec(((int[])contentSpec.value)[0], contentSpec);
                        str.Append('(');
                        AppendContentSpec(contentSpec, str, true, thisContentSpec );
                        str.Append(')');
                    }
                    else {
                        GetContentSpec(((int[])contentSpec.value)[0], contentSpec);
                        AppendContentSpec( contentSpec, str, true, thisContentSpec );
                    }
                    str.Append('?');
                    break;
                }
                case XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE: {
                    if (parentContentSpecType == XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE ||
                        parentContentSpecType == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE ||
                        parentContentSpecType == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE ) {
                        GetContentSpec(((int[])contentSpec.value)[0], contentSpec);
                        str.Append('(');
                        AppendContentSpec(contentSpec, str, true, thisContentSpec);
                        str.Append(')' );
                    }
                    else {
                        GetContentSpec(((int[])contentSpec.value)[0], contentSpec);
                        AppendContentSpec(contentSpec, str, true, thisContentSpec);
                    }
                    str.Append('*');
                    break;
                }
                case XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE: {
                    if (parentContentSpecType == XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE   ||
                        parentContentSpecType == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE  ||
                        parentContentSpecType == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE ) {

                        str.Append('(');
                        GetContentSpec(((int[])contentSpec.value)[0], contentSpec);
                        AppendContentSpec(contentSpec, str, true, thisContentSpec);
                        str.Append(')' );
                    }
                    else {
                        GetContentSpec(((int[])contentSpec.value)[0], contentSpec);
                        AppendContentSpec(contentSpec, str, true, thisContentSpec);
                    }
                    str.Append('+');
                    break;
                }
                case XMLContentSpec.CONTENTSPECNODE_CHOICE:
                case XMLContentSpec.CONTENTSPECNODE_SEQ: {
                    if (parens) {
                        str.Append('(');
                    }
                    int type = contentSpec.type;
                    int otherValue = ((int[])contentSpec.otherValue)[0];
                    GetContentSpec(((int[])contentSpec.value)[0], contentSpec);
                    AppendContentSpec(contentSpec, str, contentSpec.type != type, thisContentSpec);
                    if (type == XMLContentSpec.CONTENTSPECNODE_CHOICE) {
                        str.Append('|');
                    }
                    else {
                        str.Append(',');
                    }
                    GetContentSpec(otherValue, contentSpec);
                    AppendContentSpec(contentSpec, str, true, thisContentSpec);
                    if (parens) {
                        str.Append(')');
                    }
                    break;
                }
                case XMLContentSpec.CONTENTSPECNODE_ANY: {
                    str.Append("##any");
                    if (contentSpec.otherValue != null) {
                        str.Append(":uri=");
                        str.Append(contentSpec.otherValue);
                    }
                    break;
                }
                case XMLContentSpec.CONTENTSPECNODE_ANY_OTHER: {
                    str.Append("##other:uri=");
                    str.Append(contentSpec.otherValue);
                    break;
                }
                case XMLContentSpec.CONTENTSPECNODE_ANY_LOCAL: {
                    str.Append("##local");
                    break;
                }
                default: {
                    str.Append("???");
                    break;
                }

            } // switch type
        }

        // appendContentSpec(XMLContentSpec.Provider,StringPool,XMLContentSpec,StringBuffer,boolean)
        
        // debugging
        private void PrintAttribute(int attributeDeclIndex)
        {

            XMLAttributeDecl attributeDecl = new XMLAttributeDecl();
            if (GetAttributeDecl(attributeDeclIndex, attributeDecl)) {
                Console.Out.Write(" { ");
                Console.Out.Write(attributeDecl.name.localpart);
                Console.Out.Write(" }");
            }
        }

        // printAttribute(int)
        
        // content models
        /// <summary>
        /// When the element has a 'CHILDREN' model, this method is called to
        /// create the content model object. It looks for some special case simple
        /// models and creates SimpleContentModel objects for those. For the rest
        /// it creates the standard DFA style model.
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        private ContentModelValidator CreateChildModel(int contentSpecIndex)
        {

            //
            //  Get the content spec node for the element we are working on.
            //  This will tell us what kind of node it is, which tells us what
            //  kind of model we will try to create.
            //
            XMLContentSpec contentSpec = new XMLContentSpec();
            GetContentSpec(contentSpecIndex, contentSpec);

            if ((contentSpec.type & 0x0f ) == XMLContentSpec.CONTENTSPECNODE_ANY ||
                (contentSpec.type & 0x0f ) == XMLContentSpec.CONTENTSPECNODE_ANY_OTHER ||
                (contentSpec.type & 0x0f ) == XMLContentSpec.CONTENTSPECNODE_ANY_LOCAL) {
                // let fall through to build a DFAContentModel
            }

            else if (contentSpec.type == XMLContentSpec.CONTENTSPECNODE_LEAF) {
                //
                //  Check that the left value is not -1, since any content model
                //  with PCDATA should be MIXED, so we should not have gotten here.
                //
                if (contentSpec.value == null && contentSpec.otherValue == null)
                    throw new Exception("ImplementationMessages.VAL_NPCD");

                //
                //  Its a single leaf, so its an 'a' type of content model, i.e.
                //  just one instance of one element. That one is definitely a
                //  simple content model.
                //

                fQName.SetValues(null, (string)contentSpec.value,
                                  (string)contentSpec.value, (string)contentSpec.otherValue);
                return new SimpleContentModel(contentSpec.type, fQName, null);
            } else if ((contentSpec.type == XMLContentSpec.CONTENTSPECNODE_CHOICE)
                        ||  (contentSpec.type == XMLContentSpec.CONTENTSPECNODE_SEQ)) {
                //
                //  Lets see if both of the children are leafs. If so, then it
                //  it has to be a simple content model
                //
                XMLContentSpec contentSpecLeft  = new XMLContentSpec();
                XMLContentSpec contentSpecRight = new XMLContentSpec();

                GetContentSpec( ((int[])contentSpec.value)[0], contentSpecLeft);
                GetContentSpec( ((int[])contentSpec.otherValue)[0], contentSpecRight);

                if ((contentSpecLeft.type == XMLContentSpec.CONTENTSPECNODE_LEAF)
                     &&  (contentSpecRight.type == XMLContentSpec.CONTENTSPECNODE_LEAF)) {
                    //
                    //  Its a simple choice or sequence, so we can do a simple
                    //  content model for it.
                    //
                    fQName.SetValues(null, (string)contentSpecLeft.value,
                                      (string)contentSpecLeft.value, (string)contentSpecLeft.otherValue);
                    fQName2.SetValues(null, (string)contentSpecRight.value,
                                      (string)contentSpecRight.value, (string)contentSpecRight.otherValue);
                    return new SimpleContentModel(contentSpec.type, fQName, fQName2);
                }
            } else if ((contentSpec.type == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE)
                        ||  (contentSpec.type == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE)
                        ||  (contentSpec.type == XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE)) {
                //
                //  Its a repetition, so see if its one child is a leaf. If so
                //  its a repetition of a single element, so we can do a simple
                //  content model for that.
                //
                XMLContentSpec contentSpecLeft = new XMLContentSpec();
                GetContentSpec(((int[])contentSpec.value)[0], contentSpecLeft);

                if (contentSpecLeft.type == XMLContentSpec.CONTENTSPECNODE_LEAF) {
                    //
                    //  It is, so we can create a simple content model here that
                    //  will check for this repetition. We pass -1 for the unused
                    //  right node.
                    //
                    fQName.SetValues(null, (string)contentSpecLeft.value,
                                      (string)contentSpecLeft.value, (string)contentSpecLeft.otherValue);
                    return new SimpleContentModel(contentSpec.type, fQName, null);
                }
            } else {
                throw new Exception("ImplementationMessages.VAL_CST");
            }

            //
            //  Its not a simple content model, so here we have to create a DFA
            //  for this element. So we create a DFAContentModel object. He
            //  encapsulates all of the work to create the DFA.
            //

            fLeafCount = 0;
            //int leafCount = countLeaves(contentSpecIndex);
            fLeafCount = 0;
            CMNode cmn    = BuildSyntaxTree(contentSpecIndex, contentSpec);

            // REVISIT: has to be fLeafCount because we convert x+ to x,x*, one more leaf
            return new DFAContentModel(  cmn, fLeafCount, false);
        }

        // createChildModel(int):ContentModelValidator
        private CMNode BuildSyntaxTree(int startNode, XMLContentSpec contentSpec)
        {

            //
            //  Build the tree iteratively so that deeply nested content models
            //  cannot exhaust the Java stack.
            //
            List<int[]> frameStack = new List<int[]>();
            List<CMNode> nodeStack = new List<CMNode>();
            frameStack.Add(new int[] { startNode, 0, 0, 0, 0 });

            while (!frameStack.JavaIsEmpty()) {
                int last = frameStack.Count - 1;
                int[] frame = frameStack[last];

                if (frame[1] == 0) {
                    //  Read this node and create it if it is a leaf.
                    GetContentSpec(frame[0], contentSpec);
                    if ((contentSpec.type & 0x0f) == XMLContentSpec.CONTENTSPECNODE_ANY) {
                        nodeStack.Add(new CMAny(contentSpec.type, (string)contentSpec.otherValue, fLeafCount++));
                        frameStack.RemoveAt(last);
                    }
                    else if ((contentSpec.type & 0x0f) == XMLContentSpec.CONTENTSPECNODE_ANY_OTHER) {
                        nodeStack.Add(new CMAny(contentSpec.type, (string)contentSpec.otherValue, fLeafCount++));
                        frameStack.RemoveAt(last);
                    }
                    else if ((contentSpec.type & 0x0f) == XMLContentSpec.CONTENTSPECNODE_ANY_LOCAL) {
                        nodeStack.Add(new CMAny(contentSpec.type, null, fLeafCount++));
                        frameStack.RemoveAt(last);
                    }
                    else if (contentSpec.type == XMLContentSpec.CONTENTSPECNODE_LEAF) {
                        //
                        //  Create a new leaf node, and pass it the current leaf count,
                        //  which is its DFA state position. Bump the leaf count after
                        //  storing it. This makes the positions zero based since we
                        //  store first and then increment.
                        //
                        fQName.SetValues(null, (string)contentSpec.value,
                                          (string)contentSpec.value, (string)contentSpec.otherValue);
                        nodeStack.Add(new CMLeaf(fQName, fLeafCount++));
                        frameStack.RemoveAt(last);
                    }
                    else {
                        //
                        //  Save the operation and its children before processing them.
                        //
                        frame[2] = contentSpec.type;
                        frame[3] = ((int[])contentSpec.value)[0];
                        frame[4] = ((int[])contentSpec.otherValue)[0];
                        frame[1] = 1;
                    }
                }
                else if (frame[1] == 1) {
                    //  Process the left child.
                    int type = frame[2];
                    if (type == XMLContentSpec.CONTENTSPECNODE_CHOICE
                        || type == XMLContentSpec.CONTENTSPECNODE_SEQ) {
                        frame[1] = 2;
                    }
                    else if (type == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE
                          || type == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE
                          || type == XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE) {
                        frame[1] = 3;
                    }
                    else {
                        throw new Exception("ImplementationMessages.VAL_CST");
                    }
                    frameStack.Add(new int[] { frame[3], 0, 0, 0, 0 });
                }
                else if (frame[1] == 2) {
                    //  Process the right child.
                    frame[1] = 3;
                    frameStack.Add(new int[] { frame[4], 0, 0, 0, 0 });
                }
                else {
                    //  Both children have been processed, so create this node.
                    int type = frame[2];
                    if (type == XMLContentSpec.CONTENTSPECNODE_CHOICE
                        || type == XMLContentSpec.CONTENTSPECNODE_SEQ) {
                        CMNode rightNode = nodeStack.JavaRemoveAt(nodeStack.Count - 1);
                        CMNode leftNode = nodeStack.JavaRemoveAt(nodeStack.Count - 1);
                        nodeStack.Add(new CMBinOp(type, leftNode, rightNode));
                    }
                    else {
                        CMNode childNode = nodeStack.JavaRemoveAt(nodeStack.Count - 1);
                        nodeStack.Add(new CMUniOp(type, childNode));
                    }
                    frameStack.RemoveAt(last);
                }
            }
            // And return the new node for the root level
            return nodeStack[0];
        }

        /// <summary>
        /// Build a vector of valid QNames from Content Spec
        /// table.
        /// </summary>
        /// <param name="contentSpecIndex">Content Spec index</param>
        /// <param name="vectorQName">Array of QName</param>
        /// <exception cref="Exception"></exception>
        private void ContentSpecTree(int contentSpecIndex, XMLContentSpec contentSpec, ChildrenList children)
        {

            // Handle any and leaf nodes
            GetContentSpec( contentSpecIndex, contentSpec);
            if ( contentSpec.type == XMLContentSpec.CONTENTSPECNODE_LEAF ||
                (contentSpec.type & 0x0f) == XMLContentSpec.CONTENTSPECNODE_ANY ||
                (contentSpec.type & 0x0f) == XMLContentSpec.CONTENTSPECNODE_ANY_LOCAL ||
                (contentSpec.type & 0x0f) == XMLContentSpec.CONTENTSPECNODE_ANY_OTHER) {

                // resize arrays, if needed
                if (children.length == children.qname.Length) {
                    QName[] newQName = new QName[children.length * 2];
                    Array.Copy(children.qname, 0, newQName, 0, children.length);
                    children.qname = newQName;
                    int[] newType = new int[children.length * 2];
                    Array.Copy(children.type, 0, newType, 0, children.length);
                    children.type = newType;
                }

                // save values and return length
                children.qname[children.length] = new QName(null, (string)contentSpec.value,
                                                         (string) contentSpec.value,
                                                         (string) contentSpec.otherValue);
                children.type[children.length] = contentSpec.type;
                children.length++;
                return;
            }

            //
            //  Its not a leaf, so we have to recurse its left and maybe right
            //  nodes. Save both values before we recurse and trash the node.
            //
            int leftNode = contentSpec.value != null
                               ? ((int[])(contentSpec.value))[0] : -1;
            int rightNode = -1 ;
            if (contentSpec.otherValue != null )
                rightNode = ((int[])(contentSpec.otherValue))[0];
            else
                return;

            if (contentSpec.type == XMLContentSpec.CONTENTSPECNODE_CHOICE ||
                contentSpec.type == XMLContentSpec.CONTENTSPECNODE_SEQ) {
                ContentSpecTree(leftNode, contentSpec, children);
                ContentSpecTree(rightNode, contentSpec, children);
                return;
            }

            if (contentSpec.type == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_ONE ||
                contentSpec.type == XMLContentSpec.CONTENTSPECNODE_ZERO_OR_MORE ||
                contentSpec.type == XMLContentSpec.CONTENTSPECNODE_ONE_OR_MORE) {
                ContentSpecTree(leftNode, contentSpec, children);
                return;
            }

            // error
            throw new Exception("Invalid content spec type seen in contentSpecTree() method of AbstractDTDGrammar class : "+contentSpec.type);
        }

        // contentSpecTree(int,XMLContentSpec,ChildrenList)
        
        // ensure capacity
        private void EnsureElementDeclCapacity(int chunk)
        {
            if (chunk >= fElementDeclName.Length) {
                fElementDeclIsExternal = Resize(fElementDeclIsExternal,
                                         fElementDeclIsExternal.Length * 2);

                fElementDeclName = Resize(fElementDeclName, fElementDeclName.Length * 2);
                fElementDeclType = Resize(fElementDeclType, fElementDeclType.Length * 2);
                fElementDeclContentModelValidator = Resize(fElementDeclContentModelValidator, fElementDeclContentModelValidator.Length * 2);
                fElementDeclContentSpecIndex = Resize(fElementDeclContentSpecIndex,fElementDeclContentSpecIndex.Length * 2);
                fElementDeclFirstAttributeDeclIndex = Resize(fElementDeclFirstAttributeDeclIndex, fElementDeclFirstAttributeDeclIndex.Length * 2);
                fElementDeclLastAttributeDeclIndex = Resize(fElementDeclLastAttributeDeclIndex, fElementDeclLastAttributeDeclIndex.Length * 2);
            }
            else if (fElementDeclName[chunk] != null) {
                return;
            }

            fElementDeclIsExternal[chunk] = new int[CHUNK_SIZE];
            fElementDeclName[chunk] = new QName[CHUNK_SIZE];
            fElementDeclType[chunk] = new short[CHUNK_SIZE];
            fElementDeclContentModelValidator[chunk] = new ContentModelValidator[CHUNK_SIZE];
            fElementDeclContentSpecIndex[chunk] = new int[CHUNK_SIZE];
            fElementDeclFirstAttributeDeclIndex[chunk] = new int[CHUNK_SIZE];
            fElementDeclLastAttributeDeclIndex[chunk] = new int[CHUNK_SIZE];
            return;
        }

        private void EnsureAttributeDeclCapacity(int chunk)
        {

            if (chunk >= fAttributeDeclName.Length) {
                fAttributeDeclIsExternal = Resize(fAttributeDeclIsExternal,
                                           fAttributeDeclIsExternal.Length * 2);
                fAttributeDeclName = Resize(fAttributeDeclName, fAttributeDeclName.Length * 2);
                fAttributeDeclType = Resize(fAttributeDeclType, fAttributeDeclType.Length * 2);
                fAttributeDeclEnumeration = Resize(fAttributeDeclEnumeration, fAttributeDeclEnumeration.Length * 2);
                fAttributeDeclDefaultType = Resize(fAttributeDeclDefaultType, fAttributeDeclDefaultType.Length * 2);
                fAttributeDeclDatatypeValidator = Resize(fAttributeDeclDatatypeValidator, fAttributeDeclDatatypeValidator.Length * 2);
                fAttributeDeclDefaultValue = Resize(fAttributeDeclDefaultValue, fAttributeDeclDefaultValue.Length * 2);
                fAttributeDeclNonNormalizedDefaultValue = Resize(fAttributeDeclNonNormalizedDefaultValue, fAttributeDeclNonNormalizedDefaultValue.Length * 2);
                fAttributeDeclNextAttributeDeclIndex = Resize(fAttributeDeclNextAttributeDeclIndex, fAttributeDeclNextAttributeDeclIndex.Length * 2);
            }
            else if (fAttributeDeclName[chunk] != null) {
                return;
            }

            fAttributeDeclIsExternal[chunk] = new int[CHUNK_SIZE];
            fAttributeDeclName[chunk] = new QName[CHUNK_SIZE];
            fAttributeDeclType[chunk] = new short[CHUNK_SIZE];
            fAttributeDeclEnumeration[chunk] = new string[CHUNK_SIZE][];
            fAttributeDeclDefaultType[chunk] = new short[CHUNK_SIZE];
            fAttributeDeclDatatypeValidator[chunk] = new DatatypeValidator[CHUNK_SIZE];
            fAttributeDeclDefaultValue[chunk] = new string[CHUNK_SIZE];
            fAttributeDeclNonNormalizedDefaultValue[chunk] = new string[CHUNK_SIZE];
            fAttributeDeclNextAttributeDeclIndex[chunk] = new int[CHUNK_SIZE];
            return;
        }

        private void EnsureEntityDeclCapacity(int chunk)
        {
            if (chunk >= fEntityName.Length) {
                fEntityName = Resize(fEntityName, fEntityName.Length * 2);
                fEntityValue = Resize(fEntityValue, fEntityValue.Length * 2);
                fEntityPublicId = Resize(fEntityPublicId, fEntityPublicId.Length * 2);
                fEntitySystemId = Resize(fEntitySystemId, fEntitySystemId.Length * 2);
                fEntityBaseSystemId = Resize(fEntityBaseSystemId, fEntityBaseSystemId.Length * 2);
                fEntityNotation = Resize(fEntityNotation, fEntityNotation.Length * 2);
                fEntityIsPE = Resize(fEntityIsPE, fEntityIsPE.Length * 2);
                fEntityInExternal = Resize(fEntityInExternal, fEntityInExternal.Length * 2);
                fEntityParamEntityRefs = Resize(fEntityParamEntityRefs, fEntityParamEntityRefs.Length * 2);
            }
            else if (fEntityName[chunk] != null) {
                return;
            }

            fEntityName[chunk] = new string[CHUNK_SIZE];
            fEntityValue[chunk] = new string[CHUNK_SIZE];
            fEntityPublicId[chunk] = new string[CHUNK_SIZE];
            fEntitySystemId[chunk] = new string[CHUNK_SIZE];
            fEntityBaseSystemId[chunk] = new string[CHUNK_SIZE];
            fEntityNotation[chunk] = new string[CHUNK_SIZE];
            fEntityIsPE[chunk] = new sbyte[CHUNK_SIZE];
            fEntityInExternal[chunk] = new sbyte[CHUNK_SIZE];
            fEntityParamEntityRefs[chunk] = new int[CHUNK_SIZE];
            return;
        }

        private void EnsureNotationDeclCapacity(int chunk)
        {
            if (chunk >= fNotationName.Length) {
                fNotationName = Resize(fNotationName, fNotationName.Length * 2);
                fNotationPublicId = Resize(fNotationPublicId, fNotationPublicId.Length * 2);
                fNotationSystemId = Resize(fNotationSystemId, fNotationSystemId.Length * 2);
                fNotationBaseSystemId = Resize(fNotationBaseSystemId, fNotationBaseSystemId.Length * 2);
            }
            else if (fNotationName[chunk] != null) {
                return;
            }

            fNotationName[chunk] = new string[CHUNK_SIZE];
            fNotationPublicId[chunk] = new string[CHUNK_SIZE];
            fNotationSystemId[chunk] = new string[CHUNK_SIZE];
            fNotationBaseSystemId[chunk] = new string[CHUNK_SIZE];
            return;
        }

        private void EnsureContentSpecCapacity(int chunk)
        {
            if (chunk >= fContentSpecType.Length) {
                fContentSpecType = Resize(fContentSpecType, fContentSpecType.Length * 2);
                fContentSpecValue = Resize(fContentSpecValue, fContentSpecValue.Length * 2);
                fContentSpecOtherValue = Resize(fContentSpecOtherValue, fContentSpecOtherValue.Length * 2);
            }
            else if (fContentSpecType[chunk] != null) {
                return;
            }

            fContentSpecType[chunk] = new short[CHUNK_SIZE];
            fContentSpecValue[chunk] = new object[CHUNK_SIZE];
            fContentSpecOtherValue[chunk] = new object[CHUNK_SIZE];
            return;
        }

        //
        // Private static methods
        //
        
        // resize chunks
        private static sbyte[][] Resize(sbyte[][] array, int newsize)
        {
            sbyte[][] newarray= new sbyte[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private static short[][] Resize(short[][] array, int newsize)
        {
            short[][] newarray= new short[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private static int[][] Resize(int[][] array, int newsize)
        {
            int[][] newarray= new int[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private static DatatypeValidator[][] Resize(DatatypeValidator[][] array, int newsize)
        {
            DatatypeValidator[][] newarray= new DatatypeValidator[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private static ContentModelValidator[][] Resize(ContentModelValidator[][] array, int newsize)
        {
            ContentModelValidator[][] newarray= new ContentModelValidator[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private static object[][] Resize(object[][] array, int newsize)
        {
            object[][] newarray= new object[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private static QName[][] Resize(QName[][] array, int newsize)
        {
            QName[][] newarray= new QName[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private static string[][] Resize(string[][] array, int newsize)
        {
            string[][] newarray= new string[newsize][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        private static string[][][] Resize(string[][][] array, int newsize)
        {
            string[][][] newarray= new string[newsize] [][];
            Array.Copy(array, 0, newarray, 0, array.Length);
            return newarray;
        }

        //
        // Classes
        //
        /// <summary>Children list for <c>contentSpecTree</c> method.</summary>
        private class ChildrenList
        {
            //
            // Data
            //
            /// <summary>Length.</summary>
            public int length = 0;

            // NOTE: The following set of data is mutually exclusive. It is
            //       written this way because Java doesn't have a native
            //       union data structure. -Ac
            /// <summary>Left and right children names.</summary>
            public QName[] qname = new QName[2];

            /// <summary>Left and right children types.</summary>
            // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
            public int[] type;

            //
            // Constructors
            //
            public ChildrenList()
            {
                type = new int[2];
            }
        }

        // class ChildrenList
        
        //
        // Classes
        //
        /// <summary>
        /// A simple Hashtable implementation that takes a tuple (String, String)
        /// as the key and a int as value.
        /// </summary>
        protected internal sealed class QNameHashtable
        {
            /// <summary>Fills an array with a random sequence of prime numbers.</summary>
            private sealed class PrimeNumberSequenceGenerator
            {
                private static int[] PRIMES = {
                3,   5,   7,  11,  13,  17,  19,  23,  29,  31,  37,  41,  43,  47,  53,  59, 
               61,  67,  71,  73,  79,  83,  89,  97, 101, 103, 107, 109, 113, 127, 131, 137, 
              139, 149, 151, 157, 163, 167, 173, 179, 181, 191, 193, 197, 199, 211, 223, 227, 
              229, 233, 239, 241, 251, 257, 263, 269, 271, 277, 281, 283, 293, 307, 311, 313, 
              317, 331, 337, 347, 349, 353, 359, 367, 373, 379, 383, 389, 397, 401, 409, 419, 
              421, 431, 433, 439, 443, 449, 457, 461, 463, 467, 479, 487, 491, 499, 503, 509, 
              521, 523, 541, 547, 557, 563, 569, 571, 577, 587, 593, 599, 601, 607, 613, 617, 
              619, 631, 641, 643, 647, 653, 659, 661, 673, 677, 683, 691, 701, 709, 719, 727};

                internal static void GenerateSequence(int[] arrayToFill)
                {
                    Random r = new Random();
                    for (int i = 0; i < arrayToFill.Length; ++i) {
                        arrayToFill[i] = PRIMES[r.Next(PRIMES.Length)];
                    }
                }
            }

            //
            // Constants
            //
            /// <summary>Initial bucket size (4).</summary>
            private const int INITIAL_BUCKET_SIZE = 4;

            // NOTE: Changed previous hashtable size from 512 to 101 so
            //       that we get a better distribution for hashing. -Ac
            /// <summary>Hashtable size (101).</summary>
            private const int HASHTABLE_SIZE = 101;

            /// <summary>Maximum hash collisions per bucket for a table with load factor == 1.</summary>
            private const int MAX_HASH_COLLISIONS = 40;

            private const int MULTIPLIERS_SIZE = 1 << 5;

            private const int MULTIPLIERS_MASK = MULTIPLIERS_SIZE - 1;

            //
            // Data
            //
            private object[][] fHashTable = new object[HASHTABLE_SIZE][];

            /// <summary>actual table size *</summary>
            private int fTableSize = HASHTABLE_SIZE;

            /// <summary>The total number of entries in the hash table.</summary>
            private int fCount = 0;

            /// <summary>
            /// Array of randomly selected hash function multipliers or <c>null</c>
            /// if the default String.hashCode() function should be used.
            /// </summary>
            private int[] fHashMultipliers;

            //
            // Public methods
            //
            /// <summary>Associates the given value with the specified key tuple.</summary>
            public void Put(string key, int value)
            {

                int hash = (Hash(key) & 0x7FFFFFFF) % fTableSize;
                object[] bucket = fHashTable[hash];

                if (bucket == null) {
                    bucket = new object[1 + 2*INITIAL_BUCKET_SIZE];
                    bucket[0] = new int[]{1};
                    bucket[1] = key;
                    bucket[2] = new int[]{value};
                    fHashTable[hash] = bucket;
                    if (++fCount > fTableSize) {
                        // Rehash the table if the number of entries
                        // would exceed the number of buckets.
                        Rehash();
                    }
                } else {
                    int count = ((int[])bucket[0])[0];
                    int offset = 1 + 2*count;
                    if (offset == bucket.Length) {
                        int newSize = count + INITIAL_BUCKET_SIZE;
                        object[] newBucket = new object[1 + 2*newSize];
                        Array.Copy(bucket, 0, newBucket, 0, offset);
                        bucket = newBucket;
                        fHashTable[hash] = bucket;
                    }
                    bool found = false;
                    int j=1;
                    for (int i=0; i<count; i++){
                        if ((string)bucket[j] == key) {
                            ((int[])bucket[j+1])[0] = value;
                            found = true;
                            break;
                        }
                        j += 2;
                    }
                    if (!found) {
                        bucket[offset++] = key;
                        bucket[offset]= new int[]{value};
                        ((int[])bucket[0])[0] = ++count;
                        if (++fCount > fTableSize) {
                            // Rehash the table if the number of entries
                            // would exceed the number of buckets.
                            Rehash();
                        }
                        else if (count > MAX_HASH_COLLISIONS) {
                            // Select a new hash function and rehash the table if
                            // MAX_HASH_COLLISIONS is exceeded.
                            Rebalance();
                        }
                    }

                }
                //System.out.println("put("+key+" -> "+value+')');
                //System.out.println("get("+key+") -> "+get(key));
            }

            // put(int,String,String,int)
            /// <summary>Returns the value associated with the specified key tuple.</summary>
            public int Get(string key)
            {
                int hash = (Hash(key) & 0x7FFFFFFF) % fTableSize;
                object[] bucket = fHashTable[hash];

                if (bucket == null) {
                    return -1;
                }
                int count = ((int[])bucket[0])[0];

                int j=1;
                for (int i=0; i<count; i++){
                    if ((string)bucket[j] == key) {
                        return ((int[])bucket[j+1])[0];
                    }
                    j += 2;
                }
                return -1;
            }

            // get(int,String,String)
            public int Hash(string symbol)
            {
                if (fHashMultipliers == null) {
                    return symbol.JavaHashCode();
                }
                return Hash0(symbol);
            }

            // hash(String):int
            private int Hash0(string symbol)
            {
                int code = 0;
                int length = symbol.Length;
                int[] multipliers = fHashMultipliers;
                for (int i = 0; i < length; ++i) {
                    code = code * multipliers[i & MULTIPLIERS_MASK] + symbol[i];
                }
                return code;
            }

            // hash0(String):int
            private void Rehash()
            {
                RehashCommon(fHashTable.Length * 2 + 1);
            }

            // rehash()
            private void Rebalance()
            {
                if (fHashMultipliers == null) {
                    fHashMultipliers = new int[MULTIPLIERS_SIZE];
                }
                PrimeNumberSequenceGenerator.GenerateSequence(fHashMultipliers);
                RehashCommon(fHashTable.Length);
            }

            // rebalance()
            private void RehashCommon(int newCapacity)
            {

                int oldCapacity = fHashTable.Length;
                object[][] oldTable = fHashTable;

                object[][] newTable = new object[newCapacity][];

                fHashTable = newTable;
                fTableSize = fHashTable.Length;

                for (int i = 0; i < oldCapacity; ++i) {
                    object[] oldBucket = oldTable[i];
                    if (oldBucket != null) {
                        int oldCount = ((int[]) oldBucket[0])[0];
                        bool oldBucketReused = false;
                        int k = 1;
                        for (int j = 0; j < oldCount; ++j) {
                            string key = (string) oldBucket[k];
                            object value = oldBucket[k+1];

                            int hash = (Hash(key) & 0x7FFFFFFF) % fTableSize;
                            object[] bucket = fHashTable[hash];

                            if (bucket == null) {
                                if (oldBucketReused) {
                                    bucket = new object[1 + 2*INITIAL_BUCKET_SIZE];
                                    bucket[0] = new int[]{1};
                                }
                                else {
                                    bucket = oldBucket;
                                    ((int[])bucket[0])[0] = 1;
                                    oldBucketReused = true;
                                }
                                bucket[1] = key;
                                bucket[2] = value;
                                fHashTable[hash] = bucket;
                            }
                            else {
                                int count = ((int[])bucket[0])[0];
                                int offset = 1 + 2*count;
                                if (offset == bucket.Length) {
                                    int newSize = count + INITIAL_BUCKET_SIZE;
                                    object[] newBucket = new object[1 + 2*newSize];
                                    Array.Copy(bucket, 0, newBucket, 0, offset);
                                    bucket = newBucket;
                                    fHashTable[hash] = bucket;
                                }
                                bucket[offset++] = key;
                                bucket[offset]= value;
                                ((int[])bucket[0])[0] = ++count;
                            }
                            k += 2;
                        }
                    }
                }
            }

            // rehashCommon(int)
        }

        // class QNameHashtable
        
        //
        // EntityState methods
        //
        public virtual bool IsEntityDeclared(string name)
        {
            return (GetEntityDeclIndex(name)!=-1)?true:false;
        }

        public virtual bool IsEntityUnparsed(string name)
        {
            int entityIndex = GetEntityDeclIndex(name);
            if (entityIndex >-1) {
                int chunk = entityIndex >> CHUNK_SHIFT;
                int index = entityIndex & CHUNK_MASK;
                //for unparsed entity notation!=null
                return (fEntityNotation[chunk][index]!=null)?true:false;
            }
            return false;
        }
    }
}
