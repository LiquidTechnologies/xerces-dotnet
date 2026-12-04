#!/bin/bash
# Regenerate every converted Xerces file: index the Java sources -> convert the phase lists -> copy
# into src/LiquidTechnologies.Xerces -> replay each phase's hand-fix scripts in order -> compiler-driven
# fixer -> analyzer fixer -> report diagnostics. See tools/port/README.md.
# usage: bash tools/port/xerces/pipeline.sh [phases...]   (all: 2 3 4 5 6 7 8)
set -e
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PORT="$(cd "$HERE/.." && pwd)"
REPO="$(cd "$PORT/../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
PHASES="${*:-2 3 4 5 6 7 8}"
X="$REPO/src/LiquidTechnologies.Xerces"
mkdir -p "$TEMP/conv"
LISTS=""
for p in $PHASES; do LISTS="$LISTS $(tr -d '\r' < "$HERE/lists/phase$p.txt")"; done
# the converter's symbol index over the Java sources (rebuilt each run: about 15 seconds)
# relative roots: MSYS would rewrite an absolute "D:/a:D:/b" argument as a Windows path list
(cd "$WORK" && python "$PORT/j2cs.py" index -o "$TEMP/xerces-index.json" "xml-apis-src:$(realpath --relative-to="$WORK" "$HERE/apis-port.txt")" "xerces-j/src:$(realpath --relative-to="$WORK" "$HERE/xerces-scope.txt")" | tail -1)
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
  for f in $(ls "$HERE"/phase$p/p${p}_*.py 2>/dev/null | sort); do python "$f" > /dev/null; done
done
for i in 1 2 3 4 5 6; do
  dotnet build "$X/LiquidTechnologies.Xerces.csproj" > "$TEMP/b.txt" 2>&1 || true
  python "$PORT/fix_compile.py" < "$TEMP/b.txt" | tail -1
done
for i in 1 2; do
  dotnet build --no-incremental "$X/LiquidTechnologies.Xerces.csproj" > "$TEMP/b.txt" 2>&1 || true
  python "$PORT/fix_analyzers.py" < "$TEMP/b.txt" | tail -1
done
dotnet build --no-incremental "$X/LiquidTechnologies.Xerces.csproj" > "$TEMP/b.txt" 2>&1 || true
python "$PORT/diag.py" < "$TEMP/b.txt" | tail -1
