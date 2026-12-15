# xerces-dotnet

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

The port is a 1:1 mapping of the Java classes. Java packages map to C# namespaces as follows:

| Java package | C# namespace |
|---|---|
| `org.apache.*` | `LiquidTechnologies.*` (e.g. `LiquidTechnologies.Xerces.Dom`) |
| `org.w3c.*`, `org.xml.*`, `javax.xml.*` | `LiquidTechnologies.Xerces.Apis.*` (e.g. `LiquidTechnologies.Xerces.Apis.Org.W3c.Dom`) |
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

## Quick start

The library is on nuget.org as [xerces-dotnet](https://www.nuget.org/packages/xerces-dotnet). It
works with .NET Framework 4.6.2 or later and .NET 8 or later.

```
dotnet add package xerces-dotnet
```

Then look at
[samples/LiquidTechnologies.Xerces.Examples](samples/LiquidTechnologies.Xerces.Examples/README.md).
It has a short, documented example of each of the main tasks, such as parsing, DOM, SAX, XML
Schema 1.0 and 1.1 validation and XPath 2.0, all written with the .NET wrapper classes. To run them
from a clone of this repository:

```
dotnet run --project samples/LiquidTechnologies.Xerces.Examples -f net8.0
```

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
| `src/LiquidTechnologies.Xerces.Apis` | DOM, SAX and JAXP API interfaces (port of xml-commons-external) |
| `src/LiquidTechnologies.Xerces.Compat` | Java runtime shims used by the port |
| `src/LiquidTechnologies.Xerces` | The Xerces parser |
| `src/LiquidTechnologies.Xerces/XPath2` | the XPath 2.0 engine XML Schema 1.1 uses, port of xercesj/xpath20 (EPL), compiled into `LiquidTechnologies.Xerces` |
| `src/LiquidTechnologies.Xerces/JavaCup` | the CUP 0.10k parser runtime the XPath 2.0 parser uses (CUP licence) |
| `src/LiquidTechnologies.Xerces.SystemXml` | the .NET wrapper classes and System.Xml bridges (hand-written; [README](src/LiquidTechnologies.Xerces.SystemXml/README.md)): `XercesSchemaSet`, `XercesDom`, `XercesSax`, `XercesXPath2Expression`, `XercesXmlReader`, StAX over `XmlReader`/`XmlWriter`, `XmlResolver` adapters, `XmlDocument` conversion |
| `src/LiquidTechnologies.Xerces.Package` | The NuGet package `xerces-dotnet` (all four assemblies; `dotnet pack`; published by `.github/workflows/publish.yml`, see "Publishing to nuget.org") |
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

Requires the .NET 11 SDK. To run the tests on every framework you also need the .NET 8 and .NET 10
runtimes and, on Windows, the .NET Framework 4.6.2 and 4.8 developer packs.

```
dotnet build Xerces.slnx
dotnet test Xerces.slnx
```

The libraries target `net462`, `net48`, `netstandard2.0`, `net8.0`, `net10.0` and `net11.0`; the
tests and samples run on all of those except `netstandard2.0`. The list is in the root
`Directory.Build.props`.

Every project is strong-named with `xerces-dotnet.snk` (public key token `1bd166524ab3dfc5`), set in
`Directory.Build.props`. The key is this repository's own and is public on purpose: a strong name
gives an assembly a fixed identity so that strong-named .NET Framework code can reference it, and
does not prove who built it. Anyone can build assemblies with the same identity; what shows a
package came from Liquid Technologies is its nuget.org listing under the Liquid Technologies account. Never replace the key:
that would change the identity of every assembly. The test assembly is signed too, because the
libraries' `InternalsVisibleTo` entries name it by its public key.

`AssemblyVersion` is the major and minor of the version (`0.1.4` and `0.1.5` give `0.1.0.0`), so on
.NET Framework a newer release of the same minor loads in place of an older one without binding
redirects. A release that breaks compatibility must therefore get a new minor version before 1.0
(a new major after it). `FileVersion` and the package version are the full version.

### Publishing to nuget.org

The package is published on nuget.org as `xerces-dotnet` by `.github/workflows/publish.yml`. The
workflow runs when a version tag is pushed: it builds, runs the tests, packs, and pushes the
package. It then creates a GitHub release for the tag, which links to the package on nuget.org.
The tag sets the version (`v0.2.0` gives 0.2.0, `v0.2.0-preview.1` gives a preview). CI
(`dotnet.yml`) also packs the package on every push, so you can download it from the run and check
it before tagging. Each version can be published only once, and nuget.org lets you unlist a
version but never delete it.

To release:

```
git tag v0.2.0
git push origin v0.2.0
```

The workflow uses nuget.org trusted publishing, so no API key is stored in GitHub. It needs this
setup, done once:

1. On nuget.org, open **Trusted Publishing** from the account menu and add a policy with
   repository owner `LiquidTechnologies`, repository `xerces-dotnet`, workflow file `publish.yml`
   and environment `release`.
2. On GitHub, open the repository's **Settings > Environments** and create an environment named
   `release`. Give it a secret `NUGET_USER` that holds the nuget.org account name: the profile
   name, not the email address. You can also add required reviewers, so that each publish waits
   for approval.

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

## Known quirks

**An `EndOfStreamException` is thrown at the end of every document.** When the scanner reaches the
end of the document, `XMLEntityScanner.Load` throws an `EndOfStreamException`. The scanners catch
it and treat it as the normal end of parsing. It is not an error: Xerces-J ends a parse the same way,
with an `EOFException`.

- **Cost:** one throw for each document parsed, plus one for each external DTD loaded. That is a few
  tens of microseconds each, which matters only when parsing very large numbers of tiny documents.
- **Debugger:** if Visual Studio is set to break when CLR exceptions are thrown, it stops at the end
  of every parse. Untick `System.IO.EndOfStreamException` in Exception Settings, or continue past it.
- **Why it stays:** to avoid the throw, each of the 88 calls to `Load` in the entity scanners, and the
  hundreds of scanner calls above them, would need to check for and pass back an "end of document"
  result. The code would then drift a long way from Xerces-J and would be hard to update from new
  Xerces-J releases, so it has been left as Java has it.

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

Liquid Technologies has no association with the Apache Software Foundation or the Eclipse
Foundation, and neither organisation endorses or supports this port.

## About Liquid Technologies

xerces-dotnet is maintained by [Liquid Technologies](https://www.liquid-technologies.com/), which
makes tools for developers working with XML, JSON, data integration and web services:

- [Liquid Studio](https://www.liquid-technologies.com/xml-studio): editors for XML, XML Schema, JSON
  and JSON Schema, XSLT and XQuery debuggers, and web API and web service tools.
- [Liquid Data Mapper](https://www.liquid-technologies.com/data-mapper): graphical data
  transformation between XML, JSON, Excel, databases and web services.
- [Liquid XML Objects](https://www.liquid-technologies.com/xml-objects): generates C# and Visual
  Basic .NET classes from an XML Schema.
- [Liquid XML Data Binder](https://www.liquid-technologies.com/xml-data-binder): generates C++, Java
  and VB6 classes from an XML Schema.

See [About us](https://www.liquid-technologies.com/about-us) for more about the company, or
[contact us](https://www.liquid-technologies.com/contact-us) with questions about the products.
