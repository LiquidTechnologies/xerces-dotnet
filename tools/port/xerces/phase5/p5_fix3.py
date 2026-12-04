"""Phase 5 hand fixes (3): one-off name collisions, Java overloads the converter pairs with the wrong
property, and Java library calls with no rule. Edits target the converter output."""
import re
import sys
import os  # noqa: E401
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa

X = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces') + os.sep
R = X + 'Xerces\\'


def edit_re(path, pattern, repl, expect):
    """Regex replacement; the number of matches must be 'expect'."""
    raw = open(path, encoding='utf-8-sig', newline='').read()
    crlf = '\r\n' in raw
    s = raw.replace('\r\n', '\n')
    s2, n = re.subn(pattern, repl, s)
    if n != expect:
        raise SystemExit('%s: %d matches (expected %d) for %s' % (path, n, expect, pattern))
    if crlf:
        s2 = s2.replace('\n', '\r\n')
    open(path, 'w', encoding='utf-8', newline='').write(s2)
    print('edited', path.split('\\')[-1])


# OutputFormat: the properties Method and LineSeparator hide the classes Method and LineSeparator
# (Java keeps types and members in separate namespaces).
P = X + r'Xml\Serialize\OutputFormat.cs'
edit_re(P, r'(?<![\w.])Method\.(HTML|FOP|XML|XHTML|TEXT)\b',
        r'global::LiquidTechnologies.Xml.Serialize.Method.\1', 11)
edit_re(P, r'(?<![\w.])LineSeparator\.Web\b', r'global::LiquidTechnologies.Xml.Serialize.LineSeparator.Web', 2)

# SerializerFactory: the per-package ObjectFactory/SecuritySupport are the handwritten
# LiquidTechnologies.Xerces ones; there are no class loaders.
P = X + r'Xml\Serialize\SerializerFactory.cs'
edit(P, [
    ('typeof(SerializerFactory).GetClassLoader()', 'null /* PORT: no class loaders */'),
    ('\nnamespace ', '\nusing LiquidTechnologies.Xerces;\n\nnamespace '),
])

# XMLGregorianCalendarImpl: setYear(BigInteger) is an overload of the int property Year's setter;
# getSeconds() is a private method (the property Second is getSecond()); startsWith(prefix, offset).
P = R + r'Jaxp\Datatype\XMLGregorianCalendarImpl.cs'
edit(P, [
    ('''int second, BigDecimal fractionalSecond, int timezone)
        {

            Year = year;
''', '''int second, BigDecimal fractionalSecond, int timezone)
        {

            SetYear(year); // PORT: setYear(BigInteger)
'''),
    ('Year = endYear;', 'SetYear(endYear);'),
    ('Year = EonAndYear.Add(new BigInteger(quotient));', 'SetYear(EonAndYear.Add(new BigInteger(quotient)));'),
    ('Year = new BigInteger(yearString);', 'SetYear(new BigInteger(yearString));'),
    ('startSeconds = Seconds;', 'startSeconds = GetSeconds();'),
    ('lexRep.StartsWith("--", 4)', 'lexRep.RegionMatches(4, "--", 0, 2)'),
])

# DurationImpl: Java long literal 0x8000000000000000L is Long.MIN_VALUE (in C# it is a ulong);
# Number.intValue() on an Object.
P = R + r'Jaxp\Datatype\DurationImpl.cs'
edit(P, [
    ('l == 0x8000000000000000L', 'l == long.MinValue'),
    ('return n.IntValue();', 'return JavaNumber.IntValue(n);'),
])

# DocumentImpl: the raw Reference cast (ranges is List<Reference<Range>>).
edit(R + r'Dom\DocumentImpl.cs', [
    ('(RangeImpl) ((Reference) i.Next()).Get()', '(RangeImpl) ((Reference<Range>) i.Next()).Get()'),
])

# XSDHandler: nested array initialisers need 'new string[]' in C#.
P = R + r'Impl\Xs\Traversers\XSDHandler.cs'
edit_re(P, r'(\n {12})\{("(?:src-|TargetNamespace))', r'\1new string[] {\2', 7)

# ValidatedInfo: XSObjectList.get(i) (java.util.List) is item(i).
edit(R + r'Impl\Dv\ValidatedInfo.cs', [
    ('(XSSimpleType)members.Get(i)', '(XSSimpleType)members.Item(i)'),
])

