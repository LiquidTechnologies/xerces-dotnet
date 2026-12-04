// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/XSID.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    public class XSID : XSNCName
    {
        private const string XS_ID = "xs:ID";

        public XSID(string x) : base(x)
        {
        }

        public XSID() : base()
        {
        }

        public override string String_type()
        {
            return XS_ID;
        }

        public override string Type_name()
        {
            return "ID";
        }

        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;

            AnyAtomicType aat = (AnyAtomicType) arg.First();
            string strValue = aat.String_value();

            if (!IsConstraintSatisfied(strValue)) {
                // invalid input
                DynamicError.Throw_type_error();
            }

            rs.Add(new XSID(strValue));

            return rs;
        }
    }
}
