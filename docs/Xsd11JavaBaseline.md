# XML Schema 1.1: Java baseline

These are the Java results that the .NET XSD 1.1 port must reproduce. They come from the merged tree
(`xsd11-merge` `12a1d2950`, plus the sample fix `97936a066`; see `docs/Xsd11Merge.md`), with the unmerged 1.1 branch run alongside for
comparison. Built and run with Temurin JDK 25 (`--release 8`) on Windows 11, 2026-12-05. Locale
en-US, time zone UTC.

## Builds

`tools/oracle/xsd11/build-java.sh` builds into `TEMP/xsd11-java`:

| Folder | What |
|---|---|
| `engine/` | The XPath 2.0 engine from source (`ClaudeWork/xpath20-j`), with the two JDK 8 regex replacements of `xpath2-oracle.sh`. |
| `xerces/` (**merged**) | The merged Xerces, built against `engine/` instead of the bundled engine jar. |
| `dev11/` | The unmerged `origin/xml-schema-1.1-dev` (`git archive`), with the schema11 build edits, built against its bundled engine jar. |

The build also writes `classpath-merged.txt` and `classpath-dev11.txt`.

- **Engine source vs bundled jar.** The merged Xerces gives the same classes either way. Of 869
  classes, only `Version.class` differs from the Ant build, because Ant fills in the version
  string (`Xerces-J 2.12.3-xml-schema-1.1`).
- **The bundled jar fails on JDK 9+.** `org.eclipse.wst.xml.xpath2.processor_1.2.1.jar` calls
  `sun.security.action.GetPropertyAction`, a JDK 8 internal. Engine source built with the
  replacements fixes this.
- **Provider files are required.** The class folders need the `META-INF/services` provider files
  that the jar build includes. Without them, JAXP lookups fall back to the JDK's own Xerces copy,
  which only supports XSD 1.0.
- **What is left out.** `org/apache/html` and `org/apache/wml` are not built; they are not ported.

The Ant build of the merged tree, `D:\XercesWork\xerces-j\build`, is copied to
`ClaudeWork\xerces-j\build`.

## Results

### main's Java test suite (Ant `test`)

The merged tree gives the same results as the 2.12.3 baseline (`ClaudeWork\java-baseline`), with
two exceptions:
- the 1.1 branch's override tests also run, and pass (7 + 3);
- the timing lines in the logs differ.

The reports are in `ClaudeWork\java-baseline-xsd11`. Three regressions found on the first run are
fixed in `a0c737348` (`Xsd11Merge.md`).

### The 1.1 JUnit tests

There are 371 tests, in `org.apache.xerces.tests` on the xml-schema-1.1-tests branch: assertions,
CTA, conditional inclusion, the new datatypes, override, and so on. They are run by
`tools/oracle/xsd11/xsd11-tests-oracle.sh` (XPath2Oracle format; the data folder is written as
`file:///Data/`).

| Variant | Pass | Fail | Error |
|---|---|---|---|
| merged | 371 | 0 | 0 |
| dev11 | 369 | 0 | 2 |

The 2 dev11 errors are `testAssert161` and `testAssert162`. Both come from the bundled engine jar's
use of a JDK 8 internal, so they say nothing about the merge.

### The 1.1 branch's scd programs

Ant does not run `tests/scd` (no class name ends in `Test`). `tools/oracle/xsd11/scd-oracle.sh` runs
them from the merged tree (added in Phase 4):
- `HasDefaultNamespace` and `HasTargetNamespace` are programs: each resolves a few designators
  and prints the components found, exit code 0. Their output is the oracle
  `tests/LiquidTechnologies.Xerces.Tests/Oracle/Scd/<name>.txt`.
- `NoTargetNamespace` (JUnit 3): 3 of 4 pass. `testResolveString` fails at
  `NoTargetNamespace.java:62` (`expected:<false> but was:<true>`):
  `xscd(/type::PurchaseOrderType/schemaAttribute::orderDate)` finds no component.

### The W3C XML Schema 1.1 suite

The suite is `w3c_xmlschema11-testsuite` in the xerces-dotnet-tests checkout. It is run by
`tools/oracle/xsd11/conformance-oracle.sh <variant> xsd11` (the `xsd11` mode of
`ConformanceOracle.java`), which takes about 2 minutes.

- **Which tests.** It reads `impl/suite.<name>.xml` for ibm, ms, oracle, saxon, sun and wg. The
  test hrefs resolve under `impl/`.
- **Which XSD version.** A test runs as XSD 1.1 if the nearest `version` attribute (on the test,
  group or set) includes 1.1, or if an expected result is for 1.1. Otherwise it runs as XSD 1.0.
