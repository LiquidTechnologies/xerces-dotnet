/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 274805 - improvements to xs:integer data type 
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/RangeResultSequence.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>
    /// A range expression can be used to construct a sequence of consecutive
    /// integers.
    /// </summary>
    public class RangeResultSequence : ResultSequence
    {
        private int _start;

        private int _end;

        private int _size;

        private ResultSequence _tail;

        /// <summary>set the start and end of the range result sequence</summary>
        /// <param name="start">is the integer position of the start of range.</param>
        /// <param name="end">is the integer position of the end of range.</param>
        public RangeResultSequence(int start, int end)
        {
            _size = (end - start) + 1;

            JavaAssert.Assert(_size >= 0);

            _start = start;
            _end = end;

            _tail = ResultSequenceFactory.Create_new();
        }

        /// <summary>item is an integer to add to the range.</summary>
        /// <param name="item">is an integer.</param>
        public override void Add(AnyType item)
        {
            _tail.Add(item);
        }

        /// <summary>remove the tail from the range given.</summary>
        /// <param name="rs">is the range</param>
        public override void Concat(ResultSequence rs)
        {
            _tail.Concat(rs);
        }

        /// <summary>interate through range.</summary>
        /// <returns>tail</returns>
        public override ListIterator Iterator()
        {
            // XXX life is getting hard...
            if (_size != 0) {
                ResultSequence newtail = ResultSequenceFactory.Create_new();

                for (; _start <= _end; _start++)
                    newtail.Add(new XSInteger(new BigInteger(_start)));

                newtail.Concat(_tail);
                _tail.Release();
                _tail = newtail;

                _size = 0;
                _start = 0;
                _end = 0;

            }

            return _tail.Iterator();
        }

        /// <returns>item from range</returns>
        public override AnyType Get(int i)
        {
            if (i < _size)
                return new XSInteger(new BigInteger(_start + i));
            else
                return _tail.Get(i - _size);
        }

        /// <returns>size</returns>
        public override int Size()
        {
            return _size + _tail.Size();
        }

        /// <summary>clear range</summary>
        public override void Clear()
        {
            _size = 0;
            _tail.Clear();
        }

        /// <summary>create new result sequence</summary>
        /// <returns>null</returns>
        public override ResultSequence Create_new()
        {
            JavaAssert.Assert(false);
            return null;
        }

        /// <returns>first item in range</returns>
        public override AnyType First()
        {
            return Get(0);
        }

        /// <summary>asks if the range is empty?</summary>
        /// <returns>boolean</returns>
        public override bool Empty()
        {
            return Size() == 0;
        }

        /// <summary>release</summary>
        public override void Release()
        {
        }
    }
}
