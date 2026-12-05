"""XML Schema 1.1 hand fixes (1): declarations the converter does not translate. Edits target the
converter output."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# XS11AllCM: 'int fMinOccurs[], fMaxOccurs[]' (C-style array declarators on two fields).
edit(R + r'Impl\Xs\Models\XS11AllCM.cs', [
    ('''        private readonly int fMinOccurs[],[] fMaxOccurs;''',
     '''        private readonly int[] fMinOccurs, fMaxOccurs;'''),
])

# XS11CMRestriction: two fields declared together keep the Java keyword name and type.
edit(R + r'Impl\Xs\Models\XS11CMRestriction.cs', [
    ('''        private XS11CM base, derived;''',
     '''        private XS11CM @base, derived;'''),
    ('''        private boolean wDD, wDS;''',
     '''        private bool wDD, wDS;'''),
])

# XPath20: the package-private XPathSyntaxTreeNode is the return type of the public
# XPath20Parser.parseExpression() (fix_compile widens such types, but only finds a type in a file
# of its own name; this one is in XPath20.cs).
edit(R + r'Impl\Xpath\XPath20.cs', [
    ('''    internal abstract class XPathSyntaxTreeNode
''',
     '''    public abstract class XPathSyntaxTreeNode // PORT: public in C#: a wider member signature uses it (Java: narrower access).
'''),
])
