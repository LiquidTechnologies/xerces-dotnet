"""Phase 2 hand fix: the parser version string (Impl/Version.cs).

Xerces-J's build.xml replaces the @@VERSION@@ token in Version.java with
"${parser.Name} ${parser.Version}" before compiling. The port does the same at build time: the
GenerateXercesBuildVersion target of LiquidTechnologies.Xerces.csproj writes BuildVersion.Value from
XercesJVersion (Directory.Build.props) and the package Version, and Version.cs uses it.
"""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

edit(R + 'Impl/Version.cs', [
    ('''public static string fVersion = "@@VERSION@@";''',
     '''public static string fVersion = BuildVersion.Value;  // PORT: set by the build (LiquidTechnologies.Xerces.csproj)'''),
    ('''private const string fImmutableVersion = "@@VERSION@@";''',
     '''private const string fImmutableVersion = BuildVersion.Value;  // PORT: set by the build'''),
])
