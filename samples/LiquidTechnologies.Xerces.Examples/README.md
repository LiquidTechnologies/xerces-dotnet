# LiquidTechnologies.Xerces.Examples

These examples show how to use the Xerces port from .NET. There is one example for each of the main Xerces
use cases. Each one is a single file of a page or less, written with the .NET wrapper classes in
[LiquidTechnologies.Xerces.SystemXml](../../src/LiquidTechnologies.Xerces.SystemXml/README.md).

## Two ways to use the port

**The Java-shaped API.** The port maps Xerces-J 1:1, class for class. Java packages become C# namespaces
(`org.apache.xerces.parsers` → `LiquidTechnologies.Xerces.Parsers`, `org.w3c.dom` →
`LiquidTechnologies.Xerces.Apis.Org.W3c.Dom`). Java methods become PascalCase. Java getters and setters become
properties. So the Xerces-J documentation, samples and the code you find online carry over with little change.
[LiquidTechnologies.Samples](../LiquidTechnologies.Samples) is the Xerces-J samples, converted.

**The .NET wrappers.** The Java-shaped API expects Java ways of working: `InputSource`, `StreamSource`,
`SAXParseException`, handler objects and URI strings. The wrappers in `LiquidTechnologies.Xerces.SystemXml`
let .NET code use Xerces the way it uses `System.Xml`:

- **Inputs:** documents come from a `Stream`, `TextReader`, `XmlReader`, `XmlDocument`, `Uri`, `FileInfo` or path.
- **Resources:** DTDs, entities and included schemas are fetched with a `System.Xml.XmlResolver`.
- **Errors:**
  - A document that is not well-formed throws `XmlException`.
  - A validity error is reported as an event or a result object, with its XML Schema error code and location.
  - A bad schema throws an `XmlSchemaException` that lists every problem.
- **Results:** results are .NET values. A validation result is an object with `IsValid` and `Errors`. XPath
  results are `string`, `long`, `bool` and so on, or DOM nodes.

| Wrapper | For |
|---|---|
| `XercesSchemaSet` | Compile XML Schema 1.0 or 1.1 once, validate many documents |
| `XercesDom` | Load and save a W3C DOM document |
| `XercesSax` | Stream a document through a SAX handler |
| `XercesXmlReader` | Read with Xerces through the `XmlReader` API, with the PSVI of each node |
| `XercesXmlReaderSettings` | One set of settings for all three parsers above |
| `XercesXPath2Expression` | XPath 2.0, with .NET values in and out |
| `XSModelExtensions` | The schema component model as LINQ sequences |

The two ways mix freely:

- `XercesDom` returns the Xerces DOM.
- `XercesSchemaSet.Schema` is a JAXP `Schema`.
- `XercesXmlReaderSettings.Features` and `Properties` accept any Xerces feature or property.

## The examples

| # | File | Shows |
|---|---|---|
| 1 | [01_Sax.cs](Examples/01_Sax.cs) | SAX: total an order with a `DefaultHandler` as the document streams past |
| 2 | [02_Dom.cs](Examples/02_Dom.cs) | DOM: load, add an element, save indented, convert to `XmlDocument` |
| 3 | [03_DtdValidation.cs](Examples/03_DtdValidation.cs) | DTD validation, with the errors reported as events |
| 4 | [04_Xsd10Validation.cs](Examples/04_Xsd10Validation.cs) | XML Schema 1.0: validate a file, and an `XmlDocument`, and list every error with its code and line |
| 5 | [05_Xsd11Validation.cs](Examples/05_Xsd11Validation.cs) | XML Schema 1.1: assertions (`xs:assert`) and conditional types (`xs:alternative`) |
| 6 | [06_SchemaModel.cs](Examples/06_SchemaModel.cs) | The schema component model (`XSModel`): elements, types, particles and facets, through LINQ |
| 7 | [07_Psvi.cs](Examples/07_Psvi.cs) | The PSVI: the type and typed value of each element and attribute, and which values came from schema `default` and `fixed` values |
| 8 | [08_GrammarCaching.cs](Examples/08_GrammarCaching.cs) | Compile a schema once, validate 1,000 documents across threads; validate while loading a DOM |
| 9 | [09_XInclude.cs](Examples/09_XInclude.cs) | XInclude, with a fallback, and why a stream needs a base URI |
| 10 | [10_EntityResolution.cs](Examples/10_EntityResolution.cs) | Supply DTDs, entities and schemas from memory with `XmlPreloadedResolver`, in place of an XML catalog |
| 11 | [11_ErrorHandling.cs](Examples/11_ErrorHandling.cs) | The exceptions: not well-formed, invalid, a bad schema, and errors from the Java-shaped API |
| 12 | [12_SecureProcessing.cs](Examples/12_SecureProcessing.cs) | Untrusted input: entity expansion limits, no DTDs, no network access |
| 13 | [13_XPath2.cs](Examples/13_XPath2.cs) | XPath 2.0: namespaces, variables, typed results, a context node, error codes |
| 14 | [14_SystemXml.cs](Examples/14_SystemXml.cs) | Load an `XDocument` through Xerces while validating, edit it, and validate it again |

[docs/UseCases.md](../../docs/UseCases.md) covers the same 14 use cases from the Java side. For each one,
it lists the Xerces classes, features, properties and handlers involved, and the Xerces-J sample that shows it.

### Data

The examples read the files in [Data](Data), which the build copies next to the executable:

| File | Used for |
|---|---|
| `order.xsd`, `order.xml` | An order schema with a valid order. The schema has `default` and `fixed` values |
| `order-invalid.xml` | An order with several errors |
| `shipment11.xsd` | An XML Schema 1.1 schema with an assertion and a type alternative |
| `note.xml` | A document with an internal DTD and validity errors |
| `book.xml`, `chapter1.xml` | XInclude, one include of which falls back |
| `persons.xml` | Data for the XPath 2.0 queries |

## Running them

The project builds for `net462`, `net48`, `net8.0`, `net10.0` and `net11.0`. All give the same output.

```
dotnet run --project samples/LiquidTechnologies.Xerces.Examples -f net8.0           # all of them
dotnet run --project samples/LiquidTechnologies.Xerces.Examples -f net8.0 -- 7 Dom  # by number or name
```

Each example prints what it found under a `=== n. Name` heading. The exit code is the number of examples
that failed.
