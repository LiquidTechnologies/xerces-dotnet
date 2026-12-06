"""XML Schema 1.1 hand fixes (3): Java behaviour the converter output does not keep (Phase 4).

OverrideTransformationManager: Java HashMap allows the null key. The override transformation puts a
null schema root (a schema document that could not be read, e.g. Jira 1578 test 4) and looks up a
null system id; the converter's Hashtable throws ArgumentNullException there, so both maps become
Compat JavaNullKeyHashtable (as xpath2 phaseD/xD_nullkeys.py).
"""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

edit(R + 'Impl/Xs/Traversers/OverrideTransformationManager.cs', [
    ('private readonly Hashtable fSystemId2ContextMap = new Hashtable();',
     'private readonly Hashtable fSystemId2ContextMap = new JavaNullKeyHashtable();'),
    ('private readonly Hashtable fSchema2StateMap = new Hashtable();',
     'private readonly Hashtable fSchema2StateMap = new JavaNullKeyHashtable();'),
])
