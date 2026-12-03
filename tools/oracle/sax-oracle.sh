#!/bin/bash
# Writes the Xerces-J sax.DocumentTracer output for the files listed in <out-dir>/files.txt, so the
# .NET port can be compared with the Java original (tests/LiquidTechnologies.Xerces.Tests/Oracle/SaxTracer,
# checked by Oracle/SaxTracerOracleTest.cs).
#
# Build Xerces-J, then:
#   bash tools/oracle/sax-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/SaxTracer
#
# The listed files (paths relative to tests/LiquidTechnologies.Xerces.Tests/TestFiles, the Java layout)
# are parsed from TestFiles itself, so Java reads exactly the bytes the .NET test reads (a Xerces-J
# checkout with core.autocrlf has CRLF line ends). Each is traced with the parser configuration named
# in <out-dir>/configuration.txt, and standard output is written to
# <out-dir>/<path with '/' replaced by '_'>.txt with two normalizations:
#   - setDocumentLocator(locator=...) prints Java's identity hash code: written as setDocumentLocator(locator=*)
#   - the file: URI of the TestFiles folder is written as file:///ROOT/
# Standard output is UTF-8 so that every character survives (the console code page would not).
set -e
XJ="$(cd "$1" && (pwd -W 2>/dev/null || pwd))"
OUT="$(cd "$2" && pwd)"
SEP=":"; case "$(uname -s)" in MINGW*|MSYS*|CYGWIN*) SEP=";";; esac
CP="$XJ/build/classes$SEP$XJ/tools/xml-apis.jar"
CFG="$(tr -d '\r\n' < "$OUT/configuration.txt")"
cd "$(dirname "$0")/../../tests/LiquidTechnologies.Xerces.Tests/TestFiles"
ROOT="file:///$(pwd -W 2>/dev/null || pwd)/"
ROOT="${ROOT/file:\/\/\/\//file:///}"
for f in $(tr -d '\r' < "$OUT/files.txt"); do
  java -cp "$CP" -Dstdout.encoding=UTF-8 "-Dorg.apache.xerces.xni.parser.XMLParserConfiguration=$CFG" \
      sax.DocumentTracer "$f" 2>/dev/null \
    | sed -e 's/^setDocumentLocator(locator=.*)$/setDocumentLocator(locator=*)/' -e "s|$ROOT|file:///ROOT/|g" \
    > "$OUT/$(echo "$f" | tr '/' '_').txt" || true
done
