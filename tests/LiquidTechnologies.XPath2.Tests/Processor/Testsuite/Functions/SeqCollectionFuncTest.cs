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
// (org/eclipse/wst/xml/xpath2/processor/testsuite/functions/SeqCollectionFuncTest.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections.Generic;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Functions
{
    public class SeqCollectionFuncTest : AbstractPsychoPathTest
    {
        private static readonly string COLLECTION2 = "http://www.w3.org/2005/xpath-functions/collection2";

        private static readonly string COLLECTION1 = "http://www.w3.org/2005/xpath-functions/collection1";

        // Evaluation of fn:collection function with wrong arity.
        public virtual void Test_fn_collection_1()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-1.xq";
            string expectedResult = "XPST0017";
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

        // Evaluation of fn:collection, for a non existent resource.
        public virtual void Test_fn_collection_2()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-2.xq";
            string expectedResult = "FODC0004";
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

        // Evaluation of fn:collection with argument set to an invalid URI.
        public virtual void Test_fn_collection_3()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-3.xq";
            string expectedResult = "FODC0002";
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

        // Count the number of nodes in the collection.
        public virtual void Test_fn_collection_4()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-4.xq";
            string resultFile = "/ExpectedTestResults/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-4.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            LoadCollection1Default(dc);

            string xpath = "fn:count(fn:collection(\"" + COLLECTION1 + "\"))";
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

        // Count the number of nodes in the collection.
        public virtual void Test_fn_collection_4d()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-4d.xq";
            string resultFile = "/ExpectedTestResults/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-4.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            LoadCollection1Default(dc);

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

        // Count the number of nodes in the collection.
        public virtual void Test_fn_collection_5()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-5.xq";
            string resultFile = "/ExpectedTestResults/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-5.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            LoadCollection2Default(dc);

            string xpath = "fn:count(fn:collection(\"" + COLLECTION2 + "\"))";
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

        // Count the number of nodes in the collection.
        public virtual void Test_fn_collection_5d()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-5d.xq";
            string resultFile = "/ExpectedTestResults/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-5.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            LoadCollection2Default(dc);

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

        // Return elements that immediately contain TCP/IP.
        public virtual void Test_fn_collection_7()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-7.xq";
            string resultFile = "/ExpectedTestResults/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-7.txt";
            string expectedResult = "<result>" + GetExpectedResult(resultFile) + "</result>";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            LoadCollection2Default(dc);

            string xpath = "fn:collection(\"" + COLLECTION2 + "\")//*[text()[contains(.,\"TCP/IP\")]]";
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

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult,
                    actual);
        }

        // Return the first title element in each document.
        public virtual void Test_fn_collection_8()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-8.xq";
            string resultFile = "/ExpectedTestResults/Functions/NodeSeqFunc/SeqCollectionFunc/fn-collection-8.txt";
            string expectedResult = "<result>" + GetExpectedResult(resultFile) + "</result>";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            LoadCollection1Default(dc);

            string xpath = "for $d in fn:collection(\"" + COLLECTION1 + "\") return ($d//title)[1]";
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

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult,
                    actual);
        }

        private void LoadCollection1Default(DynamicContext dc)
        {
            DOMLoader domload = new XercesLoader();
            Uri fileURL = bundle.GetEntry("/TestSources/bib.xml");
            Document dom1 = domload.Load(fileURL.OpenStream());
            fileURL = bundle.GetEntry("/TestSources/reviews.xml");
            Document dom2 = domload.Load(fileURL.OpenStream());
            List<Document> arraylist = new List<Document>();
            arraylist.Add(dom1);
            arraylist.Add(dom2);
            Dictionary<string, List<Document>> map = new Dictionary<string, List<Document>>();
            map.Put(FnCollection.DEFAULT_COLLECTION_URI, arraylist);
            map.Put(COLLECTION1, arraylist);
            dc.Set_collections(map);
        }

        private void LoadCollection2Default(DynamicContext dc)
        {
            DOMLoader domload = new XercesLoader();
            Uri fileURL = bundle.GetEntry("/TestSources/bib.xml");
            Document dom1 = domload.Load(fileURL.OpenStream());
            fileURL = bundle.GetEntry("/TestSources/reviews.xml");
            Document dom2 = domload.Load(fileURL.OpenStream());
            fileURL = bundle.GetEntry("/TestSources/books.xml");
            Document dom3 = domload.Load(fileURL.OpenStream());
            List<Document> arraylist = new List<Document>();
            arraylist.Add(dom1);
            arraylist.Add(dom2);
            arraylist.Add(dom3);
            Dictionary<string, List<Document>> map = new Dictionary<string, List<Document>>();
            map.Put(FnCollection.DEFAULT_COLLECTION_URI, arraylist);
            map.Put(COLLECTION2, arraylist);
            dc.Set_collections(map);
        }
    }
}
