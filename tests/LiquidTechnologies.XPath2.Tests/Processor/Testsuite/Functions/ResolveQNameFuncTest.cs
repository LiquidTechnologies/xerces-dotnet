/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     David Carver (STAR) - bug 288886 - add unit tests and fix fn:resolve-qname function
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/testsuite/functions/ResolveQNameFuncTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Functions
{
    public class ResolveQNameFuncTest : AbstractPsychoPathTest
    {
        public virtual void Test_fn_resolve_qname_1()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/URIFunc/ResolveURIFunc/fn-resolve-uri-1.xq";
            string expectedResult = "FOCA0002";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "fn:resolve-QName(\"aName::\", /doc)";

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

        public virtual void Test_fn_resolve_qname_2()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/URIFunc/ResolveURIFunc/fn-resolve-uri-1.xq";
            string expectedResult = "FONS0004";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "fn:resolve-QName(\"p1:doc\", /doc)";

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

        public virtual void Test_fn_resolve_qname_3()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/URIFunc/ResolveURIFunc/fn-resolve-uri-1.xq";
            string expectedResult = "";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "fn:resolve-QName((), /doc)";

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

        public virtual void Test_fn_resolve_qname_4()
        {
            string inputFile = "/TestSources/MixNS.xml";
            string xqFile = "/Queries/XQuery/Functions/URIFunc/ResolveURIFunc/fn-resolve-uri-1.xq";
            string expectedResult = "c";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("cm", "http://www.example.com");
            dc.Add_namespace("ed", "http://www.example.edu");

            string xpath = "fn:string(fn:local-name-from-QName(fn:resolve-QName(\"cm:c\", /a/b/cm:c)))";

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

        public virtual void Test_fn_resolve_qname_5()
        {
            string inputFile = "/TestSources/MixNS.xml";
            string xqFile = "/Queries/XQuery/Functions/URIFunc/ResolveURIFunc/fn-resolve-uri-1.xq";
            string expectedResult = "http://www.example.com";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("cm", "http://www.example.com");
            dc.Add_namespace("ed", "http://www.example.edu");

            string xpath = "fn:string(fn:namespace-uri-from-QName(fn:resolve-QName(\"cm:c\", /a/b/cm:c)))";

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

        public virtual void Test_fn_resolve_qname_6()
        {
            string inputFile = "/TestSources/MixNS.xml";
            string xqFile = "/Queries/XQuery/Functions/URIFunc/ResolveURIFunc/fn-resolve-uri-1.xq";
            string expectedResult = "c";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("cm", "http://www.example.com");
            dc.Add_namespace("ed", "http://www.example.edu");

            string xpath = "fn:string(fn:local-name-from-QName(fn:resolve-QName(\"ed:c\", /a/b/ed:c)))";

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

        public virtual void Test_fn_resolve_qname_8()
        {
            string inputFile = "/TestSources/MixNS.xml";
            string xqFile = "/Queries/XQuery/Functions/URIFunc/ResolveURIFunc/fn-resolve-uri-1.xq";
            string expectedResult = "c";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("cm", "http://www.example.com");
            dc.Add_namespace("ed", "http://www.example.edu");

            string xpath = "fn:string(fn:local-name-from-QName(fn:resolve-QName(\"c\", /a/b/cm:c)))";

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

        public virtual void Test_fn_resolve_qname_9()
        {
            string inputFile = "/TestSources/examples.xml";
            string xqFile = "/Queries/XQuery/Functions/URIFunc/ResolveURIFunc/fn-resolve-uri-1.xq";
            string expectedResult = "http://www.w3.org/XQueryTest/someExamples";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace(null, "http://www.w3.org/XQueryTest/someExamples");

            string xpath = "fn:string(fn:namespace-uri-from-QName(fn:resolve-QName(\"E6-Root\", /E6-Root)))";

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

        public virtual void Test_K_ResolveQnameConstructFunc_1()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/URIFunc/ResolveURIFunc/fn-resolve-uri-1.xq";
            string expectedResult = "XPST0017";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "fn:resolve-QName()";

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

        public virtual void Test_K_ResolveQnameConstructFunc_2()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/URIFunc/ResolveURIFunc/fn-resolve-uri-1.xq";
            string expectedResult = "XPST0017";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "fn:resolve-QName(\"wrongparam\")";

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

        public virtual void Test_K_ResolveQnameConstructFunc_3()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/URIFunc/ResolveURIFunc/fn-resolve-uri-1.xq";
            string expectedResult = "XPST0017";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "fn:resolve-QName(\"wrongparam\", \"takes a node\", \"wrong\")";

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

        public virtual void Test_K_ResolveQnameConstructFunc_4()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "Queries/XQuery/ResolveQNameConstructFunc/K-ResolveQNameConstructFunc-4.xq";
            string expectedResult = "true";
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "fn:empty(fn:resolve-QName((), \"a string\"))";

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
    }
}
