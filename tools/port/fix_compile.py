#!/usr/bin/env python3
"""
fix_compile.py - applies the type-dependent Java -> C# rewrites that j2cs.py cannot do (it does not
know types), driven by compiler errors that carry the type.

    dotnet build <project> 2>&1 | python fix_compile.py

Rules (see docs/PortingConventions.md §4.3):
  CS1061 'T[]' ... 'length'                      a.length            -> a.Length
  CS1061 'Hashtable'/'IDictionary' ... 'Get'     h.Get(k)            -> h[k]
                                    ... 'Put'     h.Put(k, v);        -> h[k] = v;      (statements only)
                                    ... 'Elements' h.Elements()      -> h.Values.ToEnumeration()
                                    ... 'KeySet'  h.KeySet()          -> h.Keys
  CS1061 'ArrayList'/'IList'/List<T> ... 'Get'/'ElementAt'  l.Get(i) -> l[i]
                                    ... 'Set'     l.Set(i, v);        -> l[i] = v;      (statements only)
                                    ... 'SetElementAt' l.SetElementAt(v, i); -> l[i] = v;
                                    ... 'InsertElementAt' (v, i)      -> .Insert(i, v)
                                    ... 'Elements'                    -> .ToEnumeration()
                                    ... 'RemoveElement' (statement)   -> .Remove(o)
                                    ... 'AddAll'                      -> .AddRange(c)
                                    ... 'CopyInto'                    -> .CopyTo(a)
  CS0411 JavaCollections.Get/Put on a raw Hashtable   same as 'Hashtable' Get/Put above
  CS1955 'Hashtable.Keys'/'IDictionary.Keys' used as a method  h.Keys() -> h.Keys.ToEnumeration()
         '....Values' used as a method                          h.Values() -> h.Values
  CS0029/CS0266 generic List<T>/Dictionary<K,V> assigned to a raw ArrayList/Hashtable field
                                   new List<T>(...) -> new ArrayList(...)
  CS1501 'Read' takes 0 arguments (System.IO.Stream; Java InputStream.read())   s.Read() -> s.ReadByte()
  CS0038 outer instance member used from a Java non-static inner class (which j2cs gives an
         'outer' field)          x -> outer.x
  CS0120 outer instance member used from a Java inner class          x -> outer.x
  CS7036 Stream.Read() with no arguments                             -> ReadByte()
  CS0136 nested local shadowing a later local (legal in Java)        rename the nested one
  CS0122 private member of a nested class used by its outer class    private -> internal
  CS8070 / CS0163 Java switch fall-through                           'break;' / 'goto case X;'
  CS0160 catch clause made unreachable by RuntimeException -> Exception   removed
  CS0160 IndexOutOfBounds -> ArgumentOutOfRange after IllegalArgument    moved before it
  CS0019 object == true/false                                        true.Equals(obj)
  CS1061 boxed IntValue()/LongValue()... -> .Value; IsEmpty -> .JavaIsEmpty()
  CS1061 'r.P = v;' where r has no property P                        r.SetP(v);
  CS1061 'r.SetP(v);' where r has no method SetP                     r.P = v;
  CS0201 'r.P;' (getter called for side effects)                    _ = r.P;
  CS1503 List<T>.Remove(int)                                         RemoveAt / JavaRemoveAt
  CS1503 new IndexOutOfRangeException(int)                           Java's message
  CS1503 new double?(string) / new float?(string) (Java new Double(String))  JavaDouble.Parse / JavaFloat.Parse
  CS1503 new string(sbyte[]) (Java new String(byte[]))               JavaString.NewString
  CS0019 map.Remove(k) == null (Java Map.remove returns the value)   map.JavaRemove(k)
  CS1061 double?/float? IntValue()/LongValue()                       .Value.ToJavaInt() / .ToJavaLong()
  CS1061 'IDictionary' ... 'ContainsKey'                             m.ContainsKey(k) -> m.Contains(k)
  CS1061/CS1929 'T' has no 'ToIterator' (T declares a Java iterator())  x.ToIterator() -> x.Iterator()
Anything else is left for a manual fix. Prints what it changed and what it skipped.
"""
import os
import re
import sys
from collections import defaultdict

ERR = re.compile(r"^\s*(?P<file>[A-Za-z]:[^(]+\.cs)\((?P<line>\d+),(?P<col>\d+)\): (?:error|warning) (?P<code>CS\d+): (?P<msg>.*?)(?: \[[^\]]*\])?$")
DICT_TYPES = {'Hashtable', 'IDictionary'}
LIST_TYPES = {'ArrayList', 'IList'}


def is_list(t):
    return t in LIST_TYPES or t.startswith('List<') or t.startswith('IList<') or t.startswith('System.Collections.Generic.List<')


def match_paren(s, i):
    """s[i] == '(' -> index of the matching ')' (skips strings and chars)."""
    depth = 0
    j = i
    n = len(s)
    while j < n:
        c = s[j]
        if c in '"\'':
            q = c
            j += 1
            while j < n and s[j] != q:
                j += 2 if s[j] == '\\' else 1
        elif c in '([{':
            depth += 1
        elif c in ')]}':
            depth -= 1
            if depth == 0:
                return j
        j += 1
    return -1


def split_args(s):
    parts, depth, cur, i = [], 0, [], 0
    while i < len(s):
        c = s[i]
        if c in '"\'':
            q = c
            k = i + 1
            while k < len(s) and s[k] != q:
                k += 2 if s[k] == '\\' else 1
            cur.append(s[i:k + 1])
            i = k + 1
            continue
        if c in '([{':
            depth += 1
        elif c in ')]}':
            depth -= 1
        if c == ',' and depth == 0:
            parts.append(''.join(cur).strip())
            cur = []
        else:
            cur.append(c)
        i += 1
    if ''.join(cur).strip():
        parts.append(''.join(cur).strip())
    return parts


def line_offsets(text):
    offs = [0]
    for m in re.finditer('\n', text):
        offs.append(m.end())
    return offs


def find_member(text, line_start, line_end, col_off, name):
    """Offset of '.name' on the line nearest to the reported column."""
    best = None
    for m in re.finditer(r'\.\s*' + re.escape(name) + r'\b', text[line_start:line_end]):
        pos = line_start + m.start()
        d = abs((pos + 1) - col_off)
        if best is None or d < best[0]:
            best = (d, pos, line_start + m.end())
    return (best[1], best[2]) if best else (None, None)


def is_statement(text, dot, close):
    ls = text.rfind('\n', 0, dot) + 1
    before = text[ls:dot]
    after = text[close + 1:close + 3]
    return re.match(r'^\s*[\w.@\[\]]+$', before) is not None and after.lstrip().startswith(';')


def call_args(text, name_end):
    k = name_end
    while k < len(text) and text[k] == ' ':
        k += 1
    if k >= len(text) or text[k] != '(':
        return None, None, None
    close = match_paren(text, k)
    if close < 0:
        return None, None, None
    return k, close, split_args(text[k + 1:close])


