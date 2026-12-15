# Xerces-J → .NET Port: Initial Review and Plan

_Draft 3 — 2026-12-03 (decisions in §5 and §8)_

## 1. What we are porting

The repository `xerces-dotnet` (branch `main`, 5,789 commits, latest 2026-11-29) is currently
an unmodified clone of Apache Xerces-J 2.x. No .NET code exists yet.

| Area | Java files | Notes |
|---|---|---|
| `org.apache.xerces.*` (core parser, DOM, schema, JAXP, XInclude…) | 576 | the actual parser |
| `org.apache.html.dom` | 61 | HTML DOM — deprecated upstream |
| `org.apache.wml` / `wml.dom` | 76 | WML DOM — deprecated upstream |
| `org.apache.xml.serialize` | 22 | deprecated, but it is the fallback `LSSerializer` |
| **Library total** | **713 files, ~222k lines** (including Javadoc) | |
| `tests/` | 97 Java files + ~220 data files (xml/xsd/dtd/expected output) | 84 JUnit 3/4 classes, the rest are helpers or `main()` style programs |
| `samples/` | 49 | `sax.Counter`, `dom.Writer`… are used as smoke tests by `ant test` |
| `tools/xml-commons-external-src.zip` | ~280 | source of the **API interfaces** (`org.w3c.dom`, `org.xml.sax`, `javax.xml.*`) |

Size of the parsing front end (scanners, entity manager, encoding readers):
about 20k lines across about 30 files.

XML Schema 1.1 is **not** in this source tree. Only the `SCHEMA_1_1_SUPPORT = false` switch is
present, so XSD 1.1 is out of scope unless we bring that branch in. (It was brought in later: see
§6b.)

## 2. The key finding: the "touch points" are APIs, not a parser

Xerces-J does **not** depend on the JDK's built-in XML parser. Xerces *is* a parser. In fact the
JDK's built-in parser (`com.sun.org.apache.xerces.internal`) is a repackaged copy of Xerces.

What Xerces does depend on is a set of **API definitions** that it *implements*, supplied by
`xml-apis.jar`:

| API | Imports in src | Role | .NET equivalent? |
|---|---|---|---|
| `org.w3c.dom` (+ `ls`, `events`, `traversal`, `ranges`, `views`, `html`) | ~610 | Xerces' DOM classes **implement** these interfaces | None. `System.Xml.XmlDocument` is a concrete class hierarchy, not interfaces, and cannot be implemented by a third party |
| `org.xml.sax` (+ `ext`, `helpers`) | ~187 | Xerces' SAX parser implements `XMLReader`, calls `ContentHandler` | None (.NET has no SAX) |
| `javax.xml.parsers` | 13 | `DocumentBuilderFactory`/`SAXParserFactory` implementations | None |
| `javax.xml.validation` | 14 | `SchemaFactory`/`Validator` implementations | Loosely `XmlSchemaSet` + `XmlReaderSettings`, but a completely different shape |
| `javax.xml.transform` (+ `dom`/`sax`/`stream`/`stax`) | ~42 | Only the `Source`/`Result` classes and `TransformerException`. Xerces does **not** need a `Transformer` implementation, and no test uses one | None |
| `javax.xml.stream` (+ `events`) | ~135 | Xerces implements StAX *event* objects and can validate a StAX source. The JDK supplies the StAX reader itself | **`XmlReader`/`XmlWriter` is the natural counterpart** |
| `javax.xml.datatype` | 38 | `Duration`, `XMLGregorianCalendar`, `DatatypeFactory` (Xerces implements them) | None that match (`TimeSpan`/`DateTime` lose precision and time-zone semantics) |
| `javax.xml.namespace.QName`, `XMLConstants` | 25 | value types | `XmlQualifiedName` is close but not identical |

**Consequence:** the port must include a port of the API layer itself (the relevant parts of
`xml-commons-external`, about 240 mostly-interface files). That is the only way to keep a 1:1
class mapping and to let the test suite compile. Bridges to `System.Xml` are then *additional*
components, not replacements.

## 3. Should the core parser be built on `System.Xml.XmlReader`?

I understand the attraction: less code to port and maintain, and a battle-tested tokenizer.
I looked at what the Xerces pipeline needs from its scanner. The scanner emits **XNI** events
(`XMLDocumentHandler`, `XMLDTDHandler`, `XMLDTDContentModelHandler`, 46 callbacks in total), which
flow through: scanner → DTD validator → namespace binder → schema validator → XInclude → DOM/SAX
builder. An `XmlReader`-backed scanner could not supply a lot of that.

### Problems with an `XmlReader` front end

1. **The DTD is a black box.** `XmlReader` parses the DTD internally (`DtdProcessing.Parse`) but
   does not expose element declarations, attribute-list declarations, content models, entity
   declarations, notations, or conditional sections. Xerces' `XMLDTDValidator`/`DTDGrammar`, the
   `XMLDTDHandler` events, SAX `DeclHandler`, and DOM `DocumentType.getEntities()/getNotations()`
   all need them. The workaround is to keep the Xerces DTD scanner anyway and re-parse the
   internal subset string plus the external subset. That brings back most of the scanner, plus
   two parsers that can disagree about one document.
2. **Unparsed entities and notations** are not exposed, so schema `ENTITY`/`ENTITIES` validation
   cannot work. `UnparsedEntityCheckingTest` covers this directly.
3. **DTD attribute types and defaults.** `XmlReader` reports `IsDefault` but not the declared type
   (ID, IDREF, NMTOKENS…). Xerces needs the type for ID/IDREF checking, PSVI and DOM `isId`.
   `XmlReader` also normalizes attribute values itself. Xerces keeps both normalized and
   non-normalized values, and schema whitespace facets depend on that.
4. **Entity boundaries.** Xerces reports `startGeneralEntity`/`endGeneralEntity` and parameter
   entity boundaries. These drive DOM `EntityReference` nodes (the `create-entity-ref-nodes`
   feature), SAX `LexicalHandler.startEntity`, the `notify-builtin-refs`/`notify-char-refs`
   features, and XInclude/xml:base fix-ups. `XmlReader.Create(...)` always expands entities. Only
   the legacy `XmlTextReader` with `EntityHandling.ExpandCharEntities` plus `ResolveEntity()` gives
   boundaries, and never for parameter entities or character references.
5. **XML 1.1 is not supported by .NET at all.** The six `XML11*` scanner and validator classes and
   their configurations would have no back end.
6. **Errors.**
   - `XmlReader` throws on the first well-formedness error. Xerces reports through
     `XMLErrorReporter` with a domain plus key (e.g. `ElementUnterminated`), supports
     `continue-after-fatal-error`, and distinguishes warning/error/fatal.
   - Messages and keys would differ from upstream, and some tests assert on them.
7. **Locations.** Xerces reports line, column, *character offset*, plus literal/base/expanded
   system ID of the current entity. The locator points at the *end* of the current markup.
   `IXmlLineInfo` gives line/position of the node *start* only, and nothing per entity. Every
   validation error location would shift.
8. **Entity resolution.** Xerces' `XMLResourceIdentifier` carries public ID, literal system ID,
   base system ID, expanded system ID and namespace (for schemas). `XmlResolver.GetEntity` receives
   only an absolute URI, so the public ID is lost. SAX `EntityResolver2`, DOM `LSResourceResolver`
   and catalog resolution tests depend on the public ID.
