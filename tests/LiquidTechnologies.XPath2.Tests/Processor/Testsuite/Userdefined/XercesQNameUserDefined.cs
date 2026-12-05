// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/testsuite/userdefined/XercesQNameUserDefined.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Userdefined
{
    public class XercesQNameUserDefined : QName
    {
        private XSObject typeInfo;

        public XercesQNameUserDefined(XSObject typeInfo)
        {
            this.typeInfo = typeInfo;
        }

        public override ResultSequence Constructor(ResultSequence arg)
        {
            ResultSequence rs = ResultSequenceFactory.Create_new();

            if (arg.Empty())
                return rs;


            //AnyAtomicType aat = (AnyAtomicType) arg.first();
            AnyType aat = arg.First();

            QName qname = QName.Parse_QName(aat.String_value());

            rs.Add(qname);

            return rs;
        }

        public override string Type_name()
        {
            return typeInfo.Name;
        }
    }
}
