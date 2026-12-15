#!/bin/bash
# Regenerate the converted samples: convert lists/samples-*.txt -> Java packages sax, dom, ... ->
# LiquidTechnologies.Samples.Sax/.Dom/... -> copy into samples/LiquidTechnologies.Samples ->
# samples/ps_*.py hand fixes -> compiler and analyzer fixers. See tools/port/README.md.
# Run after pipeline.sh (the samples build against the library).
set -e
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PORT="$(cd "$HERE/.." && pwd)"
REPO="$(cd "$PORT/../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
S="$REPO/samples/LiquidTechnologies.Samples"
LISTS="$(cat "$HERE"/lists/samples-*.txt | tr -d '\r')"
mkdir -p "$TEMP/samples"
find "$TEMP/samples" -type f -delete 2>/dev/null || true
# the library index plus the samples themselves (samples extend other samples)
echo "$LISTS" > "$TEMP/samples-scope.txt"
# relative roots: MSYS would rewrite an absolute "D:/a:D:/b" argument as a Windows path list
rel() { realpath --relative-to="$WORK" "$1"; }
(cd "$WORK" && python "$PORT/j2cs.py" index -o "$TEMP/samples-index.json" "xml-apis-src:$(rel "$HERE/apis-port.txt")" "xerces-j/src:$(rel "$HERE/xerces-scope.txt")" "xerces-j/samples:$(rel "$TEMP/samples-scope.txt")" | tail -1)
python "$PORT/j2cs.py" convert --index "$TEMP/samples-index.json" --root "$WORK/xerces-j/samples" --out "$TEMP/samples" $LISTS | tail -1
# Java packages sax, dom, jaxp, xni, simpletype, socket, xs -> LiquidTechnologies.Samples.Sax/.Dom/... (the default rule would give LiquidTechnologies.Xerces.Apis.Sax/...)
find "$TEMP/samples" -name '*.cs' -exec sed -b -i -E 's/LiquidTechnologies\.Xerces\.Apis\.(Sax|Dom|Jaxp|Xni|Simpletype|Socket|Xs)\b/LiquidTechnologies.Samples.\1/g' {} +
grep -rL 'PORT-HANDWRITTEN' --include='*.cs' "$S" | grep -v '/obj/\|/bin/' | xargs -r rm -f
cp -r "$TEMP/samples/LiquidTechnologies/Xerces/Apis/." "$S/"
for f in $(ls "$HERE"/samples/ps_*.py 2>/dev/null | sort); do python "$f" > /dev/null; done
# the fixers get this project's diagnostics only: the build also reports the libraries' warnings on
# every target framework, and the fixes for those do not compile on netstandard2.0
own() { grep -F '\LiquidTechnologies.Samples.csproj' "$1" || true; }
for i in 1 2 3 4; do
  dotnet build "$S/LiquidTechnologies.Samples.csproj" -f net8.0 > "$TEMP/sb.txt" 2>&1 || true
  own "$TEMP/sb.txt" | python "$PORT/fix_compile.py" | tail -1
done
dotnet build --no-incremental "$S/LiquidTechnologies.Samples.csproj" > "$TEMP/sb.txt" 2>&1 || true
own "$TEMP/sb.txt" | python "$PORT/fix_analyzers.py" | tail -1
dotnet build --no-incremental "$S/LiquidTechnologies.Samples.csproj" > "$TEMP/sb.txt" 2>&1 || true
python "$PORT/diag.py" < "$TEMP/sb.txt" | tail -1
