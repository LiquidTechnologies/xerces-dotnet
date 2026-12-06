# tools/port — the Java → C# conversion tooling

These scripts regenerate the converted (not hand-written) C# files from the Java sources. The
method, and what each tool fixes, is described in
[docs/PortingConventions.md §8](../../docs/PortingConventions.md#8-tools-analyzers-and-build-rules).

## Layout

| Path | What |
|---|---|
| `j2cs.py` | the converter: `index` (symbol index over the Java sources) and `convert` |
| `fix_compile.py` | compiler-driven fixer: reads `dotnet build` output, fixes what needs type information |
| `fix_analyzers.py` | analyzer/warning fixer: reads `dotnet build` output |
| `diag.py`, `errsum.py` | summaries of build diagnostics |
| `deps.py` | a phase's file list as the dependency closure of seed classes |
| `edit.py` | `edit(path, [(old, new), ...])`: the exact-match replacement the hand-fix scripts use |
| `portenv.py` | the locations below |
| `xerces/` | Xerces-J configuration: scopes, phase lists, hand-fix scripts, `pipeline.sh`, `samples.sh` |
| `xpath2/` | the same for xercesj/xpath20 (the XPath 2.0 engine) and the CUP runtime |

Per library (`xerces/`):

- `xerces-scope.txt`, `apis-port.txt`: the Java files that are ported (they make up the index).
- `apis-scope.txt`: the full API (xml-commons) file list, for reference.
- `raw-generics.txt`: per-Java-file source replacements applied before parsing.
- `lists/phaseN.txt`, `lists/xsd11.txt`, `lists/samples-*.txt`: the files each phase converts
  (`xsd11`: the files the XML Schema 1.1 merge added, see `docs/Xsd11Merge.md`).
- `phaseN/pN_*.py`, `xsd11/x11_*.py`, `samples/ps_*.py`: the hand fixes, applied in name order after conversion.
  Each is an exact before/after replacement against the converter output, so a fix that no
  longer matches fails loudly. Never hand-edit a converted file: add or change a script.

## Locations

| Name | Default | Override |
|---|---|---|
| REPO | the checkout containing this folder | — |
| WORK | `../ClaudeWork` next to the repo | `XERCES_PORT_WORK` |
| TEMP | `../ClaudeTemp` next to the repo | `XERCES_PORT_TEMP` |

WORK holds the Java reference sources, which are not in this repository. `bash tools/setup-work.sh`
makes it from pinned commits and checksums (`--download` also fetches the CUP sources jar and the W3C
suites):

- `xerces-j/` — the Xerces-J tree the port is made from (`src/`, `samples/`, `tests/`). It is
  `main` 2.12.3 merged with the XML Schema 1.1 branch (`SOURCE_COMMIT.txt`; `docs/Xsd11Merge.md`).
  The XML Schema 1.1 files use the XPath 2.0 engine, so `xerces/pipeline.sh` also indexes `xpath20-j`
  and `cup-j`.
- `xerces-j-2.12.3/` — plain 2.12.3 (`d1046958`), still used by the XPath 2.0 oracle scripts.
- `xml-apis-src/` — the xml-commons-external API sources (`org.w3c.dom`, `org.xml.sax`, `javax.xml`).
- `xpath20-j/` — xercesj/xpath20 (see `SOURCE.txt` there for the commit).
- `cup-j/` — the CUP 0.10k runtime sources (`java_cup/runtime`, from the
  `edu.princeton.cup:java-cup:10k` sources jar; see `SOURCE.txt` and the licence there).

TEMP receives the index, the converted files and build logs; it can be emptied at any time.

## Regenerating

From Git Bash (Python 3 and the .NET SDK on the path), in the repository root:

```sh
bash tools/port/xerces/pipeline.sh          # the library (all phases; or name some: 5 6)
bash tools/port/xerces/samples.sh           # the samples, after the library
bash tools/port/xpath2/pipeline.sh          # the CUP runtime and the XPath 2.0 engine, after the library
bash tools/port/xpath2/tests.sh             # the engine's converted tests, after the engine
bash tools/port/xpath2/sample.sh            # the engine's xpath2client sample, after the engine
bash tools/port/xerces/xsd11tests.sh        # the XML Schema 1.1 JUnit tests, after the library
git status                                  # nothing under src/, samples/ or tests/ should change
```

`xerces/xsd11tests.sh` converts Xerces-J's XML Schema 1.1 JUnit tests (the `xerces-dotnet-tests`
checkout next to the repository, branch `xml-schema-1.1-tests`, or `XERCES_XSD11_TESTS`;
`xsd11tests-scope.txt`, `lists/xsd11tests.txt`) into `tests/LiquidTechnologies.Xerces.Tests/Xsd11`
(namespace `LiquidTechnologies.Xerces.Tests.Xsd11`) with the hand fixes `xsd11tests/xt11_*.py`, and
copies their `data/` to `TestFiles/xsd11-data`. The index used for them includes the tests;
`check_index.py` checks that this changes no Xerces or engine naming decision.

`xpath2/` holds `xpath2-scope.txt` and `cup-scope.txt` (indexed with the Xerces scope, so engine
code can refer to Xerces types; `check_index.py` fails the run if that would change a Xerces naming
decision), `lists/cup.txt` and `lists/phase<P>.txt` (the engine files each phase converts), the hand
fixes `cup/x_cup_*.py` and `phase<P>/x<P>_*.py`, and `UnicodeBlocksGen.java` (writes the Unicode
block table of the hand-written regex from the JDK). `tests.sh` converts the engine's tests
(`tests-scope.txt`, `lists/tests.txt`) into `tests/LiquidTechnologies.XPath2.Tests/Processor` with the
hand fixes `tests/xT_*.py`; the index used for them includes the tests, and `check_index.py` checks
that this changes no engine or Xerces naming decision. `sample.sh` does the same for the
`xpath2client` sample (`sample-scope.txt`, `lists/sample.txt`, hand fixes `sample/xS_*.py`) into
`samples/LiquidTechnologies.XPath2.Samples`.

Files containing `PORT-HANDWRITTEN` are never deleted or overwritten by the pipeline.
