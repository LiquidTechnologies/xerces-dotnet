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
// (org/eclipse/wst/xml/xpath2/processor/testsuite/schema/NotationEQSITest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Schemas
{
    public class NotationEQSITest : AbstractPsychoPathTest
    {
        //Notation comparison.
        public virtual void Test_Comp_notation_1()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-1.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-1.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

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

        //Notation comparison.
        public virtual void Test_Comp_notation_2()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-2.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notationalt-2.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Notation comparison.
        public virtual void Test_Comp_notation_3()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-3.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-3.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Notation comparison using "ne".
        public virtual void Test_Comp_notation_4()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-4.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-4.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Notation comparison using "ne".
        public virtual void Test_Comp_notation_5()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-5.xq";
            string expectedResult = "true";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Notation comparison using "ne".
        public virtual void Test_Comp_notation_6()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-6.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-6.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "eq" and used with fn:not - returns false.
        public virtual void Test_Comp_notation_7()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-7.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-7.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "eq" and used with fn:not - returns true.
        public virtual void Test_Comp_notation_8()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-8.xq";
            string expectedResult = "true";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "ne" and used with fn:not - returns true.
        public virtual void Test_Comp_notation_9()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-9.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-9.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "ne" and used with fn:not - returns false.
        public virtual void Test_Comp_notation_10()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-10.xq";
            string expectedResult = "false";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "eq" and used with fn:boolean function.
        public virtual void Test_Comp_notation_11()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-11.xq";
            string expectedResult = "true";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "ne" and used with fn:boolean function.
        public virtual void Test_Comp_notation_12()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-12.xq";
            string expectedResult = "true";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "eq" used in boolean expression with "fn:true" and "and".
        public virtual void Test_Comp_notation_13()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-13.xq";
            string expectedResult = "false";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "ne" used in boolean expression with "fn:true" and "and".
        public virtual void Test_Comp_notation_14()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-14.xq";
            string expectedResult = "false";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "eq" used in boolean expression with "fn:true" and "or".
        public virtual void Test_Comp_notation_15()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-15.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-15.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "ne" used in boolean expression with "fn:true" and "or".
        public virtual void Test_Comp_notation_16()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-16.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-16.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "eq" used in boolean expression with "fn:false" and "and".
        public virtual void Test_Comp_notation_17()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-17.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-17.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "ne" used in boolean expression with "fn:false" and "and".
        public virtual void Test_Comp_notation_18()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-18.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-18.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "eq" used in boolean expression with "fn:false" and "or".
        public virtual void Test_Comp_notation_19()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-19.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-19.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of notation comparison using "ne" used in boolean expression with "fn:false" and "or".
        public virtual void Test_Comp_notation_20()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-20.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-20.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of expression for notation comparison using "eq" ar argument to "fn:false" function.
        public virtual void Test_Comp_notation_21()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-21.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-21.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        //Evaluation of expression for notation comparison using "ne" ar argument to "fn:false" function.
        public virtual void Test_Comp_notation_22()
        {
            string inputFile = "/TestSources/notation.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/NotationEQSI/Comp-notation-22.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/NotationEQSI/Comp-notation-22.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("myns", "http://www.example.com/notation");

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

        private Schema LoadSchema()
        {
            string schemaFile = "/TestSources/notationschema.xsd";
              SchemaFactory schemaFactory = new XMLSchemaFactory();
              Uri schemaURL = bundle.GetEntry(schemaFile);
              Schema jaxpschema = schemaFactory.NewSchema(schemaURL);
            return jaxpschema;
        }
    }
}
