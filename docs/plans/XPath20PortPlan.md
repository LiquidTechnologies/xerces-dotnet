# XPath 2.0 engine port: scope assessment and plan

> Kept as a record of how the port was done. It was a working document, so its "Phase N was done" notes and its `ClaudeWork` paths describe the time they were written; the current state is in the docs it links to.

Status: agreed 2026-12-04, revised the same day to a single repository; work not started.

Decisions (user, 2026-12-04):
- **Single repository (revision):** the engine is ported into `xerces-dotnet`, not into a separate
  `xerces-xpath20-dotnet` repo, and there is no `xerces-dotnet-common` repo: Compat and Apis stay
  in `xerces-dotnet`. This replaces the earlier common-repo and sibling-folder decisions.
- **One assembly (revision; licensing is not an issue, so structure on technical grounds):** the
  engine is compiled into `LiquidTechnologies.Xerces` from the start, its sources in their own folder
  `src/LiquidTechnologies.Xerces/XPath2` (namespace `LiquidTechnologies.XPath2.*`, so the namespace
  still mirrors the Java packages). This removes the XSD 1.1 cycle (§3.2) with no seams and no later
  restructuring, and the package keeps its four assemblies. The engine has its own test project,
  `tests/LiquidTechnologies.XPath2.Tests`, so its 8,444 tests run apart from the Xerces suite.
- 1:1 class mapping with the Java, to keep the two in sync (converter + hand-fix scripts + oracles).
- Regex (§3.1): rewrite `Pattern`/`Matcher`/… over .NET `Regex` with the same public shape; the
  Oracle JDK copy is not ported.
- Namespaces: `org.eclipse.wst.xml.xpath2` → `LiquidTechnologies.XPath2` (then Pascal-case each
  segment, e.g. `LiquidTechnologies.XPath2.Processor.Internal.Types`); `java_cup.runtime` →
  `LiquidTechnologies.JavaCup.Runtime`. Both compile into `LiquidTechnologies.Xerces`.
- The converter tooling (still kept from the common-repo decision) moves into the repo, versioned:
  `xerces-dotnet/tools/port` (j2cs.py, fix_compile.py, fix_analyzers.py, edit.py, pipeline), with a
  per-library config (Java source root, package → namespace map, file lists) and each library's
  hand-fix scripts beside it.
- Superseded: `xerces-dotnet-common`, sibling-folder references, and renaming Compat to
  `LiquidTechnologies.Compat` (no longer needed; can still be done later as a cleanup).

Goal: port the Xerces XPath 2.0 engine (https://github.com/xercesj/xpath20, the Eclipse
"PsychoPath" processor) to C# inside `xerces-dotnet`. This is the prerequisite for porting
Xerces-J's XML Schema 1.1 support (branch `xml-schema-1.1-dev`).

Principle (user, 2026-12-04): **a 1:1 class mapping between Java and C#**, so later changes to the
Java code can be carried over with little rework. Same approach as `xerces-dotnet`: the j2cs
converter, hand-fix scripts that replay over its output, and Java oracles for behaviour parity.

---

## 1. What is in the xpath20 repository

