/*******************************************************************************
 * Copyright (c) 2011 Mukul Gandhi, and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - initial API and implementation
 *     Bug 338494   - prohibiting xpath expressions starting with / or // to be parsed.
 *******************************************************************************/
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
