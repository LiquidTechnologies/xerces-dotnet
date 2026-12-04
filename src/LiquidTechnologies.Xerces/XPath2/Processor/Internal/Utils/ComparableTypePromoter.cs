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
