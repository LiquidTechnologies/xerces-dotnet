/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 * 
 * Contributors:
 *     David Carver - STAR - initial api and implementation bug 262765 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/testsuite/schema/UserDefinedSITest.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections.Generic;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Schemas
{
    public class UserDefinedSITest : AbstractPsychoPathTest
    {
        //Evaluation of simple constructor function for user defined data type derived from xs:integer.
        public virtual void Test_user_defined_1()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/UserDefinedSI/user-defined-1.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/UserDefinedSI/user-defined-1.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = "myType:sizeType(1)";
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = BuildResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               ex.PrintStackTrace();
               actual = ex.Code();
            } catch (DynamicError ex) {
               ex.PrintStackTrace();
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of simple constructor function violation for user defined data type derived from xs:integer.
        public virtual void Test_user_defined_2()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            List<string> expectedResult = JavaArrays.AsList( "FORG0001", "XQST0009", "XPST0017" );

            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = "myType:sizeType(20)";
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = BuildResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }
            AssertTrue("Expected one of " + expectedResult + " but actual was: " + actual, expectedResult.Contains(actual));
        }

        //Evaluation of simple constructor function for used in addition operation. Type derived from xs:integer.
        public virtual void Test_user_defined_3()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/UserDefinedSI/user-defined-3.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/UserDefinedSI/user-defined-3.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = "myType:sizeType(1) + myType:sizeType(2)";
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = BuildResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               ex.PrintStackTrace();
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of simple constructor function for user defined data type derived from xs:string.
        public virtual void Test_user_defined_4()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/UserDefinedSI/user-defined-4.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/UserDefinedSI/user-defined-4.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = "myType:stringBased(\"valid value 4\")";
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = BuildResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of usage of fn:concat on constructor function for user defined data type derived from xs:string.
        public virtual void Test_user_defined_5()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/UserDefinedSI/user-defined-5.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/UserDefinedSI/user-defined-5.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = ExtractXPathExpression(xqFile, inputFile);
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = BuildResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Use constructor function to cast a value to its base type (xs:integer).
        public virtual void Test_user_defined_6()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/UserDefinedSI/user-defined-6.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/UserDefinedSI/user-defined-6.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = ExtractXPathExpression(xqFile, inputFile);
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = BuildResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Use constructor function to check if user defined type is castable as its base type (xs:integer).
        public virtual void Test_user_defined_7()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/UserDefinedSI/user-defined-7.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/UserDefinedSI/user-defined-7.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = ExtractXPathExpression(xqFile, inputFile);
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = BuildResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Use constructor function to evaluate if two user defined types can be casted to another user defined type.
        public virtual void Test_user_defined_8()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/UserDefinedSI/user-defined-8.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/UserDefinedSI/user-defined-8.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = ExtractXPathExpression(xqFile, inputFile);
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = BuildResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Use constructor function to evaluate if two user defined types are castable to another user defined type.
        public virtual void Test_user_defined_9()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/UserDefinedSI/user-defined-9.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/UserDefinedSI/user-defined-9.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = ExtractXPathExpression(xqFile, inputFile);
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = BuildResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Use constructor functions on addition operation on two user defined types.
        public virtual void Test_user_defined_10()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/UserDefinedSI/user-defined-10.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/UserDefinedSI/user-defined-10.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = ExtractXPathExpression(xqFile, inputFile);
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = BuildResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               ex.PrintStackTrace();
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        private Schema LoadSchema()
        {
            string schemaFile = "/TestSources/userdefined.xsd";
              SchemaFactory schemaFactory = new XMLSchemaFactory();
              Uri schemaURL = bundle.GetEntry(schemaFile);
              Schema jaxpschema = schemaFactory.NewSchema(schemaURL);
            return jaxpschema;
        }
    }
}
