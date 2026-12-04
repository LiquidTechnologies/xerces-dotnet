// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/userdefined/UserDefinedCtrLibrary.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Functions;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types.Userdefined
{
    public class UserDefinedCtrLibrary : ConstructorFL
    {
        public UserDefinedCtrLibrary(string ns) : base(ns)
        {
        }
    }
}
