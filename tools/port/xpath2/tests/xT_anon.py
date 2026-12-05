"""Java anonymous classes in the xpath20 tests -> private nested classes (PortingConventions 3.1)."""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

T = os.path.join(REPO, 'tests', 'LiquidTechnologies.XPath2.Tests', 'Processor') + os.sep
END = '''    }
}
'''

edit(T + 'AbstractPsychoPathTest.cs', [
('''            return new EntityResolver2() {

                public InputSource ResolveEntity(string publicId, string systemId) {
                    if (systemId.StartsWith("http://")) {
                        Uri u;
                        try {
                            u = JavaUrl.NewUrl(systemId);
                            return new InputSource(TestResolve(u));
                        } catch (MalformedURLException e) {
                            throw new Exception(e);
                        } catch (IOException e) {
                            throw new Exception(e);
                        }
                    }
                    return new InputSource(systemId);
                }

                public InputSource GetExternalSubset(string publicId, string systemId)
                        throws SAXException, IOException {
                    return ResolveEntity(publicId, systemId);
                }

                public InputSource ResolveEntity(string name,
                        string publicId,
                        string baseURI,
                        string systemId) throws SAXException, IOException {
                    return ResolveEntity(publicId, systemId);
                }

            };
''', '''            return new TestResolver(this);
'''),
(END, '''
        // PORT: Java anonymous EntityResolver2 in makeTestResolver.
        private sealed class TestResolver : EntityResolver2
        {
            private readonly AbstractPsychoPathTest outer;

            internal TestResolver(AbstractPsychoPathTest outer)
            {
                this.outer = outer;
            }

            public InputSource ResolveEntity(string publicId, string systemId)
            {
                if (systemId.StartsWith("http://")) {
                    Uri u;
                    try {
                        u = JavaUrl.NewUrl(systemId);
                        return new InputSource(outer.TestResolve(u));
                    } catch (MalformedURLException e) {
                        throw new Exception(e);
                    } catch (IOException e) {
                        throw new Exception(e);
                    }
                }
                return new InputSource(systemId);
            }

            public InputSource GetExternalSubset(string publicId, string systemId)
            {
                return ResolveEntity(publicId, systemId);
            }

            public InputSource ResolveEntity(string name,
                    string publicId,
                    string baseURI,
                    string systemId)
            {
                return ResolveEntity(publicId, systemId);
            }
        }
    }
}
'''),
])

# TestBugs and TestMinMax: the same length collator provider
LENGTH_COLLATOR = '''
        // PORT: Java anonymous CollationProvider and Comparator<String> in createLengthCollatorProvider.
        private sealed class LengthCollatorProvider : CollationProvider
        {
            public Comparator Get_collation(string name) {
                if (name.Equals(URN_X_ECLIPSE_XPATH20_FUNKY_COLLATOR)) {
                    return new LengthComparator();
                }
                return null;
            }
        }

        private sealed class LengthComparator : Comparator
        {
            public int Compare(object o1, object o2) {
                return ((string) o1).Length - ((string) o2).Length;
            }
        }
    }
}
'''

edit(T + 'TestBugs.cs', [
('''            return new CollationProvider() {

                public Comparator Get_collation(string name) {
                    if (name.Equals(URN_X_ECLIPSE_XPATH20_FUNKY_COLLATOR)) {
                        return new Comparator<string>() {
                            public int Compare(string o1, string o2) {
                                return o1.Length - o2.Length;
                            }
                        };
                    }
                    return null;
                }
            };
''', '''            return new LengthCollatorProvider();
'''),
(END, LENGTH_COLLATOR),
])

edit(T + 'TestMinMax.cs', [
('''            return new CollationProvider() {
                public Comparator Get_collation(string name) {
                    if (name.Equals(URN_X_ECLIPSE_XPATH20_FUNKY_COLLATOR)) {
                        return new Comparator<string>() {
                            public int Compare(string o1, string o2) {
                                return o1.Length - o2.Length;
                            }
                        };
                    }
                    return null;
                }
            };
''', '''            return new LengthCollatorProvider();
'''),
(END, LENGTH_COLLATOR),
])
