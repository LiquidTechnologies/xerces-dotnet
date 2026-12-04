// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSNotation.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    public class XSNotation : CtrType
    {
        private const string XS_NOTATION = "xs:NOTATION";

        public override string String_type()
        {
            return XS_NOTATION;
        }

        public override string String_value()
        {
            return null;
        }

        public override ResultSequence Constructor(ResultSequence arg)
        {
            if (arg.Empty())
                DynamicError.Throw_type_error();
            throw new DynamicError("XPST0080", "Can't Cast to NOTATION");
        }

        public override string Type_name()
        {
            return "NOTATION";
        }
    }
}