9. **Ignorable whitespace** requires DTD element-content knowledge that `XmlReader` will not share.
10. **Non-namespace-aware parsing** (`namespaces` feature off) needs `XmlTextReader.Namespaces=false`,
    again legacy-only.
11. **Security limits** map only partially. Xerces `SecurityManager` has entity-expansion and
    maxOccurs limits. `XmlReaderSettings` has `MaxCharactersFromEntities` and
    `MaxCharactersInDocument`.
12. **Encoding errors.** Xerces' own UTF-8/UTF-16/UCS readers raise `MalformedByteSequenceException`
    with Xerces messages, and Xerces maps IANA names via `EncodingMap`. .NET decoders substitute or
    throw differently.
    - On .NET Core / .NET 5+, most legacy code pages need `CodePagesEncodingProvider` registered.
      This is true whichever front end we use.

None of these blocks the *happy path* of "parse a well-formed namespace document and validate it
against a schema". Together they mean an `XmlReader` front end would fail a significant part of
the existing test suite and lose features (DTD validation fidelity, XML 1.1, entity reference
nodes, recovery).

### Recommendation

- **Port the Xerces scanner 1:1 as the default front end.** It is self-contained (about 20k
  lines), depends only on `java.io` streams, and is the part most exercised by the tests. UTF-16
  `char` semantics are identical in Java and .NET, which keeps this part low-risk.
- **Use `XmlReader` where Xerces-J uses StAX.** This is the exact architectural slot. Xerces
  already has `StAXValidatorHelper`/`StAXSchemaParser`/`StAXInputSource`, which consume a pull
  parser it does not own.
  - In .NET: an `XmlReaderSource` for the JAXP `Validator`, and loading schemas from an
    `XmlReader`.
  - The same limitations as Java's StAX path apply (no DTD details), and that is acceptable
    there because it is an opt-in path.
- **Add `System.Xml` interop as a later, non-1:1 phase:**
  - `XmlDocument` ↔ Xerces DOM conversion
  - `XmlResolver` ↔ `XMLEntityResolver` adapters
  - optionally an `XmlReader` facade over the Xerces pipeline, so .NET code can consume
    Xerces-validated content (with PSVI) through familiar APIs.

## 4. Java → C# translation issues (beyond XML)

| Issue | Extent | Handling |
|---|---|---|
| Constants declared on interfaces (`Node.ELEMENT_NODE`, `XSConstants`…) | very common | net48 does not support static members on interfaces. Move them to a companion static class (e.g. `NodeType` / `XSConstantsImpl`). This is the main forced deviation from 1:1 |
| Covariant return overrides (e.g. `cloneMap` returning `NamedNodeMapImpl`) | some | C# 9 covariant returns need the .NET 5+ runtime, not net48. Return the base type and cast at call sites |
| Default interface methods | none in Xerces (Java 8 source level) | — |
| `BigDecimal` | 11 files (decimal, duration, dateTime DVs, `DatatypeFactory`) | .NET has no arbitrary-precision decimal (`System.Decimal` is 28–29 digits). Write a small `BigDecimal` on `System.Numerics.BigInteger` + scale. `BigInteger` itself is available on net48 |
| `.properties` message files + `MessageFormat` | 9 bundles, 19 files | Embed the `.properties` files unchanged, with a small loader and a `MessageFormat`-compatible formatter. `MessageFormat`'s `''` quoting differs from `string.Format`, and tests compare messages |
| Labeled `break`/`continue` | 26 sites in 11 files | `goto` |
| Switch fall-through | scanners mostly | `goto case` |
| `>>>` | 8 files | C# 11 `>>>` (`LangVersion` latest works on net48), or cast to unsigned |
| Signed `byte` | 55 files mention `byte` | Java `byte` is signed. Use `sbyte` or mask carefully, especially in `UTF8Reader` and the hex/base64 DVs |
| `String.substring(begin, end)` | everywhere | `Substring(begin, end - begin)`. A common bug source, so it gets a helper or review checklist |
| Java `Hashtable.get` returns null when missing; `Dictionary` throws | 69 files use `Hashtable`/`Vector` | Use `TryGetValue` or a small null-returning helper. Keep `List<T>` for `Vector` |
| Non-static inner classes (45), anonymous classes (18) | — | Nested classes with explicit outer reference; lambdas where simple |
| `synchronized` | 50 files | `lock` / `[MethodImpl(Synchronized)]` |
| `SoftReference` + `ReferenceQueue` (`SoftReferenceSymbolTable`, grammar pools) | 9 files | No .NET equivalent. Use `WeakReference` with a sweep on access |
| Java serialization (`Serializable`, `readObject`/`writeObject`) | 17 files | `BinaryFormatter` is obsolete and removed in .NET 9+. Proposed: drop it, keep the `[Serializable]` attribute only |
| Reflection factories (`ObjectFactory`, `Class.forName`, `META-INF/services`) | 7 copies of `ObjectFactory`, 24 call sites | Simple type registry plus `Type.GetType`. Default to Xerces implementations |
| `System.getProperty` configuration | 14 files | Static settings class (with `AppContext` switches as an option) |
| `java.io` streams: `InputStream.read()` returns -1, `mark`/`reset`, `Reader` | entity manager, readers | Map to `Stream`/`TextReader` (`Stream.Read` returns 0 at EOF). Port `RewindableInputStream` as is |
| URL opening (`file:`, `http:`, redirects) | `XMLEntityManager` | `FileStream` / `HttpClient` (`WebRequest` on net48). Xerces' own `util.URI` class is ported, not replaced with `System.Uri` (different resolution rules) |
| `Double.toString` / `Float.toString` | canonical forms of xs:double/float | Output differs from .NET `ToString("R")`. Needs a Java-compatible formatter for canonical lexical forms |
| Locale-sensitive `toLowerCase`/`toUpperCase` | — | `ToLowerInvariant` |
| `java.text.Collator` (`XPathCollationSupport`) | 1 file | `CompareInfo` |
| String identity (`==` on symbol-table strings) | everywhere (by design) | Works: C# `==` on strings is value equality (slightly slower, still correct). Keep `string.Intern` for `SymbolTable` |
| Checked exceptions / `throws` | everywhere | Dropped. Exception class hierarchy ported 1:1 (`SAXException`, `XNIException`, `DOMException`…) |

## 5. Solution layout (decided)

The .NET solution **replaces the Java source at the root of `xerces-dotnet`**, on a branch. At the
start of Phase 0 the Java tree is copied to `D:\XercesWork\ClaudeWork\xerces-j`, which is the
porting reference and where the Java baseline is built and run. Then it is deleted from the repo.
Test data (`tests/**`, `data/`) moves into the .NET test project.

```
xerces-dotnet/
  Xerces.slnx
  Directory.Build.props
  src/
    LiquidTechnologies.Xerces.Apis/             ← port of xml-commons-external (org.w3c.dom, org.xml.sax, javax.xml.*)
    LiquidTechnologies.Xerces.Compat/    ← minimal Java shims: BigDecimal, properties/MessageFormat, Java double formatting, stream helpers
    LiquidTechnologies.Xerces/           ← org.apache.xerces.* + org.apache.xml.serialize (one assembly)
    LiquidTechnologies.Xerces.SystemXml/ ← Phase 10: XmlReader/XmlDocument/XmlResolver bridges
    LiquidTechnologies.Xerces.Package/   ← Phase 10: the one NuGet package (all four assemblies)
  tests/
    LiquidTechnologies.Xerces.Tests/     ← ported tests/ tree, data files copied as content (NUnit)
  samples/
```

