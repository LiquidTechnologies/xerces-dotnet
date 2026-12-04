// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnMatches.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Processor.Regex;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// The function returns true if $input matches the regular expression supplied
    /// as $pattern as influenced by the value of $flags, if present; otherwise, it
    /// returns false.
    /// </summary>
    public class FnMatches : AbstractRegExFunction
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnMatches.</summary>
        public FnMatches() : base(new QName("matches"), 2, 3)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Matches(args);
        }

        /// <summary>Matches operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:matches operation.</returns>
        public static ResultSequence Matches(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator argiter = cargs.ToIterator();
            ResultSequence arg1 = (ResultSequence) argiter.Next();
            string str1 = "";
            if (!arg1.Empty()) {
                str1 = ((XSString) arg1.First()).Value();
            }

            ResultSequence arg2 = (ResultSequence) argiter.Next();
            string pattern = ((XSString) arg2.First()).Value();
            string flags = null;

            if (argiter.HasNext()) {
                ResultSequence flagRS = (ResultSequence) argiter.Next();
                flags = flagRS.First().String_value();
                if (!IsFlagStrValid(flags)) {
                   throw DynamicError.Regex_flags_error(null);
                }
            }

            try {
                bool result = false;

                Matcher m = Regex(TrfPatternStrForSubtraction(pattern),
                                                     flags, str1);
                while (m.Find()) {
                    result = true;
                }

                rs.Add(new XSBoolean(result));

                return rs;
            } catch (PatternSyntaxException ex) {
                throw DynamicError.Regex_error(ex.Message);
            }
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                SeqType arg = new SeqType(new XSString(), SeqType.OCC_QMARK);
                _expected_args.Add(arg);
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
                _expected_args.Add(new SeqType(new XSString(), SeqType.OCC_NONE));
            }

            return _expected_args;
        }
    }
}