def fix(text, err):
    code, msg = err['code'], err['msg']
    m = re.match(r"'(?P<t>[^']+)' does not contain a definition for '(?P<n>\w+)'", msg)
    m2 = re.match(r"Non-invocable member '(?P<t>[\w.<>, ]+)\.(?P<n>\w+)' cannot be used like a method", msg)
    m3 = re.match(r"The type arguments for method 'JavaCollections\.(?P<n>Get|Put)<", msg)
    if code == 'CS1929' and m and 'JavaCollections' not in msg:
        code = 'CS1061'  # a Compat extension of the same name made CS1061 a CS1929 (patch_fixc_p5d.py)
    if code == 'CS1061' and m:
        t, n = m.group('t'), m.group('n')
    elif code == 'CS1929' and m and 'JavaCollections' in msg:
        # same, reported as 'best extension method overload' for the Put/Get call
        t, n = m.group('t'), m.group('n')
    elif code == 'CS0411' and m3:
        # Compat's generic Get/Put extension did not bind: the receiver is a raw Hashtable
        t, n = 'Hashtable', m3.group('n')
    elif code == 'CS1955' and m2:
        t, n = m2.group('t').split('.')[-1], m2.group('n')
    else:
        return None, 'unhandled'
    offs = line_offsets(text)
    li = err['line'] - 1
    ls = offs[li]
    le = offs[li + 1] if li + 1 < len(offs) else len(text)
    dot, name_end = find_member(text, ls, le, ls + err['col'] - 1, n)
    if dot is None:
        return None, 'member not found'

    def replace_call(rep_builder):
        k, close, args = call_args(text, name_end)
        if args is None:
            return None
        rep = rep_builder(args, k, close)
        if rep is None:
            return None
        return text[:dot] + rep + text[close + 1:]

    if code == 'CS1061' and t.endswith('[]') and n == 'length':
        return text[:dot] + '.Length' + text[name_end:], 'length'
    if code == 'CS1061' and t in ('double?', 'float?') and n in ('IntValue', 'LongValue'):
        # Java's narrowing (int)/(long) of a double: truncate, NaN -> 0, saturate
        ADD_USINGS.add('LiquidTechnologies.Xerces.Compat')
        return replace_call(lambda a, k, c: ('.Value.ToJavaInt()' if n == 'IntValue' else '.Value.ToJavaLong()') if not a else None), 'boxed narrowing'
    if code == 'CS1061' and t.endswith('?') and n in ('IntValue', 'LongValue', 'ShortValue', 'DoubleValue', 'FloatValue', 'ByteValue'):
        return replace_call(lambda a, k, c: '.Value' if not a else None), 'boxed value'
    if code == 'CS1061' and t in ('int', 'long', 'short', 'double', 'float', 'sbyte', 'bool', 'char') and \
            n in ('IntValue', 'LongValue', 'ShortValue', 'DoubleValue', 'FloatValue', 'ByteValue', 'BooleanValue', 'CharValue'):
        return replace_call(lambda a, k, c: '' if not a else None), 'unboxed value'
    if code == 'CS1061' and n == 'CompareToOrdinal' and t != 'string':
        return text[:dot] + '.CompareTo' + text[name_end:], 'compareTo'
    if code == 'CS1061' and n in ('Add', 'RemoveAt', 'Clear') and t not in DICT_TYPES and not is_list(t):
        java = {'Add': 'AddElement', 'RemoveAt': 'RemoveElementAt', 'Clear': 'RemoveAllElements'}[n]
        if re.search(r'\b%s\s*\(' % java, type_and_outer_source(t, text)):
            return text[:dot] + '.' + java + text[name_end:], 'Vector-style method of %s' % t
    if code == 'CS1061' and t == 'IDictionary' and n == 'ContainsKey':
        return text[:dot] + '.Contains' + text[name_end:], 'IDictionary.Contains'
    if code == 'CS1061' and n == 'ToIterator':
        # j2cs maps x.iterator() to the Compat extension; a non-collection type declares its own
        # Java iterator() (the XPath 2.0 engine's ResultSequence, AST nodes)
        return text[:dot] + '.Iterator' + text[name_end:], 'own iterator()'
    if code == 'CS1061' and n == 'IsEmpty':
        return text[:dot] + '.JavaIsEmpty()' + text[name_end:], 'IsEmpty'
    # phase5/patch_fixc_p5f.py
    if code == 'CS1061' and re.search(r'^\s*private [^\n;=(]*\b%s\s*\(' % re.escape(n), text, re.M):
        return fix_private(text, {'msg': "'%s' is inaccessible due to its protection level" % n})
    # phase5/patch_fixc_p5e.py
    if code == 'CS1061' and n == 'FillInStackTrace':
        return replace_call(lambda a, k, c: '' if not a else None), 'fillInStackTrace'
    if code == 'CS1061' and n == 'GetLocalizedMessage':
        return replace_call(lambda a, k, c: '.Message' if not a else None), 'getLocalizedMessage'
    if code == 'CS1061' and n in ('GetSystemId', 'GetPublicId') and t.split('.')[-1] == 'Location':
        return replace_call(lambda a, k, c: '.' + n[3:] if not a else None), 'Location property'
    if code == 'CS1061' and n == 'NewInstance' and t in ('Type', 'System.Type'):
        rs = receiver_start(text, dot)
        if rs is not None:
            k, close, args = call_args(text, name_end)
            if args == []:
                ADD_USINGS.add('LiquidTechnologies.Xerces.Compat')
                return (text[:rs] + 'JavaClass.NewInstance(%s)' % text[rs:dot].strip() + text[close + 1:],
                        'Class.newInstance')
    if code == 'CS1061' and n == 'PutAll' and t in DICT_TYPES:
        ADD_USINGS.add('LiquidTechnologies.Xerces.Compat')
        return text, 'Compat PutAll'
    if t in DICT_TYPES and n == 'Put':
        k, close, args = call_args(text, name_end)
        if args is not None and len(args) == 2 and not is_statement(text, dot, close):
            ADD_USINGS.add('LiquidTechnologies.Xerces.Compat')
            return text[:dot] + '.JavaPut' + text[name_end:], 'raw map put value'
    if t.startswith('Dictionary<') and n in ('Put', 'Get'):
        t = 'IDictionary'
    if code == 'CS1955' and n not in ('Keys', 'Values'):
        return replace_call(lambda a, k, c: '.' + n if not a else None), 'property used as a method'
    if code == 'CS1955':
        if n == 'Keys' and (t in DICT_TYPES or t.startswith('Dictionary')):
            return replace_call(lambda a, k, c: '.Keys.ToEnumeration()' if not a else None), 'Keys()'
        if n == 'Values':
            return replace_call(lambda a, k, c: '.Values' if not a else None), 'Values()'
        return None, 'unhandled CS1955'
    if t in DICT_TYPES:
        if n == 'Get':
            return replace_call(lambda a, k, c: '[%s]' % a[0] if len(a) == 1 else None), 'dict Get'
        if n == 'Put':
            return replace_call(lambda a, k, c: '[%s] = %s' % (a[0], a[1]) if len(a) == 2 and is_statement(text, dot, c) else None), 'dict Put'
        if n == 'Elements':
            return replace_call(lambda a, k, c: '.Values.ToEnumeration()' if not a else None), 'dict Elements'
        if n == 'KeySet':
            return replace_call(lambda a, k, c: '.Keys' if not a else None), 'dict KeySet'
    if is_list(t):
        if n in ('Get', 'ElementAt'):
            return replace_call(lambda a, k, c: '[%s]' % a[0] if len(a) == 1 else None), 'list Get'
        if n == 'Set':
            return replace_call(lambda a, k, c: '[%s] = %s' % (a[0], a[1]) if len(a) == 2 and is_statement(text, dot, c) else None), 'list Set'
        if n == 'SetElementAt':
            return replace_call(lambda a, k, c: '[%s] = %s' % (a[1], a[0]) if len(a) == 2 and is_statement(text, dot, c) else None), 'list SetElementAt'
        if n == 'InsertElementAt':
            return replace_call(lambda a, k, c: '.Insert(%s, %s)' % (a[1], a[0]) if len(a) == 2 else None), 'list InsertElementAt'
        if n == 'Elements':
            return replace_call(lambda a, k, c: '.ToEnumeration()' if not a else None), 'list Elements'
        if n == 'RemoveElement':
            return replace_call(lambda a, k, c: '.Remove(%s)' % a[0] if len(a) == 1 and is_statement(text, dot, c) else None), 'list RemoveElement'
        if n == 'AddAll':
            return replace_call(lambda a, k, c: '.AddRange(%s)' % a[0] if len(a) == 1 else None), 'list AddAll'
        if n == 'CopyInto':
            return replace_call(lambda a, k, c: '.CopyTo(%s, 0)' % a[0] if len(a) == 1 else None), 'list CopyInto'
    return None, 'unhandled %s.%s' % (t, n)


