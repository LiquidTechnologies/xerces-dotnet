"""Phase 2 hand fixes found in XSD 1.1 Phase 6 (Roslyn scan of float/bool text).

SymbolTable and SoftReferenceSymbolTable: "Illegal Load: " + loadFactor. Java writes the float
with Float.toString ("-1.0"); C# writes it in the current culture without ".0" ("-1", "-0,5").
"""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

for name in ('Util/SymbolTable.cs', 'Util/SoftReferenceSymbolTable.cs'):
    edit(R + name, [
        ('''throw new ArgumentException("Illegal Load: " + loadFactor);''',
         '''throw new ArgumentException("Illegal Load: " + JavaFloat.ToString(loadFactor));'''),
    ])
