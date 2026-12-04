"""Phase 5 hand fixes found by the ported DOM tests."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# NodeImpl.toString: Java prints a null node value as "null" (dom/DTest testPI checks
# "[#document: null]"); C# concatenation prints it as empty (PortingConventions: String.valueOf).
edit(R + r'Dom\NodeImpl.cs', [
    ('return "["+NodeName+": "+NodeValue+"]";',
     'return "["+NodeName+": "+LiquidTechnologies.Xerces.Compat.JavaString.ValueOf(NodeValue)+"]";'),
])
