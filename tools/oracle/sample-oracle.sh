#!/bin/bash
# Writes the output of a Xerces-J sample (sax.DocumentTracer unless <out-dir>/sample.txt names
# another, e.g. dom.Writer) for the files listed in <out-dir>/files.txt, so the .NET port can be
# compared with the Java original (tests/LiquidTechnologies.Xerces.Tests/Oracle/<folder>, checked by
# Oracle/SampleOracleTest.cs).
#
# Build Xerces-J, then, for each oracle folder:
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/SaxTracer
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/SaxTracerValidating
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/DomWriter
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/DomWriterCanonical
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/JaxpTypeInfoWriter
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/SaxTracerXInclude
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/DomDOM3
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/DomAddLines
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/DomElementPrinter
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/DomGetElementsByTagName
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/XniTracer
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/XniPSVIWriter
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/XniCSV
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/XsQueryXS
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/SimpleTypeUsage
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/JaxpTypeInfoWriterTypes
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/JaxpTypeInfoWriterTypesAs11
#   bash tools/oracle/sample-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/JaxpTypeInfoWriterTypes11
#
# The listed files (paths relative to tests/LiquidTechnologies.Xerces.Tests/TestFiles, the Java layout;
# TestFiles/port holds inputs Xerces-J has no file for, e.g. the CSV for xni.parser.CSVConfiguration;
# simpletype.SimpleTypeUsage takes a built-in type name instead of a file)
# are parsed from TestFiles itself, so Java reads exactly the bytes the .NET test reads (a Xerces-J
# checkout with core.autocrlf has CRLF line ends). Each is run with the parser configuration named
# in <out-dir>/configuration.txt and the sample options in <out-dir>/args.txt (optional, one line),
# and written to <out-dir>/<path with '/' replaced by '_'>.txt: standard output, then, if anything
# was written to standard error, a line '#stderr' followed by it. Normalizations:
#   - line ends are LF (the samples print line.separator, CRLF on Windows)
#   - setDocumentLocator(locator=...) prints Java's identity hash code: written as setDocumentLocator(locator=*)
#   - the file: URI of the TestFiles folder is written as file:///ROOT/
#   - the sample's 'error: Parse error occurred - <message>' line and the stack trace after it (an
#     I/O failure; message and trace are platform text) are written as 'error: Parse error occurred'
#   - an XInclude resource error whose reason is the platform's file-not-found text is written as
#     'Reason: <file not found>'
# Output is UTF-8 so that every character survives (the console code page would not).
set -e
XJ="$(cd "$1" && (pwd -W 2>/dev/null || pwd))"
OUT="$(cd "$2" && pwd)"
SEP=":"; case "$(uname -s)" in MINGW*|MSYS*|CYGWIN*) SEP=";";; esac
CP="$XJ/build/classes$SEP$XJ/tools/xml-apis.jar"
# an XSD 1.1 build (xsd11-merge) also needs the XPath 2.0 engine, the CUP runtime and ICU4J
for j in org.eclipse.wst.xml.xpath2.processor_1.2.1.jar cupv10k-runtime.jar icu4j.jar; do
  [ -f "$XJ/tools/$j" ] && CP="$CP$SEP$XJ/tools/$j"
done
CFG="$(tr -d '\r\n' < "$OUT/configuration.txt")"
SAMPLE="sax.DocumentTracer"; [ -f "$OUT/sample.txt" ] && SAMPLE="$(tr -d '\r\n' < "$OUT/sample.txt")"
ARGS=""; [ -f "$OUT/args.txt" ] && ARGS="$(tr -d '\r\n' < "$OUT/args.txt")"
cd "$(dirname "$0")/../../tests/LiquidTechnologies.Xerces.Tests/TestFiles"
ROOT="file:///$(pwd -W 2>/dev/null || pwd)/"
ROOT="${ROOT/file:\/\/\/\//file:///}"
ERR="$(mktemp)"
norm() { tr -d '\r' | sed -e 's/^setDocumentLocator(locator=.*)$/setDocumentLocator(locator=*)/' -e "s|$ROOT|file:///ROOT/|g" \
    -e 's/\(Reason: \).*\(cannot find the\|No such file\|Could not find\).*$/\1<file not found>/'; }
for f in $(tr -d '\r' < "$OUT/files.txt"); do
  dst="$OUT/$(echo "$f" | tr '/' '_').txt"
  java -cp "$CP" -Dstdout.encoding=UTF-8 -Dstderr.encoding=UTF-8 \
      "-Dorg.apache.xerces.xni.parser.XMLParserConfiguration=$CFG" \
      $SAMPLE $ARGS "$f" 2>"$ERR" | norm > "$dst" || true
  if [ -s "$ERR" ]; then
    # dom.Writer ends its output without a line end
    if [ -s "$dst" ] && [ -n "$(tail -c 1 "$dst")" ]; then echo >> "$dst"; fi
    echo '#stderr' >> "$dst"
    norm < "$ERR" | sed -e '/^error: Parse error occurred - /{s/ - .*//;q}' >> "$dst"
  fi
done
rm -f "$ERR"
