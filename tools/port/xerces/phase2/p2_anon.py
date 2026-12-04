import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

edit(R + r'Util\ErrorHandlerWrapper.cs', [
('''            XMLLocator location = new XMLLocator() {
                public string GetPublicId() { return fPublicId; }
                public string GetExpandedSystemId() { return fExpandedSystemId; }
                public string GetBaseSystemId() { return null; }
                public string GetLiteralSystemId() { return null; }
                public int GetColumnNumber() { return fColumnNumber; }
                public int GetLineNumber() { return fLineNumber; }
                public int GetCharacterOffset() { return -1; }
                public string GetEncoding() { return null; }
                public string GetXMLVersion() { return null; }
            };
            return new XMLParseException(location, exception.Message,exception);
        }
''', '''            XMLLocator location = new SAXExceptionLocator(fPublicId, fExpandedSystemId, fColumnNumber, fLineNumber);
            return new XMLParseException(location, exception.Message,exception);
        }

        // PORT: Java anonymous XMLLocator in createXMLParseException.
        private sealed class SAXExceptionLocator : XMLLocator
        {
            private readonly string fPublicId;
            private readonly string fExpandedSystemId;
            private readonly int fColumnNumber;
            private readonly int fLineNumber;

            internal SAXExceptionLocator(string publicId, string expandedSystemId, int columnNumber, int lineNumber)
            {
                fPublicId = publicId;
                fExpandedSystemId = expandedSystemId;
                fColumnNumber = columnNumber;
                fLineNumber = lineNumber;
            }

            public string PublicId => fPublicId;
            public string ExpandedSystemId => fExpandedSystemId;
            public string BaseSystemId => null;
            public string LiteralSystemId => null;
            public int ColumnNumber => fColumnNumber;
            public int LineNumber => fLineNumber;
            public int CharacterOffset => -1;
            public string Encoding => null;
            public string XMLVersion => null;
        }
'''),
])

edit(R + r'Impl\XMLErrorReporter.cs', [
('''                    fSaxProxy = new ErrorHandlerProxy() {
                        protected XMLErrorHandler ErrorHandler {
                            return fErrorHandler;
                        }
                    };''', '''                    fSaxProxy = new SAXErrorHandlerProxy(this);'''),
('''                return fSaxProxy;
            }
        }
''', '''                return fSaxProxy;
            }
        }

        // PORT: Java anonymous ErrorHandlerProxy in getSAXErrorHandler; reads the current handler.
        private sealed class SAXErrorHandlerProxy : ErrorHandlerProxy
        {
            private readonly XMLErrorReporter outer;

            internal SAXErrorHandlerProxy(XMLErrorReporter outer)
            {
                this.outer = outer;
            }

            protected internal override XMLErrorHandler ErrorHandler => outer.fErrorHandler;
        }
'''),
])
