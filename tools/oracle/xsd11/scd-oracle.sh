#!/bin/bash
# Java results of the XML Schema 1.1 branch's scd test programs (tests/scd of the merged Xerces-J;
# Ant does not run them: no class name ends in Test), for the hand-ported .NET tests (Xsd11PortPlan
# Phase 4):
#   - HasDefaultNamespace and HasTargetNamespace (mains): what they print, written to
#     tests/LiquidTechnologies.Xerces.Tests/Oracle/Scd/<name>.txt (compared by Scd/ScdProgramsTest);
#   - NoTargetNamespace (JUnit 3): the JUnit text runner's report, printed (3 of 4 pass;
#     testResolveString fails at NoTargetNamespace.java:62, which Scd/NoTargetNamespace checks).
# Run from the merged tree, as the programs open tests/scd/*.xsd relative to the current folder.
#
# usage: bash tools/oracle/xsd11/scd-oracle.sh
# Run build-java.sh first. Fixed environment: locale en-US, time zone UTC.
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO="$(cd "$HERE/../../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
J="$TEMP/xsd11-java"
B="$TEMP/scd-oracle"
O="$REPO/tests/LiquidTechnologies.Xerces.Tests/Oracle/Scd"
S=";"  # Windows class path separator
w() { cygpath -w "$1"; }
[ -f "$J/classpath-merged.txt" ] || { echo "run build-java.sh first ($J/classpath-merged.txt)"; exit 1; }
CP="$(cat "$J/classpath-merged.txt")$S$(w "$REPO/../xerces-j/tools/junit-4.10.jar")"
rm -rf "$B"; mkdir -p "$B" "$O"
cd "$WORK/xerces-j"
javac -nowarn --release 8 -Xlint:-options -cp "$CP" -d "$(w "$B")" tests/scd/*.java || exit 1
run() { java -Duser.language=en -Duser.country=US -Duser.timezone=UTC -cp "$(w "$B")$S$CP" "$@"; }
for p in HasDefaultNamespace HasTargetNamespace; do
  run "scd.$p" | tr -d '\r' > "$O/$p.txt" || { echo "scd.$p failed"; exit 1; }
  echo "wrote $O/$p.txt"
done
run junit.textui.TestRunner scd.NoTargetNamespace | grep -E '^[0-9]+\) |^Tests run|^OK'
exit 0
