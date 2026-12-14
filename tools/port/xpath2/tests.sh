#!/bin/bash
# Regenerate the converted xercesj/xpath20 tests (org.eclipse.wst.xml.xpath2.processor.tests): index the
# Java sources with the tests -> convert lists/tests.txt -> copy into tests/LiquidTechnologies.XPath2.Tests
# (Processor/...) -> replay the hand-fix scripts tests/xT_*.py -> compiler-driven fixer -> analyzer
# fixer -> report diagnostics. Run after pipeline.sh (the tests build against the engine).
# See tools/port/README.md.
# usage: bash tools/port/xpath2/tests.sh
set -e
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PORT="$(cd "$HERE/.." && pwd)"
REPO="$(cd "$PORT/../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
ENGINE_REL="xpath20-j/webtools.sourceediting.xpath/bundles/org.eclipse.wst.xml.xpath2.processor/src"
TESTS_REL="xpath20-j/webtools.sourceediting.xpath.tests/tests/org.eclipse.wst.xml.xpath2.processor.tests/src"
T="$REPO/tests/LiquidTechnologies.XPath2.Tests"
LIST="$(tr -d '\r' < "$HERE/lists/tests.txt")"
mkdir -p "$TEMP/xp2tconv"
find "$TEMP/xp2tconv" -type f -delete 2>/dev/null || true
rel() { realpath --relative-to="$WORK" "$1"; }
SPECS="xml-apis-src:$(rel "$PORT/xerces/apis-port.txt") xerces-j/src:$(rel "$PORT/xerces/xerces-scope.txt") $ENGINE_REL:$(rel "$HERE/xpath2-scope.txt") cup-j:$(rel "$HERE/cup-scope.txt")"
(cd "$WORK" && python "$PORT/j2cs.py" index -o "$TEMP/xpath2-index.json" $SPECS > /dev/null 2>&1)
(cd "$WORK" && python "$PORT/j2cs.py" index -o "$TEMP/xpath2-tests-index.json" $SPECS "$TESTS_REL:$(rel "$HERE/tests-scope.txt")" | tail -1)
# the tests must not change a naming decision of the engine or of Xerces
python "$HERE/check_index.py" "$TEMP/xpath2-index.json" "$TEMP/xpath2-tests-index.json"
python "$PORT/j2cs.py" convert --index "$TEMP/xpath2-tests-index.json" --root "$WORK/$TESTS_REL" --out "$TEMP/xp2tconv" \
  --strip-ns LiquidTechnologies.XPath2.Tests --tests $LIST | tail -1
grep -rL 'PORT-HANDWRITTEN' --include='*.cs' "$T/Processor" | xargs -r rm -f
cp -r "$TEMP/xp2tconv/." "$T/"
for f in $(ls "$HERE"/tests/xT_*.py 2>/dev/null | sort); do python "$f" > /dev/null; done
# the fixers get this project's diagnostics only: the build also reports the libraries' warnings on
# every target framework, and the fixes for those do not compile on netstandard2.0
own() { grep -F '\LiquidTechnologies.XPath2.Tests.csproj' "$1" || true; }
for i in 1 2 3 4; do
  # a full build each pass: an incremental one after a pass of fixes can miss the errors they uncover
  dotnet build --no-incremental "$T/LiquidTechnologies.XPath2.Tests.csproj" > "$TEMP/xtb.txt" 2>&1 || true
  own "$TEMP/xtb.txt" | python "$PORT/fix_compile.py" | tail -1
done
for i in 1 2; do
  dotnet build --no-incremental "$T/LiquidTechnologies.XPath2.Tests.csproj" > "$TEMP/xtb.txt" 2>&1 || true
  own "$TEMP/xtb.txt" | python "$PORT/fix_analyzers.py" | tail -1
done
dotnet build --no-incremental "$T/LiquidTechnologies.XPath2.Tests.csproj" > "$TEMP/xtb.txt" 2>&1 || true
python "$PORT/diag.py" < "$TEMP/xtb.txt" | tail -1
