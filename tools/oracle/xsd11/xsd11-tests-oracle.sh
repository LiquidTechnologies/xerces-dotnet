#!/bin/bash
# Java results of Xerces-J's XML Schema 1.1 JUnit tests (the xml-schema-1.1-tests branch: src/ and
# data/, 371 tests in org.apache.xerces.tests), one line per test, for the .NET comparison.
# Runs them with tools/oracle/xpath2/XPath2Oracle.java (every TestCase class in name order, methods
# in name order; format in that file). The data folder is replaced by file:///Data/ in the output.
#
# usage: bash tools/oracle/xsd11/xsd11-tests-oracle.sh <variant> <out-file> [<tests checkout>] [<data dir>]
#   variant  merged  the xsd11-merge build (classpath-merged.txt from build-java.sh)
#            dev11   the unmerged xml-schema-1.1-dev build (classpath-dev11.txt)
#   tests checkout   default ../xerces-dotnet-tests (its src/ is compiled)
#   data dir         default <tests checkout>/data (the .NET tests' copy can be given instead, so
#                    Java reads the same bytes)
# Run build-java.sh first. Fixed environment: locale en-US, time zone UTC.
set -e
VARIANT="${1:?usage: xsd11-tests-oracle.sh merged|dev11 <out-file> [tests checkout] [data dir]}"
OUTFILE="${2:?usage: xsd11-tests-oracle.sh merged|dev11 <out-file> [tests checkout] [data dir]}"
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO="$(cd "$HERE/../../.." && pwd)"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
TESTS="$(cd "${3:-$REPO/../xerces-dotnet-tests}" && pwd)"
DATA="$(cd "${4:-$TESTS/data}" && pwd)"
J="$TEMP/xsd11-java"
B="$TEMP/xsd11-tests-oracle/$VARIANT"
S=";"  # Windows class path separator
w() { cygpath -w "$1"; }
[ -f "$J/classpath-$VARIANT.txt" ] || { echo "run build-java.sh first ($J/classpath-$VARIANT.txt)"; exit 1; }
CP="$(cat "$J/classpath-$VARIANT.txt")$S$(w "$REPO/../xerces-j/tools/junit-4.10.jar")"
jc() { javac -nowarn --release 8 -Xlint:-options "$@" > "$B/javac.log" 2>&1 || { cat "$B/javac.log"; exit 1; }; }

rm -rf "$B"; mkdir -p "$B/tests" "$B/oracle"
find "$TESTS/src" -name '*.java' | cygpath -w -f - > "$B/tests.txt"
jc -cp "$CP" -d "$(w "$B/tests")" @"$(w "$B/tests.txt")"
jc -cp "$CP" -d "$(w "$B/oracle")" "$(w "$HERE/../xpath2/XPath2Oracle.java")"
mkdir -p "$(dirname "$OUTFILE")"
java -Duser.language=en -Duser.country=US -Duser.timezone=UTC \
  "-Dorg.apache.xerces.tests.dataDir=$(w "$DATA")" \
  -cp "$(w "$B/oracle")$S$(w "$B/tests")$S$CP" \
  XPath2Oracle "$(w "$B/tests")" "$(w "$OUTFILE")" "$(w "$DATA")=file:///Data/"
