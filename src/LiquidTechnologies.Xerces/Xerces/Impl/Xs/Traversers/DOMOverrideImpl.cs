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
// (org/apache/xerces/impl/xs/traversers/DOMOverrideImpl.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Bootstrap;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    public sealed class DOMOverrideImpl : OverrideTransformer
    {
        // records all the override schema components and it's properties
        private readonly ArrayList fOverrideComponents = new ArrayList();

        private readonly Hashtable[] fOverrideComponentsMap = new Hashtable[] {
            null, new Hashtable(), new Hashtable(), new Hashtable(),
            new Hashtable(), new Hashtable(), new Hashtable(), new Hashtable()
    };

        // overridden schema document
        private Document fOverridenDoc;

        // <override> schema Element
        private Element fOverrideElem;

        // indicates transformer that it has performed at least single transformation
        private bool hasPerformedTransformations = false;

        // DOM implementation for Document creation
        private DOMImplementation fDOMImpl;

        // XSDHandler - error reporting
        private readonly XSDHandler fSchemaHandler;

        public DOMOverrideImpl(XSDHandler schemaHandler)
        {
            fSchemaHandler = schemaHandler;
            try {
                //get a DOM registry base
                DOMImplementationRegistry registry = DOMImplementationRegistry.NewInstance();
                // get a DOM implementation the Level 3 XML module
                fDOMImpl = registry.GetDOMImplementation("XML 3.0");
            } catch (InvalidCastException e) {
                // TODO Auto-generated catch block
                e.PrintStackTrace();
            } catch (TypeLoadException e) {
                // TODO Auto-generated catch block
                e.PrintStackTrace();
            } catch (MissingMethodException e) {
                // TODO Auto-generated catch block
                e.PrintStackTrace();
            } catch (MemberAccessException e) {
                // TODO Auto-generated catch block
                e.PrintStackTrace();
            }
        }

        public void ClearState()
        {
            fOverrideComponents.Clear();
            for (int i=1; i <fOverrideComponentsMap.Length; i++) {
                fOverrideComponentsMap[i].Clear();
            }
            fOverridenDoc = null;
            fOverrideElem = null;
            hasPerformedTransformations = false;
        }

        /// <summary>
        /// Given an override Schema Element ie:- <override> and a schema B ,this method will
        /// try to produce override transformations on schema B and generate a overridden schema version B'
        /// Or It will return a null if override transformations cannot be applied on B
        /// ie:- B does not have overriden schema elements as specified in override Schema Element
        /// </summary>
        /// <param name="overrideElement">-an override Schema Element ie:- <override></param>
        /// <param name="overridenSchema">-an overridden schema B</param>
        public override Element Transform(Element overrideElement, Element overridenSchema)
        {
            fOverridenDoc = CloneOverridenSchema(overridenSchema);
            Element overridenSchemaRoot = fOverridenDoc.DocumentElement;

            fOverrideElem = overrideElement;
            FillOverrideElementMap(fOverrideElem);
            Transform(overridenSchemaRoot,false);

            if (HasOverrideTransformations()){
                ClearState();
                return overridenSchemaRoot;
            }

            ClearState();
            return null;
        }

        public bool HasOverrideTransformations()
        {
            return hasPerformedTransformations;
        }

        /// <summary>
        /// Main <override> transform method , It will go through all global schema components of the overridden document
        /// and perform override transformations as necessary. Transformations are recursively applied on <redefine> and
        /// <override> elements of  the overridden schema. This also handles deferred transformations on <include> and
        /// <override> elements.
        /// </summary>
        /// <param name="overrideSchemaRoot">-root of overridden Schema Element</param>
        /// <param name="isOverrideRoot">
        /// -indicates whether transformations are currently applied on a <override> element located
        ///                        in overridden schema document. useful for <override> merge transformations.
        /// </param>
        private void Transform(Element overridenSchemaRoot, bool isOverrideRoot)
        {
            for (Element child = DOMUtil.GetFirstChildElement(overridenSchemaRoot);
                 child != null;
                 child = DOMUtil.GetNextSiblingElement(child)){

                string localName = GetLocalName(child);
                if (localName.Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)){
                    continue;
                }
                else if (localName.Equals(SchemaSymbols.ELT_INCLUDE, StringComparison.Ordinal)){
                    //create new <Override> Element for this Document
                    Element temp = fOverrideElem;
                    //set schemaLocation to the same location as <include>
                    string newSchemaLocation = child.GetAttribute(SchemaSymbols.ATT_SCHEMALOCATION);
                    child = PerformDOMOverride(overridenSchemaRoot, temp, child);
                    child.SetAttribute(SchemaSymbols.ATT_SCHEMALOCATION, newSchemaLocation);
                    hasPerformedTransformations = true;
                }
                else if(localName.Equals(SchemaSymbols.ELT_REDEFINE, StringComparison.Ordinal)){
                    Transform(child,false);
                }
                else if(localName.Equals(SchemaSymbols.ELT_OVERRIDE, StringComparison.Ordinal)){
                    Transform(child,true);
                    //do <override> merging
                    MergeOverride(child);
                }
                else {
                    string componentName = DOMUtil.GetAttrValue(child, SchemaSymbols.ATT_NAME);
                    if (componentName.Length == 0) {
                        continue;
                    }
                    int componentType = GetOverrideType(localName);
                    if (componentType == 0) {
                        continue;
                    }
                    OverrideElement newNode = GetMatchingOverrideElement(componentType, componentName);
                    Element oldNode = child;
                    //check if element needs to be overridden
                    if (newNode != null){
                        child = PerformDOMOverride(overridenSchemaRoot, newNode.originalElement, oldNode);
                        if (!child.IsEqualNode(oldNode)) {
                            hasPerformedTransformations = true;
                        }

                        if (isOverrideRoot){
                            newNode.overrideCloned = true;
                        }
                    }
                }
            }
        }

        /// <summary>Register elements of the <override> schema component for later processing</summary>
        private void FillOverrideElementMap(Element overrideElement)
        {
            for (Element child = DOMUtil.GetFirstChildElement(overrideElement);
                 child != null;
                 child = DOMUtil.GetNextSiblingElement(child)){

                string localName = GetLocalName(child);
                if (localName.Equals(SchemaSymbols.ELT_ANNOTATION, StringComparison.Ordinal)){
                    continue;
                }
                else {
                    int componentOverrideType = GetOverrideType(localName);
                    if (componentOverrideType != 0) {
                        AddOverrideElement(componentOverrideType, child);
                    }
                    else {
                        fSchemaHandler.ReportSchemaError("s4s-elt-must-match.1", new object[]{"override", "(annotation | (simpleType | complexType | group | attributeGroup | element | attribute | notation))*", DOMUtil.GetLocalName(child)}, child);
                    }
                }
            }
        }

        /// <summary>Create a new OverrideElemnt and record it into <override> components</summary>
        private void AddOverrideElement(int componentType, Element elem)
        {
            string cName = DOMUtil.GetAttrValue(elem, SchemaSymbols.ATT_NAME);
            Hashtable cMap = fOverrideComponentsMap[componentType];
            if (cMap[cName] != null) {
                fSchemaHandler.ReportSchemaError("sch-props-correct.2", new object []{cName}, elem);
            }
            else {
                OverrideElement e = new OverrideElement(componentType, elem,cName);
                fOverrideComponents.Add(e);
                cMap[cName] = e;
            }
        }

        /// <summary>
        /// Check for override transformations with respect to the current schema Element
        /// in the overriden schema Document
        /// </summary>
        private OverrideElement GetMatchingOverrideElement(int componentType, string cName)
        {
            Iterator iter = fOverrideComponents.ToIterator();
            while (iter.HasNext()) {
                OverrideElement oElem = (OverrideElement) iter.Next();
                if (oElem.componentType == componentType && oElem.cName.Equals(cName, StringComparison.Ordinal)) {
                    return oElem;
                }
            }

            return null;
        }

        private int GetOverrideType(string localName)
        {
            if (localName.Equals(SchemaSymbols.ELT_SIMPLETYPE, StringComparison.Ordinal)){
                return OVERRIDE_SIMPLE_TYPE;
            }
            else if (localName.Equals(SchemaSymbols.ELT_COMPLEXTYPE , StringComparison.Ordinal)){
                return OVERRIDE_COMPLEX_TYPE;
            }
            else if (localName.Equals(SchemaSymbols.ELT_ATTRIBUTEGROUP, StringComparison.Ordinal) ){
                return OVERRIDE_ATTRIBUTE_GROUP;
            }
            else if (localName.Equals(SchemaSymbols.ELT_GROUP, StringComparison.Ordinal)){
                return OVERRIDE_GROUP;
            }
            else if (localName.Equals(SchemaSymbols.ELT_ELEMENT, StringComparison.Ordinal)){
                return OVERRIDE_ELEMENT;
            }
            else if (localName.Equals(SchemaSymbols.ELT_NOTATION, StringComparison.Ordinal)){
                return OVERRIDE_NOTATION;
            }
            else if (localName.Equals(SchemaSymbols.ELT_ATTRIBUTE, StringComparison.Ordinal)){
                return OVERRIDE_ATTRIBUTE;
            }

            return 0;
        }

        /// <summary>produce a schema B' identical to the overridden schema document B for override transformations</summary>
        private Document CloneOverridenSchema(Element overridenRoot)
        {
            Document newDoc = fDOMImpl.CreateDocument(null, null, null);
            Node newRoot = newDoc.ImportNode(overridenRoot, true);

            // Document URI need to be set for proper schema resolving
            newDoc.DocumentURI = overridenRoot.OwnerDocument.DocumentURI;
            newDoc.AppendChild(newRoot);

            return newDoc;
        }

        /// <summary>Create a node identical to the given node</summary>
        private Node GetChildClone(Node child)
        {
            return fOverridenDoc.ImportNode(child,true);
        }

        /// <summary>Perform merge override transformations on <override> element</summary>
        private void MergeOverride(Element overrideElement)
        {
            Iterator iter = fOverrideComponents.ToIterator();
            while (iter.HasNext()){
                OverrideElement oElem = (OverrideElement) iter.Next();
                if (!oElem.overrideCloned){
                    overrideElement.AppendChild(GetChildClone(oElem.originalElement));
                    hasPerformedTransformations = true;
                }
                else {
                    oElem.overrideCloned = false;
                }
            }
        }

        /// <summary>
        /// Perform general override transformations on <override> element
        /// replace current element with the new override element
        /// </summary>
        private Element PerformDOMOverride(Element overridenSchemaRoot, Element overrideNode, Element oldNode)
        {
            Element clonedNode = (Element)GetChildClone(overrideNode);
            overridenSchemaRoot.ReplaceChild(clonedNode,oldNode);
            return clonedNode;
        }

        private string GetLocalName(Node node)
        {
            string localName = "";
            localName = DOMUtil.GetLocalName(node);
            if(localName.IndexOf(":", StringComparison.Ordinal) > -1){
                return localName.JavaSplit(":")[1];
            }

            return localName;
        }

        /// <summary>
        /// Override Element class
        ///
        /// Used to store override elements and properties for later processing
        /// </summary>
        private sealed class OverrideElement
        {
            internal readonly int componentType;

            internal readonly Element originalElement;

            internal readonly string cName;

            internal bool overrideCloned = false;

            internal OverrideElement(int componentType, Element elem, string cName)
            {
                this.componentType = componentType;
                originalElement = elem;
                this.cName = cName;
            }
        }
    }
}
