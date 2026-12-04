/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: part of the regex rewrite over System.Text.RegularExpressions. Not converted
// from Java; the table itself is UnicodeBlocks.cs (generated).

using System.Collections.Generic;
using System.Globalization;

namespace LiquidTechnologies.XPath2.Processor.Regex
{
    internal static partial class UnicodeBlocks
    {
        private static Dictionary<string, int> byName;

        /// <summary>
        /// Java's <c>Character.UnicodeBlock.forName(name)</c> as a code point set: the canonical
        /// name, the name without spaces or the constant name, in any case; <c>null</c> if unknown.
        /// </summary>
        internal static CodePointSet ForName(string name)
        {
            lock (Names)
            {
                if (byName == null)
                {
                    var d = new Dictionary<string, int>();
                    for (int i = 0; i < Names.Length; i += 2)
                    {
                        d[(string)Names[i]] = (int)Names[i + 1];
                    }
                    byName = d;
                }
            }
            if (!byName.TryGetValue(name.ToUpper(CultureInfo.GetCultureInfo("en-US")), out int index))
            {
                return null;
            }
            return CodePointSet.Named("blk:" + index, () => CodePointSet.FromPairs(Ranges[index]));
        }
    }
}
