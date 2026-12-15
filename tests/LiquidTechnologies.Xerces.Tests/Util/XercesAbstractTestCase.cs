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
// (util/XercesAbstractTestCase.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Tests.Util
{
    public abstract class XercesAbstractTestCase :ErrorHandler
    {
        protected internal SchemaFactory fSchemaFactory = null;

        protected internal string fErrSysId = null;

        protected internal string fFatErrSysId = null;

        protected internal string fWarningSysId = null;

        protected internal string fErrorMessage = null;

        // to maintain a collection of errors and/or warnings for ONE test case execution
        protected internal IList failureList = null;

        protected internal IList warningList = null;

        protected internal bool checkOnlyWarnings = false;

        protected internal const string DEFAULT_SCHEMA_LANGUAGE = XMLConstants.W3C_XML_SCHEMA_NS_URI;

        protected internal static readonly string SCHEMA_FULL_CHECKING_FEATURE_ID = "http://apache.org/xml/features/validation/schema-full-checking";

        [SetUp]
        public virtual void SetUp()
        {
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
            failureList = new ArrayList();
            warningList = new ArrayList();
        }

        [TearDown]
        public virtual void TearDown()
        {
            fErrSysId = null;
            fFatErrSysId = null;
            failureList = null;
            warningList = null;
            checkOnlyWarnings = false;
        }

        public virtual void Error(SAXParseException exception)
        {
            fErrSysId = exception.SystemId;
            fErrorMessage = exception.Message;
            failureList.Add(new ErrorFailure(fErrSysId, fErrorMessage));
        }

        public virtual void FatalError(SAXParseException exception)
        {
            fFatErrSysId = exception.SystemId;
            fErrorMessage = exception.Message;
            failureList.Add(new FatalErrorFailure(fErrSysId, fErrorMessage));
        }

        public virtual void Warning(SAXParseException exception)
        {
            fWarningSysId = exception.SystemId;
            fErrorMessage = exception.Message;
            warningList.Add(new WarningFailure(fWarningSysId, fErrorMessage));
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
        // PORT: Java's inner classes do not use the outer instance, so they are static here.
        internal class XercesFailure
        {
            internal string systemId;

            internal string failureMessage;

            public XercesFailure(string systemId, string failureMessage)
            {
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

        // PORT: Java names the next three Error, FatalError and Warning; C# does not allow a nested
        // type with the name of a method of the class (the ErrorHandler methods).
        internal class ErrorFailure : XercesFailure
        {
            public ErrorFailure(string systemId, string failureMessage) : base(systemId, failureMessage)
            {
            }
        }

        internal class FatalErrorFailure : XercesFailure
        {
            public FatalErrorFailure(string systemId, string failureMessage) : base(systemId, failureMessage)
            {
            }
        }

        internal class WarningFailure : XercesFailure
        {
            public WarningFailure(string systemId, string failureMessage) : base(systemId, failureMessage)
            {
            }
        }
    }
}
