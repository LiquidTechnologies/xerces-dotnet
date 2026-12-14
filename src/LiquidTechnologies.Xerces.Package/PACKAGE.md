# xerces-dotnet

```
dotnet add package xerces-dotnet
```

A C# port of [Apache Xerces-J](https://xerces.apache.org/xerces2-j/) 2.12.3 with its XML Schema 1.1
branch merged in: the XML parser, DOM, SAX, DTD, XML Schema 1.0 and 1.1 validation, JAXP and
XInclude, with the upstream test suites.

**How it was made:** the port was produced by [Claude](https://claude.com/claude-code), Anthropic's
AI model, working under human supervision. The port is held to Xerces-J itself: the expected test results
come from running the Java code (see [CLAUDE.md](CLAUDE.md) for the rules and workflow).

> xerces-dotnet is an independent derivative work by Liquid Technologies. It is not affiliated
> with, endorsed by, or supported by the Apache Software Foundation or the Eclipse Foundation.
> "Apache", "Apache Xerces" and "Xerces" are trademarks of the Apache Software Foundation, and
> "Eclipse" is a trademark of the Eclipse Foundation; they are used here only descriptively, to
> identify the upstream projects this port derives from.

The port maps the Java classes 1:1:

| Java package | C# namespace |
|---|---|
| `org.apache.xerces.*` | `LiquidTechnologies.Xerces.*` |
| `org.w3c.*`, `org.xml.*`, `javax.xml.*` | `LiquidTechnologies.Xerces.Apis.*` |
| `org.eclipse.wst.xml.xpath2.*` (the PsychoPath XPath 2.0 engine) | `LiquidTechnologies.XPath2.*` |

Java getters and setters are C# properties, and Java methods are PascalCase.

## Assemblies

| Assembly | Contents |
|---|---|
| `LiquidTechnologies.Xerces` | The Xerces parser, DOM, validators and serializers, and the XPath 2.0 engine |
| `LiquidTechnologies.Xerces.Apis` | DOM, SAX and JAXP interfaces |
| `LiquidTechnologies.Xerces.Compat` | Java runtime shims the port uses |
| `LiquidTechnologies.Xerces.SystemXml` | .NET helpers (`XercesSchemaSet`, `XercesDom`, `XercesSax`, `XercesXPath2Expression`) and bridges to `System.Xml` |

The assemblies are strong-named (public key token `1bd166524ab3dfc5`), so strong-named .NET
Framework projects can reference them.

## Quick start: the .NET helpers

`LiquidTechnologies.Xerces.SystemXml` wraps the Java-shaped API in classes that take .NET inputs
(`Stream`, `TextReader`, `XmlReader`, `XmlDocument`, `Uri`, `FileInfo`, a path), use an
`XmlResolver` for external resources, and report errors as .NET exceptions and events. The rest of
this page shows the Java-shaped API underneath, which is always available.

### Validate with XML Schema

```csharp
using LiquidTechnologies.Xerces.SystemXml;

var schemas = new XercesSchemaSet();                 // XercesSchemaVersion.Xsd11 for XML Schema 1.1
schemas.Add(new FileInfo("order.xsd"));              // also Stream, TextReader, XmlReader, Uri, path

XercesValidationResult result = schemas.Validate(new FileInfo("order.xml"));
if (!result.IsValid)
    foreach (XercesValidationError error in result.Errors)
        Console.WriteLine($"{error.LineNumber}:{error.LinePosition} [{error.Key}] {error.Message}");
```

- `Validate` takes a `Stream`, `TextReader`, `XmlReader` (so also `XDocument.CreateReader()`),
  `XmlDocument`, `Uri`, `FileInfo` or path. It collects every error; `ThrowIfInvalid()` throws
  `XmlSchemaValidationException` for the first instead. A document that is not well-formed throws
  `XmlException`.
- `Key` is the XML Schema error code (`cvc-complex-type.2.4.a`, `cvc-assertion`, ...).
- A bad schema throws `XercesSchemaException` listing every error (`Compile()`, or the first use).
- A compiled set is a grammar cache: build it once and validate from any number of threads.
- `XmlResolver` resolves `xs:include`/`xs:import` locations (and the documents' DTDs);
  `SecureProcessing` applies Xerces' limits; `Model` is the schema component model (`XSModel`), with
  `ElementDeclarations()`, `TypeDefinitions()`, `AsEnumerable<T>()` and friends from
  `XSModelExtensions`.

### Load, change and save a DOM

```csharp
var settings = new XercesXmlReaderSettings { SchemaSet = schemas, XIncludeAware = true };
settings.ValidationEventHandler += (s, e) => Console.WriteLine(e.Key + ": " + e.Message);

Document order = XercesDom.Load(new FileInfo("order.xml"), settings);  // or a Stream, TextReader, Uri; LoadXml(string)
order.DocumentElement.SetAttribute("status", "checked");

XercesDom.Save(order, "out.xml", new XercesWriterSettings { Indent = true });   // or a Stream, TextWriter, FileInfo
string xml = order.ToXmlString();                    // no XML declaration
XmlDocument copy = order.ToXmlDocument();            // and XmlDocument.ToXercesDocument()
```

`XercesXmlReaderSettings` is shared by `XercesDom`, `XercesSax` and `XercesXmlReader`:
`DtdValidation`, `SchemaValidation`, `Schema`/`SchemaSet`, `SchemaVersion`, `XIncludeAware`,
`XmlResolver`, `DtdProcessing`, `SecureProcessing`, `EntityExpansionLimit`, `MaxOccurNodeLimit`,
plus `Features` and `Properties` for any other Xerces setting. Without a `ValidationEventHandler`
the first validity error throws `XmlSchemaValidationException`; well-formedness errors throw
`XmlException`. Nothing is printed to the console.

### Stream with SAX

```csharp
class Counter : DefaultHandler
{
    public int Elements;
    public override void StartElement(string uri, string localName, string qName, Attributes atts) => Elements++;
}

var counter = new Counter();
XercesSax.Parse(new FileInfo("big.xml"), counter);   // a handler that is also a LexicalHandler gets comments etc.
```

### Untrusted input

```csharp
var settings = new XercesXmlReaderSettings
{
    SecureProcessing = true,                         // Xerces' security manager (entity expansion, content models)
    EntityExpansionLimit = 1000,
    DtdProcessing = DtdProcessing.Prohibit,          // or keep DTDs and give an XmlResolver that refuses fetches
};
```

### XPath 2.0

```csharp
var expr = XercesXPath2Expression.Compile(
    "//p:person[xs:date(@born) lt xs:date($before)]/p:name/string()",
    new Dictionary<string, string> { ["p"] = "urn:example:persons" },
    variables: new[] { "before" });
IReadOnlyList<object> names = expr.Evaluate(document, new Dictionary<string, object> { ["before"] = "1900-01-01" });
long count = XercesXPath2Expression.Compile("count(//*)").EvaluateScalar<long>(document);
```

Results are .NET values (`string`, `bool`, `long`, `decimal`, `double`, DOM `Node`); errors are
`XercesXPath2Exception` with the XPath error code. `Evaluate` also takes an `XmlDocument` or a
context node.

### Using the Java-shaped API from .NET code

`SAXParseException.ToXmlException()` turns the exception the JAXP API throws into an `XmlException`;
`XercesSchemaSet.Schema` is a JAXP `Schema` for `Validator`, `ValidatorHandler` and
`DocumentBuilderFactory.Schema`.

The repository's `samples/LiquidTechnologies.Xerces.Examples` has a short example of each use case,
and `docs/UseCases.md` describes the use cases and the classes behind them.

## Validating with XML Schema (JAXP)

```csharp
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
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
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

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
