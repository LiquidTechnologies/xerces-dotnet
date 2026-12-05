/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 * 
 * Contributors:
 *     David Carver - STAR - initial api and implementation bug 262765 
 *     Jesper Moller - bug 281159 - fix expectations and parameters
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/testsuite/functions/NodeRootFuncTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Functions
{
    public class NodeRootFuncTest : AbstractPsychoPathTest
    {
        //Evaluates the "fn:root" function with no arguments set and no context item defined.
        public virtual void Test_fn_root_1()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeFunc/NodeRootFunc/fn-root-1.xq";
            string expectedResult = "XPDY0002";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "fn:root()";
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, null); // no context
                eval.Evaluate(path);

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluates the "fn:root" function with argument set to the empty sequence.
        public virtual void Test_fn_root_3()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeFunc/NodeRootFunc/fn-root-3.xq";
            string resultFile = "/ExpectedTestResults/Functions/NodeFunc/NodeRootFunc/fn-root-3.txt";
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

        //Evaluates the "fn:root" function with argument set to an element node, which is query from an xml file.
        public virtual void Test_fn_root_14()
        {
            string inputFile = "/TestSources/lang.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeFunc/NodeRootFunc/fn-root-14.xq";
            string resultFile = "/ExpectedTestResults/Functions/NodeFunc/NodeRootFunc/fn-root-14.txt";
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

        //Evaluates the "fn:root" function with argument set to an attribute node, which is query from an xml file.
        public virtual void Test_fn_root_15()
        {
            string inputFile = "/TestSources/lang.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeFunc/NodeRootFunc/fn-root-15.xq";
            string resultFile = "/ExpectedTestResults/Functions/NodeFunc/NodeRootFunc/fn-root-15.txt";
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

                actual = RemoveIrrelevantNamespaces(BuildXMLResultString(rs));

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluates the "fn:root" function with argument set to "." and no context item defined.
        public virtual void Test_fn_root_24()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeFunc/NodeRootFunc/fn-root-24.xq";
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
                eval.Evaluate(path);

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