### Namespace mapping
- `org.apache.*` → replace `org.apache` with `LiquidTechnologies`, then PascalCase each segment:

  | Java package | C# namespace |
  |---|---|
  | `org.apache.xerces.dom` | `LiquidTechnologies.Xerces.Dom` |
  | `org.apache.xerces.impl.dv.xs` | `LiquidTechnologies.Xerces.Impl.Dv.Xs` |
  | `org.apache.xerces.impl.xpath.regex` | `LiquidTechnologies.Xerces.Impl.Xpath.Regex` |
  | `org.apache.xml.serialize` | `LiquidTechnologies.Xml.Serialize` |

- Everything else → prefix with `LiquidTechnologies.Xerces.Apis`, then PascalCase each segment:

  | Java package | C# namespace |
  |---|---|
  | `org.w3c.dom` | `LiquidTechnologies.Xerces.Apis.Org.W3c.Dom` |
  | `org.w3c.dom.ls` | `LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls` |
  | `org.xml.sax.helpers` | `LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers` |
  | `javax.xml.parsers` | `LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers` |

- PascalCase only uppercases the first letter of each segment: `w3c` → `W3c`, `xpath` → `Xpath`,
  `dv` → `Dv`. No words are split, so the mapping is mechanical and reversible.
- Segment clashes: a namespace segment equal to a type name inside it (e.g. namespace `...Regex`
  containing class `Regex`) can cause ambiguity. Resolve with `using` aliases at use sites, never
  by renaming the namespace.

### Target frameworks
- Libraries: **`netstandard2.0`** (one binary for .NET Framework 4.8 and .NET 8+). Since 0.2.0 they
  also build for `net462`, `net48`, `net8.0`, `net10.0` and `net11.0`.
- Tests and samples: **`net48;net8.0`**. Since 0.2.0: `net462`, `net48`, `net8.0`, `net10.0` and
  `net11.0`.
- `LangVersion` latest. Nullable reference types are on in the hand-written projects (`Apis`, `Compat`, `SystemXml`; see `docs/PortingConventions.md` §8) and off in the converted `LiquidTechnologies.Xerces` (`Directory.Build.props` default).
- netstandard2.0 notes:
  - `System.Numerics.BigInteger` is available.
  - Legacy code pages need the `System.Text.Encoding.CodePages` package, plus registering
    `CodePagesEncodingProvider` at startup.
  - No covariant returns and no default interface members (same as net48).
  - Use `HttpClient` for http: entities.
- `InternalsVisibleTo` for the tests, which live in the same Java packages and use package-private
  members.

## 6. Phases

Each phase ends with a building solution and the tests for that phase passing on both net48 and
net8.0.

### Phase 0 — Foundation and baseline
- Copy the Java tree to `ClaudeWork\xerces-j`, create the port branch, and remove the Java
  source from the repo.
- Build Xerces-J (from the copy) with the bundled Ant and JDK (25 is installed; 1.8 source level is fine). Run
  `ant test` and record the **Java baseline**: which tests pass or fail, plus smoke-test outputs.
  This becomes the acceptance target.
- Create the solution skeleton, `Directory.Build.props`, multi-targeting, test project, and CI
  script.
- Write the **porting conventions** doc (the table in §4 plus naming rules) so every file is
  translated the same way.
- Decide on tooling. Options:
  - (a) hand/AI translation file by file
  - (b) a mechanical first pass with a Java→C# converter (e.g. `JavaToCSharp`), then manual fixes
  - My recommendation is (a) with a scripted pre-pass for the purely mechanical parts. Converter
    output usually needs as much fixing as it saves.

**Status: done** (commit 44d0b81c). Baseline in `docs/JavaBaseline.md`; tooling is a scripted
pre-pass (`ClaudeWork/tools/j2cs.py`) followed by hand fixes.

### Phase 1 — API layer (`LiquidTechnologies.Xerces.Apis`), about 240 files, mostly interfaces
`org.w3c.dom` (+`ls`, `events`, `traversal`, `ranges`, `views`, `bootstrap`, plus the single
`html.HTMLDocument` interface), `org.xml.sax` (+`ext`, `helpers`), `javax.xml` (`XMLConstants`, `namespace`, `datatype`,
`parsers`, `validation`, `transform` source/result classes, `stream` + `events` interfaces).
Skip `css`, `stylesheets`, DOM XPath and `javax.xml.xpath` (Xerces does not implement them).
Factory discovery becomes a simple registry that defaults to Xerces.

**Status: done.** 166 API files ported, plus shared internal helpers (`FactoryFinder`,
`SecuritySupport`, `SchemaFactoryFinder`, `FilePathToURI`, `JaxpInfo`). The transform classes that
only the XSLT side needs (`Transformer`, `TransformerFactory`, `Templates`, `SAXTransformerFactory`
and handlers) were left out. The Compat shims were also written in this phase (system
properties, class lookup, iterators, Java string and number semantics, `BigDecimal`,
`GregorianCalendar`/`TimeZone`/`Date`), with exact Java `Double.toString`/`parseDouble`. The build
has 0 warnings, and 110 API and Compat tests pass on net48 and net8.0. Upstream bug fixed:
`Attributes2Impl.addAttribute` (see PortingConventions §2.2). New rules are in PortingConventions
§2–§4 and §8.

### Phase 2 — Compat and core utilities
`Xerces.Compat`, `org.apache.xerces.util` (45), `xni` + `xni.grammars` + `xni.parser` (36),
`impl.msg`, `impl.Constants`/`Version`, `XMLErrorReporter`. Tests: `tests/org/apache/xerces/util`.

**Status: done.** 83 files converted (`util` without `DOMUtil`/`DOMErrorHandlerWrapper`, which move
to Phase 5 with the DOM, and without `XMLCatalogResolver` (out of scope); `xni`, `xni.grammars`
without `XSGrammar` (Phase 6), `xni.parser`; `impl.Constants`, `Version`, `XMLErrorReporter`,
`XMLEntityDescription`, `ExternalSubsetResolver`, `impl.msg.XMLMessageFormatter`). The 12 message
bundles are embedded as resources. New Compat: `ResourceBundle`/`PropertyResourceBundle`,
`MessageFormat`, `SoftReference`/`ReferenceQueue`, `JavaArrays`, generic-collection and Java
string helpers (`JavaIndexOf`, `JavaSubstring`, `JavaHashCode`). The phase is generated end to end
by a script pipeline (converter → hand-fix scripts → `fix_compile.py` → `fix_analyzers.py`), with no
hand edits to the converted files. Tests: `URITest` ported (`ContextClassLoaderTest` tests Java
class loaders and does not apply; `DOMUtilTest` moves to Phase 5). A Java oracle
(`tools/oracle/XercesOracle.java`) checks XMLChar/XML11Char, name validation, URI parsing and
resolution, `EncodingMap` and all message bundles against Xerces-J; it found and fixed three
converter bugs (`indexOf(ch, from)` past the end, a `substring` left unconverted, `SymbolTable`
hashing strings differently from `char[]`). The build has 0 warnings; 124 tests pass on net48 and
net8.0.

