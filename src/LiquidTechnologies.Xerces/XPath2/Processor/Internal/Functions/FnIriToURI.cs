// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnIriToURI.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    public class FnIriToURI : AbstractURIFunction
    {
        public FnIriToURI() : base(new QName("iri-to-uri"), 1)
        {
        }

        /// <summary>Evaluate the arguments.</summary>
        /// <param name="args">are evaluated.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>
        /// The evaluation of the arguments after application of the URI
        ///         escaping rules.
        /// </returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Escape_uri(args, false, true);
        }
    }
}
