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
// (org/apache/xerces/impl/xs/traversers/XSDocumentInfo.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// Objects of this class hold all information peculiar to a
    /// particular XML Schema document.  This is needed because
    /// namespace bindings and other settings on the <schema/> element
    /// affect the contents of that schema document alone.
    /// </summary>
    public class XSDocumentInfo // PORT: public in C#: a wider member signature uses it (Java: narrower access).
    {
        // Data
        protected internal SchemaNamespaceSupport fNamespaceSupport;

        protected internal SchemaNamespaceSupport fNamespaceSupportRoot;

        protected internal JavaStack SchemaNamespaceSupportStack = new JavaStack();

        // schema's attributeFormDefault
        protected internal bool fAreLocalAttributesQualified;

        // elementFormDefault
        protected internal bool fAreLocalElementsQualified;

        // [block | final]Default
        protected internal short fBlockDefault;

        protected internal short fFinalDefault;

        // targetNamespace
        internal string fTargetNamespace;

        // xpathDefaultNamespace
        internal string fXpathDefaultNamespace;

        internal bool fXpathDefaultNamespaceIs2PoundDefault;

        // represents whether this is a chameleon schema (i.e., whether its TNS is natural or comes from without)
        protected internal bool fIsChameleonSchema;

        // the root of the schema Document tree itself
        protected internal Element fSchemaElement;

        // all namespaces that this document can refer to
        internal ArrayList fImportedNS = new ArrayList();

        protected internal ValidationState fValidationContext = new ValidationState();

        internal SymbolTable fSymbolTable = null;

        // attribute checker to which we'll return the attributes
        // once we've been told that we're done with them
        protected internal XSAttributeChecker fAttrChecker;

        // array of objects on the schema's root element.  This is null
        // once returnSchemaAttrs has been called.
        protected internal object[] fSchemaAttrs;

        // list of annotations contained in the schema document. This is null
        // once removeAnnotations has been called.
        protected internal XSAnnotationInfo fAnnotations = null;

        // defaultAttributes and its corresponding attribute group
        internal QName fDefaultAttributes = null;

        internal XSAttributeGroupDecl fDefaultAGroup = null;

        // defaultOpenContent
        internal XSOpenContentDecl fDefaultOpenContent = null;

        // dataype xml version
        internal short fDatatypeXMLVersion;

        // note that the caller must ensure to call returnSchemaAttrs()
        // to avoid memory leaks!
        internal XSDocumentInfo(Element schemaRoot, XSAttributeChecker attrChecker, SymbolTable symbolTable, TypeValidatorHelper typeValidatorHelper, short datatypeXMLVersion)
        {

            fSchemaElement = schemaRoot;
            fNamespaceSupport = new SchemaNamespaceSupport(schemaRoot, symbolTable);
            fNamespaceSupport.Reset();
            fIsChameleonSchema = false;

            fSymbolTable = symbolTable;
            fAttrChecker = attrChecker;
            fDatatypeXMLVersion = datatypeXMLVersion;

            if (schemaRoot != null) {
                Element root = schemaRoot;

                // set namespace support
                fValidationContext.SetNamespaceSupport(fNamespaceSupport);
                fValidationContext.SetSymbolTable(symbolTable);
                fValidationContext.TypeValidatorHelper = typeValidatorHelper;
                fValidationContext.DatatypeXMLVersion = datatypeXMLVersion;

                // get the target namespace
                fTargetNamespace = attrChecker.CheckTargetNamespace(root, this);

                fSchemaAttrs = attrChecker.CheckAttributes(root, true, this);
                // schemaAttrs == null means it's not an <xsd:schema> element
                // throw an exception, but we don't know the document systemId,
                // so we leave that to the caller.
                if (fSchemaAttrs == null) {
                    throw new XMLSchemaException(null, null);
                }
                fAreLocalAttributesQualified =
                    ((XInt)fSchemaAttrs[XSAttributeChecker.ATTIDX_AFORMDEFAULT]).IntValue() == SchemaSymbols.FORM_QUALIFIED;
                fAreLocalElementsQualified =
                    ((XInt)fSchemaAttrs[XSAttributeChecker.ATTIDX_EFORMDEFAULT]).IntValue() == SchemaSymbols.FORM_QUALIFIED;
                fBlockDefault =
                    ((XInt)fSchemaAttrs[XSAttributeChecker.ATTIDX_BLOCKDEFAULT]).ShortValue();
                fFinalDefault =
                    ((XInt)fSchemaAttrs[XSAttributeChecker.ATTIDX_FINALDEFAULT]).ShortValue();
                fXpathDefaultNamespace =
                    (string)fSchemaAttrs[XSAttributeChecker.ATTIDX_XPATHDEFAULTNS];
                fXpathDefaultNamespaceIs2PoundDefault =
                    ((bool?) fSchemaAttrs[XSAttributeChecker.ATTIDX_XPATHDEFAULTNS_TWOPOUNDDFLT]).Value;

                fNamespaceSupportRoot = new SchemaNamespaceSupport(fNamespaceSupport);

                fDefaultAttributes = (QName) fSchemaAttrs[XSAttributeChecker.ATTIDX_DEFAULTATTRIBUTES];

                //set namespace support
                //fValidationContext.setNamespaceSupport(fNamespaceSupport);
                //fValidationContext.setSymbolTable(symbolTable);

                // pass null as the schema document, so that the namespace
                // context is not popped.

                // don't return the attribute array yet!
                //attrChecker.returnAttrArray(schemaAttrs, null);
            }
        }

        // backup the current ns support, and use the one passed-in.
        // if no ns support is passed-in, use the one for <schema> element
        internal virtual void BackupNSSupport(SchemaNamespaceSupport nsSupport)
        {
            SchemaNamespaceSupportStack.Push(fNamespaceSupport);
            if (nsSupport == null)
                nsSupport = fNamespaceSupportRoot;
            fNamespaceSupport = new SchemaNamespaceSupport(nsSupport);

            fValidationContext.SetNamespaceSupport(fNamespaceSupport);
        }

        internal virtual void RestoreNSSupport()
        {
            fNamespaceSupport = (SchemaNamespaceSupport)SchemaNamespaceSupportStack.Pop();
            fValidationContext.SetNamespaceSupport(fNamespaceSupport);
        }

        // some Object methods
        public override string ToString()
        {
            StringBuilder buf = new StringBuilder();
            if (fTargetNamespace == null) {
                buf.Append("no targetNamespace");
            }
            else {
                buf.Append("targetNamespace is ");
                buf.Append(fTargetNamespace);
            }
            Document doc = (fSchemaElement != null) ? fSchemaElement.OwnerDocument : null;
            if (doc is LiquidTechnologies.Xerces.Impl.Xs.Opti.SchemaDOM) {
                string documentURI = doc.DocumentURI;
                if (documentURI != null && documentURI.Length > 0) {
                    buf.Append(" :: schemaLocation is ");
                    buf.Append(documentURI);
                }
            }
            return buf.ToString();
        }

        public virtual void AddAllowedNS(string @namespace)
        {
            fImportedNS.Add(@namespace == null ? "" : @namespace);
        }

        public virtual bool IsAllowedNS(string @namespace)
        {
            return fImportedNS.Contains(@namespace == null ? "" : @namespace);
        }

        // store whether we have reported an error about that this document
        // can't access components from the given namespace
        private ArrayList fReportedTNS = null;

        // check whether we need to report an error against the given uri.
        // if we have reported an error, then we don't need to report again;
        // otherwise we reported the error, and remember this fact.
        internal bool NeedReportTNSError(string uri)
        {
            if (fReportedTNS == null)
                fReportedTNS = new ArrayList();
            else if (fReportedTNS.Contains(uri))
                return false;
            fReportedTNS.Add(uri);
            return true;
        }

        // return the attributes on the schema element itself:
        internal virtual object[] SchemaAttrs
        {
            get
            {
                return fSchemaAttrs;
            }
        }

        // deallocate the storage set aside for the schema element's
        // attributes
        internal virtual void ReturnSchemaAttrs()
        {
            fAttrChecker.ReturnAttrArray(fSchemaAttrs, null);
            fSchemaAttrs = null;
        }

        // adds an annotation to the list of annotations
        internal virtual void AddAnnotation(XSAnnotationInfo info)
        {
            info.next = fAnnotations;
            fAnnotations = info;
        }

        // returns the list of annotations conatined in the
        // schema document or null if the document contained no annotations.
        internal virtual XSAnnotationInfo Annotations
        {
            get
            {
                return fAnnotations;
            }
        }

        // removes reference to annotation list
        internal virtual void RemoveAnnotations()
        {
            fAnnotations = null;
        }
    }
}
