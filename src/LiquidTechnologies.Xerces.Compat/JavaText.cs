/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Globalization;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.text.CharacterIterator</c>: bidirectional iteration over text. An abstract class
    /// rather than an interface so that it can carry the <see cref="DONE"/> constant.
    /// </summary>
    public abstract class CharacterIterator
    {
        /// <summary>Returned when the iterator has reached the end or start of the text.</summary>
        public const char DONE = '￿';

        /// <summary>Sets the position to the first character and returns it.</summary>
        public abstract char First();

        /// <summary>Sets the position to the last character and returns it.</summary>
        public abstract char Last();

        /// <summary>The character at the current position, or <see cref="DONE"/>.</summary>
        public abstract char Current();

        /// <summary>Advances by one character and returns it, or <see cref="DONE"/>.</summary>
        public abstract char Next();

        /// <summary>Moves back by one character and returns it, or <see cref="DONE"/>.</summary>
        public abstract char Previous();

        /// <summary>Sets the position and returns the character there, or <see cref="DONE"/>.</summary>
        public abstract char SetIndex(int position);

        /// <summary>The start index of the text.</summary>
        public abstract int GetBeginIndex();

        /// <summary>The end index of the text (one past the last character).</summary>
        public abstract int GetEndIndex();

        /// <summary>The current position.</summary>
        public abstract int GetIndex();

        /// <summary>A copy of this iterator.</summary>
        public abstract object Clone();
    }

    /// <summary>Java <c>java.text.StringCharacterIterator</c>.</summary>
    public sealed class StringCharacterIterator : CharacterIterator
    {
        private string text;
        private int begin;
        private int end;
        private int pos;

        /// <summary>Iterates over the whole string, starting at index 0.</summary>
        public StringCharacterIterator(string text)
            : this(text, 0)
        {
        }

        /// <summary>Iterates over the whole string, starting at <paramref name="pos"/>.</summary>
        public StringCharacterIterator(string text, int pos)
            : this(text, 0, text.Length, pos)
        {
        }

        /// <summary>Iterates over text[begin..end), starting at <paramref name="pos"/>.</summary>
        public StringCharacterIterator(string text, int begin, int end, int pos)
        {
            if (text == null)
            {
                throw new NullReferenceException();
            }
            if (begin < 0 || begin > end || end > text.Length)
            {
                throw new ArgumentException("Invalid substring range");
            }
            if (pos < begin || pos > end)
            {
                throw new ArgumentException("Invalid position");
            }
            this.text = text;
            this.begin = begin;
            this.end = end;
            this.pos = pos;
        }

        /// <summary>Resets the iterator to the start of a new string (Java <c>setText</c>).</summary>
        public void SetText(string text)
        {
            if (text == null)
            {
                throw new NullReferenceException();
            }
            this.text = text;
            begin = 0;
            end = text.Length;
            pos = 0;
        }

        /// <inheritdoc/>
        public override char First()
        {
            pos = begin;
            return Current();
        }

        /// <inheritdoc/>
        public override char Last()
        {
            pos = end != begin ? end - 1 : end;
            return Current();
        }

        /// <inheritdoc/>
        public override char SetIndex(int position)
        {
            if (position < begin || position > end)
            {
                throw new ArgumentException("Invalid index");
            }
            pos = position;
            return Current();
        }

        /// <inheritdoc/>
        public override char Current()
        {
            return pos >= begin && pos < end ? text[pos] : DONE;
        }

        /// <inheritdoc/>
        public override char Next()
        {
            if (pos < end - 1)
            {
                pos++;
                return text[pos];
            }
            pos = end;
            return DONE;
        }

        /// <inheritdoc/>
        public override char Previous()
        {
            if (pos > begin)
            {
                pos--;
                return text[pos];
            }
            return DONE;
        }

        /// <inheritdoc/>
        public override int GetBeginIndex()
        {
            return begin;
        }

        /// <inheritdoc/>
        public override int GetEndIndex()
        {
            return end;
        }

        /// <inheritdoc/>
        public override int GetIndex()
        {
            return pos;
        }

        /// <inheritdoc/>
        public override object Clone()
        {
            return MemberwiseClone();
        }
    }

    /// <summary>
    /// Java <c>java.text.Collator</c>, on <see cref="CompareInfo"/>. The strengths map to
    /// <see cref="CompareOptions"/>: PRIMARY ignores case and accents, SECONDARY ignores case,
    /// TERTIARY and IDENTICAL compare culture-sensitively with no options (IDENTICAL then breaks
    /// ties ordinally). .NET's culture data differs from the JDK's, so orderings can differ in
    /// detail.
    /// </summary>
    public class Collator
    {
        /// <summary>Base letters differ.</summary>
        public const int PRIMARY = 0;

        /// <summary>Accents differ.</summary>
        public const int SECONDARY = 1;

        /// <summary>Case differs.</summary>
        public const int TERTIARY = 2;

        /// <summary>Any difference.</summary>
        public const int IDENTICAL = 3;

        private readonly CompareInfo compareInfo;
        private int strength = TERTIARY;

        private Collator(CultureInfo locale)
        {
            compareInfo = locale.CompareInfo;
        }

        /// <summary>The collator of the current culture (Java <c>getInstance()</c>).</summary>
        public static Collator GetInstance()
        {
            return new Collator(CultureInfo.CurrentCulture);
        }

        /// <summary>The collator of a culture (Java <c>getInstance(Locale)</c>).</summary>
        public static Collator GetInstance(CultureInfo locale)
        {
            return new Collator(locale ?? CultureInfo.InvariantCulture);
        }

        /// <summary>The strength (Java <c>getStrength()</c>).</summary>
        public virtual int GetStrength()
        {
            return strength;
        }

        /// <summary>Sets the strength (Java <c>setStrength(int)</c>).</summary>
        public virtual void SetStrength(int newStrength)
        {
            if (newStrength < PRIMARY || newStrength > IDENTICAL)
            {
                throw new ArgumentException("Incorrect comparison level.");
            }
            strength = newStrength;
        }

        /// <summary>Compares two strings by this collator's rules (negative, zero or positive).</summary>
        public virtual int Compare(string source, string target)
        {
            CompareOptions options;
            switch (strength)
            {
                case PRIMARY:
                    options = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
                    break;
                case SECONDARY:
                    options = CompareOptions.IgnoreCase;
                    break;
                default:
                    options = CompareOptions.None;
                    break;
            }
            int r = compareInfo.Compare(source, target, options);
            if (r == 0 && strength == IDENTICAL)
            {
                r = string.CompareOrdinal(source, target);
            }
            return Math.Sign(r);
        }

        /// <summary>Whether two strings are equal by this collator's rules.</summary>
        public virtual bool Equals(string source, string target)
        {
            return Compare(source, target) == 0;
        }
    }
}
