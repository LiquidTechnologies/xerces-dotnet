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
// (org/apache/xerces/tests/CompositorTests.java, xml-schema-1.1-tests commit c4710e26).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.XPath2.Tests.JUnit;

namespace LiquidTechnologies.Xerces.Tests.Xsd11
{
    using Schema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

    public class CompositorTests : XercesAbstractTestCase
    {
        public CompositorTests(string name) : base(name)
        {
        }

        public virtual void TestAllCompositor1()
        {
            string xmlfile = fDataDir+"/roger/all/book-store/BookStore_v1.xml";
            string schemapath = fDataDir+"/roger/all/book-store/BookStore_v1.xsd";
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

        public virtual void TestAllCompositor2()
        {
            string xmlfile = fDataDir+"/roger/all/book-store/BookStore_v2.xml";
            string schemapath = fDataDir+"/roger/all/book-store/BookStore_v2.xsd";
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

        public virtual void TestAllCompositor3()
        {
            string xmlfile = fDataDir+"/roger/all/book-store/BookStore_v3.xml";
            string schemapath = fDataDir+"/roger/all/book-store/BookStore_v3.xsd";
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

        public virtual void TestAllCompositor4()
        {
            string xmlfile = fDataDir+"/roger/all/juicers/juicers.xml";
            string schemapath = fDataDir+"/roger/all/juicers/juicers.xsd";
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

        public virtual void TestAllCompositor5()
        {
            string xmlfile = fDataDir+"/compositors/test1.xml";
            string schemapath = fDataDir+"/compositors/test1.xsd";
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

        public virtual void TestAllCompositor6()
        {
            string xmlfile = fDataDir+"/compositors/assertions/test2.xml";
            string schemapath = fDataDir+"/compositors/assertions/test2.xsd";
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

        public virtual void TestAllCompositor7()
        {
            string xmlfile = fDataDir+"/compositors/test1.xml";
            string schemapath = fDataDir+"/compositors/test2.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cos-all-limited.2-xs11: Incorrect schema instruction 'xs:sequence' found as child of 'xs:group' that is referred by this group reference. Groups that are referred from 'xs:all', are allowed to contain only 'xs:all' themselves.");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-complex-type.2.4.a: Invalid content was found starting with element 'b'. One of '{a}' is expected.");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
            }
        }
    }
}
