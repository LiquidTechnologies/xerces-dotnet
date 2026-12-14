# XPath 2.0 engine: .NET test baseline (Phases F and G)

The xercesj/xpath20 tests converted to C# (`tests/LiquidTechnologies.XPath2.Tests/Processor`, by
`tools/port/xpath2/tests.sh`) run under `XPath2OracleTest`, which compares each test's outcome with
the Java oracle ([XPath2JavaBaseline.md](XPath2JavaBaseline.md)). A test passes when .NET gives
the same result as Java, including the tests that fail in Java.

**Since the XSD 1.1 port (Xsd11PortPlan Phase 3)** the oracle is `Oracle/Java-xerces-xsd11.txt`.
That is the engine on the merged XSD 1.1 Xerces-J ([Xsd11JavaBaseline.md](Xsd11JavaBaseline.md)):
8,214 pass and 142 fail in Java.

On 2026-12-05 all 8,345 tests gave the same result as Java, on both net8.0 and net48, so
`KnownDifferences` is empty. The one difference described below is gone:
`TestBugs.testBugFnSumOnDurationTypes` builds an XSD 1.1 schema, which works now in both Java and
.NET, so the test passes in both.

The rest of this page records the Phase F/G run against `Oracle/Java-xerces-2.12.3.txt` (Xerces
2.12.3, without XSD 1.1).

Run 2026-12-05, branch `xpath20-port`, environment as the oracle's (en-US, UTC; `JavaEnvironment`).
The .NET outcomes in the oracle's format are written to `XPath2-<tfm>.txt` in the test work folder.

## Summary

| | Tests | Same as Java | Different |
|---|---|---|---|
| net8.0 | 8,345 | 8,344 | 1 (not a port defect) |
| net48 | 8,345 | 8,344 | 1 (not a port defect) |

- 8,345 = the oracle's 8,356 tests minus the 11 of `LiteralUtilsTest` and `XPathDecimalFormatTest`,
  which were ported by hand as NUnit tests in Phase D (all pass, as in Java).
- All 142 tests that fail in Java fail the same way in .NET, with the same actual value, including the
  19 XMLUnit comparisons (the `XmlUnit` stand-in reproduces XMLUnit 1.2's difference messages) and the
  serializer output of the 53 node-result tests.

## The remaining difference

| Test | Java | .NET | Why |
|---|---|---|---|
| `TestBugs.testBugFnSumOnDurationTypes` | ERROR `java.lang.IllegalArgumentException: No SchemaFactory that implements the schema language specified by: http://www.w3.org/2001/XMLSchema/v1.1 could be loaded` | ERROR `java.lang.IllegalArgumentException: http://www.w3.org/2001/XMLSchema/v1.1` | Both fail the same way (no XSD 1.1 schema factory). The oracle's JVM loads the JDK's own `javax.xml.validation` ahead of xml-apis, and the JDK words the message differently; `LiquidTechnologies.Xerces.Apis` is ported from Xerces' xml-apis source, which throws `new IllegalArgumentException(schemaLanguage)`. |

It was in `XPath2OracleTest.KnownDifferences` until the XSD 1.1 port made it pass in both. A test in
that list is reported as ignored while it differs, and as a failure once it matches Java, so the
list cannot go stale.

## Differences fixed in Phase G

Phase F found 23 differences. 22 were port defects, fixed in the converter and hand-fix scripts:

| Cause | Fix | Tests |
|---|---|---|
| Java `HashMap` allows a `null` key; the converted `Hashtable` throws `ArgumentNullException`. `DefaultStaticContext` keys function libraries by namespace and namespaces by prefix, and looks up QNames with no namespace or no prefix under `null` (in `QName.eq`, `castable as`, `instance of`, `fn:index-of`). | Compat `JavaNullKeyHashtable` (a `Hashtable` that accepts the `null` key), used for those two maps by `tools/port/xpath2/phaseD/xD_nullkeys.py`. | 21: `QNameEQTest.test_op_qname_equal_1`–`6`, `15`–`20`; `TestBugs.testAttrNode_Test4`, `_Test6`, `testBug_343224`, `testFnIndexOf_onQName1`–`3`, `testXPathInstanceOf4`; `SeqExprInstanceOfTest.test_k_SeqExprInstanceOf52`, `53` |
| `FnReplace` catches `IllegalArgumentException` (FORX0004) and then `IndexOutOfBoundsException` (FORX0003, e.g. `$1` naming no group). The .NET types they map to are related (`ArgumentOutOfRangeException` derives from `ArgumentException`), and `fix_compile` deleted the second clause as unreachable (CS0160). | `fix_compile` now moves such a clause ahead of the clause that covers it, and deletes it only when the covering clause is `catch (Exception)` (Java `RuntimeException`). FnReplace is the only file this changes. | `ReplaceFuncTest.test_fn_replace_6` |

## How the tests are run

- The tests keep JUnit 3's shape (`TestCase` stand-in, `setUp`/`tearDown`, `test*` methods) and are
  regenerated from the Java, not maintained by hand (PortingConventions §6).
- `XPath2OracleTest` reads the oracle file, finds each converted class and method (`test_x` →
  `Test_x`), runs `SetUp`, the test and `TearDown` as JUnit's `runBare` does, and writes the outcome
  as the Java oracle does: `PASS`, `FAIL <actual>` (a `ComparisonFailure`'s actual value, otherwise
  the assertion message), or `ERROR <Java class name>: <message>` (.NET exceptions under the Java name
  the converter maps them from). Folder paths in the text become `file:///XQTS/` and
  `file:///ProcessorTests/`, as in the oracle. On a mismatch the NUnit message carries the .NET
  exception with its stack trace.
- Data: the same `TestFiles/XQTS` and `TestFiles/ProcessorTests` folders the Java oracle reads.
