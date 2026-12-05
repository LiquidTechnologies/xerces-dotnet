/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 * 
 * Contributors:
 *     David Carver - STAR - initial api and implementation bug 262765 
 *     Jesper S Moller - bug 286452 - expect arity error in test_fn_current_dateTime_8
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/testsuite/functions/ContextCurrentDatetimeFuncTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Functions
{
    public class ContextCurrentDatetimeFuncTest : AbstractPsychoPathTest
    {
        //Evaluation simple call to "fn:current-dateTime" function.
        public virtual void Test_fn_current_dateTime_1()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-1.xq";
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
                     Fail("Returned:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-dateTime" function as argument to year-from-date function.
        public virtual void Test_fn_current_dateTime_2()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-2.xq";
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
                     Fail("Returned:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-dateTime" function as argument to month-from-date function.
        public virtual void Test_fn_current_dateTime_3()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-3.xq";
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
                     Fail("Returned:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-dateTime" function as argument to day-from-date function.
        public virtual void Test_fn_current_dateTime_4()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-4.xq";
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
                     Fail("Returned:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-time" function as part of a subtraction operation.
        public virtual void Test_fn_current_dateTime_5()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-5.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-5.txt";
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
               Fail("Returned:" + actual);

            } catch (StaticError ex) {
               actual = ex.Code();
               Fail("Returned:" + actual);

            } catch (DynamicError ex) {
               actual = ex.Code();
               Fail("Returned:" + actual);

            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-dateTime" function as part of an addition operation and a dayTimeDuration.
        //   public void test_fn_current_dateTime_6() throws Exception {
        //      String inputFile = "/TestSources/emptydoc.xml";
        //      String xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-6.xq";
        //      String resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-6.txt";
        //      String expectedResult = getExpectedResult(resultFile);
        //      URL fileURL = bundle.getEntry(inputFile);
        //      loadDOMDocument(fileURL);
        //
        //      // Get XML Schema Information for the Document
        //      XSModel schema = getGrammar();
        //
        //      DynamicContext dc = setupDynamicContext(schema);
        //
        //      String xpath = extractXPathExpression(xqFile, inputFile);
        //      String actual = null;
        //      try {
        //	   	  XPath path = compileXPath(dc, xpath);
        //
        //	      Evaluator eval = new DefaultEvaluator(dc, domDoc);
        //	      ResultSequence rs = eval.evaluate(path);
        //
        //          actual = buildResultString(rs);
        //
        //      } catch (XPathParserException ex) {
        //    	 actual = ex.code();
        //      } catch (StaticError ex) {
        //         actual = ex.code();
        //      } catch (DynamicError ex) {
        //         actual = ex.code();
        //      }
        //
        //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        //
        //
        //   }
        
        //Evaluation of "fn:current-dateTime" function as part of a subtraction operation and a dayTimeDuration.
        public virtual void Test_fn_current_datetime_7()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-datetime-7.xq";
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
                     Fail("Returned:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-dateTime" function with incorrect arity.
        public virtual void Test_fn_current_dateTime_8()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-8.xq";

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

        //Evaluation of "fn:current-dateTime" function as part of a subtration operation both operands are equal to current-time function.
        public virtual void Test_fn_current_dateTime_9()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-9.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-9.txt";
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

        //Evaluation of "fn:current-dateTime" function as an argument to the xs:string function.
        public virtual void Test_fn_current_dateTime_10()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-10.xq";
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
                     Fail("Returned:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-dateTime" function as an argument to the timezone-from-time function.
        public virtual void Test_fn_current_dateTime_11()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-11.xq";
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
                     Fail("Returned:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-dateTime" function (string value) as part of an equal comparison (eq operator).
        public virtual void Test_fn_current_dateTime_12()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-12.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-12.txt";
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

        //Evaluation of "fn:current-dateTime" function (string value) as part of an equal comparison (ne operator).
        public virtual void Test_fn_current_dateTime_13()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-13.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-13.txt";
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

        //Evaluation of "fn:current-dateTime" function (string value) as part of an equal comparison (le operator).
        public virtual void Test_fn_current_dateTime_14()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-14.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-14.txt";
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

        //Evaluation of "fn:current-dateTime" function (string value) as part of an equal comparison (ge operator).
        public virtual void Test_fn_current_dateTime_15()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-15.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-15.txt";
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

        //Evaluation of "fn:current-dateTime" function (string value) as part of a boolean expression ("and" operator and fn:true function).
        public virtual void Test_fn_current_dateTime_16()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-16.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-16.txt";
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

        //Evaluation of "fn:current-dateTime" function (string value) as part of a boolean expression ("and" operator and fn:false function).
        public virtual void Test_fn_current_dateTime_17()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-17.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-17.txt";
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

        //Evaluation of "fn:current-dateTime" function (string value) as part of a boolean expression ("or" operator and fn:true function).
        public virtual void Test_fn_current_dateTime_18()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-18.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-18.txt";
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

        //Evaluation of "fn:current-dateTime" function (string value) as part of a boolean expression ("or" operator and fn:false function).
        public virtual void Test_fn_current_dateTime_19()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-19.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-19.txt";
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

        //Evaluation of "fn:current-dateTime" function (string value) as an argument to the fn:not function.
        public virtual void Test_fn_current_dateTime_20()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-20.xq";
            string resultFile = "/ExpectedTestResults/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-20.txt";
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

        //Evaluation of "fn:current-dateTime" function as part of a subtraction operation and a yearMonthDuration type.
        public virtual void Test_fn_current_dateTime_21()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-21.xq";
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
                     Fail("Returned:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-dateTime" function as argument to hours-from-date function.
        public virtual void Test_fn_current_dateTime_22()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-22.xq";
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
                     Fail("Returned:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-dateTime" function as argument to minutes-from-date function.
        public virtual void Test_fn_current_dateTime_23()
        {
                  string inputFile = "/TestSources/emptydoc.xml";
                  string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-23.xq";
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
                     Fail("Returned:" + actual);

                  } catch (StaticError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  } catch (DynamicError ex) {
                     actual = ex.Code();
                     Fail("Returned:" + actual);

                  }

            //      assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of "fn:current-dateTime" function as argument to seconds-from-date function.
        public virtual void Test_fn_current_dateTime_24()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Functions/ContextFunc/ContextCurrentDatetimeFunc/fn-current-dateTime-24.xq";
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
               Fail("Returned:" + actual);

            } catch (StaticError ex) {
               actual = ex.Code();
               Fail("Returned:" + actual);

            } catch (DynamicError ex) {
               actual = ex.Code();
               Fail("Returned:" + actual);

            }

            //assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }
    }
}
