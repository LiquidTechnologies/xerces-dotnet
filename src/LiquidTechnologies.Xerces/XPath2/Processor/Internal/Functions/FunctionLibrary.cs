/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Mukul Gandhi - bug 274471 - improvements to fn:string function (support for arity 0)
 *     Jesper Steen Moeller - bug 285145 - implement full arity checking
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/function/FunctionLibrary.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal.Functions
{
    /// <summary>Class for Function Library support.</summary>
    public class FunctionLibrary
    {
        private string _namespace;

        private IDictionary _functions;

        private StaticContext _sc;

        private DynamicContext _dc;

        /// <summary>Constructor for FunctionLibrary.</summary>
        /// <param name="ns">namespace.</param>
        public FunctionLibrary(string ns)
        {
            _namespace = ns;
            _functions = new Hashtable();
            _sc = null;
            _dc = null;
        }

        /// <summary>Add a function.</summary>
        /// <param name="x">function to add.</param>
        public virtual void Add_function(Function x)
        {
            x.Name().Set_namespace(_namespace);
            x.Set_function_library(this);
            _functions[x.Signature()] = x;
        }

        /// <summary>Checks whether the function exists or not.</summary>
        /// <param name="name">QName of function.</param>
        /// <param name="arity">arity of the function.</param>
        /// <returns>Result of the test.</returns>
        public virtual bool Function_exists(QName name, int arity)
        {
            return Function(name, arity) != null;
        }

        /// <summary>Function support.</summary>
        /// <param name="name">QName.</param>
        /// <param name="arity">arity of the function.</param>
        /// <returns>The new function.</returns>
        public virtual Function Function(QName name, int arity)
        {
            Function f = (Function) _functions[global::LiquidTechnologies.XPath2.Processor.Internal.Functions.Function.Signature(name, arity)];

            if (f != null || arity == -1)
                return f;

            // see if we got a varg one
            f = Function(name, -1);

            // nope
            if (f == null)
                return null;

            if (f.Matches_arity(arity))
                return f;

            return null;
        }

        /// <summary>Support for namespace.</summary>
        /// <returns>Namespace.</returns>
        public virtual string Namespace()
        {
            return _namespace;
        }

        /// <summary>Set static context on function.</summary>
        public virtual void Set_static_context(StaticContext sc)
        {
            _sc = sc;
        }

        /// <summary>Set dynamic context on function.</summary>
        public virtual void Set_dynamic_context(DynamicContext dc)
        {
            _dc = dc;
        }

        /// <summary>Support for Static context.</summary>
        /// <returns>Result of static context.</returns>
        public virtual StaticContext Static_context()
        {
            return _sc;
        }

        /// <summary>Support for Dynamic context.</summary>
        /// <returns>Result of dynamic context.</returns>
        public virtual DynamicContext Dynamic_context()
        {
            return _dc;
        }
    }
}
