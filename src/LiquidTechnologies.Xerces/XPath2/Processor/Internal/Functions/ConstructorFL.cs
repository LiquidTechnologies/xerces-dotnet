/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/ConstructorFL.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Constructor class for the functions library.</summary>
    public class ConstructorFL : FunctionLibrary
    {
        private Hashtable _types;

        /// <summary>Constructor for ConstructorFL.</summary>
        /// <param name="ns">input string.</param>
        public ConstructorFL(string ns) : base(ns)
        {


            _types = new Hashtable();
        }

        /// <summary>Adds a type into the functions library.</summary>
        /// <param name="at">input of any atomic type.</param>
        public virtual void Add_type(CtrType at)
        {
            QName name = new QName(at.Type_name());
            name.Set_namespace(Namespace());

            _types[name] = at;

            Add_function(new Constructor(at));
        }

        /// <summary>Adds a type into the functions library as an abstract type.</summary>
        /// <param name="at">input of any atomic type.</param>
        public virtual void Add_abstract_type(string localName, AnyAtomicType at)
        {
            QName name = new QName(localName);
            name.Set_namespace(Namespace());

            _types[name] = at;
        }

        /// <summary>Support for QName interface.</summary>
        /// <param name="name">variable name.</param>
        /// <returns>type of input variable.</returns>
        public virtual AnyAtomicType Atomic_type(QName name)
        {
            return (AnyAtomicType) _types[name];
        }
    }
}
