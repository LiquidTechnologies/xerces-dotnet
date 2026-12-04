"""Samples hand fixes."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

S = os.path.join(REPO, 'samples', 'LiquidTechnologies.Samples') + os.sep

edit(S + r'Sax\Writer.cs', [
    # (the alias for Java's single-type import sax.helpers.AttributesImpl is emitted by the converter
    # since phase5/patch_alias.py)
    # System.out passed as an OutputStream
    ('''writer.SetOutput(Console.Out, "UTF8");''',
     '''writer.SetOutput(JavaSystem.Out, "UTF8"); // PORT: Java passes System.out as the OutputStream'''),
])
