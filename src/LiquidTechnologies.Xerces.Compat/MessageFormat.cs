/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.text.MessageFormat.format(String, Object...)</c> for the patterns Xerces uses:
    /// <c>{n}</c> placeholders and Java quoting (<c>''</c> is a quote, <c>'...'</c> is literal
    /// text). Unlike <see cref="string.Format(string, object[])"/>, a placeholder without a matching
    /// argument is kept as <c>{n}</c>. Typed placeholders (<c>{0,number}</c> etc.) are not used by
    /// the Xerces message files and are rejected.
    /// </summary>
    public static class MessageFormat
    {
        /// <summary>Formats a pattern with arguments, Java style.</summary>
        /// <exception cref="ArgumentException">The pattern is malformed (unmatched braces, a bad
        /// argument index, or a format type).</exception>
        public static string Format(string pattern, params object?[] arguments)
        {
            if (pattern == null)
            {
                throw new ArgumentNullException(nameof(pattern));
            }
            var sb = new StringBuilder(pattern.Length + 16);
            bool inQuote = false;
            int i = 0;
            int n = pattern.Length;
            while (i < n)
            {
                char c = pattern[i];
                if (c == '\'')
                {
                    if (i + 1 < n && pattern[i + 1] == '\'')
                    {
                        sb.Append('\'');
                        i += 2;
                    }
                    else
                    {
                        inQuote = !inQuote;
                        i++;
                    }
                    continue;
                }
                if (inQuote || c != '{')
                {
                    // a lone '}' outside a placeholder is literal, as in Java
                    sb.Append(c);
                    i++;
                    continue;
                }
                int close = pattern.IndexOf('}', i + 1);
                if (close < 0)
                {
                    throw new ArgumentException("Unmatched braces in the pattern.");
                }
                string segment = pattern.Substring(i + 1, close - i - 1);
                if (segment.IndexOf(',') >= 0 || segment.IndexOf('{') >= 0 || segment.IndexOf('\'') >= 0)
                {
                    throw new ArgumentException("Unsupported MessageFormat element: {" + segment + "}");
                }
                if (!int.TryParse(segment, NumberStyles.None, CultureInfo.InvariantCulture, out int index))
                {
                    throw new ArgumentException("can't parse argument number: " + segment);
                }
                if (arguments == null || index >= arguments.Length)
                {
                    sb.Append('{').Append(segment).Append('}');
                }
                else
                {
                    sb.Append(FormatArgument(arguments[index]));
                }
                i = close + 1;
            }
            return sb.ToString();
        }

        // Java: Number -> NumberFormat.getInstance(default locale); String as is; else toString().
        private static string FormatArgument(object? o)
        {
            switch (o)
            {
                case null:
                    return "null";
                case string s:
                    return s;
                case sbyte _:
                case byte _:
                case short _:
                case ushort _:
                case int _:
                case uint _:
                case long _:
                    return Convert.ToInt64(o, CultureInfo.InvariantCulture).ToString("#,##0", CultureInfo.CurrentCulture);
                case ulong ul:
                    return ul.ToString("#,##0", CultureInfo.CurrentCulture);
                case BigInteger bi:
                    return bi.ToString("#,##0", CultureInfo.CurrentCulture);
                case float f:
                    return FormatDouble(f);
                case double d:
                    return FormatDouble(d);
                case decimal m:
                    return Math.Round(m, 3, MidpointRounding.ToEven).ToString("#,##0.###", CultureInfo.CurrentCulture);
                case BigDecimal bd:
                    return FormatDouble(bd.DoubleValue());
                default:
                    return JavaString.ValueOf(o);
            }
        }

        // Java DecimalFormat "#,##0.###" with HALF_EVEN rounding.
        private static string FormatDouble(double d)
        {
            NumberFormatInfo nfi = NumberFormatInfo.CurrentInfo;
            if (double.IsNaN(d))
            {
                return "�";
            }
            if (double.IsInfinity(d))
            {
                return d > 0 ? "∞" : "-∞";
            }
            if (Math.Abs(d) < 7.9e27)
            {
                decimal m = Math.Round((decimal)d, 3, MidpointRounding.ToEven);
                string r = m.ToString("#,##0.###", nfi);
                return (m == 0 && (d < 0 || (d == 0 && 1 / d < 0))) ? "-" + r : r;
            }
            return d.ToString("#,##0", nfi);
        }
    }
}
