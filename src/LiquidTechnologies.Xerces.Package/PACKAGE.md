# LiquidTechnologies.Xerces

A C# port of [Apache Xerces-J](https://xerces.apache.org/xerces2-j/) 2.12 for .NET Framework 4.8
and .NET 8+ (one netstandard2.0 build): XML parsing, DOM Levels 1–3, SAX 2, DTD, XML Schema 1.0 and
XML Schema 1.1 validation with PSVI, XInclude, JAXP and the Xerces XNI and XS APIs. It is built from
Xerces-J with its XML Schema 1.1 branch merged in, and gives the same results as Xerces-J on the
Xerces-J test suites and the W3C conformance suites (XML, XML Schema 1.0 and 1.1).

The port maps the Java classes 1:1:

| Java package | C# namespace |
|---|---|
| `org.apache.xerces.*` | `LiquidTechnologies.Xerces.*` |
| `org.w3c.*`, `org.xml.*`, `javax.xml.*` | `LiquidTechnologies.Apis.*` |
| `org.eclipse.wst.xml.xpath2.*` (the PsychoPath XPath 2.0 engine) | `LiquidTechnologies.XPath2.*` |

Java getters and setters are C# properties, and Java methods are PascalCase.

## Assemblies

| Assembly | Contents |
|---|---|
| `LiquidTechnologies.Xerces` | The Xerces parser, DOM, validators and serializers, and the XPath 2.0 engine |
| `LiquidTechnologies.Apis` | DOM, SAX and JAXP interfaces |
| `LiquidTechnologies.Xerces.Compat` | Java runtime shims the port uses |
| `LiquidTechnologies.Xerces.SystemXml` | Bridges to `System.Xml` |

## Validating with XML Schema (JAXP)

```csharp
using LiquidTechnologies.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Jaxp.Validation;

var schema = new XMLSchemaFactory().NewSchema(new StreamSource("order.xsd"));
schema.NewValidator().Validate(new StreamSource("order.xml")); // throws SAXParseException
```

`SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI)` returns the same factory.

## Validating with XML Schema 1.1

XML Schema 1.1 adds assertions (`xs:assert`, `xs:assertion`, written in XPath 2.0), conditional type
assignment (`xs:alternative`), open content, `xs:override`, the `xs:error` type and other features.
Use `XMLSchema11Factory`, or ask JAXP for the 1.1 language:

```csharp
using System.IO;
using LiquidTechnologies.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Apis.Org.Xml.Sax;

const string xsd =
    "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>" +
    "  <xs:element name='range'><xs:complexType>" +
    "    <xs:attribute name='min' type='xs:int'/><xs:attribute name='max' type='xs:int'/>" +
    "    <xs:assert test='@min le @max'/>" +
    "  </xs:complexType></xs:element>" +
    "</xs:schema>";

SchemaFactory factory = SchemaFactory.NewInstance("http://www.w3.org/XML/XMLSchema/v1.1");
Validator validator = factory.NewSchema(new StreamSource(new StringReader(xsd))).NewValidator();
try
{
    validator.Validate(new StreamSource(new StringReader("<range min='5' max='1'/>")));
}
catch (SAXParseException e)
{
    // cvc-assertion: Assertion evaluation ('@min le @max') for element 'range' on schema type
    // '#AnonType_range' did not succeed.
    Console.WriteLine(e.Message);
}
```

XML Schema 1.0 stays the default: `XMLSchemaFactory` and the parsers validate with 1.0 unless 1.1 is
asked for.

## Reading with System.Xml.XmlReader

`XercesXmlReader` is an `XmlReader` over the Xerces parser. Xerces does the parsing and validation,
and the schema result of each element and attribute is available as Xerces PSVI.

```csharp
using LiquidTechnologies.Xerces.SystemXml;

var settings = new XercesXmlReaderSettings { Schema = schema };
settings.ValidationEventHandler += (s, e) => Console.WriteLine(e.Severity + ": " + e.Message);
using (var reader = XercesXmlReader.Create("order.xml", settings))
{
    while (reader.Read())
    {
        if (reader.NodeType == System.Xml.XmlNodeType.EndElement)
            Console.WriteLine(reader.Name + ": " + reader.ElementPsvi?.TypeDefinition?.Name);
    }
}
```

A `Schema` from `XMLSchema11Factory` validates as XML Schema 1.1. To validate with 1.1 against the
document's `xsi:schemaLocation` hints, set `SchemaValidation = true` and
`SchemaVersion = XercesSchemaVersion.Xsd11`.

## Other System.Xml bridges

The `LiquidTechnologies.Xerces.SystemXml` namespace also has:

- **`XmlDocumentConverter`:** copies between `XmlDocument` and Xerces DOM trees.
- **`XmlResolverEntityResolver`:** lets Xerces resolve resources with an `XmlResolver`.
- **`EntityResolverXmlResolver`:** lets System.Xml resolve resources with a Xerces resolver.

The `LiquidTechnologies.Xerces.SystemXml.Stax` namespace has:

- **The default StAX factories:** `XMLInputFactory.NewInstance()` and `XMLOutputFactory.NewInstance()` return StAX readers and writers built on `XmlReader` and `XmlWriter`.
- **`XmlReaderSource`:** passes an `XmlReader` to a JAXP `Validator`.

## Evaluating XPath 2.0

The XPath 2.0 engine is the one XML Schema 1.1 uses for assertions and type alternatives. It can also
be used on its own, over a Xerces DOM:

```csharp
using System.IO;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

var document = new XercesLoader().Load(File.OpenRead("persons.xml"));
var dc = new DefaultDynamicContext(null, document);
dc.Add_namespace("fn", "http://www.w3.org/2005/xpath-functions");
dc.Add_function_library(new FnFunctionLibrary());
dc.Add_function_library(new XSCtrLibrary());
var xpath = new JFlexCupParser().Parse("count(/persons/person[number(@id) ge 3])");
new StaticNameResolver(dc).Check(xpath);
ResultSequence rs = new DefaultEvaluator(dc, document).Evaluate(xpath);
Console.WriteLine(((XSInteger)rs.First()).Value);
```

## License

Apache License 2.0. See `LICENSE` and `NOTICE`. The DOM interfaces are under the W3C licenses in
`LICENSE.DOM-software.html` and `LICENSE.DOM-documentation.html`. The XPath 2.0 engine
(`LiquidTechnologies.XPath2.*`) is under the Eclipse Public License 1.0 (`LICENSE.EPL.txt`,
`XPath2.about.html`), and the CUP parser runtime it uses (`LiquidTechnologies.JavaCup.Runtime`) under
the CUP licence (`LICENSE.CUP.txt`).