| Folder | Content | Size | Port? |
|---|---|---|---|
| `webtools.sourceediting.xpath/bundles/org.eclipse.wst.xml.xpath2.processor` | the engine | 344 Java files, 59,400 lines | **yes** |
| ↳ `src/.../processor` (API) | `Evaluator`, `DynamicContext`, `ResultSequence`, `XPathParser`… | 21 files | yes |
| ↳ `internal`, `internal/ast` | parser driver, static checker, normaliser, evaluator, AST | 39 + 63 files | yes |
| ↳ `internal/XPathCup.java`, `XPathFlex.java` | **generated** parser (CUP 0.10k) and lexer (JFlex) | 6,859 + 1,316 lines | yes, as generated Java (see §3.6) |
| ↳ `internal/function` | XPath 2.0 functions and operators | 143 files | yes |
| ↳ `internal/types` | the XDM/XML Schema type system | 59 + 1 files | yes |
| ↳ `internal/utils`, `function`, `ast` | helpers | 11 files | yes |
| ↳ `regex` | **a copy of Oracle JDK `java.util.regex`**, adapted for XPath regex | 6 files, 7,400 lines | **decision needed** (§3.1) |
| ↳ `grammars/xpath.cup`, `xpath.lex` | grammar sources of the generated parser | — | reference only |
| `webtools.sourceediting.xpath.tests/.../org.eclipse.wst.xml.xpath2.processor.tests` | JUnit 3 tests | 251 Java files, 317,800 lines, **8,444 tests** | yes |
| ↳ `test/` | hand-written tests and harness (`AbstractPsychoPathTest`) | 17 files | yes (harness adapted) |
| ↳ `testsuite/` | tests **generated** from the W3C XQTS catalogue, one method per test case | 233 files | yes (mechanical) |
| `webtools.sourceediting.xpath.tests_master/tests/org.w3c.xqts.testsuite` | the W3C test data (queries, sources, expected results) | 28,000 files, 79 MB | data, used as is |
| `webtools.sourceediting.xpath.tests_master/tests/org.eclipse...tests` | an older/newer copy of the test Java (README: the Java comes from `tests/`, the data from `tests_master`) | 256 files | no (reference) |
| `xpath2client` | a small client sample | 2 files | yes (sample) |
| `org.apache.xerces` | Eclipse plug-in wrapper around `xercesImpl.jar` | 1 file | no |
| `*/lib/*.jar` | `xercesImpl` 2.12.1-xml-schema-1.1, `xml-apis`, `cupv10k-runtime`, `icu4j`, `xmlunit-1.2`, the engine jar | 9 jars | no (see §3.3–3.5) |

