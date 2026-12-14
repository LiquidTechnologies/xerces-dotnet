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
// (org/apache/xerces/impl/xs/identity/IDConstraintTest.java, commit 12a1d295).

using System;
using System.Collections;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Tests.Util;
using LiquidTechnologies.Xerces.Impl.Xs.Identity;

namespace LiquidTechnologies.Xerces.Tests.Org.Apache.Xerces.Impl.Xs.Identity
{
    using Schema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

    [TestFixture]
    public class IDConstraintTest : XercesAbstractTestCase
    {
        [Test]
        public void TestIDConstraint1()
        {
            string xmlFile = "tests/idc/idc_1_valid_1.xml";
            string schemaPath = "tests/idc/idc_1.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.IsNull(fErrSysId);
            ClassicAssert.IsNull(fFatErrSysId);
        }

        [Test]
        public void TestIDConstraint2()
        {
            string xmlFile = "tests/idc/idc_1_invalid_1.xml";
            string schemaPath = "tests/idc/idc_1.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(3, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'destNodeRef_key' with value 'node2' not found for identity constraint of element 'nffg'");
            expectedMessages.Add(messageFragments);
            messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [nffg1] found for identity constraint \"nffgName_key\" of element \"root\"");
            expectedMessages.Add(messageFragments);
            messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'srcNodeRef_key' with value 'node1' not found for identity constraint of element 'nffg'");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint3()
        {
            string xmlFile = "tests/idc/idc_1_invalid_2.xml";
            string schemaPath = "tests/idc/idc_1.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(3, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [node1] found for identity constraint \"nodeName_key\" of element \"nffg\"");
            expectedMessages.Add(messageFragments);
            messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'destNodeRef_key' with value 'node2' not found for identity constraint of element 'nffg'");
            expectedMessages.Add(messageFragments);
            messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'srcNodeRef_key' with value 'node1' not found for identity constraint of element 'nffg'");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint4()
        {
            string xmlFile = "tests/idc/idc_1_invalid_3.xml";
            string schemaPath = "tests/idc/idc_1.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(4, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [node1] found for identity constraint \"nodeName_key\" of element \"nffg\"");
            expectedMessages.Add(messageFragments);
            messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'destNodeRef_key' with value 'node2' not found for identity constraint of element 'nffg'");
            expectedMessages.Add(messageFragments);
            messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [node2] found for identity constraint \"nodeName_key\" of element \"nffg\"");
            expectedMessages.Add(messageFragments);
            messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'srcNodeRef_key' with value 'node1' not found for identity constraint of element 'nffg'");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint5()
        {
            string xmlFile = "tests/idc/idc_2_valid_1.xml";
            string schemaPath = "tests/idc/idc_2.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.IsNull(fErrSysId);
            ClassicAssert.IsNull(fFatErrSysId);
        }

        [Test]
        public void TestIDConstraint6()
        {
            string xmlFile = "tests/idc/idc_2_valid_2.xml";
            string schemaPath = "tests/idc/idc_2.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.IsNull(fErrSysId);
            ClassicAssert.IsNull(fFatErrSysId);
        }

        [Test]
        public void TestIDConstraint7()
        {
            string xmlFile = "tests/idc/idc_2_invalid_1.xml";
            string schemaPath = "tests/idc/idc_2.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(1, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.1: Duplicate unique value [3] found for identity constraint \"unique_1\" of element \"root\"");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint8()
        {
            string xmlFile = "tests/idc/idc_2_invalid_2.xml";
            string schemaPath = "tests/idc/idc_2.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(1, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.1: Duplicate unique value [3] found for identity constraint \"unique_1\" of element \"root\"");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint9()
        {
            string xmlFile = "tests/idc/idc_3_valid_1.xml";
            string schemaPath = "tests/idc/idc_3.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.IsNull(fErrSysId);
            ClassicAssert.IsNull(fFatErrSysId);
        }

        [Test]
        public void TestIDConstraint10()
        {
            string xmlFile = "tests/idc/idc_3_invalid_1.xml";
            string schemaPath = "tests/idc/idc_3.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(1, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [3] found for identity constraint \"key_1\" of element \"root\"");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint11()
        {
            string xmlFile = "tests/idc/idc_3_invalid_2.xml";
            string schemaPath = "tests/idc/idc_3.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(1, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.2.1.a: Element \"root\" has no value for the key \"key_1\"");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint12()
        {
            string xmlFile = "tests/idc/idc_4_valid_1.xml";
            string schemaPath = "tests/idc/idc_4.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.IsNull(fErrSysId);
            ClassicAssert.IsNull(fFatErrSysId);
        }

        [Test]
        public void TestIDConstraint13()
        {
            string xmlFile = "tests/idc/idc_4_valid_2.xml";
            string schemaPath = "tests/idc/idc_4.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.IsNull(fErrSysId);
            ClassicAssert.IsNull(fFatErrSysId);
        }

        [Test]
        public void TestIDConstraint14()
        {
            string xmlFile = "tests/idc/idc_4_invalid_1.xml";
            string schemaPath = "tests/idc/idc_4.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(1, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.1: Duplicate unique value [3] found for identity constraint \"unique_1\" of element \"root\"");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint15()
        {
            string xmlFile = "tests/idc/idc_4_invalid_2.xml";
            string schemaPath = "tests/idc/idc_4.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(1, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.1: Duplicate unique value [3] found for identity constraint \"unique_1\" of element \"root\"");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint16()
        {
            string xmlFile = "tests/idc/idc_5_valid_1.xml";
            string schemaPath = "tests/idc/idc_5.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.IsNull(fErrSysId);
            ClassicAssert.IsNull(fFatErrSysId);
        }

        [Test]
        public void TestIDConstraint17()
        {
            string xmlFile = "tests/idc/idc_5_invalid_1.xml";
            string schemaPath = "tests/idc/idc_5.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(1, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [3] found for identity constraint \"key_1\" of element \"root\"");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint18()
        {
            string xmlFile = "tests/idc/idc_5_invalid_2.xml";
            string schemaPath = "tests/idc/idc_5.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(1, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.2.1.a: Element \"root\" has no value for the key \"key_1\"");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint19()
        {
            string xmlFile = "tests/idc/idc_6_valid_1.xml";
            string schemaPath = "tests/idc/idc_6.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.IsNull(fErrSysId);
            ClassicAssert.IsNull(fFatErrSysId);
        }

        [Test]
        public void TestIDConstraint20()
        {
            string xmlFile = "tests/idc/idc_6_invalid_1.xml";
            string schemaPath = "tests/idc/idc_6.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(1, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.2.2: Duplicate key value [7] found for identity constraint \"key_1\" of element \"X\"");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint21()
        {
            string xmlFile = "tests/idc/valid_1_1515.xml";
            string schemaPath = "tests/idc/jira_1515.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.IsNull(fErrSysId);
            ClassicAssert.IsNull(fFatErrSysId);
        }

        [Test]
        public void TestIDConstraint22()
        {
            string xmlFile = "tests/idc/valid_2_1515.xml";
            string schemaPath = "tests/idc/jira_1515.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.IsNull(fErrSysId);
            ClassicAssert.IsNull(fFatErrSysId);
        }

        [Test]
        public void TestIDConstraint23()
        {
            string xmlFile = "tests/idc/invalid_1_1515.xml";
            string schemaPath = "tests/idc/jira_1515.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(1, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("Identity Constraint error: the keyref identity constraint \"keyref\" refers to a key or unique that is out of scope");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint24()
        {
            string xmlFile = "tests/idc/jira_1585.xml";
            string schemaPath = "tests/idc/jira_1585.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.IsNull(fErrSysId);
            ClassicAssert.IsNull(fFatErrSysId);
        }

        [Test]
        public void TestIDConstraint25()
        {
            string xmlFile = "tests/idc/jira_1594.xml";
            string schemaPath = "tests/idc/jira_1594.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(1, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'keyref' with value '1' not found for identity constraint of element 'personnel'");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }

        [Test]
        public void TestIDConstraint26()
        {
            string xmlFile = "tests/idc/jira_1714_valid.xml";
            string schemaPath = "tests/idc/jira_1714.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.IsNull(fErrSysId);
            ClassicAssert.IsNull(fFatErrSysId);
        }

        [Test]
        public void TestIDConstraint27()
        {
            string xmlFile = "tests/idc/jira_1714_invalid.xml";
            string schemaPath = "tests/idc/jira_1714.xsd";
            Schema schema = fSchemaFactory.NewSchema(new StreamSource(schemaPath));
            Validator validator = schema.NewValidator();
            validator.ErrorHandler = this;
            validator.Validate(new StreamSource(xmlFile));
            ClassicAssert.AreEqual(1, failureList.Count);
            // test expected error messages
            IList expectedMessages = new ArrayList();
            FailureMesgFragments messageFragments = new FailureMesgFragments();
            messageFragments.SetMessageFragment("cvc-identity-constraint.4.3: Key 'Collectiontype_defined' with value 'object1' not found for identity constraint of element 'Root'");
            expectedMessages.Add(messageFragments);
            ClassicAssert.IsTrue(AreErrorMessagesConsistent(expectedMessages));
        }
    }
}
