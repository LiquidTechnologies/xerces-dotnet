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
// (org/eclipse/wst/xml/xpath2/processor/testsuite/core/NodeAfterTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Core
{
    public class NodeAfterTest : AbstractPsychoPathTest
    {
        //Evaluation of a Node expression With the operands/operator set with the following format: empty Sequence ">>" empty Sequence.
        public virtual void Test_nodeexpression33()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpression33.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpression33.txt";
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

        //Evaluation of a Node expression With the operands/operator set with the following format: empty Sequence ">>" Single Node Element.
        public virtual void Test_nodeexpression35()
        {
            string inputFile = "/TestSources/works.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpression35.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpression35.txt";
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

        //Evaluation of a Node expression With the operands/operator set with the following format: empty Sequence ">>" Sequence of single Element Node.
        public virtual void Test_nodeexpression36()
        {
            string inputFile = "/TestSources/staff.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpression36.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpression36.txt";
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

        //Evaluation of a Node expression With the operands/operator set with the following format: Single Node Element ">>" empty Sequence.
        public virtual void Test_nodeexpression41()
        {
            string inputFile = "/TestSources/works.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpression41.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpression41.txt";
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

        //Evaluation of a Node expression With the operands/operator set with the following format: Single Node Element ">>" Single Node Element.
        public virtual void Test_nodeexpression43()
        {
            string inputFile = "/TestSources/works.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpression43.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpression43.txt";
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

        //Evaluation of a Node expression With the operands/operator set with the following format: Single Node Element ">>" Sequence of single Element Node.
        public virtual void Test_nodeexpression44()
        {
            string inputFile = "/TestSources/works.xml";
            string inputFile2 = "/TestSources/staff.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpression44.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpression44.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Uri fileURL2 = bundle.GetEntry(inputFile2);
            Load2DOMDocument(fileURL, fileURL2);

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

        //Evaluation of a Node expression With the operands/operator set with the following format: Sequence of single Element Node ">>" empty Sequence.
        public virtual void Test_nodeexpression45()
        {
            string inputFile = "/TestSources/staff.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpression45.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpression45.txt";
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

        //Evaluation of a Node expression With the operands/operator set with the following format: Sequence of single Element Node ">>" Single Node Element.
        public virtual void Test_nodeexpression47()
        {
            string inputFile = "/TestSources/works.xml";
            string inputFile2 = "/TestSources/staff.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpression47.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpression47.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Uri fileURL2 = bundle.GetEntry(inputFile2);
            Load2DOMDocument(fileURL, fileURL2);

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

        //Evaluation of a Node expression With the operands/operator set with the following format: Sequence of single Element Node ">>" Sequence of single Element Node.
        public virtual void Test_nodeexpression48()
        {
            string inputFile = "/TestSources/staff.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpression48.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpression48.txt";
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

        //Evaluation of a node after expression used as an argument to an fn:not function.
        public virtual void Test_nodeexpressionhc11()
        {
            string inputFile = "/TestSources/staff.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpressionhc11.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpressionhc11.txt";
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

        //Evaluation of a node after expression used as part of a boolean-less-than expression (lt operator).
        public virtual void Test_nodeexpressionhc12()
        {
            string inputFile = "/TestSources/staff.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpressionhc12.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpressionhc12.txt";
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

        //Evaluation of a node after expression used as part of a boolean-less-than expression (ge operator).
        public virtual void Test_nodeexpressionhc13()
        {
            string inputFile = "/TestSources/staff.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpressionhc13.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpressionhc13.txt";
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

        //Evaluation of a node after expression used as part of a boolean-greater-than expression (gt operator).
        public virtual void Test_nodeexpressionhc14()
        {
            string inputFile = "/TestSources/staff.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpressionhc14.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpressionhc14.txt";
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

        //Evaluation of a node after expression used as part of a boolean-greater-than expression (le operator).
        public virtual void Test_nodeexpressionhc15()
        {
            string inputFile = "/TestSources/staff.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodeexpressionhc15.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodeexpressionhc15.txt";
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

        //Evaluation of the "node-after" operator with one of the operands is not a single node or the empty sequence.
        public virtual void Test_nodecomparisonerr_3()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/NodeOp/NodeAfter/nodecomparisonerr-3.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/NodeOp/NodeAfter/nodecomparisonerr-3.txt";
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
    }
}