- **Output.** One line per test: `S|I`, set, group, test, version run, expected validity, outcome,
  first error, first fatal error.

#### Merged results

There are 18,350 tests. A test passes when its outcome matches the expected validity.

| Suite | Run as | Tests | Pass | Fail | Indeterminate | Crash |
|---|---|---|---|---|---|---|
| ibm | 1.1 | 870 | 870 | | | |
| ms | 1.1 | 65 | 58 | 7 | | |
| oracle | 1.1 | 26 | 26 | | | |
| saxon | 1.1 | 1151 | 1147 | 4 | | |
| sun | 1.1 | 6 | 5 | 1 | | |
| wg | 1.1 | 28 | 28 | | | |
| **all** | **1.1** | **2146** | **2134** | **12** | | |
| ibm | 1.0 | 49 | 40 | 9 | | |
| ms | 1.0 | 14407 | 14271 | 116 | 16 | 4 |
| saxon | 1.0 | 137 | 96 | 41 | | |
| sun | 1.0 | 1592 | 1590 | 2 | | |
| wg | 1.0 | 19 | 10 | 9 | | |
| **all** | **1.0** | **16204** | **16007** | **177** | **16** | **4** |

**The 12 XSD 1.1 failures**
- ms (7):
  - `attZ014a`/`b`: Wild IDs;
  - `float018`, `double018`: `+INF`;
  - `dateTime011`: year 0000;
  - `elemZ016`: duplicate ID;
  - `reZ006i`: `\c`.
- saxon (4):
  - `cta9010err`;
  - `wild078`, `wild079`, `wild081`.
- sun (1): `idConstrDefs00301m2_n`.

**About the XSD 1.0 rows**
- **Groups that test 1.1 features but have no `version` attribute.** In ibm and saxon, many groups
  test 1.1 features (`notQName`, `notNamespace`, …) without declaring a version. Most 1.0-mode
  failures in those suites come from these groups: XSD 1.0 rejects the schema, as it should.
- **Indeterminate (16).** The expected result is `indeterminate`.
- **Crash (4).** These are the deep `maxOccurs` tests (`particlesZ035_a`, `particlesZ036_*`). They
  are also crashes in the committed XSTS oracle, and the .NET runner does not run them.

The Xerces-J site reports 2,328 of 2,332 for its own 1.1 runner. That runner counts differently:
three XSL runners with different rules. So this table, not that count, is the reference.

#### Merged vs dev11

The two runs differ in 11 lines:
- **2 messages**, `date_maxInclusive007_134` and `_135`. `main` writes a date facet value with its
  own time zone (`2002-10-10-02:00`); the 1.1 branch writes it as `Z`. This is a `main` change
  kept by the merge.
- **9 XSD 1.0 results** of `stZ005`, `stZ007`, `stZ010`–`stZ012`, `stZ047` and `stZ055`. They come
  from the `cos-st-restricts.1.1` fix (below). With it, the merged build accepts `stZ007`,
  `stZ047` and `stZ055` again (5 more passes), and the others report their 2.12.3 errors. The
  XSD 1.1 results do not change.

### Existing oracles regenerated on the merged build

These are the `tests/LiquidTechnologies.Xerces.Tests/Oracle` files that the .NET tests compare
with, regenerated with the same scripts and compared with the committed (2.12.3) files.
- **XercesOracle**
  - encodingmap, names, uri, jdk-uri, xmlchar and decimalformat are unchanged.
  - `messages.txt` gains 55 XSD 1.1 messages (`cvc-assertion`, `src-override.*`, `c-cta-xpath`,
    …). `mg-props-correct.2` changes only in trailing spaces.
- **Sample oracles.** Only `tests_dom_ids_input.xml.txt` changes, in `DomWriterSchema`,
  `SaxTracerSchema` and `SaxTracerValidating`.
  - The change: the order of 3 IDREF errors at `input.xml:23:13`. The 1.1 `ValidationState` keeps
    IDs in a `LinkedHashMap`/`LinkedHashSet` instead of a `HashMap`.
  - The lines are the same, and `SampleOracleTest` sorts the errors at one location.
