/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: tests of XercesSchemaSet (LiquidTechnologies.Xerces.SystemXml). The oracle for the
// errors is the JAXP route the set wraps: Xerces' own Validator with an ErrorHandler that collects.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.SystemXml;
using LiquidTechnologies.Xerces.Xs;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.SystemXml
{
    [TestFixture]
    public class XercesSchemaSetTest
    {
        internal const string ORDER_XSD =
            "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' targetNamespace='urn:order' xmlns='urn:order' elementFormDefault='qualified'>\n"
            + " <xs:element name='order'><xs:complexType><xs:sequence>\n"
            + "  <xs:element name='item' type='Item' maxOccurs='unbounded'/>\n"
            + " </xs:sequence></xs:complexType></xs:element>\n"
            + " <xs:complexType name='Item'>\n"
            + "  <xs:attribute name='sku' type='xs:string' use='required'/>\n"
            + "  <xs:attribute name='qty' type='xs:positiveInteger' use='required'/>\n"
            + " </xs:complexType>\n"
            + "</xs:schema>";

        internal const string GOOD = "<order xmlns='urn:order'>\n <item sku='A1' qty='2'/>\n</order>";

        internal const string BAD = "<order xmlns='urn:order'>\n <item sku='A1' qty='0'/>\n <item qty='x'/>\n</order>";

        private const string RANGE_XSD11 =
            "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>"
            + "<xs:element name='range'><xs:complexType>"
            + "<xs:attribute name='min' type='xs:int'/><xs:attribute name='max' type='xs:int'/>"
            + "<xs:assert test='@min le @max'/>"
            + "</xs:complexType></xs:element></xs:schema>";

        private string fDir;

        [SetUp]
        public void SetUp()
        {
            fDir = Path.Combine(Path.GetTempPath(), "XercesSchemaSetTest-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(fDir);
        }

        [TearDown]
        public void TearDown()
        {
            Directory.Delete(fDir, true);
        }

        private static XercesSchemaSet Order()
        {
            var set = new XercesSchemaSet();
            set.Add(new StringReader(ORDER_XSD));
            return set;
        }

        private static Stream Utf8(string s) => new MemoryStream(Encoding.UTF8.GetBytes(s));

        /// <summary>The messages Xerces' JAXP Validator reports for a document.</summary>
        private static List<string> JaxpMessages(string xsd, string xml)
        {
            LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema schema = new XMLSchemaFactory().NewSchema(new StreamSource(new StringReader(xsd)));
            Validator validator = schema.NewValidator();
            var messages = new List<string>();
            validator.ErrorHandler = new Collect(messages);
            validator.Validate(new StreamSource(new StringReader(xml)));
            return messages;
        }

        private sealed class Collect : ErrorHandler
        {
            private readonly List<string> fMessages;
            internal Collect(List<string> messages) => fMessages = messages;
            public void Warning(SAXParseException e) => fMessages.Add(e.Message);
            public void Error(SAXParseException e) => fMessages.Add(e.Message);
            public void FatalError(SAXParseException e) => throw e;
        }

        [Test]
        public void ValidDocumentHasNoErrors()
        {
            XercesValidationResult result = Order().Validate(new StringReader(GOOD));
            Assert.That(result.IsValid, Is.True);
            Assert.That(result.Errors, Is.Empty);
            Assert.That(result.ThrowIfInvalid(), Is.SameAs(result));
        }

        [Test]
        public void ErrorsMatchTheJaxpValidator()
        {
            List<string> expected = JaxpMessages(ORDER_XSD, BAD);
            XercesValidationResult result = Order().Validate(new StringReader(BAD));
            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors.Select(e => e.Message), Is.EqualTo(expected));
            Assert.That(result.Errors.All(e => e.Severity == XmlSeverityType.Error), Is.True);
        }

        [Test]
        public void ErrorsHaveKeysAndLocations()
        {
            XercesValidationResult result = Order().Validate(new StringReader(BAD));
            Assert.That(result.Errors.Select(e => e.Key), Is.EqualTo(new[]
            {
                "cvc-minInclusive-valid", "cvc-attribute.3", "cvc-datatype-valid.1.2.1", "cvc-attribute.3", "cvc-complex-type.4",
            }));
            Assert.That(result.Errors.Select(e => e.LineNumber), Is.EqualTo(new[] { 2, 2, 3, 3, 3 }));
            Assert.That(result.Errors.All(e => e.LinePosition > 0), Is.True);
            StringAssert.StartsWith("(2,", result.Errors[0].ToString());
            StringAssert.Contains("error cvc-minInclusive-valid: ", result.Errors[0].ToString());
        }

        [Test]
        public void EveryInputKindGivesTheSameErrors()
        {
            XercesSchemaSet set = Order();
            string file = Path.Combine(fDir, "bad.xml");
            File.WriteAllText(file, BAD);
            var expected = set.Validate(new StringReader(BAD)).Errors.Select(e => e.Message).ToList();

            var inputs = new Dictionary<string, Func<XercesValidationResult>>
            {
                ["Stream"] = () => set.Validate(Utf8(BAD)),
                ["path"] = () => set.Validate(file),
                ["FileInfo"] = () => set.Validate(new FileInfo(file)),
                ["Uri"] = () => set.Validate(new Uri(file)),
                ["XmlReader"] = () => set.Validate(XmlReader.Create(new StringReader(BAD))),
                ["XmlDocument"] = () =>
                {
                    var document = new XmlDocument();
                    document.LoadXml(BAD);
                    return set.Validate(document);
                },
            };
            foreach (KeyValuePair<string, Func<XercesValidationResult>> input in inputs)
            {
                Assert.That(input.Value().Errors.Select(e => e.Message), Is.EqualTo(expected), input.Key);
            }
        }

        [Test]
        public void FileErrorsNameTheFile()
        {
            string file = Path.Combine(fDir, "bad.xml");
            File.WriteAllText(file, BAD);
            XercesValidationResult result = Order().Validate(new FileInfo(file));
            StringAssert.EndsWith("/bad.xml", result.Errors[0].SourceUri);
        }

        [Test]
        public void XmlReaderErrorsHaveTheReadersLines()
        {
            XercesValidationResult result = Order().Validate(XmlReader.Create(new StringReader(BAD)));
            Assert.That(result.Errors[0].LineNumber, Is.EqualTo(2));
            Assert.That(result.Errors[0].Key, Is.EqualTo("cvc-minInclusive-valid"));
        }

        [Test]
        public void ValidationEventsAreRaised()
        {
            XercesSchemaSet set = Order();
            var keys = new List<string>();
            set.ValidationEventHandler += (sender, e) =>
            {
                Assert.That(sender, Is.SameAs(set));
                keys.Add(e.Key);
            };
            XercesValidationResult result = set.Validate(new StringReader(BAD));
            Assert.That(keys, Is.EqualTo(result.Errors.Select(e => e.Key)));
        }

        [Test]
        public void ThrowIfInvalidThrowsTheFirstError()
        {
            XercesValidationResult result = Order().Validate(new StringReader(BAD));
            var e = Assert.Throws<XmlSchemaValidationException>(() => result.ThrowIfInvalid());
            Assert.That(e.Message, Does.StartWith(result.Errors[0].Message));
            Assert.That(e.LineNumber, Is.EqualTo(2));
        }

        [Test]
        public void NotWellFormedDocumentThrowsXmlException()
        {
            var e = Assert.Throws<XmlException>(() => Order().Validate(new StringReader("<order xmlns='urn:order'>\n<item>")));
            Assert.That(e.LineNumber, Is.EqualTo(2));
            Assert.Throws<XmlException>(() => Order().Validate(XmlReader.Create(new StringReader("<order xmlns='urn:order'><item>"))));
        }

        [Test]
        public void InvalidSchemaThrowsWithEveryError()
        {
            var set = new XercesSchemaSet();
            set.Add(new StringReader(
                "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>"
                + "<xs:element name='a' type='missing'/>"
                + "<xs:element name='b' type='alsoMissing'/>"
                + "</xs:schema>"));
            var e = Assert.Throws<XercesSchemaException>(() => set.Compile());
            Assert.That(e.Errors.Count(x => x.Key == "src-resolve"), Is.EqualTo(2));
            StringAssert.Contains("(and 1 more errors)", e.Message);
            Assert.That(set.IsCompiled, Is.False);
            Assert.That(e, Is.InstanceOf<XmlSchemaException>());
        }

        [Test]
        public void NotWellFormedSchemaThrows()
        {
            var set = new XercesSchemaSet();
            set.Add(new StringReader("<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>"));
            var e = Assert.Throws<XercesSchemaException>(() => set.Compile());
            Assert.That(e.Errors, Is.Not.Empty);
        }

        [Test]
        public void CompileIsImplicitAndOnce()
        {
            XercesSchemaSet set = Order();
            Assert.That(set.IsCompiled, Is.False);
            LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema schema = set.Schema;
            Assert.That(set.IsCompiled, Is.True);
            set.Compile();
            Assert.That(set.Schema, Is.SameAs(schema));
            Assert.Throws<InvalidOperationException>(() => set.Add(new StringReader(ORDER_XSD)));
        }

        [Test]
        public void IncludesAreResolvedWithTheXmlResolver()
        {
            var resolver = new MapResolver
            {
                ["http://example.com/schemas/item.xsd"] =
                    "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:simpleType name='qty'>"
                    + "<xs:restriction base='xs:int'><xs:maxInclusive value='9'/></xs:restriction></xs:simpleType></xs:schema>",
            };
            var set = new XercesSchemaSet { XmlResolver = resolver };
            set.Add(new StringReader(
                "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:include schemaLocation='item.xsd'/>"
                + "<xs:element name='q' type='qty'/></xs:schema>"), "http://example.com/schemas/main.xsd");
            Assert.That(set.Validate(new StringReader("<q>5</q>")).IsValid, Is.True);
            Assert.That(set.Validate(new StringReader("<q>10</q>")).Errors[0].Key, Is.EqualTo("cvc-maxInclusive-valid"));
            Assert.That(resolver.Requested, Does.Contain("http://example.com/schemas/item.xsd"));
        }

        [Test]
        public void SchemaFromXmlReader()
        {
            var set = new XercesSchemaSet();
            set.Add(XmlReader.Create(new StringReader(ORDER_XSD)));
            Assert.That(set.Validate(new StringReader(GOOD)).IsValid, Is.True);
            Assert.That(set.Validate(new StringReader(BAD)).IsValid, Is.False);
        }

        [Test]
        public void SchemaFromFile()
        {
            string file = Path.Combine(fDir, "order.xsd");
            File.WriteAllText(file, ORDER_XSD);
            var set = new XercesSchemaSet();
            set.Add(new FileInfo(file));
            Assert.That(set.Validate(new StringReader(GOOD)).IsValid, Is.True);
        }

        [Test]
        public void Xsd11Assertions()
        {
            var set = new XercesSchemaSet(XercesSchemaVersion.Xsd11);
            set.Add(new StringReader(RANGE_XSD11));
            Assert.That(set.Validate(new StringReader("<range min='1' max='5'/>")).IsValid, Is.True);
            XercesValidationResult result = set.Validate(new StringReader("<range min='5' max='1'/>"));
            Assert.That(result.Errors.Single().Key, Is.EqualTo("cvc-assertion"));
        }

        [Test]
        public void AssertionsAreNotXsd10()
        {
            var set = new XercesSchemaSet();
            set.Add(new StringReader(RANGE_XSD11));
            var e = Assert.Throws<XercesSchemaException>(() => set.Compile());
            Assert.That(e.Errors.Any(x => x.Key != null && x.Key.StartsWith("s4s-", StringComparison.Ordinal)), Is.True);
        }

        [Test]
        public void ModelHasTheSchemaComponents()
        {
            XSModel model = Order().Model;
            Assert.That(model.ElementDeclarations().Select(e => e.Name), Is.EqualTo(new[] { "order" }));
            XSComplexTypeDefinition item = model.ComplexTypeDefinitions().Single(t => t.Namespace == "urn:order");
            Assert.That(item.Name, Is.EqualTo("Item"));
            Assert.That(item.AttributeUses.AsEnumerable<XSAttributeUse>().Select(u => u.AttrDeclaration.Name),
                Is.EquivalentTo(new[] { "sku", "qty" }));
            Assert.That(new XercesSchemaSet().Model, Is.Null);
        }

        [Test]
        public void ValidatesInParallel()
        {
            XercesSchemaSet set = Order();
            set.Compile();
            int[] counts = new int[32];
            Parallel.For(0, counts.Length, i =>
            {
                counts[i] = set.Validate(new StringReader(i % 2 == 0 ? GOOD : BAD)).Errors.Count;
            });
            for (int i = 0; i < counts.Length; i++)
            {
                Assert.That(counts[i], Is.EqualTo(i % 2 == 0 ? 0 : 5), "document " + i);
            }
        }

        [Test]
        public void SecureProcessingLimitsContentModels()
        {
            // a repeated group is expanded into one node per occurrence when the content model is built
            // (at the first validation); the security manager stops at 3,000 nodes
            string xsd = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'><xs:element name='r'><xs:complexType><xs:sequence>"
                + "<xs:sequence minOccurs='0' maxOccurs='5000'><xs:element name='a'/><xs:element name='b'/></xs:sequence>"
                + "</xs:sequence></xs:complexType></xs:element></xs:schema>";
            var open = new XercesSchemaSet();
            open.Add(new StringReader(xsd));
            Assert.That(open.Validate(new StringReader("<r/>")).IsValid, Is.True);
            var secure = new XercesSchemaSet { SecureProcessing = true };
            secure.Add(new StringReader(xsd));
            var e = Assert.Throws<XmlException>(() => secure.Validate(new StringReader("<r/>")));
            StringAssert.Contains("3,000", e.Message);
        }

        /// <summary>An XmlResolver over a dictionary, recording what is asked for.</summary>
        internal sealed class MapResolver : XmlResolver
        {
            private readonly Dictionary<string, string> fMap = new Dictionary<string, string>();
            internal readonly List<string> Requested = new List<string>();

            internal string this[string uri]
            {
                set => fMap[uri] = value;
            }

            public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
            {
                Requested.Add(absoluteUri.AbsoluteUri);
                if (fMap.TryGetValue(absoluteUri.AbsoluteUri, out string text))
                {
                    return new MemoryStream(Encoding.UTF8.GetBytes(text));
                }
                throw new FileNotFoundException("Not mapped: " + absoluteUri);
            }
        }
    }
}
