/*******************************************************************************
 *Copyright (c) 2009 Standards for Technology in Automotive Retail and others.
 *All rights reserved. This program and the accompanying materials
 *are made available under the terms of the Eclipse Public License v1.0
 *which accompanies this distribution, and is available at
 *http://www.eclipse.org/legal/epl-v10.html
 *
 *Contributors:
 *    David Carver (STAR) - initial API and implementation
 *    Mukul Gandhi - bug 273760 - wrong namespace for functions and data types
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/test/TestXPath20.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor
{
    public class TestXPath20 : AbstractPsychoPathTest
    {
        protected internal override void SetUp()
        {
            base.SetUp();
            Uri fileURL = bundle.GetEntry("/TestSources/acme_corp.xml");
            LoadDOMDocument(fileURL);
        }

        public virtual void TestLoadXML()
        {
            AssertNotNull(domDoc);
        }

        public virtual void TestSetupNullContenxt()
        {
            DynamicContext dc = new DefaultDynamicContext(null, null);
            dc.Add_namespace("xsd", "http://www.w3.org/2001/XMLSchema");
        }

        public virtual void TestAddLibraries()
        {
            DynamicContext dc = new DefaultDynamicContext(null, domDoc);
            dc.Add_namespace("xsd", "http://www.w3.org/2001/XMLSchema");

            dc.Add_function_library(new FnFunctionLibrary());
            dc.Add_function_library(new XSCtrLibrary());
        }

        public virtual void TestParseInvalidXPathExpression()
        {
            try {
                XPathParser xpp = new JFlexCupParser();
                string xpath = "for  in /order/item return $x/price * $x/quantity";
                xpp.Parse(xpath);
                Fail("XPath parsing suceeded when it should have failed.");
            } catch (XPathParserException) {

            }
        }

        public virtual void TestParseValidXPathExpression()
        {
            XPathParser xpp = new JFlexCupParser();
            string xpath = "some $x in /students/student/name satisfies $x = \"Fred\"";
            xpp.Parse(xpath);
        }

        public virtual void TestProcessSimpleXpath()
        {
            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "/employees/employee[1]/location";

            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            ElementType result = (ElementType) rs.First();
            string resultValue = result.Node_value().TextContent;

            AssertEquals("Unexpected value returned", "Boston", resultValue);
        }

        public virtual void TestProcessSimpleXpathVariable()
        {
            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "$input-context/employees/employee[1]/location";

            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            ElementType result = (ElementType) rs.First();
            string resultValue = result.Node_value().TextContent;

            AssertEquals("Unexpected value returned", "Boston", resultValue);
        }

        public virtual void TestFloatFormat()
        {
            float? value = 1.0f;
            XPathDecimalFormat format = new XPathDecimalFormat("0.#######E0");
            string result = format.XpathFormat(value);
            AssertEquals("1", result);
        }
    }
}
