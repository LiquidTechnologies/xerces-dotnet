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
// (org/apache/xerces/impl/xs/SchemaGrammar.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Alternative;
using LiquidTechnologies.Xerces.Impl.Xs.Identity;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xs;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfoConstants;
using static LiquidTechnologies.Xerces.Xs.XSComplexTypeDefinitionConstants;
using static LiquidTechnologies.Xerces.Xs.XSTypeDefinitionConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// This class is to hold all schema component declaration that are declared
    /// within one namespace.
    ///
    /// The Grammar class this class extends contains what little
    /// commonality there is between XML Schema and DTD grammars.  It's
    /// useful to distinguish grammar objects from other kinds of object
    /// when they exist in pools or caches.
    /// </summary>
    public class SchemaGrammar : XSGrammar, XSNamespaceItem
    {
        // the target namespace of grammar
        internal string fTargetNamespace;

        // global decls: map from decl name to decl object
        internal SymbolHash fGlobalAttrDecls;

        internal SymbolHash fGlobalAttrGrpDecls;

        internal SymbolHash fGlobalElemDecls;

        internal SymbolHash fGlobalGroupDecls;

        internal SymbolHash fGlobalNotationDecls;

        internal SymbolHash fGlobalIDConstraintDecls;

        internal SymbolHash fGlobalTypeDecls;

        // extended global decls: map from schema location + decl name to decl object
        // key is location,name
        internal SymbolHash fGlobalAttrDeclsExt;

        internal SymbolHash fGlobalAttrGrpDeclsExt;

        internal SymbolHash fGlobalElemDeclsExt;

        internal SymbolHash fGlobalGroupDeclsExt;

        internal SymbolHash fGlobalNotationDeclsExt;

        internal SymbolHash fGlobalIDConstraintDeclsExt;

        internal SymbolHash fGlobalTypeDeclsExt;

        // A global map of all global element declarations - used for substitution group computation
        // (handy when sharing components by reference, since we might end up with duplicate components
        //  that are not added to either of the global element declarations above)
        internal SymbolHash fAllGlobalElemDecls;

        // the XMLGrammarDescription member
        internal XSDDescription fGrammarDescription = null;

        // annotations associated with the "root" schema of this targetNamespace
        internal XSAnnotationImpl[] fAnnotations = null;

        // number of annotations declared
        internal int fNumAnnotations;

        // symbol table for constructing parsers (annotation support)
        private SymbolTable fSymbolTable = null;

        // parsers for annotation support
        private SoftReference<SAXParser> fSAXParser = null;

        private SoftReference<DOMParser> fDOMParser = null;

        // is this grammar immutable?  (fully constructed and not changeable)
        private bool fIsImmutable = false;

        //
        // Constructors
        //
        
        // needed to make BuiltinSchemaGrammar work.
        protected internal SchemaGrammar()
        {
        }

        /// <summary>Default constructor.</summary>
        /// <param name="targetNamespace"></param>
        /// <param name="grammarDesc">
        /// the XMLGrammarDescription corresponding to this objec
        /// 		at the least a systemId should always be known.
        /// </param>
        /// <param name="symbolTable">needed for annotation support</param>
        public SchemaGrammar(string targetNamespace, XSDDescription grammarDesc, SymbolTable symbolTable) : this(targetNamespace, grammarDesc, symbolTable, Constants.SCHEMA_VERSION_1_0)
        {
        }

        /// <summary>Default constructor.</summary>
        /// <param name="targetNamespace"></param>
        /// <param name="grammarDesc">
        /// the XMLGrammarDescription corresponding to this objec
        ///      at the least a systemId should always be known.
        /// </param>
        /// <param name="symbolTable">needed for annotation support</param>
        /// <param name="schemaVersion">the XML schema version</param>
        public SchemaGrammar(string targetNamespace, XSDDescription grammarDesc, SymbolTable symbolTable, short schemaVersion)
        {
            fTargetNamespace = targetNamespace;
            fGrammarDescription = grammarDesc;
            fSymbolTable = symbolTable;

            // REVISIT: the initial sizes being chosen for each SymbolHash
            // may not be ideal and could still be tuned. They were chosen
            // somewhat arbitrarily to reduce the initial footprint of
            // SymbolHash buckets from 1,515 to 177 (about 12% of the
            // default size).
            fGlobalAttrDecls  = new SymbolHash(12);
            fGlobalAttrGrpDecls = new SymbolHash(5);
            fGlobalElemDecls = new SymbolHash(25);
            fGlobalGroupDecls = new SymbolHash(5);
            fGlobalNotationDecls = new SymbolHash(1);
            fGlobalIDConstraintDecls = new SymbolHash(3);

            // Extended tables
            fGlobalAttrDeclsExt  = new SymbolHash(12);
            fGlobalAttrGrpDeclsExt = new SymbolHash(5);
            fGlobalElemDeclsExt = new SymbolHash(25);
            fGlobalGroupDeclsExt = new SymbolHash(5);
            fGlobalNotationDeclsExt = new SymbolHash(1);
            fGlobalIDConstraintDeclsExt = new SymbolHash(3);
            fGlobalTypeDeclsExt = new SymbolHash(25);

            // All global elements table
            fAllGlobalElemDecls = new SymbolHash(25);

            // if we are parsing S4S, put built-in types in first
            // they might get overwritten by the types from S4S, but that's
            // considered what the application wants to do.
            if (fTargetNamespace == SchemaSymbols.URI_SCHEMAFORSCHEMA){
                fGlobalTypeDecls = GetS4SGrammar(schemaVersion).fGlobalTypeDecls.MakeClone();
            }
            else {
                fGlobalTypeDecls = new SymbolHash(25);
            }
        }

        // <init>(String, XSDDescription, SymbolTable, short)
        
        // Clone an existing schema grammar
        public SchemaGrammar(SchemaGrammar grammar)
        {
            fTargetNamespace = grammar.fTargetNamespace;
            fGrammarDescription = grammar.fGrammarDescription.MakeClone();
            //fGrammarDescription.fContextType |= XSDDescription.CONTEXT_COLLISION; // REVISIT
            fSymbolTable = grammar.fSymbolTable; // REVISIT

            fGlobalAttrDecls  = grammar.fGlobalAttrDecls.MakeClone();
            fGlobalAttrGrpDecls = grammar.fGlobalAttrGrpDecls.MakeClone();
            fGlobalElemDecls = grammar.fGlobalElemDecls.MakeClone();
            fGlobalGroupDecls = grammar.fGlobalGroupDecls.MakeClone();
            fGlobalNotationDecls = grammar.fGlobalNotationDecls.MakeClone();
            fGlobalIDConstraintDecls = grammar.fGlobalIDConstraintDecls.MakeClone();
            fGlobalTypeDecls = grammar.fGlobalTypeDecls.MakeClone();

            // Extended tables
            fGlobalAttrDeclsExt  = grammar.fGlobalAttrDeclsExt.MakeClone();
            fGlobalAttrGrpDeclsExt = grammar.fGlobalAttrGrpDeclsExt.MakeClone();
            fGlobalElemDeclsExt = grammar.fGlobalElemDeclsExt.MakeClone();
            fGlobalGroupDeclsExt = grammar.fGlobalGroupDeclsExt.MakeClone();
            fGlobalNotationDeclsExt = grammar.fGlobalNotationDeclsExt.MakeClone();
            fGlobalIDConstraintDeclsExt = grammar.fGlobalIDConstraintDeclsExt.MakeClone();
            fGlobalTypeDeclsExt = grammar.fGlobalTypeDeclsExt.MakeClone();

            // All global elements table
            fAllGlobalElemDecls = grammar.fAllGlobalElemDecls.MakeClone();

            // Annotations associated with the "root" schema of this targetNamespace
            fNumAnnotations = grammar.fNumAnnotations;
            if (fNumAnnotations > 0) {
                fAnnotations = new XSAnnotationImpl[grammar.fAnnotations.Length];
                Array.Copy(grammar.fAnnotations, 0, fAnnotations, 0, fNumAnnotations);
            }

            // All substitution group information declared in this namespace
            fSubGroupCount = grammar.fSubGroupCount;
            if (fSubGroupCount > 0) {
                fSubGroups = new XSElementDecl[grammar.fSubGroups.Length];
                Array.Copy(grammar.fSubGroups, 0, fSubGroups, 0, fSubGroupCount);
            }

            // Array to store complex type decls for constraint checking
            fCTCount = grammar.fCTCount;
            if (fCTCount > 0) {
                fComplexTypeDecls = new XSComplexTypeDecl[grammar.fComplexTypeDecls.Length];
                fCTLocators = new SimpleLocator[grammar.fCTLocators.Length];
                Array.Copy(grammar.fComplexTypeDecls, 0, fComplexTypeDecls, 0, fCTCount);
                Array.Copy(grammar.fCTLocators, 0, fCTLocators, 0, fCTCount);
            }

            // Groups being redefined by restriction
            fRGCount = grammar.fRGCount;
            if (fRGCount > 0) {
                fRedefinedGroupDecls = new XSGroupDecl[grammar.fRedefinedGroupDecls.Length];
                fRGLocators = new SimpleLocator[grammar.fRGLocators.Length];
                Array.Copy(grammar.fRedefinedGroupDecls, 0, fRedefinedGroupDecls, 0, fRGCount);
                Array.Copy(grammar.fRGLocators, 0, fRGLocators, 0, fRGCount/2);
            }

            // List of imported grammars
            if (grammar.fImported != null) {
                fImported = new();
                for (int i=0; i<grammar.fImported.Count; i++) {
                    fImported.Add(grammar.fImported[i]);
                }
            }

            // Locations
            if (grammar.fLocations != null) {
                for (int k=0; k<grammar.fLocations.Count; k++) {
                    AddDocument(null, (string)grammar.fLocations[k]);
                }
            }
        }

        // <init>(SchemaGrammar)
        
        // number of built-in XSTypes we need to create for base and full
        // datatype set
        private const int BASICSET_COUNT = 29;

        private const int FULLSET_COUNT = 46;

        private const int GRAMMAR_XS = 1;

        private const int GRAMMAR_XSI = 2;

        // this class makes sure the static, built-in schema grammars
        // are immutable.
        public class BuiltinSchemaGrammar : SchemaGrammar
        {
            private const string EXTENDED_SCHEMA_FACTORY_CLASS = "org.apache.xerces.impl.dv.xs.ExtendedSchemaDVFactoryImpl";

            private const string SCHEMA11_FACTORY_CLASS = "org.apache.xerces.impl.dv.xs.Schema11DVFactoryImpl";

            /// <summary>Special constructor to create the grammars for the schema namespaces</summary>
            /// <param name="grammar"></param>
            public BuiltinSchemaGrammar(int grammar, short schemaVersion)
            {
                SchemaDVFactory schemaFactory;
                if (schemaVersion == Constants.SCHEMA_VERSION_1_0) {
                    schemaFactory = SchemaDVFactory.GetInstance();
                }
                else if (schemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    schemaFactory = SchemaDVFactory.GetInstance(SCHEMA11_FACTORY_CLASS);
                }
                else {
                    schemaFactory = SchemaDVFactory.GetInstance(EXTENDED_SCHEMA_FACTORY_CLASS);
                }

                if (grammar == GRAMMAR_XS) {
                    // target namespace
                    fTargetNamespace = SchemaSymbols.URI_SCHEMAFORSCHEMA;

                    // grammar description
                    fGrammarDescription = new XSDDescription();
                    fGrammarDescription.fContextType = XSDDescription.CONTEXT_PREPARSE;
                    fGrammarDescription.Namespace = SchemaSymbols.URI_SCHEMAFORSCHEMA;

                    // no global decls other than types
                    fGlobalAttrDecls  = new SymbolHash(1);
                    fGlobalAttrGrpDecls = new SymbolHash(1);
                    fGlobalElemDecls = new SymbolHash(1);
                    fGlobalGroupDecls = new SymbolHash(1);
                    fGlobalNotationDecls = new SymbolHash(1);
                    fGlobalIDConstraintDecls = new SymbolHash(1);

                    // no extended global decls
                    fGlobalAttrDeclsExt  = new SymbolHash(1);
                    fGlobalAttrGrpDeclsExt = new SymbolHash(1);
                    fGlobalElemDeclsExt = new SymbolHash(1);
                    fGlobalGroupDeclsExt = new SymbolHash(1);
                    fGlobalNotationDeclsExt = new SymbolHash(1);
                    fGlobalIDConstraintDeclsExt = new SymbolHash(1);
                    fGlobalTypeDeclsExt = new SymbolHash(1);

                    // all global element decls table
                    fAllGlobalElemDecls = new SymbolHash(1);

                    // get all built-in types
                    fGlobalTypeDecls = schemaFactory.BuiltInTypes;

                    // assign the built-in schema grammar as the XSNamespaceItem
                    // for each of the built-in simple type definitions.
                    int length = fGlobalTypeDecls.Length;
                    XSTypeDefinition [] typeDefinitions = new XSTypeDefinition[length];
                    fGlobalTypeDecls.GetValues(typeDefinitions, 0);
                    for (int i = 0; i < length; ++i) {
                        XSTypeDefinition xtd = typeDefinitions[i];
                        if (xtd is XSSimpleTypeDecl) {
                            ((XSSimpleTypeDecl) xtd).NamespaceItem = this;
                        }
                    }

                    // add anyType
                    XSComplexTypeDecl anyType = GetXSAnyType(schemaVersion);
                    fGlobalTypeDecls.Put(anyType.Name, anyType);
                }
                else if (grammar == GRAMMAR_XSI) {
                    // target namespace
                    fTargetNamespace = SchemaSymbols.URI_XSI;
                    // grammar description
                    fGrammarDescription = new XSDDescription();
                    fGrammarDescription.fContextType = XSDDescription.CONTEXT_PREPARSE;
                    fGrammarDescription.Namespace = SchemaSymbols.URI_XSI;

                    // no global decls other than attributes
                    fGlobalAttrGrpDecls = new SymbolHash(1);
                    fGlobalElemDecls = new SymbolHash(1);
                    fGlobalGroupDecls = new SymbolHash(1);
                    fGlobalNotationDecls = new SymbolHash(1);
                    fGlobalIDConstraintDecls = new SymbolHash(1);
                    fGlobalTypeDecls = new SymbolHash(1);

                    // no extended global decls
                    fGlobalAttrDeclsExt  = new SymbolHash(1);
                    fGlobalAttrGrpDeclsExt = new SymbolHash(1);
                    fGlobalElemDeclsExt = new SymbolHash(1);
                    fGlobalGroupDeclsExt = new SymbolHash(1);
                    fGlobalNotationDeclsExt = new SymbolHash(1);
                    fGlobalIDConstraintDeclsExt = new SymbolHash(1);
                    fGlobalTypeDeclsExt = new SymbolHash(1);

                    // no all global element decls
                    fAllGlobalElemDecls = new SymbolHash(1);

                    // 4 attributes, so initialize the size as 4*2 = 8
                    fGlobalAttrDecls  = new SymbolHash(8);
                    string name = null;
                    string tns = null;
                    XSSimpleType type = null;
                    short scope = XSConstants.SCOPE_GLOBAL;

                    // xsi:type
                    name = SchemaSymbols.XSI_TYPE;
                    tns = SchemaSymbols.URI_XSI;
                    type = schemaFactory.GetBuiltInType(SchemaSymbols.ATTVAL_QNAME);
                    fGlobalAttrDecls.Put(name, new BuiltinAttrDecl(name, tns, type, scope));

                    // xsi:nil
                    name = SchemaSymbols.XSI_NIL;
                    tns = SchemaSymbols.URI_XSI;
                    type = schemaFactory.GetBuiltInType(SchemaSymbols.ATTVAL_BOOLEAN);
                    fGlobalAttrDecls.Put(name, new BuiltinAttrDecl(name, tns, type, scope));

                    XSSimpleType anyURI = schemaFactory.GetBuiltInType(SchemaSymbols.ATTVAL_ANYURI);

                    // xsi:schemaLocation
                    name = SchemaSymbols.XSI_SCHEMALOCATION;
                    tns = SchemaSymbols.URI_XSI;
                    type = schemaFactory.CreateTypeList("#AnonType_schemaLocation", SchemaSymbols.URI_XSI, (short)0, anyURI, null);
                    if (type is XSSimpleTypeDecl) {
                        ((XSSimpleTypeDecl)type).Anonymous = true;
                    }
                    fGlobalAttrDecls.Put(name, new BuiltinAttrDecl(name, tns, type, scope));

                    // xsi:noNamespaceSchemaLocation
                    name = SchemaSymbols.XSI_NONAMESPACESCHEMALOCATION;
                    tns = SchemaSymbols.URI_XSI;
                    type = anyURI;
                    fGlobalAttrDecls.Put(name, new BuiltinAttrDecl(name, tns, type, scope));
                }
            }

            // <init>(int)
            
            // return the XMLGrammarDescription corresponding to this
            // object
            public override XMLGrammarDescription GrammarDescription
            {
                get
                {
                    return fGrammarDescription.MakeClone();
                }
            }

            // getGrammarDescription():  XMLGrammarDescription
            
            // override these methods solely so that these
            // objects cannot be modified once they're created.
            // PORT: overrides the setter of the base property ImportedGrammars.
            public override ArrayList ImportedGrammars
            {
                set
                {
                    // ignore
                }
            }

            public override void AddGlobalAttributeDecl(XSAttributeDecl decl)
            {
                // ignore
            }

            public override void AddGlobalAttributeDecl(XSAttributeDecl decl, string location)
            {
                // ignore
            }

            public override void AddGlobalAttributeGroupDecl(XSAttributeGroupDecl decl)
            {
                // ignore
            }

            public override void AddGlobalAttributeGroupDecl(XSAttributeGroupDecl decl, string location)
            {
                // ignore
            }

            public override void AddGlobalElementDecl(XSElementDecl decl)
            {
                // ignore
            }

            public override void AddGlobalElementDecl(XSElementDecl decl, string location)
            {
                // ignore
            }

            public override void AddGlobalElementDeclAll(XSElementDecl decl)
            {
                // ignore
            }

            public override void AddGlobalGroupDecl(XSGroupDecl decl)
            {
                // ignore
            }

            public override void AddGlobalGroupDecl(XSGroupDecl decl, string location)
            {
                // ignore
            }

            public override void AddGlobalNotationDecl(XSNotationDecl decl)
            {
                // ignore
            }

            public override void AddGlobalNotationDecl(XSNotationDecl decl, string location)
            {
                // ignore
            }

            public override void AddGlobalTypeDecl(XSTypeDefinition decl)
            {
                // ignore
            }

            public override void AddGlobalTypeDecl(XSTypeDefinition decl, string location)
            {
                // ignore
            }

            public override void AddGlobalComplexTypeDecl(XSComplexTypeDecl decl)
            {
                // ignore
            }

            public override void AddGlobalComplexTypeDecl(XSComplexTypeDecl decl, string location)
            {
                // ignore
            }

            public override void AddGlobalSimpleTypeDecl(XSSimpleType decl)
            {
                // ignore
            }

            public override void AddGlobalSimpleTypeDecl(XSSimpleType decl, string location)
            {
                // ignore
            }

            public override void AddComplexTypeDecl(XSComplexTypeDecl decl, SimpleLocator locator)
            {
                // ignore
            }

            public override void AddRedefinedGroupDecl(XSGroupDecl derived, XSGroupDecl @base, SimpleLocator locator)
            {
                // ignore
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            public override void AddDocument(object document, string location)
            {
                // ignore
            }

            // annotation support
            internal override DOMParser DOMParser
            {
                [MethodImpl(MethodImplOptions.Synchronized)]
                get
                {
                    return null;
                }
            }

            internal override SAXParser SAXParser
            {
                [MethodImpl(MethodImplOptions.Synchronized)]
                get
                {
                    return null;
                }
            }
        }

        /// <summary>A partial schema for schemas for validating annotations.</summary>
        public sealed class Schema4Annotations : SchemaGrammar
        {
            /// <summary>Singleton instance.</summary>
            private static readonly Schema4Annotations INSTANCE_10 = new Schema4Annotations(Constants.SCHEMA_VERSION_1_0);

            private static readonly Schema4Annotations INSTANCE_Extended = new Schema4Annotations(Constants.SCHEMA_VERSION_1_0_EXTENDED);

            private static readonly Schema4Annotations INSTANCE_11 = new Schema4Annotations(Constants.SCHEMA_VERSION_1_1);

            public static Schema4Annotations GetSchema4Annotations(short schemaVersion)
            {
                if (schemaVersion == Constants.SCHEMA_VERSION_1_0) {
                    return INSTANCE_10;
                }
                else if (schemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    return INSTANCE_11;
                }
                return INSTANCE_Extended;
            }

            /// <summary>
            /// Special constructor to create a schema
            /// capable of validating annotations.
            /// </summary>
            private Schema4Annotations(short schemaVersion)
            {

                // target namespace
                fTargetNamespace = SchemaSymbols.URI_SCHEMAFORSCHEMA;

                // grammar description
                fGrammarDescription = new XSDDescription();
                fGrammarDescription.fContextType = XSDDescription.CONTEXT_PREPARSE;
                fGrammarDescription.Namespace = SchemaSymbols.URI_SCHEMAFORSCHEMA;

                // no global decls other than types and
                // element declarations for <annotation>, <documentation> and <appinfo>.
                fGlobalAttrDecls  = new SymbolHash(1);
                fGlobalAttrGrpDecls = new SymbolHash(1);
                fGlobalElemDecls = new SymbolHash(6);
                fGlobalGroupDecls = new SymbolHash(1);
                fGlobalNotationDecls = new SymbolHash(1);
                fGlobalIDConstraintDecls = new SymbolHash(1);

                // no extended global decls
                fGlobalAttrDeclsExt  = new SymbolHash(1);
                fGlobalAttrGrpDeclsExt = new SymbolHash(1);
                fGlobalElemDeclsExt = new SymbolHash(6);
                fGlobalGroupDeclsExt = new SymbolHash(1);
                fGlobalNotationDeclsExt = new SymbolHash(1);
                fGlobalIDConstraintDeclsExt = new SymbolHash(1);
                fGlobalTypeDeclsExt = new SymbolHash(1);

                // all global element declarations
                fAllGlobalElemDecls = new SymbolHash(6);

                // get all built-in types
                fGlobalTypeDecls = GetS4SGrammar(schemaVersion).fGlobalTypeDecls;

                // create element declarations for <annotation>, <documentation> and <appinfo>
                XSElementDecl annotationDecl = CreateAnnotationElementDecl(SchemaSymbols.ELT_ANNOTATION);
                XSElementDecl documentationDecl = CreateAnnotationElementDecl(SchemaSymbols.ELT_DOCUMENTATION);
                XSElementDecl appinfoDecl = CreateAnnotationElementDecl(SchemaSymbols.ELT_APPINFO);

                // add global element declarations
                fGlobalElemDecls.Put(annotationDecl.fName, annotationDecl);
                fGlobalElemDecls.Put(documentationDecl.fName, documentationDecl);
                fGlobalElemDecls.Put(appinfoDecl.fName, appinfoDecl);

                fGlobalElemDeclsExt.Put(","+annotationDecl.fName, annotationDecl);
                fGlobalElemDeclsExt.Put(","+documentationDecl.fName, documentationDecl);
                fGlobalElemDeclsExt.Put(","+appinfoDecl.fName, appinfoDecl);

                fAllGlobalElemDecls.Put(annotationDecl, annotationDecl);
                fAllGlobalElemDecls.Put(documentationDecl, documentationDecl);
                fAllGlobalElemDecls.Put(appinfoDecl, appinfoDecl);

                // create complex type declarations for <annotation>, <documentation> and <appinfo>
                XSComplexTypeDecl annotationType = new XSComplexTypeDecl();
                XSComplexTypeDecl documentationType = new XSComplexTypeDecl();
                XSComplexTypeDecl appinfoType = new XSComplexTypeDecl();

                // set the types on their element declarations
                annotationDecl.fType = annotationType;
                documentationDecl.fType = documentationType;
                appinfoDecl.fType = appinfoType;

                // create attribute groups for <annotation>, <documentation> and <appinfo>
                XSAttributeGroupDecl annotationAttrs = new XSAttributeGroupDecl();
                XSAttributeGroupDecl documentationAttrs = new XSAttributeGroupDecl();
                XSAttributeGroupDecl appinfoAttrs = new XSAttributeGroupDecl();

                // fill in attribute groups
                {
                    // create and fill attribute uses for <annotation>, <documentation> and <appinfo>
                    XSAttributeUseImpl annotationIDAttr = new XSAttributeUseImpl();
                    annotationIDAttr.fAttrDecl = new XSAttributeDecl();
                    annotationIDAttr.fAttrDecl.SetValues(SchemaSymbols.ATT_ID, null, (XSSimpleType) fGlobalTypeDecls.Get(SchemaSymbols.ATTVAL_ID),
                            XSConstants.VC_NONE, XSConstants.SCOPE_LOCAL, null, annotationType, null, false);
                    annotationIDAttr.fUse = SchemaSymbols.USE_OPTIONAL;
                    annotationIDAttr.fConstraintType = XSConstants.VC_NONE;

                    XSAttributeUseImpl documentationSourceAttr = new XSAttributeUseImpl();
                    documentationSourceAttr.fAttrDecl = new XSAttributeDecl();
                    documentationSourceAttr.fAttrDecl.SetValues(SchemaSymbols.ATT_SOURCE, null, (XSSimpleType) fGlobalTypeDecls.Get(SchemaSymbols.ATTVAL_ANYURI),
                            XSConstants.VC_NONE, XSConstants.SCOPE_LOCAL, null, documentationType, null, false);
                    documentationSourceAttr.fUse = SchemaSymbols.USE_OPTIONAL;
                    documentationSourceAttr.fConstraintType = XSConstants.VC_NONE;

                    XSAttributeUseImpl documentationLangAttr = new XSAttributeUseImpl();
                    documentationLangAttr.fAttrDecl = new XSAttributeDecl();
                    documentationLangAttr.fAttrDecl.SetValues("lang", NamespaceContextConstants.XML_URI, (XSSimpleType) fGlobalTypeDecls.Get(SchemaSymbols.ATTVAL_LANGUAGE),
                            XSConstants.VC_NONE, XSConstants.SCOPE_LOCAL, null, documentationType, null, false);
                    documentationLangAttr.fUse = SchemaSymbols.USE_OPTIONAL;
                    documentationLangAttr.fConstraintType = XSConstants.VC_NONE;

                    XSAttributeUseImpl appinfoSourceAttr = new XSAttributeUseImpl();
                    appinfoSourceAttr.fAttrDecl = new XSAttributeDecl();
                    appinfoSourceAttr.fAttrDecl.SetValues(SchemaSymbols.ATT_SOURCE, null, (XSSimpleType) fGlobalTypeDecls.Get(SchemaSymbols.ATTVAL_ANYURI),
                            XSConstants.VC_NONE, XSConstants.SCOPE_LOCAL, null, appinfoType, null, false);
                    appinfoSourceAttr.fUse = SchemaSymbols.USE_OPTIONAL;
                    appinfoSourceAttr.fConstraintType = XSConstants.VC_NONE;

                    // create lax attribute wildcard for <annotation>, <documentation> and <appinfo>
                    XSWildcardDecl otherAttrs = new XSWildcardDecl();
                    otherAttrs.fNamespaceList = new string [] {fTargetNamespace, null};
                    otherAttrs.fType = XSWildcardConstants.NSCONSTRAINT_NOT;
                    otherAttrs.fProcessContents = XSWildcardConstants.PC_LAX;

                    // add attribute uses and wildcards to attribute groups for <annotation>, <documentation> and <appinfo>
                    annotationAttrs.AddAttributeUse(annotationIDAttr);
                    annotationAttrs.fAttributeWC = otherAttrs;

                    documentationAttrs.AddAttributeUse(documentationSourceAttr);
                    documentationAttrs.AddAttributeUse(documentationLangAttr);
                    documentationAttrs.fAttributeWC = otherAttrs;

                    appinfoAttrs.AddAttributeUse(appinfoSourceAttr);
                    appinfoAttrs.fAttributeWC = otherAttrs;
                }

                // create particles for <annotation>
                XSParticleDecl annotationParticle = CreateUnboundedModelGroupParticle();
                {
                    XSModelGroupImpl annotationChoice = new XSModelGroupImpl();
                    annotationChoice.fCompositor = XSModelGroupImpl.MODELGROUP_CHOICE;
                    annotationChoice.fParticleCount = 2;
                    annotationChoice.fParticles = new XSParticleDecl[2];
                    annotationChoice.fParticles[0] = CreateChoiceElementParticle(appinfoDecl);
                    annotationChoice.fParticles[1] = CreateChoiceElementParticle(documentationDecl);
                    annotationParticle.fValue = annotationChoice;
                }

                // create wildcard particle for <documentation> and <appinfo>
                XSParticleDecl anyWCSequenceParticle = CreateUnboundedAnyWildcardSequenceParticle();

                // fill complex types
                XSComplexTypeDecl anyType = GetXSAnyType(schemaVersion);
                annotationType.SetValues("#AnonType_" + SchemaSymbols.ELT_ANNOTATION, fTargetNamespace, anyType,
                        XSConstants.DERIVATION_RESTRICTION, XSConstants.DERIVATION_NONE, (short) (XSConstants.DERIVATION_EXTENSION | XSConstants.DERIVATION_RESTRICTION),
                        XSComplexTypeDefinitionConstants.CONTENTTYPE_ELEMENT, false, annotationAttrs, null, annotationParticle, XSObjectListImpl.EMPTY_LIST, null);
                annotationType.Name = "#AnonType_" + SchemaSymbols.ELT_ANNOTATION;
                annotationType.SetIsAnonymous();

                documentationType.SetValues("#AnonType_" + SchemaSymbols.ELT_DOCUMENTATION, fTargetNamespace, anyType,
                        XSConstants.DERIVATION_RESTRICTION, XSConstants.DERIVATION_NONE, (short) (XSConstants.DERIVATION_EXTENSION | XSConstants.DERIVATION_RESTRICTION),
                        XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED, false, documentationAttrs, null, anyWCSequenceParticle, XSObjectListImpl.EMPTY_LIST, null);
                documentationType.Name = "#AnonType_" + SchemaSymbols.ELT_DOCUMENTATION;
                documentationType.SetIsAnonymous();

                appinfoType.SetValues("#AnonType_" + SchemaSymbols.ELT_APPINFO, fTargetNamespace, anyType,
                        XSConstants.DERIVATION_RESTRICTION, XSConstants.DERIVATION_NONE, (short) (XSConstants.DERIVATION_EXTENSION | XSConstants.DERIVATION_RESTRICTION),
                        XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED, false, appinfoAttrs, null, anyWCSequenceParticle, XSObjectListImpl.EMPTY_LIST, null);
                appinfoType.Name = "#AnonType_" + SchemaSymbols.ELT_APPINFO;
                appinfoType.SetIsAnonymous();
            }

            // <init>(int)
            
            // return the XMLGrammarDescription corresponding to this
            // object
            public override XMLGrammarDescription GrammarDescription
            {
                get
                {
                    return fGrammarDescription.MakeClone();
                }
            }

            // getGrammarDescription():  XMLGrammarDescription
            
            // override these methods solely so that these
            // objects cannot be modified once they're created.
            // PORT: overrides the setter of the base property ImportedGrammars.
            public override ArrayList ImportedGrammars
            {
                set
                {
                    // ignore
                }
            }

            public override void AddGlobalAttributeDecl(XSAttributeDecl decl)
            {
                // ignore
            }

            public void AddGlobalAttributeDecl(XSAttributeGroupDecl decl, string location)
            {
                // ignore
            }

            public override void AddGlobalAttributeGroupDecl(XSAttributeGroupDecl decl)
            {
                // ignore
            }

            public override void AddGlobalAttributeGroupDecl(XSAttributeGroupDecl decl, string location)
            {
                // ignore
            }

            public override void AddGlobalElementDecl(XSElementDecl decl)
            {
                // ignore
            }

            public override void AddGlobalElementDecl(XSElementDecl decl, string location)
            {
                // ignore
            }

            public override void AddGlobalElementDeclAll(XSElementDecl decl)
            {
                // ignore
            }

            public override void AddGlobalGroupDecl(XSGroupDecl decl)
            {
                // ignore
            }

            public override void AddGlobalGroupDecl(XSGroupDecl decl, string location)
            {
                // ignore
            }

            public override void AddGlobalNotationDecl(XSNotationDecl decl)
            {
                // ignore
            }

            public override void AddGlobalNotationDecl(XSNotationDecl decl, string location)
            {
                // ignore
            }

            public override void AddGlobalTypeDecl(XSTypeDefinition decl)
            {
                // ignore
            }

            public override void AddGlobalTypeDecl(XSTypeDefinition decl, string location)
            {
                // ignore
            }

            public override void AddGlobalComplexTypeDecl(XSComplexTypeDecl decl)
            {
                // ignore
            }

            public override void AddGlobalComplexTypeDecl(XSComplexTypeDecl decl, string location)
            {
                // ignore
            }

            public override void AddGlobalSimpleTypeDecl(XSSimpleType decl)
            {
                // ignore
            }

            public override void AddGlobalSimpleTypeDecl(XSSimpleType decl, string location)
            {
                // ignore
            }

            public override void AddComplexTypeDecl(XSComplexTypeDecl decl, SimpleLocator locator)
            {
                // ignore
            }

            public override void AddRedefinedGroupDecl(XSGroupDecl derived, XSGroupDecl @base, SimpleLocator locator)
            {
                // ignore
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            public override void AddDocument(object document, string location)
            {
                // ignore
            }

            // annotation support
            internal override DOMParser DOMParser
            {
                [MethodImpl(MethodImplOptions.Synchronized)]
                get
                {
                    return null;
                }
            }

            internal override SAXParser SAXParser
            {
                [MethodImpl(MethodImplOptions.Synchronized)]
                get
                {
                    return null;
                }
            }

            //
            // private helper methods
            //
            private XSElementDecl CreateAnnotationElementDecl(string localName)
            {
                XSElementDecl eDecl = new XSElementDecl();
                eDecl.fName = localName;
                eDecl.fTargetNamespace = fTargetNamespace;
                eDecl.SetIsGlobal();
                eDecl.fBlock = (XSConstants.DERIVATION_EXTENSION |
                        XSConstants.DERIVATION_RESTRICTION | XSConstants.DERIVATION_SUBSTITUTION);
                eDecl.ConstraintType = XSConstants.VC_NONE;
                return eDecl;
            }

            private XSParticleDecl CreateUnboundedModelGroupParticle()
            {
                XSParticleDecl particle = new XSParticleDecl();
                particle.fMinOccurs = 0;
                particle.fMaxOccurs = SchemaSymbols.OCCURRENCE_UNBOUNDED;
                particle.fType = XSParticleDecl.PARTICLE_MODELGROUP;
                return particle;
            }

            private XSParticleDecl CreateChoiceElementParticle(XSElementDecl @ref)
            {
                XSParticleDecl particle = new XSParticleDecl();
                particle.fMinOccurs = 1;
                particle.fMaxOccurs = 1;
                particle.fType = XSParticleDecl.PARTICLE_ELEMENT;
                particle.fValue = @ref;
                return particle;
            }

            private XSParticleDecl CreateUnboundedAnyWildcardSequenceParticle()
            {
                XSParticleDecl particle = CreateUnboundedModelGroupParticle();
                XSModelGroupImpl sequence = new XSModelGroupImpl();
                sequence.fCompositor = XSModelGroupImpl.MODELGROUP_SEQUENCE;
                sequence.fParticleCount = 1;
                sequence.fParticles = new XSParticleDecl[1];
                sequence.fParticles[0] = CreateAnyLaxWildcardParticle();
                particle.fValue = sequence;
                return particle;
            }

            private XSParticleDecl CreateAnyLaxWildcardParticle()
            {
                XSParticleDecl particle = new XSParticleDecl();
                particle.fMinOccurs = 1;
                particle.fMaxOccurs = 1;
                particle.fType = XSParticleDecl.PARTICLE_WILDCARD;

                XSWildcardDecl anyWC = new XSWildcardDecl();
                anyWC.fNamespaceList = null;
                anyWC.fType = XSWildcardConstants.NSCONSTRAINT_ANY;
                anyWC.fProcessContents = XSWildcardConstants.PC_LAX;

                particle.fValue = anyWC;
                return particle;
            }
        }

        // Grammar methods
        
        // return the XMLGrammarDescription corresponding to this
        // object
        public virtual XMLGrammarDescription GrammarDescription
        {
            get
            {
                return fGrammarDescription;
            }
        }

        // getGrammarDescription():  XMLGrammarDescription
        
        // DTDGrammar methods
        public virtual bool IsNamespaceAware
        {
            get
            {
                return true;
            }
        }

        // isNamespaceAware():boolean
        internal ArrayList fImported = null;

        /// <summary>Get imported grammars.</summary>
        /// <returns>the imported Grammar objects as a Vector</returns>
        /// <seealso cref="Grammar"/>
        public virtual ArrayList ImportedGrammars
        {
            get
            {
                return fImported;
            }
            // <summary>Set imported grammars.</summary>
            // <param name="importedGrammars">a Vector of imported Grammar objects</param>
            // <seealso cref="Grammar"/>
            set
            {
                fImported = value;
            }
        }

        /// <summary>Returns this grammar's target namespace.</summary>
        public string TargetNamespace
        {
            get
            {
                return fTargetNamespace;
            }
        }

        // getTargetNamespace():String
        /// <summary>register one global attribute</summary>
        public virtual void AddGlobalAttributeDecl(XSAttributeDecl decl)
        {
            fGlobalAttrDecls.Put(decl.fName, decl);
            decl.NamespaceItem = this;
        }

        public virtual void AddGlobalAttributeDecl(XSAttributeDecl decl, string location)
        {
            fGlobalAttrDeclsExt.Put(((location!=null) ? location : "") + "," + decl.fName, decl);
            if (decl.NamespaceItem == null) {
                decl.NamespaceItem = this;
            }
        }

        /// <summary>register one global attribute group</summary>
        public virtual void AddGlobalAttributeGroupDecl(XSAttributeGroupDecl decl)
        {
            fGlobalAttrGrpDecls.Put(decl.fName, decl);
            decl.NamespaceItem = this;
        }

        public virtual void AddGlobalAttributeGroupDecl(XSAttributeGroupDecl decl, string location)
        {
            fGlobalAttrGrpDeclsExt.Put(((location!=null) ? location : "") + "," + decl.fName, decl);
            if (decl.NamespaceItem == null) {
                decl.NamespaceItem = this;
            }
        }

        /// <summary>register one global element</summary>
        public virtual void AddGlobalElementDeclAll(XSElementDecl decl)
        {
            if (fAllGlobalElemDecls.Get(decl) == null) {
                fAllGlobalElemDecls.Put(decl, decl);
                // if there is a substitution group affiliation, store in an array,
                // for further constraint checking: UPA, PD, EDC
                if (decl.fSubGroup != null) {
                   if (fSubGroupCount == fSubGroups.Length)
                        fSubGroups = Resize(fSubGroups, fSubGroupCount+INC_SIZE);
                    fSubGroups[fSubGroupCount++] = decl;
                }
            }
        }

        public virtual void AddGlobalElementDecl(XSElementDecl decl)
        {
            fGlobalElemDecls.Put(decl.fName, decl);
            decl.NamespaceItem = this;
        }

        public virtual void AddGlobalElementDecl(XSElementDecl decl, string location)
        {
            fGlobalElemDeclsExt.Put(((location != null) ? location : "") + "," + decl.fName, decl);
            if (decl.NamespaceItem == null) {
                decl.NamespaceItem = this;
            }
        }

        /// <summary>register one global group</summary>
        public virtual void AddGlobalGroupDecl(XSGroupDecl decl)
        {
            fGlobalGroupDecls.Put(decl.fName, decl);
            decl.NamespaceItem = this;
        }

        public virtual void AddGlobalGroupDecl(XSGroupDecl decl, string location)
        {
            fGlobalGroupDeclsExt.Put(((location!=null) ? location : "") + "," + decl.fName, decl);
            if (decl.NamespaceItem == null) {
                decl.NamespaceItem = this;
            }
        }

        /// <summary>register one global notation</summary>
        public virtual void AddGlobalNotationDecl(XSNotationDecl decl)
        {
            fGlobalNotationDecls.Put(decl.fName, decl);
            decl.NamespaceItem = this;
        }

        public virtual void AddGlobalNotationDecl(XSNotationDecl decl, string location)
        {
            fGlobalNotationDeclsExt.Put(((location!=null) ? location : "") + "," +decl.fName, decl);
            if (decl.NamespaceItem == null) {
                decl.NamespaceItem = this;
            }
        }

        /// <summary>register one global type</summary>
        public virtual void AddGlobalTypeDecl(XSTypeDefinition decl)
        {
            fGlobalTypeDecls.Put(decl.Name, decl);
            if (decl is XSComplexTypeDecl) {
                ((XSComplexTypeDecl) decl).NamespaceItem = this;
            }
            else if (decl is XSSimpleTypeDecl) {
                ((XSSimpleTypeDecl) decl).NamespaceItem = this;
            }
        }

        public virtual void AddGlobalTypeDecl(XSTypeDefinition decl, string location)
        {
            fGlobalTypeDeclsExt.Put(((location!=null) ? location : "") + "," + decl.Name, decl);
            if (decl.NamespaceItem == null) {
                if (decl is XSComplexTypeDecl) {
                    ((XSComplexTypeDecl) decl).NamespaceItem = this;
                }
                else if (decl is XSSimpleTypeDecl) {
                    ((XSSimpleTypeDecl) decl).NamespaceItem = this;
                }
            }
        }

        /// <summary>register one global complex type</summary>
        public virtual void AddGlobalComplexTypeDecl(XSComplexTypeDecl decl)
        {
            fGlobalTypeDecls.Put(decl.Name, decl);
            decl.NamespaceItem = this;
        }

        public virtual void AddGlobalComplexTypeDecl(XSComplexTypeDecl decl, string location)
        {
            fGlobalTypeDeclsExt.Put(((location!=null) ? location : "") + "," + decl.Name, decl);
            if (decl.NamespaceItem == null) {
                decl.NamespaceItem = this;
            }
        }

        /// <summary>register one global simple type</summary>
        public virtual void AddGlobalSimpleTypeDecl(XSSimpleType decl)
        {
            fGlobalTypeDecls.Put(decl.Name, decl);
            if (decl is XSSimpleTypeDecl) {
                ((XSSimpleTypeDecl) decl).NamespaceItem = this;
            }
        }

        public virtual void AddGlobalSimpleTypeDecl(XSSimpleType decl, string location)
        {
            fGlobalTypeDeclsExt.Put(((location != null) ? location : "") + "," + decl.Name, decl);
            if (decl.NamespaceItem == null && decl is XSSimpleTypeDecl) {
                ((XSSimpleTypeDecl) decl).NamespaceItem = this;
            }
        }

        /// <summary>register one identity constraint</summary>
        public void AddIDConstraintDecl(XSElementDecl elmDecl, IdentityConstraint decl)
        {
            elmDecl.AddIDConstraint(decl);
            fGlobalIDConstraintDecls.Put(decl.IdentityConstraintName, decl);
        }

        public void AddIDConstraintDecl(XSElementDecl elmDecl, IdentityConstraint decl, string location)
        {
            fGlobalIDConstraintDeclsExt.Put(((location != null) ? location : "") + "," + decl.IdentityConstraintName, decl);
        }

        /// <summary>register one type alternative</summary>
        public void AddTypeAlternative(XSElementDecl elmDecl, XSTypeAlternativeImpl typeAlt)
        {
            elmDecl.AddTypeAlternative(typeAlt);
        }

        /// <summary>get one global attribute</summary>
        public XSAttributeDecl GetGlobalAttributeDecl(string declName)
        {
            return(XSAttributeDecl)fGlobalAttrDecls.Get(declName);
        }

        public XSAttributeDecl GetGlobalAttributeDecl(string declName, string location)
        {
            return(XSAttributeDecl)fGlobalAttrDeclsExt.Get(((location != null) ? location : "") + "," + declName);
        }

        /// <summary>get one global attribute group</summary>
        public XSAttributeGroupDecl GetGlobalAttributeGroupDecl(string declName)
        {
            return(XSAttributeGroupDecl)fGlobalAttrGrpDecls.Get(declName);
        }

        public XSAttributeGroupDecl GetGlobalAttributeGroupDecl(string declName, string location)
        {
            return(XSAttributeGroupDecl)fGlobalAttrGrpDeclsExt.Get(((location != null) ? location : "") + "," + declName);
        }

        /// <summary>get one global element</summary>
        public XSElementDecl GetGlobalElementDecl(string declName)
        {
            return(XSElementDecl)fGlobalElemDecls.Get(declName);
        }

        public XSElementDecl GetGlobalElementDecl(string declName, string location)
        {
            return(XSElementDecl)fGlobalElemDeclsExt.Get(((location != null) ? location : "") + "," + declName);
        }

        /// <summary>get one global group</summary>
        public XSGroupDecl GetGlobalGroupDecl(string declName)
        {
            return(XSGroupDecl)fGlobalGroupDecls.Get(declName);
        }

        public XSGroupDecl GetGlobalGroupDecl(string declName, string location)
        {
            return(XSGroupDecl)fGlobalGroupDeclsExt.Get(((location != null) ? location : "") + "," + declName);
        }

        /// <summary>get one global notation</summary>
        public XSNotationDecl GetGlobalNotationDecl(string declName)
        {
            return(XSNotationDecl)fGlobalNotationDecls.Get(declName);
        }

        public XSNotationDecl GetGlobalNotationDecl(string declName, string location)
        {
            return(XSNotationDecl)fGlobalNotationDeclsExt.Get(((location != null) ? location : "") + "," + declName);
        }

        /// <summary>get one global type</summary>
        public XSTypeDefinition GetGlobalTypeDecl(string declName)
        {
            return(XSTypeDefinition)fGlobalTypeDecls.Get(declName);
        }

        public XSTypeDefinition GetGlobalTypeDecl(string declName, string location)
        {
            return(XSTypeDefinition)fGlobalTypeDeclsExt.Get(((location != null) ? location : "") + "," + declName);
        }

        /// <summary>get one identity constraint</summary>
        public IdentityConstraint GetIDConstraintDecl(string declName)
        {
            return(IdentityConstraint)fGlobalIDConstraintDecls.Get(declName);
        }

        public IdentityConstraint GetIDConstraintDecl(string declName, string location)
        {
            return(IdentityConstraint)fGlobalIDConstraintDeclsExt.Get(((location != null) ? location : "") + "," + declName);
        }

        /// <summary>get one identity constraint</summary>
        public bool HasIDConstraints()
        {
            return fGlobalIDConstraintDecls.Length > 0;
        }

        // array to store complex type decls
        private const int INITIAL_SIZE = 16;

        private const int INC_SIZE = 16;

        private int fCTCount = 0;

        private XSComplexTypeDecl[] fComplexTypeDecls = new XSComplexTypeDecl[INITIAL_SIZE];

        private SimpleLocator[] fCTLocators = new SimpleLocator[INITIAL_SIZE];

        // an array to store groups being redefined by restriction
        // even-numbered elements are the derived groups, odd-numbered ones their bases
        private const int REDEFINED_GROUP_INIT_SIZE = 2;

        private int fRGCount = 0;

        private XSGroupDecl[] fRedefinedGroupDecls = new XSGroupDecl[REDEFINED_GROUP_INIT_SIZE];

        private SimpleLocator[] fRGLocators = new SimpleLocator[REDEFINED_GROUP_INIT_SIZE/2];

        // a flag to indicate whether we have checked the 3 constraints on this
        // grammar.
        internal bool fFullChecked = false;

        /// <summary>add one complex type decl: for later constraint checking</summary>
        public virtual void AddComplexTypeDecl(XSComplexTypeDecl decl, SimpleLocator locator)
        {
            if (fCTCount == fComplexTypeDecls.Length) {
                fComplexTypeDecls = Resize(fComplexTypeDecls, fCTCount+INC_SIZE);
                fCTLocators = Resize(fCTLocators, fCTCount+INC_SIZE);
            }
            fCTLocators[fCTCount] = locator;
            fComplexTypeDecls[fCTCount++] = decl;
        }

        /// <summary>add a group redefined by restriction: for later constraint checking</summary>
        public virtual void AddRedefinedGroupDecl(XSGroupDecl derived, XSGroupDecl @base, SimpleLocator locator)
        {
            if (fRGCount == fRedefinedGroupDecls.Length) {
                // double array size each time.
                fRedefinedGroupDecls = Resize(fRedefinedGroupDecls, fRGCount << 1);
                fRGLocators = Resize(fRGLocators, fRGCount);
            }
            fRGLocators[fRGCount/2] = locator;
            fRedefinedGroupDecls[fRGCount++] = derived;
            fRedefinedGroupDecls[fRGCount++] = @base;
        }

        /// <summary>get all complex type decls: for later constraint checking</summary>
        internal XSComplexTypeDecl[] UncheckedComplexTypeDecls
        {
            get
            {
                if (fCTCount < fComplexTypeDecls.Length) {
                    fComplexTypeDecls = Resize(fComplexTypeDecls, fCTCount);
                    fCTLocators = Resize(fCTLocators, fCTCount);
                }
                return fComplexTypeDecls;
            }
        }

        /// <summary>get the error locator of all complex type decls</summary>
        internal SimpleLocator[] UncheckedCTLocators
        {
            get
            {
                if (fCTCount < fCTLocators.Length) {
                    fComplexTypeDecls = Resize(fComplexTypeDecls, fCTCount);
                    fCTLocators = Resize(fCTLocators, fCTCount);
                }
                return fCTLocators;
            }
        }

        /// <summary>get all redefined groups: for later constraint checking</summary>
        internal XSGroupDecl[] RedefinedGroupDecls
        {
            get
            {
                if (fRGCount < fRedefinedGroupDecls.Length) {
                    fRedefinedGroupDecls = Resize(fRedefinedGroupDecls, fRGCount);
                    fRGLocators = Resize(fRGLocators, fRGCount/2);
                }
                return fRedefinedGroupDecls;
            }
        }

        /// <summary>get the error locator of all redefined groups</summary>
        internal SimpleLocator[] RGLocators
        {
            get
            {
                if (fRGCount < fRedefinedGroupDecls.Length) {
                    fRedefinedGroupDecls = Resize(fRedefinedGroupDecls, fRGCount);
                    fRGLocators = Resize(fRGLocators, fRGCount/2);
                }
                return fRGLocators;
            }
        }

        /// <summary>
        /// after the first-round checking, some types don't need to be checked
        /// against UPA again. here we trim the array to the proper size.
        /// </summary>
        internal void SetUncheckedTypeNum(int newSize)
        {
            fCTCount = newSize;
            fComplexTypeDecls = Resize(fComplexTypeDecls, fCTCount);
            fCTLocators = Resize(fCTLocators, fCTCount);
        }

        // used to store all substitution group information declared in
        // this namespace
        private int fSubGroupCount = 0;

        private XSElementDecl[] fSubGroups = new XSElementDecl[INITIAL_SIZE];

        /// <summary>get all substitution group information: for the 3 constraint checking</summary>
        internal XSElementDecl[] SubstitutionGroups
        {
            get
            {
                if (fSubGroupCount < fSubGroups.Length)
                    fSubGroups = Resize(fSubGroups, fSubGroupCount);
                return fSubGroups;
            }
        }

        // anyType and anySimpleType: because there are so many places where
        // we need direct access to these two types
        private static readonly XSComplexTypeDecl fAnyType = new XSAnyType();

        private static readonly XSComplexTypeDecl fAnyTypeExtended = new XSAnyTypeExtended();

        private static readonly XSComplexTypeDecl fAnyType11 = new XS11AnyType();

        public static XSComplexTypeDecl GetXSAnyType(short schemaVersion)
        {
            if (schemaVersion == Constants.SCHEMA_VERSION_1_0) {
                return fAnyType;
            }
            else if (schemaVersion == Constants.SCHEMA_VERSION_1_1) {
                return fAnyType11;
            }
            return fAnyTypeExtended;
        }

        public static bool IsAnyType(XSTypeDefinition type)
        {
            return type == fAnyType || type == fAnyType11 || type == fAnyTypeExtended;
        }

        public class XSAnyType : XSComplexTypeDecl
        {
            public XSAnyType()
            {
                fName = SchemaSymbols.ATTVAL_ANYTYPE;
                base.fTargetNamespace = SchemaSymbols.URI_SCHEMAFORSCHEMA;
                fBaseType = this;
                fDerivedBy = XSConstants.DERIVATION_RESTRICTION;
                fContentType = XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED;

                fParticle = CreateParticle();
                fAttrGrp = CreateAttrGrp();
            }

            // overridden methods
            public virtual void SetValues(string name, string targetNamespace, XSTypeDefinition baseType, short derivedBy, short schemaFinal, short block, short contentType, bool isAbstract, XSAttributeGroupDecl attrGrp, XSSimpleType simpleType, XSParticleDecl particle)
            {
                // don't allow this.
            }

            // PORT: overrides the setter of the base property Name.
            public override string Name
            {
                set
                {
                    // don't allow this.
                }
            }

            public override void SetIsAbstractType()
            {
                // null implementation
            }

            public override void SetContainsTypeID()
            {
                // null implementation
            }

            public override void SetIsAnonymous()
            {
                // null implementation
            }

            public override void Reset()
            {
                // null implementation
            }

            public override XSObjectList Annotations
            {
                get
                {
                    return XSObjectListImpl.EMPTY_LIST;
                }
            }

            public override XSNamespaceItem NamespaceItem
            {
                get
                {
                    return SG_SchemaNS;
                }
            }

            private XSAttributeGroupDecl CreateAttrGrp()
            {
                XSWildcardDecl wildcard = new XSWildcardDecl();
                wildcard.fProcessContents = XSWildcardConstants.PC_LAX;
                XSAttributeGroupDecl attrGrp = new XSAttributeGroupDecl();
                attrGrp.fAttributeWC = wildcard;
                return attrGrp;
            }

            private XSParticleDecl CreateParticle()
            {
                // the wildcard used in anyType (content and attribute)
                // the spec will change strict to skip for anyType
                XSWildcardDecl wildcard = new XSWildcardDecl();
                wildcard.fProcessContents = XSWildcardConstants.PC_LAX;
                // the particle for the content wildcard
                XSParticleDecl particleW = new XSParticleDecl();
                particleW.fMinOccurs = 0;
                particleW.fMaxOccurs = SchemaSymbols.OCCURRENCE_UNBOUNDED;
                particleW.fType = XSParticleDecl.PARTICLE_WILDCARD;
                particleW.fValue = wildcard;
                // the model group of a sequence of the above particle
                XSModelGroupImpl group = new XSModelGroupImpl();
                group.fCompositor = XSModelGroupImpl.MODELGROUP_SEQUENCE;
                group.fParticleCount = 1;
                group.fParticles = new XSParticleDecl[1];
                group.fParticles[0] = particleW;
                // the content of anyType: particle of the above model group
                XSParticleDecl particleG = new XSParticleDecl();
                particleG.fType = XSParticleDecl.PARTICLE_MODELGROUP;
                particleG.fValue = group;

                return particleG;
            }
        }

        private class XS11AnyType : XSAnyType
        {
            public override XSNamespaceItem NamespaceItem
            {
                get
                {
                    return SG_Schema11NS;
                }
            }
        }

        private class XSAnyTypeExtended : XSAnyType
        {
            public override XSNamespaceItem NamespaceItem
            {
                get
                {
                    return SG_SchemaNSExtended;
                }
            }
        }

        private class BuiltinAttrDecl : XSAttributeDecl
        {
            public BuiltinAttrDecl(string name, string tns, XSSimpleType type, short scope)
            {
                fName = name;
                base.fTargetNamespace = tns;
                fType = type;
                fScope = scope;
            }

            public virtual void SetValues(string name, string targetNamespace, XSSimpleType simpleType, short constraintType, short scope, ValidatedInfo valInfo, XSComplexTypeDecl enclosingCT)
            {
                // ignore this call.
            }

            public override void Reset()
            {
                // also ignore this call.
            }

            public override XSAnnotation Annotation
            {
                get
                {
                    return null;
                }
            }

            public override XSNamespaceItem NamespaceItem
            {
                get
                {
                    return SG_XSI;
                }
            }
        }

        // class BuiltinAttrDecl
        
        // the grammars to hold components of the schema namespace
        private static readonly BuiltinSchemaGrammar SG_SchemaNS = new BuiltinSchemaGrammar(GRAMMAR_XS, Constants.SCHEMA_VERSION_1_0);

        private static readonly BuiltinSchemaGrammar SG_SchemaNSExtended = new BuiltinSchemaGrammar(GRAMMAR_XS, Constants.SCHEMA_VERSION_1_0_EXTENDED);

        private static readonly BuiltinSchemaGrammar SG_Schema11NS = new BuiltinSchemaGrammar(GRAMMAR_XS, Constants.SCHEMA_VERSION_1_1);

        public static readonly XSSimpleType fAnySimpleType = (XSSimpleType)SG_SchemaNS.GetGlobalTypeDecl(SchemaSymbols.ATTVAL_ANYSIMPLETYPE);

        public static readonly XSSimpleType fAnyAtomicType = (XSSimpleType)SG_Schema11NS.GetGlobalTypeDecl(SchemaSymbols.ATTVAL_ANYATOMICTYPE);

        // the grammars to hold components of the schema-instance namespace
        public static readonly BuiltinSchemaGrammar SG_XSI = new BuiltinSchemaGrammar(GRAMMAR_XSI, Constants.SCHEMA_VERSION_1_0);

        private static readonly BuiltinSchemaGrammar SG_XSI11 = new BuiltinSchemaGrammar(GRAMMAR_XSI, Constants.SCHEMA_VERSION_1_1);

        public static SchemaGrammar GetS4SGrammar(short schemaVersion)
        {
            if (schemaVersion == Constants.SCHEMA_VERSION_1_0) {
                return SG_SchemaNS;
            }
            else if (schemaVersion == Constants.SCHEMA_VERSION_1_1) {
                return SG_Schema11NS;
            }

            return SG_SchemaNSExtended;
        }

        public static SchemaGrammar GetXSIGrammar(short schemaVersion)
        {
            if (schemaVersion == Constants.SCHEMA_VERSION_1_1) {
                return SG_XSI11;
            }

            return SG_XSI;
        }

        internal static XSComplexTypeDecl[] Resize(XSComplexTypeDecl[] oldArray, int newSize)
        {
            XSComplexTypeDecl[] newArray = new XSComplexTypeDecl[newSize];
            Array.Copy(oldArray, 0, newArray, 0, Math.Min(oldArray.Length, newSize));
            return newArray;
        }

        internal static XSGroupDecl[] Resize(XSGroupDecl[] oldArray, int newSize)
        {
            XSGroupDecl[] newArray = new XSGroupDecl[newSize];
            Array.Copy(oldArray, 0, newArray, 0, Math.Min(oldArray.Length, newSize));
            return newArray;
        }

        internal static XSElementDecl[] Resize(XSElementDecl[] oldArray, int newSize)
        {
            XSElementDecl[] newArray = new XSElementDecl[newSize];
            Array.Copy(oldArray, 0, newArray, 0, Math.Min(oldArray.Length, newSize));
            return newArray;
        }

        internal static SimpleLocator[] Resize(SimpleLocator[] oldArray, int newSize)
        {
            SimpleLocator[] newArray = new SimpleLocator[newSize];
            Array.Copy(oldArray, 0, newArray, 0, Math.Min(oldArray.Length, newSize));
            return newArray;
        }

        // XSNamespaceItem methods
        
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

        // store a certain kind of components from all namespaces
        private XSNamedMap[] fComponents = null;

        private ObjectList[] fComponentsExt = null;

        // store the documents and their locations contributing to this namespace
        // REVISIT: use StringList and XSObjectList for there fields.
        private List<object> fDocuments = null;

        private List<string> fLocations = null;

        [MethodImpl(MethodImplOptions.Synchronized)]
        public virtual void AddDocument(object document, string location)
        {
            if (fDocuments == null) {
                fDocuments = new();
                fLocations = new();
            }
            fDocuments.Add(document);
            fLocations.Add(location);
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public virtual void RemoveDocument(int index)
        {
            if (fDocuments != null &&
                index >= 0 &&
                index < fDocuments.Count) {
                fDocuments.RemoveAt(index);
                fLocations.RemoveAt(index);
            }
        }

        /// <summary>[schema namespace]</summary>
        /// <returns>The target namespace of this item.</returns>
        public virtual string SchemaNamespace
        {
            get
            {
                return fTargetNamespace;
            }
        }

        // annotation support
        internal virtual DOMParser DOMParser
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                if (fDOMParser != null) {
                    DOMParser parser2 = (DOMParser) fDOMParser.Get();
                    if (parser2 != null) {
                        return parser2;
                    }
                }
                // REVISIT:  when schema handles XML 1.1, will need to
                // revisit this (and the practice of not prepending an XML decl to the annotation string
                // Use a symbol table dedicated to the annotation parser so parsing
                // annotations cannot mutate the grammar's symbol table concurrently.
                XML11Configuration config = new XML11Configuration(new SymbolTable());
                // note that this should never produce errors or require
                // entity resolution, so just a barebones configuration with
                // a couple of feature  set will do fine
                config.SetFeature(Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE, true);
                config.SetFeature(Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE, false);

                DOMParser parser = new DOMParser(config);
                try {
                    parser.SetFeature(Constants.XERCES_FEATURE_PREFIX + Constants.DEFER_NODE_EXPANSION_FEATURE, false);
                }
                catch (SAXException) {}
                fDOMParser = new(parser);
                return parser;
            }
        }

        internal virtual SAXParser SAXParser
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                if (fSAXParser != null) {
                    SAXParser parser1 = (SAXParser) fSAXParser.Get();
                    if (parser1 != null) {
                        return parser1;
                    }
                }
                // REVISIT:  when schema handles XML 1.1, will need to
                // revisit this (and the practice of not prepending an XML decl to the annotation string
                // Use a symbol table dedicated to the annotation parser so parsing
                // annotations cannot mutate the grammar's symbol table concurrently.
                XML11Configuration config = new XML11Configuration(new SymbolTable());
                // note that this should never produce errors or require
                // entity resolution, so just a barebones configuration with
                // a couple of feature  set will do fine
                config.SetFeature(Constants.SAX_FEATURE_PREFIX + Constants.NAMESPACES_FEATURE, true);
                config.SetFeature(Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE, false);
                SAXParser parser = new SAXParser(config);
                fSAXParser = new(parser);
                return parser;
            }
        }

        /// <summary>
        /// [schema components]: a list of top-level components, i.e. element
        /// declarations, attribute declarations, etc.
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
        /// A list of top-level definition of the specified type in
        ///   <c>objectType</c> or an empty <c>XSNamedMap</c> if no
        ///   such definitions exist.
        /// </returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public virtual XSNamedMap GetComponents(short objectType)
        {
            if (objectType <= 0 || objectType > MAX_COMP_IDX ||
                !GLOBAL_COMP[objectType]) {
                return XSNamedMapImpl.EMPTY_MAP;
            }

            if (fComponents == null)
                fComponents = new XSNamedMap[MAX_COMP_IDX+1];

            // get the hashtable for this type of components
            if (fComponents[objectType] == null) {
                SymbolHash table = null;
                switch (objectType) {
                case XSConstants.TYPE_DEFINITION:
                case XSTypeDefinitionConstants.COMPLEX_TYPE:
                case XSTypeDefinitionConstants.SIMPLE_TYPE:
                    table = fGlobalTypeDecls;
                    break;
                case XSConstants.ATTRIBUTE_DECLARATION:
                    table = fGlobalAttrDecls;
                    break;
                case XSConstants.ELEMENT_DECLARATION:
                    table = fGlobalElemDecls;
                    break;
                case XSConstants.ATTRIBUTE_GROUP:
                    table = fGlobalAttrGrpDecls;
                    break;
                case XSConstants.MODEL_GROUP_DEFINITION:
                    table = fGlobalGroupDecls;
                    break;
                case XSConstants.NOTATION_DECLARATION:
                    table = fGlobalNotationDecls;
                    break;
                case XSConstants.IDENTITY_CONSTRAINT:
                    table = this.fGlobalIDConstraintDecls;
                    break;
                }

                // for complex/simple types, create a special implementation,
                // which take specific types out of the hash table
                if (objectType == XSTypeDefinitionConstants.COMPLEX_TYPE ||
                    objectType == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                    fComponents[objectType] = new XSNamedMap4Types(fTargetNamespace, table, objectType);
                }
                else {
                    fComponents[objectType] = new XSNamedMapImpl(fTargetNamespace, table);
                }
            }

            return fComponents[objectType];
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public virtual ObjectList GetComponentsExt(short objectType)
        {
            if (objectType <= 0 || objectType > MAX_COMP_IDX ||
                !GLOBAL_COMP[objectType]) {
                return ObjectListImpl.EMPTY_LIST;
            }

            if (fComponentsExt == null)
                fComponentsExt = new ObjectList[MAX_COMP_IDX+1];

            // get the hashtable for this type of components
            if (fComponentsExt[objectType] == null) {
                SymbolHash table = null;
                switch (objectType) {
                case XSConstants.TYPE_DEFINITION:
                case XSTypeDefinitionConstants.COMPLEX_TYPE:
                case XSTypeDefinitionConstants.SIMPLE_TYPE:
                    table = fGlobalTypeDeclsExt;
                    break;
                case XSConstants.ATTRIBUTE_DECLARATION:
                    table = fGlobalAttrDeclsExt;
                    break;
                case XSConstants.ELEMENT_DECLARATION:
                    table = fGlobalElemDeclsExt;
                    break;
                case XSConstants.ATTRIBUTE_GROUP:
                    table = fGlobalAttrGrpDeclsExt;
                    break;
                case XSConstants.MODEL_GROUP_DEFINITION:
                    table = fGlobalGroupDeclsExt;
                    break;
                case XSConstants.NOTATION_DECLARATION:
                    table = fGlobalNotationDeclsExt;
                    break;
                case XSConstants.IDENTITY_CONSTRAINT:
                    table = this.fGlobalIDConstraintDeclsExt;
                    break;
                }

                object[] entries = table.Entries;
                fComponentsExt[objectType] = new ObjectListImpl(entries, entries.Length);
            }

            return fComponentsExt[objectType];
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public virtual void ResetComponents()
        {
            fComponents = null;
            fComponentsExt = null;
        }

        /// <summary>
        /// Convenience method. Returns a top-level simple or complex type
        /// definition.
        /// </summary>
        /// <param name="name">The name of the definition.</param>
        /// <returns>
        /// An <c>XSTypeDefinition</c> or null if such definition
        ///   does not exist.
        /// </returns>
        public virtual XSTypeDefinition GetTypeDefinition(string name)
        {
            return GetGlobalTypeDecl(name);
        }

        /// <summary>Convenience method. Returns a top-level attribute declaration.</summary>
        /// <param name="name">The name of the declaration.</param>
        /// <returns>
        /// A top-level attribute declaration or null if such declaration
        ///   does not exist.
        /// </returns>
        public virtual XSAttributeDeclaration GetAttributeDeclaration(string name)
        {
            return GetGlobalAttributeDecl(name);
        }

        /// <summary>Convenience method. Returns a top-level element declaration.</summary>
        /// <param name="name">The name of the declaration.</param>
        /// <returns>
        /// A top-level element declaration or null if such declaration
        ///   does not exist.
        /// </returns>
        public virtual XSElementDeclaration GetElementDeclaration(string name)
        {
            return GetGlobalElementDecl(name);
        }

        /// <summary>Convenience method. Returns a top-level attribute group definition.</summary>
        /// <param name="name">The name of the definition.</param>
        /// <returns>
        /// A top-level attribute group definition or null if such
        ///   definition does not exist.
        /// </returns>
        public virtual XSAttributeGroupDefinition GetAttributeGroup(string name)
        {
            return GetGlobalAttributeGroupDecl(name);
        }

        /// <summary>Convenience method. Returns a top-level model group definition.</summary>
        /// <param name="name">The name of the definition.</param>
        /// <returns>
        /// A top-level model group definition definition or null if such
        ///         definition does not exist.
        /// </returns>
        public virtual XSModelGroupDefinition GetModelGroupDefinition(string name)
        {
            return GetGlobalGroupDecl(name);
        }

        /// <summary>Convenience method. Returns a top-level notation declaration.</summary>
        /// <param name="name">The name of the declaration.</param>
        /// <returns>
        /// A top-level notation declaration or null if such declaration
        ///         does not exist.
        /// </returns>
        public virtual XSNotationDeclaration GetNotationDeclaration(string name)
        {
            return GetGlobalNotationDecl(name);
        }

        public virtual XSIDCDefinition GetIDCDefinition(string name)
        {
            return GetIDConstraintDecl(name);
        }

        /// <summary>[document location]</summary>
        /// <returns>a list of document information item</returns>
        public virtual StringList DocumentLocations
        {
            get
            {
                return new StringListImpl(fLocations);
            }
        }

        /// <summary>
        /// Return an <c>XSModel</c> that represents components in this schema
        /// grammar.
        /// </summary>
        /// <returns>an <c>XSModel</c> representing this schema grammar</returns>
        public virtual XSModel ToXSModel()
        {
            return new XSModelImpl(new SchemaGrammar[]{this});
        }

        public virtual XSModel ToXSModel(XSGrammar[] grammars)
        {
            if (grammars == null || grammars.Length == 0)
                return ToXSModel();

            int len = grammars.Length;
            bool hasSelf = false;
            for (int i = 0; i < len; i++) {
                if (grammars[i] == this) {
                    hasSelf = true;
                    break;
                }
            }

            SchemaGrammar[] gs = new SchemaGrammar[hasSelf ? len : len+1];
            for (int i = 0; i < len; i++)
                gs[i] = (SchemaGrammar)grammars[i];
            if (!hasSelf)
                gs[len] = this;
            return new XSModelImpl(gs);
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSNamespaceItem.Annotations"/>
        public virtual XSObjectList Annotations
        {
            get
            {
                if (fNumAnnotations == 0) {
                    return XSObjectListImpl.EMPTY_LIST;
                }
                return new XSObjectListImpl(fAnnotations, fNumAnnotations);
            }
        }

        public virtual void AddAnnotation(XSAnnotationImpl annotation)
        {
            if (annotation == null) {
                return;
            }
            if (fAnnotations == null) {
                fAnnotations = new XSAnnotationImpl[2];
            }
            else if (fNumAnnotations == fAnnotations.Length) {
                XSAnnotationImpl[] newArray = new XSAnnotationImpl[fNumAnnotations << 1];
                Array.Copy(fAnnotations, 0, newArray, 0, fNumAnnotations);
                fAnnotations = newArray;
            }
            fAnnotations[fNumAnnotations++] = annotation;
        }

        public virtual bool IsImmutable
        {
            get
            {
                return fIsImmutable;
            }
            set
            {
                fIsImmutable = value;
            }
        }
    }
}
