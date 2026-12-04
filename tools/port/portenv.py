"""Locations used by the port tools (see README.md).

REPO  the xerces-dotnet checkout (found from this file's location)
PORT  tools/port in it
WORK  the Java reference sources (xerces-j, xml-apis-src, ...): XERCES_PORT_WORK, else ../ClaudeWork
      next to the repo
TEMP  scratch output (converted files, build logs, generated indexes): XERCES_PORT_TEMP, else
      ../ClaudeTemp next to the repo
"""
import os

PORT = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(PORT))
WORK = os.environ.get('XERCES_PORT_WORK') or os.path.join(os.path.dirname(REPO), 'ClaudeWork')
TEMP = os.environ.get('XERCES_PORT_TEMP') or os.path.join(os.path.dirname(REPO), 'ClaudeTemp')

# the XPath 2.0 engine (xercesj/xpath20) and the CUP parser runtime it uses
XPATH2_SRC = os.path.join(WORK, 'xpath20-j', 'webtools.sourceediting.xpath', 'bundles',
                          'org.eclipse.wst.xml.xpath2.processor', 'src')
CUP_SRC = os.path.join(WORK, 'cup-j')

# Java source roots the converter reads (to look at a referenced class's source); a package lives
# in exactly one of them
JAVA_ROOTS = [
    os.path.join(WORK, 'xerces-j', 'src'),
    os.path.join(WORK, 'xml-apis-src'),
    XPATH2_SRC,
    CUP_SRC,
]

# per-file Java source replacements read by j2cs (raw/generic collection hints), one file per library
RAW_HINTS = [
    os.path.join(PORT, 'xerces', 'raw-generics.txt'),
    os.path.join(PORT, 'xpath2', 'raw-generics.txt'),
]
