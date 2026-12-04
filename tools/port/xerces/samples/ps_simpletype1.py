"""simpletype samples hand fixes (exact before/after against converter output)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

S = os.path.join(REPO, 'samples', 'LiquidTechnologies.Samples') + os.sep

edit(S + r'Simpletype\SimpleTypeUsage.cs', [
    ('using LiquidTechnologies.Xerces.Impl.Dv;\n',
     'using LiquidTechnologies.Xerces.Compat;\nusing LiquidTechnologies.Xerces.Impl.Dv;\n'),
    # getValidationContext() stays a method (the property would collide with the type
    # ValidationContext), but the converter wrote the call as the property
    ('ValidationContext validationState = ValidationContext;',
     'ValidationContext validationState = GetValidationContext();'),
    # Java string concatenation prints a null name or namespace as "null" (anySimpleType's base
    # is the anonymous complex ur-type)
    ('Console.Error.WriteLine("\'target namespace\' \\t\\t: " + targetNameSpace  );',
     'Console.Error.WriteLine("\'target namespace\' \\t\\t: " + JavaString.ValueOf(targetNameSpace)  ); // PORT: Java prints null as "null"'),
    ('( baseType != null ? baseType.Name : "null" )',
     '( baseType != null ? JavaString.ValueOf(baseType.Name) : "null" ) /* PORT: Java prints null as "null" */'),
    ('( baseType != null ? baseType.Namespace : "null" )',
     '( baseType != null ? JavaString.ValueOf(baseType.Namespace) : "null" ) /* PORT: Java prints null as "null" */'),
])
