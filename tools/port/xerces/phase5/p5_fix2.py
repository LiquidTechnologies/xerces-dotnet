"""Phase 5 hand fixes: Java reflection used for old JDK / DOM level compatibility, and Java
class-path I/O. In .NET the Apis interfaces have the DOM Level 3 members, so the reflective
fallbacks become direct calls. Edits target the converter output."""
import re
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

X = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces') + os.sep
R = X + 'Xerces\\'


def read(path):
    return open(path, encoding='utf-8-sig').read().replace('\r\n', '\n')


def span(path, start, end):
    """The text of path from start up to and including end (end searched after start)."""
    s = read(path)
    if s.count(start) != 1:
        raise SystemExit('%s: start found %d times: %s' % (path, s.count(start), start[:60]))
    a = s.index(start)
    b = s.index(end, a) + len(end)
    return s[a:b]


def remove_class(path, header, last):
    """Remove the nested class starting at line 'header' (with the /// lines above it) through
    the text 'last' that ends it."""
    s = read(path)
    old = span(path, header, last)
    a = s.index(old)
    lines = s[:a].split('\n')
    # lines[-1] is the text before header on its line ('' when header starts the line)
    k = len(lines) - 1
    while k > 0 and lines[k - 1].strip().startswith('///'):
        k -= 1
    doc = ''.join(l + '\n' for l in lines[k:-1])
    edit(path, [('\n' + doc + old, '')])


# --- DOMSerializerImpl ------------------------------------------------------------------------
P = X + r'Xml\Serialize\DOMSerializerImpl.cs'
old = span(P, '                System.Reflection.MethodInfo versionChanged;\n', '''                    //ignore the exception
                }
''')
edit(P, [(old, '''                // PORT: Java looks up a method named "isXMLVersionChanged()" (parentheses included) by
                // reflection; no such method exists, so the lookup always fails and verifyNames stays true.
                bool verifyNames = true;
''')])
for name, prop in (('_getXmlVersion', 'XmlVersion'), ('_getInputEncoding', 'InputEncoding'), ('_getXmlEncoding', 'XmlEncoding')):
    old = span(P, '        private string %s(Node node)\n' % name, '''            return null;
        }
''')
    edit(P, [(old, '''        private string %s(Node node)
        {
            Document doc = (node.NodeType == NodeConstants.DOCUMENT_NODE) ?
                    (Document) node : node.OwnerDocument;
            // PORT: Java calls Document.get%s() by reflection (DOM Level 2 documents lack it).
            if (doc != null) {
                return doc.%s;
            }
            return null;
        }
''' % (name, prop, prop))])
remove_class(P, '        internal class DocumentMethods\n', '''                    fgDocumentMethodsAvailable = false;
                }
            }
        }
''')

# --- BaseMarkupSerializer: DOM Level 1 DocumentType fallback (PortingConventions: NoSuchMethodError catch removed)
P = X + r'Xml\Serialize\BaseMarkupSerializer.cs'
old = span(P, '                // DOM Level 2 (or higher)\n                try {\n', '''                    _docTypeSystemId = docTypeSystemId;
                    EndDTD();
                }
''')
body = old.split('                try {\n', 1)[1]
body = body[:body.index('                }\n                // DOM Level 1')]
body = '\n'.join(l[4:] if l.startswith('    ') else l for l in body.split('\n'))
edit(P, [(old, '''                // DOM Level 2 (or higher)
                // PORT: the DOM Level 1 fallback (catch NoSuchMethodError, reflection) is not ported.
''' + body)])

