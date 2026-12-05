/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/DefaultResultSequence.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>Default implementation of a result sequence.</summary>
    public class DefaultResultSequence : ResultSequence
    {
        private IList _seq;

        /// <summary>
        /// Constructor.
        ///
        /// an empty array is created
        /// </summary>
        public DefaultResultSequence()
        {
            _seq = new ArrayList();
        }

        /// <param name="item">is added</param>
        public DefaultResultSequence(AnyType item) : this()
        {

            Add(item);
        }

        /// <param name="item">is added to array _seq</param>
        public override void Add(AnyType item)
        {
            JavaAssert.Assert(item != null);
            _seq.Add(item);
        }

        /// <param name="rs">ResultSequence</param>
        public override void Concat(ResultSequence rs)
        {
            for (Iterator i = rs.Iterator(); i.HasNext();)
                _seq.Add(i.Next());
        }

        /// <returns>the next iteration of array _seq</returns>
        public override ListIterator Iterator()
        {
            return _seq.ListIterator();
        }

        /// <returns>integer of the size of array _seq</returns>
        public override int Size()
        {
            return _seq.Count;
        }

        /// <param name="i">is the position of the array item that is wanted.</param>
        /// <returns>item i from array _seq</returns>
        public override AnyType Get(int i)
        {
            return (AnyType) _seq[i];
        }

        /// <returns>first item from array _seq</returns>
        public override AnyType First()
        {
            if (_seq.Count == 0)
                return null;

            return Get(0);
        }

        /// <summary>Whether or not array _seq is empty</summary>
        /// <returns>a boolean</returns>
        public override bool Empty()
        {
            return _seq.JavaIsEmpty();
        }

        /// <summary>Clears the sequence.</summary>
        public override void Clear()
        {
            _seq.Clear();
        }

        /// <summary>Create a new sequence.</summary>
        /// <returns>The new sequence.</returns>
        public override ResultSequence Create_new()
        {
            return new DefaultResultSequence();
        }
    }
}
