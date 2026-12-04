// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnEncodeForURI.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    ///
    /// Function to apply URI escaping rules.
    ///
    ///
    ///
    /// Usage: fn:encode-for-uri($uri-part as xs:string?)
    /// as xs:string
    ///
    ///
    ///
    /// This class applies the URI escaping rules (with one exception), to the string
    /// supplied as $uri-part, which typically represents all or part of a URI. The
    /// effect of the function is to escape a set of identified characters in the
    /// string. Each such character is replaced in the string by an escape sequence,
    /// which is formed by encoding the character as a sequence of octets in UTF-8,
    /// and then representing each of these octets in the form %HH, where HH is the
    /// hexadecimal representation of the octet.
    ///
    ///
    ///
    /// If $uri-part is the empty sequence, returns the zero-length string.
    ///
    ///
    ///
    ///
    /// To ensure that escaped URIs can be compared using string comparison
    /// functions, this function must always generate hexadecimal values using the
    /// upper-case letters A-F.
    ///
    /// </summary>
    public class FnEncodeForURI : AbstractURIFunction
    {
        /// <summary>Constructor for FnEscape-for-Uri.</summary>
        public FnEncodeForURI() : base(new QName("encode-for-uri"), 1, 1)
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
            return Escape_uri(args, true, true);
        }
    }
}
