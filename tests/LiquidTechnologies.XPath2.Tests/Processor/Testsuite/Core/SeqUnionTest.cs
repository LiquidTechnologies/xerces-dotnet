/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 * 
 * Contributors:
 *     David Carver - STAR - initial api and implementation bug 262765 
 *     Jesper Steen Moller - Tweaked expected results to allow for XQuery/XPath differences.
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/testsuite/core/SeqUnionTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Core
{
    public class SeqUnionTest : AbstractPsychoPathTest
    {
        //Arg: node.
        public virtual void Test_fn_union_node_args_001()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-001.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-001.txt";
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

        //Arg: incorrect nodes.
        public virtual void Test_fn_union_node_args_002()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-002.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-002.txt";
            string expectedResult = "<result>" + GetExpectedResult(resultFile) + "</result>";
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

                actual = "<result>" + BuildXMLResultString(rs) + "</result>";

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Arg: node.
        public virtual void Test_fn_union_node_args_003()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-003.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-003.txt";
            string expectedResult = "<result>" + GetExpectedResult(resultFile) + "</result>";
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

                actual = "<result>" + BuildXMLResultString(rs) + "</result>";

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Arg: text node and node.
        public virtual void Test_fn_union_node_args_004()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-004.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-004.txt";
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

        //Arg: processing-instruction node and node.
        public virtual void Test_fn_union_node_args_005()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-005.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-005.txt";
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

        //Arg: processing-instruction node and node.
        public virtual void Test_fn_union_node_args_006()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-006.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-006.txt";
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

        //Arg: comment node and node.
        public virtual void Test_fn_union_node_args_007()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-007.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-007.txt";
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

        //Arg: text node and node.
        public virtual void Test_fn_union_node_args_008()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-008.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-008.txt";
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

        //Arg: processing-instruction node and node.
        public virtual void Test_fn_union_node_args_009()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-009.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-009.txt";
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

        //Arg: processing-instruction node and node.
        public virtual void Test_fn_union_node_args_010()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-010.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-010.txt";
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

        //Arg: comment node and node.
        public virtual void Test_fn_union_node_args_011()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-011.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-011.txt";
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

        //Arg: node and non existing node.
        public virtual void Test_fn_union_node_args_012()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-012.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-012.txt";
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

        //Arg: node and empty sequence.
        public virtual void Test_fn_union_node_args_013()
        {
            string inputFile = "/TestSources/bib2.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-013.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-013.txt";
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

        //Arg: empty sequence and empty sequence.
        public virtual void Test_fn_union_node_args_014()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-014.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-014.txt";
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

        //Arg: node and node.
        public virtual void Test_fn_union_node_args_015()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-015.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-015.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("atomic", "http://www.w3.org/XQueryTest");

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

            expectedResult = RemoveIrrelevantNamespaces(expectedResult);

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Arg: node and node.
        public virtual void Test_fn_union_node_args_016()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-016.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-016.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("atomic", "http://www.w3.org/XQueryTest");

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

            expectedResult = RemoveIrrelevantNamespaces(expectedResult);

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Arg: node and node.
        public virtual void Test_fn_union_node_args_017()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-017.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-017.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("atomic", "http://www.w3.org/XQueryTest");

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

            expectedResult = RemoveIrrelevantNamespaces(expectedResult);

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Arg: text node and text node.
        public virtual void Test_fn_union_node_args_018()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-018.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-018.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("atomic", "http://www.w3.org/XQueryTest");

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

        //Arg: text node and text node.
        public virtual void Test_fn_union_node_args_019()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-019.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-019.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("atomic", "http://www.w3.org/XQueryTest");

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

        //Arg: text node and text node.
        public virtual void Test_fn_union_node_args_020()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-020.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-020.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("atomic", "http://www.w3.org/XQueryTest");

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

        //Arg: text node and text node.
        public virtual void Test_fn_union_node_args_021()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-021.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-021.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("atomic", "http://www.w3.org/XQueryTest");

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

        //Arg: text node and text node.
        public virtual void Test_fn_union_node_args_022()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-022.xq";
            string resultFile = "/ExpectedTestResults/Expressions/Operators/SeqOp/SeqUnion/fn-union-node-args-022.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("atomic", "http://www.w3.org/XQueryTest");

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
