"""Phase 4 hand fixes found in Phase 11 (W3C XML conformance comparison)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# The notation checks at the end of the DTD iterate these HashMaps, so their order decides which
# undeclared notation is reported first (xmlconf ibm56i14, ibm56i15, ibm58i02 in validating mode).
# Hashtable's order differs from Java's (and .NET Core string hashes vary per process): JavaHashMap.
edit(R + r'Impl\Dtd\XMLDTDProcessor.cs', [
    ('''        private readonly Hashtable fNDataDeclNotations = new Hashtable();''',
     '''        private readonly Hashtable fNDataDeclNotations = new LiquidTechnologies.Xerces.Compat.JavaHashMap(); // PORT: Java HashMap order'''),
    ('''                    fNotationEnumVals = new Hashtable();''',
     '''                    fNotationEnumVals = new LiquidTechnologies.Xerces.Compat.JavaHashMap(); // PORT: Java HashMap order'''),
])
