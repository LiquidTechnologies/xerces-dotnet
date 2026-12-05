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
// (org/eclipse/wst/xml/xpath2/processor/testsuite/schema/UseCaseSGMLTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Schemas
{
    public class UseCaseSGMLTest : AbstractPsychoPathTest
    {
        //Locate all paragraphs in the report (all "para" elements occurring anywhere within the "report" element).
        public virtual void Test_sgml_queries_results_q1()
        {
            string inputFile = "/TestSources/sgml.xml";
            string xqFile = "/Queries/XQuery/UseCase/UseCaseSGML/sgml-queries-results-q1.xq";
            string resultFile = "/ExpectedTestResults/UseCase/UseCaseSGML/sgml-queries-results-q1.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "$input-context//report//para";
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

        //Locate all paragraph elements in an introduction (all "para" elements directly contained within an "intro" element).
        public virtual void Test_sgml_queries_results_q2()
        {
            string inputFile = "/TestSources/sgml.xml";
            string xqFile = "/Queries/XQuery/UseCase/UseCaseSGML/sgml-queries-results-q2.xq";
            string resultFile = "/ExpectedTestResults/UseCase/UseCaseSGML/sgml-queries-results-q2.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "$input-context//intro/para";
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = "<result>" +BuildXMLResultString(rs) + "</result>";

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Locate the second paragraph in the third section in the second chapter (the second "para" element occurring in the third "section" element occurring in the second "chapter" element occurring in the "report").
        public virtual void Test_sgml_queries_results_q4()
        {
            string inputFile = "/TestSources/sgml.xml";
            string xqFile = "/Queries/XQuery/UseCase/UseCaseSGML/sgml-queries-results-q4.xq";
            string resultFile = "/ExpectedTestResults/UseCase/UseCaseSGML/sgml-queries-results-q4.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "((($input-context//chapter)[2]//section)[3]//para)[2]";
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

        //Locate all classified paragraphs (all "para" elements whose "security" attribute has the value "c").
        public virtual void Test_sgml_queries_results_q5()
        {
            string inputFile = "/TestSources/sgml.xml";
            string xqFile = "/Queries/XQuery/UseCase/UseCaseSGML/sgml-queries-results-q5.xq";
            string resultFile = "/ExpectedTestResults/UseCase/UseCaseSGML/sgml-queries-results-q5.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "$input-context//para[@security = \"c\"]";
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

        //Locate all sections with a title that has "is SGML" in it. The string may occur anywhere in the descendants of the title element, and markup boundaries are ignored.
        public virtual void Test_sgml_queries_results_q8a()
        {
            string inputFile = "/TestSources/sgml.xml";
            string xqFile = "/Queries/XQuery/UseCase/UseCaseSGML/sgml-queries-results-q8a.xq";
            string resultFile = "/ExpectedTestResults/UseCase/UseCaseSGML/sgml-queries-results-q8a.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "$input-context//section[.//title[contains(., \"is SGML\")]]";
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

        //Same as (Q8a), but the string "is SGML" cannot be interrupted by sub-elements, and must appear in a single text node.
        public virtual void Test_sgml_queries_results_q8b()
        {
            string inputFile = "/TestSources/sgml.xml";
            string xqFile = "/Queries/XQuery/UseCase/UseCaseSGML/sgml-queries-results-q8b.xq";
            string resultFile = "/ExpectedTestResults/UseCase/UseCaseSGML/sgml-queries-results-q8b.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "$input-context//section[.//title/text()[contains(., \"is SGML\")]]";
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

        //Locate all the topics referenced by a cross-reference anywhere in the report (all the "topic" elements whose "topicid" attribute value is the same as an "xrefid" attribute value of any "xref" element).
        public virtual void Test_sgml_queries_results_q9()
        {
            string inputFile = "/TestSources/sgml.xml";
            string xqFile = "/Queries/XQuery/UseCase/UseCaseSGML/sgml-queries-results-q9.xq";
            string resultFile = "/ExpectedTestResults/UseCase/UseCaseSGML/sgml-queries-results-q9.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "for $id in $input-context//xref/@xrefid " +
                           "return $input-context//topic[@topicid = $id]";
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
    }
}
