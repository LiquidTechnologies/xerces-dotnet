"""Phase 5 hand fixes: Java anonymous classes (C# has none). Each becomes a named nested class
with a PORT note; captured locals and the outer instance are passed to its constructor.
Edits target the converter output."""
import re
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep


def read(path):
    return open(path, encoding='utf-8-sig').read().replace('\r\n', '\n')


def anon_block(path, head):
    """The converter's text 'head ... };' for the anonymous class starting at head (which ends
    with '{'), and the body between the braces."""
    s = read(path)
    if s.count(head) != 1:
        raise SystemExit('%s: anonymous class head found %d times: %s' % (path, s.count(head), head))
    i = s.index(head)
    j = i + len(head) - 1
    assert s[j] == '{'
    depth = 0
    k = j
    while True:
        c = s[k]
        if c == '"':
            k += 1
            while s[k] != '"':
                k += 2 if s[k] == '\\' else 1
        elif c == "'":
            k += 1
            while s[k] != "'":
                k += 2 if s[k] == '\\' else 1
        elif c == '{':
            depth += 1
        elif c == '}':
            depth -= 1
            if depth == 0:
                break
        k += 1
    end = k + 1
    assert s[end] == ';', s[end:end + 20]
    return s[i:end + 1], s[j + 1:k]


def reindent(body, ind):
    """Re-indent an anonymous class body (converter indentation is that of the enclosing code)."""
    lines = body.strip('\n').split('\n')
    lead = min((len(l) - len(l.lstrip()) for l in lines if l.strip()), default=0)
    return '\n'.join((ind + l[lead:]) if l.strip() else '' for l in lines)


# --- CharacterDataImpl: static empty NodeList -------------------------------------------------
P = R + r'Dom\CharacterDataImpl.cs'
old, _ = anon_block(P, 'private static readonly NodeList singletonNodeList = new NodeList() {')
edit(P, [(old, '''private static readonly NodeList singletonNodeList = new EmptyNodeList();

        /// <summary>PORT: Java anonymous NodeList (no items).</summary>
        private sealed class EmptyNodeList : NodeList
        {
            public Node Item(int index) { return null; }

            public int Length
            {
                get { return 0; }
            }
        }''')])

# --- DOMNormalizer: abort exception with a no-op fillInStackTrace() ----------------------------
P = R + r'Dom\DOMNormalizer.cs'
old, _ = anon_block(P, 'public static readonly Exception abort = new Exception() {')
edit(P, [(old, '''// PORT: Java uses an anonymous RuntimeException with a no-op fillInStackTrace() (performance
        // only); .NET exceptions cannot opt out of stack traces.
        public static readonly Exception abort = new Exception();''')])

# --- ParentNode.getChildNodesUnoptimized(): NodeList view over the children --------------------
P = R + r'Dom\ParentNode.cs'
old, _ = anon_block(P, 'return new NodeList() {')
edit(P, [
    (old, 'return new UnoptimizedNodeList(this);'),
    ('''        // getChildNodesUnoptimized():NodeList
''', '''        // getChildNodesUnoptimized():NodeList

        /// <summary>PORT: Java anonymous NodeList returned by getChildNodesUnoptimized().</summary>
        private sealed class UnoptimizedNodeList : NodeList
        {
            private readonly ParentNode outer;

            internal UnoptimizedNodeList(ParentNode outer)
            {
                this.outer = outer;
            }

            /// <seealso cref="NodeList.Length"/>
            public int Length
            {
                get { return outer.NodeListGetLength(); }
            }

            /// <seealso cref="NodeList.Item(int)"/>
            public Node Item(int index)
            {
                return outer.NodeListItem(index);
            }
        }
'''),
])

