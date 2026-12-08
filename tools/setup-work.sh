#!/bin/bash
# Recreates the WORK folder (../ClaudeWork, or XERCES_PORT_WORK): the Java reference sources and
# builds that tools/port (the converter) and tools/oracle (the Java oracles) read. None of it is kept
# in git, because all of it comes from the pinned sources below. Also clones the sibling
# repositories if they are missing.
#
# usage: bash tools/setup-work.sh [--download] [--force]
#   --download  fetch the files that are not in a git repository: the CUP runtime sources jar
#               (Maven Central) and the W3C XML and XML Schema 1.0 conformance suites (w3.org).
#               Without it those folders are skipped with a message. Every download is checked
#               against the SHA below.
#   --force     rebuild folders that already exist (by default an existing folder is kept)
#
# Needs: Git Bash on Windows, git, a JDK (javac/java 8 or later; Ant comes with Xerces-J), unzip,
# curl (for --download). Takes a few minutes, mostly the two Ant builds.
#
# What it makes in WORK (tools/port/README.md describes each):
#   xerces-j/          xsd11-merge at XERCES_COMMIT (git archive) + Ant build: the tree the port is made from
#   xerces-j-2.12.3/   main at XERCES_212_COMMIT + Ant build: used by the XPath 2.0 oracle scripts
#   xml-apis-src/      the API sources, unzipped from xerces-j/tools/xml-commons-external-src.zip
#   xpath20-j/         the XPath 2.0 engine at XPATH20_COMMIT (git archive)
#   cup-j/             the CUP 0.10k runtime sources (java_cup/runtime) from the Maven sources jar
#   conformance/       the W3C suites, unpacked as xmlts/xmlconf and xsts/xmlschema2006-11-06
# The Java oracle outputs (java-baseline*, xsd11-oracle) are not made here: the results the tests
# compare with are committed under tests/*/Oracle, and tools/oracle has the scripts that remake them.
#
# When the port moves to a new Java commit, change the pin here in the same commit.
set -e

# ---- pinned sources ----
XERCES_COMMIT=97936a066a5385bfd875fb0e3959985e06616b31      # xsd11-merge (docs/Xsd11Merge.md)
XERCES_212_COMMIT=d1046958cf0d689878601da2cbd1ac42b023a7c2  # apache/xerces-j main, 2.12.3
XPATH20_COMMIT=be006f925b9c96a118413bdc96628b0fafdc7b19     # xercesj/xpath20 (docs/plans/XPath20PortPlan.md)
APACHE_URL=https://github.com/apache/xerces-j.git
FORK_URL=https://github.com/LiquidTechnologies/xerces-dotnet.git
FORK_BRANCH=xerces-j/xsd11-merge
# our fork of xercesj/xpath20 (same commits), kept as a backup of the engine's Java source
XPATH20_URL=https://github.com/LiquidTechnologies/xerces-xpath20-dotnet.git
# the XML Schema 1.1 JUnit tests and W3C 1.1 suite: Apache's xml-schema-1.1-tests branch, cloned on
# its own into ../xerces-dotnet-tests (the folder name the tools and docs use)
TESTS_URL=https://github.com/apache/xerces-j.git
TESTS_BRANCH=xml-schema-1.1-tests
TESTS_COMMIT=c4710e2641999a6bb7bc14f06267edb2fc1a95b7
CUP_URL=https://repo1.maven.org/maven2/edu/princeton/cup/java-cup/10k/java-cup-10k-sources.jar
CUP_SHA1=cd22d1714aca6607ad3c95609029ce22a4efabc1
XMLTS_URL=https://www.w3.org/XML/Test/xmlts20130923.tar.gz
XMLTS_SHA256=9b61db9f5dbffa545f4b8d78422167083a8568c59bd1129f94138f936cf6fc1f
XSTS_URL=https://www.w3.org/XML/2004/xml-schema-test-suite/xmlschema2006-11-06/xsts-2007-06-20.tar.gz
XSTS_SHA256=902176b25e4111cf96b08663107521a4992e8ea67aad6b815592a6a5b4b9ea06

