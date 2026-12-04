"""Phase 8 hand fixes: Java anonymous classes (C# has none). Each becomes a named nested class
with a PORT note (helpers as phase7/p7_anon.py)."""
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

def read(path):
    return open(path, encoding='utf-8-sig').read().replace('\r\n', '\n')


def anon_block(path, head):
    """The converter's text 'head ... };' for the anonymous class starting at head (which ends
    with '{')."""
    s = read(path)
    if s.count(head) != 1:
        raise SystemExit('%s: anonymous class head found %d times: %s' % (path, s.count(head), head))
    i = s.index(head)
    j = i + len(head) - 1
    assert s[j] == '{'
    depth = 0
    k = j
    while True:
        c = s[k]
        if c == '"':
            k += 1
            while s[k] != '"':
                k += 2 if s[k] == '\\' else 1
        elif c == '{':
            depth += 1
        elif c == '}':
            depth -= 1
            if depth == 0:
                break
        k += 1
    end = k + 1
    assert s[end] == ';', s[end:end + 20]
    return s[i:end + 1]


R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep


def scanner_subclass(path, outer, name, tokens, error_key, doc):
    cond = '\n                        || '.join('token == Tokens.' + t for t in tokens)
    edit(path, [
        (anon_block(path, 'Scanner scanner = new Scanner(fSymbolTable) {'),
         'Scanner scanner = new %s(this, fSymbolTable); // PORT: Java anonymous Scanner subclass' % name),
        # Java's private constructor of an inner class is visible to the whole outer class
        ('            private Scanner(%s outer, SymbolTable symbolTable)' % outer,
         '            internal Scanner(%s outer, SymbolTable symbolTable)' % outer),
        ('''        private class Scanner
        {
            private readonly %s outer;
''' % outer,
         '''        /// <summary>PORT: Java anonymous Scanner subclass: %s</summary>
        private sealed class %s : Scanner
        {
            private readonly %s outer;

            internal %s(%s outer, SymbolTable symbolTable) : base(outer, symbolTable)
            {
                this.outer = outer;
            }

            protected internal override void AddToken(Tokens tokens, int token)
            {
                if (%s)
                {
                    base.AddToken(tokens, token);
                    return;
                }
                outer.ReportError("%s", new object[] { tokens.GetTokenString(token) });
            }
        }

        private class Scanner
        {
            private readonly %s outer;
''' % (doc, name, outer, name, outer, cond, error_key, outer)),
    ])


scanner_subclass(R + r'Xpointer\ElementSchemePointer.cs', 'ElementSchemePointer', 'ElementSchemeScanner',
                 ['XPTRTOKEN_ELEM_CHILD', 'XPTRTOKEN_ELEM_NCNAME'], 'InvalidElementSchemeToken',
                 'accepts only element() scheme tokens.')
scanner_subclass(R + r'Xpointer\XPointerHandler.cs', 'XPointerHandler', 'XPointerScanner',
                 ['XPTRTOKEN_OPEN_PAREN', 'XPTRTOKEN_CLOSE_PAREN', 'XPTRTOKEN_SCHEMENAME',
                  'XPTRTOKEN_SCHEMEDATA', 'XPTRTOKEN_SHORTHAND'], 'InvalidXPointerToken',
                 'accepts only XPointer framework tokens.')
