/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>Object.hashCode()</c> call sites. .NET string hash codes are randomized per process
    /// and differ from Java's, while Xerces relies on Java's values: <c>SymbolTable.hash(String)</c>
    /// must equal its <c>hash(char[], int, int)</c> (<c>31*h + c</c>), and bucket order decides the
    /// iteration order of tables such as <c>SymbolHash</c>. Other objects use their own
    /// <see cref="object.GetHashCode"/>.
    /// </summary>
    public static class JavaObjects
    {
        /// <summary>
        /// Java <c>hashCode()</c>: Java's algorithm for strings and boxed primitives (the string
        /// overload is <see cref="JavaStringExtensions.JavaHashCode(string)"/>).
        /// </summary>
        public static int JavaHashCode(this object o)
        {
            switch (o)
            {
                case string s:
                    return s.JavaHashCode();
                case bool b:
                    return b ? 1231 : 1237;
                case long l:
                    return unchecked((int)(l ^ (long)((ulong)l >> 32)));
                case double d:
                    long bits = JavaDouble.DoubleToLongBits(d);
                    return unchecked((int)(bits ^ (long)((ulong)bits >> 32)));
                case float f:
                    return JavaFloat.FloatToIntBits(f);
                default:
                    return o.GetHashCode();
            }
        }
    }
}
