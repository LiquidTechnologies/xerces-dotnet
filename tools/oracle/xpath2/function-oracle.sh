#!/bin/bash
# Java results of the XPath 2.0 engine for the expression corpus functions.txt (every fn: function,
# xs: constructor and operator), evaluated against
# tests/LiquidTechnologies.XPath2.Tests/TestFiles/Functions/context.xml, so the .NET function
# library can be compared with it. Needs the engine classes built by
# "xpath2-oracle.sh xerces-2.12.3" (run that first).
#
# usage: bash tools/oracle/xpath2/function-oracle.sh
# Writes tests/LiquidTechnologies.XPath2.Tests/Oracle/Java-functions.txt (format: FunctionOracle.java).
# Fixed environment: locale en-US, time zone UTC (the implicit time zone).
set -e
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO="$(cd "$HERE/../../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
J="$WORK/xpath20-j"
ENGINE="$TEMP/xpath2-oracle/xerces-2.12.3/engine"
[ -d "$ENGINE" ] || { echo "run xpath2-oracle.sh xerces-2.12.3 first ($ENGINE missing)"; exit 1; }
B="$TEMP/function-oracle"
S=";"
w() { cygpath -w "$1"; }
CP="$(w "$ENGINE")$S$(w "$WORK/xerces-j-2.12.3/build/classes")$S$(w "$J/org.apache.xerces/lib/xml-apis.jar")$S$(w "$J/xpath2client/lib/cupv10k-runtime.jar")$S$(w "$J/xpath2client/lib/icu4j.jar")"
rm -rf "$B"; mkdir -p "$B"
javac -nowarn -encoding UTF-8 -cp "$CP" -d "$(w "$B")" "$(w "$HERE/FunctionOracle.java")"
java -Duser.language=en -Duser.country=US -Duser.timezone=UTC -cp "$(w "$B")$S$CP" FunctionOracle \
  "$(w "$HERE/functions.txt")" "$(w "$REPO/tests/LiquidTechnologies.XPath2.Tests/TestFiles/Functions/context.xml")" \
  "$(w "$REPO/tests/LiquidTechnologies.XPath2.Tests/Oracle/Java-functions.txt")"
