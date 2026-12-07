/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>Java <c>List.listIterator()</c> on a raw <see cref="IList"/>.</summary>
    public static class ListIteratorExtensions
    {
        /// <summary>Java <c>list.listIterator()</c>: a list iterator at the start of the list.</summary>
        public static ListIterator ListIterator(this IList list)
        {
            return new ListItr(list, 0);
        }

        /// <summary>Java <c>list.listIterator(index)</c>.</summary>
        /// <exception cref="ArgumentOutOfRangeException">index is outside 0..Count (Java's IndexOutOfBoundsException).</exception>
        public static ListIterator ListIterator(this IList list, int index)
        {
            if (index < 0 || index > list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index: " + index);
            }
            return new ListItr(list, index);
        }

        /// <summary>Java's <c>ArrayList.ListItr</c>: a cursor between elements, with set/add/remove.</summary>
        private sealed class ListItr : ListIterator
        {
            private readonly IList list;
            private int cursor;
            private int lastRet = -1;

            internal ListItr(IList list, int index)
            {
                this.list = list;
                cursor = index;
            }

            public bool HasNext()
            {
                return cursor < list.Count;
            }

            public object Next()
            {
                if (cursor >= list.Count)
                {
                    throw new InvalidOperationException("No more elements.");
                }
                lastRet = cursor;
                return list[cursor++];
            }

            public bool HasPrevious()
            {
                return cursor > 0;
            }

            public object? Previous()
            {
                if (cursor <= 0)
                {
                    throw new InvalidOperationException("No previous element.");
                }
                cursor--;
                lastRet = cursor;
                return list[cursor];
            }

            public int NextIndex()
            {
                return cursor;
            }

            public int PreviousIndex()
            {
                return cursor - 1;
            }

            public void Remove()
            {
                if (lastRet < 0)
                {
                    throw new InvalidOperationException();
                }
                list.RemoveAt(lastRet);
                cursor = lastRet;
                lastRet = -1;
            }

            public void Set(object? o)
            {
                if (lastRet < 0)
                {
                    throw new InvalidOperationException();
                }
                list[lastRet] = o;
            }

            public void Add(object? o)
            {
                list.Insert(cursor++, o);
                lastRet = -1;
            }
        }
    }
}
