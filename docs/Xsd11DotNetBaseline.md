# XML Schema 1.1: .NET test baseline (Xsd11PortPlan Phases 3–7)

The port is regenerated from the merged XSD 1.1 Xerces-J tree (`97936a066`, see
[Xsd11Merge.md](Xsd11Merge.md)). Each suite is compared with that tree's Java results
([Xsd11JavaBaseline.md](Xsd11JavaBaseline.md)). A test passes when .NET gives the same result as
Java, including where Java fails or does not conform.

Run 2026-12-06, branch `xerces-xsd11-port`, on net8.0 and net48.

## Summary

| Suite | Java oracle | Tests | Same as Java |
|---|---|---|---|
| Xerces tests: `XercesOracleTest`, sample oracles, converted and hand-ported tests (Phase 3) | `Oracle/*.txt`, `Oracle/<sample>/` | 1,786 + 1 skipped | all |
| XSD 1.1 JUnit tests, `Xsd11/Xsd11OracleTest` (Phase 4) | `Oracle/Xsd11/Java-xsd11-tests.txt` | 371 | all |
| The 1.1 branch's override and scd tests (Phase 4) | `Oracle/Scd/*.txt`, assertions | 16 | all |
| Java text parity, `Util/JavaTextParityTest` (Phase 6) | checked against Xerces-J by hand | 3 | all |
| 1.1 sample oracles `JaxpTypeInfoWriter11`, `XsXSSerializer` (Phase 7) | `Oracle/<sample>/` | 6 | all |
| `Jaxp/SchemaFactoryLookupTest`, the 1.1 cases of `SystemXml/XercesXmlReaderTest` (Phase 7) | — (.NET integration) | 8 | — |
| XPath2 engine tests, `XPath2OracleTest` and the rest (Phase 3) | `Oracle/Java-xerces-xsd11.txt` | 9,371 | all |
| W3C XML Conformance suite, `ConformanceTest` (`[Explicit]`) | `Oracle/Conformance/xmlconf.txt` | 2 modes per test | all |
| W3C XSTS 2006, `ConformanceTest` (`[Explicit]`) | `Oracle/Conformance/xsts.txt` | all but 4 `crash` | all |
| W3C XML Schema 1.1 suite, `Xsd11SuiteTest` (`[Explicit]`, Phase 5) | `Oracle/Conformance/xsd11.txt` | 18,350 (4 `crash` not run) | all |

In all, `LiquidTechnologies.Xerces.Tests` has 2,190 passing tests and 1 skipped
(`SurrogatePairLengthTest`, which runs on its own), plus the three explicit conformance tests.

No suite keeps a `KnownDifferences` entry. The comparisons accept only these artefacts:
- **`crash`** (XSTS and W3C 1.1: the deep `maxOccurs` tests `particlesZ035_a`, `particlesZ036_*`).
  They exhaust Java's stack or heap; a .NET stack overflow ends the process, so they are not run.
- **NullPointerException ≈ NullReferenceException** (W3C 1.1 saxon `cta9010err`, `wild078`,
  `wild079`, `wild081`). Xerces-J fails in `XS11Constraints.isTypeTablesEquivalent` on a null type
  table, and the port fails at the same line. Java's message names a local variable, which .NET
  cannot reproduce. The port keeps the Java behaviour.

## Port defects found and fixed

| Phase | Found by | Defect | Fix |
|---|---|---|---|
| 4 | `PSVITests.testPsvi11`, `testPsvi13` | The CTA XPath lexer read the octal literal `077` as decimal 77, so every name was rejected | `j2cs.py` writes octal literals in decimal (PortingConventions §4.2) |
| 4 | `JiraBugsTests.testJira_1578_4` | `OverrideTransformationManager` put a `null` key in a `Hashtable` | `xsd11/x11_fix3.py`: Compat `JavaNullKeyHashtable` |
| 5 | W3C 1.1 ibm `s2_2_4ii02`/`03`, `s3_12ii04` | `True`/`False` in identity-constraint values and a complex type's description | `phase5/p5_fix7.py`: `JavaString.ValueOf` (also boolean enumeration values) |
| 6 | Roslyn scan | `"Illegal Load: " + loadFactor` printed in the current culture without `.0` | `phase2/p2_fix3.py`: `JavaFloat.ToString` |
| 6 | Roslyn scan | `Duration.getXMLSchemaType`'s exception printed its flags as `True`/`False` | `Duration.cs` (Apis, hand-maintained): `JavaString.ValueOf` |

Phase 3 found none: every existing test matched Java after the regeneration.

### The Roslyn scan

The `True`/`False` defect comes from formatting that the converter cannot see without type
information. Java's `"" + x`, `sb.append(x)` and `print(x)` write `true`, `1.0`, `null`. C#'s `+`,
`StringBuilder.Append`, `TextWriter.Write`, interpolation and `ToString()` write `True`, `1` and an
empty string, in the current culture.

The scan compiled `src/LiquidTechnologies.Xerces` and `src/LiquidTechnologies.Apis` with Roslyn.
It listed every such operation on a `bool`, `double`, `float` or `object` value: about 60 sites, none of
them a direct `ToString()` or an interpolation. The tool is not part of the repository; it is
kept in `ClaudeWork\tools\boolscan`. Rerun it after converting new Java code.

Each site was checked:
- **Fixed:** the 5 sites in the table above, which reach a message.
- **Already formatted the Java way:** `object` values whose type has its own Java-style
  `ToString` (`QName`, `BigInteger`, `XSDouble`, `ListData`, content-spec strings).
- **Debug output only:** the `DEBUG_*` traces, `AugmentationsImpl.toString`, `XSDFACM` and
  `DeferredDocumentImpl` dumps, and `Constants.main`.

Message arguments (`MessageFormat`) were already formatted as Java formats them (Compat
`MessageFormat.FormatArgument`).

## How the suites are run

```
dotnet test Xerces.sln
set XERCES_CONFORMANCE_DIR=<folder with xmlts/ and xsts/>
set XERCES_XSD11_SUITE_DIR=<xerces-dotnet-tests>/w3c_xmlschema11-testsuite
dotnet test tests/LiquidTechnologies.Xerces.Tests --filter "Category=Conformance" -- NUnit.Explicit=true
```

The conformance tests write `conformance-<suite>.diff.txt` and `.exceptions.txt` to the test work
folder. `Xsd11OracleTest` writes its .NET outcomes in the oracle's format to
`Xsd11Tests-<tfm>.txt`.
