#!/bin/bash
# Java builds for the XSD 1.1 oracles (Xsd11PortPlan Phase 1), into TEMP/xsd11-java:
#   engine/  the XPath 2.0 engine from our xpath20 source (WORK/xpath20-j, the code the .NET port has),
#            built against the merged Xerces, with no XSD 1.1 change (XPath20TypeHelper keeps its
#            TypeValidatorHelper call: the merged Xerces has it)
#   xerces/  the merged Xerces-J (xsd11-merge: main + xml-schema-1.1-dev + schema11 build) built
#            against engine/ instead of the bundled engine jar, which shows the two match
#   dev11/   the unmerged xml-schema-1.1-dev branch, schema11 build, against its bundled engine jar
#            (as upstream builds it): the reference the merged build is compared with
#   classpath-merged.txt, classpath-dev11.txt  Windows class paths for running each
#
# usage: bash tools/oracle/xsd11/build-java.sh [xerces-j checkout]
#   The HTML and WML DOMs (out of the port's scope; their APIs come from the Ant build's extra sources) are not built.
#   default checkout: ../xerces-j (the clone with the xsd11-merge branch checked out). dev11 is
#   exported from its origin/xml-schema-1.1-dev.
# Needs: JDK 8+ (javac --release 8). WORK (XERCES_PORT_WORK, else ../ClaudeWork) holds xpath20-j;
# TEMP (XERCES_PORT_TEMP, else ../ClaudeTemp) gets the builds.
set -e
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO="$(cd "$HERE/../../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
X="$(cd "${1:-$REPO/../xerces-j}" && pwd)"
J="$WORK/xpath20-j"
ENGINE="$J/webtools.sourceediting.xpath/bundles/org.eclipse.wst.xml.xpath2.processor/src"
B="$TEMP/xsd11-java"
S=";"  # Windows class path separator
w() { cygpath -w "$1"; }
jc() { javac -nowarn --release 8 -Xlint:-options "$@" > "$B/javac.log" 2>&1 || { cat "$B/javac.log"; exit 1; }; }
# copy the non-Java resources of a source tree (messages, provider files) into a class folder, and
# the JAXP/SAX/DOM provider files into META-INF/services as build.xml's prepare-common and
# prepare-src do (without them the JDK's own XSD 1.0 SchemaFactory is used for XSD 1.0)
res() {
  (cd "$1" && find . -type f ! -name '*.java' | while read -r f; do mkdir -p "$2/$(dirname "$f")"; cp "$f" "$2/$f"; done)
  mkdir -p "$2/META-INF/services"
  for f in jaxp/javax.xml.parsers.DocumentBuilderFactory jaxp/javax.xml.parsers.SAXParserFactory \
           jaxp/datatype/javax.xml.datatype.DatatypeFactory jaxp/validation/javax.xml.validation.SchemaFactory \
           stax/javax.xml.stream.XMLEventFactory parsers/org.xml.sax.driver dom/org.w3c.dom.DOMImplementationSourceList; do
    [ -f "$1/org/apache/xerces/$f" ] && cp "$1/org/apache/xerces/$f" "$2/META-INF/services/$(basename "$f")"
  done
  return 0
}

[ "$(git -C "$X" branch --show-current)" = xsd11-merge ] || { echo "$X: check out xsd11-merge first"; exit 1; }
T="$X/tools"
APIS="$(w "$T/xml-apis.jar")$S$(w "$T/resolver.jar")$S$(w "$T/serializer.jar")"
RUNTIME="$(w "$T/cupv10k-runtime.jar")$S$(w "$T/icu4j.jar")"
rm -rf "$B"; mkdir -p "$B/xerces0" "$B/engine-src" "$B/engine" "$B/xerces" "$B/dev11-src" "$B/dev11"
find "$X/src/org/apache" -name '*.java' ! -path '*/org/apache/html/*' ! -path '*/org/apache/wml/*' | cygpath -w -f - > "$B/xerces.txt"