# XPathCollationSupport: Locale.getCountry(), String.split(regex), Integer.valueOf into List<int>.
P = R + r'Dom\XPathCollationSupport.cs'
edit(P, [
    ('DEFAULT_UCA_LOCALE.GetCountry()', 'JavaLocale.GetCountry(DEFAULT_UCA_LOCALE)'),
    ('uriQueryStr.Split(UCA_QUERY_STRING_PARTS_DELIM)', 'uriQueryStr.JavaSplit(UCA_QUERY_STRING_PARTS_DELIM)'),
    ('integerList.Add(JavaInteger.ValueOf(intArr[idx]));', 'integerList.Add(intArr[idx]);'),
])

# Match: REUtil.substring(CharacterIterator, int, int) is REUtil's own method.
edit(R + r'Impl\Xpath\Regex\Match.cs', [
    ('REUtil.JavaSubstring(this.ciSource, begin, end)', 'REUtil.Substring(this.ciSource, begin, end)'),
])

# REUtil: String.indexOf(int ch) with a char value.
edit(R + r'Impl\Xpath\Regex\REUtil.cs', [
    ('".*+?{[()|\\\\^$".IndexOf(ch)', '".*+?{[()|\\\\^$".IndexOf((char) ch)'),
])

# XSDAbstractTraverser: new String(byte[]) decodes with the default charset.
edit(R + r'Impl\Xs\Traversers\XSDAbstractTraverser.cs', [
    ('(new string(decodedVal))', '(JavaString.NewString(decodedVal))', 'all'),
])

# XSAttributeChecker: Vector(initialCapacity, capacityIncrement).
edit(R + r'Impl\Xs\Traversers\XSAttributeChecker.cs', [
    ('new ArrayList(4,2)', 'new ArrayList(4) /* PORT: Vector(4, 2) */'),
])

# Field: IdentityConstraint.IC_KEY (XSIDCDefinition constant); in Field.Matcher the name binds to the
# property IdentityConstraint.
edit(R + r'Impl\Xs\Identity\Field.cs', [
    ('== IdentityConstraint.IC_KEY', '== LiquidTechnologies.Xerces.Xs.XSIDCDefinitionConstants.IC_KEY'),
])

# StringListImpl: the only Vector passed in is SchemaGrammar's raw fLocations (an ArrayList);
# toArray(T[]) returns an array of a's element type.
P = R + r'Impl\Xs\Util\StringListImpl.cs'
edit(P, [
    ('            fVector = v;\n', '            fVector = (ArrayList) v; // PORT: raw Vector (ArrayList) from SchemaGrammar\n'),
    ('return fVector.ToArray(a);', 'return (object[]) fVector.ToArray(a.GetType().GetElementType());'),
])

# Token: the switch's final default label needs a break in C#.
edit(R + r'Impl\Xpath\Regex\Token.cs', [
    ('''                  default:
                    ret = null;
                }
                return ret;''', '''                  default:
                    ret = null;
                    break;
                }
                return ret;'''),
])

# XMLGregorianCalendarImpl.Parser: Java's private constructor of an inner class is callable from the
# outer class.
edit(R + r'Jaxp\Datatype\XMLGregorianCalendarImpl.cs', [
    ('private Parser(XMLGregorianCalendarImpl outer, string format, string value)',
     'internal Parser(XMLGregorianCalendarImpl outer, string format, string value)'),
])

# Base64: Java char locals initialised with the int constant 0.
edit(R + r'Impl\Dv\Util\Base64.cs', [
    ('char     d1=0,d2=0,d3=0,d4=0;', "char     d1='\0',d2='\0',d3='\0',d4='\0';"),
])

# Token: the inner switch's final default label falls out of the switch (legal in Java).
edit(R + r'Impl\Xpath\Regex\Token.cs', [
    ('''                        } else
                            ret = ""+(char)this.chardata;
                    }
                    break;

                  case ANCHOR:''', '''                        } else
                            ret = ""+(char)this.chardata;
                        break;
                    }
                    break;

                  case ANCHOR:'''),
])

# RegularExpression: Java's two-argument forms use Locale.getDefault().
P = R + r'Impl\Xpath\Regex\RegularExpression.cs'
edit(P, [
    ('public RegularExpression(string regex) : this(regex, null)',
     'public RegularExpression(string regex) : this(regex, null, CultureInfo.CurrentCulture) // PORT: Java default locale'),
    ('            this.SetPattern(regex, options);\n',
     '            this.SetPattern(regex, options, CultureInfo.CurrentCulture); // PORT: Java default locale\n'),
])

# CoreDOMImplementationImpl: a String.equals split over two lines (the analyzer fixer works per line).
edit_re(R + r'Dom\CoreDOMImplementationImpl.cs',
        r'\.Name\.Equals\(\s*"org\.w3c\.dom\.xpath\.XPathEvaluator"\)',
        '.Name.Equals("org.w3c.dom.xpath.XPathEvaluator", StringComparison.Ordinal)', 2)