DOWNLOAD=0; FORCE=0
for a in "$@"; do
  case "$a" in
    --download) DOWNLOAD=1 ;;
    --force) FORCE=1 ;;
    *) echo "unknown option: $a"; exit 2 ;;
  esac
done
REPO="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PARENT="$(cd "$REPO/.." && pwd)"
WORK="${XERCES_PORT_WORK:-$PARENT/ClaudeWork}"
mkdir -p "$WORK"
SEP=":"; case "$(uname -s)" in MINGW*|MSYS*|CYGWIN*) SEP=";";; esac

# true when the folder should be (re)made
need() {
  if [ -e "$WORK/$1" ] && [ "$FORCE" = 0 ]; then echo "$1: exists, kept (--force to rebuild)"; return 1; fi
  rm -rf "${WORK:?}/$1"
  return 0
}

# ---- sibling repositories ----
X="$PARENT/xerces-j"
if [ ! -d "$X/.git" ]; then
  echo "cloning $APACHE_URL into $X"
  git clone -q "$APACHE_URL" "$X"
fi
git -C "$X" remote get-url fork > /dev/null 2>&1 || git -C "$X" remote add fork "$FORK_URL"
if ! git -C "$X" cat-file -e "$XERCES_COMMIT^{commit}" 2>/dev/null; then
  echo "fetching $FORK_BRANCH"
  git -C "$X" fetch -q fork "$FORK_BRANCH"
fi
git -C "$X" rev-parse -q --verify refs/heads/xsd11-merge > /dev/null || git -C "$X" branch xsd11-merge "$XERCES_COMMIT"
XP="$PARENT/xerces-xpath20-dotnet"
[ -d "$XP/.git" ] || { echo "cloning $XPATH20_URL"; git clone -q "$XPATH20_URL" "$XP"; }
T="$PARENT/xerces-dotnet-tests"
if [ ! -d "$T/.git" ]; then
  echo "cloning $TESTS_BRANCH of $TESTS_URL into $T"
  git clone -q --single-branch -b "$TESTS_BRANCH" "$TESTS_URL" "$T"
  git -C "$T" checkout -q -B "$TESTS_BRANCH" "$TESTS_COMMIT"
fi
[ "$(git -C "$T" rev-parse HEAD)" = "$TESTS_COMMIT" ] || echo "warning: $T is not at TESTS_COMMIT $TESTS_COMMIT"

# a git tree at a commit, with CRLF line ends as a Windows checkout has them (the converter's
# output was made from CRLF sources)
export_tree() { # repo commit dest
  mkdir -p "$3"
  git -C "$1" -c core.autocrlf=true archive "$2" | tar -x -C "$3"
}

# the Ant build that comes with Xerces-J: sources, samples and tests into build/
# (Java 8 bytecode: newer JDKs do not accept the build file's default of 1.7)
ant_build() { # tree
  echo "  Ant build of $1 (a few minutes)"
  (cd "$1" && java -cp "tools/ant.jar${SEP}tools/ant-launcher.jar${SEP}tools/ant-junit.jar${SEP}tools/bin/xjavac.jar" \
      org.apache.tools.ant.Main -buildfile build.xml -Djavac.source=8 -Djavac.target=8 tests > build.log 2>&1) \
    || { echo "Ant build failed: $1/build.log"; tail -20 "$1/build.log"; exit 1; }
}

# ---- WORK ----
if need xerces-j; then
  echo "xerces-j: xsd11-merge at ${XERCES_COMMIT:0:9}"
  export_tree "$X" "$XERCES_COMMIT" "$WORK/xerces-j"
  echo "$XERCES_COMMIT" > "$WORK/xerces-j/SOURCE_COMMIT.txt"
  ant_build "$WORK/xerces-j"
