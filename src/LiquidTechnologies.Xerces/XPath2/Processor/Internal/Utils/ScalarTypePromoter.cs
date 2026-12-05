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
// (org/eclipse/wst/xml/xpath2/processor/internal/utils/ScalarTypePromoter.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Utils
{
    public class ScalarTypePromoter : NumericTypePromoter
    {
        protected internal override bool CheckCombination(Type newType)
        {

            Type targetType = TargetType;
            if (targetType == typeof(XSDayTimeDuration) || targetType == typeof(XSYearMonthDuration)) {
                return targetType == newType;
            }
            return base.CheckCombination(newType);
        }

        protected internal override Type Substitute(Type typeToConsider)
        {
            if (typeToConsider == typeof(XSDayTimeDuration) || typeToConsider == typeof(XSYearMonthDuration)) {
                return typeToConsider;
            }

            return base.Substitute(typeToConsider);
        }
    }
}
