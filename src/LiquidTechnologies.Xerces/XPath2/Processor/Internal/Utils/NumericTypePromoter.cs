/*******************************************************************************
 * Copyright (c) 2009, 2010 Jesper Steen Moller, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Jesper Steen Moller - initial API and implementation
 *     Jesper Steen Moller - bug 281028 - avg/min/max/sum work
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/utils/NumericTypePromoter.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Utils
{
    public class NumericTypePromoter : TypePromoter
    {
        protected internal override bool CheckCombination(Type newType)
        {
            // Note: Double or float will override everything
            if (newType == typeof(XSDouble) || TargetType == typeof(XSDouble)) {
                TargetType = typeof(XSDouble);
            } else if (newType == typeof(XSFloat) || TargetType == typeof(XSFloat)) {
                TargetType = typeof(XSFloat);
            // If we're still with integers, stick with it
            } else if (newType == typeof(XSInteger) && TargetType == typeof(XSInteger)) {
                TargetType = typeof(XSInteger);
            } else {
                // Otherwise, switch to decimals
                TargetType = typeof(XSDecimal);
            }
            return true;
        }

        public override AnyAtomicType DoPromote(AnyAtomicType value)
        {
            if (TargetType == typeof(XSFloat)) {
                return new XSFloat(value.String_value());
            } else if (TargetType == typeof(XSDouble)) {
                return new XSDouble(value.String_value());
            } else if (TargetType == typeof(XSInteger)) {
                return new XSInteger(value.String_value());
            } else if (TargetType == typeof(XSDecimal)) {
                return new XSDecimal(value.String_value());
            }
            return null;
        }

        protected internal override Type Substitute(Type typeToConsider)
        {
            if (typeToConsider == typeof(XSUntypedAtomic)) return typeof(XSDouble);
            if (IsDerivedFrom(typeToConsider, typeof(XSFloat))) return typeof(XSFloat);
            if (IsDerivedFrom(typeToConsider, typeof(XSDouble))) return typeof(XSDouble);
            if (IsDerivedFrom(typeToConsider, typeof(XSInteger))) return typeof(XSInteger);
            if (IsDerivedFrom(typeToConsider, typeof(XSDecimal))) return typeof(XSDecimal);
            return null;
        }

        private bool IsDerivedFrom(Type typeToConsider, Type superType)
        {
            return superType.IsAssignableFrom(typeToConsider);
        }
    }
}
