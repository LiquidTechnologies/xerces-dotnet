/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// A <see cref="Hashtable"/> that accepts a <c>null</c> key, as Java's <c>java.util.HashMap</c>
    /// does, for the maps whose Java code relies on it (a <c>null</c> namespace URI or prefix as a key).
    /// <see cref="Hashtable"/> throws <see cref="ArgumentNullException"/> for a <c>null</c> key; here
    /// the <c>null</c> key is stored under a private sentinel and reported back as <c>null</c> by the
    /// enumerator and <see cref="Keys"/>. The enumeration order is <see cref="Hashtable"/>'s, not Java's.
    /// </summary>
    [Serializable]
    public class JavaNullKeyHashtable : Hashtable, IEnumerable
    {
        private static readonly object NullKey = new NullKeySentinel();

        /// <summary>Java <c>new HashMap()</c>.</summary>
        public JavaNullKeyHashtable()
        {
        }

        /// <summary>Java <c>new HashMap(initialCapacity)</c>.</summary>
        public JavaNullKeyHashtable(int capacity) : base(capacity)
        {
        }

        private static object In(object? key) => key ?? NullKey;

        private static object? Out(object key) => key is NullKeySentinel ? null : key;

        /// <inheritdoc/>
        public override object this[object key]
        {
            get => base[In(key)];
            set => base[In(key)] = value;
        }

        /// <inheritdoc/>
        public override void Add(object key, object value) => base.Add(In(key), value);

        /// <inheritdoc/>
        public override bool Contains(object key) => base.Contains(In(key));

        /// <inheritdoc/>
        public override bool ContainsKey(object key) => base.ContainsKey(In(key));

        /// <inheritdoc/>
        public override void Remove(object key) => base.Remove(In(key));

        /// <inheritdoc/>
        public override ICollection Keys
        {
            get
            {
                ArrayList keys = new ArrayList(Count);
                foreach (object key in base.Keys)
                {
                    keys.Add(Out(key));
                }
                return keys;
            }
        }

        /// <inheritdoc/>
        public override IDictionaryEnumerator GetEnumerator() => new Enumerator(base.GetEnumerator());

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <inheritdoc/>
        public override void CopyTo(Array array, int arrayIndex)
        {
            foreach (DictionaryEntry entry in this)
            {
                array.SetValue(entry, arrayIndex++);
            }
        }

        /// <inheritdoc/>
        public override object Clone()
        {
            JavaNullKeyHashtable clone = new JavaNullKeyHashtable(Count);
            foreach (DictionaryEntry entry in this)
            {
                clone[entry.Key] = entry.Value;
            }
            return clone;
        }

        [Serializable]
        private sealed class NullKeySentinel
        {
            public override string ToString() => "null";
        }

        private sealed class Enumerator : IDictionaryEnumerator
        {
            private readonly IDictionaryEnumerator fInner;

            internal Enumerator(IDictionaryEnumerator inner)
            {
                fInner = inner;
            }

            public object Current => Entry;

            public DictionaryEntry Entry => new DictionaryEntry(Out(fInner.Key), fInner.Value);

            public object? Key => Out(fInner.Key);

            public object Value => fInner.Value;

            public bool MoveNext() => fInner.MoveNext();

            public void Reset() => fInner.Reset();
        }
    }
}
