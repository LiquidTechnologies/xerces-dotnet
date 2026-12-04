/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: replaces the engine's org.eclipse.wst.xml.xpath2.processor.regex
// .PatternSyntaxException (Oracle JDK code, not ported) with the same public shape.

using System;
using System.Text;

namespace LiquidTechnologies.XPath2.Processor.Regex
{
    /// <summary>
    /// A syntax error in a regular expression (Java's <c>PatternSyntaxException</c>, which extends
    /// <c>IllegalArgumentException</c>; here <see cref="ArgumentException"/>).
    /// </summary>
    public class PatternSyntaxException : ArgumentException
    {
        private readonly string desc;
        private readonly string pattern;
        private readonly int index;

        /// <summary>Java <c>PatternSyntaxException(String desc, String regex, int index)</c>.</summary>
        public PatternSyntaxException(string desc, string regex, int index)
        {
            this.desc = desc;
            pattern = regex;
            this.index = index;
        }

        /// <summary>Java <c>getIndex()</c>: the error position, or -1.</summary>
        public virtual int GetIndex() => index;

        /// <summary>Java <c>getDescription()</c>.</summary>
        public virtual string GetDescription() => desc;

        /// <summary>Java <c>getPattern()</c>.</summary>
        public virtual string GetPattern() => pattern;

        /// <summary>Java <c>getMessage()</c>: the description, the index, the pattern and a caret under the error.</summary>
        public override string Message
        {
            get
            {
                var sb = new StringBuilder();
                sb.Append(desc);
                if (index >= 0)
                {
                    sb.Append(" near index ").Append(index);
                }
                sb.Append(Environment.NewLine).Append(pattern);
                if (index >= 0)
                {
                    sb.Append(Environment.NewLine).Append(' ', index).Append('^');
                }
                return sb.ToString();
            }
        }
    }
}
