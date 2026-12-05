# XPath 2.0 engine: .NET test baseline (Phase F)

The xercesj/xpath20 tests converted to C# (`tests/LiquidTechnologies.XPath2.Tests/Processor`, by
`tools/port/xpath2/tests.sh`) run under `XPath2OracleTest`, which compares each test's outcome with
the Java oracle ([XPath2JavaBaseline.md](XPath2JavaBaseline.md), `Oracle/Java-xerces-2.12.3.txt`).
A test passes when .NET gives the same result as Java, including the 143 tests that fail or error in Java.

Run 2026-12-05, branch `xpath20-port`, environment as the oracle's (en-US, UTC; `JavaEnvironment`).
The .NET outcomes in the oracle's format are written to `XPath2-<tfm>.txt` in the test work folder.

## Summary

| | Tests | Same as Java | Different |
|---|---|---|---|
| net8.0 | 8,345 | 8,322 | 23 |
| net48 | 8,345 | 8,322 | 23 |

- 8,345 = the oracle's 8,356 tests minus the 11 of `LiteralUtilsTest` and `XPathDecimalFormatTest`,
  which were ported by hand as NUnit tests in Phase D (all pass, as in Java).
- Both frameworks differ from Java in the same 23 tests and for the same reasons; they differ from
  each other only in the wording of .NET's `ArgumentNullException` message.
- All 142 tests that fail in Java fail the same way in .NET, with the same actual value, including the
  19 XMLUnit comparisons (the `XmlUnit` stand-in reproduces XMLUnit 1.2's difference messages) and the
  serializer output of the 53 node-result tests.

## Differences and causes

| Cause | Tests | .NET outcome (Java: PASS unless noted) |
|---|---|---|
| **Java `HashMap` allows a `null` key; the converted `Hashtable` does not.** `DefaultStaticContext.Resolve_prefix(null)` (`QName.eq` resolving a QName with no prefix) and `Function_exists` / `Derives_from` (a QName with no namespace) throw `ArgumentNullException`. | 19: `QNameEQTest.test_op_qname_equal_1`–`6`, `15`–`20` (12, `cannot compare using method eq`); `TestBugs.testAttrNode_Test4`, `_Test6`, `testFnIndexOf_onQName1`–`3`, `testXPathInstanceOf4`; `SeqExprInstanceOfTest.test_k_SeqExprInstanceOf52`, `53` (7, `ArgumentNullException`) | ERROR |
| Very likely the same: `castable as STATUS`, a user-defined type in no namespace, is `false` (the exception is caught by `castable`). | `TestBugs.testBug_343224` | FAIL `false` |
| **Regex rewrite checks in a different order:** `fn:replace("abracadabra", ".*?", "$1")` must raise FORX0003 (the pattern matches the empty string) before the replacement string is checked; .NET raises FORX0004 (`$1` names no group). | `ReplaceFuncTest.test_fn_replace_6` | FAIL `FORX0004` |
| **Exception message from the JAXP API port:** `SchemaFactory.newInstance` of the XSD 1.1 language fails as in Java, but the ported API's message is the bare language URI. | `TestBugs.testBugFnSumOnDurationTypes` (ERROR in Java too) | ERROR `java.lang.IllegalArgumentException: http://www.w3.org/2001/XMLSchema/v1.1` |

These are the Phase G work list. None of them is in the test harness: each is reproduced through the
engine's public API. Until then they are listed in `XPath2OracleTest.KnownDifferences`: reported as
ignored (with the cause and both outcomes) while they differ, and as a failure once they match Java,
so the list cannot go stale.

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
