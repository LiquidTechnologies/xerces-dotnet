#!/bin/bash
# Writes the Xerces-J sax.DocumentTracer output for the files listed in <out-dir>/files.txt, so the
# .NET port can be compared with the Java original (tests/LiquidTechnologies.Xerces.Tests/Oracle/SaxTracer*,
# checked by Oracle/SaxTracerOracleTest.cs).
#
# Build Xerces-J, then, for each oracle folder:
#   bash tools/oracle/sax-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/SaxTracer
#   bash tools/oracle/sax-oracle.sh <xerces-j-root> tests/LiquidTechnologies.Xerces.Tests/Oracle/SaxTracerValidating
#
# The listed files (paths relative to tests/LiquidTechnologies.Xerces.Tests/TestFiles, the Java layout)
# are parsed from TestFiles itself, so Java reads exactly the bytes the .NET test reads (a Xerces-J
# checkout with core.autocrlf has CRLF line ends). Each is traced with the parser configuration named
# in <out-dir>/configuration.txt and the sample options in <out-dir>/args.txt (optional, one line),
# and written to <out-dir>/<path with '/' replaced by '_'>.txt: standard output, then, if anything
# was written to standard error, a line '#stderr' followed by it. Normalizations:
#   - setDocumentLocator(locator=...) prints Java's identity hash code: written as setDocumentLocator(locator=*)
#   - the file: URI of the TestFiles folder is written as file:///ROOT/
#   - the sample's 'error: Parse error occurred - <message>' line and the stack trace after it (an
#     I/O failure; message and trace are platform text) are written as 'error: Parse error occurred'
# Output is UTF-8 so that every character survives (the console code page would not).
set -e
XJ="$(cd "$1" && (pwd -W 2>/dev/null || pwd))"
OUT="$(cd "$2" && pwd)"
SEP=":"; case "$(uname -s)" in MINGW*|MSYS*|CYGWIN*) SEP=";";; esac
CP="$XJ/build/classes$SEP$XJ/tools/xml-apis.jar"
CFG="$(tr -d '\r\n' < "$OUT/configuration.txt")"
ARGS=""; [ -f "$OUT/args.txt" ] && ARGS="$(tr -d '\r\n' < "$OUT/args.txt")"
cd "$(dirname "$0")/../../tests/LiquidTechnologies.Xerces.Tests/TestFiles"
ROOT="file:///$(pwd -W 2>/dev/null || pwd)/"
ROOT="${ROOT/file:\/\/\/\//file:///}"
ERR="$(mktemp)"
norm() { sed -e 's/^setDocumentLocator(locator=.*)$/setDocumentLocator(locator=*)/' -e "s|$ROOT|file:///ROOT/|g"; }
for f in $(tr -d '\r' < "$OUT/files.txt"); do
  dst="$OUT/$(echo "$f" | tr '/' '_').txt"
  java -cp "$CP" -Dstdout.encoding=UTF-8 -Dstderr.encoding=UTF-8 \
      "-Dorg.apache.xerces.xni.parser.XMLParserConfiguration=$CFG" \
      sax.DocumentTracer $ARGS "$f" 2>"$ERR" | norm > "$dst" || true
  if [ -s "$ERR" ]; then
    echo '#stderr' >> "$dst"
    norm < "$ERR" | sed -e '/^error: Parse error occurred - /{s/ - .*//;q}' >> "$dst"
  fi
done
rm -f "$ERR"
