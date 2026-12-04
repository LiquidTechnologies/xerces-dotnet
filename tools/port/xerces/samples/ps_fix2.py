"""dom samples hand fixes."""
import re
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

S = os.path.join(REPO, 'samples', 'LiquidTechnologies.Samples') + os.sep


def edit_re(path, pattern, repl, expect, flags=0):
    """Regex replacement; the number of matches must be 'expect'."""
    raw = open(path, encoding='utf-8-sig', newline='').read()
    crlf = '\r\n' in raw
    s = raw.replace('\r\n', '\n')
    s2, n = re.subn(pattern, repl, s, flags=flags)
    if n != expect:
        raise SystemExit('%s: %d matches (expected %d) for %s' % (path, n, expect, pattern))
    if crlf:
        s2 = s2.replace('\n', '\r\n')
    open(path, 'w', encoding='utf-8', newline='').write(s2)
    print('edited', path.split('\\')[-1])


# dom.Writer.getVersion: Java looks up Document.getXmlVersion() by reflection to run on DOM Level 2
# implementations; the Apis Document interface has it (PortingConventions: reflection fallbacks for
# old JDK/DOM levels become direct calls).
edit_re(S + r'Dom\Writer.cs',
        r'string version = null;\n\s*System\.Reflection\.MethodInfo getXMLVersion = null;.*?return version;',
        '// PORT: Java calls getXmlVersion() by reflection (DOM Level 2 fallback); Document has it.\n'
        '            return document.XmlVersion;', 1, re.S)
edit(S + r'Dom\Writer.cs', [
    ('writer.SetOutput(Console.Out, "UTF8");',
     'writer.SetOutput(JavaSystem.Out, "UTF8"); // PORT: Java passes System.out as the OutputStream'),
])

