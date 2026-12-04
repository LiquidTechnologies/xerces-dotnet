"""Operator fixes the converter cannot make.

- OpIntersect: a raw Set local used with add/contains (the converter maps raw Set to ICollection).
"""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'XPath2', 'Processor', 'Internal', 'Functions') + os.sep

edit(R + 'OpIntersect.cs', [
    ('            Set leftSide = new HashSet<object>();',
     '            HashSet<object> leftSide = new HashSet<object>();'),
])
