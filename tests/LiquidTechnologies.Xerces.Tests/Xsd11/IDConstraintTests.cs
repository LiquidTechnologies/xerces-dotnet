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
// (org/apache/xerces/tests/IDConstraintTests.java, xml-schema-1.1-tests commit c4710e26).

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

    public class IDConstraintTests : XercesAbstractTestCase
    {
        public IDConstraintTests(string name) : base(name)
        {
        }

        public virtual void TestIDConstraint1()
        {
            string xmlfile = fDataDir+"/idconstraints/test1_1.xml";
            string schemapath = fDataDir+"/idconstraints/test1.xsd";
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

        public virtual void TestIDConstraint2()
        {
            string xmlfile = fDataDir+"/idconstraints/test1_2.xml";
            string schemapath = fDataDir+"/idconstraints/test1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [a2] found for identity constraint \"key_a\" of element \"X\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint3()
        {
            string xmlfile = fDataDir+"/idconstraints/test2_1.xml";
            string schemapath = fDataDir+"/idconstraints/test2.xsd";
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

        public virtual void TestIDConstraint4()
        {
            string xmlfile = fDataDir+"/idconstraints/test2_2.xml";
            string schemapath = fDataDir+"/idconstraints/test2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [a2] found for identity constraint \"key_a\" of element \"X\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint5()
        {
            string xmlfile = fDataDir+"/idconstraints/test3_1.xml";
            string schemapath = fDataDir+"/idconstraints/test3.xsd";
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

        public virtual void TestIDConstraint6()
        {
            string xmlfile = fDataDir+"/idconstraints/test3_2.xml";
            string schemapath = fDataDir+"/idconstraints/test3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [a2] found for identity constraint \"key_a\" of element \"X\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint7()
        {
            string xmlfile = fDataDir+"/idconstraints/test3_1.xml";
            string schemapath = fDataDir+"/idconstraints/test4.xsd";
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

        public virtual void TestIDConstraint8()
        {
            string xmlfile = fDataDir+"/idconstraints/test3_2.xml";
            string schemapath = fDataDir+"/idconstraints/test4.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [a2] found for identity constraint \"key_a\" of element \"X\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint9()
        {
            string xmlfile = fDataDir+"/idconstraints/test4_1.xml";
            string schemapath = fDataDir+"/idconstraints/test5.xsd";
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

        public virtual void TestIDConstraint10()
        {
            string xmlfile = fDataDir+"/idconstraints/test4_2.xml";
            string schemapath = fDataDir+"/idconstraints/test5.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'keyref_data' with value 'a4' not found for identity constraint of element 'X'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint11()
        {
            string xmlfile = fDataDir+"/idconstraints/test4_3.xml";
            string schemapath = fDataDir+"/idconstraints/test6.xsd";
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

        public virtual void TestIDConstraint12()
        {
            string xmlfile = fDataDir+"/idconstraints/test4_4.xml";
            string schemapath = fDataDir+"/idconstraints/test6.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'keyref_data' with value 'a4' not found for identity constraint of element 'X'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint13()
        {
            string xmlfile = fDataDir+"/idconstraints/test3_1.xml";
            string schemapath = fDataDir+"/idconstraints/test7.xsd";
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

        public virtual void TestIDConstraint14()
        {
            string xmlfile = fDataDir+"/idconstraints/test3_2.xml";
            string schemapath = fDataDir+"/idconstraints/test7.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [a2] found for identity constraint \"key_a\" of element \"X\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint15()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/jira_1585.xml";
            string schemapath = fDataDir+"/idconstraints/jira_1585.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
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

        public virtual void TestIDConstraint16()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/jira_1594.xml";
            string schemapath = fDataDir+"/idconstraints/jira_1594.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'keyref' with value '1' not found for identity constraint of element 'personnel'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'keyref' with value '1' not found for identity constraint of element 'personnel'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint17()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_1_valid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_1.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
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

        public virtual void TestIDConstraint18()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_1_invalid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_1.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 3);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'destNodeRef_key' with value 'node2' not found for identity constraint of element 'nffg'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [nffg1] found for identity constraint \"nffgName_key\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'srcNodeRef_key' with value 'node1' not found for identity constraint of element 'nffg'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 3);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'destNodeRef_key' with value 'node2' not found for identity constraint of element 'nffg'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [nffg1] found for identity constraint \"nffgName_key\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'srcNodeRef_key' with value 'node1' not found for identity constraint of element 'nffg'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint19()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_1_invalid_2.xml";
            string schemapath = fDataDir+"/idconstraints/idc_1.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 3);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [node1] found for identity constraint \"nodeName_key\" of element \"nffg\"");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'destNodeRef_key' with value 'node2' not found for identity constraint of element 'nffg'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'srcNodeRef_key' with value 'node1' not found for identity constraint of element 'nffg'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 3);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [node1] found for identity constraint \"nodeName_key\" of element \"nffg\"");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'destNodeRef_key' with value 'node2' not found for identity constraint of element 'nffg'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'srcNodeRef_key' with value 'node1' not found for identity constraint of element 'nffg'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint20()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_1_invalid_3.xml";
            string schemapath = fDataDir+"/idconstraints/idc_1.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 4);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [node1] found for identity constraint \"nodeName_key\" of element \"nffg\"");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'destNodeRef_key' with value 'node2' not found for identity constraint of element 'nffg'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [node2] found for identity constraint \"nodeName_key\" of element \"nffg\"");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'srcNodeRef_key' with value 'node1' not found for identity constraint of element 'nffg'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 4);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [node1] found for identity constraint \"nodeName_key\" of element \"nffg\"");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'destNodeRef_key' with value 'node2' not found for identity constraint of element 'nffg'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [node2] found for identity constraint \"nodeName_key\" of element \"nffg\"");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'srcNodeRef_key' with value 'node1' not found for identity constraint of element 'nffg'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint21()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_2_valid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_2.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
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

        public virtual void TestIDConstraint22()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_2_valid_2.xml";
            string schemapath = fDataDir+"/idconstraints/idc_2.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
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

        public virtual void TestIDConstraint23()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_2_invalid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_2.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.1: Duplicate unique value [3] found for identity constraint \"unique_1\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.1: Duplicate unique value [3] found for identity constraint \"unique_1\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint24()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_2_invalid_2.xml";
            string schemapath = fDataDir+"/idconstraints/idc_2.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.1: Duplicate unique value [3] found for identity constraint \"unique_1\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.1: Duplicate unique value [3] found for identity constraint \"unique_1\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint25()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_3_valid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_3.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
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

        public virtual void TestIDConstraint26()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_3_invalid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_3.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [3] found for identity constraint \"key_1\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [3] found for identity constraint \"key_1\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint27()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_3_invalid_2.xml";
            string schemapath = fDataDir+"/idconstraints/idc_3.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.1.a: Element \"root\" has no value for the key \"key_1\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.1.a: Element \"root\" has no value for the key \"key_1\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint28()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_4_valid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_4.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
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

        public virtual void TestIDConstraint29()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_4_valid_2.xml";
            string schemapath = fDataDir+"/idconstraints/idc_4.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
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

        public virtual void TestIDConstraint30()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_4_invalid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_4.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.1: Duplicate unique value [3] found for identity constraint \"unique_1\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.1: Duplicate unique value [3] found for identity constraint \"unique_1\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint31()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_4_invalid_2.xml";
            string schemapath = fDataDir+"/idconstraints/idc_4.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.1: Duplicate unique value [3] found for identity constraint \"unique_1\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.1: Duplicate unique value [3] found for identity constraint \"unique_1\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint32()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_5_valid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_5.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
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

        public virtual void TestIDConstraint33()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_5_invalid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_5.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [3] found for identity constraint \"key_1\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [3] found for identity constraint \"key_1\" of element \"root\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint34()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_5_invalid_2.xml";
            string schemapath = fDataDir+"/idconstraints/idc_5.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.1.a: Element \"root\" has no value for the key \"key_1\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.1.a: Element \"root\" has no value for the key \"key_1\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint35()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_ref_attr_valid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_ref_attr_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               // schema is incorrect. an exception indicates, that this test has 'passed'.
               AssertEquals(ex is SAXParseException, true);
               AssertEquals("s4s-att-not-allowed: Attribute 'ref' cannot appear in element 'key'.", ex.Message);
            }
        }

        public virtual void TestIDConstraint36()
        {
            string xmlfile = fDataDir+"/idconstraints/idc_ref_attr_valid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_ref_attr_1.xsd";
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

        public virtual void TestIDConstraint37()
        {
            string xmlfile = fDataDir+"/idconstraints/idc_ref_attr_invalid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_ref_attr_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [2] found for identity constraint \"a_key\" of element \"Y\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint38()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_6_valid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_6.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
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

        public virtual void TestIDConstraint39()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/idc_6_invalid_1.xml";
            string schemapath = fDataDir+"/idconstraints/idc_6.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [7] found for identity constraint \"key_1\" of element \"X\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [7] found for identity constraint \"key_1\" of element \"X\"");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint40()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/valid_1_1515.xml";
            string schemapath = fDataDir+"/idconstraints/jira_1515.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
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

        public virtual void TestIDConstraint41()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/valid_2_1515.xml";
            string schemapath = fDataDir+"/idconstraints/jira_1515.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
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

        public virtual void TestIDConstraint42()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/invalid_1_1515.xml";
            string schemapath = fDataDir+"/idconstraints/jira_1515.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Identity Constraint error: the keyref identity constraint \"keyref\" refers to a key or unique that is out of scope");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Identity Constraint error: the keyref identity constraint \"keyref\" refers to a key or unique that is out of scope");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestIDConstraint43()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/jira_1714_valid.xml";
            string schemapath = fDataDir+"/idconstraints/jira_1714.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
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

        public virtual void TestIDConstraint44()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/idconstraints/jira_1714_invalid.xml";
            string schemapath = fDataDir+"/idconstraints/jira_1714.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'Collectiontype_defined' with value 'object1' not found for identity constraint of element 'Root'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));

                // run validation again with same input files, now in XSD 1.1 mode
                TearDown();
                SetUp();
                s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                expectedMsgList = new ArrayList();
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'Collectiontype_defined' with value 'object1' not found for identity constraint of element 'Root'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }
    }
}
