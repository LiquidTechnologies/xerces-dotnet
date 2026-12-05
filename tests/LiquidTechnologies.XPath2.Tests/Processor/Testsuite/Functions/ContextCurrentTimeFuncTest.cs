/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 * 
 * Contributors:
 *     David Carver - STAR - initial api and implementation bug 262765 
 *     Jesper S Moller - bug 286452 - expect arity error in test_fn_current_time_8
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/testsuite/functions/ContextCurrentTimeFuncTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Functions
{
    public class ContextCurrentTimeFuncTest : AbstractPsychoPathTest
    {
        //Evaluation simple call to "fn:current-time" function.
        public virtual void Test_fn_current_time_1()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-1.xq";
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
                     Fail("Return code:" + actual);
                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function as argument to hours-from-time function.
        public virtual void Test_fn_current_time_2()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-2.xq";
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
                     Fail("Return code:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function as argument to minutes-from-time function.
        public virtual void Test_fn_current_time_3()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-3.xq";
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
                     Fail("Return code:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function as argument to fn-seconds-from time function.
        public virtual void Test_fn_current_time_4()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-4.xq";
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
                     Fail("Return code:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function as part of a subtraction operation.
        public virtual void Test_fn_current_time_5()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-5.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-5.txt";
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
               Fail("Return code:" + actual);

            } catch (StaticError ex) {
               actual = ex.Code();
               Fail("Return code:" + actual);

            } catch (DynamicError ex) {
               actual = ex.Code();
               Fail("Return code:" + actual);

            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function as part of an addition operation and a dayTimeDuration.
        public virtual void Test_fn_current_time_6()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-6.xq";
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
                     Fail("Return code:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function as part of a subtraction operation and a dayTimeDuration.
        public virtual void Test_fn_current_time_7()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-7.xq";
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
                     Fail("Return code:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function with incorrect arity.
        public virtual void Test_fn_current_time_8()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-8.xq";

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

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function as part of a subtration operation both operands are equal to current-time function.
        public virtual void Test_fn_current_time_9()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-9.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-9.txt";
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

        //Evaluation of "fn:current-time" function as an argument to the xs:string function.
        public virtual void Test_fn_current_time_10()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-10.xq";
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
                     Fail("Return code:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function as an argument to the timezone-from-time function.
        public virtual void Test_fn_current_time_11()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-11.xq";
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
                     Fail("Return code:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function (string value) as part of an equal comparison (eq operator).
        public virtual void Test_fn_current_time_12()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-12.xq";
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
                     Fail("Return code:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function (string value) as part of an equal comparison (ne operator).
        public virtual void Test_fn_current_time_13()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-13.xq";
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
                     Fail("Return code:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Return code:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function (string value) as part of an equal comparison (le operator).
        public virtual void Test_fn_current_time_14()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-14.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-14.txt";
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

        //Evaluation of "fn:current-time" function (string value) as part of an equal comparison (ge operator).
        public virtual void Test_fn_current_time_15()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-15.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-15.txt";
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

        //Evaluation of fn:current-time" function (string value) as part of a boolean expression ("and" operator and fn:true function).
        public virtual void Test_fn_current_time_16()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-16.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-16.txt";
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

        //Evaluation of "fn:current-time" function (string value) as part of a boolean expression ("and" operator and fn:false function).
        public virtual void Test_fn_current_time_17()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-17.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-17.txt";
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

        //Evaluation of "fn:current-time" function (string value) as part of a boolean expression ("or" operator and fn:true function).
        public virtual void Test_fn_current_time_18()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-18.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-18.txt";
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

        //Evaluation of "fn:current-time" function (string value) as part of a boolean expression ("or" operator and fn:false function).
        public virtual void Test_fn_current_time_19()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-19.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-19.txt";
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

        //Evaluation of "fn:current-time" function (string value) as an argument to the fn:not function.
        public virtual void Test_fn_current_time_20()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-20.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentTimeFunc/fn-current-time-20.txt";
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
