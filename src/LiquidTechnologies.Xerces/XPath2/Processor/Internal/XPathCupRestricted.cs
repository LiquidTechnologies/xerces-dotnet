// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/XPathCupRestricted.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    public class XPathCupRestricted : XPathCup
    {
        /// <summary>Default constructor.</summary>
        public XPathCupRestricted() : base()
        {
        }

        /// <summary>Constructor which sets the default scanner.</summary>
        public XPathCupRestricted(LiquidTechnologies.JavaCup.Runtime.Scanner s) : base(s)
        {
        }

        /// <summary>Invoke a user supplied parse action.</summary>
        public override LiquidTechnologies.JavaCup.Runtime.Symbol Do_action(int act_num, LiquidTechnologies.JavaCup.Runtime.lr_parser parser, JavaStack stack, int top)
        {
            if (act_num == 67 || act_num == 68 || act_num == 69) {
                // these action numbers correspond to following grammar productions,
                // a) FORWARD_SLASH
                // b) FORWARD_SLASH RelativePathExpr
                // c) FORWARD_SLASHSLASH RelativePathExpr
                throw new Exception("Expression starts with / or //");
            }
            else {
               return action_obj.CUP_XPathCup_do_action(act_num, parser, stack, top);
            }
        }
    }
}