RAW_CONV = re.compile(r"Cannot implicitly convert type 'System\.Collections\.Generic\.(?P<g>List|Dictionary)<[^']*>' to 'System\.Collections\.(?P<r>ArrayList|Hashtable|IList|IDictionary)'")


def fix_void_remove(text, err):
    """Object o = map.Remove(k); (Java Map.remove returns the value) -> JavaRemove (patch_fixc_p5e.py)."""
    offs = line_offsets(text)
    ls = offs[err['line'] - 1]
    le = offs[err['line']] if err['line'] < len(offs) else len(text)
    line = text[ls:le]
    if line.count('.Remove(') != 1:
        return None, 'void conversion'
    ADD_USINGS.add('LiquidTechnologies.Xerces.Compat')
    return text[:ls] + line.replace('.Remove(', '.JavaRemove(') + text[le:], 'map remove value'


def fix_raw(text, err):
    """new List<T>(...) assigned to a raw ArrayList/Hashtable field -> new ArrayList(...)."""
    m = RAW_CONV.search(err['msg'])
    if not m:
        return None, 'not a raw collection conversion'
    offs = line_offsets(text)
    li = err['line'] - 1
    ls = offs[li]
    le = offs[li + 1] if li + 1 < len(offs) else len(text)
    raw = {'List': 'ArrayList', 'Dictionary': 'Hashtable'}[m.group('g')]
    line = text[ls:le]
    new_line, k = re.subn(r'\bnew\s+(?:System\.Collections\.Generic\.)?' + m.group('g') + r'\s*<[^()]*>\s*\(', 'new %s(' % raw, line, count=1)
    if k == 0:
        new_line, k = re.subn(r'\bnew\s*\(', 'new %s(' % raw, line, count=1)
    if k == 0:
        return None, 'raw conversion: no new expression'
    return text[:ls] + new_line + text[le:], 'raw collection'


def fix_readbyte(text, err):
    """Stream.Read(): Java InputStream.read() is Stream.ReadByte() (both return -1 at EOF)."""
    if not (re.match(r"No overload for method 'Read' takes 0 arguments", err['msg'])
            or "of 'Stream.Read(byte[], int, int)'" in err['msg']):
        return None, 'not Stream.Read()'
    offs = line_offsets(text)
    pos = offs[err['line'] - 1] + err['col'] - 1
    m = re.compile(r'Read(\s*\(\s*\))').match(text, pos)
    if not m:
        return None, 'CS1501: no Read() at the error position'
    return text[:pos] + 'ReadByte()' + text[m.end():], 'ReadByte'


def match_brace(text, i):
    """text[i] == '{' -> index of the matching '}' (skips strings, chars and comments)."""
    depth = 0
    j = i
    n = len(text)
    while j < n:
        c = text[j]
        if c == '/' and text[j + 1:j + 2] == '/':
            j = text.find('\n', j)
            if j < 0:
                return -1
            continue
        if c == '/' and text[j + 1:j + 2] == '*':
            j = text.find('*/', j) + 2
            continue
        if c in '"\'':
            q = c
            j += 1
            while j < n and text[j] != q:
                j += 2 if text[j] == '\\' else 1
        elif c == '{':
            depth += 1
        elif c == '}':
            depth -= 1
            if depth == 0:
                return j
        j += 1
    return -1


def enclosing_class(text, pos):
    """(start of body '{', end '}') of the innermost class/struct whose body contains pos."""
    best = None
    for m in re.finditer(r'\b(?:class|struct)\s+\w+[^{;]*\{', text[:pos]):
        b = m.end() - 1
        e = match_brace(text, b)
        if e > pos and (best is None or b > best[0]):
            best = (b, e)
    return best


def fix_outer(text, err):
    """CS0038/CS0120: prefix the member with 'outer.' (only in a class that declares an 'outer' field)."""
    offs = line_offsets(text)
    pos = offs[err['line'] - 1] + err['col'] - 1
    if not re.match(r'[A-Za-z_@]', text[pos:pos + 1]) or text[pos - 1:pos] == '.':
        return None, 'outer: not an unqualified name'
    cls = enclosing_class(text, pos)
    if not cls:
        return None, 'outer: no enclosing class'
    own = text[cls[0]:cls[1]]
    first_nested = re.search(r'\b(?:class|struct|interface)\s+\w+', own)
    head = own[:first_nested.start()] if first_nested else own
    if not re.search(r'private readonly [\w.]+ outer;', head):
        return None, 'outer: the enclosing class has no outer field'
    if re.match(r'this\b', text[pos:]):
        return None, 'outer: this'
    return text[:pos] + 'outer.' + text[pos:], 'outer'


def block_end_from(text, pos):
    """End of the innermost '{...}' block containing pos."""
    depth = 0
    j = pos - 1
    while j >= 0:
        c = text[j]
        if c == '}':
            depth += 1
        elif c == '{':
            if depth == 0:
                return match_brace(text, j)
            depth -= 1
        j -= 1
    return -1


def unmatched_open_paren(text, pos):
    depth = 0
    j = pos - 1
    while j >= 0:
        c = text[j]
        if c == ')':
            depth += 1
        elif c == '(':
            if depth == 0:
                return j
            depth -= 1
        elif c in ';{}':
            return -1
        j -= 1
    return -1


def statement_end(text, k):
    """End of the statement starting at k (a block or up to its ';')."""
    while text[k] in ' \t\r\n':
        k += 1
    if text[k] == '{':
        return match_brace(text, k)
    depth = 0
    while k < len(text):
        c = text[k]
        if c in '([':
            depth += 1
        elif c in ')]':
            depth -= 1
        elif c == '{':
            k = match_brace(text, k)
        elif c == ';' and depth == 0:
            return k
        k += 1
    return -1


def fix_shadow(text, err):
    """CS0136: rename a nested-scope local that shadows a later local of an enclosing scope."""
    m = re.match(r"A local or parameter named '(\w+)' cannot be declared in this scope", err['msg'])
    if not m:
        return None, 'CS0136 message'
    name = m.group(1)
    offs = line_offsets(text)
    pos = offs[err['line'] - 1] + err['col'] - 1
    if not text.startswith(name, pos):
        return None, 'CS0136: name not at position'
    op = unmatched_open_paren(text, pos)
    if op >= 0 and re.search(r'\b(for|foreach|catch|using)\s*$', text[:op]):
        cp = match_paren(text, op)
        end = statement_end(text, cp + 1)
    else:
        end = block_end_from(text, pos)
    if end < 0:
        return None, 'CS0136: no scope end'
    k = 1
    while re.search(r'\b%s%d\b' % (name, k), text):
        k += 1
    new = '%s%d' % (name, k)
    scope = text[pos:end]

    def ren(m):
        # 'name :' is a named argument or a label only after '(' / ',' or at a statement start
        # (phase7/patch_renameternary.py); in a ternary it is a use.
        if re.match(r'\s*:(?!:)', scope[m.end():]):
            before = scope[:m.start()].rstrip()
            if not before or before[-1] in '(,;{}':
                return m.group(0)
        return new
    scope = re.sub(r'(?<![\w.$"])%s\b' % re.escape(name), ren, scope)
    return text[:pos] + scope + text[end:], 'rename %s' % new


