"""xni samples hand fixes (exact before/after against converter output)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

S = os.path.join(REPO, 'samples', 'LiquidTechnologies.Samples') + os.sep

edit(S + r'Xni\Writer.cs', [
    # the xni samples' own ObjectFactory copy is not ported: load the configuration by Java class name
    ('''parserConfig = (XMLParserConfiguration)ObjectFactory.NewInstance(parserName,
                                ObjectFactory.FindClassLoader(), true);''',
     '''parserConfig = (XMLParserConfiguration)JavaClass.NewInstance(JavaClass.ForName(parserName)); // PORT: Java ObjectFactory.newInstance'''),
    ('''parserConfig = (XMLParserConfiguration)ObjectFactory.NewInstance(DEFAULT_PARSER_CONFIG,
                            ObjectFactory.FindClassLoader(), true);''',
     '''parserConfig = (XMLParserConfiguration)JavaClass.NewInstance(JavaClass.ForName(DEFAULT_PARSER_CONFIG)); // PORT: Java ObjectFactory.newInstance'''),
    # System.out passed as an OutputStream
    ('''writer.SetOutput(Console.Out, "UTF8");''',
     '''writer.SetOutput(JavaSystem.Out, "UTF8"); // PORT: Java passes System.out as the OutputStream'''),
])