### Phase 3 — Scanner, entity manager, SAX parser (first end-to-end milestone)
`impl` scanners (XML 1.0 and 1.1), `XMLEntityManager`, `impl.io` readers, `EncodingMap`,
`XMLNamespaceBinder`, non-validating `parsers` configurations, `AbstractSAXParser`/`SAXParser`,
`XMLReader` support. Port the `sax.Counter`/`sax.Writer` samples.
- **Milestone:** SAX-parse `data/personal.xml` with output identical to Java.
- Tests: `impl/io`, SAX-related tests.

**Status: done.** 95 files converted, chosen as the dependency closure (`ClaudeWork/tools/deps.py`)
of `SAXParser`, the two non-validating configurations, the namespace scanners and the DTD datatype
factories: the `impl` scanners, `XMLEntityManager`/`XMLEntityScanner`, `impl.io`, `parsers`
(`AbstractSAXParser`, `SAXParser`, `XMLParser`, `(XML11)NonValidatingConfiguration`, …), and,
because `XMLEntityManager` and the DTD scanner reach them, the passive DTD grammar classes
(`impl.dtd`: `DTDGrammar` + declarations, `impl.dtd.models`), `impl.dv` interfaces, `impl.dv.dtd`
validators, `impl.validation` and the `xs` interfaces. `parsers`/`impl.dv` `ObjectFactory` and
`SecuritySupport` are one hand-written shared copy. The converter learned non-static inner classes,
moved field initializers, override/access rules, abstract interface members, `Reader`/`InputStream`
subclasses (Compat `JavaReader`/`JavaInputStream`), `JavaStack`, iterators and `Map.Entry`;
`fix_compile.py`/`fix_analyzers.py` learned 15 more error/warning shapes (PortingConventions §8).
New Compat: `JavaIO` stream/reader bases and extensions, `URLConnection`/`HttpURLConnection`,
`JavaCharset` (with `System.Text.Encoding.CodePages`), `JavaWriters`, `JavaStack`,
`StringTokenizer`, `JavaRuntime`. Bulk reads follow the .NET end-of-input contract (0, not -1).
Tests: `UTF8ReaderTest` and `UTF16ReaderTest` ported (`CDATABufferingTest` needs the DOM: Phase 5;
the other SAX users are JAXP, DTD or schema tests of later phases). Samples: `sax.Counter`,
`sax.Writer`, `sax.DocumentTracer` (+ `sax.helpers.AttributesImpl`) in
`samples/LiquidTechnologies.Samples`, one executable taking Java's `-Dkey=value` and the sample's
class name. **Milestone met:** until the default `XIncludeAwareParserConfiguration` is ported
(Phase 8), the configuration is selected with
`-Dorg.apache.xerces.xni.parser.XMLParserConfiguration=org.apache.xerces.parsers.XML11NonValidatingConfiguration`;
with it, `DocumentTracer` gives the same SAX event trace as Xerces-J for `data/personal.xml` and for
all 155 XML files under `data/` and `tests/` (the entity-expansion security files `*SP.xml` are left
out: without the security manager they expand without limit, in Java too), and `sax.Writer` output
is byte-identical. `tools/oracle/sax-oracle.sh` (now `sample-oracle.sh`) + `Oracle/SaxTracerOracleTest`
(now `SampleOracleTest`) keep this as a test.
The build has 0 warnings; 288 tests pass on net48 and net8.0.

### Phase 4 — DTD validation
`impl.dtd` + `models`, `impl.dv.dtd`, `impl.validation`, DTD configurations. Tests: `impl/dtd`, DTD
cases in `jaxp`. (Phase 3 already converted the DTD grammar and its declaration classes,
`impl.dtd.models`, `impl.dv.dtd` and `impl.validation`; Phase 4 adds `XMLDTDValidator`,
`XMLDTDProcessor`/`XMLDTDLoader`, `XML11DTDValidator`/`Processor` and the DTD configurations.)

**Status: done.** 16 files converted (`ClaudeWork/tools/phase4.txt`, the dependency closure of the
DTD validators, `XMLDTDLoader`, the DTD configurations and `DTDParser`): `XMLDTDValidator`,
`XMLNSDTDValidator`, `XML11DTDValidator`, `XML11NSDTDValidator`, `XMLDTDProcessor`,
`XML11DTDProcessor`, `XMLDTDLoader`, `DTDGrammarBucket`, `BalancedDTDGrammar`,
`RevalidationHandler`, `XMLNamespaceBinder`, `DTDConfiguration`, `XML11DTDConfiguration`,
`DTDParser`, `XMLGrammarParser`, `XMLGrammarPreparser` (its XML Schema loader is found by class name
once Phase 6 ports it). No hand-fix scripts were needed: the converter learned to compare parameter
types when declaring an abstract class's unimplemented interface members, `ClassLoader` maps to
`object`, `fix_compile.py` qualifies class-qualified interface constants and `fix_analyzers.py`
handles CS0649. Tests: `CachedDTDEntityTest` and `DTDContentModelDepthTest` ported (`new SAXParser()`
selects `XML11DTDConfiguration` until Phase 6). The JAXP tests (`JAXP12Tests`, `JAXPSpecTest`,
`PropertyTest`, `ValidatorDoctypeTest`, `JAXPSecureProcessingTest`) need the `jaxp` package and the
DOM or schema: Phase 5/6/7. The SAX oracle now also compares standard error and has a validating
folder: `DocumentTracer -v` with `XML11DTDConfiguration` gives the same events, warnings and
validation errors as Xerces-J for all 155 files. 448 tests pass on net48 and net8.0.
`DTDContentModelDepthTest` (a 5000-deep content model) takes 20 s in a Release build (9 s in Java;
81 s in Debug), so it is the slowest test.

### Phase 5 — DOM
`org.apache.xerces.dom` (+`events`), deferred DOM, `DOMParser`, DOM L3 LS (`DOMParserImpl`,
`LSParser`), traversal and ranges, `org.apache.xml.serialize` (needed as the `LSSerializer`).
Port the `dom.Counter`/`dom.Writer` samples. Tests: `tests/dom/*`, `org/apache/xerces/dom/*`,
`xml/serialize`.