def fix_private(text, err):
    """CS0122: a private member of a nested class used by its outer class (legal in Java)."""
    m = re.match(r"'([\w.]+?)(?:\(([^']*)\))?' is inaccessible due to its protection level", err['msg'])
    if not m:
        return None, 'CS0122 message'
    parts = m.group(1).split('.')
    name = parts[-1]
    decls = [d for d in re.finditer(r'^(\s*)private (?=[^\n;=(]*\b%s\b\s*[;=({\n])' % re.escape(name), text, re.M)]
    if len(decls) > 1 and m.group(2) is not None:  # phase8/patch_privoverload.py
        want = [t.strip() for t in m.group(2).split(',') if t.strip()]

        def param_types(d):
            pm = re.compile(r'[^\n;=(]*\b%s\s*\(([^)]*)\)' % re.escape(name)).match(text, d.end())
            if not pm:
                return None
            return [p.strip().rsplit(None, 1)[0] for p in pm.group(1).split(',') if p.strip()]
        decls = [d for d in decls if param_types(d) == want]
    if len(decls) != 1:
        return None, 'CS0122: %d declarations of %s' % (len(decls), name)
    d = decls[0]
    return text[:d.start()] + d.group(1) + 'internal ' + text[d.end():], 'private -> internal'


def switch_label_section(text, pos):
    """(index after the label's ':' , end of the switch body '}') for a case label at pos."""
    colon = text.find(':', pos)
    end = block_end_from(text, pos)
    return colon + 1, end


def next_label(text, start, end):
    """First case/default label at the switch body's own level in text[start:end]."""
    j = start
    while j < end:
        c = text[j]
        if c == '{':
            j = match_brace(text, j) + 1
            continue
        if c in '"\'':
            q = c
            j += 1
            while j < end and text[j] != q:
                j += 2 if text[j] == '\\' else 1
            j += 1
            continue
        if c == '/' and text[j + 1:j + 2] == '/':
            j = text.find('\n', j)
            continue
        m = re.compile(r'\b(case\s+([^:]+?)|default)\s*:(?!:)').match(text, j)
        if m and (j == 0 or not (text[j - 1].isalnum() or text[j - 1] == '_')):
            return m
        j += 1
    return None


def fix_switch(text, err):
    """CS8070 final section falls out of the switch -> break; CS0163 fall-through -> goto case."""
    offs = line_offsets(text)
    pos = offs[err['line'] - 1] + err['col'] - 1
    start, end = switch_label_section(text, pos)
    if end < 0:
        return None, 'switch: no end'
    if err['code'] == 'CS8070':
        ins = end
        ls = text.rfind('\n', 0, pos) + 1
        indent = re.match(r'[ \t]*', text[ls:]).group(0) + '    '
        line_start = text.rfind('\n', 0, end) + 1
        return text[:line_start] + indent + 'break; // PORT: Java falls out of the switch\n' + text[line_start:], 'break'
    lab = next_label(text, start, end)
    if not lab:
        return None, 'switch: no next label'
    target = 'goto default;' if lab.group(1) == 'default' else 'goto case %s;' % lab.group(2).strip()
    ls = text.rfind('\n', 0, lab.start()) + 1
    indent = re.match(r'[ \t]*', text[ls:]).group(0) + '    '
    return text[:ls] + indent + target + ' // PORT: Java falls through\n' + text[ls:], 'goto case'


def fix_catch(text, err):
    """CS0160: a catch clause that the previous one already covers (RuntimeException -> Exception)."""
    offs = line_offsets(text)
    pos = offs[err['line'] - 1] + err['col'] - 1
    c = text.rfind('catch', 0, pos + 1)
    if c < 0 or pos - c > 80:
        return None, 'catch not found'
    b = text.find('{', c)
    e = match_brace(text, b)
    ls = text.rfind('\n', 0, c) + 1
    indent = re.match(r'[ \t]*', text[ls:]).group(0)
    cover = re.search(r"super type \('(?:[\w.]+\.)?(\w+)'\)", err['msg'])
    if cover and cover.group(1) != 'Exception':
        # Java's exception types are unrelated where the .NET ones they map to are not
        # (IndexOutOfBoundsException -> ArgumentOutOfRangeException, a subclass of ArgumentException):
        # the clause goes before the one that covers it, as Java tells them apart.
        return move_catch(text, c, b, e, cover.group(1))
    prev = text[ls:c]
    comment = '// PORT: Java catch for checked exceptions; RuntimeException maps to Exception, so the clause above covers it.'
    after = text[e + 1:]
    nl = after.find('\n')
    rest = after[:nl].strip() if nl >= 0 else after.strip()
    tail = after[nl:] if nl >= 0 else ''
    if prev.strip() == '}':
        # '} catch (...) {...} finally {' style: keep the '}' and move what follows to its own line
        head = text[:c].rstrip()
        if rest:
            return head + '\n' + indent + comment + '\n' + indent + rest + tail, 'catch removed'
        return head + '\n' + indent + comment + tail, 'catch removed'
    if rest:
        return text[:ls] + indent + comment + '\n' + indent + rest + tail, 'catch removed'
    return text[:ls] + indent + comment + tail, 'catch removed'


def move_catch(text, c, b, e, cover):
    """CS0160 where the covering clause is not Exception: move the clause text[c:e+1] ahead of it."""
    m = None
    for m in re.finditer(r'\bcatch\s*\(\s*(?:[\w.]+\.)?%s\b' % re.escape(cover), text[:c]):
        pass
    if m is None:
        return None, 'covering catch not found'
    p = m.start()
    nl = text.find('\n', b)
    body_indent = re.match(r'[ \t]*', text[nl + 1:]).group(0)
    clause = (text[c:b + 1] + '\n' + body_indent + '// PORT: before the ' + cover + ' clause, which covers '
              'the .NET type (Java\'s exception types are unrelated)' + text[b + 1:e + 1])
    # remove the clause (and the spaces after it on its line, or its line if nothing else is left)
    end = e + 1
    while end < len(text) and text[end] in ' \t':
        end += 1
    ls = text.rfind('\n', 0, c) + 1
    if text[ls:c].strip() == '' and text[end:end + 1] in ('\r', '\n', ''):
        if text[end:end + 2] == '\r\n':
            end += 2
        elif text[end:end + 1] == '\n':
            end += 1
        text = text[:ls] + text[end:]
    else:
        text = text[:c] + text[end:]
    pls = text.rfind('\n', 0, p) + 1
    if text[pls:p].strip() == '':
        eol = '\r\n' if '\r\n' in text else '\n'
        return text[:p] + clause + eol + text[pls:p] + text[p:], 'catch moved'
    return text[:p] + clause + ' ' + text[p:], 'catch moved'


def fix_bool_eq(text, err):
    """CS0019 'object == bool': Java compared with Boolean.TRUE/FALSE."""
    if "of type 'object' and 'bool'" not in err['msg']:
        return None, 'CS0019 other'
    offs = line_offsets(text)
    ls = offs[err['line'] - 1]
    le = offs[err['line']] if err['line'] < len(offs) else len(text)
    line = text[ls:le]
    expr = r'((?:[\w.]+)(?:\[[^\]]*\])?(?:\([^()]*\))?)'
    new, k = re.subn(expr + r'\s*==\s*(true|false)\b', lambda m: '%s.Equals(%s)' % (m.group(2), m.group(1)), line, count=1)
    if k == 0:
        new, k = re.subn(expr + r'\s*!=\s*(true|false)\b', lambda m: '!%s.Equals(%s)' % (m.group(2), m.group(1)), line, count=1)
    if k == 0:
        return None, 'CS0019 pattern'
    return text[:ls] + new + text[le:], 'bool Equals'


