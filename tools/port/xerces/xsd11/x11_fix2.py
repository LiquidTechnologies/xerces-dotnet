"""XML Schema 1.1 hand fixes (2): the JavaCC lexer, Java library calls with no converter rule, and
one-off type mismatches. Edits target the converter output."""
import re
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep


def edit_re(path, pattern, repl, expect):
    """Regex replacement; the number of matches must be 'expect'."""
    raw = open(path, encoding='utf-8-sig', newline='').read()
    crlf = '\r\n' in raw
    s = raw.replace('\r\n', '\n')
    s2, n = re.subn(pattern, repl, s)
    if n != expect:
        raise SystemExit('%s: %d matches (expected %d) for %s' % (path, n, expect, pattern))
    if crlf:
        s2 = s2.replace('\n', '\r\n')
    open(path, 'w', encoding='utf-8', newline='').write(s2)
    print('edited', path.split('\\')[-1])


# XPath20ParserTokenManager (JavaCC output):
# - 'switch (curChar)' with int case labels: Java promotes the char; C# needs the int switch.
# - 64-bit hex literals with the top bit set are negative Java longs; in C# they are ulong.
P = R + r'Impl\Xpath\XPath20ParserTokenManager.cs'
edit_re(P, r'switch \(curChar\) \{', 'switch ((int) curChar) {', 4)
edit_re(P, r'\b(0x[89a-fA-F][0-9a-fA-F]{15})L\b', r'unchecked((long) \1UL)', 6)
# ... and 32-bit ones are negative Java ints (uint in C#).
edit(P, [
    ('''            jjround = 0x80000001;''', '''            jjround = unchecked((int) 0x80000001);'''),
    ('''                jjrounds[i] = 0x80000000;''', '''                jjrounds[i] = unchecked((int) 0x80000000);'''),
])

# SimpleCharStream (JavaCC output): Java InputStreamReader. With no charset name it is the default
# charset, UTF-8 (as JavaString.GetBytes), with no byte order mark detection.
edit(R + r'Impl\Xpath\SimpleCharStream.cs', [
    ('new InputStreamReader(dstream)',
     'LiquidTechnologies.Xerces.Compat.JavaCharset.NewInputStreamReader(dstream, "UTF-8") /* PORT: Java default charset */', 'all'),
    ('new InputStreamReader(dstream, encoding)',
     'LiquidTechnologies.Xerces.Compat.JavaCharset.NewInputStreamReader(dstream, encoding)', 'all'),
])

# XSDAbstractTraverser: Map.keySet() into a Set variable.
edit(R + r'Impl\Xs\Traversers\XSDAbstractTraverser.cs', [
    ('''            Set keySet = attrGroupCounts.KeySet();''',
     '''            ICollection keySet = attrGroupCounts.Keys;'''),
])

# XS11CMRestriction: Java '==' between the List elements (Object) and String names is a reference
# comparison (the names are symbol table strings); kept as one, explicitly.
P = R + r'Impl\Xs\Models\XS11CMRestriction.cs'
edit(P, [
    ('''                if (wDNList.Get(i++) == ns && wDNList.Get(i++) == name) {''',
     '''                if (wDNList.Get(i++) == (object) ns && wDNList.Get(i++) == (object) name) { // PORT: Java reference comparison'''),
    ('''                if (ns == wDNList.Get(i) && name == wDNList.Get(i+1)) {''',
     '''                if ((object) ns == wDNList.Get(i) && (object) name == wDNList.Get(i+1)) { // PORT: Java reference comparison'''),
    ('''                if (ns == wANList.Get(i) && name == wANList.Get(i+1)) {''',
     '''                if ((object) ns == wANList.Get(i) && (object) name == wANList.Get(i+1)) { // PORT: Java reference comparison'''),
])

# XSSimpleTypeDecl.XSMVFacetImpl(short, Vector): the parameter is the Vector the field holds.
edit(R + r'Impl\Dv\Xs\XSSimpleTypeDecl.cs', [
    ('''            public XSMVFacetImpl(short kind, IList asserts)''',
     '''            public XSMVFacetImpl(short kind, ArrayList asserts)'''),
])

# OverrideTransformException(Throwable cause): Java's message is cause.toString().
edit(R + r'Impl\Xs\Traversers\OverrideTransformException.cs', [
    ('''        public OverrideTransformException(Exception cause) : base(cause)''',
     '''        public OverrideTransformException(Exception cause) : base(cause?.ToString(), cause) // PORT: Java Exception(Throwable)'''),
])
