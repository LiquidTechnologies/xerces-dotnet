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
// (org/eclipse/wst/xml/xpath2/processor/ResultSequence.java, xercesj/xpath20 commit be006f92).

using System;
using System.Text;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>Interface to the methods of range of result sequence</summary>
    public abstract class ResultSequence
    {
        /// <summary>add item</summary>
        /// <param name="item">is an item of any type.</param>
        public abstract void Add(AnyType item);

        /// <summary>concatinate from rs</summary>
        /// <param name="rs">is a Result Sequence.</param>
        public abstract void Concat(ResultSequence rs);

        /// <summary>List Iterator.</summary>
        public abstract ListIterator Iterator();

        /// <summary>get item in index i</summary>
        /// <param name="i">is the position.</param>
        public abstract AnyType Get(int i);

        /// <summary>get the size</summary>
        /// <returns>the size.</returns>
        public abstract int Size();

        /// <summary>clear</summary>
        public abstract void Clear();

        /// <summary>create a new result sequence</summary>
        /// <returns>a new result sequence.</returns>
        public abstract ResultSequence Create_new();

        /// <summary>retrieve the first item</summary>
        /// <returns>the first item.</returns>
        public virtual AnyType First()
        {
            return Get(0);
        }

        /// <summary>check is the sequence is empty</summary>
        /// <returns>boolean.</returns>
        public virtual bool Empty()
        {
            if (Size() == 0)
                return true;
            return false;
        }

        /// <summary>retrieve items in sequence</summary>
        /// <returns>result string</returns>
        public virtual string String()
        {
            string result = "";
            int num = 1;

            StringBuilder buf = new StringBuilder();
            for (Iterator i = Iterator(); i.HasNext();) {
                AnyType elem = (AnyType) i.Next();

                buf.Append(num + ") ");

                buf.Append(elem.String_type() + ": ");

                string value = elem.String_value();

                if (elem is NodeType) {
                    QName tmp = ((NodeType) elem).Node_name();

                    if (tmp != null)
                        value = tmp.Expanded_name();
                }
                buf.Append(value + "\n");

                num++;
            }
            result = buf.ToString();
            if (num == 1)
                result = "Empty results\n";
            return result;
        }

        /// <summary>release the result sequence</summary>
        public virtual void Release()
        {
            ResultSequenceFactory.Release(this);
        }
    }
}
