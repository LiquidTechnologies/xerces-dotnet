#!/usr/bin/env python3
"""
j2cs.py - mechanical Java -> C# pre-pass for the LiquidTechnologies Xerces port.

Implements the mechanical parts of docs/PortingConventions.md:
  * package -> namespace mapping, imports -> usings
  * Javadoc -> XML doc comments
  * member naming (PascalCase methods, getters/setters -> properties)
  * interface constants -> static classes
  * modifier mapping (virtual/override/internal/protected internal/sealed/readonly/const)
  * a set of regex/token based body rewrites (String API, collections, exceptions, ...)

The output is a starting point: it is expected to need manual fixes, driven by compiler errors.

Usage:
  j2cs.py index  -o index.json  <java-root>:<file-list-or-dir> ...
  j2cs.py convert --index index.json --root <java-root> --out <cs-root> [--strip-ns PREFIX] [--tests] files...
"""
import argparse
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import portenv  # noqa: E402  (tools/port locations)

# ---------------------------------------------------------------------------
# Configuration
# ---------------------------------------------------------------------------

CS_ONLY_KEYWORDS = {
    'as', 'base', 'checked', 'decimal', 'delegate', 'event', 'explicit', 'extern', 'fixed',
    'foreach', 'implicit', 'in', 'internal', 'is', 'lock', 'namespace', 'object', 'operator',
    'out', 'override', 'params', 'readonly', 'ref', 'sbyte', 'sealed', 'sizeof', 'stackalloc',
    'string', 'struct', 'typeof', 'uint', 'ulong', 'unchecked', 'unsafe', 'ushort', 'using',
    'virtual', 'bool',
}

JAVA_KEYWORDS_CALLLIKE = {
    'if', 'for', 'while', 'switch', 'catch', 'synchronized', 'return', 'new', 'throw', 'super',
    'this', 'do', 'else', 'try', 'finally', 'case', 'assert', 'lock', 'foreach', 'typeof',
    'sizeof', 'nameof', 'default', 'using', 'base', 'checked', 'unchecked',
}

# Java type name -> C# type name (used for declarations and in bodies)
TYPE_MAP = {
    'boolean': 'bool',
    'byte': 'sbyte',
    'String': 'string',
    'Object': 'object',
    'Class': 'Type',
    'ClassLoader': 'object',
    'Thread': 'JavaThread',
    'InternalError': 'InvalidOperationException',
    'WeakHashMap': 'JavaWeakHashMap',
    'Number': 'object',
    'BigInteger': 'BigInteger',  # so type_rep sees it (phase5/patch_bigintlocal.py)
    'InputStream': 'Stream',
    'BufferedInputStream': 'JavaBufferedInputStream',  # phase8/patch_filterio.py
    'FilterOutputStream': 'JavaFilterOutputStream',  # phase9/patch_socketio.py
    'DataInputStream': 'JavaDataInputStream',  # phase9/patch_socketio.py
    'DataOutputStream': 'JavaDataOutputStream',  # phase9/patch_socketio.py
    'ServerSocket': 'JavaServerSocket',  # phase9/patch_socketio.py
    'Socket': 'JavaSocket',  # phase9/patch_socketio.py
    'Runnable': 'JavaRunnable',  # phase9/patch_socketio.py
    'OutputStream': 'Stream',
    'Reader': 'TextReader',
    'Writer': 'TextWriter',
    'PrintWriter': 'TextWriter',
    'PrintStream': 'TextWriter',
    'StringBuffer': 'StringBuilder',
    'URL': 'Uri',
    # 'URI' is not mapped: Xerces has its own org.apache.xerces.util.URI (see IMPORT_TYPE_MAP)
    'File': 'FileInfo',
    'Locale': 'CultureInfo',
    'Date': 'JavaDate',
    'Calendar': 'JavaCalendar',
    'GregorianCalendar': 'JavaGregorianCalendar',
    'TimeZone': 'JavaTimeZone',
    'SimpleTimeZone': 'JavaSimpleTimeZone',
    'Vector': 'ArrayList',
    'Stack': 'JavaStack',
    'WeakReference': 'JavaWeakReference',
    'HashSet': 'HashSet<object>',
    'List': 'IList',
    'ArrayList': 'ArrayList',
    'HashMap': 'Hashtable',
    'Map': 'IDictionary',
    # boxed types can be null in Java (Boolean getFeatureDefault() returns null for "no default")
    'Integer': 'int?',
    'Long': 'long?',
    'Short': 'short?',
    'Character': 'char?',
    'Boolean': 'bool?',
    'Double': 'double?',
    'Float': 'float?',
    'Byte': 'sbyte?',
    'Throwable': 'Exception',
    'RuntimeException': 'Exception',
    'Error': 'Exception',
    'IllegalArgumentException': 'ArgumentException',
    'IllegalStateException': 'InvalidOperationException',
    'UnsupportedOperationException': 'NotSupportedException',
    'NullPointerException': 'NullReferenceException',
    'IndexOutOfBoundsException': 'ArgumentOutOfRangeException',
    'ArrayIndexOutOfBoundsException': 'IndexOutOfRangeException',
    'StringIndexOutOfBoundsException': 'ArgumentOutOfRangeException',
    'ClassCastException': 'InvalidCastException',
    'NumberFormatException': 'FormatException',
    'URISyntaxException': 'UriFormatException',
    'CloneNotSupportedException': 'NotSupportedException',
    'UnsupportedEncodingException': 'ArgumentException',
    'NoSuchElementException': 'InvalidOperationException',
    'EmptyStackException': 'InvalidOperationException',
    'InterruptedException': 'System.Threading.ThreadInterruptedException',
    'SecurityException': 'System.Security.SecurityException',
    'ClassNotFoundException': 'TypeLoadException',
    'InstantiationException': 'MissingMethodException',
    'IllegalAccessException': 'MemberAccessException',
    'LinkageError': 'TypeLoadException',
    'EOFException': 'EndOfStreamException',
    # raw Collection in bodies and Collection.class (signatures: map_type)
    'Collection': 'ICollection',
    # java.lang.reflect (the engine's Fs* operators); Class.getMethod -> Compat Type.GetJavaMethod
    # (hand fix: the Java method name maps to the C# one), getTargetException() -> Compat extension.
    # Method itself is in IMPORT_TYPE_MAP (Xerces has OutputFormat.Method)
    'InvocationTargetException': 'System.Reflection.TargetInvocationException',
    'NoSuchMethodException': 'MissingMethodException',
}

# Java types mapped only in files that import them (Emitter.emit_file): the engine uses java.net.URI,
# Xerces its own org.apache.xerces.util.URI under the same short name.
IMPORT_TYPE_MAP = {
    'java.net.URI': ('URI', 'JavaUri'),
    # Xerces' serializer has its own OutputFormat.Method
    'java.lang.reflect.Method': ('Method', 'System.Reflection.MethodInfo'),
}

# Static member rewrites
STATIC_MAP = [
    (r'\bnew\s+URL\s*\(', 'JavaUrl.NewUrl('),
    (r'\bShort\.parseShort\s*\(', 'JavaShort.ParseShort('),
    (r'\bShort\.valueOf\s*\(', 'JavaShort.ValueOf('),
    (r'\bByte\.parseByte\s*\(', 'JavaByte.ParseByte('),
    (r'\bByte\.valueOf\s*\(', 'JavaByte.ValueOf('),
    (r'\bLong\.valueOf\s*\(', 'JavaLong.ValueOf('),
    (r'\bCharacter\.valueOf\s*\(', 'JavaCharacter.ValueOf('),
    (r'\bCharacter\.getType\s*\(', 'JavaCharacter.GetType('),
    (r'\bCharacter\.(UNASSIGNED|UPPERCASE_LETTER|LOWERCASE_LETTER|TITLECASE_LETTER|MODIFIER_LETTER|OTHER_LETTER|NON_SPACING_MARK|ENCLOSING_MARK|COMBINING_SPACING_MARK|DECIMAL_DIGIT_NUMBER|LETTER_NUMBER|OTHER_NUMBER|SPACE_SEPARATOR|LINE_SEPARATOR|PARAGRAPH_SEPARATOR|CONTROL|FORMAT|PRIVATE_USE|SURROGATE|DASH_PUNCTUATION|START_PUNCTUATION|END_PUNCTUATION|CONNECTOR_PUNCTUATION|OTHER_PUNCTUATION|MATH_SYMBOL|CURRENCY_SYMBOL|MODIFIER_SYMBOL|OTHER_SYMBOL|INITIAL_QUOTE_PUNCTUATION|FINAL_QUOTE_PUNCTUATION)\b', r'JavaCharacter.\1'),
    (r'\bFloat\.floatToIntBits\s*\(', 'JavaFloat.FloatToIntBits('),
    (r'\bDouble\.doubleToLongBits\s*\(', 'JavaDouble.DoubleToLongBits('),
    (r'\bBoolean\.getBoolean\s*\(', 'JavaBoolean.GetBoolean('),
    (r'\bFile\.separatorChar\b', 'System.IO.Path.DirectorySeparatorChar'),
    (r'\bFile\.separator\b', 'System.IO.Path.DirectorySeparatorChar'),  # phase8/patch_fileseparator.py
    (r'\bLocale\.getISOLanguages\s*\(', 'JavaLocale.GetISOLanguages('),
    (r'\b(?:java\.lang\.reflect\.)?Array\.newInstance\s*\(', 'Array.CreateInstance('),
    (r'\.\s*getComponentType\s*\(\s*\)', '.GetElementType()'),
    (r'\bThread\.currentThread\(', 'JavaThread.CurrentThread('),
    (r'\bThread\.interrupted\(', 'JavaThread.Interrupted('),
    (r'\bCollections\.sort\(', 'JavaCollections.Sort('),
    (r'\b(?:java\.util\.)?Collections\.(EMPTY_LIST|EMPTY_MAP)\b', r'JavaCollections.\1'),  # phase7/patch_emptycoll.py
    (r'\bInteger\.MAX_VALUE\b', 'int.MaxValue'),
    (r'\bInteger\.MIN_VALUE\b', 'int.MinValue'),
    (r'\bLong\.MAX_VALUE\b', 'long.MaxValue'),
    (r'\bLong\.MIN_VALUE\b', 'long.MinValue'),
    (r'\bShort\.MAX_VALUE\b', 'short.MaxValue'),
    (r'\bShort\.MIN_VALUE\b', 'short.MinValue'),
    (r'\bByte\.MAX_VALUE\b', 'sbyte.MaxValue'),
    (r'\bByte\.MIN_VALUE\b', 'sbyte.MinValue'),
    (r'\bCharacter\.MAX_VALUE\b', 'char.MaxValue'),
    (r'\bDouble\.NaN\b', 'double.NaN'),
    (r'\bDouble\.POSITIVE_INFINITY\b', 'double.PositiveInfinity'),
    (r'\bDouble\.NEGATIVE_INFINITY\b', 'double.NegativeInfinity'),
    (r'\bFloat\.NaN\b', 'float.NaN'),
    (r'\bFloat\.POSITIVE_INFINITY\b', 'float.PositiveInfinity'),
    (r'\bFloat\.NEGATIVE_INFINITY\b', 'float.NegativeInfinity'),
    (r'\bBoolean\.TRUE\b', 'true'),
    (r'\bBoolean\.FALSE\b', 'false'),
    (r'\bSystem\.arraycopy\s*\(', 'Array.Copy('),
    (r'\bnew\s+(?:java\.io\.)?PrintWriter\s*\(', 'JavaWriters.PrintWriter('),
    (r'\bnew\s+(?:java\.io\.)?OutputStreamWriter\s*\(', 'JavaWriters.OutputStreamWriter('),
    (r'\bSystem\.exit\s*\(', 'Environment.Exit('),
    (r'\bRuntime\.getRuntime\s*\(\s*\)', 'JavaRuntime.GetRuntime()'),
    (r'\bSystem\.@?out\b', 'Console.Out'),
    (r'\bSystem\.@?err\b', 'Console.Error'),
    (r'\bSystem\.getProperty\s*\(', 'JavaSystem.GetProperty('),
    (r'\bSystem\.getSecurityManager\s*\(', 'JavaSystem.GetSecurityManager('),  # phase8/patch_filterio.py
    (r'\bBoolean\.valueOf\s*\(', 'JavaBoolean.ValueOf('),  # phase8/patch_filterio.py
    (r'\bSystem\.setProperty\s*\(', 'JavaSystem.SetProperty('),
    (r'\bSystem\.clearProperty\s*\(', 'JavaSystem.ClearProperty('),
    (r'\bSystem\.currentTimeMillis\s*\(\s*\)', 'JavaSystem.CurrentTimeMillis()'),
    (r'\bSystem\.nanoTime\s*\(\s*\)', 'JavaSystem.NanoTime()'),
    (r'\bInteger\.parseInt\s*\(', 'JavaInteger.ParseInt('),
    (r'\bInteger\.valueOf\s*\(', 'JavaInteger.ValueOf('),
    (r'\b(?:java\.util\.)?Arrays\.fill\s*\(', 'JavaArrays.Fill('),
    (r'\b(?:java\.util\.)?Arrays\.equals\s*\(', 'JavaArrays.Equals('),
    (r'\bCharacter\.toUpperCase\s*\(', 'char.ToUpperInvariant('),
    (r'\bCharacter\.toLowerCase\s*\(', 'char.ToLowerInvariant('),
    (r'\bInteger\.toString\s*\(', 'JavaInteger.ToString('),
    (r'\bDouble\.toString\s*\(', 'JavaDouble.ToString('),  # phase5/patch_fixc_p5f.py
    (r'\b(?:java\.lang\.)?Class\.forName\s*\(', 'JavaClass.ForName('),  # phase5/patch_classforname.py
    (r'\b(?:java\.util\.)?Objects\.equals\s*\(', 'object.Equals('),  # phase5/patch_conv5b.py
    (r'\b(?:java\.util\.)?Arrays\.asList\s*\(', 'JavaArrays.AsList('),
    (r'\bFloat\.toString\s*\(', 'JavaFloat.ToString('),
    (r'\bInteger\.toHexString\s*\(', 'JavaInteger.ToHexString('),
    (r'\bLong\.parseLong\s*\(', 'JavaLong.ParseLong('),
    (r'\bDouble\.parseDouble\s*\(', 'JavaDouble.Parse('),
    (r'\bFloat\.parseFloat\s*\(', 'JavaFloat.Parse('),
    (r'\bString\.valueOf\s*\(', 'JavaString.ValueOf('),
    (r'\bCharacter\.isWhitespace\s*\(', 'JavaCharacter.IsWhitespace('),
    (r'\bCharacter\.isDigit\s*\(', 'JavaCharacter.IsDigit('),
    (r'\bCharacter\.isLetter\s*\(', 'JavaCharacter.IsLetter('),
    (r'\bCharacter\.isLetterOrDigit\s*\(', 'JavaCharacter.IsLetterOrDigit('),
    (r'\bCharacter\.isHighSurrogate\s*\(', 'char.IsHighSurrogate('),
    (r'\bCharacter\.isLowSurrogate\s*\(', 'char.IsLowSurrogate('),
    (r'\bMath\.max\s*\(', 'Math.Max('),
    (r'\bMath\.min\s*\(', 'Math.Min('),
    (r'\bMath\.abs\s*\(', 'Math.Abs('),
    (r'\bMath\.floor\s*\(', 'Math.Floor('),
    (r'\bMath\.ceil\s*\(', 'Math.Ceiling('),
    (r'\bMath\.pow\s*\(', 'Math.Pow('),
    (r'\bMath\.round\s*\(', 'JavaMath.Round('),
    (r'\bBigInteger\.ZERO\b', 'BigInteger.Zero'),
    (r'\bBigInteger\.ONE\b', 'BigInteger.One'),
    (r'\bBigInteger\.\s*valueOf\s*\(', 'new BigInteger('),  # also split across lines (xpath20 TestBugs)
    (r'\bnew\s+String\s*\(\s*\)', '""'),  # Java new String(): the empty string (xpath20 tests)
    (r'\bLocale\.getDefault\s*\(\s*\)', 'CultureInfo.CurrentCulture'),
    (r'\bLocale\.ENGLISH\b', 'CultureInfo.GetCultureInfo("en")'),
    (r'\bLocale\.US\b', 'CultureInfo.GetCultureInfo("en-US")'),
    (r'\b(?:java\.text\.)?MessageFormat\.format\s*\(', 'MessageFormat.Format('),
    (r'\b(?:java\.util\.)?ResourceBundle\.getBundle\s*\(', 'ResourceBundle.GetBundle('),
    (r'\bCharacter\.isSupplementaryCodePoint\s*\(', 'JavaCharacter.IsSupplementaryCodePoint('),
    (r'\bCharacter\.toChars\s*\(', 'JavaCharacter.ToChars('),
    (r'\bThread\.currentThread\s*\(\s*\)', 'System.Threading.Thread.CurrentThread'),
    # the XPath 2.0 engine's numeric types and fn:unordered
    (r'\bDouble\.isInfinite\s*\(', 'double.IsInfinity('),
    (r'\bFloat\.isInfinite\s*\(', 'float.IsInfinity('),
    (r'\bDouble\.compare\s*\(', 'JavaDouble.Compare('),
    (r'\bFloat\.compare\s*\(', 'JavaFloat.Compare('),
    (r'\bCollections\.shuffle\s*\(', 'JavaCollections.Shuffle('),
]