# --- XSSimpleTypeDecl: two static ValidationContexts and two ObjectList views -------------------
P = R + r'Impl\Dv\Xs\XSSimpleTypeDecl.cs'
LOCALE = re.compile(r'public CultureInfo GetLocale\(\) \{\s*return ([^;]+);\s*\}')
# the XML Schema 1.1 ValidationContext getters
TVHELPER = re.compile(r'public TypeValidatorHelper GetTypeValidatorHelper\(\) \{\s*return ([^;]+);\s*\}')
XMLVERSION = re.compile(r'public short GetDatatypeXMLVersion\(\) \{\s*return ([^;]+);\s*\}')
for field, cls in (('fEmptyContext', 'EmptyValidationContext'), ('fDummyContext', 'DummyValidationContext')):
    old, body = anon_block(P, 'internal static readonly ValidationContext %s = new ValidationContext() {' % field)
    body, n = LOCALE.subn(r'public CultureInfo Locale\n{\n    get { return \1; }\n}', body)
    assert n == 1
    body, n = TVHELPER.subn(r'public TypeValidatorHelper TypeValidatorHelper\n{\n    get { return \1; }\n}', body)
    assert n == 1
    body, n = XMLVERSION.subn(r'public short DatatypeXMLVersion\n{\n    get { return \1; }\n}', body)
    assert n == 1
    edit(P, [(old, '''internal static readonly ValidationContext %s = new %s();

        /// <summary>PORT: Java anonymous ValidationContext.</summary>
        private sealed class %s : ValidationContext
        {
%s
        }''' % (field, cls, cls, reindent(body, '            ')))])

old, _ = anon_block(P, 'fActualEnumeration = new AbstractObjectList() {')
edit(P, [(old, 'fActualEnumeration = new ActualEnumerationList(this);')])
old, _ = anon_block(P, 'fEnumerationItemTypeList = new AbstractObjectList() {')
edit(P, [(old, 'fEnumerationItemTypeList = new EnumerationItemTypeListView(this);')])
edit(P, [('''        private abstract class AbstractObjectList : AbstractList, ObjectList
''', '''        /// <summary>PORT: Java anonymous AbstractObjectList of getActualEnumeration().</summary>
        private sealed class ActualEnumerationList : AbstractObjectList
        {
            private readonly XSSimpleTypeDecl outer;

            internal ActualEnumerationList(XSSimpleTypeDecl outer)
            {
                this.outer = outer;
            }

            public override int Length
            {
                get { return (outer.fEnumeration != null) ? outer.fEnumerationSize : 0; }
            }

            public override bool Contains(object item)
            {
                if (outer.fEnumeration == null) {
                    return false;
                }
                for (int i = 0; i < outer.fEnumerationSize; i++) {
                    if (outer.fEnumeration[i].ActualValue.Equals(item)) {
                        return true;
                    }
                }
                return false;
            }

            public override object Item(int index)
            {
                if (index < 0 || index >= Length) {
                    return null;
                }
                return outer.fEnumeration[index].ActualValue;
            }
        }

        /// <summary>PORT: Java anonymous AbstractObjectList of getEnumerationItemTypeList().</summary>
        private sealed class EnumerationItemTypeListView : AbstractObjectList
        {
            private readonly XSSimpleTypeDecl outer;

            internal EnumerationItemTypeListView(XSSimpleTypeDecl outer)
            {
                this.outer = outer;
            }

            public override int Length
            {
                get { return (outer.fEnumeration != null) ? outer.fEnumerationSize : 0; }
            }

            public override bool Contains(object item)
            {
                if (outer.fEnumeration == null || !(item is ShortList))
                    return false;
                for (int i = 0;i < outer.fEnumerationSize; i++)
                    if (outer.fEnumeration[i].itemValueTypes == item)
                        return true;
                return false;
            }

            public override object Item(int index)
            {
                if (index < 0 || index >= Length) {
                    return null;
                }
                return outer.fEnumeration[index].itemValueTypes;
            }
        }

        private abstract class AbstractObjectList : AbstractList, ObjectList
''')])

