/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *      http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System;
using System.Collections;
using System.Collections.Generic;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// The shape of <c>java.util.Iterator</c>, kept because it appears in the public JAXP/StAX
    /// APIs (e.g. <c>NamespaceContext.getPrefixes</c>, <c>StartElement.getAttributes</c>).
    /// Use <see cref="IteratorExtensions.AsEnumerable(Iterator)"/> to consume one with <c>foreach</c>.
    /// </summary>
    public interface Iterator
    {
        /// <summary>Returns <c>true</c> if the iteration has more elements.</summary>
        bool HasNext();

        /// <summary>Returns the next element.</summary>
        /// <exception cref="InvalidOperationException">if there are no more elements.</exception>
        object? Next();

        /// <summary>Removes the last element returned (optional operation).</summary>
        /// <exception cref="NotSupportedException">if removal is not supported.</exception>
        void Remove();
    }

    /// <summary>
    /// <c>java.util.Iterator&lt;T&gt;</c>: an <see cref="Iterator"/> whose <see cref="Next"/> is typed.
    /// </summary>
    public interface Iterator<T> : Iterator
    {
        /// <summary>Returns the next element.</summary>
        new T Next();
    }

    /// <summary>
    /// The shape of <c>java.util.Enumeration</c>, kept because it appears in public SAX APIs
    /// (e.g. <c>NamespaceSupport.getPrefixes</c>).
    /// </summary>
    public interface Enumeration
    {
        /// <summary>Returns <c>true</c> if there are more elements.</summary>
        bool HasMoreElements();

        /// <summary>Returns the next element.</summary>
        object? NextElement();
    }

    /// <summary>Adapters between <see cref="Iterator"/>/<see cref="Enumeration"/> and .NET enumeration.</summary>
    public static class IteratorExtensions
    {
        /// <summary>Enumerates the remaining elements of an iterator.</summary>
        public static IEnumerable AsEnumerable(this Iterator iterator)
        {
            while (iterator.HasNext())
            {
                yield return iterator.Next();
            }
        }

        /// <summary>Enumerates the remaining elements of an enumeration.</summary>
        public static IEnumerable AsEnumerable(this Enumeration enumeration)
        {
            while (enumeration.HasMoreElements())
            {
                yield return enumeration.NextElement();
            }
        }

        /// <summary>
        /// Wraps a .NET enumerable as an <see cref="Iterator"/>. Over an <see cref="IList"/> that is
        /// not fixed-size, <see cref="Iterator.Remove"/> removes the last element returned, as Java's
        /// list iterators do; otherwise the iterator is read-only.
        /// </summary>
        public static Iterator ToIterator(this IEnumerable enumerable)
        {
            if (enumerable is IList list && !list.IsFixedSize && !list.IsReadOnly)
            {
                return new ListIndexIterator(list);
            }
            return new EnumeratorIterator(enumerable.GetEnumerator());
        }

        /// <summary>Java <c>List&lt;T&gt;.iterator()</c>: a typed iterator whose <see cref="Iterator.Remove"/> works.</summary>
        public static Iterator<T> ToIterator<T>(this List<T> list)
        {
            return new GenericListIterator<T>(list);
        }

        /// <summary>Index-based iterator over a raw list, with Java's <c>remove()</c>.</summary>
        private sealed class ListIndexIterator : Iterator
        {
            private readonly IList list;
            private int cursor;
            private int lastRet = -1;

            internal ListIndexIterator(IList list)
            {
                this.list = list;
            }

            public bool HasNext()
            {
                return cursor < list.Count;
            }

            public object? Next()
            {
                if (cursor >= list.Count)
                {
                    throw new InvalidOperationException("No more elements.");
                }
                lastRet = cursor;
                return list[cursor++];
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
        }

        /// <summary>Index-based typed iterator over a <see cref="List{T}"/>, with Java's <c>remove()</c>.</summary>
        private sealed class GenericListIterator<T> : Iterator<T>
        {
            private readonly List<T> list;
            private int cursor;
            private int lastRet = -1;

            internal GenericListIterator(List<T> list)
            {
                this.list = list;
            }

            public bool HasNext()
            {
                return cursor < list.Count;
            }

            public T Next()
            {
                if (cursor >= list.Count)
                {
                    throw new InvalidOperationException("No more elements.");
                }
                lastRet = cursor;
                return list[cursor++];
            }

            object? Iterator.Next()
            {
                return Next();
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
        }

        /// <summary>Wraps a .NET enumerable as an <see cref="Enumeration"/>.</summary>
        public static Enumeration ToEnumeration(this IEnumerable enumerable)
        {
            return new EnumeratorIterator(enumerable.GetEnumerator());
        }

        private sealed class EnumeratorIterator : Iterator, Enumeration
        {
            private readonly IEnumerator fEnumerator;
            private bool fPeeked;
            private bool fHasNext;

            internal EnumeratorIterator(IEnumerator enumerator)
            {
                fEnumerator = enumerator;
            }

            public bool HasNext()
            {
                if (!fPeeked)
                {
                    fHasNext = fEnumerator.MoveNext();
                    fPeeked = true;
                }
                return fHasNext;
            }

            public object? Next()
            {
                if (!HasNext())
                {
                    throw new InvalidOperationException("No more elements.");
                }
                fPeeked = false;
                return fEnumerator.Current;
            }

            public void Remove()
            {
                throw new NotSupportedException();
            }

            public bool HasMoreElements()
            {
                return HasNext();
            }

            public object? NextElement()
            {
                return Next();
            }
        }
    }
}
