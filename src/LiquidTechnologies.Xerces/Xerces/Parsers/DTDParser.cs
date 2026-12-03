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
// (org/apache/xerces/parsers/DTDParser.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDContentModelHandlerConstants;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>A base DTD Parser class that can be extended when needing to parse a Document Type Definition</summary>
    public abstract class DTDParser : XMLGrammarParser, XMLDTDHandler, XMLDTDContentModelHandler
    {
        //
        // Data
        //
        /// <summary>fDTDScanner</summary>
        protected internal XMLDTDScanner fDTDScanner;

        //
        // Constructors
        //
        /// <summary>Construct a DTDParser with the specified symbol table</summary>
        /// <param name="symbolTable">the symbol table to use</param>
        public DTDParser(SymbolTable symbolTable) : base(symbolTable)
        {
        }

        //
        // Methods
        //
        /// <summary>getDTDGrammar</summary>
        /// <returns>the grammar created by this parser</returns>
        public virtual DTDGrammar DTDGrammar
        {
            get
            {
                return null;
            }
        }

        // getDTDGrammar
        
        //
        // XMLDTDHandler methods
        //
        /// <summary>
        /// This method notifies of the start of an entity. The DTD has the
        /// pseudo-name of "[dtd]" and parameter entity names start with '%'.
        ///
        /// <strong>Note:</strong> Since the DTD is an entity, the handler
        /// will be notified of the start of the DTD entity by calling the
        /// startEntity method with the entity name "[dtd]" <em>before</em> calling
        /// the startDTD method.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="publicId">
        /// The public identifier of the entity if the entity
        ///                 is external, null otherwise.
        /// </param>
        /// <param name="systemId">
        /// The system identifier of the entity if the entity
        ///                 is external, null otherwise.
        /// </param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal parameter entities).
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartEntity(string name, string publicId, string systemId, string encoding)
        {
        }

        /// <summary>
        /// Notifies of the presence of a TextDecl line in an entity. If present,
        /// this method will be called immediately following the startEntity call.
        ///
        /// <strong>Note:</strong> This method is only called for external
        /// parameter entities referenced in the DTD.
        /// </summary>
        /// <param name="version">The XML version, or null if not specified.</param>
        /// <param name="encoding">The IANA encoding name of the entity.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void TextDecl(string version, string encoding)
        {
        }

        /// <summary>The start of the DTD.</summary>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartDTD(XMLLocator locator, Augmentations augmentations)
        {
        }

        /// <summary>A comment.</summary>
        /// <param name="text">The text in the comment.</param>
        /// <exception cref="XNIException">Thrown by application to signal an error.</exception>
        public virtual void Comment(XMLString text, Augmentations augmentations)
        {
        }

        // comment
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
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ProcessingInstruction(string target, XMLString data, Augmentations augmentations)
        {
        }

        // processingInstruction
        /// <summary>The start of the external subset.</summary>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartExternalSubset(XMLResourceIdentifier identifier, Augmentations augmentations)
        {
        }

        // startExternalSubset
        /// <summary>The end of the external subset.</summary>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndExternalSubset(Augmentations augmentations)
        {
        }

        // endExternalSubset
        /// <summary>An element declaration.</summary>
        /// <param name="name">The name of the element.</param>
        /// <param name="contentModel">The element content model.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ElementDecl(string name, string contentModel, Augmentations augmentations)
        {
        }

        // elementDecl
        /// <summary>The start of an attribute list.</summary>
        /// <param name="elementName">
        /// The name of the element that this attribute
        ///                    list is associated with.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartAttlist(string elementName, Augmentations augmentations)
        {
        }

        // startAttlist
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
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void AttributeDecl(string elementName, string attributeName, string type, string[] enumeration, string defaultType, XMLString defaultValue, XMLString nonNormalizedDefaultValue, Augmentations augmentations)
        {
        }

        // attributeDecl
        /// <summary>The end of an attribute list.</summary>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndAttlist(Augmentations augmentations)
        {
        }

        // endAttlist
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
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void InternalEntityDecl(string name, XMLString text, XMLString nonNormalizedText, Augmentations augmentations)
        {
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
        ///                      pertinent to this entity.
        /// </param>
        /// <param name="augmentations">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ExternalEntityDecl(string name, XMLResourceIdentifier identifier, Augmentations augmentations)
        {
        }

        // externalEntityDecl
        /// <summary>An unparsed entity declaration.</summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="identifier">
        /// An object containing all location information
        ///                      pertinent to this entity.
        /// </param>
        /// <param name="notation">The name of the notation.</param>
        /// <param name="augmentations">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void UnparsedEntityDecl(string name, XMLResourceIdentifier identifier, string notation, Augmentations augmentations)
        {
        }

        // unparsedEntityDecl
        /// <summary>A notation declaration</summary>
        /// <param name="name">The name of the notation.</param>
        /// <param name="identifier">
        /// An object containing all location information
        ///                      pertinent to this notation.
        /// </param>
        /// <param name="augmentations">
        /// Additional information that may include infoset
        ///                      augmentations.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void NotationDecl(string name, XMLResourceIdentifier identifier, Augmentations augmentations)
        {
        }

        // notationDecl
        /// <summary>The start of a conditional section.</summary>
        /// <param name="type">
        /// The type of the conditional section. This value will
        ///             either be CONDITIONAL_INCLUDE or CONDITIONAL_IGNORE.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="XMLDTDHandler.CONDITIONAL_INCLUDE"/>
        /// <seealso cref="XMLDTDHandler.CONDITIONAL_IGNORE"/>
        public virtual void StartConditional(short type, Augmentations augmentations)
        {
        }

        // startConditional
        /// <summary>The end of a conditional section.</summary>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndConditional(Augmentations augmentations)
        {
        }

        // endConditional
        /// <summary>The end of the DTD.</summary>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndDTD(Augmentations augmentations)
        {
        }

        // endDTD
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
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndEntity(string name, Augmentations augmentations)
        {
        }

        //
        // XMLDTDContentModelHandler methods
        //
        /// <summary>
        /// The start of a content model. Depending on the type of the content
        /// model, specific methods may be called between the call to the
        /// startContentModel method and the call to the endContentModel method.
        /// </summary>
        /// <param name="elementName">The name of the element.</param>
        /// <param name="type">The content model type.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Impl.Dtd.XMLElementDecl.TYPE_EMPTY"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Impl.Dtd.XMLElementDecl.TYPE_ANY"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Impl.Dtd.XMLElementDecl.TYPE_MIXED"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Impl.Dtd.XMLElementDecl.TYPE_CHILDREN"/>
        public virtual void StartContentModel(string elementName, short type)
        {
        }

        // startContentModel
        /// <summary>
        /// A referenced element in a mixed content model. If the mixed content
        /// model only allows text content, then this method will not be called
        /// for that model. However, if this method is called for a mixed
        /// content model, then the zero or more occurrence count is implied.
        ///
        /// <strong>Note:</strong> This method is only called after a call to
        /// the startContentModel method where the type is TYPE_MIXED.
        /// </summary>
        /// <param name="elementName">The name of the referenced element.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Impl.Dtd.XMLElementDecl.TYPE_MIXED"/>
        public virtual void MixedElement(string elementName)
        {
        }

        // mixedElement
        /// <summary>
        /// The start of a children group.
        ///
        /// <strong>Note:</strong> This method is only called after a call to
        /// the startContentModel method where the type is TYPE_CHILDREN.
        ///
        /// <strong>Note:</strong> Children groups can be nested and have
        /// associated occurrence counts.
        /// </summary>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Impl.Dtd.XMLElementDecl.TYPE_CHILDREN"/>
        public virtual void ChildrenStartGroup()
        {
        }

        // childrenStartGroup
        /// <summary>A referenced element in a children content model.</summary>
        /// <param name="elementName">The name of the referenced element.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Impl.Dtd.XMLElementDecl.TYPE_CHILDREN"/>
        public virtual void ChildrenElement(string elementName)
        {
        }

        // childrenElement
        /// <summary>
        /// The separator between choices or sequences of a children content
        /// model.
        ///
        /// <strong>Note:</strong> This method is only called after a call to
        /// the startContentModel method where the type is TYPE_CHILDREN.
        /// </summary>
        /// <param name="separator">The type of children separator.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="XMLDTDContentModelHandler.SEPARATOR_CHOICE"/>
        /// <seealso cref="XMLDTDContentModelHandler.SEPARATOR_SEQUENCE"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Impl.Dtd.XMLElementDecl.TYPE_CHILDREN"/>
        public virtual void ChildrenSeparator(short separator)
        {
        }

        // childrenSeparator
        /// <summary>
        /// The occurrence count for a child in a children content model.
        ///
        /// <strong>Note:</strong> This method is only called after a call to
        /// the startContentModel method where the type is TYPE_CHILDREN.
        /// </summary>
        /// <param name="occurrence">
        /// The occurrence count for the last children element
        ///                   or children group.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        /// <seealso cref="XMLDTDContentModelHandler.OCCURS_ZERO_OR_ONE"/>
        /// <seealso cref="XMLDTDContentModelHandler.OCCURS_ZERO_OR_MORE"/>
        /// <seealso cref="XMLDTDContentModelHandler.OCCURS_ONE_OR_MORE"/>
        /// <seealso cref="LiquidTechnologies.Xerces.Impl.Dtd.XMLElementDecl.TYPE_CHILDREN"/>
        public virtual void ChildrenOccurrence(short occurrence)
        {
        }

        // childrenOccurrence
        /// <summary>
        /// The end of a children group.
        ///
        /// <strong>Note:</strong> This method is only called after a call to
        /// the startContentModel method where the type is TYPE_CHILDREN.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Impl.Dtd.XMLElementDecl.TYPE_CHILDREN"/>
        public virtual void ChildrenEndGroup()
        {
        }

        // childrenEndGroup
        /// <summary>The end of a content model.</summary>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndContentModel()
        {
        }

        // endContentModel

        // PORT: XMLDTDContentModelHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void Any(Augmentations augmentations);

        // PORT: XMLDTDContentModelHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void Element(string elementName, Augmentations augmentations);

        // PORT: XMLDTDContentModelHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void Empty(Augmentations augmentations);

        // PORT: XMLDTDContentModelHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void EndContentModel(Augmentations augmentations);

        // PORT: XMLDTDContentModelHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void EndGroup(Augmentations augmentations);

        // PORT: XMLDTDContentModelHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract XMLDTDContentModelSource DTDContentModelSource { get; set; }

        // PORT: XMLDTDContentModelHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void Occurrence(short occurrence, Augmentations augmentations);

        // PORT: XMLDTDContentModelHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void Pcdata(Augmentations augmentations);

        // PORT: XMLDTDContentModelHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void Separator(short separator, Augmentations augmentations);

        // PORT: XMLDTDContentModelHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void StartContentModel(string elementName, Augmentations augmentations);

        // PORT: XMLDTDContentModelHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void StartGroup(Augmentations augmentations);

        // PORT: XMLDTDHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void EndParameterEntity(string name, Augmentations augmentations);

        // PORT: XMLDTDHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract XMLDTDSource DTDSource { get; set; }

        // PORT: XMLDTDHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void IgnoredCharacters(XMLString text, Augmentations augmentations);

        // PORT: XMLDTDHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void StartParameterEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augmentations);

        // PORT: XMLDTDHandler member implemented by subclasses (Java leaves it undeclared).
        public abstract void TextDecl(string version, string encoding, Augmentations augmentations);
    }
}