# --- XPath.parseExpression(): a scanner that only accepts the XML Schema XPath subset ----------
P = R + r'Impl\Xpath\XPath.cs'
old, body = anon_block(P, 'XPath.Scanner scanner = new XPath.Scanner(fSymbolTable) {')
body = body.replace('''                protected void AddToken(XPath.Tokens tokens, int token)
                    throws XPathException {''', '''                protected internal override void AddToken(XPath.Tokens tokens, int token)
                {''')
assert 'override' in body
edit(P, [(old, 'XPath.Scanner scanner = new SchemaScanner(fSymbolTable);'),
         ('''        private LocationPath[] ParseExpression(NamespaceContext context)
''', '''        /// <summary>
        /// PORT: Java anonymous XPath.Scanner of parseExpression(): only the tokens of the XML Schema
        /// XPath subset are accepted.
        /// </summary>
        private sealed class SchemaScanner : XPath.Scanner
        {
            internal SchemaScanner(SymbolTable symbolTable) : base(symbolTable)
            {
            }

%s
        }

        private LocationPath[] ParseExpression(NamespaceContext context)
''' % reindent(body, '            '))])

# --- XS10Constraints: Comparator ordering element particles by namespace, then name -------------
# (XSConstraints before the XML Schema 1.1 merge moved the particle restriction code there)
P = R + r'Impl\Xs\XS10Constraints.cs'
old, body = anon_block(P, 'private static readonly Comparator ELEMENT_PARTICLE_COMPARATOR = new Comparator() {')
edit(P, [(old, '''private static readonly Comparator ELEMENT_PARTICLE_COMPARATOR = new ElementParticleComparator();

        /// <summary>PORT: Java anonymous Comparator (namespace, then local name).</summary>
        private sealed class ElementParticleComparator : Comparator
        {
%s
        }''' % reindent(body, '            '))])

# --- XSObjectListImpl: the empty ListIterator ---------------------------------------------------
P = R + r'Impl\Xs\Util\XSObjectListImpl.cs'
old, body = anon_block(P, 'private static readonly ListIterator EMPTY_ITERATOR = new ListIterator() {')
edit(P, [(old, '''private static readonly ListIterator EMPTY_ITERATOR = new EmptyListIterator();

        /// <summary>PORT: Java anonymous ListIterator (no elements).</summary>
        private sealed class EmptyListIterator : ListIterator
        {
%s
        }''' % reindent(body, '            '))])

# --- XSNamedMapImpl.entrySet(): a Set view over captured entries, with its Iterator --------------
P = R + r'Impl\Xs\Util\XSNamedMapImpl.cs'
old, _ = anon_block(P, 'fEntrySet = new AbstractSet() {')
edit(P, [
    (old, 'fEntrySet = new EntrySetView(entries, length);'),
    ('''        private sealed class XSNamedMapEntry : Map.Entry
''', '''        /// <summary>PORT: Java anonymous AbstractSet of entrySet(), over the entries it captured.</summary>
        private sealed class EntrySetView : AbstractSet
        {
            private readonly XSNamedMapEntry[] entries;
            private readonly int length;

            internal EntrySetView(XSNamedMapEntry[] entries, int length)
            {
                this.entries = entries;
                this.length = length;
            }

            public override Iterator Iterator()
            {
                return new EntryIterator(entries, length);
            }

            public override int Size()
            {
                return length;
            }
        }

        /// <summary>PORT: Java anonymous Iterator of the entrySet() view.</summary>
        private sealed class EntryIterator : Iterator
        {
            private readonly XSNamedMapEntry[] entries;
            private readonly int length;
            private int index = 0;

            internal EntryIterator(XSNamedMapEntry[] entries, int length)
            {
                this.entries = entries;
                this.length = length;
            }

            public bool HasNext()
            {
                return (index < length);
            }

            public object Next()
            {
                if (index < length) {
                    return entries[index++];
                }
                throw new InvalidOperationException();
            }

            public void Remove()
            {
                throw new NotSupportedException();
            }
        }

        private sealed class XSNamedMapEntry : MapEntry
'''),
])
