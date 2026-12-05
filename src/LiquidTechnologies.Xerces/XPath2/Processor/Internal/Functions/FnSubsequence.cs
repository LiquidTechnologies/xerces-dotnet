// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FnSubsequence.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>
    /// Returns the contiguous sequence of items in the value of $sourceSeq beginning
    /// at the position indicated by the value of $startingLoc and continuing for the
    /// number of items indicated by the value of $length. More specifically, returns
    /// the items in $sourceString whose position $p obeys: - fn:round($startingLoc)
    /// <= $p < fn:round($startingLoc) + fn:round($length)
    /// </summary>
    public class FnSubsequence : Function
    {
        /// <summary>Constructor for FnSubsequence.</summary>
        public FnSubsequence() : base(new QName("subsequence"), 2, 3)
        {
        }

        /// <summary>Evaluate arguments.</summary>
        /// <param name="args">argument expressions.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of evaluation.</returns>
        public override ResultSequence Evaluate(ICollection args)
        {
            return Subsequence(args);
        }

        /// <summary>Subsequence operation.</summary>
        /// <param name="args">Result from the expressions evaluation.</param>
        /// <exception cref="DynamicError">Dynamic error.</exception>
        /// <returns>Result of fn:subsequence operation.</returns>
        public static ResultSequence Subsequence(ICollection args)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            // get args
            Iterator citer = args.ToIterator();

            ResultSequence seq = (ResultSequence) citer.Next();
            if (seq.Empty())
                return rs;

            ResultSequence startLoc = (ResultSequence) citer.Next();
            ResultSequence length = null;
            if (citer.HasNext()) {
                length = (ResultSequence) citer.Next();
            }

            AnyType at = startLoc.First();
            if (!(at is NumericType)) {
                DynamicError.Throw_type_error();
            }

            at = new XSDouble(at.String_value());

            int start = ((XSDouble) at).Double_value().ToJavaInt();
            int effectiveNoItems = 0; // no of items beyond index >= 1 that are added to the result

            if (length != null) {
                // the 3rd argument is present
                if (length.Size() != 1)
                    DynamicError.Throw_type_error();
                at = length.First();
                if (!(at is NumericType)) {
                    DynamicError.Throw_type_error();
                }
                at = new XSDouble(at.String_value());
                int len = ((XSDouble) at).Double_value().ToJavaInt();
                if (len < 0) {
                    DynamicError.Throw_type_error();
                }

                if (start <= 0) {
                    effectiveNoItems = start + len - 1;
                    start = 1;
                }
                else {
                    effectiveNoItems = len;
                }
            }
            else {
                // 3rd argument is absent
                if (start <= 0) {
                    start = 1;
                    effectiveNoItems = seq.Size();
                }
                else {
                    effectiveNoItems = seq.Size() - start + 1;
                }
            }

            int pos = 1; // index running parallel to the iterator
            int addedItems = 0;
            if (effectiveNoItems > 0) {
                for (Iterator seqIter = seq.Iterator(); seqIter.HasNext();) {
                    at = (AnyType) seqIter.Next();
                    if (start <= pos && addedItems < effectiveNoItems) {
                        rs.Add(at);
                        addedItems++;
                    }
                    pos++;
                }
            }

            return rs;
        }
    }
}
