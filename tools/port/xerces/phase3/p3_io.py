"""Phase 3 hand fixes: stream code uses unsigned 'byte' (PortingConventions §3.3 / §4.4).

Java byte buffers that are filled from or passed to streams become byte[]. The few places whose
logic depends on Java bytes being signed are rewritten to test the high bit instead.
"""
import os
import re
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep


def sbyte_to_byte(path):
    raw = open(path, encoding='utf-8', newline='').read()
    new = re.sub(r'\bsbyte\b', 'byte', raw)
    if new == raw:
        raise SystemExit('no sbyte in ' + path)
    open(path, 'w', encoding='utf-8', newline='').write(new)


for f in ('ASCIIReader', 'Latin1Reader', 'UCSReader', 'UTF16Reader', 'UTF8Reader'):
    sbyte_to_byte(R + r'Impl\Io\%s.cs' % f)

# ASCIIReader: 'b0 < 0' on a signed byte means "high bit set"
edit(R + r'Impl\Io\ASCIIReader.cs', [
    ('''                int b0 = fBuffer[i];
                if (b0 < 0) {''', '''                int b0 = fBuffer[i];
                // PORT: Java tests 'b0 < 0' on a signed byte; the buffer is unsigned here.
                if (b0 >= 0x80) {'''),
])

# UTF8Reader: 'byte1 >= byte0' (byte0 == 0) on a signed byte means "ASCII"
edit(R + r'Impl\Io\UTF8Reader.cs', [
    ('''            byte byte1;
            byte byte0 = 0;''', '''            byte byte1;
            // PORT: Java compares the signed byte with 0 ('byte1 >= byte0'); the buffer is unsigned here.'''),
    ('if (byte1 >= byte0) {', 'if (byte1 < 0x80) {', 'all'),
])

# XMLEntityManager: the stream buffers become byte[]; getUserDir keeps its signed byte
p = R + r'Impl\XMLEntityManager.cs'
sbyte_to_byte(p)
edit(p, [
    ('''                byte[] bytes = null;
                byte b;
                try {
                    bytes = userDir.Substring(i).GetBytes("UTF-8");''', '''                byte[] bytes = null;
                sbyte b;
                try {
                    bytes = Encoding.UTF8.GetBytes(userDir.Substring(i));'''),
    ('''                for (i = 0; i < len; i++) {
                    b = bytes[i];''', '''                for (i = 0; i < len; i++) {
                    // PORT: Java byte arrays are signed; the escaping below relies on that.
                    b = unchecked((sbyte)bytes[i]);'''),
])
