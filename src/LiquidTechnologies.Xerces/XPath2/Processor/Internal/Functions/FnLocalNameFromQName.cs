// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnLocalNameFromQName.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns an xs:NCNAME representing the local part of $arg. If $arg is the
    /// empty sequence, returns the empty sequence.
    /// </summary>
    public class FnLocalNameFromQName : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnLocalNameFromQName.</summary>
        public FnLocalNameFromQName() : base(new QName("local-name-from-QName"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Local_name(args);
        }

        /// <summary>Local-Name-from-QName operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:local-name-from-QName operation.</returns>
        public static ResultSequence Local_name(ICollection args)
        {

            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get arg
            ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();

            if (arg1.Empty())
                return rs;

            QName qname = (QName) arg1.First();

            rs.Add(new XSNCName(qname.Local()));

            return rs;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                SeqType arg = new SeqType(new QName(), SeqType.OCC_QMARK);
                _expected_args.Add(arg);
            }

            return _expected_args;
        }
    }
}
