#!/bin/bash
# Regenerate the converted XPath 2.0 engine files (xercesj/xpath20) and the CUP parser runtime:
# index the Java sources (APIs, Xerces, engine, CUP) -> convert the lists -> copy into
# src/LiquidTechnologies.Xerces (XPath2/..., JavaCup/Runtime) -> replay the hand-fix scripts ->
# compiler-driven fixer -> analyzer fixer -> report diagnostics. See tools/port/README.md.
# usage: bash tools/port/xpath2/pipeline.sh [phases...]   (default: every phase with a list)
#   lists/cup.txt        java_cup runtime files (root WORK/cup-j), converted in every run
#   lists/phase<P>.txt   engine files (root: the engine's src), hand fixes in phase<P>/x<P>_*.py
# Run after tools/port/xerces/pipeline.sh when both are regenerated (they share the project).
set -e
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PORT="$(cd "$HERE/.." && pwd)"
REPO="$(cd "$PORT/../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
ENGINE_REL="xpath20-j/webtools.sourceediting.xpath/bundles/org.eclipse.wst.xml.xpath2.processor/src"
X="$REPO/src/LiquidTechnologies.Xerces"
if [ $# -gt 0 ]; then
  PHASES="$*"
else
  PHASES="$(ls "$HERE"/lists/phase*.txt 2>/dev/null | sed -E 's#.*/phase(.*)\.txt#\1#' | sort | tr '\n' ' ')"
fi
CUP_LIST="$(tr -d '\r' < "$HERE/lists/cup.txt")"
LISTS=""
for p in $PHASES; do LISTS="$LISTS $(tr -d '\r' < "$HERE/lists/phase$p.txt")"; done
mkdir -p "$TEMP/xp2conv"
find "$TEMP/xp2conv" -type f -delete 2>/dev/null || true
# relative roots: MSYS would rewrite an absolute "D:/a:D:/b" argument as a Windows path list
rel() { realpath --relative-to="$WORK" "$1"; }
(cd "$WORK" && python "$PORT/j2cs.py" index -o "$TEMP/xpath2-index.json" \
  "xml-apis-src:$(rel "$PORT/xerces/apis-port.txt")" "xerces-j/src:$(rel "$PORT/xerces/xerces-scope.txt")" \
  "$ENGINE_REL:$(rel "$HERE/xpath2-scope.txt")" "cup-j:$(rel "$HERE/cup-scope.txt")" | tail -1)
# the converter's naming tables are global: the engine must not change a Xerces naming decision
(cd "$WORK" && python "$PORT/j2cs.py" index -o "$TEMP/xerces-index.json" \
  "xml-apis-src:$(rel "$PORT/xerces/apis-port.txt")" "xerces-j/src:$(rel "$PORT/xerces/xerces-scope.txt")" > /dev/null 2>&1)
python "$HERE/check_index.py" "$TEMP/xerces-index.json" "$TEMP/xpath2-index.json"
python "$PORT/j2cs.py" convert --index "$TEMP/xpath2-index.json" --root "$WORK/cup-j" --out "$TEMP/xp2conv" --strip-ns LiquidTechnologies $CUP_LIST | tail -1
if [ -n "${LISTS// }" ]; then
  python "$PORT/j2cs.py" convert --index "$TEMP/xpath2-index.json" --root "$WORK/$ENGINE_REL" --out "$TEMP/xp2conv" --strip-ns LiquidTechnologies $LISTS | tail -1
fi
# one folder per top-level namespace under LiquidTechnologies (XPath2, JavaCup)
for d in "$TEMP"/xp2conv/*/; do
  n=$(basename "$d")
  mkdir -p "$X/$n"
  grep -rL 'PORT-HANDWRITTEN' --include='*.cs' "$X/$n" | xargs -r rm -f
  cp -r "$TEMP/xp2conv/$n/." "$X/$n/"
done
for f in $(ls "$HERE"/cup/x_cup_*.py 2>/dev/null | sort); do python "$f" > /dev/null; done
for p in $PHASES; do
  for f in $(ls "$HERE"/phase$p/x${p}_*.py 2>/dev/null | sort); do python "$f" > /dev/null; done
done
for i in 1 2 3 4 5 6; do
  dotnet build "$X/LiquidTechnologies.Xerces.csproj" -f netstandard2.0 > "$TEMP/xb.txt" 2>&1 || true
  python "$PORT/fix_compile.py" < "$TEMP/xb.txt" | tail -1
done
for i in 1 2; do
  dotnet build --no-incremental "$X/LiquidTechnologies.Xerces.csproj" -f netstandard2.0 > "$TEMP/xb.txt" 2>&1 || true
  python "$PORT/fix_analyzers.py" < "$TEMP/xb.txt" | tail -1
done
dotnet build --no-incremental "$X/LiquidTechnologies.Xerces.csproj" -f netstandard2.0 > "$TEMP/xb.txt" 2>&1 || true
python "$PORT/diag.py" < "$TEMP/xb.txt" | tail -1
