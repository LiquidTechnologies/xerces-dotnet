"""xs samples hand fixes (exact before/after against converter output)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

S = os.path.join(REPO, 'samples', 'LiquidTechnologies.Samples') + os.sep

# Java string concatenation prints a null namespace as "null" (no target namespace)
edit(S + r'Xs\QueryXS.cs', [
    ('Console.Out.WriteLine("{" + item.Namespace + "}" + item.Name);',
     'Console.Out.WriteLine("{" + JavaString.ValueOf(item.Namespace) + "}" + item.Name); // PORT: Java prints null as "null"',
     'all'),
])

# xs.XSSerializer (XSD 1.1 branch): Java passes System.out as the LSOutput byte stream
edit(S + r'Xs\XSSerializer.cs', [
    ('output.ByteStream = Console.Out;',
     'output.ByteStream = JavaSystem.Out; // PORT: Java passes System.out as the OutputStream'),
])
