"""jaxp samples hand fixes (exact before/after against converter output)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

S = os.path.join(REPO, 'samples', 'LiquidTechnologies.Samples') + os.sep

# InlineSchemaValidator is not ported: it needs javax.xml.xpath (the JDK's XPath engine, out of scope).

edit(S + r'Jaxp\TypeInfoWriter.cs', [
    # System.out passed as an OutputStream
    ('''writer.SetOutput(Console.Out, "UTF8");''',
     '''writer.SetOutput(JavaSystem.Out, "UTF8"); // PORT: Java passes System.out as the OutputStream'''),
])
