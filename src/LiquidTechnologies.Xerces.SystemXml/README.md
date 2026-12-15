# LiquidTechnologies.Xerces.SystemXml

The .NET wrapper classes of the Xerces port.

The rest of the port is a 1:1 copy of the Java API: `DOMParser`, `SAXParser`, `SchemaFactory`, `XMLInputSource`,
`org.xml.sax` handlers and so on. This assembly sits on top of it. Its classes take and return .NET types
(`Stream`, `TextReader`, `XmlReader`, `XmlDocument`, `Uri`, `FileInfo`, a path). External resources go through a
`System.Xml.XmlResolver`. Errors come back as `XmlException`, `XmlSchemaException` and validation events, as
they do in `System.Xml`.

The code here is hand-written, not converted from Java, so updating the port from Xerces-J does not
regenerate it. It targets the same frameworks as the other libraries and ships in the `LiquidTechnologies.Xerces` NuGet package.
Everything is in the `LiquidTechnologies.Xerces.SystemXml` namespace, apart from the StAX bridges in
`LiquidTechnologies.Xerces.SystemXml.Stax`.

For a short, runnable example of each feature, see
[the examples](../../samples/LiquidTechnologies.Xerces.Examples/README.md).

## The classes

| Class | What it does | Example |
|---|---|---|
| [`XercesSchemaSet`](XercesSchemaSet.cs) | Compiles XML Schema 1.0 or 1.1 documents once, then validates any number of documents with them | 04, 05, 08 |
| [`XercesDom`](XercesDom.cs) | Loads a W3C DOM `Document` from .NET inputs, and saves or formats one | 02 |
| [`XercesSax`](XercesSax.cs) | Streams a document through an `org.xml.sax` `ContentHandler` | 01 |
| [`XercesXmlReader`](XercesXmlReader.cs) | An `XmlReader` over the Xerces parser, with Xerces validation and PSVI | 07, 14 |
| [`XercesXmlReaderSettings`](XercesXmlReaderSettings.cs) | The settings shared by `XercesDom`, `XercesSax` and `XercesXmlReader` | all |
| [`XercesXPath2Expression`](XercesXPath2.cs) | Compiles an XPath 2.0 expression and evaluates it to .NET values | 13 |
| [`XSModelExtensions`](XSModelExtensions.cs) | Lists the components of a schema (`XSModel`) as typed sequences for LINQ | 06 |
| [`XmlDocumentConverter`](XmlDocumentConverter.cs), `XercesDomExtensions` | Copies a document between the Xerces DOM and `XmlDocument` | 02 |
| [`XmlResolverEntityResolver`](XmlResolverEntityResolver.cs) | Lets Xerces resolve resources with a `System.Xml.XmlResolver` | 10 |
| [`EntityResolverXmlResolver`](EntityResolverXmlResolver.cs) | Lets `System.Xml` resolve resources with a Xerces entity or resource resolver | |
| [`Stax/`](Stax) | StAX over `XmlReader` and `XmlWriter`; `XmlReaderSource` passes an `XmlReader` to JAXP | 04, 14 |

### XercesSchemaSet: validate with XML Schema

```csharp
var schemas = new XercesSchemaSet();                 // new XercesSchemaSet(XercesSchemaVersion.Xsd11) for 1.1
schemas.Add(new FileInfo("order.xsd"));              // also a Stream, TextReader, XmlReader, Uri or path

XercesValidationResult result = schemas.Validate(new FileInfo("order.xml"));
foreach (XercesValidationError error in result.Errors)
    Console.WriteLine(error);       // file:///.../order.xml(4,43): error cvc-pattern-valid: ...
```

- **What you can validate:** a `Stream`, `TextReader`, `XmlReader`, `XmlNode` (such as an `XmlDocument`), `Uri`,
  `FileInfo` or path. Since `XDocument.CreateReader()` gives an `XmlReader`, LINQ to XML works too.
