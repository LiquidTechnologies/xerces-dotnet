# XPath 2.0 engine: Java test baseline

This is the acceptance target for the .NET port of the XPath 2.0 engine: each test must give the
same result in `tests/LiquidTechnologies.XPath2.Tests` as here, including the tests that fail in Java
(the .NET test compares its result with the Java one rather than with the expected file).

Source: xercesj/xpath20 commit `be006f925b9c96a118413bdc96628b0fafdc7b19` (engine
`webtools.sourceediting.xpath/bundles/org.eclipse.wst.xml.xpath2.processor`, tests
`webtools.sourceediting.xpath.tests/tests/org.eclipse.wst.xml.xpath2.processor.tests`). Built with
Temurin JDK 25 (`--release 8`) on Windows 11, 2026-12-04, by `tools/oracle/xpath2/xpath2-oracle.sh`.

## How it is run

- Outside Eclipse: stand-in `org.osgi.framework.Bundle` and `org.eclipse.core.runtime.Platform`
  (`tools/oracle/xpath2`) map the two bundles the tests use to folders of the .NET test project, so
  Java and .NET read the same bytes:
  - `org.w3c.xqts.testsuite` → `TestFiles/XQTS`: `ExpectedTestResults`, `Queries`, `TestSources`,
    `XQTSCatalog.xml`/`.xsd` (read by `CatalogTest`) and the W3C `about.html`, copied from
    `webtools.sourceediting.xpath.tests_master/tests/org.w3c.xqts.testsuite`. The rest of that folder
    (`XQTSCatalog.html`, `ReportingResults`, documentation; 44 MB) is not read by any test and is not copied.
  - `org.eclipse.wst.xml.xpath2.processor.tests` → `TestFiles/ProcessorTests`: the plug-in's
    `bugTestFiles`, plus the class-path resource `org/eclipse/wst/xml/xpath2/processor/test/xml/note.xml`
    (the folder is also on the class path).
- `XPath2Oracle.java` runs every `TestCase` class, in class-name order and each class's methods in
  name order (JUnit 3 uses reflection order, which is not stable), and writes one line per test to
  `tests/LiquidTechnologies.XPath2.Tests/Oracle/Java-<variant>.txt`: `PASS`, `FAIL` with the actual
  value of a failed string `assertEquals` (or the assertion message), or `ERROR` with the exception.
  Data folder URIs are written as `file:///XQTS/` and `file:///ProcessorTests/`. Two runs give
  byte-identical files.
- Fixed environment: locale en-US, time zone UTC.
- `XercesLoader` gets its parser from `DocumentBuilderFactory.newInstance()`; with both Xerces
  builds on the class path that resolves to `org.apache.xerces.jaxp.DocumentBuilderFactoryImpl`
  (checked), not the JDK's internal copy, so DOM building and serialization are Xerces'.
- Sources are compiled as Windows-1252: `FsEq.java`, `LiteralUtils.java` and `TestBugs.java` are
  Cp1252 (`TestBugs` queries `Einführung`); the UTF-8 bytes in `FnCollection.java` and
  `LiteralUtilsTest.java` are in comments. The converter must read these files the same way.
- Not built: `XPath2Plugin` (OSGi activator), `XPath20TestPlugin` (OSGi activator) and
  `TestWTPDOMXPath2` (73 tests on the Eclipse WTP DOM; out of scope, and also left out of
  `AllPsychoPathTests` upstream).
- The engine's `regex` package (a copy of JDK 8 `java.util.regex`) uses two JDK 8 internals that
  JDK 25 lacks; the oracle build replaces them: `sun.text.Normalizer.getCombiningClass` → ICU4J
  `UCharacter.getCombiningClass` (only reached with `Pattern.CANON_EQ`, never set by the XPath
  functions) and `GetPropertyAction("line.separator")` → `System.getProperty`. The .NET port does
  not port this package (it is rewritten over .NET `Regex`).

## Two Java runs

