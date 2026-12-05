/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology for Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 * 
 * Contributors:
 *     David Carver (STAR) - initial API and implementation
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/testsuite/core/ExternalContextExprTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Core
{
    public class ExternalContextExprTest : AbstractPsychoPathTest
    {
        //Context Item expression that just uses the "name" element and no context item defined.
        public virtual void Test_externalcontextitem_1()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-1.xq";

            string expectedResult = "XPDY0002";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "name";
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, null); // no context node
                ResultSequence rs = eval.Evaluate(path);

                AnyType result = rs.First();

                actual = result.String_value();

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item is used as a string.
        public virtual void Test_externalcontextitem_2()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-2.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-2.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item is used as an integer.
        public virtual void Test_externalcontextitem_3()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-3.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-3.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item is used as a decimal.
        public virtual void Test_externalcontextitem_4()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-4.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-4.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item is used a float.
        public virtual void Test_externalcontextitem_5()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-5.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-5.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item is used as a double.
        public virtual void Test_externalcontextitem_6()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-6.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-6.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item is used as a boolean value.
        public virtual void Test_externalcontextitem_7()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-7.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-7.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item is used as a boolean with fn:not.
        public virtual void Test_externalcontextitem_8()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-8.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-8.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item is used as argument to sum function.
        public virtual void Test_externalcontextitem_9()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-9.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-9.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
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

        //Evaluation of external context item expression where context item used as part of addition operation.
        public virtual void Test_externalcontextitem_10()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-10.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-10.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as part of a subtraction operation.
        public virtual void Test_externalcontextitem_11()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-11.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-11.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as part of a multiplication operation.
        public virtual void Test_externalcontextitem_12()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-12.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-12.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as part of a modulus operation.
        public virtual void Test_externalcontextitem_13()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-13.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-13.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as part of a divison (div operator) operation.
        public virtual void Test_externalcontextitem_14()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-14.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-14.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as part of a divison (idiv operator) operation.
        public virtual void Test_externalcontextitem_15()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-15.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-15.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as part of a boolean expression (and operator).
        public virtual void Test_externalcontextitem_16()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-16.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-16.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as part of a boolean expression (or operator).
        public virtual void Test_externalcontextitem_17()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-17.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-17.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as argument to string-length function.
        public virtual void Test_externalcontextitem_18()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-18.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-18.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as argument to "avg" function.
        public virtual void Test_externalcontextitem_19()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-19.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-19.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as argument to "min" function.
        public virtual void Test_externalcontextitem_20()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-20.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-20.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as argument to "max" function.
        public virtual void Test_externalcontextitem_21()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-21.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-21.txt";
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

                AnyType result = rs.First();

                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as argument to "max" function.
        public virtual void Test_externalcontextitem_22()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-22.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-22.txt";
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

        //Reference to a context item that has not been bound.
        public virtual void Test_externalcontextitem_23()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-23.xq";
            string expectedResult = "XPDY0002";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = ExtractXPathExpression(xqFile, inputFile);
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, null); // no context
                ResultSequence rs = eval.Evaluate(path);

                AnyType result = rs.First();
                actual = result.String_value();
            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of external context item expression where context item used as argument to "max" function.
        public virtual void Test_externalcontextitem_24()
        {
            string inputFile = "/TestSources/works-mod.xml";
            string xqFile = "/Queries/XQuery/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-24.xq";
            string resultFile = "/ExpectedTestResults/Expressions/ContextExpr/ExternalContextExpr/externalcontextitem-22.txt";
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
