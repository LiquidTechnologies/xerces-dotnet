/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moller - bug 281938 - handle missing focus
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/Focus.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Internal.Types;

namespace LiquidTechnologies.XPath2.Processor.Internal
{
    /// <summary>set the focus from a result sequence</summary>
    public class Focus
    {
        private int _cp;

        // context position
        private ResultSequence _rs;

        // all items in context
        /// <summary>Sets the _rs to rs and context position to 1.</summary>
        /// <param name="rs">is a ResultSequence and is set to _rs.</param>
        public Focus(ResultSequence rs)
        {
            _rs = rs;
            _cp = 1;
        }

        /// <summary>Retrieves previous item from current context position.</summary>
        /// <returns>the item from _rs, or null if there is no context item.</returns>
        public virtual AnyType Context_item()
        {
            // idexes start at 0
            if (_cp > _rs.Size()) return null;
            return _rs.Get(_cp - 1);
        }

        /// <summary>Checks to see if possible to advance rs.</summary>
        /// <returns>the boolean.</returns>
        public virtual bool Advance_cp()
        {
            int size;

            // check if we can advance
            size = _rs.Size();
            if (_cp == size)
                return false;

            _cp++;
            return true;
        }

        /// <summary>returns an integer of the current position.</summary>
        /// <returns>the current position of rs.</returns>
        public virtual int Position()
        {
            return _cp;
        }

        /// <summary>returns the position of the last item in rs.</summary>
        /// <returns>the size of rs.</returns>
        public virtual int Last()
        {
            return _rs.Size();
        }

        /// <summary>sets the position.</summary>
        /// <param name="p">is the position that is set.</param>
        public virtual void Set_position(int p)
        {
            _cp = p; // XXX no checks
        }
    }
}