| Variant | Xerces | Passed | Failed | Errors | Total |
|---|---|---|---|---|---|
| `xerces-2.12.3` (**the oracle**) | our Xerces-J 2.12.3 build, with `XPath20TypeHelper`'s XSD 1.1 `TypeValidatorHelper` call removed (as the .NET port will) | 8213 | 142 | 1 | 8356 |
| `xerces-xs11` | the bundled `xercesImpl` 2.12.1-xml-schema-1.1, engine unchanged | 8214 | 142 | 0 | 8356 |

They differ in 1 test:

- `TestBugs.testBugFnSumOnDurationTypes`: ERROR with 2.12.3 (`java.lang.IllegalArgumentException: No SchemaFactory that implements the schema language specified by: http://`), PASS with the 1.1 jar.

So removing the `TypeValidatorHelper` call changes no result; the one difference is a test that
builds an XSD 1.1 schema (`XMLSchema11Factory`), which 2.12.3 does not have. It becomes a
passing target when XSD 1.1 is ported.

The .NET results against this baseline are in [XPath2DotNetBaseline.md](XPath2DotNetBaseline.md).

## Function oracle (Phase E)

Before the XQTS harness is ported, the function library is compared with Java expression by
expression: `tools/oracle/xpath2/function-oracle.sh` (run after `xpath2-oracle.sh xerces-2.12.3`)
evaluates the 1,010 expressions of `functions.txt` (every `fn:` function, `xs:` constructor and
operator, plus the formatting, date/duration, regex, URI and case-mapping hot spots) with
`FunctionOracle.java` against `TestFiles/Functions/context.xml`, and writes each result's item
classes and string values, or its error code, to `Oracle/Java-functions.txt`.
`Functions/FunctionOracleTest` evaluates the same expressions in .NET the same way and expects
identical lines. Two are engine defects Java shows as exceptions (`fn:round(xs:double('INF'))`:
`NumberFormatException`; `fn:doc` of a missing file: `NullPointerException`); the .NET test maps
the equivalent .NET exceptions to those names. `fn:unordered` is only checked through results
that do not depend on its random order.

## Failures in Java

The 142 failing tests are upstream behaviour the port keeps (the .NET test expects the same actual
result). By kind:

| Kind | Tests |
|---|---|
| serialized node result differs from the expected file (for example, the Xerces `LSSerializer` writes a line break between nodes that the expected file does not have) | 53 |
| other value differs (empty result, `0`, `false`, a duration, …) | 33 |
| XQuery `validate` expressions (not XPath): `XPST0003` syntax error | 21 |
| XML result differs from the expected file (XMLUnit `assertXMLEqual`) | 19 |
| `fn:doc`/`fn:document-uri` on documents the harness cannot resolve: `FODC0002` | 16 |

## Per-class results (`xerces-2.12.3`)

