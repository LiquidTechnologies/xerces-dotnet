"""Core fixes the converter cannot make.

- XSDuration: new Double(seconds).toString() is Java's double formatting.
- XSString: FnCompare.compare_string returns BigInteger? (see phaseE/xE_misc.py).
- XSFloat: (new Float(f)).longValue() over two lines (fix_compile only sees one line).
- XPathFlex: new InputStreamReader(in) decodes with Java's default charset; UTF-8 here.
"""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'XPath2', 'Processor') + os.sep

edit(R + 'Internal' + os.sep + 'Types' + os.sep + 'XSDuration.cs', [
    ('(new double?(seconds).ToString());', 'JavaDouble.ToString(seconds);'),
])

edit(R + 'Internal' + os.sep + 'Types' + os.sep + 'XSString.cs', [
    ('            BigInteger result = FnCompare.Compare_string(dc.Default_collation_name(), this, comparand, dc);\n'
     '\n'
     '            return result.IntValue();',
     '            BigInteger? result = FnCompare.Compare_string(dc.Default_collation_name(), this, comparand, dc);\n'
     '\n'
     '            return result.Value.IntValue();'),
])

edit(R + 'Internal' + os.sep + 'XPathFlex.cs', [
    ('this(new InputStreamReader(@in))',
     'this(JavaCharset.NewInputStreamReader(@in, "UTF-8")) // PORT: Java uses the platform default charset'),
])

edit(R + 'Internal' + os.sep + 'Types' + os.sep + 'XSFloat.cs', [
    ('BigDecimal.ValueOf((new float?((Float_value() /\n'
     '                                                     val.Float_value()))).LongValue());',
     'BigDecimal.ValueOf(((double)(Float_value() /\n'
     '                                                     val.Float_value())).ToJavaLong());'),
])
