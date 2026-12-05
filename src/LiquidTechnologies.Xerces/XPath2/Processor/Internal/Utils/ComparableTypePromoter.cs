/*******************************************************************************
 * Copyright (c) 2009, 2010 Jesper Steen Moller, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Jesper Steen Moller - initial API and implementation
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/utils/ComparableTypePromoter.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Utils
{
    public class ComparableTypePromoter : ScalarTypePromoter
    {
        protected internal override bool CheckCombination(Type newType)
        {

            Type targetType = TargetType;
            if (newType == typeof(XSString) || newType == typeof(XSTime) || targetType == typeof(XSString) || targetType == typeof(XSTime)) {
                return targetType == newType;
            }
            if (newType == typeof(XSDate) && targetType == typeof(XSDateTime)) return true; // leave alone
            if (newType == typeof(XSDateTime) && targetType != typeof(XSDateTime)) {
                if (targetType == typeof(XSDate)) {
                    TargetType = typeof(XSDateTime);
                } else return false;
            }

            return base.CheckCombination(newType);
        }

        protected internal override Type Substitute(Type typeToConsider)
        {
            if (typeToConsider == typeof(XSAnyURI) || typeToConsider == typeof(XSString)) {
                return typeof(XSString);
            }
            if (typeToConsider == typeof(XSDateTime) || typeToConsider == typeof(XSDate) || typeToConsider == typeof(XSTime)) {
                return typeToConsider;
            }

            return base.Substitute(typeToConsider);
        }
    }
}
