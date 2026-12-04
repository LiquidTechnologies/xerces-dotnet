"""fix_analyzers.py - apply mechanical fixes for analyzer/compiler warnings in ported code.

Usage:  dotnet build <proj> 2>&1 | python fix_analyzers.py [--dry-run]

Reads MSBuild output on stdin and edits the flagged lines in place:
  CA1307/CA1309  x.Equals(y)          -> x.Equals(y, StringComparison.Ordinal)
                 x.CompareTo(y)       -> string.CompareOrdinal(x, y)   (only simple receivers)
  CA1310         x.StartsWith(y) / EndsWith(y) / IndexOf(string) -> add StringComparison.Ordinal
  CA1305         x.ToString()         -> x.ToString(CultureInfo.InvariantCulture)
  CA1304/CA1311  x.ToUpper()/ToLower() -> ToUpperInvariant()/ToLowerInvariant()
  CS0168         catch (T e)          -> catch (T)
  CS0108         adds 'new' to the hiding member declaration
  CS0628         protected member of a sealed class -> internal (Java protected includes package access)
  CA2200         'throw e;' of the caught exception -> 'throw;'
  CA1304         ResourceBundle.GetBundle(name) -> GetBundle(name, CultureInfo.CurrentCulture) (Java default locale)
  CS0414         field assigned but never read (kept from Java) -> #pragma warning disable/restore around it
  CS0649         field never assigned (kept from Java)          -> #pragma warning disable/restore around it
Adds 'using System;' / 'using System.Globalization;' when needed. Ordinal comparison is the
Java String.equals/startsWith semantics, so these are behaviour-preserving for the port.
"""
import re
import sys
from collections import defaultdict

DRY = '--dry-run' in sys.argv

diag_re = re.compile(r'^\s*(?P<path>[A-Za-z]:[^(]+\.cs)\((?P<line>\d+),(?P<col>\d+)\): warning (?P<code>\w+): (?P<msg>.*?) \[')

todo = defaultdict(lambda: defaultdict(set))   # path -> line -> {(code, col, msg)}
for raw in sys.stdin:
    m = diag_re.match(raw)
    if m:
        todo[m.group('path')][int(m.group('line'))].add((m.group('code'), int(m.group('col')), m.group('msg')))


def find_call_end(s, open_idx):
    """s[open_idx] == '('; return index of matching ')' (skipping strings/chars)."""
    depth = 0
    i = open_idx
    while i < len(s):
        c = s[i]
        if c == '"' or c == "'":
            q = c
            i += 1
            while i < len(s) and s[i] != q:
                if s[i] == '\\':
                    i += 1
                i += 1
        elif c == '(':
            depth += 1
        elif c == ')':
            depth -= 1
            if depth == 0:
                return i
        i += 1
    return -1


def add_arg(line, method, arg, skip_if):
    """Append ', arg' to every call of .method( on the line whose args lack skip_if."""
    out = ''
    pos = 0
    pat = re.compile(r'\.' + method + r'\(')
    for m in pat.finditer(line):
        if m.start() < pos:
            continue
        o = m.end() - 1
        e = find_call_end(line, o)
        if e < 0:
            break
        args = line[o + 1:e]
        if skip_if in args or args.strip() == '':
            continue
        cm = re.match(r"\s*'([^'\\\"])'\s*$", args) if method == 'IndexOf' else None  # phase9/patch_fixa_p9.py
        if cm:
            out += line[pos:o + 1] + '"%s", %s' % (cm.group(1), arg)
            pos = e
            continue
        if method == 'IndexOf' and not re.match(r'\s*"', args) and not re.search(r'[A-Za-z_]', args):
            continue
        if method == 'IndexOf' and re.match(r"\s*'", args):
            continue
        out += line[pos:e] + ', ' + arg
        pos = e
    return out + line[pos:]


