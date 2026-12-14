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
// (org/apache/xerces/tests/TypeAlternativeTests.java, xml-schema-1.1-tests commit c4710e26).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.XPath2.Tests.JUnit;

namespace LiquidTechnologies.Xerces.Tests.Xsd11
{
    using Schema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

    public class TypeAlternativeTests : XercesAbstractTestCase
    {
        public TypeAlternativeTests(string name) : base(name)
        {
        }

        public virtual void TestCTA1()
        {
            string xmlfile = fDataDir+"/type-alternatives/test15.xml";
            string schemapath = fDataDir+"/type-alternatives/test15.xsd";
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

        public virtual void TestCTA2()
        {
            string xmlfile = fDataDir+"/type-alternatives/test16.xml";
            string schemapath = fDataDir+"/type-alternatives/test16.xsd";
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

        public virtual void TestCTA3()
        {
            string xmlfile = fDataDir+"/type-alternatives/test17.xml";
            string schemapath = fDataDir+"/type-alternatives/test17.xsd";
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

        public virtual void TestCTA4()
        {
            string xmlfile = fDataDir+"/type-alternatives/test18.xml";
            string schemapath = fDataDir+"/type-alternatives/test18.xsd";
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

        public virtual void TestCTA5()
        {
            string xmlfile = fDataDir+"/type-alternatives/test19.xml";
            string schemapath = fDataDir+"/type-alternatives/test19.xsd";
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

        public virtual void TestCTA6()
        {
            string xmlfile = fDataDir+"/type-alternatives/test20.xml";
            string schemapath = fDataDir+"/type-alternatives/test20.xsd";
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

        public virtual void TestCTA7()
        {
            string xmlfile = fDataDir+"/roger/type-alternatives/beverage/beverage.xml";
            string schemapath = fDataDir+"/roger/type-alternatives/beverage/beverage.xsd";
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

        public virtual void TestCTA8()
        {
            string xmlfile = fDataDir+"/roger/type-alternatives/meeting/meeting.xml";
            string schemapath = fDataDir+"/roger/type-alternatives/meeting/meeting.xsd";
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

        public virtual void TestCTA9()
        {
            string xmlfile = fDataDir+"/roger/type-alternatives/publication/publication.xml";
            string schemapath = fDataDir+"/roger/type-alternatives/publication/publication_v1.xsd";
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

        public virtual void TestCTA10()
        {
            string xmlfile = fDataDir+"/roger/type-alternatives/publication/publication.xml";
            string schemapath = fDataDir+"/roger/type-alternatives/publication/publication_v5.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(fErrSysId != null || fFatErrSysId != null);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestCTA11()
        {
            string xmlfile = fDataDir+"/roger/type-alternatives/holiday.xml";
            string schemapath = fDataDir+"/roger/type-alternatives/holiday.xsd";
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

        public virtual void TestCTA12()
        {
            string xmlfile = fDataDir+"/type-alternatives/test24.xml";
            string schemapath = fDataDir+"/type-alternatives/test24.xsd";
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

        public virtual void TestCTA13()
        {
            string xmlfile = fDataDir+"/type-alternatives/test25.xml";
            string schemapath = fDataDir+"/type-alternatives/test25.xsd";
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

        public virtual void TestCTA14()
        {
            // the test only tries to compile the schema
            string schemapath = fDataDir+"/xpath/xp2.xsd";
            try {
                checkOnlyWarnings = true;
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                fSchemaFactory.ErrorHandler = null;
                AssertTrue(warningList.Count == 1);
                // test expected warning messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("c-cta-xpath-b: The CTA XPath expression such as ('/E1') starting with / or // is not acceptable, while in 'cta-full' mode (since a CTA XPath tree is rooted at a parentless element).");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }
    }
}