| Test class | Tests | Failed | Errors |
|---|---|---|---|
| `test.Bug269833` | 1 |  |  |
| `test.KindTestSITest` | 5 |  |  |
| `test.LiteralUtilsTest` | 6 |  |  |
| `test.TestBugs` | 110 |  | 1 |
| `test.TestMinMax` | 6 |  |  |
| `test.TestSumAvg` | 5 |  |  |
| `test.TestXPath20` | 8 |  |  |
| `test.XPathDecimalFormatTest` | 5 |  |  |
| `testsuite.core.AbbrAxesTest` | 21 | 9 |  |
| `testsuite.core.AxesTest` | 183 |  |  |
| `testsuite.core.Base64BinaryEQTest` | 24 |  |  |
| `testsuite.core.BooleanEqualTest` | 41 |  |  |
| `testsuite.core.BooleanGTTest` | 36 |  |  |
| `testsuite.core.BooleanLTTest` | 36 |  |  |
| `testsuite.core.CombNodeSeqTest` | 1 |  |  |
| `testsuite.core.CondExprTest` | 13 | 2 |  |
| `testsuite.core.DurationEQTest` | 69 |  |  |
| `testsuite.core.ExternalContextExprTest` | 24 |  |  |
| `testsuite.core.FilterExprTest` | 22 | 2 |  |
| `testsuite.core.ForExprWithTest` | 4 |  |  |
| `testsuite.core.ForExprWithoutTest` | 17 | 3 |  |
| `testsuite.core.GenCompEqTest` | 48 |  |  |
| `testsuite.core.GenCompGTEQTest` | 49 |  |  |
| `testsuite.core.GenCompGTTest` | 48 |  |  |
| `testsuite.core.GenCompLTEQTest` | 49 |  |  |
| `testsuite.core.GenCompLTTest` | 49 |  |  |
| `testsuite.core.GenCompNETest` | 48 |  |  |
| `testsuite.core.HexBinaryEQTest` | 24 |  |  |
| `testsuite.core.InternalContextExprTest` | 21 |  |  |
| `testsuite.core.LiteralsTest` | 65 |  |  |
| `testsuite.core.LogicExprTest` | 318 |  |  |
| `testsuite.core.NameTestTest` | 5 |  |  |
| `testsuite.core.NodeAfterTest` | 15 |  |  |
| `testsuite.core.NodeBeforeTest` | 13 |  |  |
| `testsuite.core.NodeNameFuncTest` | 3 |  |  |
| `testsuite.core.NodeSameTest` | 15 |  |  |
| `testsuite.core.NodeTestTest` | 24 | 3 |  |
| `testsuite.core.ParenExprTest` | 12 |  |  |
| `testsuite.core.PredicatesTest` | 43 | 5 |  |
| `testsuite.core.PrefixFromQNameTest` | 20 |  |  |
| `testsuite.core.QNameEQTest` | 26 |  |  |
| `testsuite.core.QuantExprTest` | 65 |  |  |
| `testsuite.core.QuantExprWithTest` | 1 |  |  |
| `testsuite.core.RangeExprTest` | 27 |  |  |
| `testsuite.core.ReturnExprTest` | 15 | 5 |  |
| `testsuite.core.SeqExceptTest` | 21 | 6 |  |
| `testsuite.core.SeqExprCastTest` | 717 |  |  |
| `testsuite.core.SeqExprCastableTest` | 648 |  |  |
| `testsuite.core.SeqExprInstanceOfTest` | 176 |  |  |
| `testsuite.core.SeqIntersectTest` | 22 | 4 |  |
| `testsuite.core.SeqUnionTest` | 22 | 14 |  |
| `testsuite.core.SequenceTypeSyntaxTest` | 21 |  |  |
| `testsuite.core.UnabbrAxesTest` | 26 | 12 |  |
| `testsuite.core.XQueryCommentTest` | 11 |  |  |
| `testsuite.core.commaOpTest` | 51 | 4 |  |
| `testsuite.dates.DateAddDTDTest` | 20 |  |  |
| `testsuite.dates.DateAddYMDTest` | 20 |  |  |
| `testsuite.dates.DateEQTest` | 20 |  |  |
| `testsuite.dates.DateEdgeCasesTest` | 7 | 2 |  |
| `testsuite.dates.DateGTTest` | 24 |  |  |
| `testsuite.dates.DateLTTest` | 24 |  |  |
| `testsuite.dates.DateSubtractDTDTest` | 20 |  |  |
| `testsuite.dates.DateSubtractYMDTest` | 22 |  |  |
| `testsuite.dates.DateTimeAddDTDTest` | 20 |  |  |
| `testsuite.dates.DateTimeEQTest` | 20 |  |  |
| `testsuite.dates.DateTimeGTTest` | 22 |  |  |
| `testsuite.dates.DateTimeLTTest` | 22 |  |  |
| `testsuite.dates.DateTimeSubtractDTDTest` | 20 |  |  |
| `testsuite.dates.DateTimeSubtractYMDTest` | 20 |  |  |
| `testsuite.dates.DatesSubtractTest` | 19 |  |  |
| `testsuite.dates.DayTimeDurationAddTest` | 21 |  |  |
| `testsuite.dates.DayTimeDurationDivideDTDTest` | 17 |  |  |
| `testsuite.dates.DayTimeDurationDivideTest` | 20 |  |  |
| `testsuite.dates.DayTimeDurationGTTest` | 22 |  |  |
| `testsuite.dates.DayTimeDurationLTTest` | 22 |  |  |
| `testsuite.dates.DayTimeDurationMultiplyTest` | 23 |  |  |
| `testsuite.dates.DayTimeDurationSubtractTest` | 20 |  |  |
| `testsuite.dates.TimeAddDTDTest` | 21 |  |  |
| `testsuite.dates.TimeEQTest` | 20 |  |  |
| `testsuite.dates.TimeGTTest` | 24 |  |  |
| `testsuite.dates.TimeLTTest` | 24 |  |  |
| `testsuite.dates.TimeSubtractDTDTest` | 21 |  |  |
| `testsuite.dates.TimeSubtractTest` | 21 |  |  |
| `testsuite.dates.YearMonthDurationAddDTTest` | 20 |  |  |
| `testsuite.dates.YearMonthDurationAddTest` | 21 |  |  |
| `testsuite.dates.YearMonthDurationDivideTest` | 21 |  |  |
| `testsuite.dates.YearMonthDurationDivideYMDTest` | 21 |  |  |
| `testsuite.dates.YearMonthDurationGTTest` | 22 |  |  |
| `testsuite.dates.YearMonthDurationLTTest` | 22 |  |  |
| `testsuite.dates.YearMonthDurationMultiplyTest` | 24 |  |  |
| `testsuite.dates.YearMonthDurationSubtractTest` | 21 |  |  |
| `testsuite.dates.dateTimesSubtractTest` | 19 |  |  |
| `testsuite.dates.gDayEQTest` | 23 |  |  |
| `testsuite.dates.gMonthDayEQTest` | 23 |  |  |
| `testsuite.dates.gMonthEQTest` | 23 |  |  |
| `testsuite.dates.gYearEQTest` | 24 |  |  |
| `testsuite.dates.gYearMonthEQTest` | 24 |  |  |
| `testsuite.functions.ABSFuncTest` | 125 |  |  |
| `testsuite.functions.AdjDateTimeToTimezoneFuncTest` | 24 |  |  |
| `testsuite.functions.AdjDateToTimezoneFuncTest` | 18 |  |  |
| `testsuite.functions.AdjTimeToTimezoneFuncTest` | 19 |  |  |
| `testsuite.functions.BaseURIFuncTest` | 3 |  |  |
| `testsuite.functions.CeilingFuncTest` | 39 |  |  |
| `testsuite.functions.CodepointEqualTest` | 21 |  |  |
| `testsuite.functions.CodepointToStringFuncTest` | 20 |  |  |
| `testsuite.functions.ConcatFuncTest` | 82 |  |  |
| `testsuite.functions.ContainsFuncTest` | 21 |  |  |
| `testsuite.functions.ContextCurrentDateFuncTest` | 21 |  |  |
| `testsuite.functions.ContextCurrentDatetimeFuncTest` | 23 |  |  |
| `testsuite.functions.ContextCurrentTimeFuncTest` | 20 |  |  |
| `testsuite.functions.ContextDefaultCollationFuncTest` | 2 |  |  |
| `testsuite.functions.ContextImplicitTimezoneFuncTest` | 23 |  |  |
| `testsuite.functions.ContextLastFuncTest` | 22 | 1 |  |
| `testsuite.functions.ContextPositionFuncTest` | 22 | 1 |  |
| `testsuite.functions.DataFuncTest` | 39 |  |  |
| `testsuite.functions.DateTimeFuncTest` | 31 |  |  |
| `testsuite.functions.DayFromDateFuncTest` | 22 |  |  |
| `testsuite.functions.DayFromDateTimeFuncTest` | 22 |  |  |
| `testsuite.functions.DaysFromDurationFuncTest` | 23 |  |  |
| `testsuite.functions.DocumentURIFuncTest` | 11 | 6 |  |
| `testsuite.functions.EncodeURIfuncTest` | 23 |  |  |
| `testsuite.functions.EndsWithFuncTest` | 21 |  |  |
| `testsuite.functions.ErrorFuncTest` | 26 |  |  |
| `testsuite.functions.EscapeHTMLURIFuncTest` | 27 |  |  |
| `testsuite.functions.FalseFuncTest` | 21 |  |  |
| `testsuite.functions.FloorFuncTest` | 39 |  |  |
| `testsuite.functions.HoursFromDateTimeFuncTest` | 22 |  |  |
| `testsuite.functions.HoursFromDurationFuncTest` | 23 |  |  |
| `testsuite.functions.HoursFromTimeFuncTest` | 22 |  |  |
| `testsuite.functions.IRIToURIfuncTest` | 32 |  |  |
| `testsuite.functions.InScopePrefixesFuncTest` | 3 |  |  |
| `testsuite.functions.LocalNameFromQNameFuncTest` | 7 |  |  |
| `testsuite.functions.LowerCaseFuncTest` | 20 |  |  |
| `testsuite.functions.MatchesFuncTest` | 49 |  |  |
| `testsuite.functions.MinutesFromDateTimeFuncTest` | 22 |  |  |
| `testsuite.functions.MinutesFromDurationFuncTest` | 24 |  |  |
| `testsuite.functions.MinutesFromTimeFuncTest` | 22 |  |  |
| `testsuite.functions.MonthFromDateFuncTest` | 22 |  |  |
| `testsuite.functions.MonthFromDateTimeFuncTest` | 22 |  |  |
| `testsuite.functions.MonthsFromDurationFuncTest` | 23 |  |  |
| `testsuite.functions.NameFuncTest` | 21 |  |  |
| `testsuite.functions.NamespaceURIFromQNameFuncTest` | 7 |  |  |
| `testsuite.functions.NilledFuncTest` | 3 |  |  |
| `testsuite.functions.NodeLangFuncTest` | 25 |  |  |
| `testsuite.functions.NodeLocalNameFuncTest` | 3 |  |  |
| `testsuite.functions.NodeNamespaceURIFuncTest` | 5 |  |  |
| `testsuite.functions.NodeNumberFuncTest` | 43 |  |  |
| `testsuite.functions.NodeRootFuncTest` | 5 |  |  |
| `testsuite.functions.NormalizeSpaceFuncTest` | 26 |  |  |
| `testsuite.functions.NormalizeUnicodeFuncTest` | 21 |  |  |
| `testsuite.functions.NotFuncTest` | 60 |  |  |
| `testsuite.functions.ReplaceFuncTest` | 42 |  |  |
| `testsuite.functions.ResolveQNameFuncTest` | 12 |  |  |
| `testsuite.functions.ResolveURIFuncTest` | 23 |  |  |
| `testsuite.functions.RoundEvenFuncTest` | 39 |  |  |
| `testsuite.functions.RoundFuncTest` | 39 |  |  |
| `testsuite.functions.SecondsFromDateTimeFuncTest` | 22 |  |  |
| `testsuite.functions.SecondsFromDurationFuncTest` | 24 |  |  |
| `testsuite.functions.SecondsFromTimeFuncTest` | 22 |  |  |
| `testsuite.functions.SeqAVGFuncTest` | 172 |  |  |
| `testsuite.functions.SeqBooleanFuncTest` | 90 |  |  |
| `testsuite.functions.SeqCollectionFuncTest` | 9 | 2 |  |
| `testsuite.functions.SeqCountFuncTest` | 39 |  |  |
| `testsuite.functions.SeqDeepEqualFuncTest` | 96 |  |  |
| `testsuite.functions.SeqDistinctValuesFuncTest` | 71 |  |  |
| `testsuite.functions.SeqDocFuncTest` | 15 | 10 |  |
| `testsuite.functions.SeqExactlyOneFuncTest` | 40 |  |  |
| `testsuite.functions.SeqExistsFuncTest` | 39 |  |  |
| `testsuite.functions.SeqIDFuncTest` | 20 | 2 |  |
| `testsuite.functions.SeqIDREFFuncTest` | 2 |  |  |
| `testsuite.functions.SeqIndexOfFuncTest` | 22 |  |  |
| `testsuite.functions.SeqInsertBeforeFuncTest` | 20 |  |  |
| `testsuite.functions.SeqMAXFuncTest` | 107 |  |  |
| `testsuite.functions.SeqMINFuncTest` | 107 |  |  |
| `testsuite.functions.SeqOneOrMoreFuncTest` | 40 |  |  |
| `testsuite.functions.SeqRemoveFuncTest` | 20 |  |  |
| `testsuite.functions.SeqReverseFuncTest` | 39 |  |  |
| `testsuite.functions.SeqSUMFuncTest` | 165 |  |  |
| `testsuite.functions.SeqSubsequenceFuncTest` | 23 |  |  |
| `testsuite.functions.SeqUnorderedFuncTest` | 23 |  |  |
| `testsuite.functions.SeqZeroOrOneFuncTest` | 40 |  |  |
| `testsuite.functions.StartsWithFuncTest` | 21 |  |  |
| `testsuite.functions.StaticBaseURIFuncTest` | 14 |  |  |
| `testsuite.functions.StringFuncTest` | 42 |  |  |
| `testsuite.functions.StringJoinFuncTest` | 26 |  |  |
| `testsuite.functions.StringLengthFuncTest` | 21 |  |  |
| `testsuite.functions.StringToCodepointFuncTest` | 22 |  |  |
| `testsuite.functions.SubstringAfterFuncTest` | 21 |  |  |
| `testsuite.functions.SubstringBeforeFuncTest` | 21 |  |  |
| `testsuite.functions.SubstringFuncTest` | 21 |  |  |
| `testsuite.functions.SurrogatesTest` | 15 |  |  |
| `testsuite.functions.TimezoneFromDateFuncTest` | 20 |  |  |
| `testsuite.functions.TimezoneFromDateTimeFuncTest` | 20 |  |  |
| `testsuite.functions.TimezoneFromTimeFuncTest` | 20 |  |  |
| `testsuite.functions.TokenizeFuncTest` | 30 |  |  |
| `testsuite.functions.TraceFuncTest` | 21 |  |  |
| `testsuite.functions.TranslateFuncTest` | 24 |  |  |
| `testsuite.functions.TrueFuncTest` | 21 |  |  |
| `testsuite.functions.UpperCaseFuncTest` | 20 |  |  |
| `testsuite.functions.YearFromDateFuncTest` | 22 |  |  |
| `testsuite.functions.YearFromDateTimeFuncTest` | 22 |  |  |
| `testsuite.functions.YearsFromDurationFuncTest` | 23 |  |  |
| `testsuite.functions.compareFuncTest` | 27 |  |  |
| `testsuite.numeric.NumericAddTest` | 59 |  |  |
| `testsuite.numeric.NumericDivideTest` | 56 |  |  |
| `testsuite.numeric.NumericEqualTest` | 131 |  |  |
| `testsuite.numeric.NumericGTTest` | 65 |  |  |
| `testsuite.numeric.NumericIntegerDivideTest` | 50 |  |  |
| `testsuite.numeric.NumericLTTest` | 130 |  |  |
| `testsuite.numeric.NumericModTest` | 23 |  |  |
| `testsuite.numeric.NumericMultiplyTest` | 40 |  |  |
| `testsuite.numeric.NumericSubtractTest` | 63 |  |  |
| `testsuite.numeric.NumericUnaryMinusTest` | 39 |  |  |
| `testsuite.numeric.NumericUnaryPlusTest` | 39 |  |  |
| `testsuite.schema.CatalogTest` | 3 |  |  |
| `testsuite.schema.MiscFunctionsTest` | 19 |  |  |
| `testsuite.schema.NotationEQSITest` | 22 | 6 |  |
| `testsuite.schema.NumericEqualSITest` | 2 |  |  |
| `testsuite.schema.STAxesTest` | 21 | 15 |  |
| `testsuite.schema.SeqExprCastSITest` | 48 |  |  |
| `testsuite.schema.UseCaseNSTest` | 2 | 2 |  |
| `testsuite.schema.UseCaseSEQTest` | 2 | 1 |  |
| `testsuite.schema.UseCaseSGMLTest` | 7 | 3 |  |
| `testsuite.schema.UseCaseSTRINGTest` | 1 | 1 |  |
| `testsuite.schema.UseCaseTREETest` | 1 |  |  |
| `testsuite.schema.UserDefinedSITest` | 10 |  |  |
| `testsuite.schema.ValidateExpressionTest` | 22 | 21 |  |
| `testsuite.schema.ancestorAxisTest` | 1 |  |  |
| `testsuite.schema.ancestorOrSelfAxisTest` | 1 |  |  |
| `testsuite.schema.followingSiblingAxisTest` | 1 |  |  |
| `testsuite.schema.precedingSiblingAxisTest` | 1 |  |  |
| **Total** | **8356** | **142** | **1** |