fi
if need xerces-j-2.12.3; then
  echo "xerces-j-2.12.3: main at ${XERCES_212_COMMIT:0:9}"
  export_tree "$X" "$XERCES_212_COMMIT" "$WORK/xerces-j-2.12.3"
  echo "$XERCES_212_COMMIT" > "$WORK/xerces-j-2.12.3/SOURCE_COMMIT.txt"
  ant_build "$WORK/xerces-j-2.12.3"
fi
if need xml-apis-src; then
  echo "xml-apis-src: tools/xml-commons-external-src.zip"
  unzip -q "$WORK/xerces-j/tools/xml-commons-external-src.zip" -d "$WORK/xml-apis-src"
fi
if need xpath20-j; then
  echo "xpath20-j: xpath20 at ${XPATH20_COMMIT:0:9}"
  export_tree "$XP" "$XPATH20_COMMIT" "$WORK/xpath20-j"
  echo "xercesj/xpath20 at $XPATH20_COMMIT (git archive of $XPATH20_URL, by tools/setup-work.sh)" > "$WORK/xpath20-j/SOURCE.txt"
fi

# a download, kept in WORK/download and checked against its SHA (sha1sum or sha256sum)
fetch() { # url sum-program sum
  local f="$WORK/download/$(basename "$1")"
  mkdir -p "$WORK/download"
  if [ ! -f "$f" ]; then
    [ "$DOWNLOAD" = 1 ] || return 1
    echo "  downloading $1"
    curl -fsSL -o "$f.part" "$1"
    mv "$f.part" "$f"
  fi
  echo "$3 *$f" | "$2" -c --quiet - || { echo "checksum mismatch: $f"; exit 1; }
  echo "$f"
}

if [ ! -e "$WORK/cup-j" ] || [ "$FORCE" = 1 ]; then
  if JAR="$(fetch "$CUP_URL" sha1sum "$CUP_SHA1")"; then
    JAR="$(echo "$JAR" | tail -1)"
    rm -rf "$WORK/cup-j"; mkdir -p "$WORK/cup-j"
    echo "cup-j: CUP 0.10k runtime sources"
    unzip -q "$JAR" 'java_cup/runtime/*.java' -d "$WORK/cup-j"
    cp "$WORK/xerces-j/LICENSE.cupv10k-runtime.txt" "$WORK/cup-j/"
    echo "CUP 0.10k runtime source: edu.princeton.cup:java-cup:10k sources jar from Maven Central (SHA-1 $CUP_SHA1), by tools/setup-work.sh. Its runtime .class files are byte-identical to xpath20's lib/cupv10k-runtime.jar." > "$WORK/cup-j/SOURCE.txt"
  else
    echo "cup-j: skipped (needs --download: $CUP_URL)"
  fi
else
  echo "cup-j: exists, kept (--force to rebuild)"
fi

if [ ! -e "$WORK/conformance" ] || [ "$FORCE" = 1 ]; then
  if A="$(fetch "$XMLTS_URL" sha256sum "$XMLTS_SHA256")" && B="$(fetch "$XSTS_URL" sha256sum "$XSTS_SHA256")"; then
    A="$(echo "$A" | tail -1)"; B="$(echo "$B" | tail -1)"
    rm -rf "$WORK/conformance"; mkdir -p "$WORK/conformance/xmlts" "$WORK/conformance/xsts"
    echo "conformance: W3C XML and XML Schema 1.0 suites"
    tar -xzf "$A" -C "$WORK/conformance/xmlts"
    tar -xzf "$B" -C "$WORK/conformance/xsts"
  else
    echo "conformance: skipped (needs --download: $XMLTS_URL, $XSTS_URL)"
  fi
else
  echo "conformance: exists, kept (--force to rebuild)"
fi

echo
echo "WORK is $WORK. Next: regenerate as tools/port/README.md describes; git status should show no change."
echo "The [Explicit] conformance tests read XERCES_CONFORMANCE_DIR=$WORK/conformance and"
echo "XERCES_XSD11_SUITE_DIR=$T/w3c_xmlschema11-testsuite (README.md)."
