/*******************************************************************************
 * Copyright (c) 2009, 2010 Jesper Steen Moeller and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Jesper Steen Moeller - bug 282096 - initial API and implementation
 *     Mukul Gandhi - bug 280798 - PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/internal/utils/StringCodePointIterator.java, xercesj/xpath20 commit be006f92).

using System;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.XPath2.Processor.Internal.Utils.CodePointIteratorConstants;

namespace LiquidTechnologies.XPath2.Processor.Internal.Utils
{
    public sealed class StringCodePointIterator : CodePointIterator
    {
        private string text;

        private int end;

        // invariant: 0 <= pos <= end
        private int pos;

        private int cpPos;

        /// <summary>Constructs an iterator with an initial index of 0.</summary>
        public StringCodePointIterator(string text)
        {
            if (text == null)
                throw new NullReferenceException();

            this.text = text;
            this.end = text.Length;
            if (end > 0 && UCharacter.IsHighSurrogate(text[end-1]))
                throw new ArgumentException("Invalid UTF-16 sequence ending with a high surrogate");

            this.pos = 0;
            this.cpPos = 0;
        }

        /// <summary>
        /// Reset this iterator to point to a new string.  This package-visible
        /// method is used by other java.text classes that want to avoid allocating
        /// new StringCodePointIterator objects every time their setText method
        /// is called.
        /// </summary>
        /// <param name="text">The String to be iterated over</param>
        public void SetText(string text)
        {
            if (text == null)
                throw new NullReferenceException();
            this.text = text;
            this.end = text.Length;
            this.pos = 0;
            this.cpPos = 0;
        }

        /// <summary>Implements CodePointIterator.first() for String.</summary>
        /// <seealso cref="CodePointIterator.First"/>
        public int First()
        {
            pos = 0;
            cpPos = 0;
            return Current();
        }

        /// <summary>Implements CodePointIterator.last() for String.</summary>
        /// <seealso cref="CodePointIterator.Last"/>
        public int Last()
        {
            pos = end;
            cpPos = UCharacter.CodePointCount(text, 0, pos);
            return Previous();
        }

        /// <summary>Implements CodePointIterator.current() for String.</summary>
        /// <seealso cref="CodePointIterator.Current"/>
        public int Current()
        {
            if (pos < end) {
                char ch1 =  text[pos];
                if (UCharacter.IsHighSurrogate(ch1))
                   return UCharacter.ToCodePoint(ch1, text[pos+1]);

                return ch1;
            }
            else {
                return DONE;
            }
        }

        /// <summary>Implements CodePointIterator.next() for String.</summary>
        /// <seealso cref="CodePointIterator.Next"/>
        public int Next()
        {
            if (pos < end - 1) {
                pos++;
                if (UCharacter.IsLowSurrogate(text[pos])) pos++;
                cpPos++;
                return Current();
            }
            else {
                pos = end;
                return DONE;
            }
        }

        /// <summary>Implements CodePointIterator.previous() for String.</summary>
        /// <seealso cref="CodePointIterator.Previous"/>
        public int Previous()
        {
            if (pos > 0) {
                pos--;
                if (UCharacter.IsLowSurrogate(text[pos])) pos--;
                cpPos--;
                return Current();
            }
            else {
                return DONE;
            }
        }

        /// <summary>Implements CodePointIterator.getIndex() for String.</summary>
        /// <seealso cref="CodePointIterator.Index"/>
        public int Index
        {
            get
            {
                return cpPos;
            }
        }

        /// <summary>Compares the equality of two StringCodePointIterator objects.</summary>
        /// <param name="obj">the StringCodePointIterator object to be compared with.</param>
        /// <returns>
        /// true if the given obj is the same as this
        /// StringCodePointIterator object; false otherwise.
        /// </returns>
        public override bool Equals(object obj)
        {
            if (this == obj)
                return true;
            if (!(obj is StringCodePointIterator))
                return false;

            StringCodePointIterator that = (StringCodePointIterator) obj;

            if (GetHashCode() != that.JavaHashCode())
                return false;
            if (!text.Equals(that.text, StringComparison.Ordinal))
                return false;
            if (pos != that.pos || end != that.end)
                return false;
            return true;
        }

        /// <summary>Computes a hashcode for this iterator.</summary>
        /// <returns>A hash code</returns>
        public override int GetHashCode()
        {
            return text.JavaHashCode() ^ pos ^ end;
        }

        /// <summary>Creates a copy of this iterator.</summary>
        /// <returns>A copy of this</returns>
        public object Clone()
        {
            try {
                StringCodePointIterator other
                = (StringCodePointIterator) base.MemberwiseClone();
                return other;
            }
            catch (NotSupportedException) {
                throw new InvalidOperationException();
            }
        }
    }
}
