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
// (org/apache/xerces/impl/xs/assertion/XSAssertImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Traversers;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Assertion
{
    /// <summary>XML Schema 1.1 'assertion' component.</summary>
    public class XSAssertImpl : AbstractXPath2EngineImpl, XSAssert
    {
        // The kind of assertion this is
        private short fAssertKind = XSConstants.ASSERTION;

        // The type definition associated with the assertion component
        private XSTypeDefinition fTypeDefinition;

        // Xerces object representing the assert 'test' attribute
        private Test fTestExpr = null;

        // Compiled XPath 2.0 expression
        private XPath fCompiledXPathExpr = null;

        // Optional annotations
        private XSObjectList fAnnotations = null;

        // Default XPath namespace
        private string fXPathDefaultNamespace = null;

        // XPath 2.0 namespace context. Derived from XSDocumentInfo in Xerces schema "component traversers".
        private NamespaceSupport fXPath2NamespaceContext = null;

        // a non-null value of this object indicates that this assertion belongs to an attribute's schema type, and
        // value of this object would be the attribute's name.
        private string fAttrName = null;

        // a non-null value of this object indicates that this assertion belongs to an attribute's schema type, and
        // value of this object would be the attribute's value.
        private string fAttrValue = null;

        // XSDHandler object passed on from the Xerces XSModel traversers.
        private XSDHandler fSchemaHandler = null;

        // an user-defined message to provide to the user context, during assertion failures.
        private string fMessage = null;

        // represents the schema type's variety if an assertion belongs to a schema simpleType.
        private short fVariety = 0;

        /*
        * Class constructor.
        */
        public XSAssertImpl(XSTypeDefinition type, XSObjectList annotations, XSDHandler schemaHandler)
        {
            // an assert component corresponds to a schema type
            fTypeDefinition = type;

            fSchemaHandler = schemaHandler;
            fAnnotations = annotations;
        }

        public virtual void SetTest(Test expr, Element schemaContextElem)
        {
            fTestExpr = expr;
            // compile the XPath string, and keep compiled representation into this object for later use (this helps us to
            // optimize assertions evaluations).
            SetCompiledExpr(CompileXPathStr(expr.XPathStr, this, fSchemaHandler, schemaContextElem));
        }

        public virtual void SetCompiledExpr(XPath compiledXPathExpr)
        {
            fCompiledXPathExpr = compiledXPathExpr;
        }

        public virtual XSObjectList Annotations
        {
            get
            {
                return fAnnotations;
            }
            set
            {
                fAnnotations = value;
            }
        }

        public virtual string TestStr
        {
            get
            {
                return fTestExpr.XPathStr;
            }
        }

        public virtual XPath CompiledXPathExpr
        {
            get
            {
                return fCompiledXPathExpr;
            }
        }

        public virtual Test Test
        {
            get
            {
                return fTestExpr;
            }
        }

        public virtual XSTypeDefinition TypeDefinition
        {
            get
            {
                return fTypeDefinition;
            }
            set
            {
                fTypeDefinition = value;
            }
        }

        public virtual string XPathDefaultNamespace
        {
            get
            {
                return fXPathDefaultNamespace;
            }
            set
            {
                fXPathDefaultNamespace = value;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSObject.Name"/>
        public virtual string Name
        {
            get
            {
                return null;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSObject.Namespace"/>
        public virtual string Namespace
        {
            get
            {
                return null;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Xs.XSObject.NamespaceItem"/>
        public virtual XSNamespaceItem NamespaceItem
        {
            get
            {
                return null;
            }
        }

        public virtual short Type
        {
            get
            {
                return fAssertKind;
            }
        }

        public virtual string AttrName
        {
            get
            {
                return fAttrName;
            }
            set
            {
                this.fAttrName = value;
            }
        }

        public virtual string AttrValue
        {
            get
            {
                return fAttrValue;
            }
            set
            {
                this.fAttrValue = value;
            }
        }

        public virtual NamespaceSupport XPath2NamespaceContext
        {
            get
            {
                return fXPath2NamespaceContext;
            }
            set
            {
                fXPath2NamespaceContext = value;
            }
        }

        public virtual string Message
        {
            get
            {
                return fMessage;
            }
            set
            {
                this.fMessage = value;
            }
        }

        public virtual short Variety
        {
            get
            {
                return fVariety;
            }
            set
            {
                fVariety = value;
            }
        }

        public virtual XSDHandler SchemaHandler
        {
            get
            {
                return fSchemaHandler;
            }
        }

        public virtual short AssertKind
        {
            get
            {
                return fAssertKind;
            }
            // <summary>
            // Sets the kind of assertion this is. This could be one of the following:
            // -> an assertion from a complexType      :   XSConstants.ASSERTION
            // -> an assertion facet from a "complexType -> simpleContent"
            //                                         :   XSConstants.ASSERTION_FACET
            // -> an assertion facet from a simpleType :   XSConstants.ASSERTION_FACET
            // </summary>
            set
            {
                this.fAssertKind = value;
            }
        }

        /*
        * Tests if two assertion components are equal. Xerces has a specific notion of assertions equality,
        * as described by the algorithm in this method.
        */
        public virtual bool Equals(XSAssertImpl pAssertion)
        {

            bool returnVal = false;

            string xpathStr = pAssertion.Test.XPathStr;
            string currXpathStr = this.Test.XPathStr;

            // if type and the xpath string are same, the asserts are equal
            if (XS11TypeHelper.IsSchemaTypesIdentical(pAssertion.TypeDefinition, fTypeDefinition) &&
                    currXpathStr.Equals(xpathStr, StringComparison.Ordinal)) {
                returnVal = true;
            }

            return returnVal;
        }

        // equals
    }
}