def fix_args(text, err):
    """CS1503 on List<T>.Remove(int) and new IndexOutOfRangeException(int); Java's
    new Double(String)/new Float(String) and new String(byte[])."""
    offs = line_offsets(text)
    pos = offs[err['line'] - 1] + err['col'] - 1
    op = unmatched_open_paren(text, pos + 1)
    if op < 0:
        return None, 'CS1503: no call'
    before = text[:op]
    m = re.match(r"Argument 1: cannot convert from 'string' to '(double|float)'", err['msg'])
    if m:
        nm = re.search(r'\bnew\s+%s\?\s*$' % m.group(1), before)
        if nm:
            ADD_USINGS.add('LiquidTechnologies.Xerces.Compat')
            return text[:nm.start()] + ('JavaDouble.Parse' if m.group(1) == 'double' else 'JavaFloat.Parse') + text[op:], 'new Double(String)'
        return None, 'CS1503 string to number'
    if err['msg'].startswith("Argument 1: cannot convert from 'sbyte[]' to 'char*'"):
        nm = re.search(r'\bnew\s+string\s*$', before)
        if nm:
            ADD_USINGS.add('LiquidTechnologies.Xerces.Compat')
            return text[:nm.start()] + 'JavaString.NewString' + text[op:], 'new String(byte[])'
        return None, 'CS1503 bytes'
    m = re.match(r"Argument 1: cannot convert from 'int' to '([^']+)'", err['msg'])
    if not m:
        return None, 'CS1503 other'
    if m.group(1) == 'string' and re.search(r'new\s+IndexOutOfRangeException\s*$', before):
        cp = match_paren(text, op)
        arg = text[op + 1:cp]
        return text[:op + 1] + '"Array index out of range: " + ' + arg + text[cp:], 'index message'
    rm = re.search(r'\.\s*Remove\s*$', before)
    if rm:
        cp = match_paren(text, op)
        stmt = re.match(r'\s*;', text[cp + 1:]) and re.search(r'(^|[;{}])\s*[\w.\[\]]+$', before[:rm.start()].rstrip() or ';')
        return text[:rm.start()] + ('.RemoveAt' if stmt else '.JavaRemoveAt') + text[op:], 'Remove(int)'
    return None, 'CS1503 unhandled'


def fix_type_access(text, err):
    """CS0050/0051/0052: a private nested type used by a wider member -> make the type internal."""
    m = re.search(r"type '([\w.]+)' is less accessible", err['msg'])
    if not m:
        return None, 'access message'
    name = m.group(1).split('.')[-1]
    decls = list(re.finditer(r'^(\s*)private ((?:sealed |abstract |static )*(?:class|interface|struct) %s\b)' % re.escape(name), text, re.M))
    if len(decls) != 1:
        return None, '%d private declarations of %s' % (len(decls), name)
    d = decls[0]
    return text[:d.start()] + d.group(1) + 'internal ' + d.group(2) + text[d.end():], 'type access'


TYPE_ACCESS_NOTE = ' // PORT: public in C#: a wider member signature uses it (Java: narrower access).'


def widen_type(text, qname):
    """text with the non-public declaration of type qname (Outer.Inner or Name) made public, or None."""
    name = qname.split('.')[-1]
    decl = re.compile(r'^(\s*)(?:internal |protected internal |protected |private )((?:sealed |abstract |static )*(?:class|interface|struct|enum) %s\b[^\n]*)' % re.escape(name), re.M)
    ds = list(decl.finditer(text))
    if len(ds) != 1:
        return None
    d = ds[0]
    return text[:d.start()] + d.group(1) + 'public ' + d.group(2) + TYPE_ACCESS_NOTE + text[d.end():]


def fix_type_access_wide(text, err, path):
    """CS0050/0051/0052 for an internal type, here or in another file: make it public."""
    import os
    m = re.search(r"type '([\w.<>, ]+)' is less accessible", err['msg'])
    if not m:
        return None, 'access message'
    names = [n for n in re.findall(r'[\w.]+', m.group(1)) if n[:1].isupper() and n.split('.')[-1] not in ('Dictionary', 'List', 'HashSet', 'String')]
    for qname in names:
        new = widen_type(text, qname)
        if new is not None:
            return new, 'type made public'
        parts = qname.split('.')
        fname = (parts[0] if len(parts) > 1 else parts[-1]) + '.cs'
        root = os.path.dirname(path)
        cands = []
        for r, _d, fs in os.walk(os.path.dirname(os.path.dirname(root)) if len(parts) > 1 else root):
            if fname in fs and os.sep + 'obj' not in r and os.sep + 'bin' not in r:
                cands.append(os.path.join(r, fname))
        if not cands:
            for r, _d, fs in os.walk(SRC_ROOT):
                if fname in fs and os.sep + 'obj' not in r and os.sep + 'bin' not in r:
                    cands.append(os.path.join(r, fname))
        for c in cands:
            raw = open(c, encoding='utf-8-sig', newline='').read()
            crlf = '\r\n' in raw
            other = widen_type(raw.replace('\r\n', '\n'), qname)
            if other is not None:
                if crlf:
                    other = other.replace('\n', '\r\n')
                open(c, 'w', encoding='utf-8', newline='').write(other)
                return text, 'type made public in %s' % os.path.basename(c)
            if TYPE_ACCESS_NOTE.strip() in raw:
                return text, 'type already public'
    return None, 'no non-public declaration of %s' % names


def fix_hides(text, err):
    """CS0108: Java hiding of an inherited (static) member -> 'new'."""
    offs = line_offsets(text)
    ls = offs[err['line'] - 1]
    le = offs[err['line']] if err['line'] < len(offs) else len(text)
    line = text[ls:le]
    new = re.sub(r'^(\s*(?:public |protected internal |protected |internal |private )?)', r'\1new ', line, count=1)
    if new == line or ' new new ' in new:
        return None, 'no declaration'
    return text[:ls] + new + text[le:], 'new (hides inherited member)'


def fix_cross_assembly_override(text, err):
    """CS0507 overriding a 'protected internal' member of another assembly -> 'protected' (phase9/patch_fixc_p9.py)."""
    if "inherited member" not in err['msg'] or "'protected internal'" not in err['msg']:
        return None, 'n/a'
    offs = line_offsets(text)
    ls = offs[err['line'] - 1]
    le = offs[err['line']] if err['line'] < len(offs) else len(text)
    line = text[ls:le]
    new = re.sub(r'^(\s*)protected internal (override|sealed override)\b', r'\1protected \2', line, count=1)
    if new == line:
        return None, 'no protected internal override'
    return text[:ls] + new + text[le:], 'protected (override of another assembly)'


def fix_discard(text, err):
    """CS0201: 'r.P;' (a Java getter called for its side effects, now a property read) -> '_ = r.P;'."""
    offs = line_offsets(text)
    ls = offs[err['line'] - 1]
    le = offs[err['line']] if err['line'] < len(offs) else len(text)
    line = text[ls:le]
    mm = re.match(r'(\s*)([\w.]+)\s*;', line)
    if not mm:
        return None, 'not a member read'
    return text[:ls] + mm.group(1) + '_ = ' + line[mm.start(2):] + text[le:], 'discard'


sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import portenv  # noqa: E402
SRC_ROOT = os.path.join(portenv.REPO, 'src')
_type_files = {}
CURRENT_PATH = None   # the file being fixed (main loop); resolves duplicated short names
CURRENT_TEXT = ''