- **xmlconf.txt.** Unchanged.
- **xsts.txt** (XSD 1.0). 30 lines change. Passes go from 38,561 to 38,562, fails from 855 to 854;
  crashes stay at 4.
  - **Message text only** (24 lines):
    - wildcards are now written with the absent namespace, `WC[##other:"foo",""]`
      (`xsd004`, `nsconstraint00201m1`, `errA002`, `particles*`, `wild*`);
    - `cos-nonambig` names the two particles in the other order (`addB121`, `addB177`);
    - `mg-props-correct.2` trailing spaces (`groupB012`–`groupB016`).
  - **More errors on tests that were already invalid**: `idF018`, `idG005`, `idL083`, `idZ001`,
    `idZ004` (identity constraints).
  - **`idZ012.i`**: this was wrongly reported as valid; it now gets the expected `cvc-id.1` error
    (one more pass).

  In the W3C 1.1 suite's copy of these MS tests, the unmerged 1.1 branch gives the same lines. So
  every one of these changes comes from the 1.1 branch, not from the merge.

### XSD 1.0 behaviour kept: `cos-st-restricts.1.1`

The 1.1 branch (commit `1034a167a`, 2024-07-13) added a check to
`XSDComplexTypeTraverser.traverseSimpleContent`: a complex type with simple content must not
restrict a base whose simple type is `xs:anySimpleType` or `xs:anyAtomicType`. The check ran for
every schema version.

XSD 1.0 allows such a restriction, and the XSTS expects these schemas to be valid (`stZ007`,
`stZ047`, `stZ055`). Without the fix, the merged build's XSD 1.0 default rejected them (5 XSTS
results lost) and changed the first error of `stZ005`, `stZ010`, `stZ011` and `stZ012`.

The fix is `12a1d2950` (`Xsd11Merge.md`): the check now runs for XSD 1.1 only, and those XSTS
lines are the same as 2.12.3's again.

### XPath 2.0 engine tests

The XPath 2.0 engine tests are run by `tools/oracle/xpath2/xpath2-oracle.sh xerces-xsd11` (see
`XPath2JavaBaseline.md`). The output, `tests/LiquidTechnologies.XPath2.Tests/Oracle/Java-xerces-xsd11.txt`,
is identical to `Java-xerces-xs11.txt` (the bundled 1.1 jar): 8,214 pass, 142 fail, 0 errors.

Compared with `Java-xerces-2.12.3.txt`, one test changes: `TestBugs.testBugFnSumOnDurationTypes`
was an ERROR (no 1.1 SchemaFactory) and now passes. This is the oracle for the XPath2 tests once the
.NET port has XSD 1.1 (Phase 3).

## The .NET port against these oracles (Phase 3)

In Phase 3 the regenerated oracles went into `tests/LiquidTechnologies.Xerces.Tests/Oracle`:
- `messages.txt`;
- the three `tests_dom_ids_input.xml.txt` sample files;
- `Conformance/xsts.txt`.

`XPath2OracleTest` now reads `Java-xerces-xsd11.txt`. `Resources/…XMLSchemaMessages.properties`
was copied from the merged tree; it is the only `.properties` file the merge changed. The .NET
port, regenerated from the merged tree (Phase 2), was run on 2026-12-05:

| Tests | net8.0 | net48 |
|---|---|---|
| `LiquidTechnologies.Xerces.Tests`: XercesOracleTest, sample oracles, converted and hand-ported tests | 1,786 pass, 1 skipped (as before) | the same |
| `LiquidTechnologies.XPath2.Tests` (8,345 oracle tests + the rest) | 9,371 pass | 9,371 pass |
| Conformance (`[Explicit]`, xmlconf and XSTS against `xmlconf.txt`/`xsts.txt`) | no differences | no differences |

Every test gives the same result as Java, so nothing goes to Phase 6 from here. This covers:
- the XSTS changes from the 1.1 branch: identity constraints, wildcard and UPA messages;
- the `cos-st-restricts.1.1` fix;
- the insertion-ordered IDREF errors;
- `testBugFnSumOnDurationTypes`, which needs XSD 1.1 and now passes in both Java and .NET
  (`KnownDifferences` is empty).

## The XML Schema 1.1 tests in .NET (Phase 4)

Two kinds of test were added to `tests/LiquidTechnologies.Xerces.Tests` (PortingConventions §6):
- **The 371 JUnit 1.1 tests** are converted by `tools/port/xerces/xsd11tests.sh` into `Xsd11/` and
  regenerated, not edited. Their data is copied to `TestFiles/xsd11-data`.
  `Xsd11/Xsd11OracleTest` runs each one as JUnit does and compares its outcome with
  `Oracle/Xsd11/Java-xsd11-tests.txt` (`Java-xsd11-tests-merged.txt` above).
- **The 1.1 branch's own tests** are hand-ported like the other Xerces tests:
  - `Schema/Override`: `OverrideHandlerTest` (7) and `OverrideTransformTest` (3);
  - `Scd`: `NoTargetNamespace` (4) and `ScdProgramsTest` (the 2 programs against `Oracle/Scd`).

