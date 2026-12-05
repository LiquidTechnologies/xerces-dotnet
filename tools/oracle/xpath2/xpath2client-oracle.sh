#!/bin/bash
# Java output of the xercesj/xpath20 xpath2client sample (XPathClient: five XPath 2.0 evaluations over
# xpath2client/data/xml/person.xml and .xsd), for XPath2ClientSampleTest. Uses the engine that
# xpath2-oracle.sh xerces-2.12.3 builds (run that first) and our Xerces-J 2.12.3 build.
# XPathClient's DOC_BASE_PATH (the upstream author's Eclipse workspace) is pointed at a scratch copy
# of the sample data, as the .NET port points it at the program's folder.
#
# usage: bash tools/oracle/xpath2/xpath2client-oracle.sh
# Writes tests/LiquidTechnologies.XPath2.Tests/Oracle/Java-xpath2client.txt.
# WORK (XERCES_PORT_WORK, else ../ClaudeWork) holds xpath20-j and xerces-j; scratch goes to TEMP.
set -e
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO="$(cd "$HERE/../../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
J="$WORK/xpath20-j"
ENGINE="$TEMP/xpath2-oracle/xerces-2.12.3/engine"
OUT="$REPO/tests/LiquidTechnologies.XPath2.Tests/Oracle"
B="$TEMP/xpath2client-oracle"
S=";"  # Windows class path separator
w() { cygpath -w "$1"; }
[ -d "$ENGINE" ] || { echo "run xpath2-oracle.sh xerces-2.12.3 first ($ENGINE)"; exit 1; }
CP="$(w "$ENGINE")$S$(w "$WORK/xerces-j-2.12.3/build/classes")$S$(w "$J/org.apache.xerces/lib/xml-apis.jar")$S$(w "$J/xpath2client/lib/cupv10k-runtime.jar")$S$(w "$J/xpath2client/lib/icu4j.jar")"

rm -rf "$B"; mkdir -p "$B/classes" "$B/run/xpath2client"
cp -r "$J/xpath2client/src" "$B/src"
cp -r "$J/xpath2client/data" "$B/run/xpath2client/"
C="$B/src/org/eclipse/wst/xml/xpath2/client/XPathClient.java"
grep -q 'file:///d:/eclipseWorkspaces/eclipse_xpath2_3_2_maintenance/' "$C"
sed -b -i "s#file:///d:/eclipseWorkspaces/eclipse_xpath2_3_2_maintenance/#file:///$(cygpath -m "$B/run")/#" "$C"
javac -nowarn --release 8 -Xlint:-options -cp "$CP" -d "$(w "$B/classes")" $(find "$B/src" -name '*.java' | cygpath -w -f -)
mkdir -p "$OUT"
java -Duser.language=en -Duser.country=US -Duser.timezone=UTC -cp "$(w "$B/classes")$S$CP" \
  org.eclipse.wst.xml.xpath2.client.XPathClient | tr -d '\r' > "$OUT/Java-xpath2client.txt"
cat "$OUT/Java-xpath2client.txt"
