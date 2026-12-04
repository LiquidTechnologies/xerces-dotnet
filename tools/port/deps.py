"""Dependency closure over in-scope Xerces-J files.

usage: python deps.py <seed.java>... [--done list.txt ...] [--stop list.txt] [--why]

A file depends on another in-scope file when it names its class: through an explicit import, a
wildcard/same-package import, or a fully qualified name. Files listed with --done are already
ported (not expanded, not printed); files listed with --stop are printed with a marker but not
expanded (deferred to a later phase).
"""
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import portenv  # noqa: E402
ROOT = portenv.JAVA_ROOTS[0]  # the Xerces-J sources


def read_list(p):
    return [l.strip() for l in open(p, encoding='utf-8') if l.strip() and not l.startswith('#')]


scope = read_list(os.path.join(HERE, 'xerces-scope.txt'))
by_fqn = {}
by_pkg = {}
for rel in scope:
    fqn = rel[:-5].replace('/', '.')
    by_fqn[fqn] = rel
    pkg, _, name = fqn.rpartition('.')
    by_pkg.setdefault(pkg, {})[name] = rel

COMMENT = re.compile(r'/\*.*?\*/|//[^\n]*|"(?:\\.|[^"\\])*"', re.S)


def refs(rel):
    src = open(os.path.join(ROOT, rel), encoding='utf-8', errors='replace').read()
    body = COMMENT.sub(' ', src)
    pkg = rel[:-5].replace('/', '.').rpartition('.')[0]
    names = {}
    names.update(by_pkg.get(pkg, {}))
    for m in re.finditer(r'^\s*import\s+([\w.]+)(\.\*)?\s*;', body, re.M):
        if m.group(2):
            names.update(by_pkg.get(m.group(1), {}))
        elif m.group(1) in by_fqn:
            names[m.group(1).rpartition('.')[2]] = by_fqn[m.group(1)]
    out = set()
    words = set(re.findall(r'\b[A-Z]\w*\b', body))
    for w in words:
        if w in names:
            out.add(names[w])
    for m in re.finditer(r'\borg\.apache\.[\w.]+', body):
        q = m.group(0)
        while q:
            if q in by_fqn:
                out.add(by_fqn[q])
                break
            q = q.rpartition('.')[0]
    out.discard(rel)
    return out


def main():
    args = sys.argv[1:]
    seeds, done, stop, why = [], set(), set(), False
    i = 0
    while i < len(args):
        if args[i] == '--done':
            done |= set(read_list(args[i + 1])); i += 2
        elif args[i] == '--stop':
            stop |= set(read_list(args[i + 1])); i += 2
        elif args[i] == '--why':
            why = True; i += 1
        else:
            seeds.append(args[i]); i += 1
    seen, parent, work = set(), {}, list(seeds)
    while work:
        f = work.pop()
        if f in seen or f in done:
            continue
        seen.add(f)
        if f in stop:
            continue
        for r in sorted(refs(f)):
            if r not in seen and r not in done:
                parent.setdefault(r, f)
                work.append(r)
    for f in sorted(seen):
        mark = '  # STOP' if f in stop else ''
        extra = ('  <- ' + parent[f]) if why and f in parent else ''
        print(f + mark + extra)


main()
