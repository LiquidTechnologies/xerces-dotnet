#!/bin/bash
# Regenerate the converted xercesj/xpath20 xpath2client sample (org.eclipse.wst.xml.xpath2.client ->
# LiquidTechnologies.XPath2.Client): index the Java sources with the sample -> convert lists/sample.txt
# -> copy into samples/LiquidTechnologies.XPath2.Samples -> replay the hand-fix scripts sample/xS_*.py
# -> compiler-driven fixer -> analyzer fixer -> report diagnostics. Run after pipeline.sh (the sample
# builds against the engine). See tools/port/README.md.
# usage: bash tools/port/xpath2/sample.sh
set -e
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PORT="$(cd "$HERE/.." && pwd)"
REPO="$(cd "$PORT/../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
ENGINE_REL="xpath20-j/webtools.sourceediting.xpath/bundles/org.eclipse.wst.xml.xpath2.processor/src"
SAMPLE_REL="xpath20-j/xpath2client/src"
S="$REPO/samples/LiquidTechnologies.XPath2.Samples"
LIST="$(tr -d '\r' < "$HERE/lists/sample.txt")"
mkdir -p "$TEMP/xp2sconv"
find "$TEMP/xp2sconv" -type f -delete 2>/dev/null || true
rel() { realpath --relative-to="$WORK" "$1"; }
SPECS="xml-apis-src:$(rel "$PORT/xerces/apis-port.txt") xerces-j/src:$(rel "$PORT/xerces/xerces-scope.txt") $ENGINE_REL:$(rel "$HERE/xpath2-scope.txt") cup-j:$(rel "$HERE/cup-scope.txt")"
(cd "$WORK" && python "$PORT/j2cs.py" index -o "$TEMP/xpath2-index.json" $SPECS > /dev/null 2>&1)
(cd "$WORK" && python "$PORT/j2cs.py" index -o "$TEMP/xpath2-sample-index.json" $SPECS "$SAMPLE_REL:$(rel "$HERE/sample-scope.txt")" | tail -1)
# the sample must not change a naming decision of the engine or of Xerces
python "$HERE/check_index.py" "$TEMP/xpath2-index.json" "$TEMP/xpath2-sample-index.json"
python "$PORT/j2cs.py" convert --index "$TEMP/xpath2-sample-index.json" --root "$WORK/$SAMPLE_REL" --out "$TEMP/xp2sconv" \
  --strip-ns LiquidTechnologies.XPath2.Client $LIST | tail -1
find "$S" -maxdepth 1 -name '*.cs' | xargs -r grep -L 'PORT-HANDWRITTEN' | xargs -r rm -f
cp -r "$TEMP/xp2sconv/." "$S/"
for f in $(ls "$HERE"/sample/xS_*.py 2>/dev/null | sort); do python "$f" > /dev/null; done
# the fixers get this project's diagnostics only: the build also reports the libraries' warnings on
# every target framework, and the fixes for those do not compile on netstandard2.0
own() { grep -F '\LiquidTechnologies.XPath2.Samples.csproj' "$1" || true; }
for i in 1 2 3; do
  dotnet build --no-incremental "$S/LiquidTechnologies.XPath2.Samples.csproj" > "$TEMP/xsb.txt" 2>&1 || true
  own "$TEMP/xsb.txt" | python "$PORT/fix_compile.py" | tail -1
done
for i in 1 2; do
  dotnet build --no-incremental "$S/LiquidTechnologies.XPath2.Samples.csproj" > "$TEMP/xsb.txt" 2>&1 || true
  own "$TEMP/xsb.txt" | python "$PORT/fix_analyzers.py" | tail -1
done
dotnet build --no-incremental "$S/LiquidTechnologies.XPath2.Samples.csproj" > "$TEMP/xsb.txt" 2>&1 || true
python "$PORT/diag.py" < "$TEMP/xsb.txt" | tail -1
