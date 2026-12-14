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
// (org/eclipse/wst/xml/xpath2/processor/test/KindTestSITest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor
{
    public class KindTestSITest : AbstractPsychoPathTest
    {
        public virtual void TestElementTest1()
        {
            string inputFile = "/TestSources/SpecialTypes.xml";
            string expectedResult = "true";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace(null, "http://typedecl");
            // addUserDefinedSimpleTypes(schema, dc);

            string xpath = "/root/InterleaveType instance of element()";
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

            AssertEquals("XPath Result Error:", expectedResult, actual);
        }

        public virtual void TestElementTest2()
        {
            string inputFile = "/TestSources/SpecialTypes.xml";
            string expectedResult = "true";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace(null, "http://typedecl");
            // addUserDefinedSimpleTypes(schema, dc);

            string xpath = "/root/InterleaveType instance of element(InterleaveType)";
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

            AssertEquals("XPath Result Error:", expectedResult, actual);
        }

        public virtual void TestElementTest3()
        {
            string inputFile = "/TestSources/SpecialTypes.xml";
            string expectedResult = "false";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace(null, "http://typedecl");
            // addUserDefinedSimpleTypes(schema, dc);

            string xpath = "/root/InterleaveType instance of element(integer)";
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

            AssertEquals("XPath Result Error:", expectedResult, actual);
        }

        public virtual void TestXPathInstanceOf4()
        {
            // Bug 298267
            // This test should fail
            string inputFile = "/TestSources/SpecialTypes.xml";
            string expectedResult = "true";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace(null, "http://typedecl");
            // addUserDefinedSimpleTypes(schema, dc);

            string xpath = "/root/InterleaveType instance of element(InterleaveType, InterleaveType)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals(expectedResult, actual);
        }

        public virtual void TestXPathInstanceOf5()
        {
            // Bug 298267
            // This test should fail
            string inputFile = "/TestSources/SpecialTypes.xml";
            string expectedResult = "false";
            Uri fileURL = bundle.GetEntry(inputFile);
            Schema jaxpSchema = LoadSchema();
            LoadDOMDocument(fileURL, jaxpSchema);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace(null, "http://typedecl");
            // addUserDefinedSimpleTypes(schema, dc);

            string xpath = "/root/InterleaveType instance of element(InterleaveType, InterleaveType2)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals(expectedResult, actual);
        }

        private Schema LoadSchema()
        {
            string schemaFile = "/TestSources/SpecialTypes.xsd";
            SchemaFactory schemaFactory = new XMLSchemaFactory();
            Uri schemaURL = bundle.GetEntry(schemaFile);
            Schema jaxpschema = schemaFactory.NewSchema(schemaURL);
            return jaxpschema;
        }
    }
}
