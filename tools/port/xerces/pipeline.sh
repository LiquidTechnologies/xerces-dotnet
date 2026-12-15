#!/bin/bash
# Regenerate every converted Xerces file: index the Java sources -> convert the phase lists -> copy
# into src/LiquidTechnologies.Xerces -> replay each phase's hand-fix scripts in order -> compiler-driven
# fixer -> analyzer fixer -> report diagnostics. See tools/port/README.md.
# usage: bash tools/port/xerces/pipeline.sh [phases...]   (all: 2 3 4 5 6 7 8 xsd11)
#   phase N:  lists/phaseN.txt, hand fixes phaseN/pN_*.py
#   xsd11:    lists/xsd11.txt (the files the XML Schema 1.1 merge added), hand fixes xsd11/x11_*.py
# The XML Schema 1.1 files use the XPath 2.0 engine, so the index also covers the engine and the CUP
# runtime (as tools/port/xpath2/pipeline.sh does); check_index.py fails the run if that would change
# a Xerces naming decision.
set -e
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PORT="$(cd "$HERE/.." && pwd)"
REPO="$(cd "$PORT/../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
PHASES="${*:-2 3 4 5 6 7 8 xsd11}"
ENGINE_REL="xpath20-j/webtools.sourceediting.xpath/bundles/org.eclipse.wst.xml.xpath2.processor/src"
list() { if [ "$1" = xsd11 ]; then echo "$HERE/lists/xsd11.txt"; else echo "$HERE/lists/phase$1.txt"; fi; }
fixes() { if [ "$1" = xsd11 ]; then ls "$HERE"/xsd11/x11_*.py 2>/dev/null | sort; else ls "$HERE"/phase$1/p$1_*.py 2>/dev/null | sort; fi; }
X="$REPO/src/LiquidTechnologies.Xerces"
mkdir -p "$TEMP/conv"
LISTS=""
for p in $PHASES; do LISTS="$LISTS $(tr -d '\r' < "$(list "$p")")"; done
# the converter's symbol index over the Java sources (rebuilt each run: about 15 seconds)
# relative roots: MSYS would rewrite an absolute "D:/a:D:/b" argument as a Windows path list
rel() { realpath --relative-to="$WORK" "$1"; }
(cd "$WORK" && python "$PORT/j2cs.py" index -o "$TEMP/xerces-only-index.json" "xml-apis-src:$(rel "$HERE/apis-port.txt")" "xerces-j/src:$(rel "$HERE/xerces-scope.txt")" > /dev/null 2>&1)
(cd "$WORK" && python "$PORT/j2cs.py" index -o "$TEMP/xerces-index.json" "xml-apis-src:$(rel "$HERE/apis-port.txt")" "xerces-j/src:$(rel "$HERE/xerces-scope.txt")" \
  "$ENGINE_REL:$(rel "$PORT/xpath2/xpath2-scope.txt")" "cup-j:$(rel "$PORT/xpath2/cup-scope.txt")" | tail -1)
python "$PORT/xpath2/check_index.py" "$TEMP/xerces-only-index.json" "$TEMP/xerces-index.json"
find "$TEMP/conv" -type f -delete 2>/dev/null || true
python "$PORT/j2cs.py" convert --index "$TEMP/xerces-index.json" --root "$WORK/xerces-j/src" --out "$TEMP/conv" --strip-ns LiquidTechnologies $LISTS | tail -1
# one folder per top-level namespace under LiquidTechnologies (Xerces, Xml)
for d in "$TEMP"/conv/*/; do
  n=$(basename "$d")
  mkdir -p "$X/$n"
  grep -rL 'PORT-HANDWRITTEN' --include='*.cs' "$X/$n" | xargs -r rm -f
  cp -r "$TEMP/conv/$n/." "$X/$n/"
done
for p in $PHASES; do
  for f in $(fixes "$p"); do python "$f" > /dev/null; done
done
for i in 1 2 3 4 5 6; do
  dotnet build "$X/LiquidTechnologies.Xerces.csproj" -f netstandard2.0 > "$TEMP/b.txt" 2>&1 || true
  python "$PORT/fix_compile.py" < "$TEMP/b.txt" | tail -1
done
for i in 1 2; do
  dotnet build --no-incremental "$X/LiquidTechnologies.Xerces.csproj" -f netstandard2.0 > "$TEMP/b.txt" 2>&1 || true
  python "$PORT/fix_analyzers.py" < "$TEMP/b.txt" | tail -1
done
dotnet build --no-incremental "$X/LiquidTechnologies.Xerces.csproj" -f netstandard2.0 > "$TEMP/b.txt" 2>&1 || true
python "$PORT/diag.py" < "$TEMP/b.txt" | tail -1