changed_files = []
for path, lines_map in sorted(todo.items()):
    try:
        raw = open(path, encoding='utf-8', newline='').read()
    except OSError:
        continue
    crlf = '\r\n' in raw
    lines = raw.replace('\r\n', '\n').split('\n')
    need_system = False
    need_glob = False
    for ln, diags in sorted(lines_map.items()):
        i = ln - 1
        if i >= len(lines):
            continue
        L = lines[i]
        codes = {d[0] for d in diags}
        if codes & {'CA1307', 'CA1309'}:
            msgs = ' '.join(d[2] for d in diags)
            if "'string.Equals(" in msgs or 'CA1309' in codes:
                L = add_arg(L, 'Equals', 'StringComparison.Ordinal', 'StringComparison')
                need_system = True
            if "'string.CompareTo(" in msgs:
                L = re.sub(r'([\w.\[\]]+)\.CompareTo\(([^()]+)\)', r'string.CompareOrdinal(\1, \2)', L)
            if "'string.IndexOf(" in msgs or "'string.Replace(" in msgs:
                L = add_arg(L, 'IndexOf', 'StringComparison.Ordinal', 'StringComparison')
                need_system = True
        if 'CA1310' in codes:
            for meth in ('StartsWith', 'EndsWith', 'IndexOf', 'LastIndexOf', 'Compare'):
                if ("'string.%s(" % meth) in ' '.join(d[2] for d in diags):
                    L = add_arg(L, meth, 'StringComparison.Ordinal', 'StringComparison')
                    need_system = True
        if 'CA1305' in codes:
            # only the ToString() each diagnostic points at (phase5/patch_fixa_p5.py)
            for col in sorted({d[1] for d in diags if d[0] == 'CA1305'}, reverse=True):
                k = L.find('.ToString()', col - 1)
                if k >= 0:
                    L = L[:k] + '.ToString(CultureInfo.InvariantCulture)' + L[k + len('.ToString()'):]
            need_glob = True
        if codes & {'CA1304', 'CA1311'}:
            L = L.replace('.ToUpper()', '.ToUpperInvariant()').replace('.ToLower()', '.ToLowerInvariant()')
        if 'CS0168' in codes:
            for d in diags:
                if d[0] == 'CS0168':
                    var = re.search(r"variable '(\w+)'", d[2]).group(1)
                    L = re.sub(r'catch\s*\(\s*([\w.]+)\s+' + var + r'\s*\)', r'catch (\1)', L)
        if 'CS0628' in codes:
            L = re.sub(r'\bprotected(?: internal)? ', 'internal ', L, count=1)
        if 'CA2200' in codes:
            L = re.sub(r'\bthrow \w+;', 'throw;', L, count=1)
        if 'CA1304' in codes and 'ResourceBundle.GetBundle(' in L:
            L = re.sub(r'ResourceBundle\.GetBundle\(([^,()]+)\)', r'ResourceBundle.GetBundle(\1, CultureInfo.CurrentCulture)', L)
            need_glob = True
        if 'CS0414' in codes and not re.search(r'#pragma', lines[i - 1] if i > 0 else ''):
            ind = re.match(r'\s*', L).group(0)
            L = (ind + '#pragma warning disable CS0414 // PORT: assigned but never read, kept from Java\n' + L +
                 '\n' + ind + '#pragma warning restore CS0414')
        if 'CS1718' in codes:
            # Java NaN test (phase5/patch_fixa_p5b.py)
            L = re.sub(r'(?<![\w.])([\w.]+)\s*!=\s*\1(?![\w.(])', r'double.IsNaN(\1)', L)
            L = re.sub(r'(?<![\w.])([\w.]+)\s*==\s*\1(?![\w.(])', r'!double.IsNaN(\1)', L)
        for wc, why in (('CS0162', 'unreachable in the Java source too'),
                        ('CS0219', 'assigned but never used in the Java source too'),
                        ('CS1717', 'self-assignment in the Java source'),
                        ('CS0675', 'Java sign-extends the operand the same way')):
            if wc in codes and not re.search(r'#pragma warning disable ' + wc, lines[i - 1] if i > 0 else ''):
                ind = re.match(r'\s*', L).group(0)
                L = (ind + '#pragma warning disable %s // PORT: %s\n' % (wc, why) + L +
                     '\n' + ind + '#pragma warning restore ' + wc)
        if 'CS0649' in codes and not re.search(r'#pragma', lines[i - 1] if i > 0 else ''):
            ind = re.match(r'\s*', L).group(0)
            L = (ind + '#pragma warning disable CS0649 // PORT: never assigned, kept from Java\n' + L +
                 '\n' + ind + '#pragma warning restore CS0649')
        if 'CS0108' in codes and not re.search(r'\bnew\b', L):
            L = re.sub(r'^(\s*)((?:public|protected|internal|private)\s+)?', lambda m: m.group(1) + (m.group(2) or '') + 'new ', L, count=1)
        lines[i] = L
    text = '\n'.join(lines)
    if need_system and not re.search(r'^using System;', text, re.M):
        text = re.sub(r'^(using )', r'using System;\n\1', text, count=1, flags=re.M)
    if need_glob and not re.search(r'^using System\.Globalization;', text, re.M):
        text = re.sub(r'^(using System;\n)', r'\1using System.Globalization;\n', text, count=1, flags=re.M)
        if not re.search(r'^using System\.Globalization;', text, re.M):
            text = re.sub(r'^(using )', r'using System.Globalization;\n\1', text, count=1, flags=re.M)
    if crlf:
        text = text.replace('\n', '\r\n')
    if text != raw:
        changed_files.append(path)
        if not DRY:
            open(path, 'w', encoding='utf-8', newline='').write(text)
print('\n'.join(changed_files))
print('-- %d files %s' % (len(changed_files), '(dry run)' if DRY else 'changed'))
