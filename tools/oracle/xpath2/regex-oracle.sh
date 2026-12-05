#!/bin/bash
# Java results of the XPath 2.0 engine's own regex package for the pattern corpus in
# RegexOracle.java and regex-xqts.txt, so the hand-written .NET regex can be compared with it.
# Needs the engine classes built by "xpath2-oracle.sh xerces-2.12.3" (run that first).
#
# usage: bash tools/oracle/xpath2/regex-oracle.sh
# Writes tests/LiquidTechnologies.XPath2.Tests/Oracle/Java-regex.txt (format: RegexOracle.java).
#
# regex-xqts.txt: the fn:matches/replace/tokenize calls of the XQTS queries whose arguments are
# string literals (pattern, flags, input, replacement; \uXXXX escapes as in RegexOracle).
set -e
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO="$(cd "$HERE/../../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
ENGINE="$TEMP/xpath2-oracle/xerces-2.12.3/engine"
[ -d "$ENGINE" ] || { echo "run xpath2-oracle.sh xerces-2.12.3 first ($ENGINE missing)"; exit 1; }
B="$TEMP/regex-oracle"
S=";"
w() { cygpath -w "$1"; }
CP="$(w "$ENGINE")$S$(w "$WORK/xerces-j-2.12.3/build/classes")"
rm -rf "$B"; mkdir -p "$B"
javac -encoding UTF-8 -cp "$CP" -d "$(w "$B")" "$(w "$HERE/RegexOracle.java")"
java -Duser.language=en -Duser.country=US -Duser.timezone=UTC -cp "$(w "$B")$S$CP" RegexOracle \
  "$(w "$HERE/regex-xqts.txt")" "$(w "$REPO/tests/LiquidTechnologies.XPath2.Tests/Oracle/Java-regex.txt")"
wc -l "$REPO/tests/LiquidTechnologies.XPath2.Tests/Oracle/Java-regex.txt"
