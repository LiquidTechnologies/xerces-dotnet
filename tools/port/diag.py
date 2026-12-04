"""diag.py: read dotnet build output on stdin, print unique errors/warnings with short paths."""
import re
import sys

seen = []
for line in sys.stdin:
    m = re.search(r'([^\\/\s]+(?:[\\/][^\\/\s]+)*\.cs)\((\d+),(\d+)\): (error|warning) (\w+): (.*?) \[', line)
    if not m:
        if ' error ' in line or 'error MSB' in line or 'error NU' in line:
            key = line.strip()
            if key not in seen:
                seen.append(key)
        continue
    path = re.sub(r'^.*?src[\\/]', '', m.group(1)).replace('\\', '/')
    key = '%s(%s): %s %s: %s' % (path, m.group(2), m.group(4), m.group(5), m.group(6))
    if key not in seen:
        seen.append(key)
filt = sys.argv[1] if len(sys.argv) > 1 else None
out = [k for k in seen if not filt or filt in k]
print('\n'.join(out))
print('-- %d unique (%d errors)' % (len(out), sum(1 for k in out if ': error ' in k or ' error ' in k)))