# --- EncodingInfo: java.nio.charset / sun.io.CharToByteConverter by reflection -> JavaCharsetEncoder
P = X + r'Xml\Serialize\EncodingInfo.cs'
s = read(P)
edit(P, [
    ('''        // An array to hold the argument for a method of Charset, CharsetEncoder or CharToByteConverter.
        private object[] fArgsForMethod = null;

''', ''),
    ('''        // The CharsetEncoder with which we test unusual characters.
        internal object fCharsetEncoder = null;
''', '''        // The CharsetEncoder with which we test unusual characters.
        // PORT: Java finds java.nio.charset.CharsetEncoder (or sun.io.CharToByteConverter) by
        // reflection; the port uses Compat JavaCharsetEncoder.
        internal JavaCharsetEncoder fCharsetEncoder = null;
'''),
    ('''        // The CharToByteConverter with which we test unusual characters.
        internal object fCharToByteConverter = null;

        // Is the converter null because it can't be instantiated
        // for some reason (perhaps we're running with insufficient authority as
        // an applet?
        internal bool fHaveTriedCToB = false;

''', ''),
])
old = span(P, '        private bool IsPrintable0(char ch)\n', '''                fHaveTriedCToB = false;
                return false;
            }
        }
''')
edit(P, [(old, '''        private bool IsPrintable0(char ch)
        {
            // Attempt to get a CharsetEncoder for this encoding.
            if (fCharsetEncoder == null && !fHaveTriedCharsetEncoder) {
                try {
                    fCharsetEncoder = JavaCharsetEncoder.ForName(javaName);
                }
                catch (Exception) {
                    // don't try it again...
                    fHaveTriedCharsetEncoder = true;
                }
            }
            // Attempt to use the CharsetEncoder to determine whether the character is printable.
            if (fCharsetEncoder != null) {
                return fCharsetEncoder.CanEncode(ch);
            }
            return false;
        }
''')])
old = span(P, '            sbyte [] bTest = ', '\n')
edit(P, [(old, '''            // PORT: Java decodes a test string with the charset; looking the charset up performs the same check.
''')])
edit(P, [('            string s = new string(bTest, name);\n', '            JavaCharset.ForName(name);\n')])
remove_class(P, '        internal class CharsetMethods\n', '''                    fgNIOCharsetAvailable = false;
                }
            }
        }
''')
remove_class(P, '        internal class CharToByteConverterMethods\n', '''                    fgConvertersAvailable = false;
                }
            }
        }
''')

# --- CoreDocumentImpl.getFeature("+XPath"): the Xalan XPathEvaluatorImpl is not part of the port
P = R + r'Dom\CoreDocumentImpl.cs'
old = span(P, '''                try {
                    Type xpathClass = ObjectFactory.FindProviderClass(''', '''                } catch (Exception e) {
                    return null;
                }
''')
edit(P, [(old, '''                // PORT: Java loads org.apache.xpath.domapi.XPathEvaluatorImpl (Xalan) by reflection when
                // it is on the class path; there is no .NET implementation, so no evaluator is returned.
                return null;
''')])

# --- XMLSchemaLoader: JAXP schema source given as a java.io.File
P = R + r'Impl\Xs\XMLSchemaLoader.cs'
edit(P, [
    ('string escapedURI = FilePathToURI.Filepath2URI(file.GetAbsolutePath());',
     'string escapedURI = FilePathToURI.Filepath2URI(file.FullName);'),
    ('@is = new JavaBufferedInputStream(new FileInputStream(file));',
     '@is = new JavaBufferedInputStream(file.OpenRead()); // PORT: Java FileInputStream'),
])

# --- HTMLdtd: HTMLEntities.res from the class path -> embedded resource
P = X + r'Xml\Serialize\HTMLdtd.cs'
edit(P, [
    ('            BufferedReader  reader = null;\n', '            TextReader      reader = null;\n'),
    ('@is = typeof(HTMLdtd).GetResourceAsStream( ENTITIES_RESOURCE );',
     '// PORT: Java Class.getResourceAsStream (relative to org.apache.xml.serialize) -> embedded resource\n'
     '                @is = typeof(HTMLdtd).Assembly.GetManifestResourceStream( "org.apache.xml.serialize." + ENTITIES_RESOURCE );'),
    ('reader = new BufferedReader( new InputStreamReader( @is, "ASCII" ) );',
     'reader = JavaCharset.NewInputStreamReader( @is, "ASCII" );'),
])
