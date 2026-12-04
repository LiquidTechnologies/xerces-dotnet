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
