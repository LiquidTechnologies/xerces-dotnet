/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections;
using System.Collections.Generic;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java's raw <c>java.util.TreeSet</c>: a set kept in the order of a <see cref="Comparator"/>
    /// (or the elements' natural order), where two elements the comparator calls equal are the
    /// same element. Enumeration is in ascending order. The XPath 2.0 engine uses it to sort
    /// nodes into document order and remove duplicates.
    /// </summary>
    public class TreeSet : ICollection
    {
        private readonly List<object> items = new List<object>();
        private readonly Comparator? comparator;

        /// <summary>Java <c>new TreeSet()</c>: natural order.</summary>
        public TreeSet()
        {
        }

        /// <summary>Java <c>new TreeSet(Comparator)</c>; <c>null</c> means natural order.</summary>
        public TreeSet(Comparator? comparator)
        {
            this.comparator = comparator;
        }

        /// <summary>The number of elements (Java <c>size()</c>).</summary>
        public int Count => items.Count;

        /// <summary>Java <c>isEmpty()</c>.</summary>
        public bool IsEmpty() => items.Count == 0;

        /// <summary>Java <c>comparator()</c>.</summary>
        public Comparator? Comparator() => comparator;

        /// <summary>Java <c>add(Object)</c>: false if an equal element is already present.</summary>
        public bool Add(object o)
        {
            int i = Find(o);
            if (i >= 0)
            {
                return false;
            }
            items.Insert(~i, o);
            return true;
        }

        /// <summary>Java <c>remove(Object)</c>.</summary>
        public bool Remove(object o)
        {
            int i = Find(o);
            if (i < 0)
            {
                return false;
            }
            items.RemoveAt(i);
            return true;
        }

        /// <summary>Java <c>contains(Object)</c>.</summary>
        public bool Contains(object o) => Find(o) >= 0;

        /// <summary>Java <c>clear()</c>.</summary>
        public void Clear() => items.Clear();

        /// <summary>Java <c>first()</c>.</summary>
        /// <exception cref="InvalidOperationException">the set is empty.</exception>
        public object First()
        {
            if (items.Count == 0)
            {
                throw new InvalidOperationException();
            }
            return items[0];
        }

        /// <summary>Java <c>last()</c>.</summary>
        /// <exception cref="InvalidOperationException">the set is empty.</exception>
        public object Last()
        {
            if (items.Count == 0)
            {
                throw new InvalidOperationException();
            }
            return items[items.Count - 1];
        }

        /// <summary>Enumerates the elements in ascending order.</summary>
        public IEnumerator GetEnumerator() => items.GetEnumerator();

        bool ICollection.IsSynchronized => false;

        object ICollection.SyncRoot => this;

        void ICollection.CopyTo(Array array, int index) => ((ICollection)items).CopyTo(array, index);

        /// <summary>The index of an element equal to <paramref name="o"/>, or the complement of its insertion point.</summary>
        private int Find(object o)
        {
            int lo = 0;
            int hi = items.Count - 1;
            while (lo <= hi)
            {
                int mid = (lo + hi) >> 1;
                int c = Compare(items[mid], o);
                if (c < 0)
                {
                    lo = mid + 1;
                }
                else if (c > 0)
                {
                    hi = mid - 1;
                }
                else
                {
                    return mid;
                }
            }
            return ~lo;
        }

        private int Compare(object a, object b)
        {
            if (comparator != null)
            {
                return comparator.Compare(a, b);
            }
            if (b == null)
            {
                throw new NullReferenceException();
            }
            if (a is string sa && b is string sb)
            {
                return string.CompareOrdinal(sa, sb); // Java String.compareTo
            }
            if (a is IComparable ca)
            {
                return ca.CompareTo(b);
            }
            throw new InvalidCastException(a.GetType().FullName + " cannot be cast to java.lang.Comparable");
        }
    }

    /// <summary>Java <c>Collection</c> methods on the raw collections the port maps it to.</summary>
    public static class JavaCollectionExtensions
    {
        /// <summary>
        /// Java <c>Collection.add(Object)</c> on an <see cref="ICollection"/> (the port's type for a
        /// raw <c>java.util.Collection</c>): an <see cref="IList"/> or a <see cref="TreeSet"/>.
        /// Returns whether the collection changed.
        /// </summary>
        /// <exception cref="NotSupportedException">another kind of collection.</exception>
        public static bool Add(this ICollection collection, object o)
        {
            switch (collection)
            {
                case TreeSet set:
                    return set.Add(o);
                case IList list:
                    list.Add(o);
                    return true;
                default:
                    throw new NotSupportedException("add on " + collection.GetType().FullName);
            }
        }

        /// <summary>Java <c>Collection.clear()</c> on an <see cref="ICollection"/> (see <see cref="Add"/>).</summary>
        /// <exception cref="NotSupportedException">another kind of collection.</exception>
        public static void Clear(this ICollection collection)
        {
            switch (collection)
            {
                case TreeSet set:
                    set.Clear();
                    break;
                case IList list:
                    list.Clear();
                    break;
                case IDictionary map:
                    map.Clear();
                    break;
                default:
                    throw new NotSupportedException("clear on " + collection.GetType().FullName);
            }
        }
    }
}
