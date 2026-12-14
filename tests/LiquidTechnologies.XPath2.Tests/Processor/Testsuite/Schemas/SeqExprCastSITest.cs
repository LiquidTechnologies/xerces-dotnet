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
// (org/eclipse/wst/xml/xpath2/processor/testsuite/schema/SeqExprCastSITest.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections.Generic;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Schemas
{
    public class SeqExprCastSITest : AbstractPsychoPathTest
    {
        //Evaluates casting a QName to another QName.
        public virtual void Test_qname_cast_1()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/qname-cast-1.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/value1.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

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

        //Evaluates casting QName derived type to a QName.
        public virtual void Test_qname_cast_2()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/qname-cast-2.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/value1.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = "myType:QNameBased(\"value1\")";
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

        //Evaluates casting QName derived type to another QName derived type.
        public virtual void Test_qname_cast_3()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/qname-cast-3.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/value1.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = "myType:QNameBased(\"value1\") cast as myType:QNameBased";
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

        //Evaluates casting QName type to a QName derived type.
        public virtual void Test_qname_cast_4()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/qname-cast-4.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/value1.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

            string xpath = "xs:QName(\"value1\") cast as myType:QNameBased";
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

        //Evaluates casting a type derived from an xs:NOTATION to an xs:NOTATION type.
        public virtual void Test_notation_cast_2()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/notation-cast-2.xq";
            List<string> expectedResult = JavaArrays.AsList("XPST0080", "XPST0017");
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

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

            AssertTrue("Expected one of " + expectedResult + " but actual was: " + actual, expectedResult.Contains(actual));
        }

        //Evaluates casting a type derived from an xs:NOTATION to a type derived from xs:NOTATION.
        public virtual void Test_notation_cast_3()
        {
            string inputFile = "/TestSources/emptydoc.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/notation-cast-3.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/mytype-value1.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            AddUserDefinedSimpleTypes(schema, dc);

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

        //Evaluate an expression and cast it as an xs:integer. This test queries an XML file to obtain data.
        public virtual void Test_casthcds1()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds1.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds1.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluate an expression and cast it as an xs:float. This test queries an XML file to obtain data.
        public virtual void Test_casthcds2()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds2.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/truevalue.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluate an expression and cast it as an xs:boolean. This test queries an XML file to obtain data.
        public virtual void Test_casthcds3()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds3.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds3.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluate an expression and cast it as an xs:double. This test queries an XML file to obtain data.
        public virtual void Test_casthcds4()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds4.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds4.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluate an expression and cast it as an xs:decimal. This test queries an XML file to obtain data.
        public virtual void Test_casthcds5()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds5.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds5.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluate an expression and cast it as an xs:string. This test queries an XML file to obtain data.
        public virtual void Test_casthcds6()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds6.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds6.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of a xs:string value casted as an xs:string. This test queries an XML file to obtain data.
        public virtual void Test_casthcds7()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds7.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds7.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of a xs:float value casted as an xs:float. This test queries an XML file to obtain data.
        public virtual void Test_casthcds8()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds8.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/truevalue.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of a xs:float value casted as an xs:string. This test queries an XML file to obtain data.
        public virtual void Test_casthcds9()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds9.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds9alt.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of a xs:float value casted as an xs:double. This test queries an XML file to obtain data.
        public virtual void Test_casthcds10()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds10.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds10.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of a xs:float value casted as an xs:boolean. This test queries an XML file to obtain data.
        public virtual void Test_casthcds11()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds11.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds11.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:double value casted as an xs:double. This test queries an XML file to obtain data.
        public virtual void Test_casthcds12()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds12.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds12.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:double value casted as an xs:string. This test queries an XML file to obtain data.
        public virtual void Test_casthcds13()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds13.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds13.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:double value casted as an xs:float. This test queries an XML file to obtain data.
        public virtual void Test_casthcds14()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds14.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/truevalue.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:double value casted as an xs:boolean. This test queries an XML file to obtain data.
        public virtual void Test_casthcds15()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds15.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds15.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:decimal value casted as an xs:string. This test queries an XML file to obtain data.
        public virtual void Test_casthcds16()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds16.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds16.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:decimal value casted as an xs:float. This test queries an XML file to obtain data.
        public virtual void Test_casthcds17()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds17.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds17.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:decimal value casted as an xs:double. This test queries an XML file to obtain data.
        public virtual void Test_casthcds18()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds18.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds18.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:decimal value casted as an xs:decimal. This test queries an XML file to obtain data.
        public virtual void Test_casthcds19()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds19.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds19.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:decimal value casted as an xs:integer. This test queries an XML file to obtain data.
        public virtual void Test_casthcds20()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds20.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds20.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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
               ex.PrintStackTrace();
               actual = ex.Code();
            }

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of an xs:decimal value casted as an xs:boolean. This test queries an XML file to obtain data.
        public virtual void Test_casthcds21()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds21.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds21.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:integer value casted as an xs:string. This test queries an XML file to obtain data.
        public virtual void Test_casthcds22()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds22.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds22.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:integer value casted as an xs:float. This test queries an XML file to obtain data.
        public virtual void Test_casthcds23()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds23.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/truevalue.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:integer value casted as an xs:double. This test queries an XML file to obtain data.
        public virtual void Test_casthcds24()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds24.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds24.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:integer value casted as an xs:decimal. This test queries an XML file to obtain data.
        public virtual void Test_casthcds25()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds25.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds25.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:integer value casted as an xs:integer. This test queries an XML file to obtain data.
        public virtual void Test_casthcds26()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds26.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds26.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:integer value casted as an xs:boolean. This test queries an XML file to obtain data.
        public virtual void Test_casthcds27()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds27.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds27.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:dateTime value casted as an xs:string. This test queries an XML file to obtain data.
        public virtual void Test_casthcds28()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds28.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds28.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:dateTime value casted as an xs:dateTime. This test queries an XML file to obtain data.
        public virtual void Test_casthcds29()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds29.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds29.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:dateTime value casted as an xs:time. This test queries an XML file to obtain data.
        public virtual void Test_casthcds30()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds30.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds30.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:dateTime value casted as an xs:date. This test queries an XML file to obtain data.
        public virtual void Test_casthcds31()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds31.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds31.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:date value casted as an xs:string. This test queries an XML file to obtain data.
        public virtual void Test_casthcds32()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds32.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds32.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:date value casted as an xs:dateTime. This test queries an XML file to obtain data.
        public virtual void Test_casthcds33()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds33.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds33.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:date value casted as an xs:date. This test queries an XML file to obtain data.
        public virtual void Test_casthcds34()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds34.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds34.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:time value casted as an xs:string. This test queries an XML file to obtain data.
        public virtual void Test_casthcds35()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds35.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds35.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:time value casted as an xs:time. This test queries an XML file to obtain data.
        public virtual void Test_casthcds36()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds36.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds36.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:boolean value casted as an xs:string. This test queries an XML file to obtain data.
        public virtual void Test_casthcds37()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds37.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds37.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:boolean value casted as an xs:float. This test queries an XML file to obtain data.
        public virtual void Test_casthcds38()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds38.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds38.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:boolean value casted as an xs:double. This test queries an XML file to obtain data.
        public virtual void Test_casthcds39()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds39.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds39.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:boolean value casted as an xs:decimal. This test queries an XML file to obtain data.
        public virtual void Test_casthcds40()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds40.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds40.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:boolean value casted as an xs:integer. This test queries an XML file to obtain data.
        public virtual void Test_casthcds41()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds41.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds41.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        //Evaluation of an xs:boolean value casted as an xs:boolean. This test queries an XML file to obtain data.
        public virtual void Test_casthcds42()
        {
            string inputFile = "/TestSources/atomic.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/SeqExprCastSI/casthcds42.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/SeqExprCastSI/casthcds42.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadAtomicSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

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

        private Schema LoadSchema()
        {
            string schemaFile = "/TestSources/userdefined.xsd";
              SchemaFactory schemaFactory = new XMLSchemaFactory();
              Uri schemaURL = bundle.GetEntry(schemaFile);
              Schema jaxpschema = schemaFactory.NewSchema(schemaURL);
            return jaxpschema;
        }

        private Schema LoadAtomicSchema()
        {
            string schemaFile = "/TestSources/atomic.xsd";
              SchemaFactory schemaFactory = new XMLSchemaFactory();
              Uri schemaURL = bundle.GetEntry(schemaFile);
              Schema jaxpschema = schemaFactory.NewSchema(schemaURL);
            return jaxpschema;
        }
    }
}
