"""Function library fixes the converter cannot make.

- FunctionLibrary: the method Function(QName, int) hides the type Function in Function.signature(...).
- FnCompare.compare_string returns a Java BigInteger or null: BigInteger? in C#.
- FnNormalizeUnicode: Java probes the context class loader for ICU; the ICU shims are always present.
"""
import os
import sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
from portenv import REPO  # noqa: E402
from edit import edit  # noqa: E402

R = os.path.join(REPO, 'src', 'LiquidTechnologies.Xerces', 'XPath2', 'Processor', 'Internal', 'Functions') + os.sep

edit(R + 'FunctionLibrary.cs', [
    ('(Function) _functions.Get(Function.Signature(name, arity));',
     '(Function) _functions.Get(global::LiquidTechnologies.XPath2.Processor.Internal.Functions.Function.Signature(name, arity));'),
])

edit(R + 'FnCompare.cs', [
    ('            BigInteger result = Compare_string(collationUri, xstr1, xstr2, dynamicContext);',
     '            BigInteger? result = Compare_string(collationUri, xstr1, xstr2, dynamicContext);'),
    ('new XSInteger(result));', 'new XSInteger(result.Value));'),
    ('        public static BigInteger Compare_string(',
     '        // PORT: BigInteger? - Java returns null when either string is missing\n'
     '        public static BigInteger? Compare_string('),
])

edit(R + 'FnCodepointEqual.cs', [
    ('            BigInteger result = FnCompare.Compare_string(',
     '            BigInteger? result = FnCompare.Compare_string('),
])

edit(R + 'FnNormalizeUnicode.cs', [
    ('                object classLoader = JavaThread.CurrentThread().GetContextClassLoader();',
     '                object classLoader = null; // PORT: no class loader; the ICU shims are always present'),
    ('                if (classLoader.LoadClass("com.ibm.icu.text.Normalizer") != null) {',
     '                if (classLoader == null) { // PORT: was classLoader.loadClass("com.ibm.icu.text.Normalizer") != null'),
])
