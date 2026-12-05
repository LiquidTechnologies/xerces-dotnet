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
// (org/eclipse/wst/xml/xpath2/processor/testsuite/core/ParenExprTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Core
{
    public class ParenExprTest : AbstractPsychoPathTest
    {
        //Arithmetic operations.
        public virtual void Test_Parenexpr_1()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/PrimaryExpr/ParenExpr/Parenexpr-1.xq";
            string resultFile = "/ExpectedTestResults/Expressions/PrimaryExpr/ParenExpr/Parenexpr-1.txt";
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

        //Arithmetic operations.
        public virtual void Test_Parenexpr_2()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/PrimaryExpr/ParenExpr/Parenexpr-2.xq";
            string resultFile = "/ExpectedTestResults/Expressions/PrimaryExpr/ParenExpr/Parenexpr-2.txt";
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

        //Arithmetic operations.
        public virtual void Test_Parenexpr_3()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/PrimaryExpr/ParenExpr/Parenexpr-3.xq";
            string resultFile = "/ExpectedTestResults/Expressions/PrimaryExpr/ParenExpr/Parenexpr-3.txt";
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

        //Arithmetic operations.
        public virtual void Test_Parenexpr_4()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/PrimaryExpr/ParenExpr/Parenexpr-4.xq";
            string resultFile = "/ExpectedTestResults/Expressions/PrimaryExpr/ParenExpr/Parenexpr-4.txt";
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

        //Arithmetic operations.
        public virtual void Test_Parenexpr_5()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/PrimaryExpr/ParenExpr/Parenexpr-5.xq";
            string resultFile = "/ExpectedTestResults/Expressions/PrimaryExpr/ParenExpr/Parenexpr-5.txt";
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

        //Arithmetic operations.
        public virtual void Test_Parenexpr_6()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/PrimaryExpr/ParenExpr/Parenexpr-6.xq";
            string resultFile = "/ExpectedTestResults/Expressions/PrimaryExpr/ParenExpr/Parenexpr-6.txt";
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

        //Arithmetic operations.
        public virtual void Test_Parenexpr_7()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/PrimaryExpr/ParenExpr/Parenexpr-7.xq";
            string resultFile = "/ExpectedTestResults/Expressions/PrimaryExpr/ParenExpr/Parenexpr-7.txt";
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

        //Arithmetic operations.
        public virtual void Test_Parenexpr_8()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/PrimaryExpr/ParenExpr/Parenexpr-8.xq";
            string resultFile = "/ExpectedTestResults/Expressions/PrimaryExpr/ParenExpr/Parenexpr-8.txt";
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

        //Logical expressions.
        public virtual void Test_Parenexpr_9()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/PrimaryExpr/ParenExpr/Parenexpr-9.xq";
            string resultFile = "/ExpectedTestResults/Expressions/PrimaryExpr/ParenExpr/Parenexpr-9.txt";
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

        //Logical expressions.
        public virtual void Test_Parenexpr_10()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/PrimaryExpr/ParenExpr/Parenexpr-10.xq";
            string resultFile = "/ExpectedTestResults/Expressions/PrimaryExpr/ParenExpr/Parenexpr-10.txt";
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

        //Literal.
        public virtual void Test_Parenexpr_13()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/PrimaryExpr/ParenExpr/Parenexpr-13.xq";
            string resultFile = "/ExpectedTestResults/Expressions/PrimaryExpr/ParenExpr/Parenexpr-13.txt";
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

        //Sequence.
        public virtual void Test_Parenexpr_14()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/PrimaryExpr/ParenExpr/Parenexpr-14.xq";
            string resultFile = "/ExpectedTestResults/Expressions/PrimaryExpr/ParenExpr/Parenexpr-14.txt";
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

                Iterator iterator = rs.Iterator();
                actual = "";
                while (iterator.HasNext()) {
                    AnyType result = (AnyType)iterator.Next();
                    actual = actual + result.String_value() + " ";
                }

                actual = actual.JavaTrim();

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }
    }
}