**Status: done.** The DOM pulls in XML Schema (`DOMParserImpl`/`DOMNormalizer` validate, `CoreDocumentImpl`
uses the `xs` types, `XML11Configuration` creates the schema validator), so Phase 5 converted the
whole dependency closure at once: 265 files (`ClaudeWork/tools/phase5.txt`), including
`impl.dv` + `dv.xs`, `impl.xpath.regex`, `impl.xs` with traversers and identity constraints,
`XML11Configuration` and `org.apache.xml.serialize`. Phase 5 verifies the DOM and serializer;
Phase 6 verifies datatypes, regex and schema. Hand fixes: `phase5/p5_*.py`; raw/generic collection
mixes: `ClaudeWork/tools/raw-generics.txt`. Samples: `dom.Counter`, `dom.Writer` (+
`dom.ParserWrapper`, `dom.wrappers.Xerces`). Until XInclude is ported (Phase 8) the samples and
tests select `XML11Configuration` (the base of the default `XIncludeAwareParserConfiguration`) with
`-Dorg.apache.xerces.xni.parser.XMLParserConfiguration=...`. `dom.Writer` gives byte-identical
output to Xerces-J for all 155 XML files, plain and canonical (`-c`), apart from the platform text
of I/O errors; `Oracle/DomWriter*` + `SampleOracleTest` keep this as a test (`sax-oracle.sh` became
`sample-oracle.sh`). Tests ported: `dom/DTest` (base), `dom/events`, `dom/ids`, `dom/mem`,
`dom/range`, `dom/registry`, `dom/rename`, `dom/util/Assertion`; `org/apache/xerces/dom`
(`DeepNodeListTest`, `ReadOnlyDOMTest`, `range/RangeComparisonTest`, `serialize/*SerializationTest`);
`CDATABufferingTest`; `org/apache/xml/serialize` (`BaseMarkupSerializerTest`,
`CDATASerializationTest`, `DuplicateNamespaceDeclarationsTest`, `HTMLSerializerTest`,
`IgnorableWhitespaceSerializationTest`). Not ported here: `DeepNodeListTest.testGetElementsByNameUpdatesAfterNameChange`
(HTML DOM, out of scope); `dom3/Test` and `DOMNormalizerTest` (schema validation: Phase 6); the
traversal tests, `TreeWalkerFirstChildTest`, `XMLSerializerTest` and `DOMUtilTest` (JAXP: Phase 7);
`serialization/Test`, `SerializeDOMInTest`/`SerializeDOMOutTest` (Java object serialization:
dropped, §4.5 of the conventions). The tests found one library bug, `NodeImpl.toString` printing a
null value as empty instead of `null` (`p5_fix4.py`). The build has 0 warnings; 822 tests pass on
net48 and net8.0 (310 of them the new DOM oracle cases).

### Phase 6 — Datatypes and XML Schema (the largest phase; split into sub-phases)
- 6a: `impl.xpath.regex` (Xerces' own regex engine, ported, **not** `System.Text.RegularExpressions`,
  whose syntax and semantics differ from XSD regex), `impl.dv` + `dv.util` + `dv.xs`, `BigDecimal`,
  `xs.datatypes`. Tests: `dv/xs`, regex tests.
- 6b: `xs` PSVI API, `impl.xs` grammar model, `models`, `util`.
- 6c: `impl.xs.traversers` (`XSDHandler` and friends), `identity` (keys/unique), `opti`
  (`SchemaDOMParser`).
- 6d: Schema validator in the pipeline. Tests: `tests/schema/*`, `idc`, `impl/xs/*`.

**Status: done.** Phase 5 had already converted the datatypes, regex engine and XML Schema code (the
DOM depends on them), so Phase 6 converted only the 9 files left outside that closure
(`ClaudeWork/tools/phase6.txt`): the DV factories `BaseDVFactory`, `FullDVFactory` and
`ExtendedSchemaDVFactoryImpl` (`SchemaGrammar` loads the last by class name), `opti.DefaultText`/
`TextImpl`, `StandardParserConfiguration`, `IntegratedParserConfiguration`, `XMLDocumentParser` and
`CachingParserPool`. The configurations built on `XIncludeAwareParserConfiguration`
(`SecurityConfiguration`, `SecureProcessingConfiguration`, `XMLGrammarCachingConfiguration`,
`SoftReferenceSymbolTableConfiguration`) wait for Phase 8; `DOMASBuilderImpl` is `dom3.as` (out of
scope). No hand fixes were needed; `fix_compile.py` learned to tell the two `TextImpl` classes apart
(`phase6/patch_typesource.py`). Tests ported: `DateDVTest`, `RegexParserDepthTest`,
`RegularExpressionContextTest`, `schema/Test`, the 11 `schema/annotations` tests and `dom/dom3/Test`
(which Phase 5 deferred). Deferred to Phase 7, as they go through JAXP: `DOMNormalizerTest`,
`schema/config/*`, `impl/xs/identity/*` and `XSDAbstractParticleTraverserDepthTest`. The sample
oracle gained `SaxTracerSchema` and `DomWriterSchema` (`-v -s -f` with `XML11Configuration`): the
port gives the same events, DOM output, schema warnings and validation errors as Xerces-J for all
155 files (about 75 of them are validated against a schema; most of the rest report only the
missing declaration). Deeper schema coverage comes from the JAXP tests (Phase 7) and the W3C XML
Schema test suite (Phase 11). The build has 0 warnings; 1225 tests pass on net48 and net8.0.

### Phase 7 — JAXP
`jaxp` (`DocumentBuilderFactoryImpl`, `SAXParserFactoryImpl`), `jaxp.datatype`
(`DurationImpl`, `XMLGregorianCalendarImpl`), `jaxp.validation` (`XMLSchemaFactory`, `Validator`,
`ValidatorHandler`), `stax.events`.
- The StAX validation path is ported against `XmlReader`/`XmlWriter` (see §3).
- Tests: `tests/jaxp`, `jaxp/datatype`, `jaxp/validation`, secure-processing tests (these mutate
  global settings, so they need test isolation as in Java).

**Status: done.** Phase 5 had already converted `jaxp` and `jaxp.datatype` (the DOM and
`XMLGregorianCalendar` code depend on them), so Phase 7 converted the 54 files left
(`ClaudeWork/tools/phase7.txt`): `jaxp.validation` (25) and `stax`/`stax.events` (29). The StAX
code is ported 1:1 against the ported `javax.xml.stream` interfaces; .NET has no StAX parser, so
`StAXSource` validation works only with a caller-supplied `XMLStreamReader`/`XMLEventReader` until
Phase 10 adds an `XmlReader`-backed one. Converter additions (`phase7/patch_*.py`): Java
multi-catch, constants of interfaces that share a short name, package-qualified base classes,
`public` for package-private bases of public classes, an alias for `Attribute`, usings for abstract
interface members, `Collections.EMPTY_*`, the lowercase long suffix. Hand fixes: anonymous classes
(`p7_anon.py`) and three small ones (`p7_fix1.py`). Compat gained `AddSuppressed`/`GetSuppressed`,
`JavaCollections.EMPTY_LIST`/`EMPTY_MAP`/`ToComparer`. Samples: `jaxp.DatatypeAPIUsage`,
`ParserAPIUsage`, `SourceValidator` and `TypeInfoWriter` (output identical to Xerces-J, apart from
`SourceValidator`'s timings; until Phase 8 they need
`-Dorg.apache.xerces.xni.parser.XMLParserConfiguration=org.apache.xerces.parsers.XML11Configuration`).
`InlineSchemaValidator` is not ported: it needs `javax.xml.xpath` (out of scope). The sample oracle
gained `JaxpTypeInfoWriter`. Tests ported: `tests/jaxp` (`JAXP12Tests`, `JAXPSpecTest`,
`PropertyTest`, `ValidatorDoctypeTest`, `JAXPSecureProcessingTest`), `schema/config/*`,
`dom/traversal`, and the JUnit 4 tests deferred from Phases 5 and 6 (`DOMNormalizerTest`,
`TreeWalkerFirstChildTest`, `impl/xs/identity/*`, `XSDAbstractParticleTraverserDepthTest`,
`XMLGregorianCalendarTest`, `SoftReferenceGrammarPoolTest`, `ValidatorNamespaceTest`, `DOMUtilTest`,
`XMLSerializerTest`): 209 tests (Java baseline 201, plus the 8 of `JAXP12Tests`, which `ant test` skips: its name does not match `**/*Test.class`).
Deferred: `JAXPSecureProcessingTest` (38 tests) to Phase 8, as
`SecureProcessingConfiguration` is built on `XIncludeAwareParserConfiguration`; the StAX case of
`ValidatorDoctypeTest` to Phase 10 (needs a StAX parser). `SurrogatePairLengthTest` reads a static
set when `TypeValidator` loads (Ant runs it in its own JVM), so in the shared test run it ignores
itself; it passes when run alone. The build has 0 warnings; 1398 tests pass (40 skipped) on net48
and net8.0.

