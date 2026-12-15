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
// (org/apache/xerces/tests/ConditionalInclusionTests.java, xml-schema-1.1-tests commit c4710e26).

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

    public class ConditionalInclusionTests : XercesAbstractTestCase
    {
        public ConditionalInclusionTests(string name) : base(name)
        {
        }

        public virtual void TestVersionControl1()
        {
            string xmlfile = fDataDir+"/version-control/test36.xml";
            string schemapath = fDataDir+"/version-control/test36.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // validation failure indicates the 'test' success
                AssertNotNull(fErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestVersionControl2()
        {
            string xmlfile = fDataDir+"/version-control/test37.xml";
            string schemapath = fDataDir+"/version-control/test37.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // validation failure indicates the 'test' success
                AssertNotNull(fErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestVersionControl3()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/version-control/test37.xml";
            string schemapath = fDataDir+"/version-control/test37.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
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

        public virtual void TestVersionControl4()
        {
            string xmlfile = fDataDir+"/version-control/test38.xml";
            string schemapath = fDataDir+"/version-control/test38.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // validation failure indicates the 'test' success
                AssertNotNull(fErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestVersionControl5()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/version-control/test38.xml";
            string schemapath = fDataDir+"/version-control/test38.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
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

        public virtual void TestVersionControl6()
        {
            string xmlfile = fDataDir+"/version-control/test39.xml";
            string schemapath = fDataDir+"/version-control/test39.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                // validation failure indicates the 'test' success
                AssertNotNull(fErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestVersionControl7()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/version-control/test40.xml";
            string schemapath = fDataDir+"/version-control/test39.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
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

        public virtual void TestVersionControl8()
        {
            string xmlfile = fDataDir+"/roger/version-control/BookStore.xml";
            string schemapath = fDataDir+"/roger/version-control/BookStore.xsd";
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

        public virtual void TestVersionControl9()
        {
            string xmlfile = fDataDir+"/version-control/test44.xml";
            string schemapath = fDataDir+"/version-control/test44.xsd";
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

        public virtual void TestVersionControl10()
        {
            string xmlfile = fDataDir+"/version-control/test44.xml";
            string schemapath = fDataDir+"/version-control/test45.xsd";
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

        public virtual void TestVersionControl11()
        {
            string xmlfile = fDataDir+"/version-control/test44.xml";
            string schemapath = fDataDir+"/version-control/test46.xsd";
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

        public virtual void TestVersionControl12()
        {
            string xmlfile = fDataDir+"/version-control/test44.xml";
            string schemapath = fDataDir+"/version-control/test47.xsd";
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

        public virtual void TestVersionControl13()
        {
            string xmlfile = fDataDir+"/version-control/test45.xml";
            string schemapath = fDataDir+"/version-control/test48.xsd";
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

        public virtual void TestVersionControl14()
        {
            string xmlfile = fDataDir+"/version-control/test49.xml";
            string schemapath = fDataDir+"/version-control/test49.xsd";
            string expectedErrMesgFragment10 = "The value 'a' of element 'Y' is not valid";
            string expectedErrMesgFragment11 = "An simple schema type defines the content to be EMPTY";
            try {
                // test a) run validation in XSD 1.0 mode
                // instance validation fails.
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertEquals(true, fErrorMessage.IndexOf(expectedErrMesgFragment10, StringComparison.Ordinal) != -1);
                // test b) run validation in XSD 1.1 mode
                // instance validation fails.
                fSchemaFactory = SchemaFactory.NewInstance(SCHEMA_11_LANGUAGE);
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertEquals(true, fErrorMessage.IndexOf(expectedErrMesgFragment11, StringComparison.Ordinal) != -1);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestVersionControl15()
        {
            string xmlfile = fDataDir+"/version-control/test1.xml";
            string schemapath = fDataDir+"/version-control/test1.xsd";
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

        public virtual void TestVersionControl16()
        {
            string xmlfile = fDataDir+"/version-control/test1.xml";
            string schemapath = fDataDir+"/version-control/test2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-complex-type.2.4.a: Invalid content was found starting with element 'x'. One of '{y}' is expected");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestVersionControl17()
        {
            string xmlfile = fDataDir+"/version-control/test1.xml";
            string schemapath = fDataDir+"/version-control/test3.xsd";
            IList expectedMsgList = new ArrayList();
            FailureMesgFragments mesgFragments = null;
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-complex-type.2.4.a: Invalid content was found starting with element 'x'. One of '{y}' is expected");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            }
            catch (SAXParseException) {
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("UndeclaredPrefix: Cannot resolve 'a:t1' as a QName: the prefix 'a' is not declared");
                expectedMsgList.Add(mesgFragments);
            }
            catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestVersionControl18()
        {
            string xmlfile = fDataDir+"/version-control/test1.xml";
            string schemapath = fDataDir+"/version-control/test4.xsd";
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

        public virtual void TestVersionControl19()
        {
            string xmlfile = fDataDir+"/version-control/test1.xml";
            string schemapath = fDataDir+"/version-control/test5.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-complex-type.2.4.a: Invalid content was found starting with element 'x'. One of '{y}' is expected");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestVersionControl20()
        {
            string xmlfile = fDataDir+"/version-control/test2.xml";
            string schemapath = fDataDir+"/version-control/test6.xsd";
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

        public virtual void TestVersionControl21()
        {
            string xmlfile = fDataDir+"/version-control/test1.xml";
            string schemapath = fDataDir+"/version-control/test7.xsd";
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
    }
}
