/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>The parts of <c>java.util.Arrays</c> used by Xerces.</summary>
    public static class JavaArrays
    {
        /// <summary>Java <c>Arrays.asList(a...)</c>, as a copy (callers do not write through to the array).</summary>
        public static List<T> AsList<T>(params T[] a)
        {
            return new List<T>(a);
        }

        /// <summary>
        /// Java <c>new T[rows][columns]</c>: a jagged array with every row allocated (C# can only
        /// size the first dimension of a jagged array creation).
        /// </summary>
        public static T[][] NewArray<T>(int rows, int columns)
        {
            T[][] a = new T[rows][];
            for (int i = 0; i < rows; i++)
            {
                a[i] = new T[columns];
            }
            return a;
        }

        /// <summary>Java <c>Arrays.fill(a, val)</c>.</summary>
        public static void Fill<T>(T[] a, T val)
        {
            Fill(a, 0, a.Length, val);
        }

        /// <summary>Java <c>Arrays.fill(a, fromIndex, toIndex, val)</c> (end index exclusive).</summary>
        /// <exception cref="ArgumentException"><paramref name="fromIndex"/> &gt; <paramref name="toIndex"/>.</exception>
        /// <exception cref="IndexOutOfRangeException">An index is outside the array.</exception>
        public static void Fill<T>(T[] a, int fromIndex, int toIndex, T val)
        {
            if (fromIndex > toIndex)
            {
                throw new ArgumentException("fromIndex(" + fromIndex + ") > toIndex(" + toIndex + ")");
            }
            if (fromIndex < 0 || toIndex > a.Length)
            {
                throw new IndexOutOfRangeException();
            }
            for (int i = fromIndex; i < toIndex; i++)
            {
                a[i] = val;
            }
        }

        /// <summary>Java <c>Arrays.equals(a, b)</c>: both null, or same length and equal elements.</summary>
        public static bool Equals<T>(T[] a, T[] b)
        {
            if (ReferenceEquals(a, b))
            {
                return true;
            }
            if (a == null || b == null || a.Length != b.Length)
            {
                return false;
            }
            EqualityComparer<T> cmp = EqualityComparer<T>.Default;
            for (int i = 0; i < a.Length; i++)
            {
                if (!cmp.Equals(a[i], b[i]))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
