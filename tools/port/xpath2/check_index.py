"""Check that the XPath 2.0 index agrees with the Xerces index on every Xerces naming decision.

The converter's property/setter/rename tables are global (keyed by Java method name), so adding the
engine's types to the index could change how a call into Xerces is converted from how Xerces itself
was converted. Run by pipeline.sh; exits non-zero (and lists the names) on any disagreement.

usage: python check_index.py <xerces-index.json> <xpath2-index.json>
"""
import json
import sys


def main():
    x = json.load(open(sys.argv[1], encoding='utf-8'))
    c = json.load(open(sys.argv[2], encoding='utf-8'))
    # Java method names declared by a Xerces/API type
    xnames = set()
    # names a Xerces type declares with no parameters / with one parameter: the only calls a new
    # getter / setter entry would change (a getter is a zero-argument call, a setter a one-argument one)
    arity = {'props': set(), 'setters': set()}
    for info in x.get('qualified', {}).values():
        xnames.update(info.get('methods', {}))
        for name, sl in info.get('sigs', {}).items():
            for sg in sl:
                if len(sg['p']) == 0:
                    arity['props'].add(name)
                elif len(sg['p']) == 1:
                    arity['setters'].add(name)
    bad = []
    for table in ('props', 'setters', 'renames'):
        xt, ct = x.get(table, {}), c.get(table, {})
        for name in sorted(xnames):
            if xt.get(name) == ct.get(name):
                continue
            # an entry only the engine adds, for a name no Xerces type could be called with that way
            if name not in xt and table in arity and name not in arity[table]:
                continue
            bad.append('%s %s: Xerces %r, XPath2 %r' % (table, name, xt.get(name), ct.get(name)))
    for table in ('dropped_props', 'getonly_base_setters'):
        xs, cs = set(x.get(table, ())), set(c.get(table, ()))
        for name in sorted((xs ^ cs) & xnames):
            bad.append('%s %s: Xerces %s, XPath2 %s' % (table, name, name in xs, name in cs))
    for b in bad:
        print('INDEX MISMATCH', b)
    print('index check: %d Xerces method names, %d mismatches' % (len(xnames), len(bad)))
    sys.exit(1 if bad else 0)


if __name__ == '__main__':
    main()
