/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.util.StringTokenizer</c> (delimiters not returned as tokens): splits a string
    /// into the runs of characters that are not delimiters.
    /// </summary>
    public class StringTokenizer
    {
        private readonly string str;
        private readonly string delimiters;
        private int position;

        /// <summary>Tokenizer on Java's default delimiters (space, tab, newline, carriage return, form feed).</summary>
        public StringTokenizer(string str)
            : this(str, " \t\n\r\f")
        {
        }

        /// <summary>Tokenizer on the given delimiter characters.</summary>
        public StringTokenizer(string str, string delim)
        {
            this.str = str ?? throw new NullReferenceException();
            delimiters = delim;
        }

        private bool IsDelimiter(char c)
        {
            return delimiters != null && delimiters.IndexOf(c) >= 0;
        }

        private int SkipDelimiters(int pos)
        {
            while (pos < str.Length && IsDelimiter(str[pos]))
            {
                pos++;
            }
            return pos;
        }

        private int ScanToken(int pos)
        {
            while (pos < str.Length && !IsDelimiter(str[pos]))
            {
                pos++;
            }
            return pos;
        }

        /// <summary>Java <c>hasMoreTokens()</c>.</summary>
        public bool HasMoreTokens()
        {
            return SkipDelimiters(position) < str.Length;
        }

        /// <summary>Java <c>hasMoreElements()</c>.</summary>
        public bool HasMoreElements()
        {
            return HasMoreTokens();
        }

        /// <summary>Java <c>nextToken()</c>.</summary>
        /// <exception cref="InvalidOperationException">if there are no more tokens (Java <c>NoSuchElementException</c>).</exception>
        public string NextToken()
        {
            position = SkipDelimiters(position);
            if (position >= str.Length)
            {
                throw new InvalidOperationException();
            }
            int start = position;
            position = ScanToken(position);
            return str.Substring(start, position - start);
        }

        /// <summary>Java <c>nextElement()</c>.</summary>
        public object NextElement()
        {
            return NextToken();
        }

        /// <summary>Java <c>countTokens()</c>: the tokens left, without consuming them.</summary>
        public int CountTokens()
        {
            int count = 0;
            int pos = position;
            while (true)
            {
                pos = SkipDelimiters(pos);
                if (pos >= str.Length)
                {
                    return count;
                }
                pos = ScanToken(pos);
                count++;
            }
        }
    }
}
