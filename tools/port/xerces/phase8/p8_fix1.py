"""Phase 8 hand fixes (exact before/after against converter output)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# java.util.Properties -> Compat JavaProperties (not a TYPE_MAP entry: 'Properties' is also a
# common property name); FileInputStream -> FileStream (SecuritySupport.GetFileInputStream)
edit(R + r'Parsers\SecureProcessingConfiguration.cs', [
    ('private static Properties jaxpProperties = null;',
     'private static JavaProperties jaxpProperties = null; // PORT: java.util.Properties'),
    ('jaxpProperties = new Properties();', 'jaxpProperties = new JavaProperties();', 'all'),
    ('FileInputStream fis = null;', 'FileStream fis = null;', 'all'),
    # Java rethrows VirtualMachineError and ThreadDeath before ignoring everything else
    ('catch (VirtualMachineError vme) {',
     'catch (OutOfMemoryException vme) { // PORT: Java VirtualMachineError (.NET cannot catch a stack overflow)', 'all'),
    ('catch (ThreadDeath td) {',
     'catch (System.Threading.ThreadAbortException td) { // PORT: Java ThreadDeath', 'all'),
    # InputStreamMonitor/ReaderMonitor are inner classes of ExternalEntityMonitor, itself an inner
    # class: Java finds checkEntitySizeLimits two outer levels up
    ('CheckEntitySizeLimits(size, ', 'outer.outer.CheckEntitySizeLimits(size, ', 'all'),
])

edit(R + r'Xinclude\XIncludeTextReader.cs', [
    # Java byte[] buffers for the BOM and encoding sniffing (the converter maps byte to sbyte)
    ('sbyte[] b4 = new sbyte[4];', 'byte[] b4 = new byte[4];'),
    ('sbyte[] b = new sbyte[3];', 'byte[] b = new byte[3];'),
    ('protected internal virtual string GetEncodingName(sbyte[] b4)',
     'protected internal virtual string GetEncodingName(byte[] b4)'),
    # Java InputStreamReader on a Java charset name; .NET encodings are looked up by IANA name
    ('return new InputStreamReader(stream, javaEncoding);',
     'return JavaCharset.NewInputStreamReader(stream, encoding); // PORT: Java InputStreamReader(stream, javaEncoding)'),
])

edit(R + r'Xinclude\XIncludeHandler.cs', [
    # A child parse that failed is reported (ReportFatalError throws) after the try statement, not
    # in the catch block: .NET runs a catch block on top of the stack of the exception it handles,
    # so a throw from it at every level of a 100-deep include chain overflows the stack.
    ('''                try {
                    fHasIncludeReportedContent = false;
                    fNamespaceContext.PushScope();
''',
     '''                bool childParseFailed = false; // PORT: reported after the try statement (see below)
                try {
                    fHasIncludeReportedContent = false;
                    fNamespaceContext.PushScope();
'''),
    ('''                    fXIncludeLocator.Locator = fDocLocation;
                    if (fErrorReporter != null) {
                        fErrorReporter.SetDocumentLocator(fDocLocation);
                    }
                    ReportFatalError("XMLParseError", new object[] { href });
                }''',
     '''                    fXIncludeLocator.Locator = fDocLocation;
                    if (fErrorReporter != null) {
                        fErrorReporter.SetDocumentLocator(fDocLocation);
                    }
                    // PORT: Java calls ReportFatalError here; .NET runs a catch block on top of the
                    // stack of the exception it handles, so throwing from it at each level of a deep
                    // include chain overflows the stack. The error is reported after the try statement.
                    childParseFailed = true;
                }'''),
    ('''                finally {
                    fNamespaceContext.PopScope();
                }
            }
            else if (parse.Equals(XINCLUDE_PARSE_TEXT)) {''',
     '''                finally {
                    fNamespaceContext.PopScope();
                }
                if (childParseFailed) {
                    ReportFatalError("XMLParseError", new object[] { href });
                }
            }
            else if (parse.Equals(XINCLUDE_PARSE_TEXT)) {'''),
    # C# does not allow return in a finally block: record the failure and return after it
    ('''                XIncludeTextReader textReader = null;

                try {
                    fHasIncludeReportedContent = false;''',
     '''                XIncludeTextReader textReader = null;
                bool closeFailed = false; // PORT: Java returns false from the finally block

                try {
                    fHasIncludeReportedContent = false;'''),
    ('''                            ReportResourceError(
                                "TextResourceError",
                                new object[] { href, e.Message}, e);
                            return false;
                        }
                    }
                }
            }
            else {
                ReportFatalError("InvalidParseValue", new object[] { parse });''',
     '''                            ReportResourceError(
                                "TextResourceError",
                                new object[] { href, e.Message}, e);
                            closeFailed = true;
                        }
                    }
                }
                if (closeFailed) {
                    return false;
                }
            }
            else {
                ReportFatalError("InvalidParseValue", new object[] { parse });'''),
])

edit(R + r'Xinclude\XIncludeTextReader.cs', [
    # bulk read: .NET returns 0 at the end of input (Java: -1); the request is never empty
    ('            while (readSize != -1) {',
     '            while (readSize > 0) { // PORT: .NET read returns 0 at end of input (Java: -1)'),
])
