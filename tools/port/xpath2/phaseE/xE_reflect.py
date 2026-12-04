"""Class.getMethod(name, types) -> Compat Type.GetJavaMethod (Java method name -> C# name; throws
MissingMethodException as Java throws NoSuchMethodException). PortingConventions 4.6."""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'XPath2', 'Processor', 'Internal', 'Functions') + os.sep

edit(R + 'FsEq.cs', [
    ('type.GetMethod(mname, margsdef)', 'type.GetJavaMethod(mname, margsdef)', 'all'),
])
edit(R + 'FsPlus.cs', [
    ('type.GetMethod(mname, margsdef)', 'type.GetJavaMethod(mname, margsdef)'),
])
