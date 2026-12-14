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
// (xs/XSSerializer.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Bootstrap;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Identity;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Samples.Xs
{
    /// <summary>
    /// XSModel serialization utility.
    /// This utility serializes the Xerces XSModel instance into lexical, XSD syntax.
    /// </summary>
    public class XSSerializer
    {
        private static readonly string XSD_LANGUAGE_URI = SchemaSymbols.URI_SCHEMAFORSCHEMA;

        private static readonly string XML_SCHEMA_VERSION = Constants.XERCES_PROPERTY_PREFIX + Constants.XML_SCHEMA_VERSION_PROPERTY;

        private static string XSD_LANGUAGE_PREFIX = "xs:";

        /*
        * "Main method"
        *
        * An entry point to test this utility.
        *
        * The XSModel could be synthesized by various means (for example, by direct
        * API calls to Xerces Schema API, methods) -- in which case, the method
        * "serialize" will be used directly, passing in the XSModel object.
        */
        public static void Main(string[] args)
        {

            if (args.Length == 0 || args.Length > 5) {
                PrintUsage();
                Environment.Exit(-1);
            }

            // the last command line argument must be a schema URI
            string schemaUri = args[args.Length - 1];

            // iterate other command line arguments
            string schemaVersion = null;
            string schemaPrefix = null;
            for (int argIndx = 0; argIndx < args.Length - 1; argIndx += 2) {
                if (args[argIndx].Equals("-version", StringComparison.Ordinal)) {
                    schemaVersion = args[argIndx + 1];
                }
                else if (args[argIndx].Equals("-prefix", StringComparison.Ordinal)) {
                    if (argIndx + 1 < args.Length - 1) {
                        schemaPrefix = args[argIndx + 1];
                    }
                }
            }

            XMLSchemaLoader xsLoader = new XMLSchemaLoader();
            if ("1.1".Equals(schemaVersion, StringComparison.Ordinal)) {
                xsLoader.SetProperty(XML_SCHEMA_VERSION, Constants.W3C_XML_SCHEMA11_NS_URI);
            }
            else if (schemaVersion != null && !"1.0".Equals(schemaVersion, StringComparison.Ordinal)) {
                PrintUsage();
                Environment.Exit(-1);
            }

            if (schemaPrefix != null) {
                XSD_LANGUAGE_PREFIX = schemaPrefix + ":";
            }

            // construct the XSModel object from a schema document
            XSModel xsModel = xsLoader.LoadURI(schemaUri);

            try {
                // instantiate the serializer and invoke serialization method
                XSSerializer xsSerializer = new XSSerializer();
                xsSerializer.Serialize(xsModel);
            }
            catch(Exception ex) {
                ex.PrintStackTrace();
            }
        }

        // main
        
        
        /*
        * Print a diagnostic message, explaining how to invoke this sample.
        */
        private static void PrintUsage()
        {

            Console.Error.WriteLine("Usage:");
            Console.Error.WriteLine("java xs.XSSerializer [options] schema.xsd");
            Console.Error.WriteLine("\nOptions:");
            Console.Error.WriteLine("-version [1.0|1.1]      XSD language level (default level is 1.0)");
            Console.Error.WriteLine("-prefix  <prefix>       XSD language URI prefix (for e.g 'xs' or 'xsd'), for the serialized output");
        }

        // printUsage
        
        
        /*
        * Serialize an XML Schema, XSModel object to the standard output.
        */
        public virtual void Serialize(XSModel xsModel)
        {

            //get DOM after conversion, from XSModel
            Document xsdDocument = TransformXSModelToDOMTree(xsModel);

            // serialize the DOM to XML Schema document
            DOMImplementationRegistry registry = DOMImplementationRegistry.NewInstance();
            DOMImplementationLS impl =  (DOMImplementationLS) registry.GetDOMImplementation("LS");
            LSSerializer writer = impl.CreateLSSerializer();
            writer.DomConfig.SetParameter("format-pretty-print", true);
            LSOutput output = impl.CreateLSOutput();
            output.Encoding = "UTF-8";
            output.ByteStream = JavaSystem.Out; // PORT: Java passes System.out as the OutputStream
            writer.Write(xsdDocument, output);
        }

        // serialize
        
        
        /*
        * Transform an XML Schema, XSModel object into DOM document.
        */
        public virtual Document TransformXSModelToDOMTree(XSModel xsModel)
        {

            DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
            DocumentBuilder dBuilder = dbf.NewDocumentBuilder();
            Document document = dBuilder.NewDocument();

            Element schemaDeclDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_SCHEMA);

            document.AppendChild(schemaDeclDomNode);

            // process global element declarations
            XSNamedMap globalElemDecls = xsModel.GetComponents(XSConstants.ELEMENT_DECLARATION);
            ProcessGlobalElementDecl(globalElemDecls, document, schemaDeclDomNode);

            // process global complex type declarations
            XSNamedMap globalComplexTypeDecls = xsModel.GetComponents(XSTypeDefinitionConstants.COMPLEX_TYPE);
            ProcessGlobalComplexTypeDecl(globalComplexTypeDecls, document, schemaDeclDomNode);

            // process global simple type declarations
            XSNamedMap globalSimpleTypeDecls = xsModel.GetComponents(XSTypeDefinitionConstants.SIMPLE_TYPE);
            ProcessGlobalSimpleTypeDecl(globalSimpleTypeDecls, document, schemaDeclDomNode);

            // process global attribute declarations
            XSNamedMap globalAttrDecls = xsModel.GetComponents(XSConstants.ATTRIBUTE_DECLARATION);
            ProcessGlobalAttrDecl(globalAttrDecls, document, schemaDeclDomNode);

            // process global attribute group declarations
            XSNamedMap globalAttrGroupDecls = xsModel.GetComponents(XSConstants.ATTRIBUTE_GROUP);
            ProcessGlobalAttrGroupDecl(globalAttrGroupDecls, document, schemaDeclDomNode);

            // process global model group declarations
            XSNamedMap globalGroupDecls = xsModel.GetComponents(XSConstants.MODEL_GROUP_DEFINITION);
            ProcessGlobalGroupDecl(globalGroupDecls, document, schemaDeclDomNode);

            return document;
        }

        // transformXSModelToDOMTree
        
        
        /*
        * Process global attribute group declarations.
        */
        private void ProcessGlobalAttrGroupDecl(XSNamedMap globalAttrGpDecls, Document document, Element schemaDeclDomNode)
        {

            // iterating global attribute group declarations in the Schema
            for (int attrGpIdx = 0; attrGpIdx < globalAttrGpDecls.Count; attrGpIdx++) {
                XSAttributeGroupDecl attrGpDecl = (XSAttributeGroupDecl) globalAttrGpDecls.Item(attrGpIdx);
                string attrGpName = attrGpDecl.Name;
                Element attrGpDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_ATTRIBUTEGROUP);
                attrGpDomNode.SetAttributeNS(null, SchemaSymbols.ATT_NAME, attrGpName);

                // add annotation to attribute group
                XSAnnotationImpl attrGpAnnotation = (XSAnnotationImpl) attrGpDecl.Annotation;
                if (attrGpAnnotation != null) {
                    AddAnnotationToSchemaComponent(document, attrGpDomNode, attrGpAnnotation);
                }

                XSObjectList attrUses = attrGpDecl.AttributeUses;
                for (int attrUsesIdx = 0; attrUsesIdx < attrUses.Count; attrUsesIdx++) {
                    XSAttributeUse attrUse = (XSAttributeUse) attrUses.Item(attrUsesIdx);
                    XSAttributeDecl attrDecl = (XSAttributeDecl) attrUse.AttrDeclaration;
                    string constraintName = null;
                    string constraintVal = null;
                    if (attrUse.ConstraintType != XSConstants.VC_NONE) {
                        constraintName = (attrUse.ConstraintType == XSConstants.VC_DEFAULT) ? SchemaSymbols.ATT_DEFAULT : SchemaSymbols.ATT_FIXED;
                        XSValue xsConstraintVal = attrUse.ValueConstraintValue;
                        constraintVal = xsConstraintVal.NormalizedValue;
                    }
                    string requiredVal = (attrUse.Required == true) ? SchemaSymbols.ATTVAL_REQUIRED : SchemaSymbols.ATTVAL_OPTIONAL;
                    AddAttributeToSchemaComponent(document, attrGpDomNode, attrDecl, constraintName, constraintVal, requiredVal);
                }

                // possible serialization of <anyAttribute/>
                XSWildcard attrWildCard = attrGpDecl.AttributeWildcard;
                if (attrWildCard != null) {
                    AddWildcardToSchemaComponent(document, attrGpDomNode, (XSWildcardDecl) attrWildCard, SchemaSymbols.ELT_ANYATTRIBUTE, null, null);
                }

                schemaDeclDomNode.AppendChild(attrGpDomNode);
            }
        }

        // processGlobalAttrGroupDecl
        
        
        /*
        * Process global element declarations.
        */
        private void ProcessGlobalElementDecl(XSNamedMap globalElemDecls, Document document, Element schemaDeclDomNode)
        {
            // iterating global element declarations in the Schema
            for (int elemIdx = 0; elemIdx < globalElemDecls.Count; elemIdx++) {
                XSElementDecl elemDecl = (XSElementDecl) globalElemDecls.Item(elemIdx);
                AddElementDeclToSchemaComponent(document, schemaDeclDomNode, elemDecl, null, null, true);
            }
        }

        // processGlobalElementDecl
        
        
        /*
        * Adding an element declaration to Schema component.
        */
        private void AddElementDeclToSchemaComponent(Document document, Element parentDomNode, XSElementDecl elemDecl, string minOccurs, string maxOccurs, bool isGlobal)
        {

            string elemName = elemDecl.Name;
            Element elemDeclDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_ELEMENT);
            elemDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_NAME, elemName);

            // add annotation to an element declaration
            XSAnnotationImpl elemAnnotation = (XSAnnotationImpl) elemDecl.Annotation;
            if (elemAnnotation != null) {
                AddAnnotationToSchemaComponent(document, elemDeclDomNode, elemAnnotation);
            }

            XSTypeDefinition typeDef = elemDecl.TypeDefinition;
            if (!typeDef.Anonymous) {
                // handling a non-anonymous schema type
                string typeName = typeDef.Name;
                if (XMLConstants.W3C_XML_SCHEMA_NS_URI.Equals(typeDef.Namespace, StringComparison.Ordinal)) {
                    elemDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_TYPE, XSD_LANGUAGE_PREFIX + typeName);
                }
                else {
                    elemDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_TYPE, typeName);
                }
            }
            else {
                // handling an anonymous schema type
                if (typeDef.TypeCategory == XSTypeDefinitionConstants.SIMPLE_TYPE) {
                    XSSimpleTypeDecl simpleTypeDecl = (XSSimpleTypeDecl) typeDef;
                    ProcessSimpleTypeContents(document, elemDeclDomNode, simpleTypeDecl, simpleTypeDecl.Name);
                }
                else if (typeDef.TypeCategory == XSTypeDefinitionConstants.COMPLEX_TYPE) {
                    ProcessAnonComplexTypeOnElement(document, elemDeclDomNode, typeDef);
                }
            }

            // add possible, minOccurs & maxOccurs attributes
            if (!isGlobal) {
                if (minOccurs != null) {
                    elemDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_MINOCCURS, minOccurs);
                }
                if (maxOccurs != null) {
                    elemDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_MAXOCCURS, maxOccurs);
                }
            }

            // add "abstract" attribute to xs:element component, if applicable
            if (elemDecl.Abstract == true) {
                elemDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_ABSTRACT, SchemaSymbols.ATTVAL_TRUE);
            }

            // add "block" attribute to xs:element component, if applicable
            string blockVal = GetElementBlockAttrValue(elemDecl);
            if (!blockVal.Equals("", StringComparison.Ordinal)) {
                elemDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_BLOCK, blockVal);
            }

            // add "nillable" attribute to xs:element component, if applicable
            if (elemDecl.Nillable == true) {
                elemDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_NILLABLE, SchemaSymbols.ATTVAL_TRUE);
            }

            // add identity constraint definitions to an 'element declaration'
            AddIDConstraintsToElementDecl(document, elemDecl, elemDeclDomNode);

            parentDomNode.AppendChild(elemDeclDomNode);
        }

        // addElementDeclToSchemaComponent
        
        
        // construct value of the, "block" attribute for an element declaration.
        private string GetElementBlockAttrValue(XSElementDecl elemDecl)
        {

            string blockVal = "";
            bool blockExt = false;
            bool blockRestr = false;
            bool blockSubst = false;
            if (elemDecl.IsDisallowedSubstitution(XSConstants.DERIVATION_EXTENSION) == true) {
                blockExt = true;
            }
            if (elemDecl.IsDisallowedSubstitution(XSConstants.DERIVATION_RESTRICTION) == true) {
                blockRestr = true;
            }
            if (elemDecl.IsDisallowedSubstitution(XSConstants.DERIVATION_SUBSTITUTION) == true) {
                blockSubst = true;
            }

            if ((blockExt == true) && (blockRestr == true) && (blockSubst == true)) {
                blockVal = SchemaSymbols.ATTVAL_POUNDALL;
            }
            else {
                if (blockExt == true) {
                    blockVal = blockVal + SchemaSymbols.ATTVAL_EXTENSION;
                }
                if (blockRestr == true) {
                    blockVal = blockVal + " " + SchemaSymbols.ATTVAL_RESTRICTION;
                }
                if (blockSubst == true) {
                    blockVal = blockVal + " " + SchemaSymbols.ATTVAL_SUBSTITUTION;
                }
            }

            return blockVal;
        }

        // getElementBlockAttrValue
        
        
        /*
        * Add identity constraints to element declaration.
        */
        private void AddIDConstraintsToElementDecl(Document document, XSElementDecl elemDecl, Element elemDeclDomNode)
        {

            XSNamedMap idConstraintsMap = elemDecl.IdentityConstraints;

            // iterate all identity constraints on an element declaration
            for (int idConsIdx = 0; idConsIdx < idConstraintsMap.Length; idConsIdx++) {
                IdentityConstraint idCons = (IdentityConstraint) idConstraintsMap.Item(idConsIdx);
                string consType = null;
                string idReferStr = null;
                if (idCons.Category == XSIDCDefinitionConstants.IC_UNIQUE) {
                    consType = SchemaSymbols.ELT_UNIQUE;
                }
                else if (idCons.Category == XSIDCDefinitionConstants.IC_KEY) {
                    consType = SchemaSymbols.ELT_KEY;
                }
                else if (idCons.Category == XSIDCDefinitionConstants.IC_KEYREF) {
                    consType = SchemaSymbols.ELT_KEYREF;
                    idReferStr = (((KeyRef) idCons).Key).Name;
                }

                Element idConsDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + consType);
                string idConsName = idCons.Name;
                idConsDomNode.SetAttributeNS(null, SchemaSymbols.ATT_NAME, idConsName);

                if (idReferStr != null) {
                    idConsDomNode.SetAttributeNS(null, SchemaSymbols.ATT_REFER, idReferStr);
                }

                // add annotation to an ID constraint
                XSAnnotationImpl idConsAnnotation = (XSAnnotationImpl) idCons.Annotations.Item(0);
                if (idConsAnnotation != null) {
                    AddAnnotationToSchemaComponent(document, idConsDomNode, idConsAnnotation);
                }

                Selector idSelector = idCons.Selector;
                string selectorXPathStr = idSelector.GetXPath().ToString();
                Element selectorDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_SELECTOR);
                selectorDomNode.SetAttributeNS(null, SchemaSymbols.ATT_XPATH, selectorXPathStr);
                idConsDomNode.AppendChild(selectorDomNode);

                for (int fieldIdx = 0; fieldIdx < idCons.FieldCount; fieldIdx++) {
                    Field field = idCons.GetFieldAt(fieldIdx);
                    string fieldXpathStr = field.GetXPath().ToString();
                    Element fieldDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_FIELD);
                    fieldDomNode.SetAttributeNS(null, SchemaSymbols.ATT_XPATH, fieldXpathStr);
                    idConsDomNode.AppendChild(fieldDomNode);
                }

                elemDeclDomNode.AppendChild(idConsDomNode);
            }
        }

        // addIDConstraintsToElementDecl
        
        
        /*
        * Process global complex type declarations.
        */
        private void ProcessGlobalComplexTypeDecl(XSNamedMap globalComplexTypeDecls, Document document, Element schemaDeclDomNode)
        {

            // iterating global complex type definitions in the Schema.
            // leaving out built-in Schema type, "anyType" from iteration
            for (int ctIdx = 0; ctIdx < globalComplexTypeDecls.Count - 1; ctIdx++) {
                XSComplexTypeDecl complexTypeDecl = (XSComplexTypeDecl) globalComplexTypeDecls.Item(ctIdx);
                string ctName = complexTypeDecl.Name;
                Element complxTypeDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_COMPLEXTYPE);
                complxTypeDomNode.SetAttributeNS(null, SchemaSymbols.ATT_NAME, ctName);

                // add annotation to complex type
                XSAnnotationImpl complexTypeAnnot = (XSAnnotationImpl) complexTypeDecl.Annotations.Item(0);
                if (complexTypeAnnot != null) {
                    AddAnnotationToSchemaComponent(document, complxTypeDomNode, complexTypeAnnot);
                }

                AddChildrenToComplexType(document, schemaDeclDomNode, complexTypeDecl, complxTypeDomNode);
            }
        }

        // processGlobalComplexTypeDecl
        
        
        /*
        * Process global simple type declarations.
        */
        private void ProcessGlobalSimpleTypeDecl(XSNamedMap globalSimpleTypeDecls, Document document, Element schemaDeclDomNode)
        {
            // iterating global simple types in the Schema
            for (int stIdx = 0; stIdx < globalSimpleTypeDecls.Count; stIdx++) {
                XSSimpleTypeDecl simpleTypeDecl = (XSSimpleTypeDecl) globalSimpleTypeDecls.Item(stIdx);
                // consider only user defined simple types
                if (!XMLConstants.W3C_XML_SCHEMA_NS_URI.Equals(simpleTypeDecl.Namespace, StringComparison.Ordinal)) {
                    string stName = simpleTypeDecl.Name;
                    ProcessSimpleTypeContents(document, schemaDeclDomNode, simpleTypeDecl, stName);
                }
            }
        }

        // processGlobalSimpleTypeDecl
        
        
        /*
        * Processing Simple Type contents.
        */
        private void ProcessSimpleTypeContents(Document document, Element parentDomNode, XSSimpleTypeDecl simpleTypeDecl, string stName)
        {

            Element simpleTypeDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_SIMPLETYPE);
            if (stName != null) {
                simpleTypeDomNode.SetAttributeNS(null, SchemaSymbols.ATT_NAME, stName);
            }
            parentDomNode.AppendChild(simpleTypeDomNode);

            // add annotation to a simple type
            XSAnnotationImpl simpleTypeAnnotation = (XSAnnotationImpl) simpleTypeDecl.Annotations.Item(0);
            if (simpleTypeAnnotation != null) {
                AddAnnotationToSchemaComponent(document, simpleTypeDomNode, simpleTypeAnnotation);
            }

            if (simpleTypeDecl.Variety == XSSimpleTypeDefinitionConstants.VARIETY_ATOMIC) {
                Element restrictionDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_RESTRICTION);
                XSTypeDefinition baseType = simpleTypeDecl.BaseType;
                AddRestrictionToSimpleContent(document, simpleTypeDecl, simpleTypeDomNode, restrictionDomNode, baseType);
            }
            else if (simpleTypeDecl.Variety == XSSimpleTypeDefinitionConstants.VARIETY_LIST) {
                XSSimpleTypeDefinition listType = simpleTypeDecl.ItemType;
                AddListDeclToSimpleType(document, simpleTypeDomNode, listType);
            }
            else if (simpleTypeDecl.Variety == XSSimpleTypeDefinitionConstants.VARIETY_UNION) {
                XSObjectList unionMemberTypes = simpleTypeDecl.MemberTypes;
                AddUnionDeclToSimpleType(document, simpleTypeDomNode, unionMemberTypes);
            }
        }

        // processSimpleTypeContents
        
        
        /*
        * Add children to "xs:restriction" for simple contents.
        */
        private void AddRestrictionToSimpleContent(Document document, XSTypeDefinition typeDefn, Element parentDomNode, Element restrictionDomNode, XSTypeDefinition baseType)
        {

            if (XMLConstants.W3C_XML_SCHEMA_NS_URI.Equals(baseType.Namespace, StringComparison.Ordinal)) {
                restrictionDomNode.SetAttributeNS(null, SchemaSymbols.ATT_BASE, XSD_LANGUAGE_PREFIX + baseType.Name);
            }
            else {
                restrictionDomNode.SetAttributeNS(null, SchemaSymbols.ATT_BASE, baseType.Name);
            }

            // simple type definition to be used, to get the facets
            XSSimpleTypeDefinition simpleTypeDefn = null;

            if (typeDefn is XSComplexTypeDefinition) {
                XSComplexTypeDefinition complexTypeDefn = (XSComplexTypeDefinition) typeDefn;
                simpleTypeDefn = complexTypeDefn.SimpleType;

            }
            else {
                simpleTypeDefn = (XSSimpleTypeDefinition) typeDefn;
            }

            // handling single-valued facets
            XSObjectList facets = simpleTypeDefn.Facets;
            for (int facetIdx = 0; facetIdx < facets.Length; facetIdx++) {
                XSFacet facet = (XSFacet) facets.Item(facetIdx);
                Element facetDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + GetFacetName(facet.FacetKind));
                facetDomNode.SetAttributeNS(null, SchemaSymbols.ATT_VALUE, facet.LexicalFacetValue);
                restrictionDomNode.AppendChild(facetDomNode);
            }

            // handling multi-valued Facets ("enumeration" or "pattern")
            XSObjectList mvFacets = simpleTypeDefn.MultiValueFacets;
            for (int mvFacetIdx = 0; mvFacetIdx < mvFacets.Length; mvFacetIdx++) {
                XSMultiValueFacet mvFacet = (XSMultiValueFacet) mvFacets.Item(mvFacetIdx);
                StringList facetValues = mvFacet.LexicalFacetValues;
                for (int facValIdex = 0; facValIdex < facetValues.Length; facValIdex++) {
                    string facetValue = (string) facetValues[facValIdex];
                    Element facetDomNode = null;
                    if (mvFacet.FacetKind == XSSimpleTypeDefinitionConstants.FACET_ENUMERATION) {
                        facetDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_ENUMERATION);
                    }
                    else if (mvFacet.FacetKind == XSSimpleTypeDefinitionConstants.FACET_PATTERN) {
                        facetDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_PATTERN);
                    }
                    facetDomNode.SetAttributeNS(null, SchemaSymbols.ATT_VALUE, facetValue);
                    restrictionDomNode.AppendChild(facetDomNode);
                }
            }

            parentDomNode.AppendChild(restrictionDomNode);
        }

        // addRestrictionToSimpleContent
        
        
        /*
        * Process global attribute declarations.
        */
        private void ProcessGlobalAttrDecl(XSNamedMap globalAttrDecls, Document document, Element schemaDeclDomNode)
        {

            // iterating global attribute declarations in the Schema
            for (int attrIdx = 0; attrIdx < globalAttrDecls.Count; attrIdx++) {
                XSAttributeDecl attrDecl = (XSAttributeDecl) globalAttrDecls.Item(attrIdx);
                string constraintName = null;
                string constraintVal = null;
                if (attrDecl.ConstraintType != XSConstants.VC_NONE) {
                    constraintName = (attrDecl.ConstraintType == XSConstants.VC_DEFAULT) ? SchemaSymbols.ATT_DEFAULT : SchemaSymbols.ATT_FIXED;
                    constraintVal = attrDecl.ConstraintValue;
                }
                AddAttributeToSchemaComponent(document, schemaDeclDomNode, attrDecl, constraintName, constraintVal, null);
            }
        }

        // processGlobalAttrDecl
        
        
        /*
        * Process global group declarations.
        */
        private void ProcessGlobalGroupDecl(XSNamedMap globalGroupDecls, Document document, Element schemaDeclDomNode)
        {
            // iterating global group declarations in the Schema
            for (int groupIdx = 0; groupIdx < globalGroupDecls.Count; groupIdx++) {
                XSGroupDecl groupDecl = (XSGroupDecl) globalGroupDecls.Item(groupIdx);
                AddGroupChildToSchemaComponent(document, schemaDeclDomNode, groupDecl, true);
            }
        }

        // processGlobalGroupDecl
        
        
        /*
        * Add xs:group child to a Schema component.
        */
        private void AddGroupChildToSchemaComponent(Document document, Element parentDomNode, XSGroupDecl groupDecl, bool isGlobal)
        {

            Element groupDeclDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_GROUP);
            // add annotation to a group declaration
            XSAnnotationImpl groupAnnotation = (XSAnnotationImpl) groupDecl.Annotation;
            if (groupAnnotation != null) {
                AddAnnotationToSchemaComponent(document, groupDeclDomNode, groupAnnotation);
            }

            if (isGlobal) {
                string groupName = groupDecl.Name;
                groupDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_NAME, groupName);
                XSModelGroup modelGroup = groupDecl.ModelGroup;
                if (modelGroup.Compositor == XSModelGroupConstants.COMPOSITOR_SEQUENCE) {
                    AddCompositorOnSchemaComponent(document, groupDeclDomNode, modelGroup, SchemaSymbols.ELT_SEQUENCE, "1", "1");
                }
                else if (modelGroup.Compositor == XSModelGroupConstants.COMPOSITOR_CHOICE) {
                    AddCompositorOnSchemaComponent(document, groupDeclDomNode, modelGroup, SchemaSymbols.ELT_CHOICE, "1", "1");
                }
                else if (modelGroup.Compositor == XSModelGroupConstants.COMPOSITOR_ALL) {
                    AddAllCompositorOnComplexType(document, groupDeclDomNode, modelGroup, "1", "1");
                }
            }

            parentDomNode.AppendChild(groupDeclDomNode);
        }

        // addGroupChildToSchemaComponent
        
        
        /*
        * Add attribute declaration to a Schema component (like xs:schema, xs:complexType etc).
        */
        private void AddAttributeToSchemaComponent(Document document, Element parentDomNode, XSAttributeDecl attrDecl, string constraintName, string constraintVal, string requiredVal)
        {

            string attrName = attrDecl.Name;
            Element attrDeclDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_ATTRIBUTE);
            attrDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_NAME, attrName);
            parentDomNode.AppendChild(attrDeclDomNode);

            // add annotation to attribute declaration
            XSAnnotationImpl attrAnnotation = (XSAnnotationImpl) attrDecl.Annotation;
            if (attrAnnotation != null) {
                AddAnnotationToSchemaComponent(document, attrDeclDomNode, attrAnnotation);
            }

            if (constraintName != null) {
                attrDeclDomNode.SetAttributeNS(null, constraintName, constraintVal);
            }

            if (requiredVal != null) {
                attrDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_USE, requiredVal);
            }

            XSTypeDefinition typeDef = attrDecl.TypeDefinition;
            if (!typeDef.Anonymous) {
                // handling a non-anonymous schema type
                string typeName = typeDef.Name;
                if (XMLConstants.W3C_XML_SCHEMA_NS_URI.Equals(typeDef.Namespace, StringComparison.Ordinal)) {
                    attrDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_TYPE, XSD_LANGUAGE_PREFIX + typeName);
                }
                else {
                    attrDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_TYPE, typeName);
                }
            }
            else {
                // handling an anonymous schema type
                XSSimpleTypeDecl simpleTypeDecl = (XSSimpleTypeDecl) typeDef;
                ProcessSimpleTypeContents(document, attrDeclDomNode, simpleTypeDecl, simpleTypeDecl.Name);
            }
        }

        // addAttributeToSchemaComponent
        
        
        /*
        * Processing an "anonymous" complex type declaration, on an element.
        */
        private void ProcessAnonComplexTypeOnElement(Document document, Element elemDeclDomNode, XSTypeDefinition typeDef)
        {

            XSComplexTypeDecl complexTypeDecl = (XSComplexTypeDecl) typeDef;
            Element complexTypeDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_COMPLEXTYPE);
            // add annotation to a complex type
            XSAnnotationImpl cmplxTypeAnnotation = (XSAnnotationImpl) complexTypeDecl.Annotations.Item(0);
            if (cmplxTypeAnnotation != null) {
                AddAnnotationToSchemaComponent(document, complexTypeDomNode, cmplxTypeAnnotation);
            }

            AddChildrenToComplexType(document, elemDeclDomNode, complexTypeDecl, complexTypeDomNode);
        }

        // processAnonComplexTypeOnElement
        
        
        /*
        * Add child content to complex type definition.
        */
        private void AddChildrenToComplexType(Document document, Element parentDomNode, XSComplexTypeDecl complexTypeDecl, Element complexTypeDomNode)
        {

            // add "abstract" & "mixed" attributes if applicable
            bool isAbstract = complexTypeDecl.Abstract;
            bool isMixed = (complexTypeDecl.ContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_MIXED);
            if (isAbstract) {
                complexTypeDomNode.SetAttributeNS(null, SchemaSymbols.ATT_ABSTRACT, SchemaSymbols.ATTVAL_TRUE);
            }
            if (isMixed) {
                complexTypeDomNode.SetAttributeNS(null, SchemaSymbols.ATT_MIXED, SchemaSymbols.ATTVAL_TRUE);
            }

            // add "block" attribute if applicable
            short prohSubstitutions = complexTypeDecl.ProhibitedSubstitutions;
            string prohSubsStr = "";
            if (prohSubstitutions == (XSConstants.DERIVATION_EXTENSION | XSConstants.DERIVATION_RESTRICTION)) {
                prohSubsStr = SchemaSymbols.ATTVAL_POUNDALL;
            }
            else if (prohSubstitutions == XSConstants.DERIVATION_EXTENSION) {
                prohSubsStr = SchemaSymbols.ELT_EXTENSION;
            }
            else if (prohSubstitutions == XSConstants.DERIVATION_RESTRICTION) {
                prohSubsStr = SchemaSymbols.ELT_RESTRICTION;
            }
            if (!prohSubsStr.Equals("", StringComparison.Ordinal)) {
                complexTypeDomNode.SetAttributeNS(null, SchemaSymbols.ATT_BLOCK, prohSubsStr);
            }

            // add "final" attribute if applicable
            short finalSet = complexTypeDecl.FinalSet;
            string finalStr = "";
            if (finalSet == (XSConstants.DERIVATION_EXTENSION | XSConstants.DERIVATION_RESTRICTION)) {
                finalStr = SchemaSymbols.ATTVAL_POUNDALL;
            }
            else if (finalSet == XSConstants.DERIVATION_EXTENSION) {
                finalStr = SchemaSymbols.ELT_EXTENSION;
            }
            else if (finalSet == XSConstants.DERIVATION_RESTRICTION) {
                finalStr = SchemaSymbols.ELT_RESTRICTION;
            }
            if (!finalStr.Equals("", StringComparison.Ordinal)) {
                complexTypeDomNode.SetAttributeNS(null, SchemaSymbols.ATT_FINAL, finalStr);
            }

            parentDomNode.AppendChild(complexTypeDomNode);

            short derivationMethod = complexTypeDecl.DerivationMethod;

            if (complexTypeDecl.ContentType == XSComplexTypeDefinitionConstants.CONTENTTYPE_SIMPLE) {
                // add xs:simpleContent as child of xs:complexType
                AddSimpleContentToComplexType(document, complexTypeDomNode, complexTypeDecl);
            }
            else if ((derivationMethod == XSConstants.DERIVATION_RESTRICTION) || (derivationMethod == XSConstants.DERIVATION_EXTENSION)) {
                if (!XMLConstants.W3C_XML_SCHEMA_NS_URI.Equals(complexTypeDecl.BaseType.Namespace, StringComparison.Ordinal)) {
                    // add xs:complexContent as child of xs:complexType
                    AddComplexContentToComplexType(document, complexTypeDomNode, complexTypeDecl, derivationMethod);
                }
                else {
                    XSParticle particle = complexTypeDecl.Particle;
                    if (particle != null) {
                        ProcessParticleFromComplexType(document, complexTypeDomNode, particle);
                        // add attributes to the complex type
                        AddAttributesToComplexType(document, complexTypeDecl, complexTypeDomNode);
                    }
                    else {
                        AddAttributesToComplexType(document, complexTypeDecl, complexTypeDomNode);
                    }
                }
            }
        }

        // addChildrenToComplexType
        
        
        /*
        * Add xs:simpleContent as child of xs:complexType.
        */
        private void AddSimpleContentToComplexType(Document document, Element complexTypeDomNode, XSComplexTypeDecl complexTypeDecl)
        {

            Element simpleContentDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_SIMPLECONTENT);
            if (complexTypeDecl.DerivationMethod == XSConstants.DERIVATION_RESTRICTION) {
                Element simpleContentRestrDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_RESTRICTION);
                XSTypeDefinition baseType = complexTypeDecl.BaseType;
                if (XMLConstants.W3C_XML_SCHEMA_NS_URI.Equals(baseType.Namespace, StringComparison.Ordinal)) {
                    simpleContentRestrDomNode.SetAttributeNS(null, SchemaSymbols.ATT_BASE, XSD_LANGUAGE_PREFIX + baseType.Name);
                }
                else {
                    simpleContentRestrDomNode.SetAttributeNS(null, SchemaSymbols.ATT_BASE, baseType.Name);
                }

                AddRestrictionToSimpleContent(document, complexTypeDecl, simpleContentDomNode, simpleContentRestrDomNode, complexTypeDecl.BaseType);
                AddAttributesToComplexType(document, complexTypeDecl, simpleContentRestrDomNode);

                simpleContentDomNode.AppendChild(simpleContentRestrDomNode);
            }
            else if (complexTypeDecl.DerivationMethod == XSConstants.DERIVATION_EXTENSION) {
                Element simpleContentExtDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_EXTENSION);
                XSTypeDefinition baseType = complexTypeDecl.BaseType;
                if (XMLConstants.W3C_XML_SCHEMA_NS_URI.Equals(baseType.Namespace, StringComparison.Ordinal)) {
                    simpleContentExtDomNode.SetAttributeNS(null, SchemaSymbols.ATT_BASE, XSD_LANGUAGE_PREFIX + baseType.Name);
                }
                else {
                    simpleContentExtDomNode.SetAttributeNS(null, SchemaSymbols.ATT_BASE, baseType.Name);
                }
                AddAttributesToComplexType(document, complexTypeDecl, simpleContentExtDomNode);
                simpleContentDomNode.AppendChild(simpleContentExtDomNode);
            }

            complexTypeDomNode.AppendChild(simpleContentDomNode);
        }

        // addSimpleContentToComplexType
        
        
        /*
        * Add xs:complexContent as child of xs:complexType.
        */
        private void AddComplexContentToComplexType(Document document, Element complexTypeDomNode, XSComplexTypeDecl complexTypeDecl, short derivationMethod)
        {

            Element complexContentDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_COMPLEXCONTENT);
            Element complexContentDerivationNode = null;
            if (derivationMethod == XSConstants.DERIVATION_RESTRICTION) {
                complexContentDerivationNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_RESTRICTION);
            }
            else if (derivationMethod == XSConstants.DERIVATION_EXTENSION) {
                complexContentDerivationNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_EXTENSION);
            }

            if (complexContentDerivationNode != null) {
                XSTypeDefinition baseType = complexTypeDecl.BaseType;
                if (XMLConstants.W3C_XML_SCHEMA_NS_URI.Equals(baseType.Namespace, StringComparison.Ordinal)) {
                    complexContentDerivationNode.SetAttributeNS(null, SchemaSymbols.ATT_BASE, XSD_LANGUAGE_PREFIX + baseType.Name);
                }
                else {
                    complexContentDerivationNode.SetAttributeNS(null, SchemaSymbols.ATT_BASE, baseType.Name);
                }
                complexContentDomNode.AppendChild(complexContentDerivationNode);
            }

            XSParticle particle = complexTypeDecl.Particle;
            if (derivationMethod == XSConstants.DERIVATION_EXTENSION) {
                XSTerm particleTerm = null;
                if (particle != null) {
                    particleTerm = particle.Term;
                    XSModelGroupImpl modelGroup = (XSModelGroupImpl) particleTerm;
                    if (modelGroup.fParticles.Length == 2) {
                        particle = modelGroup.fParticles[1];
                    }
                }
            }

            if (particle != null) {
                ProcessParticleFromComplexType(document, complexContentDerivationNode, particle);
            }

            AddAttributesToComplexType(document, complexTypeDecl, complexContentDerivationNode);

            complexTypeDomNode.AppendChild(complexContentDomNode);
        }

        // addComplexContentToComplexType
        
        
        /*
        * Add attributes to the complex type.
        */
        private void AddAttributesToComplexType(Document document, XSComplexTypeDecl complexTypeDecl, Element parentDomNode)
        {

            // iterate all attributes on the complex type. all attributes on a complex type (from all-of
            // it's xs:attribute & xs:attributeGroup declarations) are expanded, into an XSObjectList list.
            XSObjectList attributeUses = complexTypeDecl.AttributeUses;
            for (int attrUsesIdx = 0; attrUsesIdx < attributeUses.Length; attrUsesIdx++) {
                XSAttributeUse attrUse = (XSAttributeUse) attributeUses.Item(attrUsesIdx);
                string constraintName = null;
                string constraintVal = null;
                if (attrUse.ConstraintType != XSConstants.VC_NONE) {
                    constraintName = (attrUse.ConstraintType == XSConstants.VC_DEFAULT) ? SchemaSymbols.ATT_DEFAULT : SchemaSymbols.ATT_FIXED;
                    XSValue xsConstraintVal = attrUse.ValueConstraintValue;
                    constraintVal = xsConstraintVal.NormalizedValue;
                }

                string requiredVal = (attrUse.Required == true) ? SchemaSymbols.ATTVAL_REQUIRED : SchemaSymbols.ATTVAL_OPTIONAL;
                XSAttributeDecl attrDecl = (XSAttributeDecl) attrUse.AttrDeclaration;
                XSComplexTypeDefinition enclosingCTDefn = attrDecl.EnclosingCTDefinition;
                bool complexTypesIdentical = (enclosingCTDefn == null) ? false : XS11TypeHelper.IsSchemaTypesIdentical(complexTypeDecl, enclosingCTDefn);
                // do not add attributes, from the base type. they will be serialized as part of the base type serialization.
                if (complexTypesIdentical) {
                    AddAttributeToSchemaComponent(document, parentDomNode, attrDecl, constraintName, constraintVal, requiredVal);
                }
            }

            // possible serialization of <anyAttribute/>
            XSWildcard attrWildCard = complexTypeDecl.AttributeWildcard;
            if (attrWildCard != null) {
                AddWildcardToSchemaComponent(document, parentDomNode, (XSWildcardDecl) attrWildCard, SchemaSymbols.ELT_ANYATTRIBUTE, null, null);
            }
        }

        // addAttributesToComplexType
        
        
        /*
        * Processing a "particle" from a complex type.
        */
        private void ProcessParticleFromComplexType(Document document, Element parentDomNode, XSParticle particle)
        {

            XSTerm particleTerm = particle.Term;

            if (particleTerm is XSModelGroup) {
                XSModelGroup modelGroup = (XSModelGroup) particleTerm;
                string minOccurs = GetMinOccursVal(particle);
                string maxOccurs = GetMaxOccursVal(particle);
                if (modelGroup.Compositor == XSModelGroupConstants.COMPOSITOR_SEQUENCE) {
                    AddCompositorOnSchemaComponent(document, parentDomNode, modelGroup, SchemaSymbols.ELT_SEQUENCE, minOccurs, maxOccurs);
                }
                else if (modelGroup.Compositor == XSModelGroupConstants.COMPOSITOR_CHOICE) {
                    AddCompositorOnSchemaComponent(document, parentDomNode, modelGroup, SchemaSymbols.ELT_CHOICE, minOccurs, maxOccurs);
                }
                else if (modelGroup.Compositor == XSModelGroupConstants.COMPOSITOR_ALL) {
                    AddAllCompositorOnComplexType(document, parentDomNode, modelGroup, minOccurs, maxOccurs);
                }
            }
        }

        // processParticleFromComplexType
        
        
        /*
        * Adding a "sequence" or "choice" compositor on a complex type.
        */
        private void AddCompositorOnSchemaComponent(Document document, Element parentDomNode, XSModelGroup modelGroup, string compositor, string minOccurs, string maxOccurs)
        {

            Element compositorDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + compositor);
            // add minOccurs & maxOccurs attributes to the compositor root
            if (minOccurs != null && !minOccurs.Equals("1", StringComparison.Ordinal)) {
                compositorDomNode.SetAttributeNS(null, SchemaSymbols.ATT_MINOCCURS, minOccurs);
            }
            if (maxOccurs != null && !maxOccurs.Equals("1", StringComparison.Ordinal)) {
                compositorDomNode.SetAttributeNS(null, SchemaSymbols.ATT_MAXOCCURS, maxOccurs);
            }

            XSObjectList compositorChildren = modelGroup.Particles;
            for (int seqIdx = 0; seqIdx < compositorChildren.Length; seqIdx++) {
                XSObject seqItem = compositorChildren.Item(seqIdx);
                XSParticle compositorParticle = (XSParticle) seqItem;
                string minOccursParticle = GetMinOccursVal(compositorParticle);
                string maxOccursParticle = GetMaxOccursVal(compositorParticle);
                XSTerm partclTerm = compositorParticle.Term;
                if (partclTerm is XSElementDeclaration) {
                    XSElementDecl elemDecl = (XSElementDecl) partclTerm;
                    AddElementDeclToSchemaComponent(document, compositorDomNode, elemDecl, minOccursParticle, maxOccursParticle, false);
                }
                else if (partclTerm is XSModelGroup) {
                    // recursively adding model groups
                    XSModelGroup partlModelGroup = (XSModelGroup) partclTerm;
                    if (partlModelGroup.Compositor == XSModelGroupConstants.COMPOSITOR_CHOICE) {
                        AddCompositorOnSchemaComponent(document, compositorDomNode, partlModelGroup, SchemaSymbols.ELT_CHOICE, minOccursParticle, maxOccursParticle);
                    }
                    else if (partlModelGroup.Compositor == XSModelGroupConstants.COMPOSITOR_SEQUENCE) {
                        AddCompositorOnSchemaComponent(document, compositorDomNode, partlModelGroup, SchemaSymbols.ELT_SEQUENCE, minOccursParticle, maxOccursParticle);
                    }
                }
                else if (partclTerm is XSWildcard) {
                    AddWildcardToSchemaComponent(document, compositorDomNode, (XSWildcardDecl) partclTerm, SchemaSymbols.ELT_ANY, minOccursParticle, maxOccursParticle);
                }
            }

            parentDomNode.AppendChild(compositorDomNode);
        }

        // addCompositorOnSchemaComponent
        
        
        /*
        * Processing an "all" declaration on a complex type.
        */
        private void AddAllCompositorOnComplexType(Document document, Element complxTypeDomNode, XSModelGroup modelGroup, string minOccurs, string maxOccurs)
        {

            Element allDeclDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_ALL);
            // add minOccurs & maxOccurs attributes to the compositor root
            if (minOccurs != null && !minOccurs.Equals("1", StringComparison.Ordinal)) {
                allDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_MINOCCURS, minOccurs);
            }
            if (maxOccurs != null && !maxOccurs.Equals("1", StringComparison.Ordinal)) {
                allDeclDomNode.SetAttributeNS(null, SchemaSymbols.ATT_MAXOCCURS, maxOccurs);
            }

            XSObjectList modelParticles = modelGroup.Particles;
            for (int prtclIdx = 0; prtclIdx < modelParticles.Length; prtclIdx++) {
                XSParticle partclItem = (XSParticle) modelParticles.Item(prtclIdx);
                string minOccursParticle = GetMinOccursVal(partclItem);
                string maxOccursParticle = GetMaxOccursVal(partclItem);
                XSTerm partclTerm = partclItem.Term;
                if (partclTerm is XSElementDeclaration) {
                    AddElementDeclToSchemaComponent(document, allDeclDomNode, (XSElementDecl) partclTerm, minOccursParticle, maxOccursParticle, false);
                }
                else if (partclTerm is XSWildcard) {
                    XSWildcardDecl wildCardDecl = (XSWildcardDecl) partclTerm;
                    AddWildcardToSchemaComponent(document, allDeclDomNode, wildCardDecl, SchemaSymbols.ELT_ANY, minOccursParticle, maxOccursParticle);
                }
            }

            complxTypeDomNode.AppendChild(allDeclDomNode);
        }

        // addAllCompositorOnComplexType
        
        
        /*
        * Adding wild-card to a Schema component.
        */
        private void AddWildcardToSchemaComponent(Document document, Element parentNode, XSWildcardDecl wildCardDecl, string wildCardType, string minOccurs, string maxOccurs)
        {
            Element wildCardDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + wildCardType);
            string processContentsVal = wildCardDecl.ProcessContentsAsString;
            if (!processContentsVal.Equals(SchemaSymbols.ATTVAL_STRICT, StringComparison.Ordinal)) {
                wildCardDomNode.SetAttributeNS(null, SchemaSymbols.ATT_PROCESSCONTENTS, processContentsVal);
            }
            if (minOccurs != null) {
                wildCardDomNode.SetAttributeNS(null, SchemaSymbols.ATT_MINOCCURS, minOccurs);
            }
            if (maxOccurs != null) {
                wildCardDomNode.SetAttributeNS(null, SchemaSymbols.ATT_MAXOCCURS, maxOccurs);
            }
            parentNode.AppendChild(wildCardDomNode);
        }

        // addWildcardToSchemaComponent
        
        
        /*
        * Add xs:list as child of xs:simpleType.
        */
        private void AddListDeclToSimpleType(Document document, Element simpleTypeDomNode, XSSimpleTypeDefinition listType)
        {

            Element listDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ELT_LIST);
            simpleTypeDomNode.AppendChild(listDomNode);
            if (XMLConstants.W3C_XML_SCHEMA_NS_URI.Equals(listType.Namespace, StringComparison.Ordinal)) {
                listDomNode.SetAttributeNS(null, SchemaSymbols.ATT_ITEMTYPE, XSD_LANGUAGE_PREFIX + listType.Name);
            }
            else {
                if (listType.Name != null) {
                    listDomNode.SetAttributeNS(null, SchemaSymbols.ATT_ITEMTYPE, listType.Name);
                }
                else {
                    // add xs:simpleType as child of, xs:list
                    XSSimpleTypeDecl simpleTypeDeclOfList = (XSSimpleTypeDecl) listType;
                    ProcessSimpleTypeContents(document, listDomNode, simpleTypeDeclOfList, simpleTypeDeclOfList.Name);
                }
            }
        }

        // addListDeclToSimpleType
        
        
        /*
        * Add xs:union as child of xs:simpleType.
        */
        private void AddUnionDeclToSimpleType(Document document, Element simpleTypeDomNode, XSObjectList unionMemberTypes)
        {

            Element unionDomNode = document.CreateElementNS(XSD_LANGUAGE_URI, XSD_LANGUAGE_PREFIX + SchemaSymbols.ATTVAL_UNION);
            simpleTypeDomNode.AppendChild(unionDomNode);

            string memberTypesStr = "";
            for (int unionTypeListIdx = 0; unionTypeListIdx < unionMemberTypes.Length; unionTypeListIdx++) {
                XSSimpleTypeDecl memberType = (XSSimpleTypeDecl) unionMemberTypes.Item(unionTypeListIdx);
                if (XMLConstants.W3C_XML_SCHEMA_NS_URI.Equals(memberType.Namespace, StringComparison.Ordinal)) {
                    memberTypesStr = memberTypesStr + " " + XSD_LANGUAGE_PREFIX + memberType.Name;
                }
                else {
                    if (memberType.Name != null) {
                        memberTypesStr = memberTypesStr + " " + memberType.Name;
                    }
                    else {
                        // add xs:simpleType as child of, xs:union
                        XSSimpleTypeDecl simpleTypeDeclOfUnion = (XSSimpleTypeDecl) memberType;
                        ProcessSimpleTypeContents(document, unionDomNode, simpleTypeDeclOfUnion, simpleTypeDeclOfUnion.Name);
                    }
                }
            }

            if (!memberTypesStr.Equals("", StringComparison.Ordinal)) {
                // discard a blank space character, at the beginning
                memberTypesStr = memberTypesStr.Substring(1);
                unionDomNode.SetAttributeNS(null, SchemaSymbols.ATT_MEMBERTYPES, memberTypesStr);
            }
        }

        // addUnionDeclToSimpleType
        
        
        /*
        * Add annotation to a schema component.
        */
        private void AddAnnotationToSchemaComponent(Document document, Element parentDomNode, XSAnnotationImpl annotation)
        {

            string annotString = annotation.AnnotationString;
            StringReader annotationReader = new StringReader(annotString);
            InputSource annotationInputSrc = new InputSource(annotationReader);
            DocumentBuilderFactory annotationDbf = DocumentBuilderFactory.NewInstance();
            Element annotationElement = null;
            try {
                DocumentBuilder annotationDb = annotationDbf.NewDocumentBuilder();
                Document annotationDom = annotationDb.Parse(annotationInputSrc);
                annotationElement = (Element) document.ImportNode(annotationDom.DocumentElement, true);
            }
            catch(Exception ex) {
                ex.PrintStackTrace();
            }

            parentDomNode.AppendChild(annotationElement);
        }

        // addAnnotationToSchemaComponent
        
        
        /*
        * Get name of a facet given it's kind.
        */
        private string GetFacetName(short facetKind)
        {

            if (facetKind == XSSimpleTypeDefinitionConstants.FACET_MINEXCLUSIVE) {
                return SchemaSymbols.ELT_MINEXCLUSIVE;
            }
            else if (facetKind == XSSimpleTypeDefinitionConstants.FACET_MININCLUSIVE) {
                return SchemaSymbols.ELT_MININCLUSIVE;
            }
            else if (facetKind == XSSimpleTypeDefinitionConstants.FACET_MAXEXCLUSIVE) {
                return SchemaSymbols.ELT_MAXEXCLUSIVE;
            }
            else if (facetKind == XSSimpleTypeDefinitionConstants.FACET_MAXINCLUSIVE) {
                return SchemaSymbols.ELT_MAXINCLUSIVE;
            }
            else if (facetKind == XSSimpleTypeDefinitionConstants.FACET_TOTALDIGITS) {
                return SchemaSymbols.ELT_TOTALDIGITS;
            }
            else if (facetKind == XSSimpleTypeDefinitionConstants.FACET_FRACTIONDIGITS) {
                return SchemaSymbols.ELT_FRACTIONDIGITS;
            }
            else if (facetKind == XSSimpleTypeDefinitionConstants.FACET_LENGTH) {
                return SchemaSymbols.ELT_LENGTH;
            }
            else if (facetKind == XSSimpleTypeDefinitionConstants.FACET_MINLENGTH) {
                return SchemaSymbols.ELT_MINLENGTH;
            }
            else if (facetKind == XSSimpleTypeDefinitionConstants.FACET_MAXLENGTH) {
                return SchemaSymbols.ELT_MAXLENGTH;
            }
            else if (facetKind == XSSimpleTypeDefinitionConstants.FACET_WHITESPACE) {
                return SchemaSymbols.ELT_WHITESPACE;
            }

            // unreach
            return null;
        }

        // getFacetName
        
        
        /*
        * Given an XSD particle, get it's minOccurs value as a String.
        */
        private string GetMinOccursVal(XSParticle particle)
        {
            string minOccursStr = null;
            int minOccurs = particle.MinOccurs;
            if (minOccurs != 1) {
                minOccursStr = JavaString.ValueOf(minOccurs);
            }
            return minOccursStr;
        }

        // getMinOccursVal
        
        
        /*
        * Given an XSD particle, get it's maxOccurs value as a String.
        */
        private string GetMaxOccursVal(XSParticle particle)
        {
            string maxOccursStr = null;
            if (particle.MaxOccursUnbounded) {
                maxOccursStr = SchemaSymbols.ATTVAL_UNBOUNDED;
            }
            else {
                int maxOccurs = particle.MaxOccurs;
                if (maxOccurs != 1) {
                    maxOccursStr = JavaString.ValueOf(maxOccurs);
                }
            }
            return maxOccursStr;
        }

        // getMaxOccursVal
    }
}
