"""dom samples (Phase 9) hand fixes (exact before/after against converter output)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

S = os.path.join(REPO, 'samples', 'LiquidTechnologies.Samples') + os.sep

# System.out passed as an OutputStream
edit(S + r'Dom\DOM3.cs', [
    ('dOut.ByteStream = Console.Out;',
     'dOut.ByteStream = JavaSystem.Out; // PORT: Java passes System.out as the OutputStream'),
])

edit(S + r'Dom\DOMAddLines.cs', [
    ('@out = JavaWriters.PrintWriter(JavaWriters.OutputStreamWriter(Console.Out, "UTF8"));',
     '@out = JavaWriters.PrintWriter(JavaWriters.OutputStreamWriter(JavaSystem.Out, "UTF8")); // PORT: Java passes System.out as the OutputStream'),
    # an empty else statement (CS0642)
    ('''            else
               ;// Ignore ignorable white spaces''',
     '''            else {
               // Ignore ignorable white spaces
            }'''),
    # the sample's own print(Node), not PrintWriter.print
    ('domAddExample.Write( doc );', 'domAddExample.Print( doc ); // PORT: the converter took print(Node) for PrintWriter.print'),
])

# Java string concatenation prints a null String as "null" (the document node has no startLine)
edit(S + r'Dom\DOMAddLines.cs', [
    ('@out.WriteLine(  lineRowColumn + ":" + "<?xml version=\\"1.0\\" encoding=\\"UTF-8\\"?>");',
     '@out.WriteLine(  JavaString.ValueOf(lineRowColumn) + ":" + "<?xml version=\\"1.0\\" encoding=\\"UTF-8\\"?>"); // PORT: Java prints null as "null"'),
    ("@out.Write( lineRowColumn + \":\" + '<');",
     "@out.Write( JavaString.ValueOf(lineRowColumn) + \":\" + '<'); // PORT: Java prints null as \"null\""),
])
