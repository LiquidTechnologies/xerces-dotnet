"""Summarize dotnet build errors: counts per code, then one line per unique error.
usage: python errsum.py < build-output.txt [code-filter]"""
import collections
import re
import sys

flt = sys.argv[1] if len(sys.argv) > 1 else None
seen = set()
c = collections.Counter()
rows = []
for l in sys.stdin:
    m = re.search(r'([^\\/]+\.cs)\((\d+),\d+\): (?:error|warning) (\w+): (.*?) \[', l)
    if not m or l in seen:
        continue
    seen.add(l)
    if flt and m.group(3) != flt:
        continue
    c[m.group(3)] += 1
    rows.append('%s %s:%s %s' % (m.group(3), m.group(1), m.group(2), m.group(4)[:160]))
print(c.most_common())
print('\n'.join(sorted(rows)))
