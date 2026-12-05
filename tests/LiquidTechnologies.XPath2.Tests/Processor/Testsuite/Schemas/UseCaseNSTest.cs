// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/testsuite/schema/UseCaseNSTest.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Tests.Processor;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Schemas
{
    public class UseCaseNSTest : AbstractPsychoPathTest
    {
        //Select the title of each record that is for sale.
        public virtual void Test_ns_queries_results_q2()
        {
            string inputFile = "/TestSources/auction.xml";
            string xqFile = "/Queries/XQuery/UseCase/UseCaseNS/ns-queries-results-q2.xq";
            string resultFile = "/ExpectedTestResults/UseCase/UseCaseNS/ns-queries-results-q2.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("music","http://www.example.org/music/records");


            string xpath = "$input-context//music:title";
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = "<Q2>" + BuildXMLResultString(rs) + "</Q2>";

            } catch (XPathParserException ex) {
               actual = ex.Code();
            } catch (StaticError ex) {
               actual = ex.Code();
            } catch (DynamicError ex) {
               actual = ex.Code();
            }

            AssertXMLEqual("XPath Result Error " + xqFile + ":", expectedResult, actual);
        }

        //Select all elements that have an attribute whose name is in the XML Schema namespace.
        public virtual void Test_ns_queries_results_q3()
        {
            string inputFile = "/TestSources/auction.xml";
            string xqFile = "/Queries/XQuery/UseCase/UseCaseNS/ns-queries-results-q3.xq";
            string resultFile = "/ExpectedTestResults/UseCase/UseCaseNS/ns-queries-results-q3.txt";
            string expectedResult = GetExpectedResult(resultFile);
            Uri fileURL = bundle.GetEntry(inputFile);
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("dt", "http://www.w3.org/2001/XMLSchema");

            string xpath = "$input-context//*[@dt:*]";
            string actual = null;
            try {
                XPath path = CompileXPath(dc, xpath);

                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);

                actual = "<Q3>" + BuildXMLResultString(rs) + "</Q3>";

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
