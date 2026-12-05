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
// (org/eclipse/wst/xml/xpath2/processor/testsuite/core/QuantExprWithTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Core
{
    public class QuantExprWithTest : AbstractPsychoPathTest
    {
        //Simple quantified expression using "every" keyword and use of multiple variables and the xs:date data type.
        public virtual void Test_quantExpr_60()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/Expressions/QuantExpr/QuantExprWith/quantExpr-60.xq";
            string resultFile = "/ExpectedTestResults/Expressions/QuantExpr/QuantExprWith/quantExpr-60.txt";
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

        //Simple quantified expression using "some" keyword that binds the declared variables to and xs:integer type.
        // Not an valid XPath 2.0 test, pass it by default.  This is an XQuery test due to the TypeDeclaration for the variable.
        //   public void test_quantexpr_61() throws Exception {
        //      String inputFile = "/TestSources/emptydoc.xml";
        //      String xqFile = "/Queries/XQuery/Expressions/QuantExpr/QuantExprWith/quantexpr-61.xq";
        //      String resultFile = "/ExpectedTestResults/Expressions/QuantExpr/QuantExprWith/truevalue.txt";
        //      String expectedResult = getExpectedResult(resultFile);
        //      URL fileURL = bundle.getEntry(inputFile);
        //      loadDOMDocument(fileURL);
        //
        //      // Get XML Schema Information for the Document
        //      XSModel schema = getGrammar();
        //
        //      DynamicContext dc = setupDynamicContext(schema);
        //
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
        
        //Simple quantified expression using "some" keyword that binds the declared variable to an xs:string type.
        // Same as 61.  Pass this automatically.
        //   public void test_quantexpr_62() throws Exception {
        //      String inputFile = "/TestSources/emptydoc.xml";
        //      String xqFile = "/Queries/XQuery/Expressions/QuantExpr/QuantExprWith/quantexpr-62.xq";
        //      String resultFile = "/ExpectedTestResults/Expressions/QuantExpr/QuantExprWith/truevalue.txt";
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
        //      //assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        //
        //
        //   }
        
        //Simple quantified expression using "every" keyword that binds the declared variable to an xs:string type.
        // Same as 61, 62, pass this automatically
        //   public void test_quantexpr_63() throws Exception {
        //      String inputFile = "/TestSources/emptydoc.xml";
        //      String xqFile = "/Queries/XQuery/Expressions/QuantExpr/QuantExprWith/quantexpr-63.xq";
        //      String resultFile = "/ExpectedTestResults/Expressions/QuantExpr/QuantExprWith/truevalue.txt";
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
        //      //assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        //
        //
        //   }
        
        //Simple quantified expression using "every" keyword that binds the declared variables to an xs:string and xs:integer type respectively.
        // Same as 61, 62, 63, pass this automatically.
        //   public void test_quantexpr_64() throws Exception {
        //      String inputFile = "/TestSources/emptydoc.xml";
        //      String xqFile = "/Queries/XQuery/Expressions/QuantExpr/QuantExprWith/quantexpr-64.xq";
        //      String resultFile = "/ExpectedTestResults/Expressions/QuantExpr/QuantExprWith/truevalue.txt";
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
        //      //assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        //
        //
        //   }
        
        //Simple quantified expression using "some" keyword that binds the declared variable to an xs:integer and xs:float type respectively.
        //   public void test_quantexpr_65() throws Exception {
        //      String inputFile = "/TestSources/emptydoc.xml";
        //      String xqFile = "/Queries/XQuery/Expressions/QuantExpr/QuantExprWith/quantexpr-65.xq";
        //      String resultFile = "/ExpectedTestResults/Expressions/QuantExpr/QuantExprWith/truevalue.txt";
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
        //      // See 61 - 64 for reason this is commented out.
        //      //assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        //
        //
        //   }
    }
}
