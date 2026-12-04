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
// (org/apache/xerces/xpointer/ShortHandPointer.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Xpointer.XPointerPartConstants;

namespace LiquidTechnologies.Xerces.Xpointer
{
    /// <summary>
    ///
    /// Implements the XPointerPart interface and handles processing of
    /// ShortHand Pointers.  It identifies at most one element in the
    /// resource's information set; specifically, the first one (if any)
    /// in document order that has a matching NCName as an identifier.
    ///
    /// </summary>
    internal sealed class ShortHandPointer : XPointerPart
    {
        // The name of the ShortHand pointer
        private string fShortHandPointer;

        // The name of the ShortHand pointer
        private bool fIsFragmentResolved = false;

        // SymbolTable
        private SymbolTable fSymbolTable;

        //
        // Constructors
        //
        public ShortHandPointer()
        {
        }

        public ShortHandPointer(SymbolTable symbolTable)
        {
            fSymbolTable = symbolTable;
        }

        /// <summary>The XPointerProcessor takes care of this.  Simply set the ShortHand Pointer here.</summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.ParseXPointer"/>
        public void ParseXPointer(string part)
        {
            fShortHandPointer = part;
            // reset fIsFragmentResolved
            fIsFragmentResolved = false;
        }

        /// <summary>
        /// Resolves the XPointer ShortHand pointer based on the rules defined in
        /// Section 3.2 of the XPointer Framework Recommendation.
        /// Note that in the current implementation only supports DTD determined ID's.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.ResolveXPointer"/>
        internal int fMatchingChildCount = 0;

        public bool ResolveXPointer(QName element, XMLAttributes attributes, Augmentations augs, int @event)
        {

            // reset fIsFragmentResolved
            if (fMatchingChildCount == 0) {
                fIsFragmentResolved = false;
            }

            // On startElement or emptyElement, if no matching elements or parent
            // elements were found, check for a matching idenfitier.
            if (@event == XPointerPartConstants.EVENT_ELEMENT_START) {
                if (fMatchingChildCount == 0) {
                    fIsFragmentResolved = HasMatchingIdentifier(element, attributes, augs,
                        @event);
                }
                if (fIsFragmentResolved) {
                   fMatchingChildCount++;
                }
            } else if (@event == XPointerPartConstants.EVENT_ELEMENT_EMPTY) {
                if (fMatchingChildCount == 0) {
                    fIsFragmentResolved = HasMatchingIdentifier(element, attributes, augs,
                        @event);
                }
            }
            else {
                // On endElement, decrease the matching child count if the child or
                // its parent was resolved.
                if (fIsFragmentResolved) {
                    fMatchingChildCount--;
                }
            }

            return fIsFragmentResolved ;
        }

        /// <param name="element"></param>
        /// <param name="attributes"></param>
        /// <param name="augs"></param>
        /// <param name="event"></param>
        /// <returns></returns>
        /// <exception cref="XNIException"></exception>
        private bool HasMatchingIdentifier(QName element, XMLAttributes attributes, Augmentations augs, int @event)
        {
            string normalizedValue = null;

            // The identifiers of an element are determined by the
            // ShortHand Pointer as follows:

            if (attributes != null) {
                for (int i = 0; i < attributes.Length; i++) {

                    // 1. If an element information item has an attribute information item
                    // among its [attributes] that is a schema-determined ID, then it is
                    // identified by the value of that attribute information item's
                    // [schema normalized value] property;
                    normalizedValue = GetSchemaDeterminedID(attributes, i);
                    if (normalizedValue != null) {
                        break;
                    }

                    // 2. If an element information item has an element information item among
                    // its [children] that is a schema-determined ID, then it is identified by
                    // the value of that element information item's [schema normalized value] property;
                    // ???
                    normalizedValue = GetChildrenSchemaDeterminedID(attributes, i);
                    if (normalizedValue != null) {
                        break;
                    }

                    // 3. If an element information item has an attribute information item among
                    // its [attributes] that is a DTD-determined ID, then it is identified by the
                    // value of that attribute information item's [normalized value] property.
                    // An attribute information item is a DTD-determined ID if and only if it has
                    // a [type definition] property whose value is equal to ID.
                    normalizedValue = GetDTDDeterminedID(attributes, i);
                    if (normalizedValue != null) {
                        break;
                    }
                    // 4. No externally determined ID's
                }
            }

            if (normalizedValue != null
                    && normalizedValue.Equals(fShortHandPointer, StringComparison.Ordinal)) {
                return true;
            }

            return false;
        }

        /// <summary>Rerturns the DTD determine-ID</summary>
        /// <param name="attributes"></param>
        /// <param name="index"></param>
        /// <returns>String</returns>
        /// <exception cref="XNIException"></exception>
        public string GetDTDDeterminedID(XMLAttributes attributes, int index)
        {

            if (attributes.GetType(index).Equals("ID", StringComparison.Ordinal)) {
                return attributes.GetValue(index);
            }
            return null;
        }

        /// <summary>Returns the schema-determined-ID.</summary>
        /// <param name="attributes"></param>
        /// <param name="index"></param>
        /// <returns>A String containing the schema-determined ID.</returns>
        /// <exception cref="XNIException"></exception>
        public string GetSchemaDeterminedID(XMLAttributes attributes, int index)
        {
            Augmentations augs = attributes.GetAugmentations(index);
            AttributePSVI attrPSVI = (AttributePSVI) augs
            .GetItem(Constants.ATTRIBUTE_PSVI);

            if (attrPSVI != null) {
                // An element or attribute information item is a schema-determined
                // ID if and only if one of the following is true:]

                // 1. It has a [member type definition] or [type definition] property
                // whose value in turn has [name] equal to ID and [target namespace]
                // equal to http://www.w3.org/2001/XMLSchema;

                // 2. It has a [base type definition] whose value has that [name] and [target namespace];

                // 3. It has a [base type definition] whose value has a [base type definition]
                // whose value has that [name] and [target namespace], and so on following
                // the [base type definition] property recursively;

                XSTypeDefinition typeDef = attrPSVI.MemberTypeDefinition;
                if (typeDef != null) {
                    typeDef = attrPSVI.TypeDefinition;
                }

                //
                if (typeDef != null && ((XSSimpleType) typeDef).IsIDType) {
                    return attrPSVI.SchemaNormalizedValue;
                }

                // 4 & 5 NA
            }

            return null;
        }

        /// <summary>Not quite sure how this can be correctly implemented.</summary>
        /// <param name="attributes"></param>
        /// <param name="index"></param>
        /// <returns>String - We return null since we currenly do not supprt this.</returns>
        /// <exception cref="XNIException"></exception>
        public string GetChildrenSchemaDeterminedID(XMLAttributes attributes, int index)
        {
            return null;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.IsFragmentResolved"/>
        public bool IsFragmentResolved
        {
            get
            {
                return fIsFragmentResolved;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.IsChildFragmentResolved"/>
        public bool IsChildFragmentResolved
        {
            get
            {
                return fIsFragmentResolved && (fMatchingChildCount > 0);
            }
        }

        /// <summary>Returns the name of the ShortHand pointer</summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.SchemeName"/>
        public string SchemeName
        {
            get
            {
                return fShortHandPointer;
            }
            // <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.SetSchemeName"/>
            set
            {
                fShortHandPointer = value;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.SchemeData"/>
        public string SchemeData
        {
            get
            {
                return null;
            }
            // <seealso cref="LiquidTechnologies.Xerces.Xpointer.XPointerPart.SetSchemeData"/>
            set
            {
                // NA
            }
        }
    }
}
