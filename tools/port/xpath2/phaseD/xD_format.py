"""Java string conversion of bool and double values in the types' string values.

Java "" + b prints true/false and "" + d prints Double.toString(d) (1.0E-4, 1.5); C# string
concatenation prints True/False and the shortest round-trip form (0.0001). Found by
FunctionOracleTest; the call sites are those the scan of PortingConventions §4.6 lists for XPath2.
- XSBoolean.string_value: "" + _value.
- XSDateTime/XSTime.string_value: "0" + sec and ret += sec (fractional seconds).
- XSDuration.string_value: seconds + "S" (the .0 case already goes through Double.toString).
"""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

T = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'XPath2', 'Processor', 'Internal', 'Types') + os.sep

edit(T + 'XSBoolean.cs', [
    ('            return "" + _value;', '            return _value ? "true" : "false";'),
])

SECONDS = ('                if (sec < 10.0)\n'
           '                    ret += "0" + sec;\n'
           '                else\n'
           '                    ret += sec;',
           '                if (sec < 10.0)\n'
           '                    ret += "0" + JavaDouble.ToString(sec);\n'
           '                else\n'
           '                    ret += JavaDouble.ToString(sec);')
edit(T + 'XSDateTime.cs', [SECONDS])
edit(T + 'XSTime.cs', [SECONDS])

edit(T + 'XSDuration.cs', [
    ('                    tret += seconds + "S";', '                    tret += doubStr + "S";'),
])

# Java (int) of a double saturates (INF -> Integer.MAX_VALUE, NaN -> 0); a C# cast does not.
# XSDuration's seconds are INF for xs:dayTimeDuration('P1D') * xs:double('INF').
edit(T + 'XSDuration.cs', [
    ('                int isec = (int) _seconds;', '                int isec = _seconds.ToJavaInt();'),
])

# Java Math.ceil/floor keep the sign of a zero result (fn:ceiling(-0.5e0) is -0); .NET Framework's
# Math.Ceiling returns +0 (Compat JavaMath.Ceil/Floor).
edit(T + 'XSDouble.cs', [
    ('            return new XSDouble(Math.Ceiling(Double_value()));',
     '            return new XSDouble(JavaMath.Ceil(Double_value()));'),
    ('            return new XSDouble(Math.Floor(Double_value()));',
     '            return new XSDouble(JavaMath.Floor(Double_value()));'),
])
edit(T + 'XSFloat.cs', [
    ('            return new XSFloat((float) Math.Ceiling(Float_value()));',
     '            return new XSFloat((float) JavaMath.Ceil(Float_value()));'),
    ('            return new XSFloat((float) Math.Floor(Float_value()));',
     '            return new XSFloat((float) JavaMath.Floor(Float_value()));'),
])
