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
// (org/eclipse/wst/xml/xpath2/processor/testsuite/functions/ContextPositionFuncTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Functions
{
    public class ContextPositionFuncTest : AbstractPsychoPathTest
    {
        //Simple position test, where the context node is an element node and position is first.
        public virtual void Test_position_1()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-1.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-1.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position", for which no context node is defined.
        public virtual void Test_position_2()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-2.xq";

            string expectedResult = "XPDY0002";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "position()";
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);
                Evaluator eval = new DefaultEvaluator(dc, null);  // no context document!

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

        //Evaluation of "fn:position", where the last node is selected.
        public virtual void Test_position_3()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-3.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-3.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" together with the fn:last function (format position() = last()).
        public virtual void Test_position_4()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-4.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-4.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" together with the fn:last function (format last() = position()).
        public virtual void Test_position_5()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-5.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-5.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" together with a variable of type integer.
        public virtual void Test_position_6()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-6.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-6.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" together with a variable of type string casted to integer inside the predicate.
        public virtual void Test_position_7()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-7.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-7.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position", where two position functions are used inside the predicate.
        public virtual void Test_position_8()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-8.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-8.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position", where the position function is part of a second predicate.
        public virtual void Test_position_9()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-9.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-9.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position", where the position function is part of the first of two predicates.
        public virtual void Test_position_10()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-10.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-10.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" used in conjunction with the fn:not function.
        public virtual void Test_position_11()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-11.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-11.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" used as part of a predicate to a wildcrard (*).
        public virtual void Test_position_12()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-12.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-12.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" used together with an addition operation.
        public virtual void Test_position_13()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-13.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-13.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" used together with a subtraction operation.
        public virtual void Test_position_14()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-14.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-14.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" used together with a multiplication operation.
        public virtual void Test_position_15()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-15.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-15.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" used together with a division operation (div).
        public virtual void Test_position_16()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-16.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-16.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" used together with a division operation (idiv).
        public virtual void Test_position_17()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-17.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-17.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" used together with logical operation ("and" operand and "fn:true").
        public virtual void Test_position_18()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-18.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-18.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" used together with logical operation ("and" operand and "fn:false").
        public virtual void Test_position_19()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-19.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-19.txt";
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

        //Evaluation of "fn:position" used together with logical operation ("or" operand and "fn:true").
        public virtual void Test_position_20()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-20.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-20.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" used together with logical operation ("or" operand and "fn:false").
        public virtual void Test_position_21()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-21.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-21.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:position" used in the middle of a path expression.
        public virtual void Test_position_22()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextPositionFunc/position-22.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextPositionFunc/position-22.txt";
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

                actual = BuildXMLResultString(rs);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }
    }
}
