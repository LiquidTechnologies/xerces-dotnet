/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Text;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// The part of ICU4J's <c>com.ibm.icu.lang.UCharacter</c> that the XPath 2.0 engine uses
    /// (code points and surrogates), over the .NET <see cref="char"/> APIs.
    /// </summary>
    public static class UCharacter
    {
        /// <summary>ICU <c>toChars(int)</c>: the UTF-16 form of a code point.</summary>
        /// <exception cref="ArgumentException">not a valid code point (0 to 0x10FFFF).</exception>
        public static char[] ToChars(int codePoint)
        {
            if (codePoint < 0 || codePoint > 0x10FFFF)
            {
                throw new ArgumentException("Illegal codepoint");
            }
            if (codePoint < 0x10000)
            {
                return new[] { (char)codePoint };
            }
            int v = codePoint - 0x10000;
            return new[] { (char)(0xD800 + (v >> 10)), (char)(0xDC00 + (v & 0x3FF)) };
        }

        /// <summary>ICU <c>isHighSurrogate(char)</c>.</summary>
        public static bool IsHighSurrogate(char ch)
        {
            return char.IsHighSurrogate(ch);
        }

        /// <summary>ICU <c>isLowSurrogate(char)</c>.</summary>
        public static bool IsLowSurrogate(char ch)
        {
            return char.IsLowSurrogate(ch);
        }

        /// <summary>ICU <c>toCodePoint(char, char)</c>: no validation, as in ICU.</summary>
        public static int ToCodePoint(char high, char low)
        {
            return ((high - 0xD800) << 10) + (low - 0xDC00) + 0x10000;
        }

        /// <summary>
        /// ICU <c>codePointCount(CharSequence, int, int)</c>: code points in
        /// <c>text[start..limit)</c>; an unpaired surrogate counts as one.
        /// </summary>
        public static int CodePointCount(string text, int start, int limit)
        {
            if (start < 0 || limit < start || limit > text.Length)
            {
                throw new IndexOutOfRangeException("start (" + start + ") or limit (" + limit
                                                   + ") invalid or out of range 0, " + text.Length);
            }
            int len = limit - start;
            while (limit > start)
            {
                char ch = text[--limit];
                while (ch >= 0xDC00 && ch <= 0xDFFF && limit > start)
                {
                    ch = text[--limit];
                    if (ch >= 0xD800 && ch <= 0xDBFF)
                    {
                        --len;
                        break;
                    }
                }
            }
            return len;
        }
    }

    /// <summary>
    /// The part of ICU4J's <c>com.ibm.icu.text.UTF16</c> that the XPath 2.0 engine uses.
    /// </summary>
    public static class UTF16
    {
        /// <summary>ICU <c>countCodePoint(String)</c>: an unpaired surrogate counts as one.</summary>
        public static int CountCodePoint(string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return 0;
            }
            return UCharacter.CodePointCount(source, 0, source.Length);
        }

        /// <summary>ICU <c>newString(int[], int, int)</c>: a string of code points.</summary>
        /// <exception cref="ArgumentException">a value is not a valid code point.</exception>
        public static string NewString(int[] codePoints, int offset, int count)
        {
            if (count < 0)
            {
                throw new ArgumentException();
            }
            var sb = new StringBuilder(count);
            for (int i = offset; i < offset + count; i++)
            {
                sb.Append(UCharacter.ToChars(codePoints[i]));
            }
            return sb.ToString();
        }
    }

    /// <summary>
    /// The part of ICU4J's <c>com.ibm.icu.text.Normalizer</c> that the XPath 2.0 engine uses
    /// (<c>fn:normalize-unicode</c>), over <see cref="string.Normalize(NormalizationForm)"/>.
    /// .NET and the ICU4J of the Java oracle may implement different Unicode versions; the
    /// XQTS tests only use long-assigned characters.
    /// </summary>
    public static class Normalizer
    {
        /// <summary>ICU <c>Normalizer.Mode</c>: a normalisation form.</summary>
        public sealed class Mode
        {
            internal Mode(NormalizationForm form)
            {
                Form = form;
            }

            internal NormalizationForm Form { get; }
        }

        /// <summary>Canonical decomposition followed by canonical composition.</summary>
        public static readonly Mode NFC = new Mode(NormalizationForm.FormC);

        /// <summary>Canonical decomposition.</summary>
        public static readonly Mode NFD = new Mode(NormalizationForm.FormD);

        /// <summary>Compatibility decomposition followed by canonical composition.</summary>
        public static readonly Mode NFKC = new Mode(NormalizationForm.FormKC);

        /// <summary>Compatibility decomposition.</summary>
        public static readonly Mode NFKD = new Mode(NormalizationForm.FormKD);

        /// <summary>ICU <c>normalize(String, Mode)</c>.</summary>
        public static string Normalize(string str, Mode mode)
        {
            return str.Normalize(mode.Form);
        }
    }
}
