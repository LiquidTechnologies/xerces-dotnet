/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     David Carver - bug 280547 - fix dates for comparison 
 *     Jesper Steen Moller  - bug 262765 - fix type tests
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/types/CalendarType.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Types
{
    /// <summary>Common base for all Calendar based classes</summary>
    public abstract class CalendarType : CtrType
    {
        public virtual JavaCalendar NormalizeCalendar(JavaCalendar cal, XSDuration timezone)
        {
            JavaCalendar adjusted = (JavaCalendar) cal.Clone();

            if (timezone != null) {
                int hours = timezone.Hours();
                int minutes = timezone.Minutes();
                if (!timezone.Negative()) {
                    hours *= -1;
                    minutes *= -1;
                }
                adjusted.Add(JavaCalendar.HOUR_OF_DAY, hours);
                adjusted.Add(JavaCalendar.MINUTE, minutes);
            }

            return adjusted;
        }

        protected internal virtual bool IsGDataType(AnyType aat)
        {
            if (! (aat is AnyAtomicType)) return false;

            string type = aat.String_type();
            if (type.Equals("xs:gMonthDay", StringComparison.Ordinal) ||
                type.Equals("xs:gDay", StringComparison.Ordinal) ||
                type.Equals("xs:gMonth", StringComparison.Ordinal) ||
                type.Equals("xs:gYear", StringComparison.Ordinal) ||
                type.Equals("xs:gYearMonth", StringComparison.Ordinal)) {
                return true;
            }
            return false;
        }
    }
}
