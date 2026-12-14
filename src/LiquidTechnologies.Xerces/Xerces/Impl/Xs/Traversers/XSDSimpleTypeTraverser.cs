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
// (org/apache/xerces/impl/xs/traversers/XSDSimpleTypeTraverser.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// The simple type definition schema component traverser.
    ///
    /// <simpleType
    ///   final = (#all | (list | union | restriction))
    ///   id = ID
    ///   name = NCName
    ///   {any attributes with non-schema namespace . . .}>
    ///   Content: (annotation?, (restriction | list | union))
    /// </simpleType>
    ///
    /// <restriction
    ///   base = QName
    ///   id = ID
    ///   {any attributes with non-schema namespace . . .}>
    ///   Content: (annotation?, (simpleType?, (minExclusive | minInclusive | maxExclusive | maxInclusive | totalDigits | fractionDigits | length | minLength | maxLength | enumeration | whiteSpace | pattern)*))
    /// </restriction>
    ///
    /// <list
    ///   id = ID
    ///   itemType = QName
    ///   {any attributes with non-schema namespace . . .}>
    ///   Content: (annotation?, (simpleType?))
    /// </list>
    ///
    /// <union
    ///   id = ID
    ///   memberTypes = List of QName
    ///   {any attributes with non-schema namespace . . .}>
    ///   Content: (annotation?, (simpleType*))
    /// </union>
    /// </summary>
    internal class XSDSimpleTypeTraverser : XSDAbstractTraverser
    {
        // whether the type being parsed is a S4S built-in type.
        private bool fIsBuiltIn = false;

        internal XSDSimpleTypeTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        //return qualified name of simpleType or empty string if error occurred
        internal virtual XSSimpleType TraverseGlobal(Element elmNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // General Attribute Checking
            object[] attrValues = fAttrChecker.CheckAttributes(elmNode, true, schemaDoc);
            string nameAtt = (string)attrValues[XSAttributeChecker.ATTIDX_NAME];
            if (nameAtt == null) {
                attrValues[XSAttributeChecker.ATTIDX_NAME] = NO_NAME;
            }
            XSSimpleType type = TraverseSimpleTypeDecl(elmNode, attrValues, schemaDoc, grammar);
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            // if it's a global type without a name, return null
            if (nameAtt == null) {
                ReportSchemaError("s4s-att-must-appear", new object[]{SchemaSymbols.ELT_SIMPLETYPE, SchemaSymbols.ATT_NAME}, elmNode);
                type = null;
            }

            // don't add global components without name to the grammar
            if (type != null) {
                if (DOMUtil.GetLocalName(DOMUtil.GetParent(elmNode)).Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal)) {
                    if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                        // XML Schema 1.1
                        // If parent is redefine, then we need to set the
                        // context of the redefined simple type
                        XSTypeDefinition baseType = type.BaseType;
                        if (baseType is XSSimpleTypeDecl) {
                            ((XSSimpleTypeDecl)baseType).Context = type;
                        }
                    }
                    grammar.AddGlobalSimpleTypeDecl(type);
                }

                if (grammar.GetGlobalTypeDecl(type.Name) == null) {
                    grammar.AddGlobalSimpleTypeDecl(type);
                }

                // also add it to extended map
                string loc = fSchemaHandler.SchemaDocument2SystemId(schemaDoc);
                XSTypeDefinition type2 = grammar.GetGlobalTypeDecl(type.Name, loc);
                if (type2 == null) {
                    grammar.AddGlobalSimpleTypeDecl(type, loc);
                }

                // handle duplicates
                if (fSchemaHandler.fTolerateDuplicates) {
                    if (type2 != null) {
                        if (type2 is XSSimpleType) {
                            type = (XSSimpleType) type2;
                        }
                    }
                    fSchemaHandler.AddGlobalTypeDecl(type);
                }
            }

            return type;
        }

        internal virtual XSSimpleType TraverseLocal(Element elmNode, XSDocumentInfo schemaDoc, SchemaGrammar grammar, XSObject context)
        {

            // General Attribute Checking
            object[] attrValues = fAttrChecker.CheckAttributes(elmNode, false, schemaDoc);
            string name = GenAnonTypeName(elmNode);
            XSSimpleType type = GetSimpleType(name, elmNode, attrValues, schemaDoc, grammar);
            if (type is XSSimpleTypeDecl) {
                ((XSSimpleTypeDecl)type).Anonymous = true;
                if (context != null && fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    ((XSSimpleTypeDecl)type).Context = context;
                }
            }
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);

            return type;
        }

        private XSSimpleType TraverseSimpleTypeDecl(Element simpleTypeDecl, object[] attrValues, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // get name and final values
            string name = (string)attrValues[XSAttributeChecker.ATTIDX_NAME];
            return GetSimpleType(name, simpleTypeDecl, attrValues, schemaDoc, grammar);
        }

        /*
        * Generate a name for an anonymous type
        */
        private string GenAnonTypeName(Element simpleTypeDecl)
        {

            // Generate a unique name for the anonymous type by concatenating together the
            // names of parent nodes
            // The name is quite good for debugging/error purposes, but we may want to
            // revisit how this is done for performance reasons (LM).
            StringBuilder typeName = new StringBuilder("#AnonType_");
            Element node = DOMUtil.GetParent(simpleTypeDecl);
            while (node != null && (node != DOMUtil.GetRoot(DOMUtil.GetDocument(node)))) {
                typeName.Append(node.GetAttribute(SchemaSymbols.ATT_NAME));
                node = DOMUtil.GetParent(node);
            }
            return typeName.ToString();
        }

        /// <param name="name"></param>
        /// <param name="simpleTypeDecl"></param>
        /// <param name="attrValues"></param>
        /// <param name="schemaDoc"></param>
        /// <param name="grammar"></param>
        /// <returns></returns>
        private XSSimpleType GetSimpleType(string name, Element simpleTypeDecl, object[] attrValues, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {
            XInt finalAttr = (XInt)attrValues[XSAttributeChecker.ATTIDX_FINAL];
            int finalProperty = finalAttr == null ? schemaDoc.fFinalDefault : finalAttr.IntValue();
            // annotation?,(list|restriction|union)
            Element child = DOMUtil.GetFirstChildElement(simpleTypeDecl);
            XSAnnotationImpl [] annotations = null;
            if (child != null && DOMUtil.GetLocalName(child).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                XSAnnotationImpl annotation = TraverseAnnotationDecl(child, attrValues, false, schemaDoc);
                if (annotation != null)
                    annotations = new XSAnnotationImpl [] {annotation};
                child = DOMUtil.GetNextSiblingElement(child);
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(simpleTypeDecl);
                if (text != null) {
                    XSAnnotationImpl annotation = TraverseSyntheticAnnotation(simpleTypeDecl, text, attrValues, false, schemaDoc);
                    annotations = new XSAnnotationImpl[] {annotation};
                }
            }
            // (list|restriction|union)
            if (child == null) {
                ReportSchemaError("s4s-elt-must-match.2", new object[]{SchemaSymbols.ELT_SIMPLETYPE, "(annotation?, (restriction | list | union))"}, simpleTypeDecl);
                return ErrorType(name, schemaDoc.fTargetNamespace, XSConstants.DERIVATION_RESTRICTION);
            }
            // derivation type: restriction/list/union
            string varietyProperty = DOMUtil.GetLocalName(child);
            short refType = XSConstants.DERIVATION_RESTRICTION;
            bool restriction = false, list = false, union = false;
            if (varietyProperty.Equals(SchemaSymbols.ELT_RESTRICTION, StringComparison.Ordinal)) {
                refType = XSConstants.DERIVATION_RESTRICTION;
                restriction = true;
            }
            else if (varietyProperty.Equals(SchemaSymbols.ELT_LIST, StringComparison.Ordinal)) {
                refType = XSConstants.DERIVATION_LIST;
                list = true;
            }
            else if (varietyProperty.Equals(SchemaSymbols.ELT_UNION, StringComparison.Ordinal)) {
                refType = XSConstants.DERIVATION_UNION;
                union = true;
            }
            else {
                ReportSchemaError("s4s-elt-must-match.1", new object[]{SchemaSymbols.ELT_SIMPLETYPE, "(annotation?, (restriction | list | union))", varietyProperty}, simpleTypeDecl);
                return ErrorType(name, schemaDoc.fTargetNamespace, XSConstants.DERIVATION_RESTRICTION);
            }
            // nothing should follow this element
            Element nextChild = DOMUtil.GetNextSiblingElement(child);
            if (nextChild != null) {
                ReportSchemaError("s4s-elt-must-match.1", new object[]{SchemaSymbols.ELT_SIMPLETYPE, "(annotation?, (restriction | list | union))", DOMUtil.GetLocalName(nextChild)}, nextChild);
            }
            // General Attribute Checking: get base/item/member types
            object[] contentAttrs = fAttrChecker.CheckAttributes(child, false, schemaDoc);
            QName baseTypeName = (QName)contentAttrs[restriction ?
                    XSAttributeChecker.ATTIDX_BASE :
                        XSAttributeChecker.ATTIDX_ITEMTYPE];
            ArrayList memberTypes = (ArrayList)contentAttrs[XSAttributeChecker.ATTIDX_MEMBERTYPES];
            //content = {annotation?,simpleType?...}
            Element content = DOMUtil.GetFirstChildElement(child);
            //check content (annotation?, ...)
            if (content != null && DOMUtil.GetLocalName(content).Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)) {
                XSAnnotationImpl annotation = TraverseAnnotationDecl(content, contentAttrs, false, schemaDoc);
                if (annotation != null ) {
                    if(annotations == null) {
                        annotations = new XSAnnotationImpl [] {annotation};
                    }
                    else {
                        XSAnnotationImpl [] tempArray = new XSAnnotationImpl[2];
                        tempArray[0] = annotations[0];
                        annotations = tempArray;
                        annotations[1] = annotation;
                    }
                }
                content = DOMUtil.GetNextSiblingElement(content);
            }
            else {
                string text = DOMUtil.GetSyntheticAnnotation(child);
                if (text != null) {
                    XSAnnotationImpl annotation = TraverseSyntheticAnnotation(child, text, contentAttrs, false, schemaDoc);
                    if (annotations == null) {
                        annotations = new XSAnnotationImpl [] {annotation};
                    }
                    else {
                        XSAnnotationImpl [] tempArray = new XSAnnotationImpl[2];
                        tempArray[0] = annotations[0];
                        annotations = tempArray;
                        annotations[1] = annotation;
                    }
                }
            }
            // get base type from "base" attribute
            XSSimpleType baseValidator = null;
            if ((restriction || list) && baseTypeName != null) {
                baseValidator = FindDTValidator(child, name, baseTypeName, refType, schemaDoc);
                // if its the built-in type, return null from here
                if (baseValidator == null && fIsBuiltIn) {
                    fIsBuiltIn = false;
                    return null;
                }
            }

            // get types from "memberTypes" attribute
            ArrayList dTValidators = null;
            XSSimpleType dv = null;
            XSObjectList dvs;
            if (union && memberTypes != null && memberTypes.Count > 0) {
                int size = memberTypes.Count;
                dTValidators = new ArrayList(size);
                // for each qname in the list
                for (int i = 0; i < size; i++) {
                    // get the type decl
                    dv = FindDTValidator(child, name, (QName)memberTypes[i],
                            XSConstants.DERIVATION_UNION, schemaDoc);
                    if (dv != null) {
                        // if it's a union, expand it
                        // In XML Schema 1.1, we do not expand
                        if (dv.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION &&
                                fSchemaHandler.fSchemaVersion < Constants.SCHEMA_VERSION_1_1) {
                            dvs = dv.MemberTypes;
                            for (int j = 0; j < dvs.Length; j++)
                                dTValidators.Add(dvs.Item(j));
                        } else {
                            dTValidators.Add(dv);
                        }
                    }
                }
            }

            // XML Schema 1.1
            //
            // Store local simple types, so we can set the proper context on them
            ArrayList localValidators = new ArrayList(2);

            // check if there is a child "simpleType"
            if (content != null && DOMUtil.GetLocalName(content).Equals(SchemaSymbols.ELT_SIMPLETYPE, StringComparison.Ordinal)) {
                if (restriction || list) {
                    // it's an error for both "base" and "simpleType" to appear
                    if (baseTypeName != null) {
                        ReportSchemaError(list ? "src-simple-type.3.a" : "src-simple-type.2.a", null, content);
                    }
                    if (baseValidator == null) {
                        // traverse this child to get the base type
                        baseValidator = TraverseLocal(content, schemaDoc, grammar, null);
                        if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1 &&
                                baseValidator is XSSimpleTypeDecl) {
                            localValidators.Add(baseValidator);
                        }

                    }
                    // get the next element
                    content = DOMUtil.GetNextSiblingElement(content);
                }
                else if (union) {
                    if (dTValidators == null) {
                        dTValidators = new ArrayList(2);
                    }
                    do {
                        // traverse this child to get the member type
                        dv = TraverseLocal(content, schemaDoc, grammar,null);
                        if (dv != null) {
                            // if it's a union, expand it (only in XML 1.0)
                            if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                                dTValidators.Add(dv);
                                if (dv is XSSimpleTypeDecl) {
                                    localValidators.Add(dv);
                                }
                            }
                            else {
                                if (dv.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                                    dvs = dv.MemberTypes;
                                    for (int j = 0; j < dvs.Length; j++) {
                                        dTValidators.Add(dvs.Item(j));
                                    }
                                }
                                else {
                                    dTValidators.Add(dv);
                                }
                            }
                        }
                        // get the next element
                        content = DOMUtil.GetNextSiblingElement(content);
                    } while (content != null && DOMUtil.GetLocalName(content).Equals(SchemaSymbols.ELT_SIMPLETYPE, StringComparison.Ordinal));
                }
            }
            else if ((restriction || list) && baseTypeName == null) {
                // it's an error if neither "base/itemType" nor "simpleType" appears
                ReportSchemaError(list ? "src-simple-type.3.b" : "src-simple-type.2.b", null, child);
            }
            else if (union && (memberTypes == null || memberTypes.Count == 0)) {
                // it's an error if "memberTypes" is empty and no "simpleType" appears
                ReportSchemaError("src-union-memberTypes-or-simpleTypes", null, child);
            }
            // error finding "base" or error traversing "simpleType".
            // don't need to report an error, since some error has been reported.
            if ((restriction || list) && baseValidator == null) {
                fAttrChecker.ReturnAttrArray(contentAttrs, schemaDoc);
                return ErrorType(name, schemaDoc.fTargetNamespace,
                        restriction ? XSConstants.DERIVATION_RESTRICTION : XSConstants.DERIVATION_LIST);
            }
            // error finding "memberTypes" or error traversing "simpleType".
            // don't need to report an error, since some error has been reported.
            if (union && (dTValidators == null || dTValidators.Count == 0)) {
                fAttrChecker.ReturnAttrArray(contentAttrs, schemaDoc);
                return ErrorType(name, schemaDoc.fTargetNamespace,
                        XSConstants.DERIVATION_UNION);
            }
            // item type of list types can't have list content
            if (list && IsListDatatype(baseValidator)) {
                ReportSchemaError("cos-st-restricts.2.1", new object[]{name, baseValidator.Name}, child);
                fAttrChecker.ReturnAttrArray(contentAttrs, schemaDoc);
                return ErrorType(name, schemaDoc.fTargetNamespace,
                        XSConstants.DERIVATION_LIST);
            }
            // create the simple type based on the "base" type
            XSSimpleType newDecl = null;
            if (restriction) {
                newDecl = fSchemaHandler.fDVFactory.CreateTypeRestriction(name, schemaDoc.fTargetNamespace, (short)finalProperty, baseValidator,
                        annotations == null? null : new XSObjectListImpl(annotations, annotations.Length));
            }
            else if (list) {
                newDecl = fSchemaHandler.fDVFactory.CreateTypeList(name, schemaDoc.fTargetNamespace, (short)finalProperty, baseValidator,
                        annotations == null? null : new XSObjectListImpl(annotations, annotations.Length));
            }
            else if (union) {
                XSSimpleType[] memberDecls = (XSSimpleType[]) dTValidators.ToArray(typeof(XSSimpleType));
                newDecl = fSchemaHandler.fDVFactory.CreateTypeUnion(name, schemaDoc.fTargetNamespace, (short)finalProperty, memberDecls,
                        annotations == null? null : new XSObjectListImpl(annotations, annotations.Length));
            }
            // now traverse facets, if it's derived by restriction
            if (restriction && content != null) {
                FacetInfo fi = TraverseFacets(content, newDecl, baseValidator, schemaDoc);
                content = fi.nodeAfterFacets;

                try {
                    fValidationState.SetNamespaceSupport(schemaDoc.fNamespaceSupport);
                    fValidationState.DatatypeXMLVersion = schemaDoc.fDatatypeXMLVersion;
                    newDecl.ApplyFacets(fi.facetdata, fi.fPresentFacets, fi.fFixedFacets, fValidationState);
                } catch (InvalidDatatypeFacetException ex) {
                    ReportSchemaError(ex.Key, ex.Args, child);
                    // Recreate the type, ignoring the facets
                    newDecl = fSchemaHandler.fDVFactory.CreateTypeRestriction(name, schemaDoc.fTargetNamespace, (short)finalProperty, baseValidator,
                            annotations == null? null : new XSObjectListImpl(annotations, annotations.Length));
                }
            }

            // XML Schema 1.1
            // Set context information
            int localValidatorsSize = localValidators.Count;
            for (int i=0; i<localValidatorsSize; i++) {
                ((XSSimpleTypeDecl)localValidators[i]).Context = newDecl;
            }

            // no element should appear after this point
            if (content != null) {
                if (restriction) {
                    if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                       ReportSchemaError("s4s-elt-must-match.1", new object[]{SchemaSymbols.ELT_RESTRICTION, "(annotation?, (simpleType?, (minExclusive | minInclusive | maxExclusive | maxInclusive | totalDigits | fractionDigits | length | minLength | maxLength | enumeration | whiteSpace | pattern | assertion | explicitTimezone)*))", DOMUtil.GetLocalName(content)}, content);
                    }
                    else {
                       ReportSchemaError("s4s-elt-must-match.1", new object[]{SchemaSymbols.ELT_RESTRICTION, "(annotation?, (simpleType?, (minExclusive | minInclusive | maxExclusive | maxInclusive | totalDigits | fractionDigits | length | minLength | maxLength | enumeration | whiteSpace | pattern)*))", DOMUtil.GetLocalName(content)}, content);
                    }
                }
                else if (list) {
                    ReportSchemaError("s4s-elt-must-match.1", new object[]{SchemaSymbols.ELT_LIST, "(annotation?, (simpleType?))", DOMUtil.GetLocalName(content)}, content);
                }
                else if (union) {
                    ReportSchemaError("s4s-elt-must-match.1", new object[]{SchemaSymbols.ELT_UNION, "(annotation?, (simpleType*))", DOMUtil.GetLocalName(content)}, content);
                }
            }
            fAttrChecker.ReturnAttrArray(contentAttrs, schemaDoc);
            // return the new type
            return newDecl;
        }

        //@param: elm - top element
        //@param: baseTypeStr - type (base/itemType/memberTypes)
        //@param: baseRefContext:  whether the caller is using this type as a base for restriction, union or list
        //return XSSimpleType available for the baseTypeStr, null if not found or disallowed.
        // also throws an error if the base type won't allow itself to be used in this context.
        // REVISIT: can this code be re-used?
        private XSSimpleType FindDTValidator(Element elm, string refName, QName baseTypeStr, short baseRefContext, XSDocumentInfo schemaDoc)
        {
            if (baseTypeStr == null)
                return null;

            XSTypeDefinition baseType = (XSTypeDefinition)fSchemaHandler.GetGlobalDecl(schemaDoc, XSDHandler.TYPEDECL_TYPE, baseTypeStr, elm);
            if (baseType == null) {
                return null;
            }
            if (baseType.TypeCategory != XSTypeDefinitionConstants.SIMPLE_TYPE) {
                ReportSchemaError("cos-st-restricts.1.1", new object[]{baseTypeStr.rawname, refName}, elm);
                return null;
            }

            // if it's a complex type, or if its restriction of anySimpleType
            // or anyAtomicType (XML Schema 1.1)
            if (baseType == SchemaGrammar.fAnySimpleType || baseType == SchemaGrammar.fAnyAtomicType) {
                if (baseRefContext == XSConstants.DERIVATION_RESTRICTION) {
                    // if the base type is anySimpleType and the current type is
                    // a S4S built-in type, return null. (not an error).
                    if (CheckBuiltIn(refName, schemaDoc.fTargetNamespace)) {
                        return null;
                    }
                    ReportSchemaError("cos-st-restricts.1.1", new object[]{baseTypeStr.rawname, refName}, elm);
                    return null;
                }
                else if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                    // itemType and memberType cannot be a special type
                    string contextString = (baseRefContext == XSConstants.DERIVATION_LIST) ? "xs:list" : "xs:union";
                    ReportSchemaError("st-props-correct.1", new object[] {refName, contextString}, elm);
                    return null;
                }
            }

            if ((baseType.Final & baseRefContext) != 0) {
                if (baseRefContext == XSConstants.DERIVATION_RESTRICTION) {
                    ReportSchemaError("st-props-correct.3", new object[]{refName, baseTypeStr.rawname}, elm);
                }
                else if (baseRefContext == XSConstants.DERIVATION_LIST) {
                    ReportSchemaError("cos-st-restricts.2.3.1.1", new object[]{baseTypeStr.rawname, refName}, elm);
                }
                else if (baseRefContext == XSConstants.DERIVATION_UNION) {
                    ReportSchemaError("cos-st-restricts.3.3.1.1", new object[]{baseTypeStr.rawname, refName}, elm);
                }
                return null;
            }

            return (XSSimpleType)baseType;
        }

        // check whethe the type denoted by the name and namespace is a S4S
        // built-in type. update fIsBuiltIn at the same time.
        private bool CheckBuiltIn(string name, string @namespace)
        {
            if (@namespace != SchemaSymbols.URI_SCHEMAFORSCHEMA)
                return false;
            if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_0_EXTENDED) {
                if (name.Equals("duration", StringComparison.Ordinal) || name.Equals("yearMonthDuration", StringComparison.Ordinal) || name.Equals("dayTimeDuration", StringComparison.Ordinal)) {
                    return false;
                }
            }
            SchemaGrammar s4s = SchemaGrammar.GetS4SGrammar(fSchemaHandler.fSchemaVersion);
            if (s4s.GetGlobalTypeDecl(name) != null)
                fIsBuiltIn = true;
            return fIsBuiltIn;
        }

        // find if a datatype validator is a list or has list datatype member.
        private bool IsListDatatype(XSSimpleType validator)
        {
            if (validator.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST)
                return true;

            if (validator.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                XSObjectList temp = validator.MemberTypes;
                for (int i = 0; i < temp.Length; i++) {
                    if (((XSSimpleType)temp.Item(i)).Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                        return true;
                    }
                    /* In XML Schema 1.1, unions are not expanded */
                    else if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1 && ((XSSimpleType)temp.Item(i)).Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                        if (IsListDatatype((XSSimpleType)temp.Item(i))) {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        //isListDatatype(XSSimpleTypeDecl):boolean
        private XSSimpleType ErrorType(string name, string @namespace, short refType)
        {
            XSSimpleType stringType = (XSSimpleType)SchemaGrammar.GetS4SGrammar(fSchemaHandler.fSchemaVersion).GetTypeDefinition("string");
            switch (refType) {
            case XSConstants.DERIVATION_RESTRICTION:
                return fSchemaHandler.fDVFactory.CreateTypeRestriction(name, @namespace, (short)0,
                        stringType, null);
            case XSConstants.DERIVATION_LIST:
                return fSchemaHandler.fDVFactory.CreateTypeList(name, @namespace, (short)0,
                        stringType, null);
            case XSConstants.DERIVATION_UNION:
                return fSchemaHandler.fDVFactory.CreateTypeUnion(name, @namespace, (short)0,
                        new XSSimpleType[]{stringType}, null);
            }

            return null;
        }
    }
}
