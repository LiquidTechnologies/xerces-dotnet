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
// (org/eclipse/wst/xml/xpath2/processor/testsuite/functions/InScopePrefixesFuncTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Functions
{
    public class InScopePrefixesFuncTest : AbstractPsychoPathTest
    {
        // Evaluation of "in-scope-prefixes" function with incorrect argument type.
        public virtual void Test_fn_in_scope_prefixes_2()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeFunc/InScopePrefixesFunc/fn-in-scope-prefixes-2.xq";
            string expectedResult = "XPTY0004";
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

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult,
                    actual);
        }

        public virtual void TestInScopePrefixesRoot()
        {
            // Test for the fix, for xpathDefaultNamespace
            string inputFile = "/TestSources/fsx_NS.xml";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            // set up XPath default namespace in Dynamic Context
            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("fsx", "http://www.example.com/filesystem");

            string xpath = "fn:in-scope-prefixes(./fsx:MyComputer)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            string actual = BuildResultString(rs);

            AssertEquals("XPath Result Error: ", "fs", actual);
        }

        public virtual void TestInScopePrefixesChildNode()
        {
            // Test for the fix, for xpathDefaultNamespace
            string inputFile = "/TestSources/fsx_NS.xml";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            // set up XPath default namespace in Dynamic Context
            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("fsx", "http://www.example.com/filesystem");

            string xpath = "fn:in-scope-prefixes(./fsx:MyComputer/fsx:Drive[1])";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            string actual = BuildResultString(rs);

            AssertEquals("XPath Result Error: ", "fs", actual);
        }
    }
}
