"""xpath2client sample fixes the converter cannot make.

- XPathClient.DOC_BASE_PATH is the upstream author's Eclipse workspace ("change value of this variable,
  for local environment"): the folder of the running program instead, where the project copies
  xpath2client/data.
- A boolean in a string concatenation: Java prints "true", C# "True" (JavaString.ValueOf).
"""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

S = os.path.join(REPO, 'samples', 'LiquidTechnologies.XPath2.Samples') + os.sep

edit(S + 'XPathClient.cs', [
    ('        // change value of this variable, for local environment\n'
     '        private static string DOC_BASE_PATH = "file:///d:/eclipseWorkspaces/eclipse_xpath2_3_2_maintenance/";',
     '        // change value of this variable, for local environment\n'
     '        // PORT: the folder of the program, where the project copies xpath2client/data\n'
     "        private static string DOC_BASE_PATH = new Uri(AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\\\', '/')"
     " + System.IO.Path.DirectorySeparatorChar).AbsoluteUri;"),
    ('Console.Out.WriteLine("Result : " + xsBoolean.Value());',
     'Console.Out.WriteLine("Result : " + JavaString.ValueOf(xsBoolean.Value())); // PORT: Java prints "true"'),
])