# Instance method rewrites: java name -> replacement, applied as ".name(" patterns
SIMPLE_CALL_MAP = {
    'equals': 'Equals',
    'hashCode': 'JavaHashCode',   # Compat.JavaObjects: Java string/boxed hash values
    'toString': 'ToString',
    'getClass': 'GetType',
    'toLowerCase': 'ToLowerInvariant',
    'toUpperCase': 'ToUpperInvariant',
    'startsWith': 'StartsWith',
    'endsWith': 'EndsWith',
    'indexOf': 'IndexOf',
    'lastIndexOf': 'LastIndexOf',
    'toCharArray': 'ToCharArray',
    'trim': 'JavaTrim',
    'intern': 'Intern',
    'compareTo': 'CompareToOrdinal',
    'equalsIgnoreCase': 'EqualsIgnoreCase',
    'println': 'WriteLine',
    'print': 'Write',
    'append': 'Append',
    'addElement': 'Add',
    'removeElementAt': 'RemoveAt',
    'removeAllElements': 'Clear',
    'containsKey': 'ContainsKey',
    'printStackTrace': 'PrintStackTrace',
    'split': 'JavaSplit',   # Compat: Java regex split (string.Split is a literal split)
    'getMessage': None,   # handled as property
    'nextInt': 'Next',   # java.util.Random
    'getObject': 'GetObject',
}

# Getter-like methods that must stay methods even with no parameters.
KEEP_METHOD_GETTERS = {
    'getElementText',  # StAX: reads ahead
    'getClass',
    'getInstance',
}

# ---------------------------------------------------------------------------
# Utilities
# ---------------------------------------------------------------------------

def pascal(name):
    if not name:
        return name
    return name[0].upper() + name[1:]


def esc_ident(name):
    return '@' + name if name in CS_ONLY_KEYWORDS else name


def source_origin(pkg):
    """(origin, version) named in a converted file's header comment."""
    if pkg == XPATH2_PREFIX or pkg.startswith(XPATH2_PREFIX + '.'):
        return 'the Eclipse PsychoPath XPath 2.0 processor', 'xercesj/xpath20 commit be006f92'
    if pkg == 'java_cup.runtime':
        return 'the CUP parser generator runtime', 'version 0.10k'
    if pkg == XSD11_TEST_PACKAGE or pkg.startswith(XSD11_TEST_PACKAGE + '.'):
        return 'the Apache Xerces-J XML Schema 1.1 tests', 'xml-schema-1.1-tests commit c4710e26'
    return 'Apache Xerces-J', 'commit 12a1d295'


# XPath 2.0 engine (xercesj/xpath20): org.eclipse.wst.xml.xpath2.processor.internal.types ->
# LiquidTechnologies.XPath2.Processor.Internal.Types; the CUP parser runtime java_cup.runtime ->
# LiquidTechnologies.JavaCup.Runtime. Both compile into LiquidTechnologies.Xerces.
XPATH2_PREFIX = 'org.eclipse.wst.xml.xpath2'
# Package segments whose plain Pascal form would clash with a type: the engine's
# processor.internal.function.Function (a namespace and a type named Function cannot be told apart).
XPATH2_SEGMENTS = {'function': 'Functions'}
# The engine's test plug-in (org.eclipse.wst.xml.xpath2.processor.tests) has its own packages, which
# the engine does not use: processor.test -> LiquidTechnologies.XPath2.Tests.Processor (a namespace
# ending in .Test would clash with NUnit's [Test]) and processor.testsuite.<x> ->
# LiquidTechnologies.XPath2.Tests.Processor.Testsuite.<X>. Mapped the same way wherever they are named,
# so the converted tests find each other.
XPATH2_TEST_PACKAGES = (XPATH2_PREFIX + '.processor.test', XPATH2_PREFIX + '.processor.testsuite')
# processor.testsuite.schema: a namespace ending in .Schema hides javax.xml.validation.Schema, which
# its tests use
XPATH2_TEST_SEGMENTS = {'schema': 'Schemas'}
# Libraries the xpath20 tests use, replaced by hand-written stand-ins in the test project: JUnit 3
# (junit.framework.TestCase), XMLUnit 1.2 (XMLTestCase) and the Eclipse/OSGi bundle lookup.
TEST_SHIM_PACKAGES = {
    'junit.framework': 'LiquidTechnologies.XPath2.Tests.JUnit',
    'org.custommonkey.xmlunit': 'LiquidTechnologies.XPath2.Tests.XmlUnit',
    'org.osgi.framework': 'LiquidTechnologies.XPath2.Tests.Osgi',
    'org.eclipse.core.runtime': 'LiquidTechnologies.XPath2.Tests.Osgi',
}
# Xerces-J's XML Schema 1.1 JUnit tests (xerces-j-tests branch xml-schema-1.1-tests, package
# org.apache.xerces.tests) -> LiquidTechnologies.Xerces.Tests.Xsd11, converted by
# tools/port/xerces/xsd11tests.sh into tests/LiquidTechnologies.Xerces.Tests/Xsd11.
XSD11_TEST_PACKAGE = 'org.apache.xerces.tests'


def map_package(pkg, tests=False):
    segs = pkg.split('.')
    if pkg in TEST_SHIM_PACKAGES:
        return TEST_SHIM_PACKAGES[pkg]
    if pkg == XSD11_TEST_PACKAGE or pkg.startswith(XSD11_TEST_PACKAGE + '.'):
        return '.'.join(['LiquidTechnologies.Xerces.Tests.Xsd11'] + [pascal(s) for s in segs[4:]])
    if any(pkg == p or pkg.startswith(p + '.') for p in XPATH2_TEST_PACKAGES):
        rest = segs[len(XPATH2_PREFIX.split('.')) + 1:]
        if rest[0] == 'test':
            rest = rest[1:]
        return '.'.join(['LiquidTechnologies.XPath2.Tests.Processor'] + [XPATH2_TEST_SEGMENTS.get(s, pascal(s)) for s in rest])
    if pkg == XPATH2_PREFIX or pkg.startswith(XPATH2_PREFIX + '.'):
        rest = segs[len(XPATH2_PREFIX.split('.')):]
        return '.'.join(['LiquidTechnologies.XPath2' + ('.Tests' if tests else '')]
                        + [XPATH2_SEGMENTS.get(s, pascal(s)) for s in rest])
    if pkg == 'java_cup.runtime':
        return 'LiquidTechnologies.JavaCup.Runtime'
    if tests:
        return 'LiquidTechnologies.Xerces.Tests.' + '.'.join(pascal(s) for s in segs)
    if pkg.startswith('org.apache.'):
        return 'LiquidTechnologies.' + '.'.join(pascal(s) for s in segs[2:])
    return 'LiquidTechnologies.Xerces.Apis.' + '.'.join(pascal(s) for s in segs)


def mask_source(src):
    """Return a copy of src with comments and string/char literal *contents* blanked
    (same length), so structure can be parsed with simple scanning."""
    out = list(src)
    i, n = 0, len(src)
    while i < n:
        c = src[i]
        if c == '/' and i + 1 < n and src[i + 1] == '/':
            j = src.find('\n', i)
            j = n if j < 0 else j
            for k in range(i, j):
                out[k] = ' '
            i = j
        elif c == '/' and i + 1 < n and src[i + 1] == '*':
            j = src.find('*/', i + 2)
            j = n if j < 0 else j + 2
            for k in range(i, j):
                if out[k] != '\n':
                    out[k] = ' '
            i = j
        elif c == '"' or c == "'":
            q = c
            j = i + 1
            while j < n and src[j] != q:
                if src[j] == '\\':
                    j += 1
                j += 1
            for k in range(i + 1, min(j, n)):
                out[k] = ' '
            i = j + 1
        else:
            i += 1
    return ''.join(out)


def find_matching(mask, i, open_c='{', close_c='}'):
    depth = 0
    n = len(mask)
    while i < n:
        c = mask[i]
        if c == open_c:
            depth += 1
        elif c == close_c:
            depth -= 1
            if depth == 0:
                return i
        i += 1
    return -1


def split_top(s, sep=','):
    """Split on top-level separators. '<' only opens a bracket after a type name (Foo<...>), and
    '>' only closes an open '<', so comparisons such as 'a > b' inside arguments do not count."""
    parts, cur = [], []
    stack = []
    for i, c in enumerate(s):
        if c in '([{':
            stack.append(c)
        elif c in ')]}':
            while stack and stack[-1] == '<':
                stack.pop()
            if stack:
                stack.pop()
        elif c == '<':
            if re.search(r'(?:^|[^\w])[A-Z][\w.]*\s*$', s[:i]) and re.match(r'\s*(?:[A-Z?>]|int\b|bool\b|string\b|object\b)', s[i + 1:]):
                stack.append('<')
        elif c == '>':
            if stack and stack[-1] == '<':
                stack.pop()
        depth = len(stack)
        if c == sep and depth == 0:
            parts.append(''.join(cur))
            cur = []
        else:
            cur.append(c)
    if ''.join(cur).strip():
        parts.append(''.join(cur))
    return parts


def strip_generics_raw(t):
    return re.sub(r'<.*>', '', t)


# types declared in the file being converted: they shadow TYPE_MAP entries of the same name
# (sax/Writer.java declares Writer; java.io.Writer is then written qualified and still maps to TextWriter)
FILE_TYPES = set()


def declared_types(java_text):
    return set(re.findall(r'^[ \t]*(?:(?:public|protected|private|static|final|abstract)\s+)*(?:class|interface|enum)\s+(\w+)',
                          java_text, re.M))


def map_type(t, ctx=None):
    t = t.strip()
    t = re.sub(r'\bfinal\s+', '', t)
    dims = ''
    while t.endswith('[]'):
        dims += '[]'
        t = t[:-2].strip()
    if t.endswith('...'):
        return 'params ' + map_type(t[:-3]) + '[]' + dims
    # generics: Foo<A, B>
    m = re.match(r'^([\w.]+)\s*<(.*)>$', t)
    if m:
        base, args = m.group(1), m.group(2)
        mapped_args = [map_type(a).rstrip('?') if a.strip() not in ('?',) else 'object' for a in split_top(args)]
        mapped_args = [re.sub(r'^\?\s+(extends|super)\s+', '', a) for a in mapped_args]
        base_m = {'List': 'List', 'ArrayList': 'List', 'Vector': 'List', 'Map': 'Dictionary',
                  'HashMap': 'Dictionary', 'Hashtable': 'Dictionary', 'Set': 'HashSet',
                  'HashSet': 'HashSet', 'Iterator': 'Iterator', 'Collection': 'ICollection',
                  'LinkedList': 'List', 'TreeMap': 'SortedDictionary', 'Stack': 'JavaStack',
                  'Class': 'Type'}.get(base, map_type(base))
        if base_m == 'Type':
            return 'Type' + dims
        return '%s<%s>%s' % (base_m, ', '.join(mapped_args), dims)
    t = map_qualified(t)
    if t in FILE_TYPES:
        return t + dims
    if t in ('Set', 'Collection') and t not in FILE_TYPES:
        return 'ICollection' + dims
    if t == 'BigInteger' and CURRENT_FILE.get('package') in NULLABLE_BIGINTEGER_PACKAGES:
        return 'BigInteger?' + dims
    return TYPE_MAP.get(t, t) + dims


# Packages where Java uses a null BigInteger for 'not set' (see phase5/patch_p5b.py).
NULLABLE_BIGINTEGER_PACKAGES = ('org.apache.xerces.jaxp.datatype',)


def map_qualified(text):
    """Rewrite fully qualified Java names (org.w3c.dom.Node) to C# namespaces."""
    def rep(m):
        full = m.group(0).replace('@', '')  # a segment that is a C# keyword was already escaped
        parts = full.split('.')
        # find first capitalised segment = type
        for i, p in enumerate(parts):
            if p[:1].isupper():
                pkg = '.'.join(parts[:i])
                rest = '.'.join(parts[i:])
                if pkg.startswith('java.') or pkg.startswith('javax.xml.') is False and pkg.startswith('javax.'):
                    return TYPE_MAP.get(parts[i], parts[i]) + ('.' + '.'.join(parts[i + 1:]) if i + 1 < len(parts) else '')
                return map_package(pkg) + '.' + rest
        if full.startswith('java_cup.runtime.'):
            return map_package('java_cup.runtime') + full[len('java_cup.runtime'):]
        return full
    return re.sub(r'\b(?:java_cup\.runtime\.\w+(?:\.\w+)*|(?:org\.(?:w3c|xml|apache|eclipse\.wst\.xml\.xpath2)|javax\.xml|java\.(?:util|io|net|math|lang))(?:\.@?[a-z_][a-z0-9_]*)*\.[A-Z]\w*(?:\.\w+)*)', rep, text)


# ---------------------------------------------------------------------------
# Javadoc conversion
# ---------------------------------------------------------------------------

def xml_escape(s):
    return s.replace('&', '&amp;').replace('<', '&lt;').replace('>', '&gt;')


def convert_cref(ref, props):
    ref = ref.strip()
    ref = re.sub(r'\(.*\)', '', ref)
    if '#' in ref:
        cls, mem = ref.split('#', 1)
        mem_cs = props.get(mem, pascal(mem))
        cls = map_qualified(cls) if '.' in cls else cls
        cls = TYPE_MAP.get(cls, cls)
        return (cls + '.' + mem_cs) if cls else mem_cs
    ref = map_qualified(ref) if '.' in ref else ref
    return TYPE_MAP.get(ref, ref)


def convert_inline(text, props):
    def link(m):
        kind, body = m.group(1), m.group(2).strip()
        if kind in ('link', 'linkplain'):
            parts = body.split(None, 1)
            if len(parts) == 2:
                return '<see cref="%s">%s</see>' % (convert_cref(parts[0], props), parts[1])
            return '<see cref="%s"/>' % convert_cref(parts[0], props)
        if kind == 'code':
            return '<c>%s</c>' % xml_escape(body)
        if kind == 'literal':
            return xml_escape(body)
        if kind == 'inheritDoc':
            return '<inheritdoc/>'
        if kind == 'docRoot':
            return ''
        if kind == 'value':
            return '<see cref="%s"/>' % convert_cref(body, props) if body else ''
        return body
    text = re.sub(r'\{@(\w+)\s*([^{}]*)\}', link, text)
    text = re.sub(r'</?(code|tt)>', lambda m: '</c>' if m.group(0).startswith('</') else '<c>', text, flags=re.I)
    text = re.sub(r'</?p>', '', text, flags=re.I)
    return text


def convert_javadoc(raw, props, indent):
    """raw: full /** ... */ text. Returns (lines, deprecated_text_or_None)."""
    body = raw.strip()
    body = body[3:] if body.startswith('/**') else body
    body = body[:-2] if body.endswith('*/') else body
    lines = []
    for ln in body.split('\n'):
        ln = ln.rstrip()
        ln = re.sub(r'^\s*\*\s?', '', ln) if re.match(r'^\s*\*', ln) else ln.strip()
        lines.append(ln)
    # trim blank edges
    while lines and not lines[0].strip():
        lines.pop(0)
    while lines and not lines[-1].strip():
        lines.pop()
    main, tags, cur = [], [], None
    for ln in lines:
        m = re.match(r'^@(\w+)\s*(.*)$', ln.strip())
        if m:
            cur = [m.group(1), m.group(2)]
            tags.append(cur)
        elif cur is not None:
            cur[1] += '\n' + ln
        else:
            main.append(ln)
    out = []
    deprecated = None

    def emit_block(tag_open, text, tag_close):
        text = convert_inline(text.strip(), props)
        tl = text.split('\n') if text else ['']
        if len(tl) == 1:
            out.append('%s%s%s' % (tag_open, tl[0].strip(), tag_close))
        else:
            out.append(tag_open)
            for t in tl:
                out.append(t)
            out.append(tag_close)

    main_text = '\n'.join(main).strip()
    if main_text:
        emit_block('<summary>', main_text, '</summary>')
    for name, val in tags:
        val = val.strip()
        if name == 'param':
            p = val.split(None, 1)
            pname = p[0] if p else ''
            if pname.startswith('<'):
                continue
            emit_block('<param name="%s">' % pname, p[1] if len(p) > 1 else '', '</param>')
        elif name in ('return', 'returns'):
            emit_block('<returns>', val, '</returns>')
        elif name in ('throws', 'exception'):
            p = val.split(None, 1)
            if p:
                emit_block('<exception cref="%s">' % convert_cref(p[0], props), p[1] if len(p) > 1 else '', '</exception>')
        elif name == 'see':
            if val.startswith('<') or val.startswith('"'):
                emit_block('<seealso>', re.sub(r'<[^>]+>', '', val).strip('"'), '</seealso>') if False else None
            else:
                out.append('<seealso cref="%s"/>' % convert_cref(re.sub(r'\(.*', '', val.split('(')[0] if '(' in val else val.split()[0]), props))
        elif name == 'deprecated':
            deprecated = ' '.join(convert_inline(val, props).split()) or 'Deprecated.'
        # drop @author @version @since @serial etc.
    return ['%s/// %s' % (indent, l) if l else '%s///' % indent for l in out], deprecated


