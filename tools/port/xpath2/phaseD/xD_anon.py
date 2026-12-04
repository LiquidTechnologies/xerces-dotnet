"""Java anonymous classes -> private nested classes (PortingConventions 3.1)."""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'XPath2', 'Processor') + os.sep
END = '''    }
}
'''

edit(R + r'Functions\XSCtrLibrary.cs', [
('''            Add_abstract_type("anyAtomicType", new AnyAtomicType() {
                public string String_type() {
                    return null;
                }
                public string String_value() {
                    return null;
                }
            });
''', '''            Add_abstract_type("anyAtomicType", new AnyAtomicTypeStandIn());
'''),
(END, '''
        // PORT: Java anonymous AnyAtomicType in the constructor (the abstract xs:anyAtomicType entry).
        private sealed class AnyAtomicTypeStandIn : AnyAtomicType
        {
            public override string String_type()
            {
                return null;
            }

            public override string String_value()
            {
                return null;
            }
        }
''' + END),
])

THROWING_HANDLER = '''
        // PORT: Java anonymous ErrorHandler in load(): every SAX error and warning is thrown.
        private sealed class ThrowingErrorHandler : ErrorHandler
        {
            public void FatalError(SAXParseException e)
            {
                throw e;
            }

            public void Error(SAXParseException e)
            {
                throw e;
            }

            public void Warning(SAXParseException e)
            {
                throw e; // XXX
            }
        }
'''

edit(R + 'DOMBuilder.cs', [
('''                builder.ErrorHandler = new ErrorHandler() {
                    public void FatalError(SAXParseException e) throws SAXException {
                        throw e;
                    }

                    public void Error(SAXParseException e) throws SAXParseException {
                        throw e;
                    }

                    public void Warning(SAXParseException e)
                            throws SAXParseException {
                        throw e; // XXX
                    }
                };
''', '''                builder.ErrorHandler = new ThrowingErrorHandler();
'''),
(END, THROWING_HANDLER + END),
])

edit(R + 'XercesLoader.cs', [
('''                    builder.ErrorHandler = new ErrorHandler() {
                        public void FatalError(SAXParseException e)
                                throws SAXException {
                            throw e;
                        }

                        public void Error(SAXParseException e)
                                throws SAXParseException {
                            throw e;
                        }

                        public void Warning(SAXParseException e)
                                throws SAXParseException {
                            throw e; // XXX
                        }
                    };
''', '''                    builder.ErrorHandler = new ThrowingErrorHandler();
'''),
(END, THROWING_HANDLER + END),
])

edit(R + r'Internal\Types\NodeType.cs', [
('''        public static readonly Comparator NODE_COMPARATOR = new Comparator() {
		public int Compare(object o1, object o2) {
			return Compare_node((NodeType)o1, (NodeType)o2);
		}
	};
''', '''        public static readonly Comparator NODE_COMPARATOR = new NodeComparator();
'''),
(END, '''
        // PORT: Java anonymous Comparator NODE_COMPARATOR (document order).
        private sealed class NodeComparator : Comparator
        {
            public int Compare(object o1, object o2)
            {
                return Compare_node((NodeType)o1, (NodeType)o2);
            }
        }
''' + END),
])

edit(R + 'DefaultDynamicContext.cs', [
('''        private static Comparator CODEPOINT_COMPARATOR = new Comparator() {
		
		public int Compare(object o1, object o2) {
			return ((string)o1).CompareToOrdinal((string)o2);
		}
	};
''', '''        private static Comparator CODEPOINT_COMPARATOR = new CodepointComparator();
'''),
(END, '''
        // PORT: Java anonymous Comparator CODEPOINT_COMPARATOR (String.compareTo: UTF-16 code units).
        private sealed class CodepointComparator : Comparator
        {
            public int Compare(object o1, object o2)
            {
                return ((string)o1).CompareToOrdinal((string)o2);
            }
        }
''' + END),
])
