"""edit(path, [(old, new), ...]): exact replacements, CRLF-safe; each old must occur exactly once
(or pass (old, new, 'all') to replace every occurrence)."""


def edit(path, pairs):
    raw = open(path, encoding='utf-8-sig', newline='').read()
    crlf = '\r\n' in raw
    s = raw.replace('\r\n', '\n')
    for p in pairs:
        old, new = p[0], p[1]
        allf = len(p) > 2 and p[2] == 'all'
        n = s.count(old)
        if n == 0 or (n > 1 and not allf):
            raise SystemExit('%s: %d matches for:\n%s' % (path, n, old[:300]))
        s = s.replace(old, new)
    if crlf:
        s = s.replace('\n', '\r\n')
    open(path, 'w', encoding='utf-8', newline='').write(s)
    print('edited', path.split('\\')[-1])
