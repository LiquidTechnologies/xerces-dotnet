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
// (org/apache/xerces/xni/XMLDTDHandler.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Xni
{
    /// <summary>
    /// The DTD handler interface defines callback methods to report
    /// information items in the DTD of an XML document. Parser components
    /// interested in DTD information implement this interface and are
    /// registered as the DTD handler on the DTD source.
    /// </summary>
    /// <seealso cref="XMLDTDContentModelHandler"/>
    public interface XMLDTDHandler
    {
        //
        // XMLDTDHandler methods
        //
        /// <summary>The start of the DTD.</summary>
        /// <param name="locator">
        /// the document locator, or null if the document
        ///                 location cannot be reported during the parsing of
        ///                 the document DTD. However, it is <em>strongly</em>
        ///                 recommended that a locator be supplied that can
        ///                 at least report the base URI of the DTD.
        /// </param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void StartDTD(XMLLocator locator, Augmentations augmentations);

        /// <summary>
        /// This method notifies of the start of a parameter entity. The parameter
        /// entity name start with a '%' character.
        /// </summary>
        /// <param name="name">the name of the parameter entity</param>
        /// <param name="identifier">the resource identifier</param>
        /// <param name="encoding">
        /// the auto-detected IANA encoding name of the entity stream. This
        ///                 value will be null in those situations where the entity encoding
        ///                 is not auto-detected (e.g. internal parameter entities).
        /// </param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void StartParameterEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augmentations);

        /// <summary>
        /// Notifies of the presence of a TextDecl line in an entity. If present,
        /// this method will be called immediately following the startEntity call.
        ///
        /// <strong>Note:</strong> This method is only called for external
        /// parameter entities referenced in the DTD.
        /// </summary>
        /// <param name="version">the XML version, or null if not specified</param>
        /// <param name="encoding">the IANA encoding name of the entity</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void TextDecl(string version, string encoding, Augmentations augmentations);

        /// <summary>
        /// This method notifies the end of a parameter entity. Parameter entity
        /// names begin with a '%' character.
        /// </summary>
        /// <param name="name">the name of the parameter entity</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void EndParameterEntity(string name, Augmentations augmentations);

        /// <summary>The start of the DTD external subset.</summary>
        /// <param name="identifier">the resource identifier</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void StartExternalSubset(XMLResourceIdentifier identifier, Augmentations augmentations);

        /// <summary>The end of the DTD external subset.</summary>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void EndExternalSubset(Augmentations augmentations);

        /// <summary>A comment.</summary>
        /// <param name="text">the text in the comment</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by application to signal an error</exception>
        void Comment(XMLString text, Augmentations augmentations);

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
        /// <param name="target">the target</param>
        /// <param name="data">the data or null if none specified</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void ProcessingInstruction(string target, XMLString data, Augmentations augmentations);

        /// <summary>An element declaration.</summary>
        /// <param name="name">the name of the element</param>
        /// <param name="contentModel">the element content model</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void ElementDecl(string name, string contentModel, Augmentations augmentations);

        /// <summary>The start of an attribute list.</summary>
        /// <param name="elementName">the name of the element that this attribute list is associated with</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void StartAttlist(string elementName, Augmentations augmentations);

        /// <summary>An attribute declaration.</summary>
        /// <param name="elementName">the name of the element that this attribute is associated with</param>
        /// <param name="attributeName">the name of the attribute</param>
        /// <param name="type">
        /// the attribute type. This value will be one of the following:
        ///             "CDATA", "ENTITY", "ENTITIES", "ENUMERATION", "ID", "IDREF", "IDREFS",
        ///             "NMTOKEN", "NMTOKENS", or "NOTATION"
        /// </param>
        /// <param name="enumeration">
        /// if the type has the value "ENUMERATION" or "NOTATION", this array
        ///                    holds the allowed attribute values; otherwise, this array is null
        /// </param>
        /// <param name="defaultType">
        /// the attribute default type. This value will be one of the following:
        ///                    "#FIXED", "#IMPLIED", "#REQUIRED", or null
        /// </param>
        /// <param name="defaultValue">the attribute default value, or null if no default value is specified</param>
        /// <param name="nonNormalizedDefaultValue">
        /// the attribute default value with no normalization
        ///                                  performed, or null if no default value is specified
        /// </param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void AttributeDecl(string elementName, string attributeName, string type, string[] enumeration, string defaultType, XMLString defaultValue, XMLString nonNormalizedDefaultValue, Augmentations augmentations);

        /// <summary>The end of an attribute list.</summary>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void EndAttlist(Augmentations augmentations);

        /// <summary>An internal entity declaration.</summary>
        /// <param name="name">
        /// the name of the entity. Parameter entity names start with '%', whereas
        ///             the name of a general entity is just the entity name
        /// </param>
        /// <param name="text">the value of the entity</param>
        /// <param name="nonNormalizedText">
        /// the non-normalized value of the entity. This
        ///             value contains the same sequence of characters that was in
        ///             the internal entity declaration, without any entity
        ///             references expanded.
        /// </param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void InternalEntityDecl(string name, XMLString text, XMLString nonNormalizedText, Augmentations augmentations);

        /// <summary>An external entity declaration.</summary>
        /// <param name="name">
        /// the name of the entity. Parameter entity names start with '%', whereas
        ///             the name of a general entity is just the entity name
        /// </param>
        /// <param name="identifier">
        /// an object containing all location information pertinent to this
        ///                   external entity
        /// </param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void ExternalEntityDecl(string name, XMLResourceIdentifier identifier, Augmentations augmentations);

        /// <summary>An unparsed entity declaration.</summary>
        /// <param name="name">the name of the entity</param>
        /// <param name="identifier">
        /// an object containing all location information pertinent to this
        ///                   unparsed entity declaration
        /// </param>
        /// <param name="notation">the name of the notation</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void UnparsedEntityDecl(string name, XMLResourceIdentifier identifier, string notation, Augmentations augmentations);

        /// <summary>A notation declaration</summary>
        /// <param name="name">the name of the notation</param>
        /// <param name="identifier">an object containing all location information pertinent to this notation</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void NotationDecl(string name, XMLResourceIdentifier identifier, Augmentations augmentations);

        /// <summary>The start of a conditional section.</summary>
        /// <param name="type">
        /// the type of the conditional section. This value will either be
        ///             CONDITIONAL_INCLUDE or CONDITIONAL_IGNORE
        /// </param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        /// <seealso cref="XMLDTDHandler.CONDITIONAL_INCLUDE"/>
        /// <seealso cref="XMLDTDHandler.CONDITIONAL_IGNORE"/>
        void StartConditional(short type, Augmentations augmentations);

        /// <summary>Characters within an IGNORE conditional section.</summary>
        /// <param name="text">the ignored text</param>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void IgnoredCharacters(XMLString text, Augmentations augmentations);

        /// <summary>The end of a conditional section.</summary>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void EndConditional(Augmentations augmentations);

        /// <summary>The end of the DTD.</summary>
        /// <param name="augmentations">additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">thrown by handler to signal an error</exception>
        void EndDTD(Augmentations augmentations);

        /// <summary>Returns the source from which this handler derives its events.</summary>
        /// <returns>the source from which this handler derives its events</returns>
        XMLDTDSource DTDSource { get; set; }
    }

    /// <summary>Constants of <see cref="XMLDTDHandler"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XMLDTDHandlerConstants
    {
        //
        // Constants
        //
        /// <summary>Conditional section: INCLUDE.</summary>
        /// <seealso cref="XMLDTDHandler.CONDITIONAL_IGNORE"/>
        public const short CONDITIONAL_INCLUDE = 0;

        /// <summary>Conditional section: IGNORE.</summary>
        /// <seealso cref="XMLDTDHandler.CONDITIONAL_INCLUDE"/>
        public const short CONDITIONAL_IGNORE = 1;
    }
}
