"""Phase 3 hand fixes: declarations the converter cannot map by rule."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# XMLDTDDescription: setPossibleRoots(List) and setPossibleRoots(Vector) both map to ArrayList
edit(R + r'Impl\Dtd\XMLDTDDescription.cs', [
    ('''        /// <summary>Set possible roots.</summary>
        /// <param name="possibleRoots">a Vector of string values</param>
        public virtual void SetPossibleRoots(IList possibleRoots)
        {
            fPossibleRoots = (possibleRoots != null) ? new ArrayList(possibleRoots) : null;
        }

''', '''        // PORT: Java also has setPossibleRoots(Vector), which copies the list; Vector and List both
        // map to ArrayList, so only the List overload exists.

'''),
])

# AbstractSAXParser: SAX1 Parser declares setEntityResolver/setDTDHandler/setErrorHandler as
# methods; SAX2 XMLReader makes them properties, which this class implements.
edit(R + r'Parsers\AbstractSAXParser.cs', [
    ('''        public virtual void SetLocale(CultureInfo locale)''',
     '''        // PORT: SAX1 Parser declares these setters as methods; they set the XMLReader properties.
        void Parser.SetEntityResolver(EntityResolver resolver)
        {
            EntityResolver = resolver;
        }

        void Parser.SetDTDHandler(DTDHandler handler)
        {
            DTDHandler = handler;
        }

        void Parser.SetErrorHandler(ErrorHandler handler)
        {
            ErrorHandler = handler;
        }

        public virtual void SetLocale(CultureInfo locale)'''),
])
