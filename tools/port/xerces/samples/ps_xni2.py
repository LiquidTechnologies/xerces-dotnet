"""xni samples (Phase 9) hand fixes (exact before/after against converter output)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

S = os.path.join(REPO, 'samples', 'LiquidTechnologies.Samples') + os.sep

# the xni samples' own ObjectFactory copy is not ported: load the configuration by Java class name
FACTORY = [
    ('''parserConfig = (XMLParserConfiguration)ObjectFactory.NewInstance(parserName,
                                ObjectFactory.FindClassLoader(), true);''',
     '''parserConfig = (XMLParserConfiguration)JavaClass.NewInstance(JavaClass.ForName(parserName)); // PORT: Java ObjectFactory.newInstance'''),
    ('''parserConfig = (XMLParserConfiguration)ObjectFactory.NewInstance(DEFAULT_PARSER_CONFIG,
                            ObjectFactory.FindClassLoader(), true);''',
     '''parserConfig = (XMLParserConfiguration)JavaClass.NewInstance(JavaClass.ForName(DEFAULT_PARSER_CONFIG)); // PORT: Java ObjectFactory.newInstance'''),
]
edit(S + r'Xni\Counter.cs', FACTORY + [
    ('System.Gc();', 'GC.Collect(); // PORT: Java System.gc()'),
])
edit(S + r'Xni\DocumentTracer.cs', FACTORY)
edit(S + r'Xni\XMLGrammarBuilder.cs', [
    ('''                    object cl = ObjectFactory.FindClassLoader();
                    parserConfiguration = (XMLParserConfiguration)ObjectFactory.NewInstance(parserName, cl, true);''',
     '''                    parserConfiguration = (XMLParserConfiguration)JavaClass.NewInstance(JavaClass.ForName(parserName)); // PORT: Java ObjectFactory.newInstance'''),
])

edit(S + r'Xni\Parser\AbstractConfiguration.cs', [
    ('stream = new FileInputStream(systemId);',
     'stream = new FileStream(systemId, FileMode.Open, FileAccess.Read); // PORT: Java FileInputStream'),
])

# Java InputStreamReader (platform charset) and BufferedReader: a StreamReader reads lines itself
edit(S + r'Xni\Parser\CSVConfiguration.cs', [
    ('reader = new InputStreamReader(stream);',
     'reader = new StreamReader(stream); // PORT: Java InputStreamReader (platform charset; UTF-8 here)'),
    ('BufferedReader bufferedReader = new BufferedReader(reader);',
     'TextReader bufferedReader = reader; // PORT: Java BufferedReader (TextReader reads lines)'),
])
