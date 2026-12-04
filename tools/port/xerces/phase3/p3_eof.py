"""Phase 3 hand fixes: end of input on bulk reads. .NET Stream/TextReader bulk reads return 0 at end of input
where Java returns -1 (PortingConventions: Xerces readers follow the .NET contract). Single-byte ReadByte()
still returns -1, so only the bulk-read call sites change."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep
NOTE = '// PORT: .NET read returns 0 at end of input (Java: -1)'

# XMLEntityScanner.load: Java's 0 ("nothing read yet") cannot happen for a .NET reader with length > 0
edit(R + r'Impl\XMLEntityScanner.cs', [
    ('''            if (count != -1) {
                if (count != 0) {''',
     '''            if (count > 0 || length == 0) { %s
                if (count != 0) {''' % NOTE),
])

edit(R + r'Impl\Io\UCSReader.cs', [
    ('if (count == -1) return 0; // PORT: .NET signals end of input with 0 (Java: -1)',
     'if (count <= 0) return 0; ' + NOTE),
])

edit(R + r'Impl\Io\UTF16Reader.cs', [
    ('''            if (byteCount == -1) {
                return 0; // PORT: .NET signals end of input with 0 (Java: -1)''',
     '''            if (byteCount <= 0) { %s
                return 0;''' % NOTE),
])

edit(R + r'Impl\Io\UTF8Reader.cs', [
    ('''                if (count == -1) {
                    return surrogateOffset == 0 ? -1 : surrogateOffset;''',
     '''                if (count <= 0) { %s
                    return surrogateOffset;''' % NOTE),
])
