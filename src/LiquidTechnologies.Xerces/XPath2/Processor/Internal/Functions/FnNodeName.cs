// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnNodeName.java, xercesj/xpath20 commit be006f92).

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
    /// Returns an expanded-QName for node kinds that can have names. For other kinds
    /// of nodes it returns the empty sequence. If $arg is the empty sequence, the
    /// empty sequence is returned.
    /// </summary>
    public class FnNodeName : Function
    {
        private static ICollection _expected_args = null;

        /// <summary>Constructor for FnNodeName.</summary>
        public FnNodeName() : base(new QName("node-name"), 1)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Node_name(args);
        }

        /// <summary>Node-Name operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:node-name operation.</returns>
        public static ResultSequence Node_name(ICollection args)
        {
            ICollection cargs = Function.Convert_arguments(args, Expected_args());

            ResultSequence rs = ResultSequenceFactory.Create_new();

            ResultSequence arg1 = (ResultSequence) cargs.ToIterator().Next();
            if (arg1.Empty())
                return rs;

            NodeType nt = (NodeType) arg1.First();

            QName nodename = nt.Node_name();
            if (nodename == null)
                return rs;

            rs.Add(nodename);

            return rs;
        }

        /// <summary>Obtain a list of expected arguments.</summary>
        /// <returns>Result of operation.</returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static ICollection Expected_args()
        {
            if (_expected_args == null) {
                _expected_args = new ArrayList();
                _expected_args.Add(new SeqType(SeqType.OCC_QMARK));
            }

            return _expected_args;
        }
    }
}