### Phase 8 — XInclude, XPointer
`xinclude`, `xpointer`. Tests: `tests/xinclude` (byte-for-byte expected outputs, so line-ending
handling matters on Windows). `XMLCatalogResolver` is out of scope.

**Status: done.** 21 files (`ClaudeWork/tools/phase8.txt`): `xinclude` (6), `xpointer` (7), the
configurations built on XInclude (`XIncludeAwareParserConfiguration`, `XIncludeParserConfiguration`,
`XPointerParserConfiguration`, `SecurityConfiguration`, `SecureProcessingConfiguration`,
`XMLGrammarCachingConfiguration`, `SoftReferenceSymbolTableConfiguration`) and
`XML11NamespaceBinder`. The per-package `ObjectFactory`/`SecuritySupport` copies of `dom`,
`xinclude` and `xml.serialize` are covered by the shared hand-written one, which gained the file
helpers `SecureProcessingConfiguration` uses. `new SAXParser()`/`new DOMParser()` and the JAXP
factories now get Java's default `XIncludeAwareParserConfiguration`: the tests' per-fixture
`XML11Configuration` workaround (20 fixtures, the `DefaultParserConfiguration` helper) is removed, and
the samples no longer need `-D…XMLParserConfiguration`. Converter additions (`phase8/patch_*.py`):
`File.separator`, `FilterInputStream`/`FilterReader`/`BufferedInputStream`, `super.read()` in a
stream subclass, `System.getSecurityManager()`, `Boolean.valueOf`; `fix_compile.py` picks the right
overload for CS0122. Hand fixes: the two anonymous XPointer `Scanner` subclasses (`p8_anon.py`),
and in `p8_fix1.py` `java.util.Properties`, `VirtualMachineError`/`ThreadDeath`, the text reader's byte
buffers, `InputStreamReader` and end-of-input loop, the `return` in a `finally` block, and a
`catch` block that reported a fatal error: on .NET that overflowed the stack at the 100-level include
limit, so the error is now reported after the `try` statement. Compat gained `JavaFilterInputStream`,
`JavaBufferedInputStream`, `JavaFilterReader`, `JavaProperties` (the resource-bundle parser is now
`PropertiesParser`), `URLConnection.ContentType`, `OpenStream`, `GetSecurityManager`,
`JavaBoolean.ValueOf` and `StringBuilder.Delete`. Sample `xni.Writer` is ported now (the XInclude
tests drive it; the other xni samples are Phase 9). Tests ported: `xinclude.Test` (41 files),
`MalformedXPointerTest`, `XIncludeCycleTest`, `XPointerIncludeCycleTest` and `XIncludeDepthTest`, 51 tests
as in the Java baseline; `JAXPSecureProcessingTest` (38, deferred from Phase 7) runs and passes. The
sample oracle gained `SaxTracerXInclude` (50 files, identical to Xerces-J). Still skipped: the StAX
case of `ValidatorDoctypeTest` (Phase 10) and `SurrogatePairLengthTest` in the shared run (passes
alone). The build has 0 warnings; 1537 tests pass (2 skipped) on net48 and net8.0.

### Phase 9 — Remaining samples
The remaining samples and the thread stress test (`thread.Test`). HTML/WML DOM, `dom3.as` and
`XMLCatalogResolver` are out of scope (see §8).

**Status: done.** 25 more
samples through `samples.sh` (lists `samples-dom/xni/simpletype/socket/xs.txt`): `dom.DOM3`,
`DOMAddLines`, `DOMGenerate`, `ElementPrinter`, `GetElementsByTagName`, `traversal.NameNodeFilter`;
`simpletype.DatatypeInterfaceUsage`, `SimpleTypeUsage`; `socket.DelayedInput`, `KeepSocketOpen`,
`io.WrappedInputStream`, `io.WrappedOutputStream`; `xni.Counter`, `DocumentTracer`, `PSVIWriter`,
`PassThroughFilter`, `UpperCaseFilter`, `XMLGrammarBuilder` and `xni.parser.*` (the CSV, PSVI and
non-validating configurations and parsers, registered for `-p` by Java class name); `xs.QueryXS`.
`samples.sh` now converts with an index that includes the samples, so overrides of sample base
classes and the `ParserWrapper.getDocumentInfo()` collision come out right without hand fixes.
Converter: `FilterOutputStream`, `DataInputStream`/`DataOutputStream`, `ServerSocket`/`Socket`,
`Runnable` and `in.read()` in a stream subclass (`phase9/patch_socketio.py`); `fix_compile.py`
handles CS0507 and `fix_analyzers.py` `IndexOf(char)`. Compat gained `JavaOutputStream`,
`JavaFilterOutputStream`, `JavaDataInputStream`, `JavaDataOutputStream`, `JavaServerSocket`,
`JavaSocket` and `JavaRunnable`. Every deterministic sample gives Java's output byte for byte (the
socket samples differ only in timings and the end-of-input result, 0 for Java's -1); nine new
sample-oracle folders keep them that way, including `xni.DocumentTracer` over the 155 `SaxTracer`
files. `thread.Test` is ported with an NUnit wrapper (`ThreadStressTest`) running `build.xml`'s two
invocations (20 threads, 10 s, DOM and SAX); `System.exit` and the never-ending worker threads are
replaced by a returned status and a stop flag. The build has 0 warnings; 1712 tests pass (2 skipped,
as in Phase 8) on net48 and net8.0.

Left out (decided 2026-12-04):
- the Swing samples `ui.*` (`TreeViewer`, `DOMTree`, `DOMTreeFull`, `TreeView`, `DefaultImages`,
  `DOMParserSaveEncoding`) and `dom.traversal.IteratorView` / `TreeWalkerView`: Swing is outside
  the scope of the port;
- `jaxp.InlineSchemaValidator`: it selects the schemas with `javax.xml.xpath`, which Java gets
  from the JDK (Xalan), not Xerces; the port has no XPath API or engine.

### Phase 10 — .NET integration (non-1:1 additions)
- `XmlReader` source for the validator and schema loading, `XmlResolver` adapter
- `XmlDocument` ↔ Xerces DOM conversion
- optional `XmlReader` facade over the Xerces pipeline
- NuGet packaging

