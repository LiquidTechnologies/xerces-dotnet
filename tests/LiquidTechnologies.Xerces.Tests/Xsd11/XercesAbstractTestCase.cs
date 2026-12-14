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
// Ported to C# by Liquid Technologies from the Apache Xerces-J XML Schema 1.1 tests
// (org/apache/xerces/tests/XercesAbstractTestCase.java, xml-schema-1.1-tests commit c4710e26).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Tests.JUnit;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Xs;
using LiquidTechnologies.Xerces.Xs.Datatypes;

namespace LiquidTechnologies.Xerces.Tests.Xsd11
{
    public class XercesAbstractTestCase : TestCase, ErrorHandler
    {
        protected internal SchemaFactory fSchemaFactory = null;

        protected internal string fDataDir = null;

        protected internal string fErrSysId = null;

        protected internal string fFatErrSysId = null;

        protected internal string fWarningSysId = null;

        protected internal string fErrorMessage = null;

        // to maintain a collection of errors and/or warnings for ONE test case execution
        protected internal IList failureList = null;

        protected internal IList warningList = null;

        protected internal bool checkOnlyWarnings = false;

        protected internal const string DEFAULT_SCHEMA_LANGUAGE = XMLConstants.W3C_XML_SCHEMA_NS_URI;

        protected internal static readonly string SCHEMA_11_LANGUAGE = "http://www.w3.org/2001/XMLSchema/v1.1";

        protected internal const string SCHEMA_11_FACTORY = "org.apache.xerces.jaxp.validation.XMLSchema11Factory";

        protected internal static readonly string SCHEMA_FULL_CHECKING_FEATURE_ID = "http://apache.org/xml/features/validation/schema-full-checking";

        protected internal static readonly string CTA_FULL_XPATH = Constants.XERCES_FEATURE_PREFIX + Constants.CTA_FULL_XPATH_CHECKING_FEATURE;

        public XercesAbstractTestCase(string name) : base(name)
        {
        }

        protected internal override void SetUp()
        {
            JavaSystem.SetProperty("javax.xml.validation.SchemaFactory:http://www.w3.org/2001/XMLSchema/v1.1", SCHEMA_11_FACTORY);
            fDataDir = JavaSystem.GetProperty("org.apache.xerces.tests.dataDir");
            fSchemaFactory = SchemaFactory.NewInstance(SCHEMA_11_LANGUAGE);
            fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
            fSchemaFactory.SetFeature(CTA_FULL_XPATH, true);
            failureList = new ArrayList();
            warningList = new ArrayList();
        }

        protected internal override void TearDown()
        {
            fErrSysId = null;
            fFatErrSysId = null;
            failureList = null;
            warningList = null;
            checkOnlyWarnings = false;
            fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, false);
            fSchemaFactory.SetFeature(CTA_FULL_XPATH, false);
        }

        public virtual void Error(SAXParseException exception)
        {
            fErrSysId = exception.SystemId;
            fErrorMessage = exception.Message;
            failureList.Add(new ErrorFailure(this, fErrSysId, fErrorMessage));
        }

        public virtual void FatalError(SAXParseException exception)
        {
            fFatErrSysId = exception.SystemId;
            fErrorMessage = exception.Message;
            failureList.Add(new FatalErrorFailure(this, fErrSysId, fErrorMessage));
        }

        public virtual void Warning(SAXParseException exception)
        {
            fWarningSysId = exception.SystemId;
            fErrorMessage = exception.Message;
            warningList.Add(new WarningFailure(this, fWarningSysId, fErrorMessage));
        }

        /*
        * Are error messages generated during the validation episode, as specified in the test case.
        */
        public virtual bool AreErrorMessagesConsistent(IList expectedMsgList)
        {
            bool isErrorMesgsOk = true;
            for (int mesgIdx = 0; mesgIdx < expectedMsgList.Count; mesgIdx++) {
                FailureMesgFragments mesgFragments = (FailureMesgFragments) expectedMsgList[mesgIdx];
                if (!AreMesgFragmentsOk(mesgFragments)) {
                    isErrorMesgsOk = false;
                    break;
                }
            }
            return isErrorMesgsOk;
        }

        // areErrorMessagesConsistent
        
