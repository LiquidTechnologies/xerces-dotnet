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
// (org/apache/xerces/impl/xs/XSModelImpl.java, commit d1046958).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// Implements XSModel:  a read-only interface that represents an XML Schema,
    /// which could be components from different namespaces.
    /// </summary>
    public sealed class XSModelImpl : AbstractList, XSModel, XSNamespaceItemList
    {
        // the max index / the max value of XSObject type
        private const short MAX_COMP_IDX = XSTypeDefinitionConstants.SIMPLE_TYPE;

        private static readonly bool[] GLOBAL_COMP = {false,    // null
                                                  true,     // attribute
                                                  true,     // element
                                                  true,     // type
                                                  false,    // attribute use
                                                  true,     // attribute group
                                                  true,     // group
                                                  false,    // model group
                                                  false,    // particle
                                                  false,    // wildcard
                                                  true,    // idc
                                                  true,     // notation
                                                  false,    // annotation
                                                  false,    // facet
                                                  false,    // multi value facet
                                                  true,     // complex type
                                                  true      // simple type
                                                 };

        // number of grammars/namespaces stored here
        private readonly int fGrammarCount;

        // all target namespaces
        private readonly string[] fNamespaces;

        // all schema grammar objects (for each namespace)
        private readonly SchemaGrammar[] fGrammarList;

        // a map from namespace to schema grammar
        private readonly SymbolHash fGrammarMap;

        // a map from element declaration to its substitution group
        private readonly SymbolHash fSubGroupMap;

        // store a certain kind of components from all namespaces
        private readonly XSNamedMap[] fGlobalComponents;

        // store a certain kind of components from one namespace
        private readonly XSNamedMap[][] fNSComponents;

        // a string list of all the target namespaces.
        private readonly StringList fNamespacesList;

        // store all annotations
        private XSObjectList fAnnotations = null;

        // whether there is any IDC in this XSModel
        private readonly bool fHasIDC;

        /// <summary>
        /// Construct an XSModelImpl, by storing some grammars and grammars imported
        /// by them to this object.
        /// </summary>
        /// <param name="grammars">the array of schema grammars</param>
        public XSModelImpl(SchemaGrammar[] grammars) : this(grammars, Constants.SCHEMA_VERSION_1_0)
        {
        }

        public XSModelImpl(SchemaGrammar[] grammars, short s4sVersion)
        {
            // copy namespaces/grammars from the array to our arrays
            int len = grammars.Length;
            int initialSize = Math.Max(len+1, 5);
            string[] namespaces = new string[initialSize];
            SchemaGrammar[] grammarList = new SchemaGrammar[initialSize];
            bool hasS4S = false;
            for (int i1 = 0; i1 < len; i1++) {
                SchemaGrammar sg = grammars[i1];
                string tns = sg.TargetNamespace;
                namespaces[i1] = tns;
                grammarList[i1] = sg;
                if (tns == SchemaSymbols.URI_SCHEMAFORSCHEMA) {
                    hasS4S = true;
                }
            }
            // If a schema for the schema namespace isn't included, include it here.
            if (!hasS4S) {
                namespaces[len] = SchemaSymbols.URI_SCHEMAFORSCHEMA;
                grammarList[len++] = SchemaGrammar.GetS4SGrammar(s4sVersion);
            }

            SchemaGrammar sg1, sg2;
            ArrayList gs;
            int i, j, k;
            // and recursively get all imported grammars, add them to our arrays
            for (i = 0; i < len; i++) {
                // get the grammar
                sg1 = grammarList[i];
                gs = sg1.ImportedGrammars;
                // for each imported grammar
                for (j = gs == null ? -1 : gs.Count - 1; j >= 0; j--) {
                    sg2 = (SchemaGrammar)gs[j];
                    // check whether this grammar is already in the list
                    for (k = 0; k < len; k++) {
                        if (sg2 == grammarList[k]) {
                            break;
                        }
                    }
                    // if it's not, add it to the list
                    if (k == len) {
                        // ensure the capacity of the arrays
                        if (len == grammarList.Length) {
                            string[] newSA = new string[len*2];
                            Array.Copy(namespaces, 0, newSA, 0, len);
                            namespaces = newSA;
                            SchemaGrammar[] newGA = new SchemaGrammar[len*2];
                            Array.Copy(grammarList, 0, newGA, 0, len);
                            grammarList = newGA;
                        }
                        namespaces[len] = sg2.TargetNamespace;
                        grammarList[len] = sg2;
                        len++;
                    }
                }
            }

            fNamespaces = namespaces;
            fGrammarList = grammarList;

            bool hasIDC = false;
            // establish the mapping from namespace to grammars
            fGrammarMap = new SymbolHash(len*2);
            for (i = 0; i < len; i++) {
                fGrammarMap.Put(Null2EmptyString(fNamespaces[i]), fGrammarList[i]);
                // update the idc field
                if (fGrammarList[i].HasIDConstraints()) {
                    hasIDC = true;
                }
            }

            fHasIDC = hasIDC;
            fGrammarCount = len;
            fGlobalComponents = new XSNamedMap[MAX_COMP_IDX+1];
            fNSComponents = JavaArrays.NewArray<XSNamedMap>(len, MAX_COMP_IDX+1);
            fNamespacesList = new StringListImpl(fNamespaces, fGrammarCount);

            // build substitution groups
            fSubGroupMap = BuildSubGroups(s4sVersion);
        }

        private SymbolHash BuildSubGroups_Org(short s4sVersion)
        {
            SubstitutionGroupHandler sgHandler = new SubstitutionGroupHandler(null);
            for (int i = 0 ; i < fGrammarCount; i++) {
                sgHandler.AddSubstitutionGroup(fGrammarList[i].SubstitutionGroups);
            }

            XSNamedMap elements = GetComponents(XSConstants.ELEMENT_DECLARATION);
            int len = elements.Length;
            SymbolHash subGroupMap = new SymbolHash(len*2);
            XSElementDecl head;
            XSElementDeclaration[] subGroup;
            for (int i = 0; i < len; i++) {
                head = (XSElementDecl)elements.Item(i);
                subGroup = sgHandler.GetSubstitutionGroup(head, s4sVersion);
                subGroupMap.Put(head, subGroup.Length > 0 ?
                        new XSObjectListImpl(subGroup, subGroup.Length) : XSObjectListImpl.EMPTY_LIST);
            }
            return subGroupMap;
        }

        private SymbolHash BuildSubGroups(short s4sVersion)
        {
            SubstitutionGroupHandler sgHandler = new SubstitutionGroupHandler(null);
            for (int i = 0 ; i < fGrammarCount; i++) {
                sgHandler.AddSubstitutionGroup(fGrammarList[i].SubstitutionGroups);
            }

            XSObjectListImpl elements = GetGlobalElements();
            int len = elements.Length;
            SymbolHash subGroupMap = new SymbolHash(len*2);
            XSElementDecl head;
            XSElementDeclaration[] subGroup;
            for (int i = 0; i < len; i++) {
                head = (XSElementDecl)elements.Item(i);
                subGroup = sgHandler.GetSubstitutionGroup(head, s4sVersion);
                subGroupMap.Put(head, subGroup.Length > 0 ?
                        new XSObjectListImpl(subGroup, subGroup.Length) : XSObjectListImpl.EMPTY_LIST);
            }
            return subGroupMap;
        }

        private XSObjectListImpl GetGlobalElements()
        {
            SymbolHash[] tables = new SymbolHash[fGrammarCount];
            int length = 0;

            for (int i = 0; i < fGrammarCount; i++) {
                tables[i] = fGrammarList[i].fAllGlobalElemDecls;
                length += tables[i].Length;
            }

            if (length == 0) {
                return XSObjectListImpl.EMPTY_LIST;
            }

            XSObject[] components = new XSObject[length];

            int start = 0;
            for (int i = 0; i < fGrammarCount; i++) {
                tables[i].GetValues(components, start);
                start += tables[i].Length;
            }

            return new XSObjectListImpl(components, length);
        }

        /// <summary>
        /// Convenience method. Returns a list of all namespaces that belong to
        /// this schema.
        /// </summary>
        /// <returns>
        /// A list of all namespaces that belong to this schema or
        ///   <c>null</c> if all components don't have a targetNamespace.
        /// </returns>
        public StringList Namespaces
        {
            get
            {
                return fNamespacesList;
            }
        }

        /// <summary>
        /// A set of namespace schema information information items (of type
        /// <c>XSNamespaceItem</c>), one for each namespace name which
        /// appears as the target namespace of any schema component in the schema
        /// used for that assessment, and one for absent if any schema component
        /// in the schema had no target namespace. For more information see
        /// schema information.
        /// </summary>
        public XSNamespaceItemList NamespaceItems
        {
            get
            {
                return this;
            }
        }

        /// <summary>
        /// Returns a list of top-level components, i.e. element declarations,
        /// attribute declarations, etc.
        /// </summary>
        /// <param name="objectType">
        /// The type of the declaration, i.e.
        ///   <c>ELEMENT_DECLARATION</c>. Note that
        ///   <c>XSTypeDefinition.SIMPLE_TYPE</c> and
        ///   <c>XSTypeDefinition.COMPLEX_TYPE</c> can also be used as the
        ///   <c>objectType</c> to retrieve only complex types or simple
        ///   types, instead of all types.
        /// </param>
        /// <returns>
        /// A list of top-level definitions of the specified type in
        ///   <c>objectType</c> or an empty <c>XSNamedMap</c> if no
        ///   such definitions exist.
        /// </returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public XSNamedMap GetComponents(short objectType)
        {
            if (objectType <= 0 || objectType > MAX_COMP_IDX ||
                !GLOBAL_COMP[objectType]) {
                return XSNamedMapImpl.EMPTY_MAP;
            }

            SymbolHash[] tables = new SymbolHash[fGrammarCount];
            // get all hashtables from all namespaces for this type of components
            if (fGlobalComponents[objectType] == null) {
                for (int i = 0; i < fGrammarCount; i++) {
                    switch (objectType) {
                    case XSConstants.TYPE_DEFINITION:
                    case XSTypeDefinitionConstants.COMPLEX_TYPE:
                    case XSTypeDefinitionConstants.SIMPLE_TYPE:
                        tables[i] = fGrammarList[i].fGlobalTypeDecls;
                        break;
                    case XSConstants.ATTRIBUTE_DECLARATION:
                        tables[i] = fGrammarList[i].fGlobalAttrDecls;
                        break;
                    case XSConstants.ELEMENT_DECLARATION:
                        tables[i] = fGrammarList[i].fGlobalElemDecls;
                        break;
                    case XSConstants.ATTRIBUTE_GROUP:
                        tables[i] = fGrammarList[i].fGlobalAttrGrpDecls;
                        break;
                    case XSConstants.MODEL_GROUP_DEFINITION:
                        tables[i] = fGrammarList[i].fGlobalGroupDecls;
                        break;
                    case XSConstants.NOTATION_DECLARATION:
                        tables[i] = fGrammarList[i].fGlobalNotationDecls;
                        break;
                    case XSConstants.IDENTITY_CONSTRAINT:
                        tables[i] = fGrammarList[i].fGlobalIDConstraintDecls;
                        break;
                    }
                }
                // for complex/simple types, create a special implementation,
                // which take specific types out of the hash table
                if (objectType == XSTypeDefinitionConstants.COMPLEX_TYPE ||
                    objectType == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                    fGlobalComponents[objectType] = new XSNamedMap4Types(fNamespaces, tables, fGrammarCount, objectType);
                }
                else {
                    fGlobalComponents[objectType] = new XSNamedMapImpl(fNamespaces, tables, fGrammarCount);
                }
            }

            return fGlobalComponents[objectType];
        }

        /// <summary>
        /// Convenience method. Returns a list of top-level component declarations
        /// that are defined within the specified namespace, i.e. element
        /// declarations, attribute declarations, etc.
        /// </summary>
        /// <param name="objectType">
        /// The type of the declaration, i.e.
        ///   <c>ELEMENT_DECLARATION</c>.
        /// </param>
        /// <param name="namespace">
        /// The namespace to which the declaration belongs or
        ///   <c>null</c> (for components with no target namespace).
        /// </param>
        /// <returns>
        /// A list of top-level definitions of the specified type in
        ///   <c>objectType</c> and defined in the specified
        ///   <c>namespace</c> or an empty <c>XSNamedMap</c>.
        /// </returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public XSNamedMap GetComponentsByNamespace(short objectType, string @namespace)
        {
            if (objectType <= 0 || objectType > MAX_COMP_IDX ||
                !GLOBAL_COMP[objectType]) {
                return XSNamedMapImpl.EMPTY_MAP;
            }

            // try to find the grammar
            int i = 0;
            if (@namespace != null) {
                for (; i < fGrammarCount; ++i) {
                    if (@namespace.Equals(fNamespaces[i], StringComparison.Ordinal)) {
                        break;
                    }
                }
            }
            else {
                for (; i < fGrammarCount; ++i) {
                    if (fNamespaces[i] == null) {
                        break;
                    }
                }
            }
            if (i == fGrammarCount) {
                return XSNamedMapImpl.EMPTY_MAP;
            }

            // get the hashtable for this type of components
            if (fNSComponents[i][objectType] == null) {
                SymbolHash table = null;
                switch (objectType) {
                case XSConstants.TYPE_DEFINITION:
                case XSTypeDefinitionConstants.COMPLEX_TYPE:
                case XSTypeDefinitionConstants.SIMPLE_TYPE:
                    table = fGrammarList[i].fGlobalTypeDecls;
                    break;
                case XSConstants.ATTRIBUTE_DECLARATION:
                    table = fGrammarList[i].fGlobalAttrDecls;
                    break;
                case XSConstants.ELEMENT_DECLARATION:
                    table = fGrammarList[i].fGlobalElemDecls;
                    break;
                case XSConstants.ATTRIBUTE_GROUP:
                    table = fGrammarList[i].fGlobalAttrGrpDecls;
                    break;
                case XSConstants.MODEL_GROUP_DEFINITION:
                    table = fGrammarList[i].fGlobalGroupDecls;
                    break;
                case XSConstants.NOTATION_DECLARATION:
                    table = fGrammarList[i].fGlobalNotationDecls;
                    break;
                case XSConstants.IDENTITY_CONSTRAINT:
                    table = fGrammarList[i].fGlobalIDConstraintDecls;
                    break;
                }

                // for complex/simple types, create a special implementation,
                // which take specific types out of the hash table
                if (objectType == XSTypeDefinitionConstants.COMPLEX_TYPE ||
                    objectType == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                    fNSComponents[i][objectType] = new XSNamedMap4Types(@namespace, table, objectType);
                }
                else {
                    fNSComponents[i][objectType] = new XSNamedMapImpl(@namespace, table);
                }
            }

            return fNSComponents[i][objectType];
        }

        /// <summary>
        /// Convenience method. Returns a top-level simple or complex type
        /// definition.
        /// </summary>
        /// <param name="name">The name of the definition.</param>
        /// <param name="namespace">The namespace of the definition, otherwise null.</param>
        /// <returns>
        /// An <c>XSTypeDefinition</c> or null if such definition
        ///   does not exist.
        /// </returns>
        public XSTypeDefinition GetTypeDefinition(string name, string @namespace)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return (XSTypeDefinition)sg.fGlobalTypeDecls.Get(name);
        }

        /// <summary>
        /// Convenience method. Returns a top-level simple or complex type
        /// definition.
        /// </summary>
        /// <param name="name">The name of the definition.</param>
        /// <param name="namespace">The namespace of the definition, otherwise null.</param>
        /// <param name="loc">The schema location where the component was defined</param>
        /// <returns>
        /// An <c>XSTypeDefinition</c> or null if such definition
        ///   does not exist.
        /// </returns>
        public XSTypeDefinition GetTypeDefinition(string name, string @namespace, string loc)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return sg.GetGlobalTypeDecl(name, loc);
        }

        /// <summary>Convenience method. Returns a top-level attribute declaration.</summary>
        /// <param name="name">The name of the declaration.</param>
        /// <param name="namespace">The namespace of the definition, otherwise null.</param>
        /// <returns>
        /// A top-level attribute declaration or null if such declaration
        ///   does not exist.
        /// </returns>
        public XSAttributeDeclaration GetAttributeDeclaration(string name, string @namespace)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return (XSAttributeDeclaration)sg.fGlobalAttrDecls.Get(name);
        }

        /// <summary>Convenience method. Returns a top-level attribute declaration.</summary>
        /// <param name="name">The name of the declaration.</param>
        /// <param name="namespace">The namespace of the definition, otherwise null.</param>
        /// <param name="loc">The schema location where the component was defined</param>
        /// <returns>
        /// A top-level attribute declaration or null if such declaration
        ///   does not exist.
        /// </returns>
        public XSAttributeDeclaration GetAttributeDeclaration(string name, string @namespace, string loc)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return sg.GetGlobalAttributeDecl(name, loc);
        }

        /// <summary>Convenience method. Returns a top-level element declaration.</summary>
        /// <param name="name">The name of the declaration.</param>
        /// <param name="namespace">The namespace of the definition, otherwise null.</param>
        /// <returns>
        /// A top-level element declaration or null if such declaration
        ///   does not exist.
        /// </returns>
        public XSElementDeclaration GetElementDeclaration(string name, string @namespace)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return (XSElementDeclaration)sg.fGlobalElemDecls.Get(name);
        }

        /// <summary>Convenience method. Returns a top-level element declaration.</summary>
        /// <param name="name">The name of the declaration.</param>
        /// <param name="namespace">The namespace of the definition, otherwise null.</param>
        /// <param name="loc">The schema location where the component was defined</param>
        /// <returns>
        /// A top-level element declaration or null if such declaration
        ///   does not exist.
        /// </returns>
        public XSElementDeclaration GetElementDeclaration(string name, string @namespace, string loc)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return sg.GetGlobalElementDecl(name, loc);
        }

        /// <summary>Convenience method. Returns a top-level attribute group definition.</summary>
        /// <param name="name">The name of the definition.</param>
        /// <param name="namespace">The namespace of the definition, otherwise null.</param>
        /// <returns>
        /// A top-level attribute group definition or null if such
        ///   definition does not exist.
        /// </returns>
        public XSAttributeGroupDefinition GetAttributeGroup(string name, string @namespace)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return (XSAttributeGroupDefinition)sg.fGlobalAttrGrpDecls.Get(name);
        }

        /// <summary>Convenience method. Returns a top-level attribute group definition.</summary>
        /// <param name="name">The name of the definition.</param>
        /// <param name="namespace">The namespace of the definition, otherwise null.</param>
        /// <param name="loc">The schema location where the component was defined</param>
        /// <returns>
        /// A top-level attribute group definition or null if such
        ///   definition does not exist.
        /// </returns>
        public XSAttributeGroupDefinition GetAttributeGroup(string name, string @namespace, string loc)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return sg.GetGlobalAttributeGroupDecl(name, loc);
        }

        /// <summary>Convenience method. Returns a top-level model group definition.</summary>
        /// <param name="name">The name of the definition.</param>
        /// <param name="namespace">The namespace of the definition, otherwise null.</param>
        /// <returns>
        /// A top-level model group definition definition or null if such
        ///         definition does not exist.
        /// </returns>
        public XSModelGroupDefinition GetModelGroupDefinition(string name, string @namespace)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return (XSModelGroupDefinition)sg.fGlobalGroupDecls.Get(name);
        }

        /// <summary>Convenience method. Returns a top-level model group definition.</summary>
        /// <param name="name">The name of the definition.</param>
        /// <param name="namespace">The namespace of the definition, otherwise null.</param>
        /// <param name="loc">The schema location where the component was defined</param>
        /// <returns>
        /// A top-level model group definition definition or null if such
        ///         definition does not exist.
        /// </returns>
        public XSModelGroupDefinition GetModelGroupDefinition(string name, string @namespace, string loc)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return sg.GetGlobalGroupDecl(name, loc);
        }

        /// <summary>Convenience method. Returns a top-level model group definition.</summary>
        /// <param name="name">The name of the definition.</param>
        /// <param name="namespace">The namespace of the definition, otherwise null.</param>
        /// <returns>
        /// A top-level model group definition definition or null if such
        ///         definition does not exist.
        /// </returns>
        public XSIDCDefinition GetIDCDefinition(string name, string @namespace)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return (XSIDCDefinition)sg.fGlobalIDConstraintDecls.Get(name);
        }

        /// <summary>Convenience method. Returns a top-level model group definition.</summary>
        /// <param name="name">The name of the definition.</param>
        /// <param name="namespace">The namespace of the definition, otherwise null.</param>
        /// <param name="loc">The schema location where the component was defined</param>
        /// <returns>
        /// A top-level model group definition definition or null if such
        ///         definition does not exist.
        /// </returns>
        public XSIDCDefinition GetIDCDefinition(string name, string @namespace, string loc)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return sg.GetIDConstraintDecl(name, loc);
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSModel.GetNotationDeclaration"/>
        public XSNotationDeclaration GetNotationDeclaration(string name, string @namespace)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return (XSNotationDeclaration)sg.fGlobalNotationDecls.Get(name);
        }

        public XSNotationDeclaration GetNotationDeclaration(string name, string @namespace, string loc)
        {
            SchemaGrammar sg = (SchemaGrammar)fGrammarMap.Get(Null2EmptyString(@namespace));
            if (sg == null) {
                return null;
            }
            return sg.GetGlobalNotationDecl(name, loc);
        }

        /// <summary>
        /// [annotations]: a set of annotations if it exists, otherwise an empty
        /// <c>XSObjectList</c>.
        /// </summary>
        public XSObjectList Annotations
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                if (fAnnotations != null) {
                    return fAnnotations;
                }

                // do this in two passes to avoid inaccurate array size
                int totalAnnotations = 0;
                for (int i = 0; i < fGrammarCount; i++) {
                    totalAnnotations += fGrammarList[i].fNumAnnotations;
                }
                if (totalAnnotations == 0) {
                    fAnnotations = XSObjectListImpl.EMPTY_LIST;
                    return fAnnotations;
                }
                XSAnnotationImpl [] annotations = new XSAnnotationImpl [totalAnnotations];
                int currPos = 0;
                for (int i = 0; i < fGrammarCount; i++) {
                    SchemaGrammar currGrammar = fGrammarList[i];
                    if (currGrammar.fNumAnnotations > 0) {
                        Array.Copy(currGrammar.fAnnotations, 0, annotations, currPos, currGrammar.fNumAnnotations);
                        currPos += currGrammar.fNumAnnotations;
                    }
                }
                fAnnotations = new XSObjectListImpl(annotations, annotations.Length);
                return fAnnotations;
            }
        }

        private static string Null2EmptyString(string str)
        {
            return str == null ? XMLSymbols.EMPTY_STRING : str;
        }

        /// <summary>
        /// REVISIT: to expose identity constraints from XSModel.
        /// For now, we only expose whether there are any IDCs.
        /// We also need to add these methods to the public
        /// XSModel interface.
        /// </summary>
        public bool HasIDConstraints()
        {
            return fHasIDC;
        }

        /// <summary>
        /// Convenience method. Returns a list containing the members of the
        /// substitution group for the given <c>XSElementDeclaration</c>
        /// or an empty <c>XSObjectList</c> if the substitution group
        /// contains no members.
        /// </summary>
        /// <param name="head">The substitution group head.</param>
        /// <returns>
        /// A list containing the members of the substitution group
        ///  for the given <c>XSElementDeclaration</c> or an empty
        ///  <c>XSObjectList</c> if the substitution group contains
        ///  no members.
        /// </returns>
        public XSObjectList GetSubstitutionGroup(XSElementDeclaration head)
        {
            return (XSObjectList)fSubGroupMap.Get(head);
        }

        //
        // XSNamespaceItemList methods
        //
        /// <summary>
        /// The number of <c>XSNamespaceItem</c>s in the list. The range of
        /// valid child object indices is 0 to <c>length-1</c> inclusive.
        /// </summary>
        public int Length
        {
            get
            {
                return fGrammarCount;
            }
        }

        /// <summary>
        /// Returns the <c>index</c>th item in the collection or
        /// <c>null</c> if <c>index</c> is greater than or equal to
        /// the number of objects in the list. The index starts at 0.
        /// </summary>
        /// <param name="index">index into the collection.</param>
        /// <returns>
        /// The <c>XSNamespaceItem</c> at the <c>index</c>th
        ///   position in the <c>XSNamespaceItemList</c>, or
        ///   <c>null</c> if the index specified is not valid.
        /// </returns>
        public XSNamespaceItem Item(int index)
        {
            if (index < 0 || index >= fGrammarCount) {
                return null;
            }
            return fGrammarList[index];
        }

        //
        // java.util.List methods
        //
        public override object Get(int index)
        {
            if (index >= 0 && index < fGrammarCount) {
                return fGrammarList[index];
            }
            throw new ArgumentOutOfRangeException("Index: " + index);
        }

        public override int Size()
        {
            return Length;
        }

        public override Iterator Iterator()
        {
            return ListIterator0(0);
        }

        public override ListIterator ListIterator()
        {
            return ListIterator0(0);
        }

        public override ListIterator ListIterator(int index)
        {
            if (index >= 0 && index < fGrammarCount) {
                return ListIterator0(index);
            }
            throw new ArgumentOutOfRangeException("Index: " + index);
        }

        private ListIterator ListIterator0(int index)
        {
            return new XSNamespaceItemListIterator(this, index);
        }

        public override object[] ToArray()
        {
            object[] a = new object[fGrammarCount];
            ToArray0(a);
            return a;
        }

        public override object[] ToArray(object[] a)
        {
            if (a.Length < fGrammarCount) {
                Type arrayClass = a.GetType();
                Type componentType = arrayClass.GetElementType();
                a = (object[]) Array.CreateInstance(componentType, fGrammarCount);
            }
            ToArray0(a);
            if (a.Length > fGrammarCount) {
                a[fGrammarCount] = null;
            }
            return a;
        }

        private void ToArray0(object[] a)
        {
            if (fGrammarCount > 0) {
                Array.Copy(fGrammarList, 0, a, 0, fGrammarCount);
            }
        }

        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        private sealed class XSNamespaceItemListIterator : ListIterator
        {
            private readonly XSModelImpl outer;

            private int index;

            public XSNamespaceItemListIterator(XSModelImpl outer, int index)
            {
                this.outer = outer;
                this.index = index;
            }

            public bool HasNext()
            {
                return (index < outer.fGrammarCount);
            }

            public object Next()
            {
                if (index < outer.fGrammarCount) {
                    return outer.fGrammarList[index++];
                }
                throw new InvalidOperationException();
            }

            public bool HasPrevious()
            {
                return (index > 0);
            }

            public object Previous()
            {
                if (index > 0) {
                    return outer.fGrammarList[--index];
                }
                throw new InvalidOperationException();
            }

            public int NextIndex()
            {
                return index;
            }

            public int PreviousIndex()
            {
                return index - 1;
            }

            public void Remove()
            {
                throw new NotSupportedException();
            }

            public void Set(object o)
            {
                throw new NotSupportedException();
            }

            public void Add(object o)
            {
                throw new NotSupportedException();
            }
        }
    }
}
