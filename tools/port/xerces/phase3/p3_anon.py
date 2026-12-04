"""Phase 3 hand fixes: Java anonymous classes (C# has none). Edits target the converter output."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# XMLEntityScanner: anonymous EOFException whose fillInStackTrace() is a no-op (performance only)
edit(R + r'Impl\XMLEntityScanner.cs', [
    ('''        private static readonly EndOfStreamException END_OF_DOCUMENT_ENTITY = new EndOfStreamException() {
        private static long serialVersionUID = 980337771224675268L;
        public Exception FillInStackTrace() {
            return this;
        }
    };''',
     '''        // PORT: Java uses an anonymous EOFException with a no-op fillInStackTrace() (it is thrown
        // for every document end); .NET exceptions cannot opt out of stack traces.
        private static readonly EndOfStreamException END_OF_DOCUMENT_ENTITY = new EndOfStreamException();'''),
])

# XMLEntityManager: PrivilegedAction for "user.dir" -> read the property directly (§4.5)
edit(R + r'Impl\XMLEntityManager.cs', [
    ('''        private static PrivilegedAction GET_USER_DIR_SYSTEM_PROPERTY = new PrivilegedAction() {
        public object Run() {
            return JavaSystem.GetProperty("user.dir");
        }
    };

''', ''),
    ('userDir = (string) AccessController.DoPrivileged(GET_USER_DIR_SYSTEM_PROPERTY);',
     '// PORT: Java reads this in AccessController.doPrivileged (no security manager in .NET).\n                userDir = JavaSystem.GetProperty("user.dir");'),
])
