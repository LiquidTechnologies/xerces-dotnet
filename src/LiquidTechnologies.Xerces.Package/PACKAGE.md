# LiquidTechnologies.Xerces

A C# port of [Apache Xerces-J](https://xerces.apache.org/xerces2-j/) 2.12 for .NET Framework 4.8
and .NET 8+ (one netstandard2.0 build): XML parsing, DOM Levels 1–3, SAX 2, DTD and XML Schema 1.0
validation with PSVI, XInclude, JAXP and the Xerces XNI and XS APIs. It passes the Xerces-J test
suite.

The port maps the Java classes 1:1:

| Java package | C# namespace |
|---|---|
| `org.apache.xerces.*` | `LiquidTechnologies.Xerces.*` |
| `org.w3c.*`, `org.xml.*`, `javax.xml.*` | `LiquidTechnologies.Apis.*` |

Java getters and setters are C# properties, and Java methods are PascalCase.

## Assemblies

| Assembly | Contents |
|---|---|
| `LiquidTechnologies.Xerces` | The Xerces parser, DOM, validators and serializers |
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

## Other System.Xml bridges

The `LiquidTechnologies.Xerces.SystemXml` namespace also has:

- **`XmlDocumentConverter`:** copies between `XmlDocument` and Xerces DOM trees.
- **`XmlResolverEntityResolver`:** lets Xerces resolve resources with an `XmlResolver`.
- **`EntityResolverXmlResolver`:** lets System.Xml resolve resources with a Xerces resolver.

The `LiquidTechnologies.Xerces.SystemXml.Stax` namespace has:

- **The default StAX factories:** `XMLInputFactory.NewInstance()` and `XMLOutputFactory.NewInstance()` return StAX readers and writers built on `XmlReader` and `XmlWriter`.
- **`XmlReaderSource`:** passes an `XmlReader` to a JAXP `Validator`.

## License

Apache License 2.0. See `LICENSE` and `NOTICE`. The DOM interfaces are under the W3C licenses in
`LICENSE.DOM-software.html` and `LICENSE.DOM-documentation.html`.
