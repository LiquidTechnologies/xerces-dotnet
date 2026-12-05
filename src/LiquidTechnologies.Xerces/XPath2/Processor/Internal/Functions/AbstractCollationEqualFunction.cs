/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     David Carver (STAR) - initial API and implementation
 *     David Carver (STAR) - bug 296882 - fixed function that would always return false.
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/AbstractCollationEqualFunction.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    public abstract class AbstractCollationEqualFunction : Function
    {
        public AbstractCollationEqualFunction(QName name, int arity) : base(name, arity)
        {

            // TODO Auto-generated constructor stub
        }

        public AbstractCollationEqualFunction(QName name, int min_arity, int max_arity) : base(name, min_arity, max_arity)
        {
        }

        protected internal static bool HasValue(AnyType itema, AnyType itemb, DynamicContext context, string collationURI)
        {
            XSString itemStr = new XSString(itema.String_value());
            if (IsBoolean(itema, itemb)) {
                XSBoolean boolat = (XSBoolean) itema;
                if (boolat.Eq(itemb, context)) {
                    return true;
                }
            }

            if (IsNumeric(itema, itemb)) {
                NumericType numericat = (NumericType) itema;
                if (numericat.Eq(itemb, context)) {
                    return true;
                }
            }

            if (IsDuration(itema, itemb)) {
                XSDuration durat = (XSDuration) itema;
                if (durat.Eq(itemb, context)) {
                    return true;
                }
            }

            if (NeedsStringComparison(itema, itemb)) {
                XSString xstr1 = new XSString(itema.String_value());
                if (FnCompare.Compare_string(collationURI, xstr1, itemStr,
                        context).Equals(BigInteger.Zero)) {
                    return true;
                }
            }
            return false;
        }

        protected internal static bool HasValue(ResultSequence rs, AnyAtomicType item, DynamicContext context, string collationURI)
        {

            for (Iterator iter = rs.Iterator(); iter.HasNext();) {
                AnyType at = (AnyType) iter.Next();

                bool isUntypedAtomic = false;
                if (at is XSUntypedAtomic || item is XSUntypedAtomic) {
                    isUntypedAtomic = true;
                }

                if (!isUntypedAtomic) {
                    if (!(at is CmpEq || item is CmpEq)) {
                        continue;
                    }
                }

                if (IsBoolean(item, at)) {
                    XSBoolean boolat = (XSBoolean) at;
                    if (boolat.Eq(item, context)) {
                        return true;
                    }
                }

                if (IsNumeric(item, at)) {
                    NumericType numericat = (NumericType) at;
                    if (numericat.Eq(item, context)) {
                        return true;
                    }
                }

                if (IsDuration(item, at)) {
                    XSDuration durat = (XSDuration) at;
                    if (durat.Eq(item, context)) {
                        return true;
                    }
                }

                if (NeedsStringComparison(item, at)) {
                    XSString xstr1 = new XSString(at.String_value());
                    XSString itemStr = new XSString(item.String_value());
                    if (FnCompare.Compare_string(collationURI, xstr1, itemStr,
                            context).Equals(BigInteger.Zero)) {
                        return true;
                    }
                }
            }

            return false;
        }

        protected internal static bool IsDuration(AnyAtomicType item, AnyType at)
        {
            return at is XSDuration && item is XSDuration;
        }

        protected internal static bool IsBoolean(AnyAtomicType item, AnyType at)
        {
            return at is XSBoolean && item is XSBoolean;
        }

        protected internal static bool IsNumeric(AnyAtomicType item, AnyType at)
        {
            return at is NumericType && item is NumericType;
        }

        protected internal static bool NeedsStringComparison(AnyAtomicType item, AnyType at)
        {
            AnyType anyItem = (AnyType) item;
            return NeedsStringComparison(anyItem, at);
        }

        protected internal static bool IsDuration(AnyType item, AnyType at)
        {
            return at is XSDuration && item is XSDuration;
        }

        protected internal static bool IsDate(AnyType item, AnyType at)
        {
            return at is XSDateTime && item is XSDateTime;
        }

        protected internal static bool IsBoolean(AnyType cmptype, AnyType at)
        {
            return at is XSBoolean && cmptype is XSBoolean;
        }

        protected internal static bool IsNumeric(AnyType item, AnyType at)
        {
            return at is NumericType && item is NumericType;
        }

        protected internal static bool NeedsStringComparison(AnyType item, AnyType at)
        {
            if (item is NumericType) {
                if (at is XSFloat) {
                    XSFloat f = (XSFloat) at;
                    if (f.Nan()) {
                        return true;
                    }
                }

                if (at is XSDouble) {
                    XSDouble d = (XSDouble) at;
                    if (d.Nan()) {
                        return true;
                    }
                }
            }

            if (at is XSString && item is XSString) {
                return true;
            }

            if (at is XSUntypedAtomic && item is XSUntypedAtomic) {
                return true;
            }

            if ((at is XSString && item is XSUntypedAtomic) || (at is XSUntypedAtomic && item is XSString)) {
               return true;
            }

            return false;
        }
    }
}
