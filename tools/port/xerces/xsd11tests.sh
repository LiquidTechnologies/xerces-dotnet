#!/bin/bash
# Regenerate the converted XML Schema 1.1 JUnit tests of Xerces-J (the xerces-dotnet-tests checkout,
# branch xml-schema-1.1-tests: src/org/apache/xerces/tests, 371 tests) and copy their data:
# index the Java sources with the tests -> convert lists/xsd11tests.txt -> copy into
# tests/LiquidTechnologies.Xerces.Tests/Xsd11, and data/ into TestFiles/xsd11-data -> replay the
# hand-fix scripts xsd11tests/xt11_*.py -> compiler-driven fixer -> analyzer fixer -> report
# diagnostics. Run after pipeline.sh (the tests build against the library). Xsd11/Xsd11OracleTest
# runs them against the Java oracle.
# See tools/port/README.md.
# usage: bash tools/port/xerces/xsd11tests.sh
#   XERCES_XSD11_TESTS  the tests checkout (default: xerces-dotnet-tests next to the repository)
set -e
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PORT="$(cd "$HERE/.." && pwd)"
REPO="$(cd "$PORT/../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
TESTS="$(cd "${XERCES_XSD11_TESTS:-$REPO/../xerces-dotnet-tests}" && pwd)"
ENGINE_REL="xpath20-j/webtools.sourceediting.xpath/bundles/org.eclipse.wst.xml.xpath2.processor/src"
T="$REPO/tests/LiquidTechnologies.Xerces.Tests"
LIST="$(tr -d '\r' < "$HERE/lists/xsd11tests.txt")"
mkdir -p "$TEMP/x11tconv"
find "$TEMP/x11tconv" -type f -delete 2>/dev/null || true
# relative roots: MSYS would rewrite an absolute "D:/a:D:/b" argument as a Windows path list
rel() { realpath --relative-to="$WORK" "$1"; }
SPECS="xml-apis-src:$(rel "$HERE/apis-port.txt") xerces-j/src:$(rel "$HERE/xerces-scope.txt") $ENGINE_REL:$(rel "$PORT/xpath2/xpath2-scope.txt") cup-j:$(rel "$PORT/xpath2/cup-scope.txt")"
(cd "$WORK" && python "$PORT/j2cs.py" index -o "$TEMP/xerces-index.json" $SPECS > /dev/null 2>&1)
(cd "$WORK" && python "$PORT/j2cs.py" index -o "$TEMP/xsd11-tests-index.json" $SPECS "$(rel "$TESTS/src"):$(rel "$HERE/xsd11tests-scope.txt")" | tail -1)
# the tests must not change a naming decision of Xerces or the engine
python "$PORT/xpath2/check_index.py" "$TEMP/xerces-index.json" "$TEMP/xsd11-tests-index.json"
python "$PORT/j2cs.py" convert --index "$TEMP/xsd11-tests-index.json" --root "$TESTS/src" --out "$TEMP/x11tconv" \
  --strip-ns LiquidTechnologies.Xerces.Tests --tests $LIST | tail -1
mkdir -p "$T/Xsd11"
grep -rL 'PORT-HANDWRITTEN' --include='*.cs' "$T/Xsd11" | xargs -r rm -f
cp -r "$TEMP/x11tconv/." "$T/"
# the tests' data (1.4 MB), as in the checkout (copied to the test output as xsd11-data/)
rm -rf "$T/TestFiles/xsd11-data"
cp -r "$TESTS/data" "$T/TestFiles/xsd11-data"
for f in $(ls "$HERE"/xsd11tests/xt11_*.py 2>/dev/null | sort); do python "$f" > /dev/null; done
# the fixers get this project's diagnostics only: the build also reports the libraries' warnings on
# every target framework, and the fixes for those do not compile on netstandard2.0
own() { grep -F '\LiquidTechnologies.Xerces.Tests.csproj' "$1" || true; }
for i in 1 2 3 4; do
  # a full build each pass: an incremental one after a pass of fixes can miss the errors they uncover
  dotnet build --no-incremental "$T/LiquidTechnologies.Xerces.Tests.csproj" > "$TEMP/x11tb.txt" 2>&1 || true
  own "$TEMP/x11tb.txt" | python "$PORT/fix_compile.py" | tail -1
done
for i in 1 2; do
  dotnet build --no-incremental "$T/LiquidTechnologies.Xerces.Tests.csproj" > "$TEMP/x11tb.txt" 2>&1 || true
  own "$TEMP/x11tb.txt" | python "$PORT/fix_analyzers.py" | tail -1
done
dotnet build --no-incremental "$T/LiquidTechnologies.Xerces.Tests.csproj" > "$TEMP/x11tb.txt" 2>&1 || true
python "$PORT/diag.py" < "$TEMP/x11tb.txt" | tail -1