For scale: the engine is about 30% of the Xerces library port (59K Java lines against Xerces'
~200K C# lines); the generated tests are large but mechanical.

## 2. External dependencies of the engine

| Dependency | Used for | Plan |
|---|---|---|
| **Xerces** (`org.apache.xerces.xs`, `impl.dv`, `util.XMLChar`, `Base64`/`HexBin`, `dom.PSVI*NSImpl`, `ValidationState`) | PSVI type information, simple-type validation, DOM | reference the `xerces-dotnet` port. I compiled the Java engine against our Xerces-J 2.12.3 build: **the only missing API is `TypeValidatorHelper`** (an XSD 1.1-branch class, used once in `XPath20TypeHelper`). See §3.2 |
| `java.util` collections (raw types, `Iterator`, `ListIterator`, `TreeSet` with comparator, `Hashtable`, `Stack`) | everywhere | Compat (as Xerces); add `TreeSet` |
| `java.math` `BigInteger`/`BigDecimal` | numeric types | Compat (exists) |
| `java.util` `Calendar`/`GregorianCalendar`/`TimeZone`, `javax.xml.datatype` `Duration`/`XMLGregorianCalendar`/`DatatypeFactory` | date/time types | Compat + Apis + Xerces `jaxp.datatype` (all exist) |
| `java.text.DecimalFormat` (subclassed by `XPathDecimalFormat`), `DecimalFormatSymbols`, `FieldPosition` | canonical number output | **new Compat class**; output must match Java exactly or thousands of tests differ |
| `java.text.Normalizer`, ICU4J `Normalizer`, `UCharacter`, `UTF16` (3 files) | `fn:normalize-unicode`, code points | `string.Normalize` and `char` surrogate APIs; small Compat shims keeping the call shapes |
| `java_cup.runtime` (`Symbol`, `Scanner`, `lr_parser`, `virtual_parse_stack`) | runtime of the generated parser | port the 4 classes (permissive CUP licence). The repo has only the compiled jar: the CUP 0.10k runtime **source must be downloaded** (needs your OK) |
| `java.lang.reflect` (`FsEq`, `FsPlus`: `type.getMethod("eq", …)`) | operator dispatch by Java method name | the names are Pascal-cased by the port, so map names as `JavaReflection` does in the Xerces tests (hand fix) |
| `org.eclipse.core.runtime.Plugin` (`XPath2Plugin`) | OSGi activator | not ported |

## 3. Issues foreseen

### 3.1 The bundled regex is Oracle JDK source
`processor/regex/Pattern.java`, `Matcher.java` and friends are copies of `java.util.regex` from the
Oracle JDK, headed **"ORACLE PROPRIETARY/CONFIDENTIAL. Use is subject to license terms."** They were
added in December 2021 for XPath regex compliance, and use JDK internals (`sun.text.Normalizer`,
`sun.security.action`). A 1:1 port would copy that code into a Liquid Technologies repository.
Options:
1. Hand-write `Pattern`/`Matcher`/`PatternSyntaxException`/`MatchResult` with the same public
   shape over .NET `Regex` (XPath regex → .NET regex translation, flags `s m i x`), so the
   callers (`FnMatches`, `FnReplace`, `FnTokenize`, `AbstractRegExFunction`) still convert 1:1.
   **Recommended.** Differences show up in the regex tests and are fixed there.
2. Port the Oracle files 1:1 anyway (your legal call).
3. Use Xerces' own `RegularExpression` (Apache licence, XML Schema regex), extended for XPath.

### 3.2 Xerces version mismatch and the XSD 1.1 circular dependency
- The engine was built against **xercesImpl 2.12.1-xml-schema-1.1**; `xerces-dotnet` is
  **2.12.3 (XSD 1.0)**. Against 2.12.3 only `XPath20TypeHelper.isValueValidForSimpleType` fails
  (`ValidationState.setTypeValidatorHelper(TypeValidatorHelper.getInstance(1.1))`). Plan: a hand fix
  with a `PORT` note that skips that call until the XSD 1.1 Xerces exists; the Java oracle is built
  with the same change, so the comparison stays like for like (a second Java run against the
  bundled 1.1 jar shows what the change costs).
- **Circular dependency (for the later XSD 1.1 phase):** Java XSD 1.1 Xerces imports the engine in 8
  files (`AbstractXPath2EngineImpl`, `XMLAssertXPath2EngineImpl`, `XSDTypeAlternativeTraverser`,
  `alternative/Test`, `assertion/XSAssertImpl`, `XSAssertionXPath2Value(Impl)`, `XS11TypeHelper`),
  and the engine imports Xerces in ~20. Java jars may depend on each other; .NET assemblies cannot.
  **Resolved by the one-assembly decision:** the engine is compiled into `LiquidTechnologies.Xerces`,
  so the mutual references are ordinary references inside one assembly (no seams, strict 1:1).
  Nothing is lost by this: the engine cannot be used without Xerces anyway.
- **The XSD 1.1 branch is older than 2.12.3.** Of its 766 source files, 55 are new (assertions,
  type alternatives, open content, override, `XMLSchema11Factory`, SCD, `XPath20` for CTA…), 2 were
  removed and **all 506 shared files differ** from 2.12.3 (the branch predates 2.12.3's Javadoc and
  fix updates, as well as carrying the 1.1 changes). Porting XSD 1.1 will need a decision on the base:
  port the branch as is, or three-way merge it onto 2.12.3. Out of scope for this plan; noted so it
  isn't a surprise.

### 3.3 Tests depend on Eclipse/OSGi and XMLUnit
`AbstractPsychoPathTest` extends XMLUnit 1.2's `XMLTestCase` and reads files through an OSGi
`Bundle` (`bundle.getEntry(path)`); `TestWTPDOMXPath2` needs the Eclipse WTP DOM.
- Java baseline: run the tests outside Eclipse with tiny stand-in `Bundle`/`Platform` classes on the
  class path that resolve paths under the XQTS folder (no edits to the test sources).
- C#: the same stand-ins, hand-written, in the test project; XMLUnit calls mapped to a small shim
  (or XMLUnit.NET, Apache licence) after checking which assertions are used.
- `TestWTPDOMXPath2` (WTP DOM): out of scope, like the Swing samples were.

### 3.4 Licences
The engine and tests are **EPL-1.0** (file headers; the repo `LICENSE` is EPL-2.0), not Apache.
Ported files keep their EPL headers, the engine folder carries the EPL licence file and the README
says which parts are EPL. Combining them in one assembly is not an issue (user, 2026-12-04). CUP runtime: permissive (notice must be kept). ICU4J: not ported.
XQTS data: W3C licence, used as is.

### 3.5 Source encoding and generated code
- Some engine sources are Windows-1252, not UTF-8 (`FsEq.java`, `LiteralUtils.java`): the converter
  must read them as such.
- `XPathCup.java`/`XPathFlex.java` are generator output with packed tables in string literals and
  CUP action code. They are converted like any other file (1:1); if the grammar ever changes, the
  Java is regenerated with CUP/JFlex and converted again. Note `grammars/generated/XPathFlex.java`
  differs from `src/.../XPathFlex.java`: the `src` copy is the one compiled.

### 3.6 Behaviour parity hot spots (from the Xerces port)
- number formatting (`DecimalFormat`, `Double.toString`; Compat already has Java's `FloatingDecimal`)
- `Boolean.toString`/string concatenation of objects ("True" vs "true"), `HashMap` iteration order
  (Compat `JavaHashMap`), Java `String.hashCode`
- `Calendar`/`TimeZone` arithmetic in the date/duration functions
- collation (`Collator`; default code-point collation)


## 4. Repository layout (single repo)

Everything goes into `xerces-dotnet`; existing projects are reused rather than moved.

| Item | Where |
|---|---|
| the engine | `src/LiquidTechnologies.Xerces/XPath2` (namespace `LiquidTechnologies.XPath2.*`, EPL; the folder carries the EPL licence file), compiled into `LiquidTechnologies.Xerces` |
| CUP runtime | `src/LiquidTechnologies.Xerces/JavaCup/Runtime` (namespace `LiquidTechnologies.JavaCup.Runtime`, CUP notice kept) |
| the regex rewrite | `src/LiquidTechnologies.Xerces/XPath2/Processor/Regex` (hand-written, PORT-HANDWRITTEN) |
| engine tests | `tests/LiquidTechnologies.XPath2.Tests` (NUnit, net48;net8.0): hand-written `test/` fixtures, the generated XQTS fixtures, the OSGi `Bundle`/`Platform` stand-ins and the Java oracle comparison |
| client sample | `samples/LiquidTechnologies.Samples` (as the Xerces samples) or its own small project |
| Compat additions (`DecimalFormat`, `TreeSet`, normaliser/code-point shims) | `src/LiquidTechnologies.Xerces.Compat`, with tests in the existing Compat fixtures |
| converter and tools | **move** from `D:\XercesWork\ClaudeWork\tools` (unversioned today) to `tools/port`, with a per-library config (Java source root, package → namespace map, file lists, index); hand-fix scripts in `tools/port/xerces/phaseN` and `tools/port/xpath2/phaseN` |
| Java reference sources | `ClaudeWork\xpath20-j` (a copy of the fork's Java, like `ClaudeWork\xerces-j`), with its source commit recorded |
| Java oracle | `tools/oracle/XPath2Oracle` (runs the Java tests outside Eclipse and writes the per-test results) |
| XQTS test data (28,000 files, 79 MB) | **in the repo** (user, 2026-12-04): `tests/LiquidTechnologies.XPath2.Tests/TestFiles/XQTS` (from `tests_master/tests/org.w3c.xqts.testsuite`), marked `-text` in `.gitattributes` like the Xerces `TestFiles`, because the tests compare expected results literally. Copied in Phase B, so the Java oracle and the .NET tests read the same files |
| docs | `docs/PortPlan.md` gains the XPath 2.0 phases; `docs/PortingConventions.md` gains the engine's mapping rules; README lists the new projects and which parts are EPL |

The `xerces-xpath20-dotnet` and `xerces-dotnet-common` forks are not used for code. The xpath20
fork can stay as the upstream-tracking copy of the Java (and possibly the XQTS data).

## 5. Phases

Each phase ends with a build at 0 warnings, the tests green, docs updated and a commit when you ask.

**Phase A — Repository preparation.** Move the converter tooling into `tools/port` with the
per-library config, and prove it by regenerating Xerces from there: the output must be identical to
what is committed (1,770 tests, conformance suites and sample oracles unchanged). Copy the xpath20
Java to `ClaudeWork\xpath20-j`. Add the `XPath2` source folder and the empty
`LiquidTechnologies.XPath2.Tests` project to `Xerces.slnx`.

**Status: done (2026-12-04).** Tooling in `tools/port` (`portenv.py` locations, `xerces/` config, `xerces/pipeline.sh` and `xerces/samples.sh`, README). Regenerating the library and the samples from there leaves `src/` and `samples/` byte-identical to the commit; 1,770 passed / 1 skipped on net48 and net8.0. xpath20 be006f92 exported to `ClaudeWork\xpath20-j` (`SOURCE.txt`). `XPath2/` holds the EPL licence (upstream LICENSE is EPL 2.0; source headers cite EPL 1.0), about.html and a README; the empty test project is in the solution. `.gitattributes`: XQTS folder `-text`, `*.sh` LF.

**Phase B — Java baseline.** Copy the XQTS data into the test project (byte-identical, `-text`).
Build the Java engine and tests outside Eclipse (stand-ins of §3.3), reading that copy, twice: against the bundled 1.1 jar and against our 2.12.3 build with the §3.2 change. Record the
per-test results (pass/fail and the actual result string) as the oracle, and report how the two
Java runs differ.

**Status: done (2026-12-04).** `tools/oracle/xpath2/xpath2-oracle.sh <variant>` (OSGi stand-ins +
`XPath2Oracle.java`) writes `tests/LiquidTechnologies.XPath2.Tests/Oracle/Java-<variant>.txt`;
results in `docs/XPath2JavaBaseline.md`. 8,356 tests (TestWTPDOMXPath2's 73 left out). Against
2.12.3: 8,213 pass, 142 fail, 1 error; against the 1.1 jar: 8,214 / 142 / 0. The only difference is
`TestBugs.testBugFnSumOnDurationTypes` (needs XMLSchema11Factory); the TypeValidatorHelper removal
changes nothing. Data: TestFiles/XQTS (ExpectedTestResults, Queries, TestSources, XQTSCatalog.xml/.xsd,
about.html; catalogue HTML/reporting not copied) and TestFiles/ProcessorTests (bugTestFiles, note.xml).
Locale en-US, TZ UTC; methods run in name order; Cp1252 sources (FsEq, LiteralUtils, TestBugs). The
oracle build patches two JDK 8 internals in the Oracle regex copy (JDK 25 only installed).

**Phase C — Foundations.** CUP runtime (4 classes; source download needs your OK), Compat additions
(`DecimalFormat`, `TreeSet`, normaliser/code-point shims, reflection name mapping), the converter
config for the engine's packages, and the regex rewrite over .NET `Regex` (§3.1).

**Status: done (2026-12-04), committed 14c3c44fa.**
- CUP 0.10k runtime (`ClaudeWork/cup-j`, Maven Central sources jar) converted by
  `tools/port/xpath2/pipeline.sh` into `src/LiquidTechnologies.Xerces/JavaCup` with no hand fixes.
  The licence and README are in that folder.
- Compat: `DecimalFormat`, `TreeSet`, `JavaUri` and the ICU shims, with JDK 25 oracle tests
  (`Oracle/decimalformat.txt`, `Oracle/jdk-uri.txt`).
- Regex rewrite in `XPath2/Processor/Regex`. `RegexOracleTest` matches the Java package on all
  81,829 cases (`tools/oracle/xpath2/regex-oracle.sh`). This includes Java's look-behind length
  rules with int overflow, and `find` starting inside a surrogate pair for non-supplementary patterns.
- Converter rules: `$` identifiers, octal escapes, `assert`, `get_x` stays a method,
  `new lowercase(`, the `function` → `Functions` namespace segment, `java.net.URI` by import, and
  ICU imports. Xerces regenerates byte-identical.
- Trial conversion of the whole engine (`ClaudeTemp/xp2trial`) shows only declaration-level errors
  left. They are for Phase D/E hand fixes:
  - anonymous classes in XSCtrLibrary, DOMBuilder, XercesLoader, NodeType and DefaultDynamicContext;
  - CS0052 on `CUP_XPathCup_actions`;
  - CS0108 on `XSDayTimeDuration.ParseDTDuration`;
  - `Charset`/`ByteBuffer` in AbstractURIFunction;
  - reflection `Method` in FsEq/FsPlus/FnNormalizeUnicode (reflection name mapping);
  - the catch order in FnReplace.
- Phase H also packs `XPath2/LICENSE.EPL.txt` and `JavaCup/LICENSE.CUP.txt`.

**Phase D — Engine core.** API, AST, generated parser/lexer, static checker, normaliser, evaluator,
type system and utils (~180 files). Unit tests: the hand-written `test/` fixtures that don't need
the function library.

**Status: done (2026-12-04), committed (723680d88).**
- The core and the function library depend on each other (`DefaultStaticContext`/`Normalizer`
  register `FnFunctionLibrary`, which names every `Fn*`; the types call `Fs*`/`Fn*`). So
  `lists/phaseD.txt` (193 core files) and `lists/phaseE.txt` (143 function/internal files) are
  converted and built together; the hand fixes for function files are in `tools/port/xpath2/phaseE/`.
  Phase E is therefore about function *behaviour* (tests), not compiling.
- The whole engine builds at 0 errors / 0 warnings. Hand fixes: `xD_anon.py` (5 anonymous classes),
  `xD_visibility.py` (`set_variable` public), `xD_misc.py` (XSDuration, XSString, XSFloat, XPathFlex,
  XPath20TypeHelper's `TypeValidatorHelper` removed), `xE_reflect.py` (`GetJavaMethod`), `xE_uri.py`,
  `xE_misc.py` (FunctionLibrary, FnCompare `BigInteger?`, FnCodepointEqual, FnNormalizeUnicode),
  `xE_types.py` (OpIntersect). Converter, `fix_compile` and Compat additions are in
  PortingConventions §4.6 and §8; deviations in §2.2.
- Xerces and the samples still regenerate byte-identical (`java.lang.reflect.Method` is mapped by
  import, since Xerces has `OutputFormat.Method`; two Xerces/sample hand fixes match the new name).
- Tests: `LiteralUtilsTest` and `XPathDecimalFormatTest` ported (`tests/.../Processor`, namespace
  `LiquidTechnologies.XPath2.Tests.Processor`; `...Processor.Test` would clash with `[Test]`). The
  other hand-written tests extend `AbstractPsychoPathTest` and come with the harness in Phase F.

**Phase E — Functions.** `internal/function` (143 files), wired to the regex rewrite.

**Status: done (2026-12-04), committed (821a7454c).**
- The functions already compiled with Phase D, so this phase checks behaviour. A function oracle
  (`tools/oracle/xpath2/function-oracle.sh`, `FunctionOracle.java`, corpus `functions.txt`, 1,010
  expressions covering every `fn:` function, `xs:` constructor and operator) records Java's item
  types and string values or error codes in `Oracle/Java-functions.txt`, against
  `TestFiles/Functions/context.xml`. `Functions/FunctionOracleTest` matches on all 1,010 (net48
  and net8.0). The first .NET run failed 322.
- Causes found and fixed:
  - `assert` became `Debug.Assert`, which fires in Debug builds where Java (no `-ea`) goes on
    (`NodeType.dom_to_xpath` on the DOCTYPE node). Now Compat `JavaAssert.Assert`, compiled only
    with `JAVA_ASSERTIONS`.
  - `rs.concat(x)` (ResultSequence) became `string.Concat(rs, x)` and compiled silently (17 sites,
    `//` steps, axes, `fn:data`, argument conversion). The converter now looks up the receiver's
    declared type in the Java file.
  - `"" + bool` / `"" + double` print `True` / `0.0001` in C# (`XSBoolean`, `XSDateTime`, `XSTime`,
    `XSDuration`): `xD_format.py`.
  - `FnNormalizeUnicode.ICUNormalizer`'s instance initializer was never called: constructor added.
  - `fn:upper-case`/`fn:lower-case`: Java's full case mappings, Compat `JavaCase` with a table
    generated from JDK 25 (`tools/oracle/JavaCaseGen.java`).
  - `(int)` of an infinite double saturates in Java (`XSDuration` seconds, `FnSubsequence`):
    `ToJavaInt()`.
  - `Math.ceil(-0.5)` is -0 in Java, +0 on .NET Framework: Compat `JavaMath.Ceil`/`Floor`.
- `JavaEnvironment` (SetUpFixture) gives the XPath2 tests the oracle environment (UTC, en-US).
  The engine's implicit time zone and current-dateTime calendar are fixed in its code anyway.
- Xerces and the samples still regenerate byte-identical.

**Phase F — Tests and .NET baseline.** Port the harness and all generated XQTS fixtures; run them;
compare per test with the Java oracle; report the differences and a summary of the causes.

**Status: done (2026-12-05), committed (402e149f2).**
- The 234 test files (317K lines) are converted, not hand-ported, by `tools/port/xpath2/tests.sh`
  (index with the tests, `check_index.py` against the engine index, convert, hand fixes
  `tests/xT_anon.py` + `xT_harness.py`, fix_compile, fix_analyzers) into
  `tests/LiquidTechnologies.XPath2.Tests/Processor` (namespaces in PortingConventions §1.1;
  `testsuite.schema` → `Schemas`). They keep JUnit 3's shape over hand-written stand-ins: `JUnit.TestCase`
  (JUnit 4.10 messages), `XmlUnit.XMLTestCase` (XMLUnit 1.2 DifferenceEngine and messages),
  `Osgi.Platform`/`Bundle`.
- `XPath2OracleTest` runs each like JUnit's runBare and compares PASS/FAIL/ERROR lines with
  `Oracle/Java-xerces-2.12.3.txt`. Results (net48 = net8.0): 8,345 tests, 8,322 as Java, 23 different;
  all 142 Java failures reproduced exactly. Causes: Java HashMap null key vs Hashtable in
  `DefaultStaticContext` (19, plus very likely `testBug_343224`); regex rewrite error order
  FORX0004 vs FORX0003 (`fn-replace-6`); JAXP SchemaFactory message (1). Listed as
  `KnownDifferences` (ignored while different, fail once fixed) → Phase G. `docs/XPath2DotNetBaseline.md`.
- Converter fixes: EPL `/*****` headers were being dropped as Javadoc (all 333 engine files regain
  them); `BigInteger.\nvalueOf`; `new String()`; `.OpenStream(` using; test/shim package mapping.
  fix_compile: `new BigInteger(String)` also on net8.0's error wording. Compat `JavaUrl.GetFile`.
  Xerces and samples still regenerate byte-identical.

**Phase G — Fix differences.** Through hand-fix scripts and converter rules, as before, until the
.NET results match the Java oracle (Java's own failures included).

**Status: done (2026-12-05), committed (62731fad4).** 8,344 of 8,345 match Java on net48 and net8.0.
- Hashtable null keys (21 tests): Compat `JavaNullKeyHashtable` for `DefaultStaticContext._functions`/
  `_namespaces` (hand fix `phaseD/xD_nullkeys.py`).
- fn-replace-6 FORX0003: `fix_compile` CS0160 now moves a catch clause ahead of a non-`Exception`
  clause that covers it (`ArgumentOutOfRangeException` < `ArgumentException`) instead of deleting it;
  only FnReplace changes.
- Remaining: `testBugFnSumOnDurationTypes` message (JDK vs xml-apis `SchemaFactory`), not a port
  defect; kept in `KnownDifferences`. `docs/XPath2DotNetBaseline.md`.

**Phase H — Sample, packaging, docs.** The `xpath2client` sample, packaging (the engine ships inside
`LiquidTechnologies.Xerces.dll`, so the package only gains the EPL notice), README, PortPlan and
porting conventions.

**Status: done (2026-12-05), committed (8e07e4d24).**
- Sample: upstream `xpath2client` is XPathClient (main, five evaluations) + XPath2EvaluationUtil,
  converted by `tools/port/xpath2/sample.sh` into `samples/LiquidTechnologies.XPath2.Samples` (own
  exe, namespace `LiquidTechnologies.XPath2.Client`; not in the Xerces samples project, whose
  pipeline deletes converted files). Hand fixes `sample/xS_client.py`: DOC_BASE_PATH (upstream's
  Eclipse workspace) → program folder; `"Result : " + bool` → JavaString.ValueOf. Java output by
  `tools/oracle/xpath2/xpath2client-oracle.sh` → `Oracle/Java-xpath2client.txt`;
  `XPath2ClientSampleTest` compares (same on net48 and net8.0).
- Package: `PackageLicenseExpression` `Apache-2.0 AND EPL-1.0` (file headers and about.html say EPL
  1.0; the upstream repo's LICENSE file, packed as LICENSE.EPL.txt, is EPL 2.0); packs LICENSE.EPL.txt,
  XPath2.about.html, LICENSE.CUP.txt; description, tags, PACKAGE.md (XPath 2.0 example, checked).
- Docs: README (namespaces, layout, licences), PortPlan §6a (phases A–H), PortingConventions §1.2
  and §8, tools/port README, XPath2/README.

After this: a separate plan for XSD 1.1 Xerces (the base decision of §3.2, then the
`xerces-dotnet-tests` suites).