**Status: done.** Decisions (2026-12-04): build the `XmlReader` facade; ship one NuGet package with
all four assemblies; `XMLInputFactory.NewInstance()` falls back to an `XmlReader`-backed StAX factory.
All of it is hand-written in `src/LiquidTechnologies.Xerces.SystemXml` (namespace
`LiquidTechnologies.Xerces.SystemXml`), outside the converter pipeline:
- **StAX** (`.Stax`): `XmlReaderInputFactory` (`XmlReaderStreamReader`, `StreamEventReader`,
  filtered readers; properties `isCoalescing`, `supportDTD`, `isSupportingExternalEntities`,
  `resolver`, `reporter`, `allocator`; `XmlReader` is always namespace aware, never validating) and
  `XmlWriterOutputFactory` (`XmlWriterStreamWriter`, `StreamEventWriter`; `isRepairingNamespaces`).
  The Apis `XMLInputFactory`/`XMLOutputFactory` fall back to them instead of Woodstox (PORT notes on
  `DEFAULT_FACTORY`), and `JavaClass` searches the SystemXml assembly. `XmlReaderSource` is a
  `StAXSource` over a caller's `XmlReader`, for `Validator.Validate` and schema loading.
  `ValidatorDoctypeTest`'s StAX case now runs.
- **Resolvers**: `XmlResolverEntityResolver` (an `XmlResolver` as Xerces `XMLEntityResolver` and
  `LSResourceResolver`) and `EntityResolverXmlResolver` (a Xerces resolver as `XmlResolver`).
- **DOM**: `XmlDocumentConverter` copies `XmlDocument` ↔ Xerces DOM (namespaces, doctype with its
  entities and notations, XML declaration). A Xerces element keeps attributes in name order.
- **`XercesXmlReader`**: an `XmlReader` over `XMLPullParserConfiguration.Parse(false)` (XNI events
  queued as nodes), with DTD/XML Schema validation (`XercesXmlReaderSettings`: a compiled `Schema`,
  schema location hints, external locations, resolvers, features and properties), XInclude,
  `ValidationEventHandler` (or `XmlSchemaValidationException`) and PSVI (`ElementPsvi`,
  `AttributePsvi`). Its node stream is tested against `System.Xml`'s own reader. Differences:
  no whitespace nodes outside the document element and no internal-subset value (XNI does not report
  them); the XML declaration value is rebuilt with double quotes.
- **Package**: `src/LiquidTechnologies.Xerces.Package` packs `LiquidTechnologies.Xerces` with the
  four assemblies and their XML documentation in `lib/netstandard2.0`, the licenses and `PACKAGE.md`;
  no other project is packable. XML documentation is generated with the doc-comment warnings of the
  ported Javadoc suppressed (malformed comments are left out).

Library bug found by the facade tests: `ValidatedInfo.stringValue()` printed a boolean actual value as
`True`, so a schema `default='true'` failed to load (`phase5/p5_fix5.py`, `JavaString.ValueOf`).
The build has 0 warnings; 1767 tests pass (1 skipped: `SurrogatePairLengthTest` in the shared run) on
net48 and net8.0.

### Phase 11 — Conformance (optional)
W3C XML Conformance suite and the W3C XSTS schema suite (`get-conftests`/`run-conftests` targets
download these), run against both Java and .NET to compare.

**Status: done.** The suites are `xmlts20130923.tar.gz` (XML 1.0/1.1 conformance, 2,585 tests) and
`xsts-2007-06-20.tar.gz` (XSTS 2006-11-06, 39,420 schema and instance tests), from www.w3.org; they
are not in the repository (unpacked locally in `ClaudeWork\conformance`). The comparison is for
parity with Xerces-J, not for conformance: Xerces-J's own results, right or wrong, are the oracle.
- `tools/oracle/ConformanceOracle.java` runs both suites through Xerces-J and writes
  `tests/…/Oracle/Conformance/xmlconf.txt` (each test parsed with `SAXParser` non-validating, with
  a hash of the SAX event stream, and validating) and `xsts.txt` (`XMLSchemaFactory` and
  `Validator`), one line per test: error and fatal-error counts and the first message of each.
- `Conformance/ConformanceTest` does the same in .NET and compares line by line (report:
  `conformance-<suite>.diff.txt`, .NET exception traces in `conformance-<suite>.exceptions.txt`).
  It is `[Explicit]` and needs `XERCES_CONFORMANCE_DIR`; about a minute per framework. Four XSTS
  instance tests with `maxOccurs` in the millions exhaust the Java stack/heap (`crash` in the
  oracle); .NET skips them, because a .NET stack overflow ends the process. The .NET side runs on a
  512 MB-stack thread.
- Result: every test matches Xerces-J on net48 and net8.0.

Bugs found and fixed (the first run had 3 XML and 23 XSTS differences):
- `ComplexTypeRecoverableError()` without a message: Java's `getMessage()` is null, .NET's
  `Message` is not, and was used as a message key (`MissingResourceException`; 17 XSTS tests).
  `phase5/p5_fix6.py`.
- `ListDV.ListData.toString()` printed boolean items as `True` (fixed/default value constraints
  of boolean lists failed). `phase5/p5_fix6.py`, `JavaString.ValueOf`.
- `new URL(s)` became `new Uri(s)`, whose `UriFormatException` is not an `IOException`, so an
  unusable `schemaLocation` escaped instead of being a warning. Converter rule
  (`phase11/patch_url.py`): `JavaUrl.NewUrl(s)`, throwing Compat `MalformedURLException : IOException`.
- Compat `URLConnection`: a `file:` directory reads as its sorted name listing (Java's
  `FileURLConnection`), and access denied is a `FileNotFoundException`.
