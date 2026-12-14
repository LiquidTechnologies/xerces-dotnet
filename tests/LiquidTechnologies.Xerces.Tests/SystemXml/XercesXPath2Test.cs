/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: tests of XercesXPath2Expression (LiquidTechnologies.Xerces.SystemXml). The oracle
// is the PsychoPath engine used directly (as in PACKAGE.md), and the XPath 2.0 functions' definitions.

using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.SystemXml;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.SystemXml
{
    [TestFixture]
    public class XercesXPath2Test
    {
        private const string PERSONS =
            "<persons xmlns:p='urn:p'><person id='1' age='12'>Ann</person><person id='3' age='40'>Bob</person>"
            + "<person id='4' age='19'>Cy</person><p:x/></persons>";

        private static Document Persons() => XercesDom.LoadXml(PERSONS);

        [Test]
        public void MatchesTheEngineUsedDirectly()
        {
            Document document = Persons();
            var dc = new DefaultDynamicContext(null, document);
            dc.Add_namespace("fn", "http://www.w3.org/2005/xpath-functions");
            dc.Add_function_library(new FnFunctionLibrary());
            dc.Add_function_library(new XSCtrLibrary());
            var xpath = new JFlexCupParser().Parse("count(/persons/person[number(@id) ge 3])");
            new StaticNameResolver(dc).Check(xpath);
            BigInteger expected = ((XSInteger)new DefaultEvaluator(dc, document).Evaluate(xpath).First()).Int_value();

            long actual = XercesXPath2Expression.Compile("count(/persons/person[number(@id) ge 3])").EvaluateScalar<long>(document);
            Assert.That(actual, Is.EqualTo((long)expected));
        }

        [Test]
        public void AtomicResultsAreDotNetValues()
        {
            Document document = Persons();
            Assert.That(Eval("count(//person)", document), Is.EqualTo(new object[] { 3L }));
            Assert.That(Eval("string(/persons/person[1])", document), Is.EqualTo(new object[] { "Ann" }));
            Assert.That(Eval("exists(//person[@id = '3'])", document), Is.EqualTo(new object[] { true }));
            Assert.That(Eval("1.5 + 1", document), Is.EqualTo(new object[] { 2.5m }));
            Assert.That(Eval("xs:double('2.5E0')", document), Is.EqualTo(new object[] { 2.5d }));
            Assert.That(Eval("xs:float('0.5')", document), Is.EqualTo(new object[] { 0.5f }));
            Assert.That(Eval("(1, 'a', true())", document), Is.EqualTo(new object[] { 1L, "a", true }));
            Assert.That(Eval("()", document), Is.Empty);
            Assert.That(Eval("xs:date('2024-02-29')", document), Is.EqualTo(new object[] { "2024-02-29" }));
            Assert.That(Eval("99999999999999999999 + 1", document), Is.EqualTo(new object[] { BigInteger.Parse("100000000000000000000") }));
        }

        private static IReadOnlyList<object> Eval(string expression, Document document)
        {
            return XercesXPath2Expression.Compile(expression).Evaluate(document);
        }

        [Test]
        public void NodeResultsAreDomNodes()
        {
            IReadOnlyList<object> nodes = Eval("//person[xs:integer(@age) ge 18]", Persons());
            Assert.That(nodes.Cast<Element>().Select(e => e.TextContent), Is.EqualTo(new[] { "Bob", "Cy" }));
        }

        [Test]
        public void Variables()
        {
            XercesXPath2Expression expression = XercesXPath2Expression.Compile(
                "//person[xs:integer(@age) ge $min]/string()", variables: new[] { "min" });
            Document document = Persons();
            Assert.That(expression.Evaluate(document, new Dictionary<string, object> { ["min"] = 18 }), Is.EqualTo(new object[] { "Bob", "Cy" }));
            Assert.That(expression.Evaluate(document, new Dictionary<string, object> { ["min"] = 30L }), Is.EqualTo(new object[] { "Bob" }));
            Assert.Throws<System.ArgumentException>(() => expression.Evaluate(document, new Dictionary<string, object> { ["other"] = 1 }));
        }

        [Test]
        public void VariableTypes()
        {
            XercesXPath2Expression expression = XercesXPath2Expression.Compile("$v", variables: new[] { "v" });
            Document document = Persons();
            foreach (object value in new object[] { "s", true, 5L, 1.25m, 2.5d, 0.5f })
            {
                Assert.That(expression.Evaluate(document, new Dictionary<string, object> { ["v"] = value }), Is.EqualTo(new[] { value }), value.GetType().Name);
            }
            Assert.That(expression.Evaluate(document, new Dictionary<string, object> { ["v"] = 7 }), Is.EqualTo(new object[] { 7L }));
            Element root = document.DocumentElement;
            Assert.That(expression.Evaluate(document, new Dictionary<string, object> { ["v"] = root }).Single(), Is.SameAs(root));
        }

        [Test]
        public void Namespaces()
        {
            XercesXPath2Expression expression = XercesXPath2Expression.Compile(
                "count(//q:x)", new Dictionary<string, string> { ["q"] = "urn:p" });
            Assert.That(expression.EvaluateScalar<int>(Persons()), Is.EqualTo(1));
        }

        [Test]
        public void ContextNode()
        {
            Document document = Persons();
            var second = (Element)document.DocumentElement.ChildNodes.Item(1);
            Assert.That(XercesXPath2Expression.Compile("string(@id)").EvaluateScalar<string>(second), Is.EqualTo("3"));
        }

        [Test]
        public void OverXmlDocument()
        {
            var document = new XmlDocument();
            document.LoadXml(PERSONS);
            Assert.That(XercesXPath2Expression.Compile("sum(//person/xs:integer(@age))").EvaluateScalar<long>(document), Is.EqualTo(71L));
        }

        [Test]
        public void ScalarConversions()
        {
            Document document = Persons();
            Assert.That(XercesXPath2Expression.Compile("count(//person)").EvaluateScalar<int>(document), Is.EqualTo(3));
            Assert.That(XercesXPath2Expression.Compile("count(//person)").EvaluateScalar<double>(document), Is.EqualTo(3d));
            Assert.That(XercesXPath2Expression.Compile("()").EvaluateScalar<string>(document), Is.Null);
            Assert.That(XercesXPath2Expression.Compile("()").EvaluateScalar<int?>(document), Is.Null);
            Assert.Throws<XercesXPath2Exception>(() => XercesXPath2Expression.Compile("(1, 2)").EvaluateScalar<long>(document));
        }

        [Test]
        public void Errors()
        {
            Assert.Throws<XercesXPath2Exception>(() => XercesXPath2Expression.Compile("count(//person"));
            XercesXPath2Exception unknownVariable = Assert.Throws<XercesXPath2Exception>(() => XercesXPath2Expression.Compile("$nope"));
            Assert.That(unknownVariable.ErrorCode, Is.EqualTo("XPST0008"));
            Assert.Throws<XercesXPath2Exception>(() => XercesXPath2Expression.Compile("nope:f()"));
            XercesXPath2Exception dynamic = Assert.Throws<XercesXPath2Exception>(
                () => XercesXPath2Expression.Compile("xs:integer('x')").Evaluate(Persons()));
            Assert.That(dynamic.ErrorCode, Is.EqualTo("FORG0001"));
            Assert.That(dynamic.Expression, Is.EqualTo("xs:integer('x')"));
        }

        [Test]
        public void ReusableAcrossDocuments()
        {
            XercesXPath2Expression expression = XercesXPath2Expression.Compile("count(//*)");
            Assert.That(expression.EvaluateScalar<long>(XercesDom.LoadXml("<a><b/></a>")), Is.EqualTo(2L));
            Assert.That(expression.EvaluateScalar<long>(XercesDom.LoadXml("<a/>")), Is.EqualTo(1L));
            Assert.That(expression.EvaluateScalar<long>(XercesDom.LoadXml("<a><b/></a>")), Is.EqualTo(2L));
        }
    }
}
