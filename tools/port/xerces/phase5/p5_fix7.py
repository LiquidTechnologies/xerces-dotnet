"""Phase 5 hand fixes found in XSD 1.1 Phase 5 (W3C XML Schema 1.1 suite comparison).

Java's StringBuilder.append(boolean) and append(Object) with a Boolean write "true"/"false"; .NET's
Append(bool) and Append(object) write "True"/"False". These three places reach validation messages
(ibm identityConstraint s2_2_4ii02/03: "Duplicate key value [true]"; typeAlternatives s3_12ii04:
cos-element-consistent.4 prints the type's isAbstract/hasTypeId; enumeration facet messages print a
boolean enumeration). Append Compat JavaString.ValueOf, which formats as Java's String.valueOf.
"""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

edit(R + 'Impl/Xs/XSComplexTypeDecl.cs', [
    ('''str.Append(" isAbstract='").Append(Abstract).Append("', ");''',
     '''str.Append(" isAbstract='").Append(JavaString.ValueOf(Abstract)).Append("', ");'''),
    ('''str.Append(" hasTypeId='").Append(ContainsTypeID()).Append("', ");''',
     '''str.Append(" hasTypeId='").Append(JavaString.ValueOf(ContainsTypeID())).Append("', ");'''),
])

edit(R + 'Impl/Xs/XMLSchemaValidator.cs', [
    ('''                    fTempBuffer.Append(values[i]);''',
     '''                    fTempBuffer.Append(JavaString.ValueOf(values[i]));'''),
    ('''                    str.Append(values[start + i]);''',
     '''                    str.Append(JavaString.ValueOf(values[start + i]));'''),
])

edit(R + 'Impl/Dv/Xs/XSSimpleTypeDecl.cs', [
    ('''                sb.Append(fEnumeration[i].actualValue);''',
     '''                sb.Append(JavaString.ValueOf(fEnumeration[i].actualValue));'''),
])
