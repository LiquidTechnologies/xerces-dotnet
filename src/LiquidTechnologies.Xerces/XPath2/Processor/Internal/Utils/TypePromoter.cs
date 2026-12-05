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
 *     Mukul Gandhi - bug 393904 - improvements to computing typed value of element nodes
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/utils/TypePromoter.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal.Utils
{
    /// <summary>Generic type promoter for handling subtype substitution and type promotions for functions and operators.</summary>
    public abstract class TypePromoter
    {
        private Type targetType = null;

        public abstract AnyAtomicType DoPromote(AnyAtomicType value);

        public AnyAtomicType Promote(AnyType value)
        {
            // This is a short cut, really
            if (value.GetType() == TargetType) return (AnyAtomicType)value;

            return DoPromote(Atomize(value));
        }

        /// <param name="typeToConsider">The</param>
        /// <returns>The supertype to treat it as (i.e. if a xs:nonNegativeInteger is treated as xs:number)</returns>
        protected internal abstract Type Substitute(Type typeToConsider);

        protected internal abstract bool CheckCombination(Type newType);

        public virtual void ConsiderType(Type typeToConsider)
        {
            Type baseType = Substitute(typeToConsider);
            string typeStrName = GetTypeNameStr(typeToConsider);

            if (baseType == null) {
                throw DynamicError.Argument_type_error(typeStrName);
            }

            if (targetType == null) {
                targetType = baseType;
            } else {
                if (! CheckCombination(baseType)) {
                    throw DynamicError.Argument_type_error(typeStrName);
                }
            }
        }

        private string GetTypeNameStr(Type typeClass)
        {
            string typeStrName = "";
            try {
                typeStrName = ((AnyType)JavaClass.NewInstance(typeClass)).String_type();
            } catch (MissingMethodException) {
               // no op
            } catch (MemberAccessException) {
               // no op
            }
            return typeStrName;
        }

        public virtual void ConsiderTypes(ICollection typesToConsider)
        {
            for (Iterator iter = typesToConsider.ToIterator(); iter.HasNext();) {
                ConsiderType((Type)iter.Next());
            }
        }

        public virtual void ConsiderSequence(ResultSequence sequenceToConsider)
        {
            for (int i = 0; i < sequenceToConsider.Size(); ++i) {
                AnyType item = sequenceToConsider.Get(i);
                ConsiderValue(item);
            }
        }

        public virtual Type TargetType
        {
            get
            {
                return targetType;
            }
            protected internal set
            {
                this.targetType = value;
            }
        }

        public virtual AnyAtomicType Atomize(AnyType at)
        {
            if (at is NodeType) {
                return (AnyAtomicType)((NodeType)at).Typed_value().First();
            }
            else {
                return (AnyAtomicType)at;
            }
        }

        public virtual void ConsiderValue(AnyType at)
        {
            ConsiderType(Atomize(at).GetType());
        }
    }
}
