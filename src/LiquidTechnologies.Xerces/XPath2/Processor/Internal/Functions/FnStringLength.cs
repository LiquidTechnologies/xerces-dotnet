// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnStringLength.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Numerics;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    ///
    /// Function to calculate string length.
    ///
    ///
    ///
    /// Usage: fn:string-length($arg as xs:string?) as xs:integer
    ///
    ///
    ///
    /// This class returns an xs:integer equal to the length in characters of the
    /// value of $arg.
    ///
    ///
    ///
    /// If the value of $arg is the empty sequence, the xs:integer 0 is returned.
    ///
    /// </summary>
    public class FnStringLength : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnStringLength</summary>
        public FnStringLength() : base(new QName("string-length"), 0, 1)
        {
        }

        /// <summary>Evaluate the arguments.</summary>
        /// <param name="args">are evaluated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The evaluation of the string length of the arguments.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return String_length(args, Dynamic_context());
        }

        /// <summary>Obtain the string length of the arguments.</summary>
        /// <param name="args">are used to obtain the string length.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>The result of obtaining the string length from the arguments.</returns>
        public static ResultSequence String_length(ICollection args, DynamicContext d_context)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence arg1 = null;

            if (cargs.JavaIsEmpty()) {
              // support for arity = 0
              arg1 = GetResultSetForArityZero(d_context);
            }
            else {
              arg1 = (ResultSequence) cargs.ToIterator().Next();
            }

            string str = "";
            if (! arg1.Empty()) {
                str = ((XSString) arg1.First()).Value();
            }
            ResultSequence rs = ResultSequenceFactory.Create_new();
            rs.Add(new XSInteger(new BigInteger(UTF16.CountCodePoint(str))));

            return rs;
        }

        /// <summary>Calculate the expected arguments.</summary>
        /// <returns>The expected arguments.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_QMARK));
            }

            return _expected_args;
        }
    }
}
