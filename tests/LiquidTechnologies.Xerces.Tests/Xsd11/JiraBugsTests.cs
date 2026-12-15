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
// (org/apache/xerces/tests/JiraBugsTests.java, xml-schema-1.1-tests commit c4710e26).

using System;
using System.Collections;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.XPath2.Tests.JUnit;

namespace LiquidTechnologies.Xerces.Tests.Xsd11
{
    using Schema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

    public class JiraBugsTests : XercesAbstractTestCase
    {
        public JiraBugsTests(string name) : base(name)
        {
        }

        public virtual void TestJira_1578_1()
        {
            string schemapath = fDataDir+"/jira_bugs/1578_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1578_2()
        {
            string schemapath = fDataDir+"/jira_bugs/1578_2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1578_3()
        {
            string schemapath = fDataDir+"/jira_bugs/1578_3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1578_4()
        {
            string schemapath = fDataDir+"/jira_bugs/1578_4.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1577_1()
        {
            string schemapath = fDataDir+"/jira_bugs/1577_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1577_2()
        {
            string schemapath = fDataDir+"/jira_bugs/1577_2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1584_1()
        {
            string xmlfile = fDataDir+"/jira_bugs/3.xml";
            string schemapath = fDataDir+"/jira_bugs/3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Attribute 'attr' must appear on element 'el'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1584_2()
        {
            string xmlfile = fDataDir+"/jira_bugs/3_1.xml";
            string schemapath = fDataDir+"/jira_bugs/3_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-maxInclusive-valid: Value '60' is not facet-valid with respect to maxInclusive '50' for type 'st'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-type.3.1.3: The value '60' of element 'el' is not valid");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1584_3()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/jira_bugs/3.xml";
            string schemapath = fDataDir+"/jira_bugs/3.xsd";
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
                mesgFragments.SetMessageFragment("Attribute 'attr' must appear on element 'el'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1584_4()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/jira_bugs/3_1.xml";
            string schemapath = fDataDir+"/jira_bugs/3_1.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-maxInclusive-valid: Value '60' is not facet-valid with respect to maxInclusive '50' for type 'st'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-type.3.1.3: The value '60' of element 'el' is not valid");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1591_1()
        {
            string xmlfile = fDataDir+"/jira_bugs/ag.xml";
            string schemapath = fDataDir+"/jira_bugs/ag3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("Attribute 'id' belonging to namespace 'tns', must appear on element 'el'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1591_2()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/jira_bugs/ag.xml";
            string schemapath = fDataDir+"/jira_bugs/ag3.xsd";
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
                mesgFragments.SetMessageFragment("Attribute 'id' belonging to namespace 'tns', must appear on element 'el'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1591_3()
        {
            string xmlfile = fDataDir+"/jira_bugs/gr.xml";
            string schemapath = fDataDir+"/jira_bugs/gr3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("The content of element 'el' is not complete. One of '{\"tns\":x}' is expected");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1591_4()
        {
            // run validation in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string xmlfile = fDataDir+"/jira_bugs/gr.xml";
            string schemapath = fDataDir+"/jira_bugs/gr3.xsd";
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
                mesgFragments.SetMessageFragment("The content of element 'el' is not complete. One of '{\"tns\":x}' is expected");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1599_1()
        {
            string schemapath = fDataDir+"/jira_bugs/1599_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1599_2()
        {
            string schemapath = fDataDir+"/jira_bugs/1599_2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1599_3()
        {
            string schemapath = fDataDir+"/jira_bugs/1599_3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1603()
        {
            string schemapath = fDataDir+"/jira_bugs/1603_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
            } catch(SAXException ex) {
                // test expected error messages
                AssertEquals("src-ct.5: Complex Type Definition Representation Error for type 'bCT'. If <openContent> is present and the actual value of its mode [attribute] is not none, then there must be an <any> among the [children] of <openContent>.", ex.Message);
            }
        }

        public virtual void TestJira_1605()
        {
            string schemapath = fDataDir+"/jira_bugs/1605_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
            } catch(SAXException ex) {
                // test expected error messages
                AssertEquals("cos-nonambig: Element1 and Element1 (or elements from their substitution group) violate \"Unique Particle Attribution\". During validation against this schema, ambiguity would be created for those two particles.", ex.Message);
            }
        }

        public virtual void TestJira_1608_1()
        {
            string xmlfile = fDataDir+"/jira_bugs/1608_1.xml";
            string schemapath = fDataDir+"/jira_bugs/1608_1.xsd";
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

        public virtual void TestJira_1608_2()
        {
            string xmlfile = fDataDir+"/jira_bugs/1608_2.xml";
            string schemapath = fDataDir+"/jira_bugs/1608_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 2);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1674_1()
        {
            string xmlfile = fDataDir+"/jira_bugs/1674_1.xml";
            string schemapath = fDataDir+"/jira_bugs/1674_1.xsd";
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

        public virtual void TestJira_1674_2()
        {
            string xmlfile = fDataDir+"/jira_bugs/1674_2.xml";
            string schemapath = fDataDir+"/jira_bugs/1674_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('y mod 2 = 0') for element 'X' on schema type 'Y2' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1674_3()
        {
            string xmlfile = fDataDir+"/jira_bugs/1674_3.xml";
            string schemapath = fDataDir+"/jira_bugs/1674_2.xsd";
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

        public virtual void TestJira_1674_4()
        {
            string xmlfile = fDataDir+"/jira_bugs/1674_4.xml";
            string schemapath = fDataDir+"/jira_bugs/1674_2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 3);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-maxInclusive-valid: Value '1003' is not facet-valid with respect to maxInclusive '1000' for type 'y_INT'");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-type.3.1.3: The value '1003' of element 'y' is not valid");
                expectedMsgList.Add(mesgFragments);
                mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('y mod 2 = 0') for element 'X' on schema type 'Y2' did not succeed");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1674_5()
        {
            string xmlfile = fDataDir+"/jira_bugs/1674_5.xml";
            string schemapath = fDataDir+"/jira_bugs/1674_5.xsd";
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

        public virtual void TestJira_1674_6()
        {
            string xmlfile = fDataDir+"/jira_bugs/1674_5.xml";
            string schemapath = fDataDir+"/jira_bugs/1674_6.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new StreamSource(xmlfile));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-assertion: Assertion evaluation ('ns0:y mod 2 = 0') for element 'X' on schema type 'Y2' did not succeed. XPST0081 : Unknown prefix: ns0");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1698_1()
        {
            // process the schema document in XSD 1.0 mode
            fSchemaFactory = SchemaFactory.NewInstance(DEFAULT_SCHEMA_LANGUAGE);
            string schemapath = fDataDir+"/jira_bugs/1698_1.xsd";
            try {
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               AssertTrue(false);
            }

            try {
                // process the same, schema document in XSD 1.1 mode
                fSchemaFactory.SetFeature(SCHEMA_FULL_CHECKING_FEATURE_ID, true);
                TearDown();
                SetUp();
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               // test expected error messages
               AssertEquals("src-attribute.5: The property 'fixed' is present in attribute 'att1', so the value of 'use' must not be 'prohibited'.", ex.Message);
            }
        }

        public virtual void TestJira_1732_1()
        {
            string xmlfile = fDataDir+"/jira_bugs/1732_fn_matches.xml";
            string schemapath = fDataDir+"/jira_bugs/1732_fn_matches.xsd";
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

        public virtual void TestJira_1732_2()
        {
            string xmlfile = fDataDir+"/jira_bugs/1732_fn_replace.xml";
            string schemapath = fDataDir+"/jira_bugs/1732_fn_replace.xsd";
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

        public virtual void TestJira_1732_3()
        {
            string xmlfile = fDataDir+"/jira_bugs/1732_fn_tokenize.xml";
            string schemapath = fDataDir+"/jira_bugs/1732_fn_tokenize.xsd";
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

        public virtual void TestJira_1726_1()
        {
            string xmlfile = fDataDir+"/jira_bugs/1726_1.xml";
            string schemapath = fDataDir+"/jira_bugs/1726_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new FileInfo(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new DOMSource(GetDomDocument(xmlfile)));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1726_2()
        {
            string xmlfile = fDataDir+"/jira_bugs/1726_1.xml";
            string schemapath = fDataDir+"/jira_bugs/1726_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new FileInfo(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                // PORT: new java.io.FileInputStream(xmlfile)
                v.Validate(new SAXSource(new InputSource(File.OpenRead(xmlfile))));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestJira_1726_3()
        {
            string xmlfile = fDataDir+"/jira_bugs/1726_1.xml";
            string schemapath = fDataDir+"/jira_bugs/1726_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new FileInfo(schemapath));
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

        public virtual void TestJira_1743_1()
        {
            string schemapath = fDataDir+"/jira_bugs/1743_1.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("enumeration-valid-restriction: Enumeration value 'a' is not in "
                                                  + "the value space of the base type, Color");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
                fErrSysId.EndsWith("1743_1.xsd", StringComparison.Ordinal);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
                ex.PrintStackTrace();
                AssertTrue(false);
            }
        }

        public virtual void TestJira_1743_2()
        {
            string xmlfile = fDataDir+"/jira_bugs/1743_2.xml";
            string schemapath = fDataDir+"/jira_bugs/1743_2.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new FileInfo(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new DOMSource(GetDomDocument(xmlfile)));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("enumeration-valid-restriction: Enumeration value '2 3' is not "
                                                 + "in the value space of the base type, ST1");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
                fErrSysId.EndsWith("1743_2.xsd", StringComparison.Ordinal);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
                ex.PrintStackTrace();
                AssertTrue(false);
            }
        }

        public virtual void TestJira_1743_3()
        {
            string schemapath = fDataDir+"/jira_bugs/1743_3.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("enumeration-valid-restriction: Enumeration value '2 7 4' "
                                                  + "is not in the value space of the base type, ListType1");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
                fErrSysId.EndsWith("1743_3.xsd", StringComparison.Ordinal);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
                ex.PrintStackTrace();
                AssertTrue(false);
            }
        }

        public virtual void TestJira_1743_4()
        {
            string schemapath = fDataDir+"/jira_bugs/1743_4.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("enumeration-valid-restriction: Enumeration value '2021-04-09' is not "
                                                 + "in the value space of the base type, UnionType1");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
                fErrSysId.EndsWith("1743_4.xsd", StringComparison.Ordinal);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
                ex.PrintStackTrace();
                AssertTrue(false);
            }
        }

        public virtual void TestJira_1743_5()
        {
            string schemapath = fDataDir+"/jira_bugs/1743_5.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("enumeration-valid-restriction: Enumeration value '3d' is not "
                                                 + "in the value space of the base type, UnionType1");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
                fErrSysId.EndsWith("1743_5.xsd", StringComparison.Ordinal);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
                ex.PrintStackTrace();
                AssertTrue(false);
            }
        }

        public virtual void TestJira_1743_6()
        {
            string schemapath = fDataDir+"/jira_bugs/1743_6.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
                ex.PrintStackTrace();
                AssertTrue(false);
            }
        }

        public virtual void TestJira_1743_7()
        {
            string schemapath = fDataDir+"/jira_bugs/1743_7.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertTrue(failureList.Count == 2);
                fErrSysId.EndsWith("1743_7.xsd", StringComparison.Ordinal);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
                ex.PrintStackTrace();
                AssertTrue(false);
            }
        }

        public virtual void TestJira_1743_8()
        {
            string schemapath = fDataDir+"/jira_bugs/1743_8.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                AssertTrue(failureList.Count == 2);
                fErrSysId.EndsWith("1743_8.xsd", StringComparison.Ordinal);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
                ex.PrintStackTrace();
                AssertTrue(false);
            }
        }

        public virtual void TestJira_1744_1()
        {
            string xmlfile = fDataDir+"/jira_bugs/1744_1.xml";
            string schemapath = fDataDir+"/jira_bugs/1744_1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new FileInfo(schemapath));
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

        public virtual void TestJira_1744_2()
        {
            string xmlfile = fDataDir+"/jira_bugs/1744_2.xml";
            string schemapath = fDataDir+"/jira_bugs/1744_1.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new FileInfo(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new DOMSource(GetDomDocument(xmlfile)));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-datatype-valid.4.1.4: The value '3 2012-08-07' of element 'X' is not valid "
                                                  + "with the required simple type. Value '3' is not valid with any member of union type 'INT_AND_DATE'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
                ex.PrintStackTrace();
                AssertTrue(false);
            }
        }

        public virtual void TestJira_1744_3()
        {
            string xmlfile = fDataDir+"/jira_bugs/1744_3.xml";
            string schemapath = fDataDir+"/jira_bugs/1744_2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new FileInfo(schemapath));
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

        public virtual void TestJira_1744_4()
        {
            string xmlfile = fDataDir+"/jira_bugs/1744_4.xml";
            string schemapath = fDataDir+"/jira_bugs/1744_3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new FileInfo(schemapath));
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

        public virtual void TestJira_1744_5()
        {
            string xmlfile = fDataDir+"/jira_bugs/1744_4.xml";
            string schemapath = fDataDir+"/jira_bugs/1744_4.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new FileInfo(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new DOMSource(GetDomDocument(xmlfile)));
                AssertTrue(failureList.Count == 1);
                // test expected error messages
                IList expectedMsgList = new ArrayList();
                FailureMesgFragments mesgFragments = new FailureMesgFragments();
                mesgFragments.SetMessageFragment("cvc-datatype-valid.4.1.4: The value '2012-10-07 7756-10-05' of attribute "
                                                 + "'attr1' on element 'X' is not valid with the required simple type. Value '7756-10-05' "
                                                 + "is not valid with any member of union type 'DATE_TYPE'");
                expectedMsgList.Add(mesgFragments);
                AssertTrue(AreErrorMessagesConsistent(expectedMsgList));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
                ex.PrintStackTrace();
                AssertTrue(false);
            }
        }

        public virtual void TestJira_1744_6()
        {
            string xmlfile = fDataDir+"/jira_bugs/1744_5.xml";
            string schemapath = fDataDir+"/jira_bugs/1744_5.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new FileInfo(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new DOMSource(GetDomDocument(xmlfile)));
                AssertTrue(failureList.Count == 3);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
                ex.PrintStackTrace();
                AssertTrue(false);
            }
        }

        public virtual void TestJira_1744_7()
        {
            string xmlfile = fDataDir+"/jira_bugs/1744_6.xml";
            string schemapath = fDataDir+"/jira_bugs/1744_6.xsd";
            try {
                fSchemaFactory.ErrorHandler = this;
                Schema s = fSchemaFactory.NewSchema(new FileInfo(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                v.Validate(new DOMSource(GetDomDocument(xmlfile)));
                AssertTrue(failureList.Count == 3);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
                ex.PrintStackTrace();
                AssertTrue(false);
            }
        }

        public virtual void TestJira_1765_1()
        {
            string xmlfile = fDataDir+"/jira_bugs/1765_1.xml";
            string schemapath = fDataDir+"/jira_bugs/1765.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new FileInfo(schemapath));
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
