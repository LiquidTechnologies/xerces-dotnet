"""Phase 3 hand fixes found in Phase 11 (W3C XML conformance comparison)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# checkIDRefID(): the validators report each IDREF without an ID in the order of the returned
# iterator, which is Java HashMap/HashSet order (xmlconf ibm56i10 in validating mode). Hashtable and
# HashSet order differ from Java's (and .NET Core string hashes vary per process): JavaHashMap,
# with the missing IDs as its keys (a Java HashSet is a HashMap's key set).
edit(R + r'Impl\Validation\ValidationState.cs', [
    ('''        private readonly Hashtable fIdRefTable = new Hashtable();''',
     '''        private readonly Hashtable fIdRefTable = new LiquidTechnologies.Xerces.Compat.JavaHashMap(); // PORT: Java HashMap order'''),
    ('''            HashSet<object> missingIDs = null;''',
     '''            Hashtable missingIDs = null; // PORT: a Java HashSet, in its order'''),
    ('''                        missingIDs = new HashSet<object>();
                    }
                    missingIDs.Add(key);''',
     '''                        missingIDs = new LiquidTechnologies.Xerces.Compat.JavaHashMap();
                    }
                    missingIDs[key] = key;'''),
    ('''            return (missingIDs != null) ? missingIDs.ToIterator() : null;''',
     '''            return (missingIDs != null) ? missingIDs.Keys.ToIterator() : null;'''),
])
