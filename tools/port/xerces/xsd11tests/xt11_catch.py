"""JUnit's AssertionFailedError is a java.lang.Error, so the tests' `catch (Exception ex)` around
their assertions does not catch a failed assertion in Java: the test fails with the assertion's
message. The stand-in AssertionFailedError is a .NET Exception, so every such catch gets a filter
that lets it through, as in Java (otherwise a failed assertion would run the catch block instead,
which may pass)."""
import os
import re
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402

T = os.path.join(REPO, 'tests', 'LiquidTechnologies.Xerces.Tests', 'Xsd11')
CATCH = re.compile(r'catch\s*\(Exception (\w+)\)')
JUNIT = 'using LiquidTechnologies.XPath2.Tests.JUnit;'
total = 0
for name in sorted(os.listdir(T)):
    if not name.endswith('.cs'):
        continue
    path = os.path.join(T, name)
    s = open(path, encoding='utf-8-sig', newline='').read()
    if 'PORT-HANDWRITTEN' in s:
        continue
    s2, n = CATCH.subn(lambda m: '%s when (!(%s is AssertionFailedError))' % (m.group(0), m.group(1)), s)
    if n and JUNIT not in s2:
        # the stand-in's namespace, after the last using directive
        k = s2.index('\nnamespace ')
        k = s2.rindex('using ', 0, k)
        k = s2.index('\n', k) + 1
        nl = '\r\n' if '\r\n' in s2 else '\n'
        s2 = s2[:k] + JUNIT + nl + s2[k:]
    if n:
        open(path, 'w', encoding='utf-8', newline='').write(s2)
        total += n
if total == 0:
    raise SystemExit('xt11_catch: no catch (Exception) found')
print('xt11_catch: %d catch clauses filtered' % total)
