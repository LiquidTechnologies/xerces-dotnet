"""Phase 7 hand fixes: Java anonymous classes (C# has none). Each becomes a named nested class
with a PORT note; the outer instance is passed to its constructor where the body reads instance
fields. Edits target the converter output (helpers as phase5/p5_anon.py)."""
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
    with '{')."""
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
        elif c == '{':
            depth += 1
        elif c == '}':
            depth -= 1
            if depth == 0:
                break
        k += 1
    end = k + 1
    assert s[end] == ';', s[end:end + 20]
    return s[i:end + 1]


# --- JAXPValidatorComponent: ErrorHandlerProxy, LSResourceResolver, noInfoProvider -------------
P = R + r'Jaxp\JAXPValidatorComponent.cs'
edit(P, [
    (anon_block(P, 'validator.ErrorHandler = new ErrorHandlerProxy() {'),
     'validator.ErrorHandler = new ErrorHandlerProxyImpl(this);'),
    (anon_block(P, 'validator.ResourceResolver = new LSResourceResolver() {'),
     'validator.ResourceResolver = new ResourceResolver(this);'),
    (anon_block(P, 'private static readonly TypeInfoProvider noInfoProvider = new TypeInfoProvider() {'),
     '''private static readonly TypeInfoProvider noInfoProvider = new NoInfoProvider();

        /// <summary>PORT: Java anonymous ErrorHandlerProxy (the reporter's handler, else draconian).</summary>
        private sealed class ErrorHandlerProxyImpl : ErrorHandlerProxy
        {
            private readonly JAXPValidatorComponent outer;

            internal ErrorHandlerProxyImpl(JAXPValidatorComponent outer)
            {
                this.outer = outer;
            }

            protected internal override XMLErrorHandler ErrorHandler
            {
                get
                {
                    XMLErrorHandler handler = outer.fErrorReporter.ErrorHandler;
                    if(handler!=null)   return handler;
                    return new ErrorHandlerWrapper(DraconianErrorHandler.GetInstance());
                }
            }
        }

        /// <summary>PORT: Java anonymous LSResourceResolver over the XNI entity resolver.</summary>
        private sealed class ResourceResolver : LSResourceResolver
        {
            private readonly JAXPValidatorComponent outer;

            internal ResourceResolver(JAXPValidatorComponent outer)
            {
                this.outer = outer;
            }

            public LSInput ResolveResource(string type,string ns, string publicId, string systemId, string baseUri) {
                if(outer.fEntityResolver==null)   return null;
                try {
                    XMLInputSource @is = outer.fEntityResolver.ResolveEntity(
                        new XMLResourceIdentifierImpl(publicId,systemId,baseUri,null));
                    if(@is==null)    return null;

                    LSInput di = new DOMInputImpl();
                    di.BaseURI = @is.BaseSystemId;
                    di.ByteStream = @is.ByteStream;
                    di.CharacterStream = @is.CharacterStream;
                    di.Encoding = @is.Encoding;
                    di.PublicId = @is.PublicId;
                    di.SystemId = @is.SystemId;

                    return di;
                } catch( IOException e ) {
                    // erors thrown by the callback is not supposed to be
                    // reported to users.
                    throw new XNIException(e);
                }
            }
        }

        /// <summary>PORT: Java anonymous <see cref="TypeInfoProvider"/> that returns no info.</summary>
        private sealed class NoInfoProvider : TypeInfoProvider
        {
            public override TypeInfo ElementTypeInfo
            {
                get { return null; }
            }
            public override TypeInfo GetAttributeTypeInfo(int index) {
                return null;
            }
            public TypeInfo GetAttributeTypeInfo(string attributeQName) {
                return null;
            }
            public TypeInfo GetAttributeTypeInfo(string attributeUri, string attributeLocalName) {
                return null;
            }
            public override bool IsIdAttribute(int index) {
                return false;
            }
            public override bool IsSpecified(int index) {
                return false;
            }
        }'''),
])

# --- StAXEventResultBuilder: empty iterator ----------------------------------------------------
P = R + r'Jaxp\Validation\StAXEventResultBuilder.cs'
edit(P, [(anon_block(P, 'private static readonly Iterator EMPTY_COLLECTION_ITERATOR = new Iterator () {'),
          '''private static readonly Iterator EMPTY_COLLECTION_ITERATOR = new EmptyIterator();

        /// <summary>PORT: Java anonymous Iterator over nothing.</summary>
        private sealed class EmptyIterator : Iterator
        {
            public bool HasNext() {
                return false;
            }
            public object Next() {
                throw new InvalidOperationException();
            }
            public void Remove() {
                throw new NotSupportedException();
            }
        }''')])

# --- DefaultNamespaceContext: two single-prefix iterators --------------------------------------
P = R + r'Stax\DefaultNamespaceContext.cs'


def nth_block(path, head, n):
    """The n-th (0-based) anonymous class 'head ... };' in path."""
    s = read(path)
    pos = -1
    for _ in range(n + 1):
        pos = s.index(head, pos + 1)
    j = pos + len(head) - 1
    depth, k = 0, j
    while True:
        if s[k] == '{':
            depth += 1
        elif s[k] == '}':
            depth -= 1
            if depth == 0:
                break
        k += 1
    assert s[k + 1] == ';'
    return s[pos:k + 2]


b1 = nth_block(P, 'return new Iterator() {', 0)
b2 = nth_block(P, 'return new Iterator() {', 1)
assert 'XMLConstants.XML_NS_PREFIX' in b1 and 'XMLConstants.XMLNS_ATTRIBUTE' in b2
edit(P, [
    (b1, 'return new SinglePrefixIterator(XMLConstants.XML_NS_PREFIX);'),
    (b2, 'return new SinglePrefixIterator(XMLConstants.XMLNS_ATTRIBUTE);'),
    ('''        // getPrefixes(String)
    }
}''', '''        // getPrefixes(String)

        /// <summary>PORT: Java's two anonymous Iterators returning one fixed prefix.</summary>
        private sealed class SinglePrefixIterator : Iterator
        {
            private readonly string prefix;
            bool more = true;

            internal SinglePrefixIterator(string prefix)
            {
                this.prefix = prefix;
            }

            public bool HasNext() {
                return more;
            }
            public object Next() {
                if (!HasNext()) {
                    throw new InvalidOperationException();
                }
                more = false;
                return prefix;
            }
            public void Remove() {
                throw new NotSupportedException();
            }
        }
    }
}'''),
])

# --- StartElementImpl: QName comparator --------------------------------------------------------
P = R + r'Stax\Events\StartElementImpl.cs'
edit(P, [(anon_block(P, 'private static readonly Comparator QNAME_COMPARATOR = new Comparator() {'),
          '''private static readonly Comparator QNAME_COMPARATOR = new QNameComparator();

        /// <summary>PORT: Java anonymous Comparator ordering QNames by their string form.</summary>
        private sealed class QNameComparator : Comparator
        {
            public int Compare(object o1, object o2) {
                if (o1.Equals(o2)) {
                    return 0;
                }
                QName name1 = (QName) o1;
                QName name2 = (QName) o2;
                return name1.ToString().CompareToOrdinal(name2.ToString());
            }
        }''')])
