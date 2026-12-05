#!/bin/bash
# Java baseline of the XPath 2.0 engine tests: builds the xercesj/xpath20 engine and its JUnit 3
# tests outside Eclipse and records every test's result with XPath2Oracle.java, reading the test
# data from tests/LiquidTechnologies.XPath2.Tests/TestFiles (the same bytes the .NET tests read).
#
# usage: bash tools/oracle/xpath2/xpath2-oracle.sh <variant>
#   xerces-2.12.3  the engine built against our Xerces-J 2.12.3 build (WORK/xerces-j-2.12.3/build/classes),
#                  with XPath20TypeHelper's XSD 1.1 TypeValidatorHelper call removed (the same
#                  change the .NET port makes): the oracle the .NET tests compare with
#   xerces-xs11    the engine as published, against the bundled xercesImpl 2.12.1-xml-schema-1.1
#                  (shows what the change and the missing XSD 1.1 support cost)
#   xerces-xsd11   the engine against the merged XSD 1.1 Xerces-J (xsd11-merge, built by
#                  tools/oracle/xsd11/build-java.sh into TEMP/xsd11-java/xerces), unchanged: the
#                  oracle for the .NET port once it has XSD 1.1 (Xsd11PortPlan)
# Writes tests/LiquidTechnologies.XPath2.Tests/Oracle/Java-<variant>.txt (format: XPath2Oracle.java).
#
# Stand-ins (this folder): org.osgi.framework.Bundle and org.eclipse.core.runtime.Platform resolve
# the two bundles the tests use: org.w3c.xqts.testsuite -> TestFiles/XQTS and
# org.eclipse.wst.xml.xpath2.processor.tests -> TestFiles/ProcessorTests (also on the class path,
# for the test/xml/note.xml resource). Not built: XPath2Plugin (OSGi activator), XPath20TestPlugin
# and TestWTPDOMXPath2 (Eclipse WTP DOM).
# Fixed environment: locale en-US, time zone UTC. Sources are compiled as Windows-1252 (FsEq,
# LiteralUtils and TestBugs are Cp1252; the UTF-8 bytes elsewhere are only in comments).
# The engine's copy of JDK 8 java.util.regex gets two build-only replacements for JDK internals (below).
# WORK (XERCES_PORT_WORK, else ../ClaudeWork) holds xpath20-j and xerces-j; scratch goes to TEMP.
set -e
VARIANT="${1:?usage: xpath2-oracle.sh xerces-2.12.3|xerces-xs11|xerces-xsd11}"
HERE="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO="$(cd "$HERE/../../.." && pwd)"
WORK="${XERCES_PORT_WORK:-$(cd "$REPO/.." && pwd)/ClaudeWork}"
TEMP="${XERCES_PORT_TEMP:-$(cd "$REPO/.." && pwd)/ClaudeTemp}"
J="$WORK/xpath20-j"
ENGINE="$J/webtools.sourceediting.xpath/bundles/org.eclipse.wst.xml.xpath2.processor/src"
TESTS="$J/webtools.sourceediting.xpath.tests/tests/org.eclipse.wst.xml.xpath2.processor.tests"
DATA="$REPO/tests/LiquidTechnologies.XPath2.Tests/TestFiles"
OUT="$REPO/tests/LiquidTechnologies.XPath2.Tests/Oracle"
B="$TEMP/xpath2-oracle/$VARIANT"
S=";"  # Windows class path separator
case "$VARIANT" in
  xerces-2.12.3) XERCES="$WORK/xerces-j-2.12.3/build/classes" ;;
  xerces-xs11)   XERCES="$J/org.apache.xerces/lib/xercesImpl.jar" ;;
  xerces-xsd11)  XERCES="$TEMP/xsd11-java/xerces"
                 [ -d "$XERCES" ] || { echo "run tools/oracle/xsd11/build-java.sh first ($XERCES)"; exit 1; } ;;
  *) echo "unknown variant $VARIANT"; exit 1 ;;
esac
w() { cygpath -w "$1"; }
LIBS="$(w "$XERCES")$S$(w "$J/org.apache.xerces/lib/xml-apis.jar")$S$(w "$J/xpath2client/lib/cupv10k-runtime.jar")$S$(w "$J/xpath2client/lib/icu4j.jar")"
TESTLIBS="$(w "$TESTS/lib/xmlunit-1.2.jar")$S$(w "$WORK/xerces-j-2.12.3/tools/junit-4.10.jar")"

