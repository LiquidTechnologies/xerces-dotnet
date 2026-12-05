"""Java HashMap null keys (Phase G).

DefaultStaticContext keys its function libraries by namespace URI and its namespaces by prefix,
and Java's HashMap allows the null key ("allow null keys: null namespace"): a QName with no
namespace or no prefix looks itself up under null. The converter's Hashtable throws
ArgumentNullException there, so these two maps become Compat JavaNullKeyHashtable.
"""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'XPath2', 'Processor', 'Internal') + os.sep

edit(R + 'DefaultStaticContext.cs', [
    ('_functions = new Hashtable(20); // allow null keys: null namespace',
     '_functions = new JavaNullKeyHashtable(20); // allow null keys: null namespace'),
    ('_namespaces = new Hashtable(20); // ditto',
     '_namespaces = new JavaNullKeyHashtable(20); // ditto'),
])
