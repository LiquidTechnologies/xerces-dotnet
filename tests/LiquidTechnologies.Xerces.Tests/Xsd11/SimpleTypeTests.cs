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
// (org/apache/xerces/tests/SimpleTypeTests.java, xml-schema-1.1-tests commit c4710e26).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.XPath2.Tests.JUnit;

namespace LiquidTechnologies.Xerces.Tests.Xsd11
{
    using Schema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

    public class SimpleTypeTests : XercesAbstractTestCase
    {
        public SimpleTypeTests(string name) : base(name)
        {
        }

        public virtual void TestAnyAtomicType1()
        {
            string xmlfile = fDataDir+"/roger/anyAtomicType/Value/Example.xml";
            string schemapath = fDataDir+"/roger/anyAtomicType/Value/Example.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestSimpleType1()
        {
            string schemapath = fDataDir+"/simpletypes/test1.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("st-props-correct.1: 'itemType' of xs:list and 'memberTypes' of xs:union cannot refer to special types, xs:anyAtomicType or xs:anySimpleType. The 'xs:list' component of simpleType '#AnonType_X' violates this constraint.");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("st-props-correct.1: 'itemType' of xs:list and 'memberTypes' of xs:union cannot refer to special types, xs:anyAtomicType or xs:anySimpleType. The 'xs:list' component of simpleType '#AnonType_Y' violates this constraint.");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(SAXException ex) {
               ex.PrintStackTrace();
            }
        }

        public virtual void TestSimpleType2()
        {
            string schemapath = fDataDir+"/simpletypes/test2.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("st-props-correct.1: 'itemType' of xs:list and 'memberTypes' of xs:union cannot refer to special types, xs:anyAtomicType or xs:anySimpleType. The 'xs:union' component of simpleType '#AnonType_X' violates this constraint.");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("st-props-correct.1: 'itemType' of xs:list and 'memberTypes' of xs:union cannot refer to special types, xs:anyAtomicType or xs:anySimpleType. The 'xs:union' component of simpleType '#AnonType_Y' violates this constraint.");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(SAXException ex) {
               ex.PrintStackTrace();
            }
        }
    }
}
