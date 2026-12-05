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
// (org/eclipse/wst/xml/xpath2/processor/testsuite/functions/SeqIDREFFuncTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Functions
{
    public class SeqIDREFFuncTest : AbstractPsychoPathTest
    {
        //Evaluation of fn:idref with second argument ommited and no context item.
        public virtual void Test_fn_idref_2()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeSeqFunc/SeqIDREFFunc/fn-idref-2.xq";

            string expectedResult = "XPDY0002";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "fn:idref(\"argument1\")";
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, null); // no context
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

        //Evaluation of fn:idref with second argument set to "." and no context item.
        public virtual void Test_fn_idref_22()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeSeqFunc/SeqIDREFFunc/fn-idref-22.xq";

            string expectedResult = "XPDY0002";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "fn:idref(\"argument1\", .)";
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, null); // no context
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
