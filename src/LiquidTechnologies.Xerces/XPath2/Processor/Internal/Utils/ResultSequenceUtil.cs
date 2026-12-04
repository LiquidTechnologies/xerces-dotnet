// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/utils/ResultSequenceUtil.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Utils
{
    public class ResultSequenceUtil
    {
        public static ResultSequence ResultSequenceFromCollection(ICollection coll)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            ListIterator outIterator = rs.Iterator();
            for (Iterator sortedIt = coll.ToIterator(); sortedIt.HasNext(); ) {
                outIterator.Add(sortedIt.Next());
            }
            return rs;
        }

        public static void CopyToCollection(ListIterator it, ICollection destination)
        {
            for (; it.HasNext();) {
                destination.Add(it.Next());
            }
        }
    }
}