# ---------------------------------------------------------------------------
# Code body translation
# ---------------------------------------------------------------------------

PLACEHOLDER = '\u0001%d\u0001'


def protect(src):
    """Replace comments and literals with placeholders. Returns (text, table)."""
    table = []
    out = []
    i, n = 0, len(src)
    while i < n:
        c = src[i]
        if c == '/' and i + 1 < n and src[i + 1] in '/*':
            if src[i + 1] == '/':
                j = src.find('\n', i)
                j = n if j < 0 else j
            else:
                j = src.find('*/', i + 2)
                j = n if j < 0 else j + 2
            table.append(('comment', src[i:j]))
            out.append(PLACEHOLDER % (len(table) - 1))
            i = j
        elif c in '"\'':
            j = i + 1
            while j < n and src[j] != c:
                if src[j] == '\\':
                    j += 1
                j += 1
            table.append(('lit', src[i:j + 1]))
            out.append(PLACEHOLDER % (len(table) - 1))
            i = j + 1
        else:
            out.append(c)
            i += 1
    return ''.join(out), table


def restore(text, table, convert_comment=None):
    def rep(m):
        kind, val = table[int(m.group(1))]
        if kind == 'lit':
            return fix_literal(val)
        if convert_comment:
            return convert_comment(val)
        return val
    prev = None
    while prev != text:
        prev = text
        text = re.sub('\u0001(\\d+)\u0001', rep, text)
    return text


def fix_literal(lit):
    """Java literal -> C#. \\u escapes are identical; Java octal escapes (\\0 to \\377, used by the
    generated CUP/JFlex tables) have no C# form except \\0, so they become \\uXXXX."""
    if '\\' not in lit:
        return lit
    out = []
    i, n = 0, len(lit)
    while i < n:
        c = lit[i]
        if c == '\\' and i + 1 < n:
            j = i + 1
            if lit[j] in '01234567':
                k = j + 1
                limit = j + (3 if lit[j] in '0123' else 2)
                while k < limit and k < n and lit[k] in '01234567':
                    k += 1
                out.append('\\0' if lit[j:k] == '0' else '\\u%04x' % int(lit[j:k], 8))
                i = k
                continue
            out.append(lit[i:i + 2])
            i += 2
            continue
        out.append(c)
        i += 1
    return ''.join(out)


def _assert_statements(text):
    """Java 'assert cond;' / 'assert cond : detail;' -> JavaAssert.Assert(cond[, detail]).

    Compat JavaAssert is [Conditional("JAVA_ASSERTIONS")]: off by default, as Java runs without -ea
    (Debug.Assert would fire in Debug builds where Java goes on, e.g. NodeType.dom_to_xpath)."""
    out = []
    pos = 0
    for m in re.finditer(r'(?<![\w.$@\u0001])assert\b(?=\s*[^\s=;.])', text):
        if m.start() < pos:
            continue
        # 'assert (c);' is a statement only where a statement starts (else a call of a method 'assert')
        if re.match(r'\s*\(', text[m.end():]) and not re.search(r'(?:^|[;{}])(?:\s|\u0001\d+\u0001)*$', text[max(0, m.start() - 300):m.start()]):
            continue
        depth = 0
        ternary = 0
        colon = -1
        i = m.end()
        while i < len(text):
            c = text[i]
            if c in '([{':
                depth += 1
            elif c in ')]}':
                depth -= 1
            elif depth == 0 and c == '?':
                ternary += 1
            elif depth == 0 and c == ':':
                if ternary:
                    ternary -= 1
                elif colon < 0:
                    colon = i
            elif depth == 0 and c == ';':
                break
            i += 1
        if colon >= 0:
            cond, detail = text[m.end():colon].strip(), text[colon + 1:i].strip()
            call = 'JavaAssert.Assert(%s, %s)' % (cond, detail)
        else:
            call = 'JavaAssert.Assert(%s)' % text[m.end():i].strip()
        out.append(text[pos:m.start()])
        out.append(call)
        pos = i
    out.append(text[pos:])
    return ''.join(out)


def parse_args_at(text, open_idx):
    """text[open_idx] == '('. Returns (args list, close_idx)."""
    depth = 0
    i = open_idx
    n = len(text)
    while i < n:
        c = text[i]
        if c in '([{':
            depth += 1
        elif c in ')]}':
            depth -= 1
            if depth == 0:
                inner = text[open_idx + 1:i]
                return [a.strip() for a in split_top(inner)] if inner.strip() else [], i
        i += 1
    return None, -1


def receiver_start(text, end):
    """Find start of the primary expression ending at text[end-1] (e.g. 'a.b(c)[d]')."""
    i = end - 1
    while i >= 0:
        c = text[i]
        if c in ')]':
            open_c = '(' if c == ')' else '['
            depth = 0
            while i >= 0:
                if text[i] == c:
                    depth += 1
                elif text[i] == open_c:
                    depth -= 1
                    if depth == 0:
                        break
                i -= 1
            i -= 1
            continue
        if c.isalnum() or c in '_.\u0001$@':
            i -= 1
            continue
        break
    return i + 1


def rewrite_calls(text, name, fn):
    """Rewrite every '.name(args)' using fn(receiver, args) -> replacement for receiver+call."""
    pat = re.compile(r'\.\s*' + name + r'\s*\(')
    pos = 0
    while True:
        m = pat.search(text, pos)
        if not m:
            return text
        open_idx = m.end() - 1
        args, close = parse_args_at(text, open_idx)
        if args is None:
            return text
        rstart = receiver_start(text, m.start())
        receiver = text[rstart:m.start()]
        rep = fn(receiver, args)
        if rep is None:
            pos = m.end()
            continue
        text = text[:rstart] + rep + text[close + 1:]
        pos = rstart + len(rep)


class Ctx:
    def __init__(self, index, cls_name=None, props=None, setters=None, type_params=()):
        self.index = index
        self.cls_name = cls_name
        self.props = props or {}       # getter java name -> C# property name (global + local)
        self.setters = setters or {}   # setter java name -> C# property name
        self.inner = False             # code of a Java non-static inner class (has 'outer')
        self.own_getters = None        # java getter names of this class chain + enclosing classes
        self.own_setters = None        # java setter names that are property setters there


GENERIC_BASES = ('Vector', 'ArrayList', 'LinkedList', 'List', 'HashMap', 'Hashtable', 'Map', 'TreeMap',
                 'HashSet', 'Set', 'Collection', 'Iterator', 'Stack')


def rewrite_generics(text):
    """Map generic Java collection types inside code to their C# generic equivalents (map_type),
    and the diamond 'new X<>(' to target-typed 'new('."""
    # assignments and returns only: a method argument has no target type (phase5/patch_diamond.py)
    text = re.sub(r'((?:[^=!<>]=|\breturn)\s*)new\s+[A-Z][\w.]*\s*<\s*>\s*(?=\()', r'\1new', text)
    pat = re.compile(r'(?<![\w.$])(new\s+)?(' + '|'.join(GENERIC_BASES) + r')\s*<')
    pos = 0
    while True:
        m = pat.search(text, pos)
        if not m:
            return text
        i = m.end() - 1
        depth = 0
        j = i
        while j < len(text):
            if text[j] == '<':
                depth += 1
            elif text[j] == '>':
                depth -= 1
                if depth == 0:
                    break
            elif text[j] in ';{}()=' or (text[j] == '&' and text[j + 1:j + 2] == '&'):
                j = -1
                break
            j += 1
        if j < 0 or j >= len(text):
            pos = m.end()
            continue
        inner = text[i + 1:j].strip()
        if m.group(1) and inner == '':
            rep = 'new'
            k = j + 1
            while k < len(text) and text[k] == ' ':
                k += 1
            text = text[:m.start()] + rep + text[k:]
            pos = m.start() + len(rep)
            continue
        if inner == '':
            pos = m.end()
            continue
        mapped = map_type(m.group(2) + '<' + inner + '>')
        rep = (m.group(1) or '') + mapped
        text = text[:m.start()] + rep + text[j + 1:]
        pos = m.start() + len(rep)


def _match_brace(text, i):
    depth = 0
    for j in range(i, len(text)):
        if text[j] == '{':
            depth += 1
        elif text[j] == '}':
            depth -= 1
            if depth == 0:
                return j
    return -1


def _match_paren(text, i):
    depth = 0
    for j in range(i, len(text)):
        if text[j] == '(':
            depth += 1
        elif text[j] == ')':
            depth -= 1
            if depth == 0:
                return j
    return -1


def _line_indent(text, pos):
    ls = text.rfind('\n', 0, pos) + 1
    m = re.match(r'[ \t]*', text[ls:])
    return m.group(0)


def rewrite_labels(text):
    """Java labeled break/continue -> goto (PortingConventions §4: 'Labeled break/continue').
    'continue L;' -> 'goto L_continue;' with 'L_continue: ;' at the end of the loop body;
    'break L;' -> 'goto L_break;' with 'L_break: ;' after the labeled statement.
    Works on protected text (comments/literals are placeholders)."""
    lab = re.compile(r'(?<![\w.?:@])([A-Za-z_]\w*)\s*:[ \t]*\n?[ \t]*(?=(?:for|while|do|switch)\b|\{)')
    done = set()
    while True:
        cands = [m for m in lab.finditer(text)
                 if m.group(1) not in ('default', 'case') and m.group(1) not in done
                 and re.search(r'\b(?:break|continue)\s+' + re.escape(m.group(1)) + r'\s*;', text)]
        if not cands:
            return text
        m = cands[-1]
        name = m.group(1)
        st = m.end()
        kw = re.match(r'(for|while|do|switch)\b', text[st:])
        if kw is None:
            body_open = st
            body_close = _match_brace(text, body_open)
            stmt_end = body_close
        elif kw.group(1) == 'do':
            body_open = text.find('{', st)
            body_close = _match_brace(text, body_open)
            semi = text.find(';', body_close)
            stmt_end = semi
        else:
            po = text.find('(', st)
            pc = _match_paren(text, po)
            k = pc + 1
            while k < len(text) and text[k] in ' \t\r\n':
                k += 1
            if k >= len(text) or text[k] != '{':
                done.add(name)
                continue   # unbraced body: leave for a manual fix
            body_open = k
            body_close = _match_brace(text, body_open)
            stmt_end = body_close
        if body_open < 0 or body_close < 0 or stmt_end < 0:
            done.add(name)
            continue
        body = text[body_open:body_close]
        uses_cont = re.search(r'\bcontinue\s+' + name + r'\s*;', body) is not None
        uses_break = re.search(r'\bbreak\s+' + name + r'\s*;', body) is not None
        body = re.sub(r'\bcontinue\s+' + name + r'\s*;', 'goto %s_continue;' % name, body)
        body = re.sub(r'\bbreak\s+' + name + r'\s*;', 'goto %s_break;' % name, body)
        ind = _line_indent(text, body_close)
        if uses_cont and kw is not None and kw.group(1) != 'switch':
            body = body.rstrip(' \t') + '%s    %s_continue: ;\n%s' % (ind, name, ind)
        after = ''
        if uses_break:
            after = '\n%s%s_break: ;' % (_line_indent(text, m.start()), name)
        text = text[:m.start()] + text[st:body_open] + body + text[body_close:stmt_end + 1] + after + text[stmt_end + 1:]

def inner_classes(index):
    """short name -> outer full name for non-static inner classes (None if the name is ambiguous)."""
    cache = index.get('_inner_cache')
    if cache is None:
        cache = {}
        plain = set()
        for full, info in index['types'].items():
            short = full.split('.')[-1]
            if info.get('inner'):
                cache[short] = info['outer'] if short not in cache else None
            else:
                plain.add(short)
        for short in plain:
            if short in cache:
                cache[short] = None
        index['_inner_cache'] = cache
    return cache


def rewrite_inner(text, ctx):
    """'X.this' -> 'outer'; 'new Inner(' -> 'new Inner(this|outer, '."""
    if ctx.inner:
        text = re.sub(r'(?<![\w.$])[A-Z]\w*\s*\.\s*this\b', 'outer', text)
    inner = inner_classes(ctx.index)

    def new_rep(m):
        name = m.group(2)
        outer = inner.get(name)
        if not outer:
            return m.group(0)
        own = outer.split('.')[-1] == ctx.cls_name
        expr = 'outer' if ctx.inner and not own else 'this'
        after = text[m.end():]
        empty = re.match(r'\s*\)', after)
        return m.group(1) + name + '(' + expr + ('' if empty else ', ')
    return re.sub(r'(\bnew\s+)([A-Z]\w*)\s*\((?!\s*\{)', new_rep, text)


def _multi_catch(m):
    """Java 'catch (A | B e)' -> 'catch (Exception e)' or 'catch (Exception e) when (e is A || ...)'."""
    types = [t.strip() for t in re.sub(r'^final\s+', '', m.group(1)).split('|')]
    var = m.group(2)
    if any(t.rpartition('.')[2] in ('Exception', 'RuntimeException', 'Error', 'Throwable') for t in types):
        return 'catch (Exception %s)' % var
    return 'catch (Exception %s) when (%s)' % (var, ' || '.join('%s is %s' % (var, t) for t in types))


