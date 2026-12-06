# LiquidTechnologies.Xerces

A C# port of [Apache Xerces-J](https://xerces.apache.org/xerces2-j/) 2.12.3 with its XML Schema 1.1
branch merged in: the XML parser, DOM, SAX, DTD, XML Schema 1.0 and 1.1 validation, JAXP and
XInclude, with the upstream test suites.

The port is a 1:1 mapping of the Java classes. Java packages map to C# namespaces as follows:

| Java package | C# namespace |
|---|---|
| `org.apache.*` | `LiquidTechnologies.*` (e.g. `LiquidTechnologies.Xerces.Dom`) |
| `org.w3c.*`, `org.xml.*`, `javax.xml.*` | `LiquidTechnologies.Apis.*` (e.g. `LiquidTechnologies.Apis.Org.W3c.Dom`) |
| `org.eclipse.wst.xml.xpath2.*` (xercesj/xpath20, the PsychoPath XPath 2.0 engine) | `LiquidTechnologies.XPath2.*` (e.g. `LiquidTechnologies.XPath2.Processor`) |
| `java_cup.runtime` | `LiquidTechnologies.JavaCup.Runtime` |

**Status:** the port matches Xerces-J on the Xerces-J test suites, the 1.1 branch's JUnit tests, the
samples and the W3C XML, XML Schema 1.0 and XML Schema 1.1 conformance suites. See
[docs/PortPlan.md](docs/PortPlan.md) (phases), [docs/JavaBaseline.md](docs/JavaBaseline.md) and
[docs/Xsd11JavaBaseline.md](docs/Xsd11JavaBaseline.md) (the Java results), and
[docs/Xsd11DotNetBaseline.md](docs/Xsd11DotNetBaseline.md) (the .NET results). The XPath 2.0 engine
that XML Schema 1.1 uses matches its own Java test suite
([docs/XPath2DotNetBaseline.md](docs/XPath2DotNetBaseline.md)).

XML Schema 1.0 is the default. For 1.1 use `XMLSchema11Factory` (or
`SchemaFactory.NewInstance("http://www.w3.org/XML/XMLSchema/v1.1")`), or
`XercesXmlReaderSettings.SchemaVersion = XercesSchemaVersion.Xsd11`; see the package
[README](src/LiquidTechnologies.Xerces.Package/PACKAGE.md).

## Using it from .NET

The port maps Xerces-J 1:1, class for class, so the Xerces-J documentation, its samples and Java
code written against it carry over with little change. Java packages become namespaces (table
above), and methods become PascalCase. Getters and setters become properties.
[samples/LiquidTechnologies.Samples](samples/LiquidTechnologies.Samples) is the Xerces-J samples,
converted.

That API still works the Java way, with `InputSource`, `StreamSource`, `SAXParseException` and URI
strings. For .NET code there is also a set of hand-written wrapper classes in
[LiquidTechnologies.Xerces.SystemXml](src/LiquidTechnologies.Xerces.SystemXml/README.md). They let
you use Xerces the way you use `System.Xml`:

- they take and return .NET types (`Stream`, `TextReader`, `XmlReader`, `XmlDocument`, `Uri`,
  `FileInfo`);
- they fetch external resources with an `XmlResolver`;
- they report errors as `XmlException`, `XmlSchemaException` and validation events.

The main wrappers are:

- `XercesSchemaSet`: compile schemas once, then validate many documents;
- `XercesDom`: load and save;
- `XercesSax` and `XercesXmlReader`;
- `XercesXPath2Expression`;
- LINQ-friendly `XSModel` extensions.

```csharp
var schemas = new XercesSchemaSet();               // or new XercesSchemaSet(XercesSchemaVersion.Xsd11)
schemas.Add(new FileInfo("order.xsd"));
foreach (XercesValidationError error in schemas.Validate(new FileInfo("order.xml")).Errors)
    Console.WriteLine(error);   // file:///.../order.xml(4,43): error cvc-pattern-valid: ...
```

[samples/LiquidTechnologies.Xerces.Examples](samples/LiquidTechnologies.Xerces.Examples/README.md)
has a short, runnable example of each of the main use cases, written with the wrappers, and an
overview of them. [docs/UseCases.md](docs/UseCases.md) covers the same use cases from the Java
side: the classes, features and handlers each one involves.

## Layout