rm -rf "$B"; mkdir -p "$B/src" "$B/engine" "$B/standins" "$B/tests" "$B/oracle"
# engine
cp -r "$ENGINE/." "$B/src/"
rm "$B/src/org/eclipse/wst/xml/xpath2/processor/internal/XPath2Plugin.java"
# the regex package is a copy of JDK 8 java.util.regex using JDK 8 internals that JDK 9+ do not
# offer: build-only replacements (the .NET port rewrites this package over .NET Regex anyway).
# getCombiningClass is only reached with Pattern.CANON_EQ, which the XPath functions never set.
R="$B/src/org/eclipse/wst/xml/xpath2/processor/regex"
grep -q 'return sun.text.Normalizer.getCombiningClass(c);' "$R/Pattern.java"
grep -q '.doPrivileged(new GetPropertyAction("line.separator"));' "$R/PatternSyntaxException.java"
sed -b -i 's#return sun.text.Normalizer.getCombiningClass(c);#return com.ibm.icu.lang.UCharacter.getCombiningClass(c);#' "$R/Pattern.java"
sed -b -i -e 's#^import sun.security.action.GetPropertyAction;##' \
          -e 's#\.doPrivileged(new GetPropertyAction("line.separator"));#.doPrivileged((java.security.PrivilegedAction<String>) () -> System.getProperty("line.separator"));#' "$R/PatternSyntaxException.java"
if [ "$VARIANT" = xerces-2.12.3 ]; then
  H="$B/src/org/eclipse/wst/xml/xpath2/processor/XPath20TypeHelper.java"
  grep -q 'validationState.setTypeValidatorHelper(TypeValidatorHelper.getInstance(Constants.SCHEMA_VERSION_1_1));' "$H"
  sed -b -i -e 's#^import org.apache.xerces.impl.dv.xs.TypeValidatorHelper;#// PORT: TypeValidatorHelper is XSD 1.1 Xerces only#' \
            -e 's#validationState.setTypeValidatorHelper(TypeValidatorHelper.getInstance(Constants.SCHEMA_VERSION_1_1));#// PORT: no XSD 1.1 TypeValidatorHelper in Xerces 2.12.3#' "$H"
fi
find "$B/src" -name '*.java' | cygpath -w -f - > "$B/engine.txt"
jc() { javac -nowarn --release 8 -Xlint:-options "$@" > "$B/javac.log" 2>&1 || { cat "$B/javac.log"; exit 1; }; }
jc -encoding Cp1252 -cp "$LIBS" -d "$(w "$B/engine")" @"$(w "$B/engine.txt")"
# stand-ins, tests, oracle
jc -d "$(w "$B/standins")" "$(w "$HERE/org/osgi/framework/Bundle.java")" "$(w "$HERE/org/eclipse/core/runtime/Platform.java")"
find "$TESTS/src" -name '*.java' ! -name XPath20TestPlugin.java ! -name TestWTPDOMXPath2.java | cygpath -w -f - > "$B/tests.txt"
CP="$(w "$B/engine")$S$(w "$B/standins")$S$LIBS$S$TESTLIBS"
jc -encoding Cp1252 -cp "$CP" -d "$(w "$B/tests")" @"$(w "$B/tests.txt")"
jc -cp "$CP" -d "$(w "$B/oracle")" "$(w "$HERE/XPath2Oracle.java")"
mkdir -p "$OUT"
java -Duser.language=en -Duser.country=US -Duser.timezone=UTC \
  "-Dxpath2.bundle.org.w3c.xqts.testsuite=$(w "$DATA/XQTS")" \
  "-Dxpath2.bundle.org.eclipse.wst.xml.xpath2.processor.tests=$(w "$DATA/ProcessorTests")" \
  -cp "$(w "$B/oracle")$S$(w "$B/tests")$S$(w "$DATA/ProcessorTests")$S$CP" \
  XPath2Oracle "$(w "$B/tests")" "$(w "$OUT/Java-$VARIANT.txt")" \
  "$(w "$DATA/XQTS")=file:///XQTS/" "$(w "$DATA/ProcessorTests")=file:///ProcessorTests/"
