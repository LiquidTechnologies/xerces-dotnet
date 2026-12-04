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

# Java source roots the converter reads (to look at a referenced class's source)
JAVA_ROOTS = [
    os.path.join(WORK, 'xerces-j', 'src'),
    os.path.join(WORK, 'xml-apis-src'),
]

# per-file Java source replacements read by j2cs (raw/generic collection hints), one file per library
RAW_HINTS = [
    os.path.join(PORT, 'xerces', 'raw-generics.txt'),
]
