"""Phase 3 hand fixes found in Phase 11 (W3C XML conformance comparison)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# checkIDRefID(): the validators report each IDREF without an ID in the order of the returned
# iterator (xmlconf ibm56i10 in validating mode). Since the XML Schema 1.1 merge the Java tables are
# a LinkedHashMap and a LinkedHashSet (insertion order), which the converter has no rule for:
# OrderedDictionary (insertion order), with the missing IDs as its keys.
edit(R + r'Impl\Validation\ValidationState.cs', [
    ('''        private readonly LinkedHashMap fIdRefTable = new LinkedHashMap();''',
     '''        private readonly System.Collections.Specialized.OrderedDictionary fIdRefTable = new System.Collections.Specialized.OrderedDictionary(); // PORT: Java LinkedHashMap'''),
    ('''            LinkedHashSet missingIDs = null;
            Iterator iter = fIdRefTable.KeySet().ToIterator();''',
     '''            System.Collections.Specialized.OrderedDictionary missingIDs = null; // PORT: a Java LinkedHashSet
            Iterator iter = fIdRefTable.Keys.ToIterator();'''),
    ('''                        missingIDs = new LinkedHashSet();
                    }
                    missingIDs.Add(key);''',
     '''                        missingIDs = new System.Collections.Specialized.OrderedDictionary();
                    }
                    missingIDs[key] = key;'''),
    ('''            return (missingIDs != null) ? missingIDs.ToIterator() : null;''',
     '''            return (missingIDs != null) ? missingIDs.Keys.ToIterator() : null;'''),
    ('''            fIdRefTable.Put(name, fNullValue);''',
     '''            fIdRefTable[name] = fNullValue;'''),
])