def type_source(type_name):
    """The text of the .cs file declaring the class/interface type_name (short name), or ''.
    Several files may declare it (dom.TextImpl, impl.xs.opti.TextImpl): prefer the one in the
    folder of the file being fixed, then one whose namespace it imports (phase6/patch_typesource.py)."""
    import os
    if type_name not in _type_files:
        found = []
        decl = re.compile(r'\b(?:class|interface)\s+%s\b' % re.escape(type_name))
        for root, _dirs, files in os.walk(SRC_ROOT):
            if os.sep + 'obj' in root or os.sep + 'bin' in root:
                continue
            for f in files:
                if f == type_name + '.cs':
                    p = os.path.join(root, f)
                    t = open(p, encoding='utf-8-sig').read()
                    if decl.search(t):
                        found.append((p, t))
        _type_files[type_name] = found
    found = _type_files[type_name]
    if not found:
        return ''
    if len(found) > 1 and CURRENT_PATH:
        here = os.path.normcase(os.path.dirname(os.path.abspath(CURRENT_PATH)))
        for p, t in found:
            if os.path.normcase(os.path.dirname(os.path.abspath(p))) == here:
                return t
        usings = set(re.findall(r'^using\s+([\w.]+)\s*;', CURRENT_TEXT, re.M))
        for p, t in found:
            nsm = re.search(r'^namespace\s+([\w.]+)', t, re.M)
            if nsm and nsm.group(1) in usings:
                return t
    return found[0][1]


_const_owner = None
_const_ns = {}
ADD_USINGS = set()


def const_owners(name):
    """The <Interface>Constants classes under SRC_ROOT that declare the constant name."""
    global _const_owner
    if _const_owner is None:
        import os
        _const_owner = defaultdict(set)
        cls = re.compile(r'\bclass\s+(\w+Constants)\b')
        decl = re.compile(r'\b(?:const|static\s+readonly)\s+[\w.<>\[\]]+\s+([A-Z][A-Z0-9_]*)\s*=')
        for root, _dirs, files in os.walk(SRC_ROOT):
            if os.sep + 'obj' in root or os.sep + 'bin' in root:
                continue
            for f in files:
                if f.endswith('.cs'):
                    t = open(os.path.join(root, f), encoding='utf-8-sig').read()
                    nsm = re.search(r'^namespace\s+([\w.]+)', t, re.M)
                    for cm in cls.finditer(t):
                        if nsm:
                            _const_ns[cm.group(1)] = nsm.group(1)
                        end = match_brace(t, t.index('{', cm.end()))
                        for dm in decl.finditer(t, cm.end(), end):
                            _const_owner[dm.group(1)].add(cm.group(1))
    return _const_owner.get(name, set())


NARROW = re.compile(r"Cannot implicitly convert type '(?:int|uint|long)' to '(?P<t>char|short|sbyte|byte)'")


def type_and_outer_source(t, text):
    """Source text that declares type t (simple, outer type's file for a nested type, and the
    current file for a nested type of it) (patch_fixc_p5g.py)."""
    parts = t.split('.')
    srcs = [type_source(parts[-1])]
    if len(parts) > 1:
        srcs.append(type_source(parts[0]))
        cm = re.search(r'\bclass\s+%s\b[^{]*\{' % re.escape(parts[-1]), text)
        if cm:
            srcs.append(text[cm.end() - 1:match_brace(text, cm.end() - 1) + 1])
    return '\n'.join(s for s in srcs if s)


def fix_local_hides_field(text, err):
    """CS0844: a field used before a later local of the same name -> this.X (patch_fixc_p5h.py)."""
    m = re.match(r"Cannot use local variable '(\w+)' before it is declared", err['msg'])
    if not m:
        return None, 'CS0844 message'
    pos = line_offsets(text)[err['line'] - 1] + err['col'] - 1
    if not text.startswith(m.group(1), pos) or text[pos - 1] == '.':
        return None, 'CS0844: name not at column'
    return text[:pos] + 'this.' + text[pos:], 'field before local -> this.'


def fix_index(text, err):
    """CS0021 x[i] on a class declaring CharAt/ElementAt -> the call (patch_fixc_p5g.py)."""
    m = re.match(r"Cannot apply indexing with \[\] to an expression of type '([\w.]+)'", err['msg'])
    if not m:
        return None, 'CS0021 message'
    src = type_and_outer_source(m.group(1), text)
    meth = next((mm for mm in ('CharAt', 'ElementAt') if re.search(r'\b%s\s*\(\s*int\b' % mm, src)), None)
    if not meth:
        return None, 'CS0021: no CharAt/ElementAt on %s' % m.group(1)
    offs = line_offsets(text)
    pos = offs[err['line'] - 1] + err['col'] - 1
    im = re.match(r'[\w.]+(?:\(\))?\s*\[', text[pos:])
    if not im:
        return None, 'CS0021: no indexer at column'
    open_ = pos + im.end() - 1
    depth, j = 0, open_
    while j < len(text):
        if text[j] == '[':
            depth += 1
        elif text[j] == ']':
            depth -= 1
            if depth == 0:
                break
        j += 1
    return text[:open_] + '.%s(' % meth + text[open_ + 1:j] + ')' + text[j + 1:], 'index -> %s' % meth


def receiver_start(text, end):
    """Start of the member-access receiver ending at 'end' (identifiers, dots and balanced call
    parentheses: a.b, JavaClass.ForName(x)), or None (patch_classforname.py)."""
    j = end
    while True:
        k = j
        if k > 0 and text[k - 1] == ')':
            depth = 0
            k -= 1
            while k >= 0:
                if text[k] == ')':
                    depth += 1
                elif text[k] == '(':
                    depth -= 1
                    if depth == 0:
                        break
                k -= 1
            if k < 0:
                return None
        m = re.search(r'[\w]+$', text[:k])
        if not m:
            return None if k == end else k
        start = m.start()
        if start > 0 and text[start - 1] == '.':
            j = start - 1
            continue
        return start