| Path | Contents |
|---|---|
| `src/LiquidTechnologies.Apis` | DOM, SAX and JAXP API interfaces (port of xml-commons-external) |
| `src/LiquidTechnologies.Xerces.Compat` | Java runtime shims used by the port |
| `src/LiquidTechnologies.Xerces` | The Xerces parser |
| `src/LiquidTechnologies.Xerces/XPath2` | the XPath 2.0 engine XML Schema 1.1 uses, port of xercesj/xpath20 (EPL), compiled into `LiquidTechnologies.Xerces` |
| `src/LiquidTechnologies.Xerces/JavaCup` | the CUP 0.10k parser runtime the XPath 2.0 parser uses (CUP licence) |
| `src/LiquidTechnologies.Xerces.SystemXml` | the .NET wrapper classes and System.Xml bridges (hand-written; [README](src/LiquidTechnologies.Xerces.SystemXml/README.md)): `XercesSchemaSet`, `XercesDom`, `XercesSax`, `XercesXPath2Expression`, `XercesXmlReader`, StAX over `XmlReader`/`XmlWriter`, `XmlResolver` adapters, `XmlDocument` conversion |
| `src/LiquidTechnologies.Xerces.Package` | The NuGet package `LiquidTechnologies.Xerces` (all four assemblies; `dotnet pack`) |
| `tests/LiquidTechnologies.Xerces.Tests` | Ported Xerces-J tests (NUnit) and upstream test data; `Xsd11/` holds the 1.1 branch's tests |
| `tests/LiquidTechnologies.XPath2.Tests` | ported XPath 2.0 engine tests (EPL) and the W3C XQTS data they read |
| `samples/LiquidTechnologies.Samples` | the Xerces-J samples (`sax.Counter`, `dom.Writer`, `xs.XSSerializer`, ...), one executable; `-xsd11` selects XML Schema 1.1 in the `jaxp` samples |
| `samples/LiquidTechnologies.XPath2.Samples` | the xercesj/xpath20 `xpath2client` sample (EPL): XPath 2.0 evaluation over a DOM |
| `samples/LiquidTechnologies.Xerces.Examples` | short examples of each use case in `docs/UseCases.md`, written with the .NET wrappers (hand-written; run all, or one by number or name; [README](samples/LiquidTechnologies.Xerces.Examples/README.md)) |
| `docs/UseCases.md` | the main Xerces use cases, how each is done, and its classes, features and handlers |
| `docs/PortingConventions.md` | Java → C# translation rules |
| `docs/plans` | the XPath 2.0 and XML Schema 1.1 port plans, as worked through phase by phase |
| `CLAUDE.md` | the rules and workflow for maintaining the port (for Claude Code and people alike) |
| `tools/port` | The Java → C# converter and the hand-fix scripts that regenerate the converted code |
| `tools/setup-work.sh` | recreates `../ClaudeWork`, the Java sources and builds the converter and oracles read |
| `tools/boolscan` | a Roslyn scan for text the port formats differently from Java (`scan.sh`) |
| `tools/oracle` | Java programs that record Xerces-J results for the oracle tests (`xpath2/`: the XPath 2.0 engine tests; see [docs/XPath2JavaBaseline.md](docs/XPath2JavaBaseline.md)) |

## Building

Requires the .NET 10 SDK, plus the .NET Framework 4.8 developer pack on Windows to run the net48
tests.

```
dotnet build Xerces.sln
dotnet test Xerces.sln
```

The libraries target `netstandard2.0`; the tests run on `net48` and `net8.0`.

### W3C conformance suites

`ConformanceTest` compares the port with Xerces-J on the W3C XML Conformance suite
(`xmlts20130923.tar.gz`) and the XML Schema test suite (`xsts-2007-06-20.tar.gz`), both from
www.w3.org. Unpack them into one folder (giving `xmlts/xmlconf/xmlconf.xml` and
`xsts/xmlschema2006-11-06/suite.xml`), then:

```
set XERCES_CONFORMANCE_DIR=<that folder>
dotnet test tests/LiquidTechnologies.Xerces.Tests --filter "FullyQualifiedName~ConformanceTest" -- NUnit.Explicit=true
```

The expected results (`Oracle/Conformance`) come from `tools/oracle/ConformanceOracle.java`.

`Xsd11SuiteTest` does the same for the W3C XML Schema 1.1 test suite, as kept in the
`w3c_xmlschema11-testsuite` folder of Xerces-J's `xml-schema-1.1-tests` branch (18,350 schema and
instance tests, each run as XSD 1.0 or 1.1 according to the suite's metadata):

```
set XERCES_XSD11_SUITE_DIR=<the w3c_xmlschema11-testsuite folder>
dotnet test tests/LiquidTechnologies.Xerces.Tests --filter "FullyQualifiedName~Xsd11SuiteTest" -- NUnit.Explicit=true
```

## License

Apache License 2.0, as for Apache Xerces-J. See `LICENSE` and `NOTICE`. The W3C DOM interface
definitions are covered by `LICENSE.DOM-software.html` and `LICENSE.DOM-documentation.html`.

Two parts are under other licences:

- The XPath 2.0 engine (`src/LiquidTechnologies.Xerces/XPath2`), its tests and its sample are under
  the Eclipse Public License 1.0, as stated in each file's header (see
  `src/LiquidTechnologies.Xerces/XPath2/LICENSE.EPL.txt` and `about.html`).
- The CUP parser runtime (`src/LiquidTechnologies.Xerces/JavaCup`) is under the CUP licence
  (`LICENSE.CUP.txt`).

Both are compiled into `LiquidTechnologies.Xerces.dll`. The NuGet package declares
`Apache-2.0 AND EPL-1.0` and includes the EPL and CUP licence files.
