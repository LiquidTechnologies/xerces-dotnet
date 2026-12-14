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
// (org/apache/xerces/impl/xs/alternative/Test.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Xpath;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using XPath = LiquidTechnologies.XPath2.Processor.Ast.XPath;

namespace LiquidTechnologies.Xerces.Impl.Xs.Alternative
{
    /// <summary>Representation of XML Schema 1.1 'type alternatives', "test" attribute.</summary>
    public class Test : AbstractXPath2EngineImpl
    {
        /// <summary>The type alternative to which the test belongs</summary>
        protected internal readonly XSTypeAlternativeImpl fTypeAlternative;

        /// <summary>String representation of the XPath</summary>
        protected internal readonly string fExpression;

        /// <summary>Xerces-J native XPath 2.0 subset expression object.</summary>
        protected internal readonly XPath20 fXPath;

        /// <summary>XPath 2.0 expression. Eclipse XPath 2.0 expression object.</summary>
        protected internal readonly XPath fEclipseXPathImpl;

        /// <summary>XPath 2.0 namespace context. Derived from XSDocumentInfo in XSD traversers.</summary>
        protected internal readonly NamespaceSupport fXPath2NamespaceContext;

        /// <summary>Constructs a "test" for type alternatives</summary>
        public Test(XPath20 xpath, XSTypeAlternativeImpl typeAlternative, NamespaceSupport namespaceContext)
        {
            fXPath = xpath;
            fExpression = xpath == null ? "" : xpath.XPathStrValue;
            fEclipseXPathImpl = null;
            fTypeAlternative = typeAlternative;
            fXPath2NamespaceContext = namespaceContext;
        }

        /*
        * Constructs a "test" for type alternatives. An overloaded constructor, for Eclipse XPath processor.
        */
        public Test(XPath xpath, string expression, XSTypeAlternativeImpl typeAlternative, NamespaceSupport namespaceContext)
        {
            fXPath = null;
            fExpression = expression == null ? "" : expression;
            fEclipseXPathImpl = xpath;
            fTypeAlternative = typeAlternative;
            fXPath2NamespaceContext = namespaceContext;
        }

        public virtual NamespaceSupport NamespaceContext
        {
            get
            {
                return fXPath2NamespaceContext;
            }
        }

        public virtual XSTypeAlternativeImpl TypeAlternative
        {
            get
            {
                return fTypeAlternative;
            }
        }

        /*
        * Returns the test XPath expression object. Return the native Xerces XPath object or the
        * Eclipse XPath object, whichever is available.
        */
        public virtual object GetXPath()
        {
            object xpath = null;

            if (fXPath != null) {
                xpath = fXPath;
            } else if (fEclipseXPathImpl != null) {
                xpath = fEclipseXPathImpl;
            }

            return xpath;
        }

        /// <summary>Evaluate the test expression with respect to the specified element and its attributes</summary>
        public virtual bool EvaluateTest(QName element, XMLAttributes attributes, NamespaceContext instanceNamespaceContext, string expandedSystemId)
        {
            if (fXPath != null) {
                return fXPath.EvaluateTest(element, attributes);
            } else if (fEclipseXPathImpl != null) {
                return EvaluateTestWithEclipseXPathEngine(element, attributes, instanceNamespaceContext, expandedSystemId);
            }
            else {
                return false;
            }
        }

        public override string ToString()
        {
            return fExpression;
        }

        /*
        * Evaluate the XPath "test" expression on an XDM instance, for CTA evaluation.
        * Uses Eclipse XPath 2.0 engine for the evaluation.
        */
        private bool EvaluateTestWithEclipseXPathEngine(QName element, XMLAttributes attributes, NamespaceContext instanceNamespaceContext, string expandedSystemId)
        {

            bool evaluationResult = false;

            try {
                // an untyped PSVI DOM tree (consisting only of the top most element node and it's attributes) is constructed,
                // to provide to XPath engine for evaluation.
                Document document = new PSVIDocumentImpl();
                document.DocumentURI = expandedSystemId; // an approximation (the URI of the parent document) of the document URI for this <alternative>, document tree
                Element elem = new PSVIElementNSImpl((CoreDocumentImpl) document, element.uri, element.rawname);
                for (int attrIndx = 0; attrIndx < attributes.Length; attrIndx++) {
                    PSVIAttrNSImpl attrNode = new PSVIAttrNSImpl((PSVIDocumentImpl)document, attributes.GetURI(attrIndx), attributes.GetQName(attrIndx));
                    attrNode.NodeValue = attributes.GetValue(attrIndx);
                    elem.SetAttributeNode(attrNode);
                }

                // add in-scope namespaces on the document tree
                Enumeration currPrefixes = instanceNamespaceContext.AllPrefixes;
                while (currPrefixes.HasMoreElements()) {
                    string prefix = (string)currPrefixes.NextElement();
                    string nsUri = instanceNamespaceContext.GetURI(prefix);
                    if (!(XMLConstants.XML_NS_PREFIX.Equals(prefix, StringComparison.Ordinal) || XMLConstants.XMLNS_ATTRIBUTE.Equals(prefix, StringComparison.Ordinal))) {
                       string attrName = (prefix!=null && !SchemaSymbols.EMPTY_STRING.Equals(prefix, StringComparison.Ordinal)) ? XMLConstants.XMLNS_ATTRIBUTE+":"+prefix : XMLConstants.XMLNS_ATTRIBUTE;
                       elem.SetAttribute(attrName, nsUri);
                    }
                }

                document.AppendChild(elem);

                // construct parameter values for eclipse xpath processor
                IDictionary eclipseXpathParams = new Hashtable();
                eclipseXpathParams[Constants.XPATH2_NAMESPACE_CONTEXT] = fXPath2NamespaceContext;
                eclipseXpathParams[Constants.IS_CTA_EVALUATOR] = true;
                DynamicContext xpath2DynamicContext = InitXPath2DynamicContext(null, document, eclipseXpathParams);
                xpath2DynamicContext.Set_base_uri(fTypeAlternative.BaseURI); // set base-uri property in XPath2 static context, to the URI of XSD document
                if (fTypeAlternative.fXPathDefaultNamespace != null) {
                    AddNamespaceBindingToXPath2DynamicContext(null, fTypeAlternative.fXPathDefaultNamespace);
                }
                evaluationResult = EvaluateXPathExpr(fEclipseXPathImpl, elem);
            }
            catch (Exception) {
                evaluationResult = false;
            }

            return evaluationResult;
        }

        // evaluateTestWithEclipseXPathEngine
    }
}
