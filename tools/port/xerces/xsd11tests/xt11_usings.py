"""Inside namespace LiquidTechnologies.Xerces.Tests.Xsd11 the simple name Schema finds the test
project's namespace LiquidTechnologies.Xerces.Tests.Schema (the hand-ported schema tests) before the
using directives, so javax.xml.validation.Schema gets an alias in the namespace, as in the hand-ported
schema/config tests."""
import os
import re
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402

T = os.path.join(REPO, 'tests', 'LiquidTechnologies.Xerces.Tests', 'Xsd11')
NS = 'namespace LiquidTechnologies.Xerces.Tests.Xsd11\n{\n'
ALIAS = '    using Schema = LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation.Schema;\n\n'
USES = re.compile(r'\bSchema\s+\w+\s*=')
count = 0
for name in sorted(os.listdir(T)):
    if not name.endswith('.cs'):
        continue
    path = os.path.join(T, name)
    raw = open(path, encoding='utf-8-sig', newline='').read()
    if 'PORT-HANDWRITTEN' in raw:
        continue
    crlf = '\r\n' in raw
    s = raw.replace('\r\n', '\n')
    if 'using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;' not in s or not USES.search(s):
        continue
    if s.count(NS) != 1:
        raise SystemExit('%s: %d matches for the namespace' % (name, s.count(NS)))
    s = s.replace(NS, NS + ALIAS)
    if crlf:
        s = s.replace('\n', '\r\n')
    open(path, 'w', encoding='utf-8', newline='').write(s)
    count += 1
if count == 0:
    raise SystemExit('xt11_usings: no file uses Schema')
print('xt11_usings: %d files' % count)
