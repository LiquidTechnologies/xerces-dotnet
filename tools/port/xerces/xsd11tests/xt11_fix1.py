"""XercesAbstractTestCase: the inner classes Error, FatalError and Warning have the names of the
ErrorHandler methods error/fatalError/warning, which C# PascalCases to the same names (CS0102).
They are renamed ErrorFailure, FatalErrorFailure and WarningFailure, as in the hand-ported
schema/config tests (PortingConventions 6). setUp/tearDown override the JUnit stand-in's."""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

T = os.path.join(REPO, 'tests', 'LiquidTechnologies.Xerces.Tests', 'Xsd11') + os.sep

pairs = []
for name in ('Error', 'FatalError', 'Warning'):
    new = name + 'Failure'
    pairs += [
        ('        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.\n'
         '        internal class %s : XercesFailure' % name,
         '        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.\n'
         '        // PORT: %s in Java; renamed, as C# gives the method %s the same name.\n'
         '        internal class %s : XercesFailure' % (name, name, new)),
        ('            public %s(XercesAbstractTestCase outer, ' % name,
         '            public %s(XercesAbstractTestCase outer, ' % new),
        ('.Add(new %s(this, ' % name, '.Add(new %s(this, ' % new),
        ('if (failureInstance is %s) {' % name, 'if (failureInstance is %s) {' % new),
        ('((%s) failureInstance)' % name, '((%s) failureInstance)' % new),
    ]
# setUp/tearDown override the JUnit stand-in's (the converter does not index it)
pairs += [
    ('        protected internal virtual void SetUp()', '        protected internal override void SetUp()'),
    ('        protected internal virtual void TearDown()', '        protected internal override void TearDown()'),
]
edit(T + 'XercesAbstractTestCase.cs', pairs)

# java.io.FileInputStream, named in full and split over two lines (the converter maps no FileInputStream)
edit(T + 'JiraBugsTests.cs', [
('''                v.Validate(new SAXSource(new InputSource(new
                                                   FileInputStream(xmlfile))));''',
'''                // PORT: new java.io.FileInputStream(xmlfile)
                v.Validate(new SAXSource(new InputSource(File.OpenRead(xmlfile))));'''),
])
