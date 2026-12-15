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
// (org/apache/xerces/impl/xs/AbstractXPath2EngineImpl.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Functions;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xs.Assertion;
using LiquidTechnologies.Xerces.Impl.Xs.Traversers;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// A class providing common services for XPath expression evaluation, using
    /// "Eclipse XPath 2.0" engine (https://www.eclipse.org/webtools).
    /// </summary>
    public class AbstractXPath2EngineImpl
    {
        private DynamicContext fXpath2DynamicContext = null;

        private Document fDomDoc = null;

        /*
        * Initialize the XPath 2.0 engine's dynamic context. This also initializes the XPath engine's static
        * context as well, since dynamic context is inherited from the static context.
        */
        public virtual DynamicContext InitXPath2DynamicContext(XSModel schema, Document document, IDictionary xpathEngineParams)
        {

            fXpath2DynamicContext = new DefaultDynamicContext(schema, document);

            // populate the "XPath 2 engine" static context, with namespace bindings derived from the XML Schema document
            NamespaceSupport xpath2NamespaceContext = (NamespaceSupport) xpathEngineParams[Constants.XPATH2_NAMESPACE_CONTEXT];
            bool? isCtaEvaluator = (bool?)xpathEngineParams[Constants.IS_CTA_EVALUATOR];
            if (isCtaEvaluator != null && isCtaEvaluator.Value) {
               // check if the call to this method came from CTA evaluator. needs special treatment for handling namespace context.
               string[] namespaceBindingInfo = xpath2NamespaceContext.NamespaceBindingInfo;
               IList prefixes = GetPrefixesXS11CTA(namespaceBindingInfo);
               for (int prfxIdx = 0; prfxIdx < prefixes.Count; prfxIdx++) {
                   string prefix = (string)prefixes[prfxIdx];
                   AddNamespaceBindingToXPath2DynamicContext(prefix, GetURIXS11CTA(prefix, namespaceBindingInfo));
               }
            }
            else {
                Enumeration currPrefixes = xpath2NamespaceContext.AllPrefixes;
                while (currPrefixes.HasMoreElements()) {
                    string prefix = (string)currPrefixes.NextElement();
                    AddNamespaceBindingToXPath2DynamicContext(prefix, xpath2NamespaceContext.GetURI(prefix));
                }
                AddNamespaceBindingToXPath2DynamicContext(XMLConstants.XML_NS_PREFIX, XMLConstants.XML_NS_URI);
            }
            fXpath2DynamicContext.Add_function_library(new FnFunctionLibrary());
            fXpath2DynamicContext.Add_function_library(new XSCtrLibrary());
            fDomDoc = document;

            return fXpath2DynamicContext;
        }

        // initXPath2DynamicContext
        
        
        /*
        * Add namespace binding to XPath 2.0 dynamic context.
        */
        protected internal virtual void AddNamespaceBindingToXPath2DynamicContext(string prefix, string uri)
        {
            fXpath2DynamicContext.Add_namespace(prefix, uri);
        }

        // addNamespaceBindingToXPath2DynamicContext
        
        
        /*
        * Evaluate XPath expression using the XPath2 engine.
        */
        protected internal virtual bool EvaluateXPathExpr(XPath xpathObject, Element contextNode)
        {

            StaticChecker sc = new StaticNameResolver(fXpath2DynamicContext);
            sc.Check(xpathObject);
            Evaluator xpath2Evaluator = null;
            if (contextNode != null) {
                // for assertions and CTA, root node of XDM tree is the initial context element
                xpath2Evaluator = new DefaultEvaluator(fXpath2DynamicContext, fDomDoc, fDomDoc.DocumentElement);
                // change evaluation focus to the top most element
                ResultSequence contextNodeResultSet = ResultSequenceFactory.Create_new();
                contextNodeResultSet.Add(new ElementType(contextNode));
                fXpath2DynamicContext.Set_focus(new Focus(contextNodeResultSet));
            }
            else {
               xpath2Evaluator = new DefaultEvaluator(fXpath2DynamicContext, null);
            }

            ResultSequence resultSeq = xpath2Evaluator.Evaluate(xpathObject);

            bool result = false;
            if (resultSeq == null) {
                result = false;
            } else if (resultSeq.Size() == 1) {
                AnyType rsReturn = resultSeq.Get(0);
                if (rsReturn is XSBoolean) {
                    XSBoolean returnResultBool = (XSBoolean) rsReturn;
                    result = returnResultBool.Value();
                } else {
                    result = false;
                }
            } else {
                result = false;
            }

            return result;
        }

        // evaluateXPathExpr
        
        
        /*
        * Compile an XPath string and return the compiled XPath expression.
        */
        protected internal virtual XPath CompileXPathStr(string xpathStr, XSAssertImpl assertImpl, XSDHandler fSchemaHandler, Element schemaContextElem)
        {

            XPathParser xpathParser = new JFlexCupParser();
            XPath xpathObject = null;

            try {
                xpathObject = xpathParser.Parse("boolean(" + xpathStr + ")", true);
            } catch (XPathParserException ex) {
                // XPath parser exception
                if (SchemaSymbols.XS11_XPATHEXPR_COMPILE_WRN_MESG_1.Equals(ex.Message, StringComparison.Ordinal)) {
                    fSchemaHandler.ReportSchemaWarning("cvc-xpath.3.13.4.2b", new object[] {assertImpl.Test.XPathStr, XS11TypeHelper.GetSchemaTypeName(assertImpl.TypeDefinition)}, schemaContextElem);
                }
                else {
                    fSchemaHandler.ReportSchemaError("cvc-xpath.3.13.4.2a", new object[] {assertImpl.Test.XPathStr, XS11TypeHelper.GetSchemaTypeName(assertImpl.TypeDefinition)}, schemaContextElem);
                }
            }

            return xpathObject;
        }

        // compileXPathStr
        
        
        /*
        * Get in-scope namespace prefixes. special handling for CTA.
        */
        private IList GetPrefixesXS11CTA(string[] namespaceBindingInfo)
        {
            IList prefixes = new ArrayList();
            for (int prefixIdx = 0; prefixIdx < namespaceBindingInfo.Length && namespaceBindingInfo[prefixIdx] != null; prefixIdx += 2) {
                prefixes.Add(namespaceBindingInfo[prefixIdx]);
            }
            return prefixes;
        }

        // getPrefixesXS11CTA
        
        
        /*
        * Get an URI for a particular in-scope namespace prefix. special handling for CTA.
        */
        private string GetURIXS11CTA(string prefix, string[] namespaceBindingInfo)
        {
            string uri = null;
            for (int prefixIdx = 0; prefixIdx < namespaceBindingInfo.Length && namespaceBindingInfo[prefixIdx] != null; prefixIdx += 2) {
               if (prefix.Equals(namespaceBindingInfo[prefixIdx], StringComparison.Ordinal)) {
                   uri = namespaceBindingInfo[prefixIdx + 1];
                   break;
               }
            }
            return uri;
        }

        // getURIXS11CTA
    }
}