def translate_code(code, ctx, setter_param=None):
    text, table = protect(code)
    text = re.sub(r'\bjava\.lang\.(?=[A-Z])', '', text)  # phase5/patch_conv5b.py
    text = re.sub(r'(?<![\w.])(\d+|0[xX][0-9a-fA-F]+)l\b', r'\1L', text)  # phase7/patch_longsuffix.py
    text = re.sub(r'\bcatch\s*\(\s*((?:final\s+)?[\w.]+(?:\s*\|\s*[\w.]+)+)\s+(\w+)\s*\)',
                  _multi_catch, text)  # phase7/patch_multicatch.py
    text = rewrite_inner(text, ctx)
    text = _assert_statements(text)

    # identifiers that are C# keywords (must run before rewrites introduce real C# keywords)
    text = re.sub(r'(?<![\w$@\u0001])(' + '|'.join(sorted(CS_ONLY_KEYWORDS)) + r')\b', r'@\1', text)

    # Java array declarators after the name:  Type name[] ;  -> Type[] name ;
    text = re.sub(r'\b([A-Za-z_][\w.]*(?:<[^<>;]*>)?)\s+(\w+)\s*((?:\[\s*\])+)\s*(?=[;=,)])',
                  lambda m: '%s%s %s' % (m.group(1), m.group(3).replace(' ', ''), m.group(2))
                  if m.group(1) not in ('return', 'new', 'throw', 'else', 'case', 'is', 'as', 'instanceof') else m.group(0), text)

    # annotations
    text = re.sub(r'@(Override|Deprecated|SuppressWarnings|SafeVarargs|FunctionalInterface)(\s*\([^)]*\))?', '', text)

    # new T[a][b] -> JavaArrays.NewArray<T>(a, b) (phase5/patch_rectarray.py)
    text = re.sub(r'\bnew\s+([A-Za-z_][\w.]*)\s*\[([^\[\]]+)\]\s*\[([^\[\]]+)\]((?:\s*\[\s*\])*)',
                  lambda m: 'JavaArrays.NewArray<%s%s>(%s, %s)' % (m.group(1), '[]' * m.group(4).count('['),
                                                                 m.group(2).strip(), m.group(3).strip()), text)

    # foreach
    text = re.sub(r'\bfor\s*\(\s*(?:final\s+)?([\w.<>\[\], ]+?)\s+(\w+)\s*:\s*', r'foreach (\1 \2 in ', text)

    # Java octal integer literals: C# has none, so 077 would be read as decimal 77 (the JavaCC lexer
    # XPath20ParserTokenManager: curChar & 077). Rewritten in decimal only where the value differs
    # (01 stays 01). Not after \u0001 (literal placeholders are \u0001<n>\u0001) or a '.'.
    text = re.sub(r'(?<![\w.\u0001])0([0-7]+)([lL]?)\b(?!\.)',
                  lambda m: m.group(0) if int(m.group(1), 8) == int(m.group(1), 10)
                  else str(int(m.group(1), 8)) + m.group(2), text)

    # statics
    for pat, rep in STATIC_MAP:
        text = re.sub(pat, rep, text)
    # new String("literal") -> "literal" (C# has no string(string) constructor; literals are placeholders here)
    text = re.sub(r'\bnew\s+String\s*\(\s*(\u0001\d+\u0001)\s*\)', r'\1', text)

    # interface constants Foo.BAR -> FooConstants.BAR
    for iface, info in ctx.index.get('mixed_constants', {}).items():
        names = set(info)
        text = re.sub(r'\b' + re.escape(iface) + r'\.([A-Z_][A-Z0-9_]*)\b',
                      lambda m: (iface + 'Constants.' + m.group(1)) if m.group(1) in names else m.group(0), text)

    # instanceof / synchronized / super
    text = re.sub(r'\binstanceof\b', 'is', text)
    text = re.sub(r'\bsynchronized\s*\(', 'lock (', text)
    text = re.sub(r'\bsuper\s*\.', 'base.', text)
    text = re.sub(r'\bbase\.hashCode\s*\(', 'base.GetHashCode(', text)
    text = re.sub(r'(?<![\w.])final\s+(int|long|short|char|byte|boolean|String)(\s+[A-Z_][A-Z0-9_]*\s*=\s*(?:-?\d+|true|false)\s*;)',
                  r'const \1\2', text)
    text = re.sub(r'(?<![\w.])final\s+', '', text)

    # String / collection API
    text = rewrite_calls(text, 'length', lambda r, a: r + '.Length' if not a else None)
    text = rewrite_calls(text, 'size', lambda r, a: r + '.Count' if not a else None)
    text = rewrite_calls(text, 'charAt', lambda r, a: '%s[%s]' % (r, a[0]) if len(a) == 1 else None)
    text = rewrite_calls(text, 'elementAt', lambda r, a: '%s[%s]' % (r, a[0]) if len(a) == 1 else None)

    def substring(r, a):
        if len(a) == 1:
            return '%s.Substring(%s)' % (r, a[0])
        if len(a) == 2:
            b, e = a
            if re.fullmatch(r'0', b):
                return '%s.Substring(0, %s)' % (r, e)
            bb = b if re.fullmatch(r'[\w.]+', b) else '(%s)' % b
            ee = e if re.fullmatch(r'[\w.]+', e) else '(%s)' % e
            return '%s.Substring(%s, %s - %s)' % (r, b, ee, bb)
        return None
    text = rewrite_calls(text, 'substring', substring)
    # fail safe: a call the rewrite could not parse keeps Java (begin, end) semantics
    text = re.sub(r'\.\s*substring\s*\(', '.JavaSubstring(', text)
    text = rewrite_calls(text, 'indexOf', lambda r, a: '%s.JavaIndexOf(%s, %s)' % (r, a[0], a[1]) if len(a) == 2 else None)
    text = rewrite_calls(text, 'lastIndexOf', lambda r, a: '%s.JavaLastIndexOf(%s, %s)' % (r, a[0], a[1]) if len(a) == 2 else None)
    def concat(r, a):
        # String.concat only: a receiver variable or field declared with another type (in this text
        # or anywhere in the Java file) keeps its own concat method (XPath2 ResultSequence.concat;
        # string.Concat(object, object) compiled silently)
        if len(a) != 1:
            return None
        name = re.sub(r'^this\.', '', r.strip())
        if re.fullmatch(r'\w+', name):
            types = set(re.findall(r'\b([A-Za-z_][\w.]*)(?:<[^;(){}]*>)?(?:\[\])*\s+' + name + r'\s*[=;,)]',
                                   text + '\n' + CURRENT_FILE.get('java', '')))
            types -= {'return', 'new', 'else', 'case', 'throw'}
            if types and not types & {'String', 'string'}:
                return None
        return 'string.Concat(%s, %s)' % (r, a[0])
    text = rewrite_calls(text, 'concat', concat)
    text = rewrite_calls(text, 'toLowerCase', lambda r, a: r + '.ToLowerInvariant()' if len(a) == 1 else None)
    text = rewrite_calls(text, 'toUpperCase', lambda r, a: r + '.ToUpperInvariant()' if len(a) == 1 else None)
    text = rewrite_calls(text, 'getMessage', lambda r, a: r + '.Message' if not a else None)
    text = rewrite_calls(text, 'getCause', lambda r, a: r + '.InnerException' if not a else None)
    text = rewrite_calls(text, 'get', lambda r, a: '%s[%s]' % (r, a[0]) if len(a) == 1 and False else None)
    text = rewrite_calls(text, 'iterator', lambda r, a: r + '.ToIterator()' if not a else None)
    text = rewrite_calls(text, 'entrySet', lambda r, a: r if not a else None)

    known = set(k.split('.')[-1] for k in ctx.index['types'])

    def simple_rep(m, cn):
        if m.group(1) and m.group(1) in known:
            return m.group(0)  # static method of a ported class, not the JDK method
        return (m.group(1) or '') + '.' + cn + '('
    for jn, cn in SIMPLE_CALL_MAP.items():
        if cn:
            text = re.sub(r'(\b[A-Za-z_]\w*)?\.\s*' + jn + r'\s*\(', lambda m, c=cn: simple_rep(m, c), text)

    # property getters / setters (name based)
    def getter_rep(r, a, jname):
        if a:
            return None
        if r.split('.')[-1] in known and r.split('.')[-1][:1].isupper():
            return None  # static getter of a ported class: emitted as a method (patch_calls5.py)
        return r + '.' + ctx.props[jname]
    for jname in sorted(ctx.props, key=len, reverse=True):
        if jname not in text:
            continue
        text = rewrite_calls(text, jname, lambda r, a, j=jname: getter_rep(r, a, j))
        if ctx.own_getters is None or jname in ctx.own_getters:
            text = re.sub(r'(?<![\w.$])' + jname + r'\s*\(\s*\)', ctx.props[jname], text)

    def setter_stmt(m_text):
        return m_text
    for jname in sorted(ctx.setters, key=len, reverse=True):
        if jname not in text:
            continue
        pname = ctx.setters[jname]
        # x.setFoo(expr);  -> x.Foo = expr;
        pat = re.compile(r'(?<![\w$])((?:[\w$\u0001]+(?:\([^()]*\))?\s*\.\s*)*)' + jname + r'\s*\(')
        pos = 0
        while True:
            m = pat.search(text, pos)
            if not m:
                break
            args, close = parse_args_at(text, m.end() - 1)
            after = text[close + 1:close + 3] if close >= 0 else ''
            if args is None or len(args) != 1 or not re.match(r'\s*;', text[close + 1:]):
                pos = m.end()
                continue
            if not m.group(1).strip() and ctx.own_setters is not None and jname not in ctx.own_setters:
                pos = m.end()
                continue
            # comments are placeholders here (protect())
            before = re.sub('(?:\u0001\\d+\u0001|\\s)+$', '', text[max(0, m.start() - 2000):m.start()])
            if before and before[-1] not in ';{}):.' and not re.search(r'\b(?:else|do)$', before):
                pos = m.end()  # used as a value, not a statement (phase5/patch_setterstmt.py)
                continue
            rep = '%s%s = %s' % (m.group(1), pname, args[0])
            text = text[:m.start()] + rep + text[close + 1:]
            pos = m.start() + len(rep)

    # method calls -> PascalCase:  .foo(  and  foo(
    def call_rep(m):
        pre, name = m.group(1), m.group(2)
        if name in JAVA_KEYWORDS_CALLLIKE:
            return m.group(0)
        return pre + ctx.index.get('renames', {}).get(name, pascal(name)) + '('
    # (a Java method named like a C# keyword was escaped: 's.@string(' -> 's.String(')
    text = re.sub(r'(\.\s*)@?([a-z]\w*)\s*\(', call_rep, text)
    # an unqualified call of the object's own hashCode() is GetHashCode() (j2cs declares hashCode so)
    text = re.sub(r'(?<![\w.$\u0001@])hashCode\s*\(\s*\)', 'GetHashCode()', text)
    text = re.sub(r'()(?<![\w.$\u0001@])@?(?<!new )(?<!new @)([a-z]\w*)\s*\(', lambda m: call_rep(m) if not re.match(r'(new|return|throw|else|case|is|as|in|out|ref)$', m.group(2)) else m.group(0), text)
    # (not on 'new foo(': a lowercase type name, as java_cup.runtime.virtual_parse_stack)

    # generic collections in bodies: List<String> x = new ArrayList<>(); -> List<string> x = new();
    text = rewrite_generics(text)

    # types
    def type_rep(m):
        name = m.group(1)
        if name in FILE_TYPES:
            return name
        if name == 'BigInteger' and CURRENT_FILE.get('package') in NULLABLE_BIGINTEGER_PACKAGES \
                and re.match(r'\s+[A-Za-z_]\w*\s*[=;,)]', text[m.end():m.end() + 80]) \
                and not re.search(r'\bnew\s+$', text[max(0, m.start() - 8):m.start()]):
            return 'BigInteger?'  # phase5/patch_bigintlocal.py
        # 'Locale = x' assigns the property Locale (from setLocale), it is not the type
        if re.match(r'\s*(?:=(?!=)|[;,]|\)(?!\s*[\w(@\u0001]))', text[m.end():m.end() + 40]) and name in ctx.props.values() \
                and not re.search(r'\b(?:is|as|new)\s+$', text[max(0, m.start() - 8):m.start()]):
            return name
        # a method named like a mapped type ('void Error(SAXParseException e)', from Java error())
        if re.match(r'\s*\(', text[m.end():m.end() + 3]) and not re.search(r'\bnew\s+$', text[max(0, m.start() - 8):m.start()]):
            return name
        # generic collections were already mapped by rewrite_generics (List<T> stays List<T>)
        if name in GENERIC_BASES and re.match(r'\s*<', text[m.end():m.end() + 3]):
            return name
        mapped = TYPE_MAP.get(name, name)
        # static access on a boxed type (Float.isNaN) uses the plain value type
        if mapped.endswith('?') and re.match(r'\s*\.', text[m.end():m.end() + 3]):
            return mapped[:-1]
        return mapped
    type_names = [k for k in TYPE_MAP if k[0].isupper() or k in ('boolean', 'byte')]
    text = re.sub(r'(?<![\w.$])(' + '|'.join(sorted(type_names, key=len, reverse=True)) + r')\b(?!\s*\.\s*class\b)', type_rep, text)

    text = map_qualified(text)
    text = re.sub(r'\b(?:IDictionary|Map)\.Entry\b(?!\s*<)', 'DictionaryEntry', text)
    text = re.sub(r'\b(\w+)\.class\b', lambda mm: 'typeof(%s)' % (mm.group(1) if mm.group(1) in FILE_TYPES else TYPE_MAP.get(mm.group(1), mm.group(1)).rstrip('?')), text)
    text = re.sub(r'\bjavax\.xml\.@namespace\.', map_package('javax.xml.namespace') + '.', text)
    text = re.sub(r'\bis\s+(bool|int|long|short|char|double|float|sbyte)\?', r'is \1', text)
    text = re.sub(r'\.\s*(?:BooleanValue|CharValue)\s*\(\s*\)', '.Value', text)

    if setter_param:
        if setter_param != 'value' and not re.search(r'\b(?!return\b|throw\b|case\b|else\b)[\w.<>\[\]]+\s+value\s*[=;,)]', text):
            # a Java field 'value' (phase5/patch_settervalue.py); skipped when the body declares
            # a local 'value'
            text = re.sub(r'(?<![\w.$@])value(?!\w)', 'this.value', text)
        text = re.sub(r'(?<![\w.$])@?' + re.escape(setter_param) + r'(?!\w)', 'value', text)

    text = rewrite_labels(text)
    return restore(text, table)


# ---------------------------------------------------------------------------
# Structure parsing
# ---------------------------------------------------------------------------

MOD_WORDS = {'public', 'protected', 'private', 'static', 'final', 'abstract', 'synchronized',
             'native', 'strictfp', 'transient', 'volatile', 'default'}


class Member:
    def __init__(self):
        self.kind = None        # field, method, ctor, init, type
        self.mods = set()
        self.javadoc = None
        self.comments = ''      # other comments before member (verbatim)
        self.header = ''
        self.body = None        # text inside braces (methods)
        self.text = ''          # full original text (fields)
        self.name = None
        self.ret = None
        self.params = []        # list of (type, name)
        self.throws = []
        self.type_params = None
        self.nested = None      # TypeDecl for nested types
        self.init = None        # field initializer
        self.ftype = None


class TypeDecl:
    def __init__(self):
        self.kind = None        # class / interface
        self.name = None
        self.mods = set()
        self.extends = []
        self.implements = []
        self.type_params = None
        self.members = []
        self.javadoc = None
        self.comments = ''
        self.is_nested = False


def parse_type_header(header):
    td = TypeDecl()
    h = ' '.join(header.split())
    m = re.match(r'^((?:\w+\s+)*)(class|interface|enum)\s+(\w+)\s*(<.*?>)?\s*(.*)$', h)
    if not m:
        raise ValueError('cannot parse type header: ' + h)
    td.mods = set(m.group(1).split())
    td.kind = m.group(2)
    td.name = m.group(3)
    td.type_params = m.group(4)
    rest = m.group(5)
    em = re.search(r'\bextends\s+(.*?)(?=\bimplements\b|$)', rest)
    im = re.search(r'\bimplements\s+(.*)$', rest)
    if em:
        td.extends = [x.strip() for x in split_top(em.group(1)) if x.strip()]
    if im:
        td.implements = [x.strip() for x in split_top(im.group(1)) if x.strip()]
    return td


def last_javadoc(gap):
    idx = gap.rfind('/**')
    if idx < 0:
        return None, gap
    end = gap.find('*/', idx)
    if end < 0:
        return None, gap
    jd = gap[idx:end + 2]
    others = gap[:idx] + gap[end + 2:]
    return jd, others


def parse_body(src, mask, start, end):
    """Parse members between start and end (exclusive) of a type body."""
    members = []
    i = start
    seg_start = start
    depth_paren = 0
    while i < end:
        c = mask[i]
        if c == '(':
            depth_paren += 1
        elif c == ')':
            depth_paren -= 1
        elif c == ';' and depth_paren == 0:
            members.append(make_member(src, mask, seg_start, i + 1, None))
            seg_start = i + 1
        elif c == '{' and depth_paren == 0:
            head_mask = mask[seg_start:i]
            close = find_matching(mask, i)
            # field with initializer containing braces: '=' at top level before '{'
            if re.search(r'(?<![=!<>])=(?!=)', head_mask):
                j = close + 1
                while j < end and mask[j] != ';':
                    if mask[j] == '{':
                        j = find_matching(mask, j)
                    j += 1
                members.append(make_member(src, mask, seg_start, j + 1, None))
                seg_start = j + 1
                i = j + 1
                continue
            members.append(make_member(src, mask, seg_start, close + 1, (i, close)))
            seg_start = close + 1
            i = close + 1
            continue
        i += 1
    tail = src[seg_start:end]
    if tail.strip():
        m = Member()
        m.kind = 'trailing'
        m.comments = tail
        members.append(m)
    return [m for m in members if m is not None]


def make_member(src, mask, s, e, brace):
    text = src[s:e]
    mtext = mask[s:e]
    # leading gap = everything before first non-space code char in mask
    k = 0
    while k < len(mtext) and mtext[k].isspace():
        k += 1
    gap = text[:k]
    code = text[k:]
    code_mask = mtext[k:]
    m = Member()
    m.javadoc, m.comments = last_javadoc(gap)
    if not code.strip():
        if gap.strip():
            m.kind = 'trailing'
            m.comments = gap
            m.javadoc = None
            return m
        return None
    if code.strip() == ';':
        return None
    if brace:
        bs, be = brace[0] - s - k, brace[1] - s - k
        header = code[:bs]
        header_mask = code_mask[:bs]
        m.body = code[bs + 1:be]
        hm = ' '.join(re.sub(r'@\w+(\([^)]*\))?', '', header_mask).split())
        if re.search(r'\b(class|interface|enum)\s+\w+', hm):
            m.kind = 'type'
            td = parse_type_header(hm)
            td.is_nested = True
            abs_body_start = brace[0] + 1
            td.members = parse_body(src, mask, abs_body_start, brace[1])
            td.javadoc = m.javadoc
            m.nested = td
            return m
        if hm in ('', 'static'):
            m.kind = 'init'
            m.mods = {'static'} if hm == 'static' else set()
            return m
        parse_method_header(m, header, hm)
        return m
    # ';'-terminated: field or abstract method
    hm = ' '.join(re.sub(r'@\w+(\([^)]*\))?', '', code_mask).split())
    eq = re.search(r'(?<![=!<>])=(?!=)', hm)
    paren = hm.find('(')
    if paren >= 0 and (not eq or paren < eq.start()):
        parse_method_header(m, code.rstrip().rstrip(';'), hm.rstrip(';').strip())
        return m
    m.kind = 'field'
    parse_field(m, code, code_mask)
    return m


