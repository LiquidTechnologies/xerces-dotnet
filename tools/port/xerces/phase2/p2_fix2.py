import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'Xerces') + os.sep

# Java Map.remove/put return the old value
edit(R + r'Impl\XMLErrorReporter.cs', [
    ('return (MessageFormatter) fMessageFormatters.Remove(domain);',
     'return (MessageFormatter) fMessageFormatters.JavaRemove(domain);'),
    # Java StringBuffer.append(Object) prints null as "null"
    ('str.Append(arguments[i]);', 'str.Append(JavaString.ValueOf(arguments[i]));'),
])
edit(R + r'Util\EncodingMap.cs', [
    ('return (string)fIANA2JavaMap.Remove(ianaEncoding);', 'return (string)fIANA2JavaMap.JavaRemove(ianaEncoding);'),
    ('return (string)fJava2IANAMap.Remove(javaEncoding);', 'return (string)fJava2IANAMap.JavaRemove(javaEncoding);'),
])

# AugmentationsImpl: LargeContainer map calls (the inner enumeration is handled by j2cs)
edit(R + r'Util\AugmentationsImpl.cs', [
    ('return fAugmentations.Put(key, item);', 'return fAugmentations.JavaPut(key, item);'),
    ('return fAugmentations.Remove(key);', 'return fAugmentations.JavaRemove(key);'),
    ('return Collections.Enumeration(fAugmentations.KeySet());','return fAugmentations.Keys.ToEnumeration();'),
])

# ArrayIndexOutOfBoundsException(int)
edit(R + r'Util\AttributesProxy.cs', [
    ('throw new IndexOutOfRangeException(index);', 'throw new IndexOutOfRangeException("Array index out of range: " + index);', 'all'),
])

# NoSuchMethodError (DOM Level 2 implementation): no .NET equivalent, the general catch covers it
edit(R + r'Util\DOMInputSource.cs', [
    ('''                // If the DOM implementation is DOM Level 2
                // then a NoSuchMethodError will be thrown.
                // Just ignore it.
                catch (NoSuchMethodError e) {
                    return null;
                }
''', '''                // PORT: Java catches NoSuchMethodError here (a DOM Level 2 implementation without
                // getBaseURI). .NET has no equivalent; the catch below covers any failure.
'''),
])

# Map.entrySet().iterator()
edit(R + r'Util\HTTPInputSource.cs', [
    ('return fHTTPRequestProperties.ToIterator();',
     '// PORT: iterates DictionaryEntry values (Java: Map.Entry).\n                return fHTTPRequestProperties.ToIterator();'),
])

# CS0136: a later local reuses the name of a for-loop variable
edit(R + r'Util\XMLGrammarPoolImpl.cs', [
    ('''                    Entry entry = new Entry(hash, desc, grammar, fGrammars[index]);
                    fGrammars[index] = entry;''', '''                    Entry newEntry = new Entry(hash, desc, grammar, fGrammars[index]);
                    fGrammars[index] = newEntry;'''),
])
edit(R + r'Util\SymbolHash.cs', [
    ('''            Entry entry = new Entry(key, value, fBuckets[bucket]);
            fBuckets[bucket] = entry;''', '''            Entry newEntry = new Entry(key, value, fBuckets[bucket]);
            fBuckets[bucket] = newEntry;'''),
])

# JAXPNamespaceContextWrapper: raw List setter, TreeSet, setSize
edit(R + r'Util\JAXPNamespaceContextWrapper.cs', [
    ('        private List<string> fPrefixes;', '        // PORT: Java declares List<String> but the setter takes a raw List.\n        private IList fPrefixes;'),
    ('return Collections.Enumeration(new TreeSet<>(fAllPrefixes));',
     'return new SortedSet<string>(fAllPrefixes, StringComparer.Ordinal).ToEnumeration();'),
    ('''                fAllPrefixes.AddAll(fPrefixes);''','''                foreach (string prefix in fPrefixes) {
                    fAllPrefixes.Add(prefix);
                }'''),
])

# Java signed byte table with a 0x80 flag: use unsigned bytes (same bit tests)
edit(R + r'Util\URI.cs', [
    ('        private static readonly sbyte[] fgLookupTable = new sbyte[128];',
     '        // PORT: byte (unsigned) because PATH_CHARACTERS is 0x80; Java stores it in a signed byte.\n        private static readonly byte[] fgLookupTable = new byte[128];'),
])

# usings for the Compat helpers used above
for f in (r'Impl\XMLErrorReporter.cs', r'Util\EncodingMap.cs'):
    raw = open(R + f, encoding='utf-8', newline='').read()
    if 'using LiquidTechnologies.Xerces.Compat;' not in raw:
        edit(R + f, [('using System;\n', 'using System;\nusing LiquidTechnologies.Xerces.Compat;\n')])
