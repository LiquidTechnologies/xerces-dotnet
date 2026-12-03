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
// (org/apache/xerces/impl/xs/traversers/XSDUniqueOrKeyTraverser.java, commit d1046958).

using System;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Identity;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// This class contains code that is used to traverse both <key>s and
    /// <unique>s.
    /// </summary>
    internal class XSDUniqueOrKeyTraverser : XSDAbstractIDConstraintTraverser
    {
        public XSDUniqueOrKeyTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        internal virtual void Traverse(Element uElem, XSElementDecl element, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // General Attribute Checking
            object[] attrValues = fAttrChecker.CheckAttributes(uElem, false, schemaDoc);

            // create identity constraint
            string uName = (string)attrValues[XSAttributeChecker.ATTIDX_NAME];

            if(uName == null){
                ReportSchemaError("s4s-att-must-appear", new object [] {DOMUtil.GetLocalName(uElem) , SchemaSymbols.ATT_NAME }, uElem);
                //return this array back to pool
                fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                return;
            }

            UniqueOrKey uniqueOrKey = null;
            if(DOMUtil.GetLocalName(uElem).Equals(SchemaSymbols.ELT_UNIQUE, StringComparison.Ordinal)) {
                uniqueOrKey = new UniqueOrKey(schemaDoc.fTargetNamespace, uName, element.fName, XSIDCDefinitionConstants.IC_UNIQUE);
            } else {
                uniqueOrKey = new UniqueOrKey(schemaDoc.fTargetNamespace, uName, element.fName, XSIDCDefinitionConstants.IC_KEY);
            }
            // it's XSDElementTraverser's job to ensure that there's no
            // duplication (or if there is that restriction is involved
            // and there's identity).

            // If errors occurred in traversing the identity constraint, then don't
            // add it to the schema, to avoid errors when processing the instance.
            if (TraverseIdentityConstraint(uniqueOrKey, uElem, schemaDoc, attrValues)) {
                // and stuff this in the grammar
                if (grammar.GetIDConstraintDecl(uniqueOrKey.IdentityConstraintName) == null) {
                    grammar.AddIDConstraintDecl(element, uniqueOrKey);
                }

                string loc = fSchemaHandler.SchemaDocument2SystemId(schemaDoc);
                IdentityConstraint idc = grammar.GetIDConstraintDecl(uniqueOrKey.IdentityConstraintName, loc);
                if (idc == null) {
                    grammar.AddIDConstraintDecl(element, uniqueOrKey, loc);
                }

                // handle duplicates
                if (fSchemaHandler.fTolerateDuplicates) {
                    if (idc != null) {
                        if (idc is UniqueOrKey) {
                            #pragma warning disable CS1717 // PORT: self-assignment in the Java source
                            uniqueOrKey = (UniqueOrKey) uniqueOrKey;
                            #pragma warning restore CS1717
                        }
                    }
                    fSchemaHandler.AddIDConstraintDecl(uniqueOrKey);
                }
            }

            // and fix up attributeChecker
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
        }

        // traverse(Element,XSDElementDecl,XSDocumentInfo, SchemaGrammar)
    }
}
