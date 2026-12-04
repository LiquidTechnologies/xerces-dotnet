"""Phase 5 hand fixes found in Phase 11 (W3C XSTS conformance comparison)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# ComplexTypeRecoverableError(): Java's getMessage() is null for the no-arg constructor and
# handleComplexTypeError then reports nothing (the error was already reported). .NET's
# Exception.Message is never null ("Exception of type ... was thrown."), which was used as a
# message key: MissingResourceException (XSTS xsd017.e, addB030, groupB016, ...). Keep the key.
edit(R + r'Impl\Xs\Traversers\XSDComplexTypeTraverser.cs', [
    ('''            internal Element errorElem = null;
''',
     '''            internal Element errorElem = null;

            // PORT: Java's getMessage() is null after the no-arg constructor; .NET's Message is not.
            internal string msgKey = null;
'''),
    ('''            internal ComplexTypeRecoverableError(string msgKey, object[] args, Element e) : base(msgKey)
            {
''',
     '''            internal ComplexTypeRecoverableError(string msgKey, object[] args, Element e) : base(msgKey)
            {
                this.msgKey = msgKey;
'''),
    ('''                HandleComplexTypeError(e.Message, e.errorSubstText,''',
     '''                HandleComplexTypeError(e.msgKey, e.errorSubstText,'''),
])

# ListData.toString(): the items' Java toString() ("true", not C#'s "True"); a list of booleans
# as a value constraint compared wrongly (XSTS stE091.v: cvc-elt.5.2.2.2.2).
edit(R + r'Impl\Dv\Xs\ListDV.cs', [
    ('''                        buf.Append(data[0].ToString());''',
     '''                        buf.Append(LiquidTechnologies.Xerces.Compat.JavaString.ValueOf(data[0]));'''),
    ('''                        buf.Append(data[i].ToString());''',
     '''                        buf.Append(LiquidTechnologies.Xerces.Compat.JavaString.ValueOf(data[i]));'''),
])