def parse_method_header(m, header, hm):
    # hm is the masked, normalized header. Use original header for nothing but throws types (no literals)
    mm = re.match(r'^((?:(?:' + '|'.join(MOD_WORDS) + r')\s+)*)(?:<(.+?)>\s+)?(?:([\w.<>\[\], ?]+?)\s+)?(\w+)\s*\((.*)\)\s*((?:\[\])*)\s*(?:throws\s+(.+))?$', hm)
    if not mm:
        raise ValueError('cannot parse method header: ' + hm)
    m.mods = set(mm.group(1).split())
    m.type_params = mm.group(2)
    m.ret = mm.group(3)
    m.name = mm.group(4)
    if mm.group(6):
        m.ret = (m.ret or '') + mm.group(6)
    m.kind = 'method' if m.ret else 'ctor'
    params = mm.group(5).strip()
    m.params = []
    if params:
        # take params from original header to keep names; header has no literals typically
        for p in split_top(params):
            p = ' '.join(re.sub(r'@\w+', '', p).split())
            p = re.sub(r'\bfinal\s+', '', p)
            pm = re.match(r'^(.*?)\s*(\.\.\.)?\s+(\w+)\s*((?:\[\])*)$', p)
            if not pm:
                pm2 = re.match(r'^(.*\.\.\.)\s*(\w+)$', p)
                if pm2:
                    m.params.append((pm2.group(1), pm2.group(2)))
                    continue
                raise ValueError('cannot parse param: ' + p)
            ptype = pm.group(1) + (pm.group(4) or '') + ('...' if pm.group(2) else '')
            m.params.append((ptype, pm.group(3)))
    m.throws = [t.strip() for t in (mm.group(7) or '').split(',') if t.strip()]


def parse_field(m, code, code_mask):
    hm = ' '.join(re.sub(r'@\w+(\([^)]*\))?', '', code_mask).split()).rstrip(';').strip()
    eqm = re.search(r'(?<![=!<>])=(?!=)', hm)
    decl = hm[:eqm.start()] if eqm else hm
    fm = re.match(r'^((?:(?:' + '|'.join(MOD_WORDS) + r')\s+)*)(.+?)\s+(\w+)\s*((?:\[\])*)\s*$', decl.strip())
    if not fm:
        # multiple declarators: int a, b;
        fm2 = re.match(r'^((?:(?:' + '|'.join(MOD_WORDS) + r')\s+)*)([\w.<>\[\]]+)\s+(.+)$', decl.strip())
        if not fm2:
            raise ValueError('cannot parse field: ' + hm)
        m.mods = set(fm2.group(1).split())
        m.ftype = fm2.group(2)
        m.name = fm2.group(3)
        m.init = None
        m.text = code
        return
    m.mods = set(fm.group(1).split())
    m.ftype = fm.group(2) + (fm.group(4) or '')
    m.name = fm.group(3)
    # initializer from original code (keeps literals)
    if eqm:
        orig = code.rstrip()
        orig = orig[:-1] if orig.endswith(';') else orig
        # find '=' position in original corresponding to masked position
        cm = re.sub(r'\s+', ' ', code_mask)
        idx = find_assign(code_mask)
        m.init = orig[idx + 1:].strip() if idx >= 0 else None
    m.text = code


def find_assign(mask):
    for i, c in enumerate(mask):
        if c == '=' and (i + 1 >= len(mask) or mask[i + 1] != '=') and (i == 0 or mask[i - 1] not in '=!<>'):
            return i
    return -1


_RAW_HINTS = None


def raw_hints():
    """raw-generics.txt files (portenv.RAW_HINTS): per-file Java source replacements."""
    global _RAW_HINTS
    if _RAW_HINTS is None:
        _RAW_HINTS = {}
        for hp in portenv.RAW_HINTS:
            if not os.path.exists(hp):
                continue
            for line in open(hp, encoding='utf-8'):
                line = line.rstrip('\r\n')
                if not line.strip() or line.lstrip().startswith('#'):
                    continue
                parts = [p.strip() for p in line.split('|||')]
                if len(parts) == 3:
                    _RAW_HINTS.setdefault(parts[0].replace('\\', '/'), []).append((parts[1], parts[2]))
    return _RAW_HINTS


def apply_raw_hints(path, src):
    p = path.replace('\\', '/')
    for key, reps in raw_hints().items():
        if not p.endswith('/' + key) and p != key:
            continue
        for old, new in reps:
            n = src.count(old)
            if n == 0:
                sys.stderr.write('raw-generics.txt: no match in %s: %s\n' % (key, old))
            src = src.replace(old, new)
    return src


def read_java(path):
    """Java source text: UTF-8, or Windows-1252 for a file that is not valid UTF-8 (xpath20's FsEq,
    LiteralUtils and TestBugs; Eclipse on Windows compiled them as Cp1252)."""
    raw = open(path, 'rb').read()
    try:
        return raw.decode('utf-8')
    except UnicodeDecodeError:
        return raw.decode('cp1252', errors='replace')


def replace_dollar_identifiers(src):
    """C# identifiers cannot contain '$'. Generated Java (the CUP parser: CUP$XPathCup$actions,
    CUP$XPathCup$result, ...) uses it, so every '$' in code (not in comments or literals) becomes
    '_'. No Xerces source has one, so their output is unchanged."""
    if '$' not in src:
        return src
    masked = mask_source(src)
    if '$' not in masked:
        return src
    return ''.join('_' if c == '$' and masked[i] == '$' else c for i, c in enumerate(src))


def parse_file(path):
    src = read_java(path).replace('\r\n', '\n')
    src = replace_dollar_identifiers(src)
    src = apply_raw_hints(path, src)
    mask = mask_source(src)
    pm = re.search(r'^\s*package\s+([\w.]+)\s*;', mask, re.M)
    pkg = pm.group(1) if pm else ''
    header_comment = ''
    pkg_pos = mask.find('package') if pm else -1
    if pkg_pos > 0:
        pre = src[:pkg_pos]
        # a Javadoc before the package statement is dropped; a "/*****" banner (the EPL headers of
        # xpath20) is the licence header, not a Javadoc
        jd = re.search(r'/\*\*(?!\*)', pre)
        if jd:
            pre = pre[:jd.start()]
        header_comment = pre.strip()
    imports = re.findall(r'^\s*import\s+(static\s+)?([\w.]+(?:\.\*)?)\s*;', mask, re.M)
    types = []
    i = pm.end() if pm else 0
    for im in re.finditer(r'^\s*import\s+[^;]+;', mask, re.M):
        i = max(i, im.end())
    n = len(mask)
    while True:
        tm = re.compile(r'((?:(?:public|abstract|final|static|strictfp)\s+)*)(class|interface|enum)\s+(\w+)[^{]*\{').search(mask, i)
        if not tm:
            break
        gap = src[i:tm.start()]
        jd, others = last_javadoc(gap)
        close = find_matching(mask, tm.end() - 1)
        hm = ' '.join(re.sub(r'@\w+(\([^)]*\))?', '', mask[tm.start():tm.end() - 1]).split())
        td = parse_type_header(hm)
        td.javadoc = jd
        td.comments = others if types else ''
        td.members = parse_body(src, mask, tm.end(), close)
        types.append(td)
        i = close + 1
    return {'path': path, 'package': pkg, 'header': header_comment,
            'imports': [(bool(s), x) for s, x in imports], 'types': types, 'mask': mask}


# ---------------------------------------------------------------------------
# Index
# ---------------------------------------------------------------------------

def is_getter(m):
    return (m.kind == 'method' and not m.params and m.ret and m.ret != 'void'
            and re.match(r'^(get|is)[A-Z]', m.name) and 'static' not in m.mods
            and 'private' not in m.mods and m.name not in KEEP_METHOD_GETTERS)


def prop_name(getter):
    if getter.startswith('get'):
        return getter[3:]
    return 'Is' + getter[2:]


def is_const_field(m, iface):
    return m.kind == 'field' and (iface or ('static' in m.mods and 'final' in m.mods))


def setter_getter_names(name):
    """Getter names whose property a 'void name(T)' method can be the setter of: setX -> getX/isX;
    a Java flag setter isX(boolean) -> isX."""
    if re.match(r'^set[A-Z]', name):
        return ('get' + name[3:], 'is' + name[3:])
    if re.match(r'^is[A-Z]', name):
        return (name,)
    return ()


def build_index(files):
    idx = {'types': {}, 'props': {}, 'setters': {}, 'mixed_constants': {}, 'const_only': {}}
    for root, path in files:
        try:
            pf = parse_file(path)
        except Exception as ex:
            print('INDEX FAIL %s: %s' % (path, ex), file=sys.stderr)
            continue
        before = set(idx.get('qualified', {}))
        for td in pf['types']:
            index_type(idx, pf['package'], td, None)
        for k in set(idx.get('qualified', {})) - before:
            idx['qualified'][k]['imports'] = pf['imports']
    return idx


def set_current_file(info):
    """CURRENT_FILE for lookups made on behalf of index entry info (see patch_dups2.py)."""
    CURRENT_FILE.clear()
    CURRENT_FILE.update(package=info['package'], imports=info.get('imports', []))


def index_type(idx, pkg, td, outer, outer_kind=None):
    full = td.name if not outer else outer + '.' + td.name
    methods = {}
    sigs = {}
    consts = []
    others = 0
    getters = {}
    for m in td.members:
        if m.kind == 'method':
            methods.setdefault(m.name, []).append(len(m.params))
            acc = next((a for a in ('public', 'protected', 'private') if a in m.mods), 'package')
            if td.kind == 'interface':
                acc = 'public'
            sigs.setdefault(m.name, []).append({'p': [simple_type(t) for t, _ in m.params], 'a': acc,
                                                'r': m.ret, 'pt': [t for t, _ in m.params],
                                                'pn': [n for _, n in m.params]})
            if is_getter(m):
                getters[m.name] = m.ret
            if td.kind == 'interface':
                others += 1
        elif m.kind == 'field' and td.kind == 'interface':
            consts.append(m.name)
        elif m.kind == 'type':
            index_type(idx, pkg, m.nested, full, td.kind)
            if td.kind == 'interface':
                others += 1
    setters = {}
    for m in td.members:
        if (m.kind == 'method' and len(m.params) == 1 and (m.ret or '') == 'void'
                and setter_getter_names(m.name) and 'static' not in m.mods):
            for g in setter_getter_names(m.name):
                if g in getters and strip_generics_raw(getters[g]).replace(' ', '') == strip_generics_raw(m.params[0][0]).replace(' ', ''):
                    setters[m.name] = prop_name(g)
    for g in getters:
        pn = prop_name(g)
        if pn == td.name:
            continue
        idx['props'][g] = pn
    for s, pn in setters.items():
        idx['setters'][s] = pn
    if td.kind == 'interface' and consts:
        if others == 0:
            idx['const_only'][td.name] = consts
        else:
            idx['mixed_constants'][td.name] = consts
    info = {
        'package': pkg, 'kind': td.kind, 'extends': td.extends, 'implements': td.implements,
        'methods': methods, 'sigs': sigs, 'abstract': 'abstract' in td.mods, 'final': 'final' in td.mods,
        'inner': bool(outer) and outer_kind == 'class' and td.kind == 'class' and 'static' not in td.mods,
        'outer': outer,
        'getters': sorted(getters),
        'nested': sorted(m.nested.name for m in td.members if m.kind == 'type'),
    }
    idx.setdefault('qualified', {})[pkg + '.' + full] = info
    prev = idx['types'].get(full)
    if prev is not None and prev['package'] != pkg:
        d = idx.setdefault('dups', {}).setdefault(full, [prev['package']])
        if pkg not in d:
            d.append(pkg)
    idx['types'][full] = info


def compute_collisions(idx):
    """idx['dropped_props'] and idx['renames']: see phase5/patch_collide.py."""
    # every indexed type: idx['types'] keeps only the last of two types with the same short name
    # (the engine's ast.XPath would hide Xerces' impl.xpath.XPath)
    all_types = [(q[len(i['package']) + 1:] if i['package'] else q, i) for q, i in idx.get('qualified', {}).items()]
    drop = set()
    for full, info in all_types:
        nested = set(info.get('nested', ()))
        if not nested:
            continue
        set_current_file(info)
        # the type's own getters and those of its base classes (phase5/patch_collide2.py)
        t, seen = info, set()
        while t:
            for g in t.get('getters', ()):
                if idx['props'].get(g) in nested:
                    drop.add(g)
            b = t['extends'][0] if t['extends'] and t['kind'] == 'class' else None
            if not b:
                break
            b = base_key(idx, strip_generics_raw(b))
            if b in seen:
                break
            seen.add(b)
            t = lookup_type(idx, b, full)
    renames = {}
    for full, info in all_types:
        set_current_file(info)
        props = set()
        t, seen = info, set()
        while t:
            props.update(idx['props'][g] for g in t.get('getters', ()) if g in idx['props'] and g not in drop)
            b = t['extends'][0] if t['extends'] and t['kind'] == 'class' else None
            if not b:
                break
            b = base_key(idx, strip_generics_raw(b))
            if b in seen:
                break
            seen.add(b)
            t = lookup_type(idx, b, full)
        for name in info['methods']:
            if name in idx['props'] or name in idx['setters'] or name in drop:
                continue
            if pascal(name) in props:
                renames[name] = pascal(name) + 'Impl'
    for g in drop:
        idx['props'].pop(g, None)
    idx['dropped_props'] = sorted(drop)
    idx['renames'] = renames
    # setters of a get-only base property stay methods (phase5/patch_getonly.py)
    getonly = set()
    for full, info in all_types:
        if info['kind'] != 'class' or not info['extends']:
            continue
        set_current_file(info)
        sigs = info.get('sigs', {})
        for s, sl in sigs.items():
            if s not in idx['setters']:
                continue
            ptypes = [sg['p'] for sg in sl if len(sg['p']) == 1]
            for g in setter_getter_names(s) or ():
                if g not in sigs:
                    continue
                base_get = base_set = False
                b, seen = info['extends'][0], set()
                while b:
                    b = base_key(idx, strip_generics_raw(b))
                    if b in seen:
                        break
                    seen.add(b)
                    t = lookup_type(idx, b, full)
                    if not t:
                        break
                    tsigs = t.get('sigs', {})
                    base_get = base_get or any(not sg['p'] for sg in tsigs.get(g, []))
                    base_set = base_set or any(sg['p'] in ptypes for sg in tsigs.get(s, []))
                    b = t['extends'][0] if t['extends'] and t['kind'] == 'class' else None
                if base_get and not base_set:
                    getonly.add(s)
    for s in getonly:
        idx['setters'].pop(s, None)
    idx['getonly_base_setters'] = sorted(getonly)
    CURRENT_FILE.clear()


# ---------------------------------------------------------------------------
# Emission
# ---------------------------------------------------------------------------

ACCESS_RANK = {'private': 0, 'internal': 1, 'protected internal': 2, 'public': 3}


# Java type names that clash with a type in the always-imported System namespace
# (phase7/patch_pubbase.py): imported under an alias. System.Range exists from .NET Core 3.0, so
# org.w3c.dom.ranges.Range clashes on the net8.0 and later targets only.
SYSTEM_CLASHES = {'Attribute', 'Range'}


def access(mods, in_interface):
    if in_interface:
        return ''
    if 'public' in mods:
        return 'public'
    if 'protected' in mods:
        return 'protected internal'
    if 'private' in mods:
        return 'private'
    return 'internal'


def simple_type(t):
    """Java parameter type reduced for signature comparison: no generics, no package, no 'final'."""
    t = strip_generics_raw(t or '').replace('final ', '').strip()
    t = re.sub(r'\s+', '', t).replace('...', '[]')
    return t.split('.')[-1]


# The file being converted (package, imports): resolves type names that exist in more than one
# package (see phase5/patch_dups.py).
CURRENT_FILE = {}


def resolve_dup(idx, key):
    """Index entry of the duplicated type name 'key' as seen from CURRENT_FILE, or None."""
    pkgs = idx.get('dups', {}).get(key)
    if not pkgs or not CURRENT_FILE:
        return None
    top = key.split('.')[0]
    imports = [imp for is_static, imp in CURRENT_FILE.get('imports', ()) if not is_static]
    order = [imp[:-len(top) - 1] for imp in imports if imp.endswith('.' + top)]
    order.append(CURRENT_FILE.get('package'))
    order.extend(imp[:-2] for imp in imports if imp.endswith('.*'))
    for p in order:
        if p in pkgs:
            return idx['qualified'].get(p + '.' + key)
    return None


def index_get(idx, key):
    """idx['types'][key], resolving duplicated simple names from CURRENT_FILE."""
    return resolve_dup(idx, key) or idx['types'].get(key)


def base_key(idx, name):
    """A base type's lookup key: the package-qualified name when the Java source wrote one that
    the index knows (javax.xml.parsers.SAXParser), else the short name (phase7/patch_qualbase.py)."""
    name = name.strip()
    if name[:1].islower() and name in idx.get('qualified', {}):
        return name
    return name.split('.')[-1]


def lookup_type(idx, name, scope=None):
    """Index entry by simple or qualified name; nested types are indexed as 'Outer.Inner'.
    'scope' is the full name of the type making the reference: its enclosing types are searched
    first, as in Java."""
    if name[:1].islower() and name in idx.get('qualified', {}):
        return idx['qualified'][name]
    if scope:
        parts = scope.split('.')
        for i in range(len(parts), 0, -1):
            info = index_get(idx, '.'.join(parts[:i]) + '.' + name)
            if info:
                return info
    info = index_get(idx, name)
    if info:
        return info
    hits = [v for k, v in idx['types'].items() if k.endswith('.' + name)]
    return hits[0] if len(hits) == 1 else None


