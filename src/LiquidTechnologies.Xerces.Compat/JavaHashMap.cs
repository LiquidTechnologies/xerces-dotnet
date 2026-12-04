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
    /// A <see cref="Hashtable"/> that enumerates in Java <c>java.util.HashMap</c>'s order, for the
    /// maps whose iteration order reaches Xerces output (which error is reported first). Java's order
    /// is its bucket order: <see cref="JavaObjects.JavaHashCode"/> spread (<c>h ^ (h &gt;&gt;&gt; 16)</c>)
    /// and masked by the table size, which starts at the initial capacity and doubles when the size
    /// passes 0.75 of it (it never shrinks, also not on <c>clear()</c>); entries sharing a bucket keep
    /// their insertion order. Java's tree bins (8 or more keys in one bucket) are not reproduced.
    /// Enumerations and <see cref="Keys"/>/<see cref="Values"/> are snapshots.
    /// </summary>
    [Serializable]
    public class JavaHashMap : Hashtable, IEnumerable
    {
        private const int MaximumCapacity = 1 << 30;

        private readonly Dictionary<object, long> fOrder = new Dictionary<object, long>();
        private readonly int fInitialCapacity;
        private int fCapacity;
        private long fNext;

        /// <summary>Java <c>new HashMap()</c>: initial capacity 16.</summary>
        public JavaHashMap() : this(16)
        {
        }

        /// <summary>Java <c>new HashMap(initialCapacity)</c>.</summary>
        public JavaHashMap(int initialCapacity) : base(Math.Max(initialCapacity, 0))
        {
            if (initialCapacity < 0)
            {
                throw new ArgumentException("Illegal initial capacity: " + initialCapacity);
            }
            fInitialCapacity = TableSizeFor(initialCapacity);
        }

        /// <summary>Java <c>HashMap.tableSizeFor</c>: the power of two at or above <paramref name="cap"/>.</summary>
        private static int TableSizeFor(int cap)
        {
            int n = 1;
            while (n < cap && n < MaximumCapacity)
            {
                n <<= 1;
            }
            return n;
        }

        private void Added(object key)
        {
            fOrder[key] = fNext++;
            if (fCapacity == 0)
            {
                fCapacity = fInitialCapacity;
            }
            if (Count > (int)(fCapacity * 0.75f) && fCapacity < MaximumCapacity)
            {
                fCapacity <<= 1;
            }
        }

        /// <inheritdoc/>
        public override object this[object key]
        {
            get
            {
                return base[key];
            }
            set
            {
                bool existed = base.ContainsKey(key);
                base[key] = value;
                if (!existed)
                {
                    Added(key);
                }
            }
        }

        /// <inheritdoc/>
        public override void Add(object key, object value)
        {
            base.Add(key, value);
            Added(key);
        }

        /// <inheritdoc/>
        public override void Remove(object key)
        {
            base.Remove(key);
            fOrder.Remove(key);
        }

        /// <inheritdoc/>
        public override void Clear()
        {
            base.Clear();
            fOrder.Clear();
        }

        /// <inheritdoc/>
        public override object Clone()
        {
            var copy = new JavaHashMap(fInitialCapacity);
            foreach (DictionaryEntry entry in Ordered())
            {
                copy.Add(entry.Key, entry.Value);
            }
            return copy;
        }

        /// <summary>The entries in Java <c>HashMap</c> iteration order.</summary>
        private List<DictionaryEntry> Ordered()
        {
            var entries = new List<DictionaryEntry>(Count);
            IDictionaryEnumerator e = base.GetEnumerator();
            while (e.MoveNext())
            {
                entries.Add(e.Entry);
            }
            int mask = fCapacity - 1;
            entries.Sort((a, b) =>
            {
                int ba = Bucket(a.Key, mask);
                int bb = Bucket(b.Key, mask);
                return ba != bb ? ba.CompareTo(bb) : fOrder[a.Key].CompareTo(fOrder[b.Key]);
            });
            return entries;
        }

        private static int Bucket(object key, int mask)
        {
            int h = key.JavaHashCode();
            return (h ^ (int)((uint)h >> 16)) & mask;
        }

        /// <inheritdoc/>
        public override IDictionaryEnumerator GetEnumerator()
        {
            return new Enumerator(Ordered());
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <inheritdoc/>
        public override ICollection Keys
        {
            get
            {
                var keys = new ArrayList(Count);
                foreach (DictionaryEntry entry in Ordered())
                {
                    keys.Add(entry.Key);
                }
                return keys;
            }
        }

        /// <inheritdoc/>
        public override ICollection Values
        {
            get
            {
                var values = new ArrayList(Count);
                foreach (DictionaryEntry entry in Ordered())
                {
                    values.Add(entry.Value);
                }
                return values;
            }
        }

        /// <inheritdoc/>
        public override void CopyTo(Array array, int arrayIndex)
        {
            foreach (DictionaryEntry entry in Ordered())
            {
                array.SetValue(entry, arrayIndex++);
            }
        }

        private sealed class Enumerator : IDictionaryEnumerator
        {
            private readonly List<DictionaryEntry> fEntries;
            private int fIndex = -1;

            internal Enumerator(List<DictionaryEntry> entries)
            {
                fEntries = entries;
            }

            public DictionaryEntry Entry
            {
                get
                {
                    if (fIndex < 0 || fIndex >= fEntries.Count)
                    {
                        throw new InvalidOperationException();
                    }
                    return fEntries[fIndex];
                }
            }

            public object Key => Entry.Key;

            public object Value => Entry.Value;

            public object Current => Entry;

            public bool MoveNext()
            {
                if (fIndex < fEntries.Count)
                {
                    fIndex++;
                }
                return fIndex < fEntries.Count;
            }

            public void Reset()
            {
                fIndex = -1;
            }
        }
    }
}
