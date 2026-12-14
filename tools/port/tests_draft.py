"""First draft of NUnit tests from converter output of Xerces-J JUnit tests.

usage: python tests_draft.py <converter-out-dir> <draft-out-dir>

The converter (j2cs.py convert --root xerces-j/tests) gives C# with JUnit names. This script:
- moves the namespaces under LiquidTechnologies.Xerces.Tests (Java test package dom.mem ->
  ...Tests.Dom.Mem; org.apache.xerces.dom -> ...Tests.Org.Apache.Xerces.Dom, with a using for the
  library namespace the test lived in);
- replaces 'using LiquidTechnologies.Xerces.Apis.Junit.Framework;' with NUnit usings;
- 'class X : TestCase' -> [TestFixture] class X; public test methods 'TestXxx()' -> [Test];
  SetUp/TearDown -> [SetUp]/[TearDown];
- JUnit asserts -> NUnit ClassicAssert / Assert.Fail, moving JUnit's leading message argument to
  the end.
The drafts are then finished by hand (they are not regenerated).
"""
import os
import re
import sys

ASSERTS = {
    'AssertTrue': ('ClassicAssert.IsTrue', 1),
    'AssertFalse': ('ClassicAssert.IsFalse', 1),
    'AssertNull': ('ClassicAssert.IsNull', 1),
    'AssertNotNull': ('ClassicAssert.IsNotNull', 1),
    'AssertEquals': ('ClassicAssert.AreEqual', 2),
    'AssertSame': ('ClassicAssert.AreSame', 2),
    'AssertNotSame': ('ClassicAssert.AreNotSame', 2),
    'Fail': ('Assert.Fail', 0),
}


def split_args(s):
    out, depth, cur, q = [], 0, '', None
    i = 0
    while i < len(s):
        c = s[i]
        if q:
            cur += c
            if c == '\\':
                cur += s[i + 1]
                i += 1
            elif c == q:
                q = None
        elif c in '"\'':
            q = c
            cur += c
        elif c in '([{':
            depth += 1
            cur += c
        elif c in ')]}':
            depth -= 1
            cur += c
        elif c == ',' and depth == 0:
            out.append(cur.strip())
            cur = ''
        else:
            cur += c
        i += 1
    if cur.strip():
        out.append(cur.strip())
    return out


def rewrite_asserts(text):
    pat = re.compile(r'(?<![\w.])(%s)\s*\(' % '|'.join(ASSERTS))
    pos = 0
    while True:
        m = pat.search(text, pos)
        if not m:
            return text
        start = m.end()
        depth, j = 1, start
        q = None
        while j < len(text) and depth:
            c = text[j]
            if q:
                if c == '\\':
                    j += 1
                elif c == q:
                    q = None
            elif c in '"\'':
                q = c
            elif c == '(':
                depth += 1
            elif c == ')':
                depth -= 1
            j += 1
        args = split_args(text[start:j - 1])
        name, n = ASSERTS[m.group(1)]
        if len(args) == n + 1:
            args = args[1:] + args[:1]  # JUnit message first -> NUnit message last
        rep = '%s(%s)' % (name, ', '.join(args))
        text = text[:m.start()] + rep + text[j:]
        pos = m.start() + len(rep)


def namespace_of(ns):
    if ns.startswith('LiquidTechnologies.Xerces.Apis.'):
        return 'LiquidTechnologies.Xerces.Tests.' + ns[len('LiquidTechnologies.Xerces.Apis.'):], None
    if ns.startswith('LiquidTechnologies.'):
        return 'LiquidTechnologies.Xerces.Tests.Org.Apache.' + ns[len('LiquidTechnologies.'):], ns
    return ns, None


def draft(text, own_testcase=False):
    """own_testcase: the test's package declares its own TestCase class (schema.annotations), so
    ': TestCase' names that base, not JUnit's."""
    m = re.search(r'^namespace\s+([\w.]+)', text, re.M)
    if m:
        new_ns, lib_ns = namespace_of(m.group(1))
        text = text[:m.start(1)] + new_ns + text[m.end(1):]
        if lib_ns:
            text = re.sub(r'(\nusing [^\n]+;\n)(?!using )', lambda mm: mm.group(1) + 'using %s;\n' % lib_ns, text, count=1)
    # test-package usings (dom.util -> LiquidTechnologies.Xerces.Apis.Dom.Util)
    text = re.sub(r'\busing LiquidTechnologies\.Xerces\.Apis\.Dom\b(?!\.)', 'using LiquidTechnologies.Xerces.Tests.Dom', text)
    text = re.sub(r'\busing LiquidTechnologies\.Xerces\.Apis\.Dom\.(Util|Events|Ids|Mem|Range|Registry|Rename)\b',
                  r'using LiquidTechnologies.Xerces.Tests.Dom.\1', text)
    text = text.replace('using LiquidTechnologies.Xerces.Apis.Junit.Framework;\n',
                        'using NUnit.Framework;\nusing NUnit.Framework.Legacy;\n')
    if own_testcase:
        text = re.sub(r'^(\s*)(public class \w+ : TestCase\b)', r'\1[TestFixture]\n\1\2', text, flags=re.M)
    else:
        text = re.sub(r'^(\s*)(public )(?:abstract )?(class \w+) : TestCase\b(\s*,\s*)?',
                      lambda mm: '%s[TestFixture]\n%s%s%s%s' % (mm.group(1), mm.group(1), mm.group(2), mm.group(3),
                                                               ' :' if mm.group(4) else ''), text, flags=re.M)
    text = re.sub(r'^(\s*)public (?:virtual |override )?void (Test\w*)\s*\(\s*\)',
                  r'\1[Test]\n\1public void \2()', text, flags=re.M)
    text = re.sub(r'^(\s*)(?:protected|public)(?: internal)? (?:virtual |override )?void (SetUp|TearDown)\s*\(\s*\)',
                  r'\1[\2]\n\1public void \2()', text, flags=re.M)
    text = rewrite_asserts(text)
    return text


def main():
    src, dst = sys.argv[1], sys.argv[2]
    for dp, dn, fn in os.walk(src):
        for f in fn:
            if not f.endswith('.cs'):
                continue
            p = os.path.join(dp, f)
            text = open(p, encoding='utf-8-sig').read()
            out = draft(text, f != 'TestCase.cs' and os.path.exists(os.path.join(dp, 'TestCase.cs')))
            m = re.search(r'^namespace\s+([\w.]+)', out, re.M)
            rel = m.group(1)[len('LiquidTechnologies.Xerces.Tests.'):].replace('.', os.sep) if m else ''
            od = os.path.join(dst, rel)
            os.makedirs(od, exist_ok=True)
            open(os.path.join(od, f), 'w', encoding='utf-8').write(out)
            print(os.path.join(rel, f))


if __name__ == '__main__':
    main()
