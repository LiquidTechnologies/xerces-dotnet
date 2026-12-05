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
// (org/eclipse/wst/xml/xpath2/processor/ResultSequenceFactory.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>Result sequence factory</summary>
    public abstract class ResultSequenceFactory
    {
        private static readonly ResultSequenceFactory _factory = new DefaultRSFactory();

        protected internal abstract ResultSequence Fact_create_new();

        protected internal abstract void Fact_release(ResultSequence rs);

        protected internal virtual ResultSequence Fact_create_new(AnyType item)
        {
            ResultSequence rs = Fact_create_new();
            rs.Add(item);
            return rs;
        }

        protected internal virtual void Fact_print_debug()
        {
        }

        /// <returns>the creation of a new result sequence</returns>
        public static ResultSequence Create_new()
        {
            return _factory.Fact_create_new();
        }

        /// <param name="item">is an item of any type.</param>
        /// <returns>factory creating new item</returns>
        public static ResultSequence Create_new(AnyType item)
        {
            return _factory.Fact_create_new(item);
        }

        /// <param name="rs">is the result sequence factory release rs</param>
        public static void Release(ResultSequence rs)
        {
            _factory.Fact_release(rs);
        }

        /// <summary>factory debug</summary>
        public static void Print_debug()
        {
            _factory.Fact_print_debug();
        }
    }
}
