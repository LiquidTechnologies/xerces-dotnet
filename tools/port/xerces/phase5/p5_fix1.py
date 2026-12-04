"""Phase 5 hand fixes (types the converter cannot infer). Edits target the converter output."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# DocumentImpl: Java declares the iterator/range lists and queues raw (their generic types are only
# in the Javadoc); C# needs the generic types for Reference<T>.Get() and the typed iterators.
edit(R + r'Dom\DocumentImpl.cs', [
    ('protected internal IList iterators;',
     'protected internal List<Reference<NodeIterator>> iterators; // PORT: raw List in Java'),
    ('protected internal ReferenceQueue iteratorReferenceQueue;',
     'protected internal ReferenceQueue<NodeIterator> iteratorReferenceQueue; // PORT: raw ReferenceQueue in Java'),
    ('protected internal IList ranges;',
     'protected internal List<Reference<Range>> ranges; // PORT: raw List in Java'),
    ('protected internal ReferenceQueue rangeReferenceQueue;',
     'protected internal ReferenceQueue<Range> rangeReferenceQueue; // PORT: raw ReferenceQueue in Java'),
    ('private void RemoveStaleReferences<T>(ReferenceQueue<T> queue, List<Reference<T>> list)',
     'private void RemoveStaleReferences<T>(ReferenceQueue<T> queue, List<Reference<T>> list) where T : class'),
    ('Reference<?> @ref = queue.Poll();', 'Reference<T> @ref = queue.Poll();'),
])

# AbstractDOMParser: the nested exception class Abort collides with abort() (LSParser.abort(), which
# keeps its name): the class becomes AbortException.
P = R + r'Parsers\AbstractDOMParser.cs'
edit(P, [
    ('internal sealed class Abort : Exception',
     '// PORT: Java class Abort; renamed because abort() (LSParser.abort) is a member of this class.\n        internal sealed class AbortException : Exception'),
    ('internal static readonly Abort INSTANCE = new Abort();', 'internal static readonly AbortException INSTANCE = new AbortException();'),
    ('private Abort()', 'private AbortException()'),
    ('Abort.INSTANCE', 'AbortException.INSTANCE', 'all'),
])
edit(R + r'Parsers\DOMParserImpl.cs', [('Abort.INSTANCE', 'AbortException.INSTANCE', 'all')])

# DOMStringListImpl / DOMImplementationListImpl: Java has (ArrayList) and (Vector) constructors, both
# raw, assigned to a typed List. Vector maps to ArrayList, so C# keeps one raw constructor (copying
# into the typed list) and adds a typed one that shares the list as Java's (ArrayList) one does.
for f, cls, field, t, what in ((r'Dom\DOMStringListImpl.cs', 'DOMStringListImpl', 'fStrings', 'string', 'String values'),
                               (r'Dom\DOMImplementationListImpl.cs', 'DOMImplementationListImpl', 'fImplementations', 'DOMImplementation', 'DOMImplementation')):
    vec_doc = 'Vector of %s' % what
    arr_doc = 'ArrayList of %s' % what
    import re as _re
    s = open(R + f, encoding='utf-8-sig').read().replace('\r\n', '\n')
    old_arr = _re.search(r'        /// <summary>[^\n]*%s</summary>\n        public %s\(((?:ArrayList|IList) @params)\)\n        \{\n            %s = @params;\n        \}\n' % (_re.escape(arr_doc), cls, field), s).group(0)
    old_vec = _re.search(r'\n        /// <summary>[^\n]*%s</summary>\n        public %s\(((?:ArrayList|IList) @params)\)\n        \{\n            %s = new\(@params\);\n        \}\n' % (_re.escape(vec_doc), cls, field), s).group(0)
    edit(R + f, [
        (old_arr, '''        /// <summary>Construct from a list of %(what)s (shared, as in Java).</summary>
        public %(cls)s(List<%(t)s> @params)
        {
            %(field)s = @params;
        }
''' % locals()),
        (old_vec, '''
        /// <summary>Construct from a raw ArrayList or Vector of %(what)s.</summary>
        /// <remarks>PORT: Java's (ArrayList) and (Vector) constructors both take a raw list; Vector maps
        /// to ArrayList, so one constructor copies the raw list into the typed list.</remarks>
        public %(cls)s(IList @params)
        {
            %(field)s = new List<%(t)s>();
            foreach (object o in @params) {
                %(field)s.Add((%(t)s) o);
            }
        }
''' % locals()),
    ])

# DOMUtil: Java sets the cause of DOMException/LSException through reflection on
# Throwable.initCause (J2SE 1.3 compatibility); .NET sets it at construction (Apis constructors
# with a cause), so the ThrowableMethods holder is not needed.
P = R + r'Util\DOMUtil.cs'
s = open(P, encoding='utf-8-sig').read().replace('\r\n', '\n')
a = s.index('        /// <summary>Creates a DOMException.')
b = s.index('        /// <summary>Holder of methods from java.lang.Throwable.</summary>')
end = s.rindex('    }\n}')
edit(P, [(s[a:end], '''        /// <summary>Creates a DOMException. On J2SE 1.4 and above the cause for the exception will be set.</summary>
        /// <remarks>PORT: Java calls Throwable.initCause through reflection; the cause is passed to the constructor.</remarks>
        public static DOMException CreateDOMException(short code, Exception cause)
        {
            return new DOMException(code, cause != null ? cause.Message : null, cause);
        }

        /// <summary>Creates an LSException. On J2SE 1.4 and above the cause for the exception will be set.</summary>
        /// <remarks>PORT: Java calls Throwable.initCause through reflection; the cause is passed to the constructor.</remarks>
        public static LSException CreateLSException(short code, Exception cause)
        {
            return new LSException(code, cause != null ? cause.Message : null, cause);
        }
''')])
