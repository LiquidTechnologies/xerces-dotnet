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
// (org/apache/xerces/impl/xs/traversers/XSDKeyrefTraverser.java, commit d1046958).

using System;
using LiquidTechnologies.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Identity;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>This class contains code that is used to traverse <keyref>s.</summary>
    internal class XSDKeyrefTraverser : XSDAbstractIDConstraintTraverser
    {
        public XSDKeyrefTraverser(XSDHandler handler, XSAttributeChecker gAttrCheck) : base(handler, gAttrCheck)
        {
        }

        internal virtual void Traverse(Element krElem, XSElementDecl element, XSDocumentInfo schemaDoc, SchemaGrammar grammar)
        {

            // General Attribute Checking
            object[] attrValues = fAttrChecker.CheckAttributes(krElem, false, schemaDoc);

            // create identity constraint
            string krName = (string)attrValues[XSAttributeChecker.ATTIDX_NAME];
            if(krName == null){
                ReportSchemaError("s4s-att-must-appear", new object [] {SchemaSymbols.ELT_KEYREF , SchemaSymbols.ATT_NAME }, krElem);
                //return this array back to pool
                fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                return;
            }
            QName kName = (QName)attrValues[XSAttributeChecker.ATTIDX_REFER];
            if(kName == null){
                ReportSchemaError("s4s-att-must-appear", new object [] {SchemaSymbols.ELT_KEYREF , SchemaSymbols.ATT_REFER }, krElem);
                //return this array back to pool
                fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                return;
            }

            UniqueOrKey key = null;
            IdentityConstraint ret = (IdentityConstraint)fSchemaHandler.GetGlobalDecl(schemaDoc, XSDHandler.IDENTITYCONSTRAINT_TYPE, kName, krElem);
            // if ret == null, we've already reported an error in getGlobalDecl
            // we report an error only when ret != null, and the return type keyref
            if (ret != null) {
                if (ret.Category == XSIDCDefinitionConstants.IC_KEY ||
                    ret.Category == XSIDCDefinitionConstants.IC_UNIQUE) {
                    key = (UniqueOrKey)ret;
                } else {
                    ReportSchemaError("src-resolve", new object[]{kName.rawname, "identity constraint key/unique"}, krElem);
                }
            }

            if(key == null) {
                fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
                return;
            }

            KeyRef keyRef = new KeyRef(schemaDoc.fTargetNamespace, krName, element.fName, key);

            // If errors occurred in traversing the identity constraint, then don't
            // add it to the schema, to avoid errors when processing the instance.
            if (TraverseIdentityConstraint(keyRef, krElem, schemaDoc, attrValues)) {
                //Schema Component Constraint: Identity-constraint Definition Properties Correct
                //2 If the {identity-constraint category} is keyref, the cardinality of the {fields} must equal that of the {fields} of the {referenced key}.
                if(key.FieldCount != keyRef.FieldCount) {
                    ReportSchemaError("c-props-correct.2" , new object [] {krName,key.IdentityConstraintName}, krElem);
                } else {
                    // add key reference to element decl
                    // and stuff this in the grammar
                    if (grammar.GetIDConstraintDecl(keyRef.IdentityConstraintName) == null) {
                        grammar.AddIDConstraintDecl(element, keyRef);
                    }

                    // also add it to extended map
                    string loc = fSchemaHandler.SchemaDocument2SystemId(schemaDoc);
                    IdentityConstraint idc = grammar.GetIDConstraintDecl(keyRef.IdentityConstraintName, loc);
                    if (idc  == null) {
                        grammar.AddIDConstraintDecl(element, keyRef, loc);
                    }

                    // handle duplicates
                    if (fSchemaHandler.fTolerateDuplicates) {
                        if (idc  != null) {
                            if (idc is KeyRef) {
                                keyRef = (KeyRef) idc;
                            }
                        }
                        fSchemaHandler.AddIDConstraintDecl(keyRef);
                    }
                }
            }

            // and put back attributes
            fAttrChecker.ReturnAttrArray(attrValues, schemaDoc);
        }

        // traverse(Element,int,XSDocumentInfo, SchemaGrammar)
    }
}