def abstract_iface_sig(idx, info, name, want, scope):
    """Does the abstract class 'info' get an abstract declaration of interface method name(want)?"""
    if not info.get('abstract') or info['kind'] != 'class':
        return False
    todo, seen = list(info['implements']), set()
    while todo:
        n = strip_generics_raw(todo.pop()).strip().split('.')[-1]
        if n in seen:
            continue
        seen.add(n)
        ii = lookup_type(idx, n, scope)
        if not ii or ii['kind'] != 'interface':
            continue
        if any(sg['p'] == want for sg in ii.get('sigs', {}).get(name, [])):
            return True
        todo.extend(ii['extends'])
    return False


def override_access(idx, td, m):
    """Java access ('public'/'protected'/'package'/'private') of the base-class method m overrides,
    or None when it overrides nothing known."""
    seen = set()
    base = td.extends[0] if td.extends and td.kind == 'class' else None
    want = [simple_type(t) for t, _ in m.params]
    scope = getattr(td, 'cs_full_name', None)
    found = None
    while base:
        b = base_key(idx, strip_generics_raw(base))
        if b in seen:
            break
        seen.add(b)
        info = lookup_type(idx, b, scope)
        if not info:
            return found
        for sg in info.get('sigs', {}).get(m.name, []):
            if sg['p'] == want:
                found = sg['a']  # keep walking: the topmost declaration decides (patch_overacc.py)
                break
        else:
            if abstract_iface_sig(idx, info, m.name, want, scope):
                return 'public'
        base = info['extends'][0] if info['extends'] and info['kind'] == 'class' else None
    return found


# Overridable methods (name -> arities) of the Java collection bases implemented in Compat
# (JavaAbstractCollections.cs); the index does not know them.
COMPAT_BASE_METHODS = {
    'AbstractList': {'get': (1,), 'size': (0,), 'contains': (1,), 'indexOf': (1,), 'lastIndexOf': (1,),
                     'toArray': (0, 1), 'iterator': (0,), 'listIterator': (0, 1), 'set': (2,),
                     'add': (1, 2), 'clear': (0,)},
    'AbstractSet': {'iterator': (0,), 'size': (0,), 'contains': (1,), 'toArray': (0,)},
    'AbstractMap': {'entrySet': (0,), 'size': (0,), 'get': (1,), 'containsKey': (1,),
                    'containsValue': (1,), 'put': (2,), 'clear': (0,), 'keySet': (0,), 'values': (0,)},
    'FilterOutputStream': {'write': (1, 3), 'flush': (0,), 'close': (0,)},  # phase9/patch_socketio.py
}


def overrides(idx, td, m):
    """Does method m of type td override a method in a known base class (not interface)?"""
    if m.name in ('equals', 'hashCode', 'toString', 'finalize') and not td.kind == 'interface':
        want = [simple_type(t) for t, _ in m.params]
        if want == (['Object'] if m.name == 'equals' else []):
            return True
    seen = set()
    base = td.extends[0] if td.extends and td.kind == 'class' else None
    while base:
        b = base_key(idx, strip_generics_raw(base))
        if b in seen:
            break
        seen.add(b)
        info = lookup_type(idx, b, getattr(td, 'cs_full_name', None))
        if not info and b in COMPAT_BASE_METHODS:
            if m.name in ('contains', 'indexOf', 'lastIndexOf', 'containsKey', 'containsValue') \
                    and [simple_type(t) for t, _ in m.params] != ['Object']:
                return False
            return len(m.params) in COMPAT_BASE_METHODS[b].get(m.name, ())
        if not info:
            # unknown base (e.g. Exception) - only known overridables
            if m.name in ('getMessage', 'getLocalizedMessage', 'printStackTrace', 'getCause',
                          'fillInStackTrace', 'initCause'):
                return m.name in ('getMessage', 'getCause')
            return False
        if 'sigs' in info:
            want = [simple_type(t) for t, _ in m.params]
            if any(sg['p'] == want for sg in info['sigs'].get(m.name, [])):
                return True
            if abstract_iface_sig(idx, info, m.name, want, getattr(td, 'cs_full_name', None)):
                return True
        elif m.name in info['methods'] and len(m.params) in info['methods'][m.name]:
            return True
        base = info['extends'][0] if info['extends'] and info['kind'] == 'class' else None
    return False


