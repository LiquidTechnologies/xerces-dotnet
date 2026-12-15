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
// (org/apache/xerces/tests/PSVITests.java, xml-schema-1.1-tests commit c4710e26).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Assertion;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using LiquidTechnologies.XPath2.Tests.JUnit;

namespace LiquidTechnologies.Xerces.Tests.Xsd11
{
    using Schema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;

    public class PSVITests : XercesAbstractTestCase
    {
        public PSVITests(string name) : base(name)
        {
        }

        public virtual void TestPsvi1()
        {
            string xmlfile = fDataDir+"/psvi/test1.xml";
            string schemapath = fDataDir+"/psvi/test1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                PSVIProvider psviProvider = (PSVIProvider) v;
                PSVIHandler psviHandler = new PSVIHandler(psviProvider);
                v.ErrorHandler = this;
                v.Validate(new SAXSource(new InputSource(xmlfile)), new SAXResult(psviHandler));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
                // check memberType PSVI property
                XSSimpleTypeDefinition memType = ((ElementPSVI)(psviHandler.ElementPsviInfo)["X"]).MemberTypeDefinition;
                AssertEquals(((XSSimpleTypeDecl) memType).Name, "date");
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestPsvi2()
        {
            string xmlfile = fDataDir+"/psvi/test1.xml";
            string schemapath = fDataDir+"/psvi/test2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                PSVIProvider psviProvider = (PSVIProvider) v;
                PSVIHandler psviHandler = new PSVIHandler(psviProvider);
                v.ErrorHandler = this;
                v.Validate(new SAXSource(new InputSource(xmlfile)), new SAXResult(psviHandler));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
                // check memberType PSVI property
                XSSimpleTypeDefinition memType = ((ElementPSVI)(psviHandler.ElementPsviInfo)["X"]).MemberTypeDefinition;
                AssertEquals(((XSSimpleTypeDecl) memType).Name, "MYDATE2");
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestPsvi3()
        {
            string xmlfile = fDataDir+"/psvi/test2.xml";
            string schemapath = fDataDir+"/psvi/test2.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                PSVIProvider psviProvider = (PSVIProvider) v;
                PSVIHandler psviHandler = new PSVIHandler(psviProvider);
                v.ErrorHandler = this;
                v.Validate(new SAXSource(new InputSource(xmlfile)), new SAXResult(psviHandler));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
                // check memberType PSVI property
                XSSimpleTypeDefinition memType = ((ElementPSVI)(psviHandler.ElementPsviInfo)["X"]).MemberTypeDefinition;
                AssertEquals(((XSSimpleTypeDecl) memType).Name, "MYDATE2");
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestPsvi4()
        {
            string xmlfile = fDataDir+"/psvi/test3.xml";
            string schemapath = fDataDir+"/psvi/test3.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                PSVIProvider psviProvider = (PSVIProvider) v;
                PSVIHandler psviHandler = new PSVIHandler(psviProvider);
                v.ErrorHandler = this;
                v.Validate(new SAXSource(new InputSource(xmlfile)), new SAXResult(psviHandler));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
                // check memberType PSVI property
                IDictionary attrPsviInfo = psviHandler.AttributePsviInfo;
                AttributePSVI attrPsvi1 = (AttributePSVI) attrPsviInfo["dt1"];
                XSSimpleTypeDefinition memType1 = attrPsvi1.MemberTypeDefinition;
                AssertEquals(((XSSimpleTypeDecl) memType1).Name, "date");
                AttributePSVI attrPsvi2 = (AttributePSVI) attrPsviInfo["dt2"];
                XSSimpleTypeDefinition memType2 = attrPsvi2.MemberTypeDefinition;
                AssertEquals(((XSSimpleTypeDecl) memType2).Name, "MYDATE2");
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestPsvi5()
        {
            string xmlfile = fDataDir+"/psvi/test3.xml";
            string schemapath = fDataDir+"/psvi/test4.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                PSVIProvider psviProvider = (PSVIProvider) v;
                PSVIHandler psviHandler = new PSVIHandler(psviProvider);
                v.ErrorHandler = this;
                v.Validate(new SAXSource(new InputSource(xmlfile)), new SAXResult(psviHandler));
                AssertNull(fErrSysId);
                AssertNull(fFatErrSysId);
                // check memberType PSVI property
                IDictionary attrPsviInfo = psviHandler.AttributePsviInfo;
                AttributePSVI attrPsvi1 = (AttributePSVI) attrPsviInfo["dt1"];
                XSSimpleTypeDefinition memType1 = attrPsvi1.MemberTypeDefinition;
                AssertEquals(((XSSimpleTypeDecl) memType1).Name, "MYDATE2");
                AttributePSVI attrPsvi2 = (AttributePSVI) attrPsviInfo["dt2"];
                XSSimpleTypeDefinition memType2 = attrPsvi2.MemberTypeDefinition;
                AssertEquals(((XSSimpleTypeDecl) memType2).Name, "MYDATE2");
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               ex.PrintStackTrace();
               AssertTrue(false);
            }
        }

        public virtual void TestPsvi6()
        {
            string xmlfile = fDataDir+"/attributes/test1_1.xml";
            string schemapath = fDataDir+"/attributes/test1.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                PSVIDocumentImpl resultDoc = new PSVIDocumentImpl();
                v.Validate(new DOMSource(GetDomDocument(xmlfile)), new DOMResult(resultDoc));
                AssertTrue(GetInheritedAttributeList(resultDoc, "BookStore").Length == 0);
                AssertTrue(GetInheritedAttributeList(resultDoc, "Book").Length == 1);
                AssertEquals("storename", GetInhrAttributeName(resultDoc, "Book", 0));
                AssertEquals("Barnes and Noble", GetInhrAttrValue(resultDoc, "Book", 0));
                AssertEquals("storename", GetInhrAttributeName(resultDoc, "Title", 0));
                AssertEquals("Barnes and Noble", GetInhrAttrValue(resultDoc, "Title", 0));
                AssertEquals("paperback", GetInhrAttributeName(resultDoc, "Title", 1));
                AssertEquals("yes", GetInhrAttrValue(resultDoc, "Title", 1));
                AssertEquals("storename", GetInhrAttributeName(resultDoc, "Author", 0));
                AssertEquals("Barnes and Noble", GetInhrAttrValue(resultDoc, "Author", 0));
                AssertEquals("storename", GetInhrAttributeName(resultDoc, "Date", 0));
                AssertEquals("Barnes and Noble", GetInhrAttrValue(resultDoc, "Date", 0));
                AssertEquals("storename", GetInhrAttributeName(resultDoc, "ISBN", 0));
                AssertEquals("Barnes and Noble", GetInhrAttrValue(resultDoc, "ISBN", 0));
                AssertEquals("paperback", GetInhrAttributeName(resultDoc, "ISBN", 1));
                AssertEquals("yes", GetInhrAttrValue(resultDoc, "ISBN", 1));
                AssertEquals("storename", GetInhrAttributeName(resultDoc, "Publisher", 0));
                AssertEquals("Barnes and Noble", GetInhrAttrValue(resultDoc, "Publisher", 0));
                AssertEquals("paperback", GetInhrAttributeName(resultDoc, "Publisher", 1));
                AssertEquals("yes", GetInhrAttrValue(resultDoc, "Publisher", 1));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               AssertTrue(false);
               ex.PrintStackTrace();
            }
        }

        public virtual void TestPsvi7()
        {
            string xmlfile = fDataDir+"/psvi/test5.xml";
            string schemapath = fDataDir+"/psvi/test5.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                PSVIDocumentImpl resultDoc = new PSVIDocumentImpl();
                v.Validate(new DOMSource(GetDomDocument(xmlfile)), new DOMResult(resultDoc));
                ObjectList failedAssertions = GetFailedAssertions(resultDoc, "x");
                AssertTrue(failedAssertions.Length == 1);
                XSAssert failedAssert = (XSAssert) failedAssertions.Item(0);
                AssertEquals("#AnonType_x", XS11TypeHelper.GetSchemaTypeName(failedAssert.TypeDefinition));
                AssertEquals("a = 'hello'", failedAssert.Test.XPathStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               AssertTrue(false);
               ex.PrintStackTrace();
            }
        }

        public virtual void TestPsvi8()
        {
            string xmlfile = fDataDir+"/psvi/test6.xml";
            string schemapath = fDataDir+"/psvi/test6.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                PSVIDocumentImpl resultDoc = new PSVIDocumentImpl();
                v.Validate(new DOMSource(GetDomDocument(xmlfile)), new DOMResult(resultDoc));
                ObjectList failedAssertions = GetFailedAssertions(resultDoc, "x");
                AssertTrue(failedAssertions.Length == 1);
                XSAssert failedAssert = (XSAssert) failedAssertions.Item(0);
                AssertEquals("MY_INT", XS11TypeHelper.GetSchemaTypeName(failedAssert.TypeDefinition));
                AssertEquals("$value mod 2 = 0", failedAssert.Test.XPathStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               AssertTrue(false);
               ex.PrintStackTrace();
            }
        }

        public virtual void TestPsvi9()
        {
            string xmlfile = fDataDir+"/psvi/test7.xml";
            string schemapath = fDataDir+"/psvi/test7.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                PSVIDocumentImpl resultDoc = new PSVIDocumentImpl();
                v.Validate(new DOMSource(GetDomDocument(xmlfile)), new DOMResult(resultDoc));
                ObjectList failedAssertions = GetFailedAssertions(resultDoc, "x");
                AssertTrue(failedAssertions.Length == 2);
                XSAssert failedAssert1 = (XSAssert) failedAssertions.Item(0);
                AssertEquals("MY_INT", XS11TypeHelper.GetSchemaTypeName(failedAssert1.TypeDefinition));
                AssertEquals("($value + 1) mod 2 = 0", failedAssert1.Test.XPathStr);
                XSAssert failedAssert2 = (XSAssert) failedAssertions.Item(1);
                AssertEquals("MY_INT", XS11TypeHelper.GetSchemaTypeName(failedAssert2.TypeDefinition));
                AssertEquals("($value + 3) mod 2 = 0", failedAssert2.Test.XPathStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               AssertTrue(false);
               ex.PrintStackTrace();
            }
        }

        public virtual void TestPsvi10()
        {
            string xmlfile = fDataDir+"/psvi/test8.xml";
            string schemapath = fDataDir+"/psvi/test8.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                PSVIDocumentImpl resultDoc = new PSVIDocumentImpl();
                v.Validate(new DOMSource(GetDomDocument(xmlfile)), new DOMResult(resultDoc));
                ObjectList failedAssertions = GetFailedAssertions(resultDoc, "x");
                AssertTrue(failedAssertions.Length == 1);
                XSAssert failedAssert = (XSAssert) failedAssertions.Item(0);
                AssertEquals("X_TYPE", XS11TypeHelper.GetSchemaTypeName(failedAssert.TypeDefinition));
                AssertEquals("a", failedAssert.Test.XPathStr);
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               AssertTrue(false);
               ex.PrintStackTrace();
            }
        }

        public virtual void TestPsvi11()
        {
            string xmlfile = fDataDir+"/psvi/test9_1.xml";
            string schemapath = fDataDir+"/psvi/test9.xsd";
            try {
                fSchemaFactory.SetFeature(CTA_FULL_XPATH, false);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                PSVIDocumentImpl resultDoc = new PSVIDocumentImpl();
                v.Validate(new DOMSource(GetDomDocument(xmlfile)), new DOMResult(resultDoc));
                XSTypeAlternative typeAlternative = GetTypeAlternative(resultDoc, "x");
                AssertEquals("@a = 1", typeAlternative.TestStr);
                AssertEquals("A_TYPE", XS11TypeHelper.GetSchemaTypeName(typeAlternative.TypeDefinition));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               AssertTrue(false);
               ex.PrintStackTrace();
            }
        }

        public virtual void TestPsvi12()
        {
            string xmlfile = fDataDir+"/psvi/test9_2.xml";
            string schemapath = fDataDir+"/psvi/test9.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                PSVIDocumentImpl resultDoc = new PSVIDocumentImpl();
                v.Validate(new DOMSource(GetDomDocument(xmlfile)), new DOMResult(resultDoc));
                XSTypeAlternative typeAlternative = GetTypeAlternative(resultDoc, "x");
                AssertNull(typeAlternative.TestStr);
                AssertEquals("anyType", XS11TypeHelper.GetSchemaTypeName(typeAlternative.TypeDefinition));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               AssertTrue(false);
               ex.PrintStackTrace();
            }
        }