- **Errors:**
  - Every error is collected. Each one has the XML Schema error code (`Key`, for example
    `cvc-complex-type.2.4.a`), the line, the column and the source URI.
  - `ThrowIfInvalid()` throws `XmlSchemaValidationException` for the first error instead.
  - A document that is not well-formed throws `XmlException`.
- **Compiling:** the set compiles on first use, or when you call `Compile()`.
  - A bad schema throws `XercesSchemaException`, which lists every error.
  - Once compiled, the set is Xerces' grammar cache, and any number of threads can validate with it at once.
- **Properties:**
  - `XmlResolver` resolves `xs:include` and `xs:import`.
  - `SecureProcessing` applies Xerces' security limits.
  - `Schema` is the JAXP `Schema`, for `Validator`, `ValidatorHandler` and `DocumentBuilderFactory`.
  - `Model` is the compiled `XSModel`.

### XercesDom: load and save documents

```csharp
var settings = new XercesXmlReaderSettings { SchemaSet = schemas };   // validate while loading
Document order = XercesDom.Load(new FileInfo("order.xml"), settings); // or a Stream, TextReader, Uri, path
Document note = XercesDom.LoadXml("<note>hi</note>");

XercesDom.Save(order, "out.xml", new XercesWriterSettings { Indent = true });  // or a Stream, TextWriter, FileInfo
string xml = order.ToXmlString();                    // no XML declaration unless asked for
XmlDocument copy = order.ToXmlDocument();            // and XmlDocument.ToXercesDocument()
```

- **The document:** the result is Xerces' own DOM (`LiquidTechnologies.Xerces.Apis.Org.W3c.Dom`), which carries DOM
  Level 3 and the PSVI.
- **Saving:** the default encoding is UTF-8 without a byte order mark. `XercesWriterSettings` controls the
  indent, the XML declaration, the encoding and the line ending.

### XercesSax: stream a document

```csharp
class Counter : DefaultHandler
{
    public int Elements;
    public override void StartElement(string uri, string localName, string qName, Attributes atts) => Elements++;
}

XercesSax.Parse(new FileInfo("big.xml"), new Counter());
```

- **Handlers:** a handler that is also a `LexicalHandler`, `DeclHandler` or `DTDHandler` gets those events
  too.
- **Errors:** they go through the settings, as for `XercesDom`. `SAXParseException.ToXmlException()` converts
  the exceptions the Java-shaped API throws.

### XercesXmlReader: Xerces as a System.Xml reader

```csharp
using (XercesXmlReader reader = XercesXmlReader.Create("order.xml", new XercesXmlReaderSettings { SchemaSet = schemas }))
{
    XDocument order = XDocument.Load(reader);        // or XmlDocument.Load, or read it node by node
}
```

- **Reporting:** nodes are reported as `XmlReader.Create` would report them.
- **PSVI:** `ElementPsvi` and `AttributePsvi` give the Xerces PSVI of the current node: the schema type,
  the typed value, the validity, and whether a value came from a schema `default` or `fixed`.

### XercesXmlReaderSettings: one set of settings

These settings serve `XercesDom`, `XercesSax` and `XercesXmlReader`:

| Area | Settings |
|---|---|
| Validation | `DtdValidation`, `SchemaValidation`, `SchemaSet` (or a JAXP `Schema`), `SchemaVersion`, `ExternalSchemaLocation`, `ExternalNoNamespaceSchemaLocation`, `ValidationEventHandler` |
| Resources | `XmlResolver` (or a Xerces `EntityResolver`), `DtdProcessing`, `XIncludeAware` |
| Untrusted input | `SecureProcessing`, `EntityExpansionLimit`, `MaxOccurNodeLimit` |
| Reader output | `IgnoreWhitespace`, `IgnoreComments`, `IgnoreProcessingInstructions`, `CloseInput`, `NameTable` |
| Anything else | `Features` and `Properties`, by their Xerces URIs |

