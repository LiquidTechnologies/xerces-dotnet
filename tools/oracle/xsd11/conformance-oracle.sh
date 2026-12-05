#!/bin/bash
# Runs tools/oracle/ConformanceOracle.java on a build from build-java.sh.
#
# usage: bash tools/oracle/xsd11/conformance-oracle.sh <variant> <suite> <out dir> [<suites dir>]
#   variant  merged | dev11 (see build-java.sh; run it first)
#   suite    xsd11      the W3C XML Schema 1.1 suite; suites dir default
#                       ../xerces-dotnet-tests/w3c_xmlschema11-testsuite
#            xml | xsts the Phase 11 suites; suites dir default WORK/conformance
# Writes <out dir>/xsd11.txt, xmlconf.txt or xsts.txt (formats in ConformanceOracle.java).
# -Xss4m and the default heap, as for the committed Phase 11 oracles. Locale en-US, time zone UTC.
set -e
VARIANT="${1:?usage: conformance-oracle.sh merged|dev11 xsd11|xml|xsts <out dir> [suites dir]}"
SUITE="${2:?usage: conformance-oracle.sh merged|dev11 xsd11|xml|xsts <out dir> [suites dir]}"
OUT="${3:?usage: conformance-oracle.sh merged|dev11 xsd11|xml|xsts <out dir> [suites dir]}"
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO="$(cd "$HERE/../../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
case "$SUITE" in
  xsd11)    SUITES="${4:-$REPO/../xerces-dotnet-tests/w3c_xmlschema11-testsuite}" ;;
  xml|xsts) SUITES="${4:-$WORK/conformance}" ;;
  *) echo "unknown suite $SUITE"; exit 1 ;;
esac
J="$TEMP/xsd11-java"
B="$TEMP/conformance-oracle/$VARIANT"
w() { cygpath -w "$1"; }
[ -f "$J/classpath-$VARIANT.txt" ] || { echo "run build-java.sh first ($J/classpath-$VARIANT.txt)"; exit 1; }
CP="$(cat "$J/classpath-$VARIANT.txt")"
rm -rf "$B"; mkdir -p "$B" "$OUT"
javac -nowarn --release 8 -Xlint:-options -cp "$CP" -d "$(w "$B")" "$(w "$HERE/../ConformanceOracle.java")"
java -Xss4m -Duser.language=en -Duser.country=US -Duser.timezone=UTC -cp "$(w "$B");$CP" \
  ConformanceOracle "$(w "$(cd "$SUITES" && pwd)")" "$(w "$(cd "$OUT" && pwd)")" "$SUITE"