        public virtual void TestPsvi13()
        {
            string xmlfile = fDataDir+"/psvi/test9_1.xml";
            string schemapath = fDataDir+"/psvi/test10.xsd";
            try {
                fSchemaFactory.SetFeature(CTA_FULL_XPATH, false);
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                PSVIDocumentImpl resultDoc = new PSVIDocumentImpl();
                v.Validate(new DOMSource(GetDomDocument(xmlfile)), new DOMResult(resultDoc));
                XSTypeAlternative typeAlternative = GetTypeAlternative(resultDoc, "x");
                AssertEquals("@a = 1", typeAlternative.TestStr);
                AssertEquals("A_TYPE", XS11TypeHelper.GetSchemaTypeName(typeAlternative.TypeDefinition));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               AssertTrue(false);
               ex.PrintStackTrace();
            }
        }

        public virtual void TestPsvi14()
        {
            string xmlfile = fDataDir+"/psvi/test9_2.xml";
            string schemapath = fDataDir+"/psvi/test10.xsd";
            try {
                Schema s = fSchemaFactory.NewSchema(new StreamSource(schemapath));
                Validator v = s.NewValidator();
                v.ErrorHandler = this;
                PSVIDocumentImpl resultDoc = new PSVIDocumentImpl();
                v.Validate(new DOMSource(GetDomDocument(xmlfile)), new DOMResult(resultDoc));
                XSTypeAlternative typeAlternative = GetTypeAlternative(resultDoc, "x");
                AssertNull(typeAlternative.TestStr);
                AssertEquals("error", XS11TypeHelper.GetSchemaTypeName(typeAlternative.TypeDefinition));
            } catch(Exception ex) when (!(ex is AssertionFailedError)) {
               AssertTrue(false);
               ex.PrintStackTrace();
            }
        }
    }
}
