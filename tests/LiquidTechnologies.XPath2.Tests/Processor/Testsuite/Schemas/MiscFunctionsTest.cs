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
// (org/eclipse/wst/xml/xpath2/processor/testsuite/schema/MiscFunctionsTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Schemas
{
    public class MiscFunctionsTest : AbstractPsychoPathTest
    {
        //Evaluation of fn:id with given IDREF matching a single element.
        public virtual void Test_fn_id_5()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-5.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error:" + xqFile + ":", actual.Contains("\"id1\""));
            //assertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        private Schema LoadSchema()
        {
            string schemaFile = "/TestSources/id.xsd";
              SchemaFactory schemaFactory = new XMLSchemaFactory();
              Uri schemaURL = bundle.GetEntry(schemaFile);
              Schema jaxpschema = schemaFactory.NewSchema(schemaURL);
            return jaxpschema;
        }

        //Evaluation of fn:id with given IDREF does not match any element.
        public virtual void Test_fn_id_6()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-6.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/MiscFunctions/fn-id-6.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of fn:id with given IDREF matches same element (Eliminates duplicates).
        public virtual void Test_fn_id_7()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-7.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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


            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id2\""));
        }

        //Evaluation of fn:id with multiple IDREF matching more than one element (Eliminates duplicates).
        public virtual void Test_fn_id_8()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-8.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id1\""));
            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id2\""));
        }

        //Evaluation of fn:id with multiple IDREF, but only one matching element.
        public virtual void Test_fn_id_9()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-9.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id1\""));
        }

        //Evaluation of fn:id with multiple IDREF, and none matching an element.
        public virtual void Test_fn_id_10()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-10.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/MiscFunctions/fn-id-10.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

        //Evaluation of fn:id with multiple IDREF set to empty string.
        public virtual void Test_fn_id_11()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-11.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/MiscFunctions/fn-id-11.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of fn:id function, where first argument is given as part of fn:substring function.
        public virtual void Test_fn_id_12()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-12.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id3\""));
        }

        //Evaluation of fn:id, where the same IDREF makes reference to the same element.
        public virtual void Test_fn_id_13()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-13.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id4\""));
        }

        //Evaluation of fn:id for for which the given the given IDREF contains a prefix.
        public virtual void Test_fn_id_14()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-14.xq";
            string resultFile = "/ExpectedTestResults/SchemaImport/MiscFunctions/fn-id-14.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertEquals("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Evaluation of fn:id for which all members of the IDREF list having the same value.
        public virtual void Test_fn_id_15()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-15.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id1\""));
        }

        //Evaluation of fn:id for which all members of the IDREF list having the same value (but different cases).
        public virtual void Test_fn_id_16()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-16.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id1\""));
        }

        //Evaluation of fn:id for which the give IDREF uses the lower-case function.
        public virtual void Test_fn_id_17()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-17.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id1\""));
        }

        //Evaluation of fn:id for which the give IDREF uses the upper-case function.
        public virtual void Test_fn_id_18()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-18.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();

            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"ID5\""));
        }

        //Evaluation of fn:id for which the give IDREF uses the fn:concat function.
        public virtual void Test_fn_id_19()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-19.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id1\""));
        }

        //Evaluation of fn:id for which the give IDREF uses the xs:string function.
        public virtual void Test_fn_id_20()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-20.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id1\""));
        }

        //Evaluation of fn:id for which the give IDREF uses the fn:string-join function.
        public virtual void Test_fn_id_21()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-21.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id1\""));
        }

        //Evaluation of fn:id together with declare ordering.
        public virtual void Test_fn_id_23()
        {
            string inputFile = "/TestSources/id.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-id-23.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id1\""));
            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("=\"id2\""));
        }

        //Evaluation of the fn:data whose argument is a complex type with element only content.
        public virtual void Test_fn_data_1()
        {
            string inputFile = "/TestSources/examples.xml";
            string xqFile = "/Queries/XQuery/SchemaImport/MiscFunctions/fn-data-1.xq";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpschema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpschema);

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

            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("87"));
            AssertTrue("XPath Result Error " + xqFile + ":", actual.Contains("1.5"));
        }
    }
}
