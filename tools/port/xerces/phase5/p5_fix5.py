"""Phase 5 hand fixes found in Phase 10 (the XmlReader facade tests)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# ValidatedInfo.stringValue: Java's Boolean.toString() is "true"/"false"; C#'s bool.ToString() is
# "True"/"False", which is not a valid xs:boolean. A schema attribute or element declared with
# default='true' failed to load: the value constraint is re-validated from its string value
# (cvc-datatype-valid.1.2.1: 'True' is not a valid value for 'boolean'). PortingConventions: String.valueOf.
edit(R + r'Impl\Dv\ValidatedInfo.cs', [
    ('                return actualValue.ToString();',
     '                return LiquidTechnologies.Xerces.Compat.JavaString.ValueOf(actualValue);'),
])