- **Validation errors:** without a `ValidationEventHandler`, the first validation error throws
  `XmlSchemaValidationException`. With one, each error raises an event, and the event has the Xerces error
  code (`Key`).
- **Not well-formed:** a document that is not well-formed always throws `XmlException`.
- **Console:** nothing is written to the console.

### XercesXPath2Expression: XPath 2.0

```csharp
var expr = XercesXPath2Expression.Compile(
    "//p:person[xs:date(@born) lt xs:date($before)]/p:name/string()",
    new Dictionary<string, string> { ["p"] = "urn:example:persons" },
    variables: new[] { "before" });
IReadOnlyList<object> names = expr.Evaluate(document, new Dictionary<string, object> { ["before"] = "1900-01-01" });
long count = XercesXPath2Expression.Compile("count(//*)").EvaluateScalar<long>(document);
```

This is the PsychoPath engine that XML Schema 1.1 uses for assertions.

- **Compiling:** compile an expression once. Then evaluate it on a Xerces `Document`, a context `Node` or an
  `XmlDocument`. The `fn` and `xs` prefixes are bound by default.
- **Results:** results come back as `string`, `bool`, `long`, `decimal`, `double`, `float` or a DOM `Node`.
- **Errors:** errors throw `XercesXPath2Exception`, which carries the XPath error code (`XPST0008`,
  `FORG0001`, ...).

### XSModelExtensions: the schema as LINQ

```csharp
foreach (XSElementDeclaration element in schemas.Model.ElementDeclarations())
    Console.WriteLine(element.Name);
var complexTypes = schemas.Model.ComplexTypeDefinitions().Where(t => !t.Anonymous);
```

- **Component lists:** `AttributeDeclarations()`, `TypeDefinitions()`, `SimpleTypeDefinitions()`,
  `ModelGroupDefinitions()` and `AttributeGroupDefinitions()`. `Components<T>(kind)` covers any other kind.
- **Any map or list:** `AsEnumerable<T>()` turns any `XSNamedMap` or `XSObjectList` into a typed sequence.

### Bridges to System.Xml

- **`XmlDocumentConverter`:** copies a Xerces `Document` or `Node` to an `XmlDocument` or `XmlNode`, and back.
  The `ToXmlDocument()` and `ToXercesDocument()` extension methods call it.
- **`XmlResolverEntityResolver`:** wraps a `System.Xml.XmlResolver`, such as `XmlUrlResolver` with
  credentials, `XmlPreloadedResolver` or your own.
  - It is both a Xerces `XMLEntityResolver` and a DOM `LSResourceResolver`, so it can be set on a parser,
    a `SchemaFactory`, a `Validator` or a DOM configuration.
  - The helpers above use it whenever you set their `XmlResolver`.
- **`EntityResolverXmlResolver`:** works the other way round. `XmlReader`, `XmlSchemaSet` and
  `XslCompiledTransform` can use a Xerces entity or resource resolver through it.
- **`Stax`:**
  - `XmlReaderInputFactory` and `XmlWriterOutputFactory` are the StAX factories of the port, built on
    `XmlReader` and `XmlWriter`.
  - `XmlReaderSource` passes an existing `XmlReader` to JAXP (`SchemaFactory.NewSchema`,
    `Validator.Validate`).

## Using the Java-shaped API instead

Everything the wrappers do is also possible with the Java-shaped API. The Xerces-J samples and
documentation apply to it almost unchanged. The [package README](../LiquidTechnologies.Xerces.Package/PACKAGE.md)
shows the JAXP, DOM and SAX routes. [docs/UseCases.md](../../docs/UseCases.md) lists the classes,
features and properties behind each use case. The wrappers and the Java-shaped API work together:

- `XercesSchemaSet.Schema` is a JAXP `Schema`.
- `XercesDom` returns the Xerces DOM.
- `XercesXmlReaderSettings.Features` and `Properties` take any Xerces setting.