# 1. merged Xerces against the bundled engine jar (only to build the engine against)
jc -cp "$APIS$S$(w "$T/org.eclipse.wst.xml.xpath2.processor_1.2.1.jar")" -d "$(w "$B/xerces0")" @"$(w "$B/xerces.txt")"
res "$X/src" "$B/xerces0"

# 2. the engine from source (the regex package's two build-only JDK 8 replacements, as xpath2-oracle.sh)
cp -r "$ENGINE/." "$B/engine-src/"
rm "$B/engine-src/org/eclipse/wst/xml/xpath2/processor/internal/XPath2Plugin.java"
R="$B/engine-src/org/eclipse/wst/xml/xpath2/processor/regex"
grep -q 'return sun.text.Normalizer.getCombiningClass(c);' "$R/Pattern.java"
grep -q '.doPrivileged(new GetPropertyAction("line.separator"));' "$R/PatternSyntaxException.java"
sed -b -i 's#return sun.text.Normalizer.getCombiningClass(c);#return com.ibm.icu.lang.UCharacter.getCombiningClass(c);#' "$R/Pattern.java"
sed -b -i -e 's#^import sun.security.action.GetPropertyAction;##' \
          -e 's#\.doPrivileged(new GetPropertyAction("line.separator"));#.doPrivileged((java.security.PrivilegedAction<String>) () -> System.getProperty("line.separator"));#' "$R/PatternSyntaxException.java"
find "$B/engine-src" -name '*.java' | cygpath -w -f - > "$B/engine.txt"
jc -encoding Cp1252 -cp "$(w "$B/xerces0")$S$APIS$S$RUNTIME" -d "$(w "$B/engine")" @"$(w "$B/engine.txt")"
res "$B/engine-src" "$B/engine"

# 3. merged Xerces against the engine built from source
jc -cp "$APIS$S$(w "$B/engine")" -d "$(w "$B/xerces")" @"$(w "$B/xerces.txt")"
res "$X/src" "$B/xerces"
rm -rf "$B/xerces0"
echo "$(w "$B/xerces")$S$(w "$B/engine")$S$APIS$S$RUNTIME" > "$B/classpath-merged.txt"

# 4. the unmerged 1.1 branch, schema11 build (build.xml prepare-src-schema11), bundled engine jar
git -C "$X" archive origin/xml-schema-1.1-dev src tools | tar -x -C "$B/dev11-src"
D="$B/dev11-src"
grep -q 'SCHEMA_1_1_SUPPORT = false' "$D/src/org/apache/xerces/impl/Constants.java"
sed -b -i 's#SCHEMA_1_1_SUPPORT = false#SCHEMA_1_1_SUPPORT = true#' "$D/src/org/apache/xerces/impl/Constants.java"
grep -q 'public static final short UNAVAILABLE_DT            = 45;' "$D/src/org/apache/xerces/xs/XSConstants.java"
sed -b -i 's#public static final short UNAVAILABLE_DT            = 45;#& public static final short YEARMONTHDURATION_DT = 46; public static final short DAYTIMEDURATION_DT = 47; public static final short PRECISIONDECIMAL_DT = 48; public static final short ANYATOMICTYPE_DT = 49;#' "$D/src/org/apache/xerces/xs/XSConstants.java"
DT="$D/tools"
DCP="$(w "$DT/xml-apis.jar")$S$(w "$DT/resolver.jar")$S$(w "$DT/serializer.jar")$S$(w "$DT/org.eclipse.wst.xml.xpath2.processor_1.2.1.jar")$S$(w "$DT/cupv10k-runtime.jar")$S$(w "$DT/icu4j.jar")"
find "$D/src/org/apache" -name '*.java' ! -path '*/org/apache/html/*' ! -path '*/org/apache/wml/*' | cygpath -w -f - > "$B/dev11.txt"
jc -cp "$DCP" -d "$(w "$B/dev11")" @"$(w "$B/dev11.txt")"
res "$D/src" "$B/dev11"
echo "$(w "$B/dev11")$S$DCP" > "$B/classpath-dev11.txt"
echo "built $B: xerces (merged), engine (source), dev11"
