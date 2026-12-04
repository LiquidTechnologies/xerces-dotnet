"""Phase 7 hand fixes (exact before/after against converter output)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# StAXValidatorHelper.XMLStreamReaderLocation: the private getLocation() stays a method (its
# property would be named after the Location interface the class implements); the calls were
# converted as property reads.
P = R + r'Jaxp\Validation\StAXValidatorHelper.cs'
edit(P, [('Location loc = Location;', 'Location loc = GetLocation();', 'all')])

# StartElementImpl: a raw TreeMap ordered by a Comparator -> SortedList (raw, sorted by key).
P = R + r'Stax\Events\StartElementImpl.cs'
edit(P, [('fAttributes = new TreeMap(QNAME_COMPARATOR);',
          'fAttributes = new SortedList(JavaCollections.ToComparer(QNAME_COMPARATOR)); // PORT: raw TreeMap(Comparator)')])

# DTDImpl: 'DTD' is both the XMLStreamConstants event type and the DTD event interface.
P = R + r'Stax\Events\DTDImpl.cs'
edit(P, [('public DTDImpl(string dtd, Location location) : base(DTD, location)',
          'public DTDImpl(string dtd, Location location) : base(XMLStreamConstants.DTD, location)')])
