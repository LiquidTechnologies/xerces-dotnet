# LiquidTechnologies.Xerces

A C# port of [Apache Xerces-J](https://xerces.apache.org/xerces2-j/) 2.12.3: the XML parser, DOM,
SAX, DTD and XML Schema 1.0 validation, JAXP and XInclude, with the upstream test suite.

The port is a 1:1 mapping of the Java classes. Java packages map to C# namespaces as follows:

| Java package | C# namespace |
|---|---|
| `org.apache.*` | `LiquidTechnologies.*` (e.g. `LiquidTechnologies.Xerces.Dom`) |
| `org.w3c.*`, `org.xml.*`, `javax.xml.*` | `LiquidTechnologies.Apis.*` (e.g. `LiquidTechnologies.Apis.Org.W3c.Dom`) |

**Status:** in progress. The work is phased; see [docs/PortPlan.md](docs/PortPlan.md) and
[docs/JavaBaseline.md](docs/JavaBaseline.md) for the acceptance target.

## Layout

| Path | Contents |
|---|---|
| `src/LiquidTechnologies.Apis` | DOM, SAX and JAXP API interfaces (port of xml-commons-external) |
| `src/LiquidTechnologies.Xerces.Compat` | Java runtime shims used by the port |
| `src/LiquidTechnologies.Xerces` | The Xerces parser |
| `src/LiquidTechnologies.Xerces/XPath2` | (in progress) the XPath 2.0 engine for XML Schema 1.1, port of xercesj/xpath20 (EPL) |
| `src/LiquidTechnologies.Xerces/JavaCup` | the CUP 0.10k parser runtime the XPath 2.0 parser uses (CUP licence) |
| `src/LiquidTechnologies.Xerces.SystemXml` | System.Xml bridges: `XercesXmlReader`, StAX over `XmlReader`/`XmlWriter`, `XmlResolver` adapters, `XmlDocument` conversion |
| `src/LiquidTechnologies.Xerces.Package` | The NuGet package `LiquidTechnologies.Xerces` (all four assemblies; `dotnet pack`) |
| `tests/LiquidTechnologies.Xerces.Tests` | Ported Xerces-J tests (NUnit) and upstream test data |
| `tests/LiquidTechnologies.XPath2.Tests` | (in progress) ported XPath 2.0 engine tests and XQTS data |
| `docs/PortingConventions.md` | Java → C# translation rules |
| `tools/port` | The Java → C# converter and the hand-fix scripts that regenerate the converted code |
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

## License

Apache License 2.0, as for Apache Xerces-J. See `LICENSE` and `NOTICE`. The W3C DOM interface
definitions are covered by `LICENSE.DOM-software.html` and `LICENSE.DOM-documentation.html`.