The first run had 3 differences from Java. All were port defects, fixed in the converter and the
hand fixes:

| Tests | Cause | Fix |
|---|---|---|
| `PSVITests.testPsvi11`, `testPsvi13` | The CTA XPath subset parser rejected every name (`@a = 1`). The JavaCC lexer masks characters with the octal literal `077`; C# read it as decimal 77. | `j2cs.py` writes octal literals in decimal where the value differs (PortingConventions §4.2). Only `XPath20ParserTokenManager` changes. |
| `JiraBugsTests.testJira_1578_4` | `OverrideTransformationManager` puts a `null` schema root in a `HashMap`, which allows the `null` key. The converted `Hashtable` threw `ArgumentNullException`. | `xsd11/x11_fix3.py`: both of its maps become Compat `JavaNullKeyHashtable`. |

Run on 2026-12-06, after those fixes:

| Tests | net8.0 | net48 |
|---|---|---|
| `LiquidTechnologies.Xerces.Tests` | 2,173 pass, 1 skipped | the same |
| of which `Xsd11OracleTest` | 371 of 371 match Java | the same |
| of which override and scd | 16 pass | the same |

The skipped test is the same one as before (`SurrogatePairLengthTest`, run alone). 2,173 is the
Phase 3 figure (1,786) plus 371, 10 override tests and 6 scd tests. Nothing goes to Phase 6 from
here.

## The W3C XML Schema 1.1 suite in .NET (Phase 5)

`Conformance/Xsd11SuiteTest` (`[Explicit]`, category Conformance) runs the suite as
`ConformanceOracle.java`'s `xsd11` mode does. It compares each line with
`Oracle/Conformance/xsd11.txt`, which is `xsd11-merged.txt` above. It reads the suite from the
folder named by `XERCES_XSD11_SUITE_DIR` (the `w3c_xmlschema11-testsuite` folder of the
xerces-dotnet-tests checkout) and shares `ConformanceTest`'s runner code. It takes about 30 seconds
per framework. The 4 `crash` tests are not run, as for XSTS.

The first run had 138 differences:

| Lines | Cause | Fix |
|---|---|---|
| 126 | Some suite hrefs differ in case from the files (`UnitsLength.testSet`, `Assert.testSet`). Java's `getCanonicalPath` writes the case on disk; `Path.GetFullPath` keeps the href's. | Runner: paths take their case on disk. |
| 3 | `True`/`False` where Java prints `true`/`false`: identity-constraint values (`s2_2_4ii02`, `s2_2_4ii03`) and a complex type's `isAbstract`/`hasTypeId` in `cos-element-consistent.4` (`s3_12ii04`). C# `Append(bool)` and `Append(object)` differ from Java's. | Port defect. `phase5/p5_fix7.py` uses `JavaString.ValueOf` there and for enumeration values in `XSSimpleTypeDecl`. A Roslyn scan of `src` found no other such use that reaches a message. |
| 5 | wg `sg-abstract-edc` names 5 instance files that are not in the suite. The `FileNotFoundException` text differs. | Runner: the message is written in Java's words. |
| 4 | saxon `cta9010err`, `wild078`, `wild079`, `wild081`: Xerces-J throws a `NullPointerException` in `XS11Constraints.isTypeTablesEquivalent` (a null type table). The port throws a `NullReferenceException` at the same line. Java's message names a local variable. | Runner: counted as the same result. Left as Xerces-J behaves. |

After these fixes, all 18,350 results match Java on net8.0 and net48.

[Xsd11DotNetBaseline.md](Xsd11DotNetBaseline.md) (Phase 6) summarises the .NET results for every
suite.

## Where things are

| What | Where |
|---|---|
| Merged tree (CRLF) + Ant build | `ClaudeWork\xerces-j` (`SOURCE_COMMIT.txt` = `97936a066`); the .NET pipelines convert from here from Phase 2 on |
| 2.12.3 tree + build | `ClaudeWork\xerces-j-2.12.3`; the XPath2 `xerces-2.12.3`, function, regex and xpath2client oracle scripts point here |
| JUnit 1.1 and W3C 1.1 oracles, regenerated Xerces oracles | `ClaudeWork\xsd11-oracle`; committed as `Oracle/Xsd11/Java-xsd11-tests.txt` (Phase 4) and `Oracle/Conformance/xsd11.txt` (Phase 5) |
| main's suite reports | `ClaudeWork\java-baseline-xsd11` |