class Emitter:
    def __init__(self, idx, tests=False):
        self.idx = idx
        self.tests = tests
        self.out = []
        self.used_static = set()

    def emit_file(self, pf, java_rel):
        CURRENT_FILE.clear()
        CURRENT_FILE.update(package=pf['package'], imports=pf['imports'], java=pf.get('mask', ''))
        # types mapped only where the file imports them (URI is Xerces' own util.URI elsewhere)
        for imp, (name, mapped) in IMPORT_TYPE_MAP.items():
            if (False, imp) in pf['imports']:
                TYPE_MAP[name] = mapped
            else:
                TYPE_MAP.pop(name, None)
        ns = map_package(pf['package'], self.tests)
        lines = []
        if pf['header']:
            lines.append(pf['header'])
        origin, version = source_origin(pf['package'])
        lines.append('// Ported to C# by Liquid Technologies from ' + origin)
        lines.append('// (%s, %s).' % (java_rel.replace('\\', '/'), version))
        lines.append('')
        usings_pos = len(lines)
        lines.append('namespace %s' % ns)
        lines.append('{')
        body = []
        for td in pf['types']:
            body.extend(self.emit_type(td, '    ', pf))
            body.append('')
        while body and not body[-1].strip():
            body.pop()
        lines.extend(body)
        lines.append('}')
        text = '\n'.join(lines) + '\n'
        self.qualify = {}
        usings = self.compute_usings(pf, ns, text)
        for simple, full in self.qualify.items():
            pat = re.compile(r'(?<![\w.@:])%s\b' % re.escape(simple))
            lines = lines[:usings_pos] + [l if l.lstrip().startswith('//') else pat.sub(full, l) for l in lines[usings_pos:]]
        text = '\n'.join(lines[:usings_pos] + usings + ([''] if usings else []) + lines[usings_pos:]) + '\n'
        return text

    def compute_usings(self, pf, ns, text):
        u = set(['System'])
        code = re.sub(r'//.*', '', text)
        checks = [
            (r'\b(ArrayList|Hashtable|IList|IDictionary|IEnumerator|ICollection|Stack|DictionaryEntry|IEnumerable)\b(?!<)', 'System.Collections'),
            (r'\b(List|Dictionary|SortedDictionary|HashSet|IEnumerable|KeyValuePair)<', 'System.Collections.Generic'),
            (r'\b(Stream|SeekOrigin|TextReader|TextWriter|IOException|EndOfStreamException|FileInfo|FileNotFoundException|StringReader|StringWriter)\b', 'System.IO'),
            (r'\b(StringBuilder|Encoding)\b', 'System.Text'),
            (r'\bCultureInfo\b', 'System.Globalization'),
            (r'\bBigInteger\b', 'System.Numerics'),
            (r'\b(Java\w+|CharConversionException|StringTokenizer|URLConnection|HttpURLConnection|BigDecimal|Iterator|ListIterator|Comparator|MapEntry|AbstractList|AbstractSet|AbstractMap|Enumeration|ResourceBundle|PropertyResourceBundle|MissingResourceException|MessageFormat|SoftReference|ReferenceQueue|Reference|CharacterIterator|StringCharacterIterator|Collator|MalformedURLException)\b|\.(SetCharAt|DeleteCharAt|SubList|GetBytes|CodePoints|CompareToOrdinal|CodePointAt|Clone|Signum|IntValue|LongValue|Negate|Mod|Remainder|JavaTrim|Intern|EqualsIgnoreCase|PrintStackTrace|GetChars|ToEnumeration|ToIterator|OpenConnection|GetProtocol|GetPath|JavaHashCode|JavaIndexOf|JavaLastIndexOf|JavaSubstring|Skip|Available|Mark|Reset|MarkSupported|Ready|ReplaceAll|ReplaceFirst|IsInstance|OpenStream)\(', 'LiquidTechnologies.Xerces.Compat'),
            (r'\[MethodImpl', 'System.Runtime.CompilerServices'),
            (r'\bDebug\.Assert\(', 'System.Diagnostics'),
        ]
        for pat, nsname in checks:
            if re.search(pat, code):
                u.add(nsname)
        u.update(x for x in getattr(self, 'extra_ns', ()) if x != ns)  # phase7/patch_absusing.py
        self.extra_ns = set()
        for is_static, imp in pf['imports']:
            if is_static:
                continue
            if imp.startswith('java.') or (imp.startswith('javax.') and not imp.startswith('javax.xml')):
                continue
            if imp.startswith('com.ibm.icu.'):
                # ICU4J (the engine's UCharacter, UTF16, Normalizer): Compat shims
                u.add('LiquidTechnologies.Xerces.Compat')
                continue
            pkg = imp[:-2] if imp.endswith('.*') else imp.rsplit('.', 1)[0]
            # nested type import a.b.Outer.Inner -> package is up to first capital
            parts = pkg.split('.')
            for i, p in enumerate(parts):
                if p[:1].isupper():
                    pkg = '.'.join(parts[:i])
                    break
            mapped = map_package(pkg)
            if mapped != ns:
                u.add(mapped)
        aliases = self.import_aliases(pf, ns, code)
        res = ['using %s;' % x for x in sorted(u, key=lambda s: (not s.startswith('System'), s))]
        res.extend('using %s = %s;' % (a, t) for a, t in sorted(aliases.items()))
        for st in sorted(self.used_static):
            res.append('using static %s;' % st)
        self.used_static = set()
        return res

    def import_aliases(self, pf, ns, code):
        """Alias usings for nested-type imports and for single-type imports that hide a type of
        the same name in another imported package (see phase5/patch_alias.py)."""
        if not hasattr(self, '_pkg_types'):
            self._pkg_types = {}
            for qual, info in self.idx.get('qualified', {}).items():
                full = qual[len(info['package']) + 1:]
                if '.' not in full:
                    self._pkg_types.setdefault(info['package'], set()).add(full)
        imported_pkgs = set([pf['package']])
        for is_static, imp in pf['imports']:
            if not is_static and imp.endswith('.*'):
                imported_pkgs.add(imp[:-2])
        single = [imp for is_static, imp in pf['imports'] if not is_static and not imp.endswith('.*')]
        for imp in single:
            imported_pkgs.add(imp.rsplit('.', 1)[0])
        aliases = {}
        # C# looks in the file's namespace and its parents before any using directive
        own_chain = []
        p = pf['package']
        while p:
            own_chain.append(p)
            p = p.rpartition('.')[0]

        def hidden(simple, pkg):
            return any(simple in self._pkg_types.get(q, ()) for q in own_chain if q != pkg)
        for imp in single:
            if imp.startswith('com.ibm.icu.'):
                # ICU4J shims live in Compat (compute_usings)
                simple = imp.rsplit('.', 1)[1]
                if hidden(simple, None) and re.search(r'(?<![\w.])%s\b' % re.escape(simple), code):
                    self.qualify[simple] = 'global::LiquidTechnologies.Xerces.Compat.' + simple
                continue
            if imp.startswith('java.') or (imp.startswith('javax.') and not imp.startswith('javax.xml')):
                continue
            parts = imp.split('.')
            first_cap = next((i for i, p in enumerate(parts) if p[:1].isupper()), None)
            if first_cap is None:
                continue
            simple = parts[-1]
            if simple in FILE_TYPES or not re.search(r'(?<![\w.])%s\b' % re.escape(simple), code):
                continue
            pkg = '.'.join(parts[:first_cap])
            target = map_package(pkg) + '.' + '.'.join(parts[first_cap:])
            if first_cap < len(parts) - 1:
                aliases[simple] = target  # nested type
                continue
            others = [p for p in imported_pkgs if p != pkg and simple in self._pkg_types.get(p, ())]
            if hidden(simple, pkg):
                # the file's own package (or a parent) has a type of that name: C# finds it before
                # any alias, so write the imported type's full name (Java: a single-type import shadows it)
                self.qualify[simple] = 'global::' + target
            elif others or simple in SYSTEM_CLASHES:
                aliases[simple] = target
        return aliases

    def type_ns(self, name):
        info = index_get(self.idx, name)
        if info:
            return map_package(info['package'])
        return None

    def const_ns(self, name):
        """Namespace of the constant-bearing interface 'name' as this file sees it, or None when
        the type it imports under that short name declares no constants (phase7/patch_dupconsts.py)."""
        pkgs = self.idx.get('dups', {}).get(name)
        if not pkgs:
            return self.type_ns(name)
        pkg = None
        for is_static, imp in CURRENT_FILE.get('imports', []):
            if not is_static and imp.endswith('.' + name):
                pkg = imp[:-len(name) - 1]
        if pkg is None:
            for is_static, imp in CURRENT_FILE.get('imports', []):
                if not is_static and imp.endswith('.*') and imp[:-2] in pkgs:
                    pkg = imp[:-2]
        if pkg is None:
            pkg = CURRENT_FILE.get('package')
        if pkg not in pkgs:
            return self.type_ns(name)
        import os
        rel = pkg.replace('.', os.sep) + os.sep + name + '.java'
        for root in portenv.JAVA_ROOTS:
            p = os.path.join(root, rel)
            if os.path.exists(p):
                src = re.sub(r'/\*.*?\*/|//[^\n]*', ' ', open(p, encoding='utf-8', errors='replace').read(), flags=re.S)
                if re.search(r'\b[A-Z][A-Z0-9_]*\s*=', src):
                    return map_package(pkg)
                return None
        return self.type_ns(name)

    def own_accessors(self, td):
        """Java getter / property-setter names available without a receiver in td: its own and
        inherited members and those of enclosing classes. None when a base class is unknown."""
        getters, setters = set(), set()
        t = td
        while t is not None:
            names = set(m.name for m in t.members if m.kind == 'method')
            base = t.extends[0] if t.extends and t.kind == 'class' else None
            seen = set()
            while base:
                b = base_key(self.idx, strip_generics_raw(base))
                if b in seen:
                    break
                seen.add(b)
                info = lookup_type(self.idx, b, getattr(t, 'cs_full_name', None))
                if not info:
                    return None, None
                names.update(info.get('methods', {}).keys())
                base = info['extends'][0] if info['extends'] and info['kind'] == 'class' else None
            getters.update(n for n in names if n in self.idx['props'])
            setters.update(n for n in names if n in self.idx['setters']
                           and any(g in names for g in setter_getter_names(n)))
            t = getattr(t, 'cs_outer_td', None)
        return getters, setters

    def interface_closure(self, names, scope):
        """Index entries of the given interfaces and their super-interfaces."""
        res, todo, seen = [], list(names), set()
        while todo:
            n = strip_generics_raw(todo.pop()).strip().split('.')[-1]
            if n in seen:
                continue
            seen.add(n)
            info = lookup_type(self.idx, n, scope)
            if info and info['kind'] == 'interface':
                res.append((n, info))
                todo.extend(info['extends'])
        return res

    def class_methods(self, td, typed=None):
        """name -> set of arities for td's own methods and its known base classes'.
        typed (optional set) collects (name, parameter simple types) where they are known; a base
        class without signatures in the index adds (name, arity) instead."""
        have = {}
        for m in td.members:
            if m.kind == 'method':
                have.setdefault(m.name, set()).add(len(m.params))
                if typed is not None:
                    typed.add((m.name, tuple(simple_type(t) for t, _ in m.params)))
        base = td.extends[0] if td.extends else None
        seen = set()
        ifaces = list(td.implements)
        while base:
            b = base_key(self.idx, strip_generics_raw(base))
            if b in seen:
                break
            seen.add(b)
            info = lookup_type(self.idx, b, getattr(td, 'cs_full_name', None))
            if not info and b in COMPAT_BASE_METHODS:
                for n, ar in COMPAT_BASE_METHODS[b].items():
                    have.setdefault(n, set()).update(ar)
                    if typed is not None:
                        typed.update((n, a) for a in ar)
                break
            if not info:
                return None  # unknown base: cannot tell what is implemented
            for n, ar in info['methods'].items():
                have.setdefault(n, set()).update(ar)
                if typed is not None:
                    if 'sigs' in info and n in info['sigs']:
                        typed.update((n, tuple(sg['p'])) for sg in info['sigs'][n])
                    else:
                        typed.update((n, a) for a in ar)
            ifaces.extend(info['implements'])
            base = info['extends'][0] if info['extends'] and info['kind'] == 'class' else None
        return have

    def abstract_interface_members(self, td, ind):
        """Java abstract classes need not declare interface methods they leave to subclasses;
        C# does (CS0535). Declare each missing one 'public abstract'."""
        if not hasattr(self, 'extra_ns'):
            self.extra_ns = set()
        typed = set()
        have = self.class_methods(td, typed)
        if have is None:
            return []
        out = []
        done = set()
        for iname, info in self.interface_closure(td.implements, getattr(td, 'cs_full_name', None)):
            for name, sgs in sorted(info.get('sigs', {}).items()):
                for sg in sgs:
                    key = (name, tuple(sg['p']))
                    if key in done or key in typed or (name, len(sg['p'])) in typed:
                        continue
                    if 'r' not in sg:
                        continue
                    done.add(key)
                    ret = map_type(sg['r'])
                    for tn in [sg['r']] + list(sg['pt']):  # phase7/patch_absusing.py
                        for word in re.findall(r'[A-Z]\w*', tn):
                            ti = index_get(self.idx, word)
                            if ti:
                                self.extra_ns.add(map_package(ti['package']))
                    if not sg['p'] and name in self.idx['props'] and re.match(r'^(get|is)[A-Z_]', name):
                        pname = self.idx['props'][name]
                        setter = 'set' + name[3:] if name.startswith('get') else 'set' + name[2:]
                        has_set = any(setter in i2.get('sigs', {}) for _, i2 in self.interface_closure(td.implements, None))
                        out.append(['%s// PORT: %s member implemented by subclasses (Java leaves it undeclared).' % (ind, iname),
                                    '%spublic abstract %s %s { get;%s }' % (ind, ret, pname, ' set;' if has_set else '')])
                        if has_set:
                            done.add((setter, 1))
                        continue
                    if re.match(r'^set[A-Z_]', name) and len(sg['p']) == 1 and name in self.idx['setters']:
                        continue  # part of a property declared with its getter
                    params = ', '.join('%s %s' % (map_type(t), esc_ident(n)) for t, n in zip(sg['pt'], sg['pn']))
                    out.append(['%s// PORT: %s member implemented by subclasses (Java leaves it undeclared).' % (ind, iname),
                                '%spublic abstract %s %s(%s);' % (ind, ret, pascal(name), params)])
        return out

    def equals_without_hashcode(self, td):
        """Does class td declare equals(Object) but not hashCode()?"""
        eq = any(m.kind == 'method' and m.name == 'equals' and 'static' not in m.mods
                 and [simple_type(t) for t, _ in m.params] == ['Object'] for m in td.members)
        hc = any(m.kind == 'method' and m.name == 'hashCode' and not m.params for m in td.members)
        return eq and not hc

    def implements_iface_method(self, td, m):
        """Is m (by name and arity) a method of an interface td or one of its bases implements?"""
        scope = getattr(td, 'cs_full_name', None)
        todo = list(td.implements)
        base = td.extends[0] if td.extends and td.kind == 'class' else None
        seen = set()
        while base:
            b = base_key(self.idx, strip_generics_raw(base))
            if b in seen:
                break
            seen.add(b)
            info = lookup_type(self.idx, b, scope)
            if not info:
                break
            todo.extend(info['implements'])
            base = info['extends'][0] if info['extends'] and info['kind'] == 'class' else None
        seen = set()
        while todo:
            n = strip_generics_raw(todo.pop()).strip().split('.')[-1]
            if n in seen:
                continue
            seen.add(n)
            ii = lookup_type(self.idx, n, scope)
            if not ii:
                continue
            if len(m.params) in ii['methods'].get(m.name, ()):
                return True
            todo.extend(ii['extends'])
        return False

    def base_property_setter(self, td, m):
        """(property name, C# access) when m is 'void setX(T)' overriding a base class whose
        getX()/isX() made X a property; else None."""
        if (m.kind != 'method' or len(m.params) != 1 or (m.ret or '') != 'void' or 'static' in m.mods
                or not re.match(r'^set[A-Z_]', m.name) or td.kind != 'class'):
            return None
        ba = override_access(self.idx, td, m)
        if not ba:
            return None
        x = m.name[3:]
        base = td.extends[0] if td.extends else None
        seen = set()
        while base:
            b = base_key(self.idx, strip_generics_raw(base))
            if b in seen:
                break
            seen.add(b)
            info = lookup_type(self.idx, b, getattr(td, 'cs_full_name', None))
            if not info:
                return None
            want = simple_type(m.params[0][0])
            for g in ('get' + x, 'is' + x):
                for sg in info.get('sigs', {}).get(g, []):
                    if not sg['p'] and g in self.idx['props']:
                        # the base property must have this type and a setter (see patch_p5b.py)
                        if simple_type(sg['r']) != want or not self.base_declares(td, m.name, [want]):
                            return None
                        return self.idx['props'][g], access({ba} if ba != 'package' else set(), False)
            base = info['extends'][0] if info['extends'] and info['kind'] == 'class' else None
        return None

    def base_declares(self, td, name, params):
        """Does a base class of td declare name(params) (simple parameter types)?"""
        base = td.extends[0] if td.extends else None
        seen = set()
        while base:
            b = base_key(self.idx, strip_generics_raw(base))
            if b in seen:
                break
            seen.add(b)
            info = lookup_type(self.idx, b, getattr(td, 'cs_full_name', None))
            if not info:
                return False
            if any(sg['p'] == params for sg in info.get('sigs', {}).get(name, [])):
                return True
            base = info['extends'][0] if info['extends'] and info['kind'] == 'class' else None
        return False

    def io_kind(self, td):
        """'reader' / 'stream' for direct subclasses of java.io.Reader / InputStream."""
        if td.kind != 'class' or not td.extends:
            return None
        b = strip_generics_raw(td.extends[0]).strip().split('.')[-1]
        return {'Reader': 'reader', 'FilterReader': 'reader',
                'InputStream': 'stream', 'FilterInputStream': 'stream'}.get(b)

    def is_inner_base(self, name):
        name = strip_generics_raw(name).strip().split('.')[-1]
        return bool(inner_classes(self.idx).get(name))

    def emit_type(self, td, ind, pf, outer_td=None):
        out = []
        td.cs_full_name = (getattr(outer_td, 'cs_full_name', outer_td.name) + '.' + td.name) if outer_td else td.name
        statics = [m for m in td.members if m.kind == 'init' and 'static' in m.mods]
        if len(statics) > 1:
            parts = []
            for i, s in enumerate(statics):
                note = '// PORT: Java static initializer %d of %d (C# allows one static constructor).' % (i + 1, len(statics))
                cmt = (s.comments.strip() + '\n') if i and s.comments and s.comments.strip() else ''
                parts.append('\n%s%s\n{%s}\n' % (cmt, note, s.body))
            statics[0].body = ''.join(parts)
            for s in statics[1:]:
                td.members.remove(s)
        is_inner = (td.is_nested and outer_td is not None and outer_td.kind == 'class'
                    and td.kind == 'class' and 'static' not in td.mods)
        if td.comments and td.comments.strip():
            out.extend(ind + l.strip() for l in td.comments.strip().split('\n'))
        props_local = {}
        for m in td.members:
            if m.kind == 'method' and is_getter(m) and m.name not in self.idx.get('dropped_props', ()):
                pn = prop_name(m.name)
                if pn != td.name:
                    props_local[m.name] = pn
        doc_props = dict(self.idx['props'])
        doc_props.update(props_local)
        jd_lines, dep = (convert_javadoc(td.javadoc, doc_props, ind) if td.javadoc else ([], None))
        is_iface = td.kind == 'interface'
        const_only = is_iface and td.name in self.idx['const_only'] and not td.is_nested
        out.extend(jd_lines)
        if dep:
            out.append('%s[Obsolete("%s")]' % (ind, dep.replace('"', '\\"')))
        # base list
        bases = []
        for b in td.extends + td.implements:
            bn = strip_generics_raw(b).strip()
            short = bn.split('.')[-1]
            if short in ('Serializable', 'Externalizable'):
                out.append(ind + '[Serializable]')
                continue
            if short == 'Cloneable':
                continue
            if short in self.idx['const_only']:
                ns_ = self.const_ns(short)
                if ns_:
                    self.used_static.add('%s.%s' % (ns_, short))
                continue
            if short in self.idx['mixed_constants']:
                ns_ = self.const_ns(short)
                if ns_:
                    self.used_static.add('%s.%sConstants' % (ns_, short))
            if not bases and self.io_kind(td) and b is td.extends[0]:
                filt = strip_generics_raw(b).strip().split('.')[-1].startswith('Filter')  # phase8/patch_filterio.py
                bases.append(('JavaFilterInputStream' if filt else 'JavaInputStream') if self.io_kind(td) == 'stream'
                             else ('JavaFilterReader' if filt else 'JavaReader'))
                continue
            bases.append(map_type(b))
        # transitive mixed-constant interfaces
        self.add_transitive_statics(td)
        mods = []
        acc = access(td.mods, False) if not td.is_nested else access(td.mods, False)
        raised = getattr(td, 'cs_raise_access', None)
        if raised and ACCESS_RANK[raised] > ACCESS_RANK[acc]:
            out.append('%s// PORT: Java uses this %s type in %s member signatures; C# needs the same access.' % (ind, acc, raised))
            acc = raised
        if not td.is_nested and acc == 'internal' and 'public' not in td.mods:
            acc = 'internal'
            if self.public_subclassed(td.name):
                out.append('%s// PORT: Java lets public classes extend this package-private class; C# needs it public.' % ind)
                acc = 'public'
        mods.append(acc)
        if const_only:
            mods.append('static class')
        else:
            if td.is_nested and 'static' in td.mods and td.kind == 'class':
                pass
            if 'abstract' in td.mods and not is_iface:
                mods.append('abstract')
            if 'final' in td.mods and not is_iface:
                mods.append('sealed')
            mods.append('interface' if is_iface else 'class')
        decl = '%s%s %s%s' % (ind, ' '.join(mods), td.name, map_tparams(td.type_params))
        if bases and not const_only:
            decl += ' : ' + ', '.join(bases)
        if is_inner:
            out.append(ind + '// PORT: non-static inner class in Java: the outer instance is passed to the constructors.')
        out.append(decl)
        out.append(ind + '{')
        ctx = Ctx(self.idx, td.name, dict(self.idx['props']), dict(self.idx['setters']))
        ctx.inner = is_inner
        td.cs_outer_td = outer_td
        ctx.own_getters, ctx.own_setters = self.own_accessors(td)
        self.prepare_ctors(td, is_inner, outer_td)
        self.raise_nested_access(td)
        ctx.props.update(props_local)
        inner = ind + '    '
        consts = []
        setters_local = {}
        getters_local = {}
        for m in td.members:
            if m.kind == 'method' and is_getter(m) and m.name in props_local:
                getters_local[m.name] = m
        for m in td.members:
            if (m.kind == 'method' and len(m.params) == 1 and (m.ret or '') == 'void'
                    and setter_getter_names(m.name) and 'static' not in m.mods):
                for g in setter_getter_names(m.name):
                    gm = getters_local.get(g)
                    if gm and strip_generics_raw(gm.ret).replace(' ', '') == strip_generics_raw(m.params[0][0]).replace(' ', ''):
                        if overrides(self.idx, td, gm) and not self.base_declares(td, m.name, [simple_type(m.params[0][0])]):
                            continue  # get-only base property (phase5/patch_getonly.py)
                        setters_local[g] = m
        used_setters = set(id(s) for s in setters_local.values())
        members_out = []
        if is_inner:
            members_out.append(['%sprivate readonly %s outer;' % (inner, outer_td.name)])
        for m in td.members:
            if m.kind == 'field' and is_iface:
                consts.append(m)
                continue
            if id(m) in used_setters:
                continue
            members_out.append(self.emit_member(td, m, inner, ctx, props_local, setters_local, doc_props))
        if td.kind == 'class' and 'abstract' in td.mods:
            members_out.extend(self.abstract_interface_members(td, inner))
        if td.kind == 'class' and self.equals_without_hashcode(td):
            members_out.append([
                '%s/// <summary>PORT: Java overrides equals(Object) only and keeps Object.hashCode().</summary>' % inner,
                '%spublic override int GetHashCode()' % inner,
                inner + '{',
                inner + '    return base.GetHashCode();',
                inner + '}'])
        if const_only:
            members_out = [self.emit_const(c, inner, ctx, doc_props) for c in consts]
            consts = []
        first = True
        for chunk in members_out:
            if not chunk:
                continue
            if not first:
                out.append('')
            first = False
            out.extend(chunk)
        out.append(ind + '}')
        if consts:
            out.append('')
            out.append('%s/// <summary>Constants of <see cref="%s"/> (Java interface constants; see PortingConventions §3.2).</summary>' % (ind, td.name))
            out.append('%spublic static class %sConstants' % (ind, td.name))
            out.append(ind + '{')
            first = True
            for c in consts:
                if not first:
                    out.append('')
                first = False
                out.extend(self.emit_const(c, inner, ctx, doc_props))
            out.append(ind + '}')
        return out

    def public_subclassed(self, name):
        """Does a public top-level class in this file's package extend the class 'name'?
        (phase7/patch_pubbase.py)"""
        import os
        pkg = CURRENT_FILE.get('package')
        if not hasattr(self, '_pub_sub'):
            self._pub_sub = {}
        key = (pkg, name)
        if key not in self._pub_sub:
            found = False
            for qual, info in self.idx.get('qualified', {}).items():
                if info.get('package') != pkg or info.get('outer') or info.get('kind') != 'class':
                    continue
                if not any(strip_generics_raw(b).strip().split('.')[-1] == name for b in info['extends']):
                    continue
                short = qual[len(pkg) + 1:]
                p = next((c for c in (os.path.join(r, pkg.replace('.', os.sep), short + '.java')
                                      for r in portenv.JAVA_ROOTS) if os.path.exists(c)), '')
                if p and re.search(r'^\s*public\s+(?:\w+\s+)*class\s+%s\b' % re.escape(short),
                                                   open(p, encoding='utf-8', errors='replace').read(), re.M):
                    found = True
                    break
            self._pub_sub[key] = found
        return self._pub_sub[key]

    def raise_nested_access(self, td):
        """Mark nested types that appear in wider member signatures of td (CS0050/CS0051)."""
        nested = {m.nested.name: m.nested for m in td.members if m.kind == 'type'}
        if not nested:
            return
        for m in td.members:
            if m.kind not in ('method', 'ctor', 'field') or 'private' in m.mods:
                continue
            types = [t for t, _ in m.params] + ([m.ret] if m.ret else []) + ([m.ftype] if m.ftype else [])
            macc = access(m.mods, td.kind == 'interface') or 'public'
            for t in types:
                for name in re.findall(r'[A-Z]\w*', t or ''):
                    n = nested.get(name)
                    if n is None:
                        continue
                    cur = getattr(n, 'cs_raise_access', None) or access(n.mods, False)
                    if ACCESS_RANK[macc] > ACCESS_RANK[cur]:
                        n.cs_raise_access = macc

    def prepare_ctors(self, td, is_inner, outer_td):
        td.cs_inner = is_inner
        td.cs_outer = outer_td.name if is_inner else None
        td.cs_moved_inits = []
        td.cs_moved_ids = set()
        ctx = Ctx(self.idx, td.name, dict(self.idx['props']), dict(self.idx['setters']))
        ctx.inner = is_inner
        for m in td.members:
            if m.kind == 'field' and m.init and 'static' not in m.mods and td.kind == 'class':
                init = translate_code(m.init, ctx)
                code_only = re.sub(r'"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'', '""', m.init)
                reads_instance = re.search(r'(?<![\w.$])(?!(?:new|null|true|false|this|super|instanceof)\b)[a-z_]\w*\b', code_only)
                literal = re.fullmatch(r'\s*(-?[\d.]+[LlFfDd]?|"[^"]*"|null|true|false|\'[^\']*\')\s*', m.init)
                # inner classes: an initializer may read outer members, which needs the constructor's 'outer'
                array_init = m.init.strip().startswith('{')  # 'int[] a = {..}' is only valid in a declaration
                # 'a = 1, b = 2, c': the initializer text runs on into the next declarators
                top = code_only
                while True:
                    t2 = re.sub(r'\([^()]*\)|\{[^{}]*\}|\[[^\[\]]*\]', '', top)
                    if t2 == top:
                        break
                    top = t2
                multi_decl = re.search(r',\s*[A-Za-z_]\w*\s*(?:=|,|$)', top) is not None
                if (re.search(r'\bthis\b', init) or reads_instance or (is_inner and not literal)) \
                        and ',' not in (m.name or '') and not array_init and not multi_decl:
                    td.cs_moved_ids.add(id(m))
                    # Java text: the constructor body is translated as a whole
                    td.cs_moved_inits.append('%s = %s;' % (m.name, m.init.strip()))
        has_ctor = any(m.kind == 'ctor' for m in td.members)
        if not has_ctor and (is_inner or td.cs_moved_inits):
            c = Member()
            c.kind = 'ctor'
            c.mods = set(x for x in td.mods if x in ('public', 'protected', 'private'))
            c.params = []
            c.body = '\n'
            c.javadoc = None
            c.comments = ''
            # after the fields: before the first method/ctor/type
            pos = next((i for i, x in enumerate(td.members) if x.kind != 'field'), len(td.members))
            td.members.insert(pos, c)

    def add_transitive_statics(self, td):
        seen = set()
        todo = [strip_generics_raw(x).split('.')[-1] for x in td.extends + td.implements]
        while todo:
            t = todo.pop()
            if t in seen:
                continue
            seen.add(t)
            if t in self.idx['mixed_constants'] or t in self.idx['const_only']:
                ns_ = self.const_ns(t)
                if ns_:
                    self.used_static.add('%s.%s%s' % (ns_, t, 'Constants' if t in self.idx['mixed_constants'] else ''))
            info = index_get(self.idx, t)
            if info:
                todo.extend(strip_generics_raw(x).split('.')[-1] for x in info['extends'] + info['implements'])

    def emit_const(self, m, ind, ctx, doc_props):
        out = []
        if m.comments and m.comments.strip():
            out.extend(ind + l.strip() for l in m.comments.strip().split('\n'))
        if m.javadoc:
            jl, dep = convert_javadoc(m.javadoc, doc_props, ind)
            out.extend(jl)
            if dep:
                out.append('%s[Obsolete("%s")]' % (ind, dep.replace('"', '\\"')))
        t = map_type(m.ftype)
        init = translate_code(m.init, ctx) if m.init else None
        kw = 'const' if is_constant_expr(t, m.init) else 'static readonly'
        out.append('%spublic %s %s %s%s;' % (ind, kw, t, m.name, (' = ' + init) if init else ''))
        return out

    def emit_member(self, td, m, ind, ctx, props_local, setters_local, doc_props):
        out = []
        is_iface = td.kind == 'interface'
        # Java serialization is not ported (PortingConventions §4.5)
        if m.kind == 'field' and m.name == 'serialVersionUID':
            return []
        if m.kind == 'method' and m.name in ('readObject', 'writeObject', 'readResolve', 'writeReplace', 'readObjectNoData') \
                and all(re.search(r'Object(Input|Output)Stream', t) for t, _ in m.params):
            return []
        if m.kind == 'trailing':
            return [ind + l.strip() for l in m.comments.strip().split('\n')] if m.comments.strip() else []
        if m.comments and m.comments.strip():
            for l in m.comments.strip().split('\n'):
                out.append(ind + l.strip())
        jd, dep = (convert_javadoc(m.javadoc, doc_props, ind) if m.javadoc else ([], None))
        if m.kind == 'type':
            return out + self.emit_type(m.nested, ind, None, td)
        out.extend(jd)
        if dep:
            out.append('%s[Obsolete("%s")]' % (ind, dep.replace('"', '\\"')))
        if m.kind == 'init':
            if 'static' in m.mods:
                out.append('%sstatic %s()' % (ind, td.name))
            else:
                out.append(ind + '// PORT: Java instance initializer - move into constructors.')
                out.append('%sprivate void InstanceInit()' % ind)
            out.extend(self.emit_block(m.body, ind, ctx))
            return out
        if m.kind == 'field':
            mods = [access(m.mods, False)]
            t = map_type(m.ftype)
            init = translate_code(m.init, ctx) if m.init else None
            if id(m) in getattr(td, 'cs_moved_ids', ()):
                out.append(ind + '// PORT: Java initializer uses \'this\'; it runs at the start of the constructors.')
                init = None
            if ('static' in m.mods or 'private' in m.mods) and 'final' in m.mods and is_constant_expr(t, m.init):
                mods.append('const')
            else:
                if 'static' in m.mods:
                    mods.append('static')
                if 'final' in m.mods:
                    mods.append('readonly')
                if 'volatile' in m.mods:
                    mods.append('volatile')
            if m.init is None and ',' in (m.name or ''):
                out.append('%s%s %s %s;' % (ind, ' '.join(mods), t, m.name))
            else:
                out.append('%s%s %s %s%s;' % (ind, ' '.join(mods), t, esc_ident(m.name), (' = ' + init) if init else ''))
            return out
        # methods / ctors
        if m.kind == 'ctor':
            mods = [access(m.mods, False)]
            params = self.emit_params(m.params)
            if getattr(td, 'cs_inner', False):
                params = td.cs_outer + ' outer' + (', ' + params if params else '')
            body = m.body or ''
            init_call = ''
            chains_this = False
            bt, table = protect(body)
            cm = re.match(r'((?:\s|\u0001\d+\u0001)*)(super|this)\s*\(', bt)
            if cm:
                args, close = parse_args_at(bt, cm.end() - 1)
                semi = bt.index(';', close)
                # comments before the call stay at the top of the body
                rest = cm.group(1) + bt[semi + 1:]
                cargs = [translate_code(restore(a, table), ctx) for a in args]
                chains_this = cm.group(2) == 'this'
                if getattr(td, 'cs_inner', False) and (chains_this or (td.extends and self.is_inner_base(td.extends[0]))):
                    cargs.insert(0, 'outer')
                init_call = ' : %s(%s)' % ('this' if chains_this else 'base', ', '.join(cargs))
                body = restore(rest, table)
            elif getattr(td, 'cs_inner', False) and td.extends and self.is_inner_base(td.extends[0]):
                init_call = ' : base(outer)'
            if not chains_this:
                pre = []
                if getattr(td, 'cs_inner', False):
                    pre.append('this.outer = outer;')
                pre.extend(getattr(td, 'cs_moved_inits', []))
                if pre:
                    body = re.sub(r'^[ \t]*\r?\n', '', body)
                    body = '\n'.join(pre) + '\n' + body
            out.append('%s%s %s(%s)%s' % (ind, ' '.join(mods), td.name, params, init_call))
            out.extend(self.emit_block(body, ind, ctx))
            return out
        # method
        getter = m.name in props_local and is_getter(m)
        name = props_local[m.name] if getter else self.idx.get('renames', {}).get(m.name, pascal(m.name))
        if not getter and m.name in self.idx.get('renames', {}) and self.implements_iface_method(td, m):
            name = pascal(m.name)
        prop_setter = self.base_property_setter(td, m) if not is_iface else None
        if prop_setter:
            pname, base_acc = prop_setter
            out.append('%s// PORT: overrides the setter of the base property %s.' % (ind, pname))
            out.append('%s%s override %s %s' % (ind, base_acc, map_type(m.params[0][0]), pname))
            out.append(ind + '{')
            out.append(ind + '    set')
            out.extend(self.emit_block(m.body or '', ind + '    ', ctx, setter_param=m.params[0][1]))
            out.append(ind + '}')
            return out
        mods = []
        acc = access(m.mods, is_iface)
        if acc:
            mods.append(acc)
        if not is_iface:
            if 'static' in m.mods:
                mods.append('static')
            if 'abstract' in m.mods:
                mods.append('override' if overrides(self.idx, td, m) else 'abstract')
                if mods[-1] == 'override':
                    mods.insert(len(mods) - 1, '') if False else None
                    mods[-1] = 'abstract override'
            elif 'static' not in m.mods and 'private' not in m.mods:
                if overrides(self.idx, td, m):
                    mods.append('sealed override' if 'final' in m.mods else 'override')
                elif 'final' not in m.mods and 'final' not in td.mods:
                    mods.append('virtual')
        if any(x.endswith('override') for x in mods) and acc:
            ba = override_access(self.idx, td, m)
            if ba and ba != 'private':
                base_acc = access({ba} if ba != 'package' else set(), False)
                if base_acc != acc:
                    out.append('%s// PORT: Java widens the overridden member to %s; C# keeps the base access.' % (ind, acc))
                    mods[mods.index(acc)] = base_acc
                    acc = base_acc
        sync_attr = ind + '[MethodImpl(MethodImplOptions.Synchronized)]'
        if 'synchronized' in m.mods and not is_iface and not getter:
            out.append(sync_attr)
        ret = map_type(m.ret)
        if m.name == 'toString' and not m.params:
            name = 'ToString'
        if m.name == 'hashCode' and not m.params:
            name = 'GetHashCode'
        if m.name == 'equals' and len(m.params) == 1:
            name = 'Equals'
        if getter and m.name == 'getMessage':
            name = 'Message'
        io = self.io_kind(td)
        io_bulk = False
        if io and 'static' not in m.mods and 'public' in m.mods:
            if m.name == 'read' and not m.params:
                name = 'ReadByte' if io == 'stream' else 'Read'
                mods = ['public', 'override']
            elif m.name == 'read' and len(m.params) == 3:
                mods = ['public', 'override']
                io_bulk = True
            elif m.name == 'close' and not m.params:
                mods = ['public', 'override']
            elif (m.name, len(m.params)) in (('skip', 1), ('mark', 1), ('reset', 0), ('markSupported', 0),
                                             ('available', 0) if io == 'stream' else ('ready', 0)):
                mods = ['public', 'override']
        tparams = map_tparams('<' + m.type_params + '>') if m.type_params else ''
        mod_s = (' '.join(x for x in mods if x) + ' ') if any(mods) else ''
        if getter:
            setter = setters_local.get(m.name)
            if is_iface:
                out.append('%s%s %s { get;%s }' % (ind, ret, name, ' set;' if setter else ''))
                if setter and setter.javadoc and not m.javadoc:
                    jl, _ = convert_javadoc(setter.javadoc, doc_props, ind)
                    out[len(out) - 1:len(out) - 1] = jl
                return out
            out.append('%s%s%s %s' % (ind, mod_s, ret, name))
            out.append(ind + '{')
            if m.body is None:
                acc_line = 'get;' + (' set;' if setter else '')
                out[-2] = out[-2] + ' { ' + acc_line + ' }'
                out.pop()
                return out
            if 'synchronized' in m.mods:
                out.append(ind + '    ' + sync_attr.strip())
            out.append(ind + '    get')
            out.extend(self.emit_block(m.body, ind + '    ', ctx))
            if setter:
                sacc = access(setter.mods, False)
                prefix = '' if sacc == acc else (sacc + ' ')
                if setter.javadoc:
                    sj, _ = convert_javadoc(setter.javadoc, doc_props, ind + '    ')
                    out.extend(l.replace('///', '//', 1) for l in sj)
                out.append(ind + '    ' + prefix + 'set')
                out.extend(self.emit_block(setter.body or '', ind + '    ', ctx, setter_param=setter.params[0][1]))
            out.append(ind + '}')
            return out
        params = self.emit_params(m.params)
        if io_bulk and io == 'stream':
            params = re.sub(r'^sbyte\[\]', 'byte[]', params)
        sig = '%s%s%s %s%s(%s)' % (ind, mod_s, ret, name, tparams, params)
        if m.body is None:
            out.append(sig + ';')
            return out
        out.append(sig)
        body = m.body
        if io == 'stream' and body:
            body = re.sub(r'\bsuper\.read\(\s*\)', 'super.readByte()', body)  # phase8/patch_filterio.py
            body = re.sub(r'\bin\.read\(\s*\)', 'in.readByte()', body)  # phase9/patch_socketio.py
        if io_bulk:
            body = re.sub(r'\breturn\s+-1\s*;', 'return 0; // PORT: .NET signals end of input with 0 (Java: -1)', body)
        out.extend(self.emit_block(body, ind, ctx))
        return out

    def emit_params(self, params):
        res = []
        for t, n in params:
            raw = re.sub(r'\s+', '', t or '').replace('final', '')
            if raw in ('Hashtable', 'HashMap', 'Map', 'java.util.Hashtable', 'java.util.Map') and raw not in FILE_TYPES:
                mt = 'IDictionary'  # raw collection parameter (phase5/patch_rawparam.py)
            elif raw in ('Vector', 'ArrayList', 'List', 'java.util.Vector', 'java.util.List') and raw not in FILE_TYPES:
                mt = 'IList'
            else:
                mt = map_type(t)
            res.append('%s %s' % (mt, esc_ident(n)))
        return ', '.join(res)

    def emit_block(self, body, ind, ctx, setter_param=None):
        code = translate_code(body, ctx, setter_param)
        lines = code.split('\n')
        # re-indent: find minimal indentation of non-empty lines after the first
        stripped = [l for l in lines if l.strip()]
        out = [ind + '{']
        if stripped:
            # dedent
            def lead(l):
                return len(l) - len(l.lstrip(' \t'))
            mins = [lead(l.expandtabs(4)) for l in lines[1:] if l.strip()] or [0]
            mn = min(mins) if mins else 0
            first = lines[0].strip()
            if first:
                out.append(ind + '    ' + first)
            for l in lines[1:]:
                l = l.expandtabs(4)
                if not l.strip():
                    out.append('')
                    continue
                out.append(ind + '    ' + l[mn:].rstrip() if lead(l) >= mn else ind + '    ' + l.strip())
            while len(out) > 1 and not out[-1].strip():
                out.pop()
        out.append(ind + '}')
        return out


def map_tparams(tp):
    if not tp:
        return ''
    inner = tp.strip()[1:-1]
    names = [re.sub(r'\s+extends.*', '', p).strip() for p in split_top(inner)]
    return '<%s>' % ', '.join(names)


def is_constant_expr(t, init):
    if init is None:
        return False
    init = re.sub(r'/\*.*?\*/|//[^\n]*', ' ', init, flags=re.S)
    # bool is excluded: static final boolean DEBUG = false -> static readonly (no CS0162 on guarded code)
    if t not in ('int', 'short', 'long', 'char', 'sbyte', 'byte', 'double', 'float', 'string'):
        return False
    if re.search(r'\bnew\b', init):
        return False
    # allow casts like (short)1 and references to UPPER_CASE constants
    stripped = re.sub(r'\((short|int|long|char|byte|double|float)\)', '', init)
    if re.search(r'\b[a-z]\w*\s*\(', stripped):
        return False
    if re.search(r'\b[a-z]\w*\b(?!\s*\.)', re.sub(r'"(?:[^"\\]|\\.)*"|\'(?:[^\'\\]|\\.)*\'', '', stripped).replace('true', '').replace('false', '')):
        # lower-case identifiers (variables, method refs) => not const, except hex/literal suffixes
        rest = re.sub(r'"(?:[^"\\]|\\.)*"|\'(?:[^\'\\]|\\.)*\'', '', stripped)
        rest = re.sub(r'\b0[xX][0-9a-fA-F]+[lL]?\b|\b\d+(\.\d+)?([eE][+-]?\d+)?[lLfFdD]?\b', '', rest)
        rest = rest.replace('true', '').replace('false', '')
        if re.search(r'\b[a-z]\w*\b', rest):
            return False
    return True


# ---------------------------------------------------------------------------
# CLI
# ---------------------------------------------------------------------------

def collect(specs):
    files = []
    for spec in specs:
        root, _, lst = spec.partition(':') if ':' in spec[2:] else (spec, '', '')
        if spec[1:3] == ':\\' or spec[1:3] == ':/':
            # windows drive letter: split on the last ':' that is not the drive
            k = spec.find(':', 2)
            root, lst = (spec[:k], spec[k + 1:]) if k > 0 else (spec, '')
        if lst and os.path.isfile(lst):
            for line in open(lst):
                line = line.strip()
                if line:
                    files.append((root, os.path.join(root, line)))
        else:
            for dp, dn, fn in os.walk(root):
                for f in fn:
                    if f.endswith('.java'):
                        files.append((root, os.path.join(dp, f)))
    return files


def main():
    ap = argparse.ArgumentParser()
    sub = ap.add_subparsers(dest='cmd')
    a = sub.add_parser('index')
    a.add_argument('-o', required=True)
    a.add_argument('specs', nargs='+')
    c = sub.add_parser('convert')
    c.add_argument('--index', required=True)
    c.add_argument('--root', required=True)
    c.add_argument('--out', required=True)
    c.add_argument('--strip-ns', default='')
    c.add_argument('--tests', action='store_true')
    c.add_argument('files', nargs='+')
    args = ap.parse_args()
    if args.cmd == 'index':
        idx = build_index(collect(args.specs))
        compute_collisions(idx)
        print('collisions: %d getters kept as methods %s; %d methods renamed %s' % (
            len(idx['dropped_props']), idx['dropped_props'], len(idx['renames']), sorted(idx['renames'].items())))
        json.dump(idx, open(args.o, 'w'), indent=1, sort_keys=True)
        print('indexed %d types, %d props' % (len(idx['types']), len(idx['props'])))
    elif args.cmd == 'convert':
        idx = json.load(open(args.index))
        ok = 0
        for f in args.files:
            path = os.path.join(args.root, f)
            try:
                pf = parse_file(path)
                FILE_TYPES.clear()
                FILE_TYPES.update(declared_types(open(path, encoding='utf-8', errors='replace').read()))
                em = Emitter(idx, args.tests)
                text = em.emit_file(pf, f)
            except Exception as ex:
                import traceback
                traceback.print_exc()
                print('FAIL %s: %s' % (f, ex), file=sys.stderr)
                continue
            ns = map_package(pf['package'], args.tests)
            rel_ns = ns[len(args.strip_ns):].lstrip('.') if args.strip_ns and ns.startswith(args.strip_ns) else ns
            out_dir = os.path.join(args.out, *rel_ns.split('.')) if rel_ns else args.out
            os.makedirs(out_dir, exist_ok=True)
            out_path = os.path.join(out_dir, os.path.splitext(os.path.basename(f))[0] + '.cs')
            with open(out_path, 'w', encoding='utf-8', newline='\r\n') as fh:
                fh.write(text)
            ok += 1
        print('converted %d/%d' % (ok, len(args.files)))


if __name__ == '__main__':
    main()
