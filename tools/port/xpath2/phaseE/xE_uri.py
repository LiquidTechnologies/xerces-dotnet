"""AbstractURIFunction: switch on a byte with char case labels (Java widens both to int)."""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'XPath2', 'Processor', 'Internal', 'Functions') + os.sep

edit(R + 'AbstractURIFunction.cs', [
    ('''            switch (x) {
            // These are identified as "unreserved" by [RFC 3986]:''', '''            switch ((int)x) {
            // These are identified as "unreserved" by [RFC 3986]:'''),
])
