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
// (org/apache/xerces/impl/xs/traversers/OverrideTransformationManager.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    public sealed class OverrideTransformationManager
    {
        // public static data
        public const int STATE_INCLUDE = 1;

        public const int STATE_CONTINUE = 2;

        public const int STATE_DUPLICATE = 3;

        public const int STATE_COLLISION = 4;

        // private static data
        private static string[] fGlobalComponentNames = {
        SchemaSymbols.ELT_ATTRIBUTEGROUP,
        SchemaSymbols.ELT_ATTRIBUTE,
        SchemaSymbols.ELT_COMPLEXTYPE,
        SchemaSymbols.ELT_SIMPLETYPE,
        SchemaSymbols.ELT_ELEMENT,
        SchemaSymbols.ELT_NOTATION,
        SchemaSymbols.ELT_GROUP
        };

        private static string[] fCompositeComponentNames = {
        SchemaSymbols.ELT_INCLUDE,
        SchemaSymbols.ELT_OVERRIDE,
        SchemaSymbols.ELT_REDEFINE 
        };

        // private data
        private OverrideTransformer fOverrideTransformationHandler;

        private readonly Hashtable fSystemId2ContextMap = new JavaNullKeyHashtable();

        private int fCurrentState = STATE_INCLUDE;

        private readonly XSDHandler fSchemaHandler;

        // Constructor
        public OverrideTransformationManager(XSDHandler handler, OverrideTransformer overrideHandler)
        {
            fSchemaHandler = handler;
            fOverrideTransformationHandler = overrideHandler;
        }

        /// <summary>Reset state</summary>
        public void Reset()
        {
            fCurrentState = STATE_INCLUDE;
            if (fSystemId2ContextMap.Count != 0) {
                fSystemId2ContextMap.Clear();
            }
        }

        /// <summary>
        /// Perform override transformations on target schema. If transformation
        /// takes place and we do not have a collision, we return the transformed
        /// schema. If no transformation and no collision, we return the original
        /// target schema, otherwise we return null to prevent the target schema
        /// from being added to the dependency list.
        /// </summary>
        public Element Transform(string schemaId, Element overrideElement, Element targetSchema)
        {
            Element transformedSchema;
            bool hasPerformedTransformations = false;

            // do transformations if an <override> element is parsed
            // else just an include/redefined scenario we want to check dependency only
            try {
                transformedSchema = fOverrideTransformationHandler.Transform(overrideElement,targetSchema);
            }
            catch (OverrideTransformException) {
                // NOTE: Exception is only throw when doing JAXP transformation
                //       For now, we just return the original schema
                return targetSchema;
            }

            if (transformedSchema != null) {
                hasPerformedTransformations = true;
            }
            else { // if no override transformations has taken place let transformed be the original
                transformedSchema = targetSchema;
            }

            // include current schema (transformed/not) into context
            string schemaIdString = NullToEmptyString(schemaId);
            if (CheckSchemaDependencies(schemaIdString, overrideElement, transformedSchema, hasPerformedTransformations)) {
                return transformedSchema;
            }

            return null;
        }

        /// <summary>Add a schema to the list of processed schemas.</summary>
        public void AddSchemaRoot(string schemaId, Element schemaRoot)
        {
            string schemaIdString = NullToEmptyString(schemaId);
            SetDocumentMapForSystemId(schemaIdString ,
                    CreateDocumentMap(schemaRoot,DocumentContext.IS_ORIGINAL));
        }

        /// <summary>Check original schema root for possible collision</summary>
        /// <param name="schemaId">The system id of the schema</param>
        /// <param name="schemaRoot">The root of the schema</param>
        public void CheckSchemaRoot(string schemaId, Element decl, Element schemaRoot)
        {
            string schemaIdString = NullToEmptyString(schemaId);

            if (IncludeSchemaDependencies(schemaIdString, schemaRoot, DocumentContext.IS_ORIGINAL)) {
                fCurrentState = STATE_INCLUDE;
                return;
            }

            DocumentContext dCtxt = GetDocumentMapForSystemId(schemaIdString);
            Iterator mappedRoots = dCtxt.SchemaArray;

            // for each schema root stored in the context compare for duplicates
            while (mappedRoots.HasNext()){
                Element mRoot = (Element) mappedRoots.Next();
                if (DocumentContext.IS_ORIGINAL == dCtxt.GetSchemaState(mRoot)) {
                    fCurrentState = STATE_DUPLICATE;
                    return;
                }
            }

            // We have a collision - schema id was overridden
            fCurrentState = STATE_COLLISION;
            fSchemaHandler.ReportSchemaError("src-override-collision.1", new object [] {
                    schemaId, DOMUtil.GetLocalName(decl)}, decl);
        }

        /// <summary>Return the state after immediate transformation</summary>
        public int CurrentState
        {
            get
            {
                return fCurrentState;
            }
        }

        /// <summary>Set <c>override</c> transformer</summary>
        /// <param name="overrideHandler"><c>override</c> transformer handler to set</param>
        public void SetOverrideHandler(OverrideTransformer overrideHandler)
        {
            fOverrideTransformationHandler = overrideHandler ;
        }

        /// <summary>
        /// Tries to create a Document Map for a schemaElement
        /// records different Schema Component Types within the created Document Map
        /// </summary>
        private DocumentContext CreateDocumentMap(Element schemaRootElement, bool? state)
        {
            DocumentContext dCtxt = new DocumentContext();
            dCtxt.AddSchemasToArray(schemaRootElement,state);

            return dCtxt;
        }

        public bool HasGlobalDecl(Element schemaRoot)
        {
            return HasComponentsTypes(schemaRoot, fGlobalComponentNames);
        }

        public bool HasCompositionalDecl(Element schemaRoot)
        {
            return HasComponentsTypes(schemaRoot, fCompositeComponentNames);
        }

        /// <summary>
        /// Check the dependency state of the given schema document (ie:-include it in the dependency list/not ,etc )
        /// during <override>'s and <include>'s
        /// There are four dependency states
        /// --> INCLUDE - first time inclusion to dependency tree
        /// --> CONTINUE - Ok to include into dependency tree
        /// --> COLLISION - there is a name collision between the current schema and the corresponding schemas in dependency tree
        /// --> DUPLICATE - Sometimes during overrides inclusion may be valid but would be repeated due to a cycle. This state indicates
        ///                 Transformer/caller to stop further inclusion of the schema
        ///
        /// Dependencies are first checked for the global elements of the current schema with respect to the corresponding schemas of the
        /// dependency tree. If no collisions are detected it checks for any cycles else indicate continuation with inclusion of current schema
        /// </summary>
        private bool CheckSchemaDependencies(string schemaId, Element decl, Element schemaRoot, bool hasTransformationsOnSchema)
        {
            bool? newSchemaState = (hasTransformationsOnSchema == true)
                ? DocumentContext.IS_TRANSFORMED : DocumentContext.IS_ORIGINAL;

            // First time to see the schema, we store the information and return
            if (IncludeSchemaDependencies(schemaId, schemaRoot,newSchemaState)) {
                fCurrentState = STATE_INCLUDE;
                return true;
            }

            // We have seen the schema before, so either it's the same or
            // we have a collision
            bool collisionState = false;
            DocumentContext dCtxt = GetDocumentMapForSystemId(schemaId);
            Iterator mappedRoots = dCtxt.SchemaArray;

            // for each schema root stored in the context compare for duplicates
            while (mappedRoots.HasNext()) {
                Element mRoot = (Element) mappedRoots.Next();
                if (CheckDuplicateElements(dCtxt,mRoot, schemaRoot, newSchemaState)){
                    // Either the schema is original and being referenced multiple
                    // times or we hit an override cycle
                    fCurrentState = STATE_DUPLICATE;
                    return false;
                }
                else {
                    collisionState = true;
                }
            } //end of while

            // if no duplicates were found ,here state can only be COLLISON or CONTINUE
            if (collisionState) {
                //check for any actual collison
                if (!HasGlobalDecl(schemaRoot)) {
                    dCtxt.AddSchemasToArray(schemaRoot);
                }
                else {
                    // We have a collision - schema id was previously included/redefined/overridden
                    fCurrentState = STATE_COLLISION;
                    fSchemaHandler.ReportSchemaError("src-override-collision.2", new object [] {
                            schemaId }, decl);
                    return false;
                }
            }//end of If

            fCurrentState = STATE_CONTINUE;
            return true;
        }

        /// <summary>Include this schema into the dependency map for the respective schema ID</summary>
        private bool IncludeSchemaDependencies(string schemaId, Element schemaRoot, bool? state)
        {
            if (!IsSchemaAlreadyTraversed(schemaId)){
                SetDocumentMapForSystemId(schemaId,CreateDocumentMap(schemaRoot,state));
                return true;
            }

            return false;
        }

        /// <summary>Check whether schema corresponding to this schema ID has already been included in the map</summary>
        private bool IsSchemaAlreadyTraversed(string schemaId)
        {
            return (fSystemId2ContextMap[schemaId] != null);
        }

        /// <summary>
        /// Checks for equality on two global components (with same name Attribute)
        ///       true --> if two components are equal in content
        ///       false --> otherwise
        /// </summary>
        private bool CheckDuplicateElements(DocumentContext dCtxt, Element contextComponent, Element newComponent, bool? stateNewSchema)
        {
            bool? stateCtxtElement = dCtxt.GetSchemaState(contextComponent);
            //if both schemas are transformed check #isEquals
            if (stateCtxtElement == DocumentContext.IS_TRANSFORMED && stateNewSchema == DocumentContext.IS_TRANSFORMED ){
                return CompareComponents(contextComponent,newComponent);
            }

            // if both schemas are original ==> compared schemas are duplicates
            // if one of the schemas is Transformed ==> then they are not duplicates hence possibility of Collision
            return (stateCtxtElement == DocumentContext.IS_ORIGINAL && stateNewSchema == DocumentContext.IS_ORIGINAL);
        }

        private bool CompareComponents(Element component1, Element component2)
        {
            //normalize two elements before comparing
            component1.Normalize();
            component2.Normalize();
            //perform a deep equality comparison on two nodes
            return component1.IsEqualNode(component2);
        }

        private DocumentContext GetDocumentMapForSystemId(string systemId)
        {
            return (DocumentContext) fSystemId2ContextMap[systemId];
        }

        private void SetDocumentMapForSystemId(string systemId, DocumentContext map)
        {
            fSystemId2ContextMap[systemId] = map;
        }

        private string NullToEmptyString(string input)
        {
            return (input == null) ? "" : input;
        }

        private bool HasComponentsTypes(Element schemaRoot, string[] types)
        {
            for (Element child = DOMUtil.GetFirstChildElement(schemaRoot);
                    child != null;
                    child = DOMUtil.GetNextSiblingElement(child)){
                string localName = GetLocalName(child);
                for(int i=0;i<types.Length;i++){
                    if(types[i].Equals(localName, StringComparison.Ordinal)){
                        return true;
                    }
                }
            }
            return false;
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
        /// A context to store schema related information related to any schema corresponding to a particular
        /// schemaId location
        /// It records ,
        /// --> global elements of a particular schema and
        /// --> override elements list corresponding to each schema with respect to a given schemaId location
        /// </summary>
        private sealed class DocumentContext
        {
            private readonly ArrayList fRootElementList = new ArrayList();

            private readonly Hashtable fSchema2StateMap = new JavaNullKeyHashtable();

            //indicate Transformation handler that this schema root is original
            internal static readonly bool? IS_ORIGINAL = true;

            //indicate Transformation handler that this schema root is transformed
            internal static readonly bool? IS_TRANSFORMED = false;

            internal DocumentContext()
            {
            }

            internal void AddSchemasToArray(Element schemaRoot)
            {
                fRootElementList.Add(schemaRoot);
            }

            internal void AddSchemasToArray(Element schemaRoot, bool? state)
            {
                AddSchemasToArray(schemaRoot);
                fSchema2StateMap[schemaRoot] = state;
            }

            internal bool? GetSchemaState(Element schemaRoot)
            {
                return ((bool?) fSchema2StateMap[schemaRoot]);
            }

            internal Iterator SchemaArray
            {
                get
                {
                    return fRootElementList.ToIterator();
                }
            }

            internal void Clear()
            {
                fRootElementList.Clear();
                fSchema2StateMap.Clear();
            }
        }
    }
}
