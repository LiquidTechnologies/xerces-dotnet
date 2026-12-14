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
// (org/apache/xerces/tests/TargetNamespaceTests.java, xml-schema-1.1-tests commit c4710e26).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.XPath2.Tests.JUnit;

namespace LiquidTechnologies.Xerces.Tests.Xsd11
{
    using Schema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

    public class TargetNamespaceTests : XercesAbstractTestCase
    {
        public TargetNamespaceTests(string name) : base(name)
        {
        }

        public virtual void TestTargetNamespace1()
        {
            string xmlfile = fDataDir+"/roger/targetNamespace/BookStore.xml";
            string schemapath = fDataDir+"/roger/targetNamespace/BookStore.xsd";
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

        public virtual void TestTargetNamespace2()
        {
            string xmlfile = fDataDir+"/targetNamespace/tns1.xml";
            string schemapath = fDataDir+"/targetNamespace/tns1.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, false);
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

        public virtual void TestTargetNamespace3()
        {
            string xmlfile = fDataDir+"/targetNamespace/tns2.xml";
            string schemapath = fDataDir+"/targetNamespace/tns2.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, false);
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

        public virtual void TestTargetNamespace4()
        {
            string xmlfile = fDataDir+"/targetNamespace/tns3.xml";
            string schemapath = fDataDir+"/targetNamespace/tns3.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, false);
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

        public virtual void TestTargetNamespace5()
        {
            string xmlfile = fDataDir+"/targetNamespace/tns4.xml";
            string schemapath = fDataDir+"/targetNamespace/tns4.xsd";
            try {
                // test 'a'
                // run validation in XSD 1.1 mode
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // test 'b'
                // run validation in XSD 1.0 mode
                fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestTargetNamespace6()
        {
            string xmlfile = fDataDir+"/targetNamespace/tns5.xml";
            string schemapath = fDataDir+"/targetNamespace/tns5.xsd";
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

        public virtual void TestTargetNamespace7()
        {
            string xmlfile = fDataDir+"/targetNamespace/tns6.xml";
            string schemapath = fDataDir+"/targetNamespace/tns6.xsd";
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

        public virtual void TestTargetNamespace8()
        {
            string xmlfile = fDataDir+"/targetNamespace/tns7.xml";
            string schemapath = fDataDir+"/targetNamespace/tns7.xsd";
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

        public virtual void TestTargetNamespace9()
        {
            string xmlfile = fDataDir+"/targetNamespace/tns7.xml";
            string schemapath = fDataDir+"/targetNamespace/tns8.xsd";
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

        public virtual void TestTargetNamespace10()
        {
            string xmlfile = fDataDir+"/targetNamespace/example1/tns9.xml";
            string schemapath = fDataDir+"/targetNamespace/example1/tns9.xsd";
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

        public virtual void TestTargetNamespace11()
        {
            string xmlfile = fDataDir+"/targetNamespace/example1/tns9.xml";
            string schemapath = fDataDir+"/targetNamespace/example1/tns10.xsd";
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

        public virtual void TestTargetNamespace12()
        {
            string xmlfile = fDataDir+"/targetNamespace/example1/tns10.xml";
            string schemapath = fDataDir+"/targetNamespace/example1/tns11.xsd";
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

        public virtual void TestTargetNamespace13()
        {
            string xmlfile = fDataDir+"/targetNamespace/example1/tns10.xml";
            string schemapath = fDataDir+"/targetNamespace/example1/tns12.xsd";
            try {
                // run validation in 1.0 mode
                fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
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

        public virtual void TestTargetNamespace14()
        {
            string xmlfile = fDataDir+"/targetNamespace/example1/tns11.xml";
            string schemapath = fDataDir+"/targetNamespace/example1/tns13.xsd";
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

        public virtual void TestTargetNamespace15()
        {
            string xmlfile = fDataDir+"/targetNamespace/example1/tns12.xml";
            string schemapath = fDataDir+"/targetNamespace/example1/tns14.xsd";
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
