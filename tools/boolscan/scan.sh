#!/bin/bash
# Lists the places where the converted code turns a bool, double, float or object into text, where C#
# and Java can print different text (True/true, 1/1.0, culture-dependent numbers, null/""):
# string concatenation, +=, interpolation, ToString(), Convert.ToString, TextWriter/Console Write
# and StringBuilder.Append/Insert. Each site that can reach a message needs JavaString.ValueOf or
# JavaFloat.ToString (docs/PortingConventions.md §4.1). The output is a list to review by hand: most
# sites are debug output or text that is already formatted the Java way. Run it after taking in an
# upstream Xerces-J change.
#
# usage: bash tools/boolscan/scan.sh [output file]   (default: ../ClaudeTemp/boolscan.txt)
# Builds the libraries (Debug) first. Needs the netstandard.library 2.0.3 package in the NuGet cache,
# which every build of this repository restores.
set -e
REPO="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
OUT="${1:-$TEMP/boolscan.txt}"
mkdir -p "$(dirname "$OUT")"
NUGET="$(dotnet nuget locals global-packages -l | sed 's/^global-packages: //' | tr -d '\r')"
NS="$NUGET/netstandard.library/2.0.3/build/netstandard2.0/ref"
[ -d "$NS" ] || { echo "not found: $NS"; exit 1; }
dotnet build "$REPO/src/LiquidTechnologies.Xerces.SystemXml" -v q > /dev/null
dotnet build "$REPO/tools/boolscan" -v q > /dev/null
BIN="src/LiquidTechnologies.Xerces/bin/Debug/netstandard2.0"
: > "$OUT"
# each library is compiled from source against the others' built assemblies (the scanner leaves out
# the assembly with the scanned project's own name)
for p in LiquidTechnologies.Xerces LiquidTechnologies.Xerces.Apis; do
  echo "== $p" >> "$OUT"
  dotnet "$REPO/tools/boolscan/bin/Debug/net8.0/boolscan.dll" "$REPO/src/$p" "$NS" "$REPO/$BIN" >> "$OUT"
done
echo "$(grep -vc '^==' "$OUT") sites -> $OUT"