def fix_misc5c(text, err):
    """Phase 5 rules (6), see patch_fixc_p5f.py."""
    offs = line_offsets(text)
    ls = offs[err['line'] - 1]
    le = offs[err['line']] if err['line'] < len(offs) else len(text)
    line = text[ls:le]
    msg, code = err['msg'], err['code']
    col = err['col'] - 1
    if code == 'CS0117':
        m = re.match(r"'([\w.]+)' does not contain a definition for '(\w+)'", msg)
        if m:
            cls, name = m.group(1).split('.')[-1], m.group(2)
            if re.search(r'\bstatic\b[^\n;=]*\bGet%s\s*\(\s*\)' % re.escape(name), type_source(cls)):
                new = re.sub(r'\b%s\s*\.\s*%s\b(?!\s*\()' % (re.escape(cls), name), '%s.Get%s()' % (cls, name), line, count=1)
                if new != line:
                    return text[:ls] + new + text[le:], 'static getter'
        return None, 'n/a'
    if code == 'CS0221':
        new = re.sub(r'\((char|short|sbyte|byte)\)\s*(-?\s*\w+)', r'unchecked((\1) \2)', line, count=1)
        return (text[:ls] + new + text[le:], 'unchecked constant cast') if new != line else (None, 'CS0221')
    if code in ('CS0266', 'CS0029'):
        m = NARROW.match(msg)
        if not m:
            return None, 'n/a'
        t = m.group('t')
        body = line.rstrip('\n')
        ind = body[:len(body) - len(body.lstrip())]
        s = body.strip()
        cm = re.match(r'^([\w.\[\]]+)\s*(\||&|\^|\+|-|\*|/|%|<<|>>)=\s*(.+);$', s)
        if cm:
            new = '%s%s = unchecked((%s)(%s %s (%s)));' % (ind, cm.group(1), t, cm.group(1), cm.group(2), cm.group(3))
            return text[:ls] + new + '\n' + text[le:], 'narrowing compound assignment'
        rm = re.match(r'^return\s+(.+);$', s)
        if rm:
            return text[:ls] + '%sreturn unchecked((%s)(%s));\n' % (ind, t, rm.group(1)) + text[le:], 'narrowing return'
        am = re.match(r'^((?:[\w.<>\[\]]+\s+)*[\w.\[\]]+\s*=)\s*([^=].*);$', s)
        if am and '=' not in re.sub(r'\([^()]*\)', '', am.group(2)):  # not 'char a=0,b=0;'
            return text[:ls] + '%s%s unchecked((%s)(%s));\n' % (ind, am.group(1), t, am.group(2)) + text[le:], 'narrowing assignment'
        return None, 'narrowing: unrecognised statement'
    if code == 'CS1503':
        if re.search(r"cannot convert from '[\w.]+\[\]' to 'System\.Type'", msg):
            new = re.sub(r'\.ToArray\(\s*new\s+([\w.]+)\s*\[[^\]]*\]\s*\)', r'.ToArray(typeof(\1))', line, count=1)
            if new != line:
                return text[:ls] + new + text[le:], 'toArray(T[]) -> ToArray(typeof(T))'
        if "cannot convert from 'System.Text.StringBuilder' to 'char*'" in msg:
            new = re.sub(r'\bnew\s+string\s*\(\s*([\w.]+)\s*\)', r'\1.ToString()', line, count=1)
            if new != line:
                return text[:ls] + new + text[le:], 'new String(StringBuffer)'
        return None, 'n/a'
    if code in ('CS7036', 'CS1729'):
        m = re.match(r"There is no argument given that corresponds to the required parameter '\w+' of '([\w.]+)\.(\w+)\.\2\((\w+),", msg)
        m2 = re.match(r"'([\w.]+)\.(\w+)' does not contain a constructor that takes", msg)
        if m2 and re.search(r'\b%s\s*\(\s*%s\s+outer\b' % (re.escape(m2.group(2)), re.escape(m2.group(1).split('.')[-1])), text):
            m = m2
        if m and (m is m2 or m.group(3) == m.group(1).split('.')[-1]):
            new = re.sub(r'(\bnew\s+(?:[\w.]+\.)?%s\s*\()' % re.escape(m.group(2)), r'\1this, ', line, count=1)
            if new != line:
                return text[:ls] + new + text[le:], 'inner class outer instance'
        return None, 'n/a'
    return None, 'n/a'


def fix_iface_const(text, err):
    """CS0117 'C' does not contain a definition for 'NAME': NAME is an interface constant."""
    m = re.match(r"'([^']+)' does not contain a definition for '([A-Z][A-Z0-9_]*)'", err['msg'])
    if not m:
        return None, 'other'
    cls, name = m.group(1).split('.')[-1], m.group(2)
    src = type_source(cls)
    owners = [o for o in const_owners(name) if re.search(r'\b%s\b' % re.escape(o[:-len('Constants')]), src)]
    if not owners and len(const_owners(name)) == 1:
        owners = sorted(const_owners(name))  # single declaring class (phase5/patch_fixc_p5f.py)
    if len(owners) != 1:
        return None, 'constant owner not unique: %s' % sorted(const_owners(name))
    offs = line_offsets(text)
    ls = offs[err['line'] - 1]
    le = offs[err['line']] if err['line'] < len(offs) else len(text)
    line = text[ls:le]
    new = re.sub(r'\b%s\s*\.\s*%s\b' % (re.escape(cls), name), owners[0] + '.' + name, line, count=1)
    if new == line:
        return None, 'no C.NAME on line'
    if owners[0] in _const_ns:
        ADD_USINGS.add(_const_ns[owners[0]])
    return text[:ls] + new + text[le:], 'interface constant'


def fix_not_const(text, err):
    """CS0133: 'const T X = <not constant>;' -> 'static readonly T X = ...;'."""
    offs = line_offsets(text)
    ls = offs[err['line'] - 1]
    le = offs[err['line']] if err['line'] < len(offs) else len(text)
    line = text[ls:le]
    new = re.sub(r'\bconst\s+', 'static readonly ', line, count=1)
    if new == line:
        return None, 'no const on line'
    return text[:ls] + new + text[le:], 'const -> static readonly'


GENERIC_TARGET = re.compile(r"Argument (?P<n>\d+): cannot convert from '(?:System\.Collections\.)?(?P<f>Hashtable|IDictionary|ArrayList|IList|ICollection)' to '(?P<t>System\.Collections\.Generic\.(?:Dictionary|List|HashSet)<.*>)'$")


def fix_misc5b(text, err):
    """CS1501/CS1503 Phase 5 rules (see patch_fixc_p5d.py)."""
    offs = line_offsets(text)
    ls = offs[err['line'] - 1]
    le = offs[err['line']] if err['line'] < len(offs) else len(text)
    line = text[ls:le]
    msg = err['msg']
    col = err['col'] - 1
    if err['code'] == 'CS1501':
        m = re.match(r"No overload for method '(Add|ToArray)' takes (\d) arguments", msg)
        if m and m.group(1) == 'Add' and m.group(2) == '2' and line.count('.Add(') == 1:
            return text[:ls] + line.replace('.Add(', '.Insert(') + text[le:], 'list add(i, e) -> Insert'
        if m and m.group(1) == 'ToArray' and m.group(2) == '1':
            i = line.find('.ToArray(', col if line.find('.ToArray(', col) >= 0 else 0)
            if i >= 0:
                k = ls + i + len('.ToArray')
                kk, close, args = call_args(text, k)
                if args is not None and len(args) == 1:
                    return text[:k] + '()' + text[close + 1:], 'toArray(T[]) -> ToArray()'
        return None, 'other CS1501'
    if err['code'] == 'CS1503':
        m = GENERIC_TARGET.match(msg)
        if m:
            target = m.group('t')  # fully qualified names are valid C#
            return text[:ls + col] + '(%s) ' % target + text[ls + col:], 'cast to generic collection'
        # netstandard2.0/net48 name the byte[] overload; net8.0 (multi-targeted tests) may report the int one first
        if ("Argument 1: cannot convert from 'string' to 'byte[]'" in msg
                or "Argument 1: cannot convert from 'string' to 'int'" in msg):
            i = line.rfind('new BigInteger(', 0, col + 1)
            if i >= 0:
                return text[:ls + i] + 'JavaBigInteger.Parse(' + text[ls + i + len('new BigInteger('):], 'new BigInteger(String)'
        return None, 'other CS1503'
    return None, 'n/a'


def fix_misc5(text, err):
    """Phase 5 rules: .Count on a non-collection, Object.clone(). None when not applicable."""
    offs = line_offsets(text)
    ls = offs[err['line'] - 1]
    le = offs[err['line']] if err['line'] < len(offs) else len(text)
    line = text[ls:le]
    msg = err['msg']
    if err['code'] == 'CS1061' and re.match(r"'[\w.]+' does not contain a definition for 'Count'", msg):
        col = err['col'] - 1
        if line[col:col + 5] == 'Count' and not re.match(r"'(List|Dictionary|HashSet|ArrayList|Hashtable|ICollection|IList|IDictionary|Stack|Queue)\b", msg):
            new = line[:col] + 'Size()' + line[col + 5:]
            return text[:ls] + new + text[le:], 'Count -> Size()'
    if err['code'] == 'CS0103' and msg.startswith("The name 'Clone' does not exist"):
        new = re.sub(r'(?<![\w.])Clone\s*\(\s*\)', 'MemberwiseClone()', line, count=1)
        if new != line:
            return text[:ls] + new + text[le:], 'clone() -> MemberwiseClone()'
    if err['code'] == 'CS0117' and re.search(r"does not contain a definition for 'Clone'$", msg):
        new = re.sub(r'\bbase\.Clone\s*\(\s*\)', 'base.MemberwiseClone()', line, count=1)
        if new != line:
            return text[:ls] + new + text[le:], 'super.clone() -> MemberwiseClone()'
    return None, 'not a phase 5 rule'