- `HashMap` iteration order reached the error messages: which undeclared notation
  (`XMLDTDProcessor`, `phase4/p4_fix1.py`) or missing ID (`ValidationState.checkIDRefID`,
  `phase3/p3_fix3.py`) is reported first. New Compat `JavaHashMap`, a `Hashtable` that enumerates in
  Java `HashMap` order (String/boxed keys use Java's hash codes). Elsewhere, `HashMap` iteration
  order does not reach output: the other iterated maps hold features, properties, HTTP headers or
  identity-hashed keys.

1770 tests pass (1 skipped: `SurrogatePairLengthTest` in the shared run) on net48 and net8.0, plus the
two explicit conformance tests.

### Dependencies
0 → 1 → 2 → 3 → (4, 5 in parallel) → 6 → 7 → 8 → 9 / 10 / 11.
Phases 4 and 5 can overlap, as can 6a and 5.

## 6a. XPath 2.0 engine (2026-12-04 to 2026-12-05)

XML Schema 1.1 in Xerces-J needs an XPath 2.0 engine (assertions, conditional type alternatives):
the Eclipse PsychoPath processor as maintained at github.com/xercesj/xpath20 (commit `be006f92`).
It is ported with the same converter, hand-fix and Java-oracle method as Xerces, into this
repository, and compiles into `LiquidTechnologies.Xerces` (EPL 1.0; see the README's licence
section). Its regex package (Oracle JDK code) is not ported: `XPath2/Processor/Regex` is hand-written
over .NET `Regex` with the same classes.

| Phase | Contents | Commit |
|---|---|---|
| A | converter and tools moved into `tools/port` (per-library config); `XPath2/` folder, empty test project | `e513efc3` |
| B | Java oracle of the engine's 8,356 tests (`tools/oracle/xpath2`, [XPath2JavaBaseline.md](XPath2JavaBaseline.md)); XQTS data in the test project | `7dd7869c6` |
| C | CUP runtime (`JavaCup/`), Compat additions, the hand-written regex (matches the Java package on 81,829 cases) | `14c3c44fa` |
| D | engine core: API, AST, generated parser, static checker, evaluator, types | `723680d88` |
| E | function library; function oracle (1,010 expressions) | `821a7454c` |
| F | the engine's tests converted (`tools/port/xpath2/tests.sh`) and compared with the Java oracle test by test | `402e149f2` |
| G | the differences fixed: 8,344 of 8,345 tests match Java ([XPath2DotNetBaseline.md](XPath2DotNetBaseline.md)) | `62731fad4` |
| H | the `xpath2client` sample, packaging (EPL and CUP licence files, `Apache-2.0 AND EPL-1.0`), docs | |

Next: XML Schema 1.1 Xerces (the xml-schema-1.1-dev branch), in a separate plan.

## 6b. XML Schema 1.1 (2026-12-05 to 2026-12-06)

Xerces-J's XML Schema 1.1 support lives on its `xml-schema-1.1-dev` branch, which predates 2.12.3.
The branch was merged into Xerces-J main in Java first (branch `xsd11-merge`, pushed here as `xerces-j/xsd11-merge`; resolutions in
[Xsd11Merge.md](Xsd11Merge.md)), built with 1.1 switched on as the upstream schema11 jar is, and
the port regenerated from the merged tree. One assembly has both languages; XSD 1.0 stays the
default. Java results: [Xsd11JavaBaseline.md](Xsd11JavaBaseline.md); .NET results:
[Xsd11DotNetBaseline.md](Xsd11DotNetBaseline.md).

| Phase | Contents | Commit |
|---|---|---|
| 1 | the Java merge (`12a1d2950`; `97936a066` in Phase 7), Java builds and oracles | (xerces-j) |
| 2 | the port regenerated from the merged tree: 55 new files, the 1.1 hand fixes (`tools/port/xerces/xsd11`) | `f21d0272f` |
| 3 | every existing test matches Java again on the merged build | `38a79c8e9` |
| 4 | the 371 JUnit 1.1 tests converted (`tools/port/xerces/xsd11tests.sh`, `tests/.../Xsd11`) | `2e39defba` |
| 5 | the W3C XML Schema 1.1 suite (18,350 tests) matches Xerces-J (`Conformance/Xsd11SuiteTest`) | `d239f3a1e` |
| 6 | Java/.NET text differences fixed; [Xsd11DotNetBaseline.md](Xsd11DotNetBaseline.md) | `065c99e72` |
| 7 | the `xs.XSSerializer` sample and 1.1 sample oracles, `SchemaFactory` lookup of `…/v1.1`, `XercesXmlReaderSettings.SchemaVersion`, package and docs | |

## 7. Main risks

1. **Schema phase size and coupling.** `XSDHandler` alone is about 4k lines and touches DOM,
   datatypes, grammar and parser configuration. It cannot be tested until most of phases 3–5 work.
2. **Byte-for-byte expectations.** Serializer, XInclude outputs and error messages are compared
   literally. Number formatting, line endings and message formatting must match Java exactly.
3. **`BigDecimal` and Java `double` formatting fidelity** for canonical datatype values.
4. **Global mutable configuration** (system properties) in tests. .NET test runners run tests in
   parallel by default, so it must be disabled or isolated for those fixtures.
5. **Encodings on .NET Core.** Register `CodePagesEncodingProvider`. Java and .NET encoding names
   differ, and `EncodingMap` covers this.
6. **Upstream drift.** Upstream is still active (commits in Nov 2026). A strict 1:1 structure with
   matching file names keeps future upstream fixes easy to apply.

## 8. Decisions (2026-12-03)

| # | Question | Decision |
|---|---|---|
| 1 | Parser front end | **Port the Xerces scanner 1:1.** `XmlReader` is used where Java uses StAX (validator source, schema loading). |
| 2 | Naming | **PascalCase + properties.** See the rules below. |
| 3 | Optional scope | **In:** all samples except the Swing samples and `jaxp.InlineSchemaValidator`, W3C conformance suites (Phase 11). **Out:** HTML DOM + WML DOM, `dom3.as`, `XMLCatalogResolver`, Swing samples, `jaxp.InlineSchemaValidator`. |
| 4 | Test framework | **NUnit.** |

### Effects of the scope decision
- **Out:** `org.apache.html.dom`, `org.apache.wml.*` and `tests/org/apache/html/dom`.
  `org.apache.xml.serialize.HTMLSerializer`/`XHTMLSerializer` **stay**: they are serializers, not
  the HTML DOM, and `HTMLSerializerTest` covers them. `OutputFormat` checks
  `instanceof HTMLDocument`, so `LiquidTechnologies.Xerces.Apis` keeps the single `org.w3c.dom.html.HTMLDocument`
  interface. The rest of `org.w3c.dom.html` is skipped. `ClassLoaderUtil`'s html/wml prefixes
  are dropped.
- **Out:** `dom3.as` also removes `dom/ASDOMImplementationImpl`, `dom/ASModelImpl` and
  `parsers/DOMASBuilderImpl`. No tests use them.
- **Out:** `XMLCatalogResolver`. No tests or samples use it, so `xml-commons-resolver` is not
  needed.
- Phase 9 is reduced to the remaining samples and `thread.Test`.
- **Out (decided in Phase 9):** the Swing samples (`ui.*`, `dom.traversal.IteratorView`/
  `TreeWalkerView`), and `jaxp.InlineSchemaValidator`, which needs `javax.xml.xpath` (provided by
  the JDK, not Xerces).

### Property-mapping rules (decision 2)
- `T getX()` / `boolean isX()` with no parameters becomes a property `X`. A matching
  `void setX(T)` becomes its setter. Interfaces declare `{ get; }` or `{ get; set; }` to match.
- These stay methods:
  - getters with parameters (`getAttribute(name)` → `GetAttribute(name)`)
  - getters that do significant work or are clearly actions (`getElementsByTagName`, `getFeature(name)`)
  - setters with no getter, or whose type differs from the getter's
- Everything else is PascalCase (`appendChild` → `AppendChild`). Fields keep their Java names
  (`fSymbolTable`) to keep the diff with upstream readable.
- Clashes to resolve case by case, recorded in the conventions doc:
  - a property with the same name as its enclosing type (C# error CS0542, e.g. `Text`/`Entity`/`Notation` patterns)
  - a property with the same name as a nested type or constant
  - Java overloads `getX()` and `getX(int)` (property + method `GetX(int)`)
  - getters whose visibility differs from their setter's
- `toString`/`equals`/`hashCode` map to `ToString`/`Equals`/`GetHashCode`.

### Further decisions (2026-12-03)

| # | Question | Decision |
|---|---|---|
| 5 | Repo layout | .NET solution at the repo root; Java copied to `ClaudeWork\xerces-j` and deleted from the repo (§5). |
| 6 | Target frameworks | Libraries `netstandard2.0`; tests and samples `net48;net8.0`. |
| 7 | Namespaces | `org.apache` → `LiquidTechnologies`; other packages prefixed with `LiquidTechnologies.Xerces.Apis`; PascalCase segments (§5). |
| 8 | Java serialization | Dropped. Only the `[Serializable]` attribute is kept. |