        /*
        * Checks fragments of one error/failure message.
        */
        private bool AreMesgFragmentsOk(FailureMesgFragments mesgFragments)
        {

            bool areMesgFragsOk = false;

            IList mesgFragmentItems = mesgFragments.MessageFragments;
            Iterator iter = null;
            if (checkOnlyWarnings) {
                iter = warningList.ToIterator();
            }
            else {
                iter = failureList.ToIterator();
            }
            for ( ; iter.HasNext(); ) {
                object failureInstance = iter.Next();
                string failureMesg = "";
                if (failureInstance is ErrorFailure) {
                    failureMesg = ((ErrorFailure) failureInstance).FailureMessage;
                }
                else if (failureInstance is FatalErrorFailure) {
                    failureMesg = ((FatalErrorFailure) failureInstance).FailureMessage;
                }
                else if (failureInstance is WarningFailure) {
                    failureMesg = ((WarningFailure) failureInstance).FailureMessage;
                }
                int matchCount = 0;
                for (Iterator mesg_iter = mesgFragmentItems.ToIterator(); mesg_iter.HasNext(); ) {
                    string mesgFrag = (string) mesg_iter.Next();
                    if (failureMesg.IndexOf(mesgFrag, StringComparison.Ordinal) != -1) {
                        matchCount++;
                    }
                }
                if (matchCount == mesgFragmentItems.Count) {
                    areMesgFragsOk = true;
                    break;
                }
            }


            return areMesgFragsOk;
        }

        // areMesgFragmentsOk
        protected internal virtual string GetMemberTypePsviInfo(ElementPSVI elmPsviInfo)
        {
            string memTypeStr = null;
            XSSimpleTypeDefinition memType = elmPsviInfo.MemberTypeDefinition;
            if (memType != null) {
                memTypeStr = memType.Name;
            }
            return memTypeStr;
        }

        // getMemberTypePsviInfo
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        internal class XercesFailure
        {
            private readonly XercesAbstractTestCase outer;

            internal string systemId;

            internal string failureMessage;

            public XercesFailure(XercesAbstractTestCase outer, string systemId, string failureMessage)
            {
                this.outer = outer;
                this.systemId = systemId;
                this.failureMessage = failureMessage;
            }

            public virtual string FailureMessage
            {
                get
                {
                    return failureMessage;
                }
            }
        }

        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        // PORT: Error in Java; renamed, as C# gives the method Error the same name.
        internal class ErrorFailure : XercesFailure
        {
            private readonly XercesAbstractTestCase outer;

            public ErrorFailure(XercesAbstractTestCase outer, string systemId, string failureMessage) : base(outer, systemId, failureMessage)
            {
                this.outer = outer;
            }
        }

        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        // PORT: FatalError in Java; renamed, as C# gives the method FatalError the same name.
        internal class FatalErrorFailure : XercesFailure
        {
            private readonly XercesAbstractTestCase outer;

            public FatalErrorFailure(XercesAbstractTestCase outer, string systemId, string failureMessage) : base(outer, systemId, failureMessage)
            {
                this.outer = outer;
            }
        }

        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        // PORT: Warning in Java; renamed, as C# gives the method Warning the same name.
        internal class WarningFailure : XercesFailure
        {
            private readonly XercesAbstractTestCase outer;

            public WarningFailure(XercesAbstractTestCase outer, string systemId, string failureMessage) : base(outer, systemId, failureMessage)
            {
                this.outer = outer;
            }
        }

        protected internal virtual Document GetDomDocument(string docUri)
        {
            DocumentBuilderFactory dBf = DocumentBuilderFactory.NewInstance();
            dBf.IsNamespaceAware = true;
            DocumentBuilder dBuilder = dBf.NewDocumentBuilder();
            return dBuilder.Parse(docUri);
        }

        protected internal virtual ObjectList GetInheritedAttributeList(PSVIDocumentImpl document, string elemName)
        {
            PSVIElementNSImpl psviElement = (PSVIElementNSImpl)(document.GetElementsByTagName(elemName)).Item(0);
            return psviElement.InheritedAttributes;
        }

        protected internal virtual string GetInhrAttributeName(PSVIDocumentImpl document, string elemName, int inhrAttrIdx)
        {
            return ((AttributePSVI)(GetInheritedAttributeList(document, elemName)).Item(inhrAttrIdx)).AttributeDeclaration.Name;
        }

        protected internal virtual string GetInhrAttrValue(PSVIDocumentImpl resultDoc, string elemName, int inhrAttrIdx)
        {
            return ((AttributePSVI)(GetInheritedAttributeList(resultDoc, elemName)).Item(inhrAttrIdx)).SchemaValue.NormalizedValue;
        }

        protected internal virtual ObjectList GetFailedAssertions(PSVIDocumentImpl document, string elemName)
        {
            PSVIElementNSImpl psviElement = (PSVIElementNSImpl)(document.GetElementsByTagName(elemName)).Item(0);
            return psviElement.FailedAssertions;
        }

        protected internal virtual XSTypeAlternative GetTypeAlternative(PSVIDocumentImpl document, string elemName)
        {
            PSVIElementNSImpl psviElement = (PSVIElementNSImpl)(document.GetElementsByTagName(elemName)).Item(0);
            return psviElement.TypeAlternative;
        }
    }
}