def fix_prop_setter(text, err):
    """CS1061 on 'r.P = v;': j2cs turned r.setP(v) into a property that r's type does not have."""
    m = re.match(r"'([^']+)' does not contain a definition for '(\w+)'", err['msg'])
    if not m:
        return None, 'other'
    name = m.group(2)
    offs = line_offsets(text)
    ls = offs[err['line'] - 1]
    le = offs[err['line']] if err['line'] < len(offs) else len(text)
    line = text[ls:le]
    mm = re.search(r'\.\s*%s\s*=(?!=)\s*(.*?);' % name, line)
    if not mm:
        sm = re.search(r'\.\s*%s\s*\((.*)\)\s*;' % name, line) if re.match(r'Set[A-Z]', name) else None
        if sm and ',' not in sm.group(1):
            prop = name[3:]
            # isX()/setX(boolean) became the property IsX
            if re.search(r'\bbool\s+Is%s\s*\{' % prop, type_source(m.group(1).split('.')[-1])):
                prop = 'Is' + prop
            new = line[:sm.start()] + '.%s = %s;' % (prop, sm.group(1).strip()) + line[sm.end():]
            return text[:ls] + new + text[le:], 'SetP() -> property'
        return None, 'not an assignment'
    new = line[:mm.start()] + '.Set%s(%s);' % (name, mm.group(1)) + line[mm.end():]
    return text[:ls] + new + text[le:], 'property -> SetP()'


def main():
    errs = defaultdict(dict)
    for raw in sys.stdin:
        m = ERR.match(raw.rstrip('\r\n'))
        if not m or m.group('code') not in ('CS1061', 'CS1955', 'CS0411', 'CS1929', 'CS0029', 'CS0266', 'CS0038', 'CS1501', 'CS0120', 'CS7036', 'CS0136', 'CS0122', 'CS8070', 'CS0163', 'CS0160', 'CS0019', 'CS1503', 'CS0050', 'CS0051', 'CS0052', 'CS0201', 'CS0117', 'CS0133', 'CS0108', 'CS0103', 'CS0221', 'CS0021', 'CS1729', 'CS0844', 'CS0507'):
            continue
        if m.group('code') in ('CS0029', 'CS0266') and not RAW_CONV.search(m.group('msg')) \
                and not m.group('msg').startswith("Cannot implicitly convert type 'void'") \
                and not NARROW.match(m.group('msg')):
            continue
        e = {'line': int(m.group('line')), 'col': int(m.group('col')), 'code': m.group('code'), 'msg': m.group('msg')}
        errs[m.group('file')][(e['line'], e['col'])] = e
    total = 0
    global CURRENT_PATH, CURRENT_TEXT
    for path, es in errs.items():
        raw = open(path, encoding='utf-8-sig', newline='').read()
        crlf = '\r\n' in raw
        text = raw.replace('\r\n', '\n')
        CURRENT_PATH, CURRENT_TEXT = path, text
        changed = False
        for key in sorted(es, reverse=True):
            e = es[key]
            new = None
            if e['code'] in ('CS0117', 'CS0221', 'CS0266', 'CS0029', 'CS1503', 'CS7036', 'CS1729'):
                new, what = fix_misc5c(text, e)  # phase5/patch_fixc_p5f.py
            if new is not None:
                pass
            elif e['code'] in ('CS1061', 'CS0103', 'CS0117'):
                new, what = fix_misc5(text, e)
            elif e['code'] == 'CS1501' and re.match(r"No overload for method '(Add|ToArray)'", e['msg']):
                new, what = fix_misc5b(text, e)
            if new is not None:
                pass
            elif e['code'] == 'CS0103':
                new, what = None, 'unknown name'
            elif e['code'] in ('CS0038', 'CS0120'):
                new, what = fix_outer(text, e)
            elif e['code'] in ('CS1501', 'CS7036'):
                new, what = fix_readbyte(text, e)
            elif e['code'] == 'CS0021':
                new, what = fix_index(text, e)
            elif e['code'] == 'CS0844':
                new, what = fix_local_hides_field(text, e)
            elif e['code'] == 'CS0136':
                new, what = fix_shadow(text, e)
            elif e['code'] == 'CS0122':
                new, what = fix_private(text, e)
            elif e['code'] in ('CS8070', 'CS0163'):
                new, what = fix_switch(text, e)
            elif e['code'] == 'CS0160':
                new, what = fix_catch(text, e)
            elif e['code'] in ('CS0050', 'CS0051', 'CS0052'):
                new, what = fix_type_access(text, e)
                if new is None:
                    new, what = fix_type_access_wide(text, e, path)
            elif e['code'] == 'CS0108':
                new, what = fix_hides(text, e)
            elif e['code'] == 'CS0507':
                new, what = fix_cross_assembly_override(text, e)
            elif e['code'] == 'CS0019' and "type 'void' and '<null>'" in e['msg']:
                new, what = fix_void_remove(text, e)  # map.remove(k) == null
            elif e['code'] == 'CS0019':
                new, what = fix_bool_eq(text, e)
            elif e['code'] == 'CS0201':
                new, what = fix_discard(text, e)
            elif e['code'] == 'CS0117':
                new, what = fix_iface_const(text, e)
            elif e['code'] == 'CS0133':
                new, what = fix_not_const(text, e)
            elif e['code'] == 'CS1503':
                new, what = fix_misc5b(text, e)
                if new is None:
                    new, what = fix_args(text, e)
            elif e['code'] == 'CS1061':
                new, what = fix(text, e)
                if new is None:
                    new, what = fix_prop_setter(text, e)
            elif e['code'] == 'CS0029' and e['msg'].startswith("Cannot implicitly convert type 'void'"):
                new, what = fix_void_remove(text, e)
            else:
                new, what = fix_raw(text, e) if e['code'] in ('CS0029', 'CS0266') else fix(text, e)
            short = path.replace('\\', '/').split('/')[-1]
            if new is None:
                print('skip %s(%d,%d): %s  [%s]' % (short, e['line'], e['col'], e['msg'][:90], what))
                continue
            text = new
            changed = True
            total += 1
        own_ns = re.search(r'^namespace\s+([\w.]+)', text, re.M)
        for ns_ in sorted(ADD_USINGS):
            if 'using %s;' % ns_ not in text and not (own_ns and (own_ns.group(1) + '.').startswith(ns_ + '.')):
                text = re.sub(r'(\nusing [^\n]+;\n)(?!using )', lambda mm: mm.group(1) + 'using %s;\n' % ns_, text, count=1)
        ADD_USINGS.clear()
        if changed:
            if any(x in text for x in ('ToEnumeration()', '.JavaIsEmpty(', '.JavaRemoveAt(')) and 'using LiquidTechnologies.Xerces.Compat;' not in text:
                text = re.sub(r'(\nusing [^\n]+;\n)(?!using )', r'\1using LiquidTechnologies.Xerces.Compat;\n', text, count=1)
            if crlf:
                text = text.replace('\n', '\r\n')
            open(path, 'w', encoding='utf-8', newline='').write(text)
    print('fixed %d' % total)


if __name__ == '__main__':
    main()
