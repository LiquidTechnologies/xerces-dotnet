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
// (org/apache/xerces/jaxp/UnparsedEntityHandler.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Jaxp
{
    /// <summary>
    /// This filter records which unparsed entities have been
    /// declared in the DTD and provides this information to a ValidationManager.
    /// Events are forwarded to the registered XMLDTDHandler without modification.
    /// </summary>
    internal sealed class UnparsedEntityHandler : XMLDTDFilter, EntityState
    {
        /// <summary>DTD source and handler. *</summary>
        private XMLDTDSource fDTDSource;

        private XMLDTDHandler fDTDHandler;

        /// <summary>Validation manager.</summary>
        private readonly ValidationManager fValidationManager;

        /// <summary>Map for tracking unparsed entities.</summary>
        private Hashtable fUnparsedEntities = null;

        internal UnparsedEntityHandler(ValidationManager manager)
        {
            fValidationManager = manager;
        }

        /*
        * XMLDTDHandler methods
        */
        public void StartDTD(XMLLocator locator, Augmentations augmentations)
        {
            fValidationManager.SetEntityState(this);
            if (fDTDHandler != null) {
                fDTDHandler.StartDTD(locator, augmentations);
            }
        }

        public void StartParameterEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.StartParameterEntity(name, identifier, encoding, augmentations);
            }
        }

        public void TextDecl(string version, string encoding, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.TextDecl(version, encoding, augmentations);
            }
        }

        public void EndParameterEntity(string name, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.EndParameterEntity(name, augmentations);
            }
        }

        public void StartExternalSubset(XMLResourceIdentifier identifier, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.StartExternalSubset(identifier, augmentations);
            }
        }

        public void EndExternalSubset(Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.EndExternalSubset(augmentations);
            }
        }

        public void Comment(XMLString text, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.Comment(text, augmentations);
            }
        }

        public void ProcessingInstruction(string target, XMLString data, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.ProcessingInstruction(target, data, augmentations);
            }
        }

        public void ElementDecl(string name, string contentModel, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.ElementDecl(name, contentModel, augmentations);
            }
        }

        public void StartAttlist(string elementName, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.StartAttlist(elementName, augmentations);
            }
        }

        public void AttributeDecl(string elementName, string attributeName, string type, string[] enumeration, string defaultType, XMLString defaultValue, XMLString nonNormalizedDefaultValue, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.AttributeDecl(elementName, attributeName,
                        type, enumeration, defaultType,
                        defaultValue, nonNormalizedDefaultValue,
                        augmentations);
            }
        }

        public void EndAttlist(Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.EndAttlist(augmentations);
            }
        }

        public void InternalEntityDecl(string name, XMLString text, XMLString nonNormalizedText, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.InternalEntityDecl(name, text,
                        nonNormalizedText, augmentations);
            }
        }

        public void ExternalEntityDecl(string name, XMLResourceIdentifier identifier, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.ExternalEntityDecl(name, identifier, augmentations);
            }
        }

        public void UnparsedEntityDecl(string name, XMLResourceIdentifier identifier, string notation, Augmentations augmentations)
        {
            if (fUnparsedEntities == null) {
                fUnparsedEntities = new Hashtable();
            }
            fUnparsedEntities[name] = name;
            if (fDTDHandler != null) {
                fDTDHandler.UnparsedEntityDecl(name, identifier, notation, augmentations);
            }
        }

        public void NotationDecl(string name, XMLResourceIdentifier identifier, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.NotationDecl(name, identifier, augmentations);
            }
        }

        public void StartConditional(short type, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.StartConditional(type, augmentations);
            }
        }

        public void IgnoredCharacters(XMLString text, Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.IgnoredCharacters(text, augmentations);
            }
        }

        public void EndConditional(Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.EndConditional(augmentations);
            }
        }

        public void EndDTD(Augmentations augmentations)
        {
            if (fDTDHandler != null) {
                fDTDHandler.EndDTD(augmentations);
            }
        }

        public XMLDTDSource DTDSource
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

        public XMLDTDHandler DTDHandler
        {
            get
            {
                return fDTDHandler;
            }
            set
            {
                fDTDHandler = value;
            }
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
            if (fUnparsedEntities != null) {
                return fUnparsedEntities.ContainsKey(name);
            }
            return false;
        }

        /*
        * Other methods
        */
        public void Reset()
        {
            if (fUnparsedEntities != null && !fUnparsedEntities.JavaIsEmpty()) {
                // should only clear this if the last document contained unparsed entities
                fUnparsedEntities.Clear();
            }
        }
    }
}
