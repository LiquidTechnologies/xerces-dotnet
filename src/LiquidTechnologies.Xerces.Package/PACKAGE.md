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

## Evaluating XPath 2.0

The XPath 2.0 engine is the one Xerces-J's XML Schema 1.1 support uses (XML Schema 1.1 is not in this
package yet). It evaluates over a Xerces DOM:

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
