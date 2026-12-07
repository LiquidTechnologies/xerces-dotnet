/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>java.util.WeakHashMap</c>: a map whose keys are held weakly and compared with
    /// <see cref="object.Equals(object)"/>, as in Java. Entries whose key has been collected are
    /// removed on the next access. A <c>null</c> key is held strongly.
    /// </summary>
    public class JavaWeakHashMap<TKey, TValue> where TKey : class
    {
        private readonly Dictionary<WeakKey, TValue> map = new Dictionary<WeakKey, TValue>();
        private bool hasNullKey;
        private TValue? nullValue;

        /// <summary>The value for a key, or the default (<c>null</c>) when absent (Java <c>get</c>).</summary>
        public virtual TValue? Get(object? key)
        {
            Expunge();
            if (key == null)
            {
                return hasNullKey ? nullValue : default(TValue);
            }
            TValue v;
            return map.TryGetValue(new WeakKey(key, false), out v) ? v : default(TValue);
        }

        /// <summary>Whether the map holds the key (Java <c>containsKey</c>).</summary>
        public virtual bool ContainsKey(object? key)
        {
            Expunge();
            return key == null ? hasNullKey : map.ContainsKey(new WeakKey(key, false));
        }

        /// <summary>Maps a key to a value; returns the previous value or the default (Java <c>put</c>).</summary>
        public virtual TValue? Put(TKey? key, TValue value)
        {
            Expunge();
            TValue? old;
            if (key == null)
            {
                old = hasNullKey ? nullValue : default(TValue);
                hasNullKey = true;
                nullValue = value;
                return old;
            }
            WeakKey k = new WeakKey(key, true);
            if (!map.TryGetValue(k, out old))
            {
                old = default(TValue);
            }
            map.Remove(k);
            map[k] = value;
            return old;
        }

        /// <summary>Removes a key; returns its value or the default (Java <c>remove</c>).</summary>
        public virtual TValue? Remove(object? key)
        {
            Expunge();
            TValue? old;
            if (key == null)
            {
                old = hasNullKey ? nullValue : default(TValue);
                hasNullKey = false;
                nullValue = default(TValue);
                return old;
            }
            WeakKey k = new WeakKey(key, false);
            if (map.TryGetValue(k, out old))
            {
                map.Remove(k);
                return old;
            }
            return default(TValue);
        }

        /// <summary>The number of live entries (Java <c>size()</c>).</summary>
        public virtual int Size()
        {
            Expunge();
            return map.Count + (hasNullKey ? 1 : 0);
        }

        /// <summary>Removes all entries (Java <c>clear()</c>).</summary>
        public virtual void Clear()
        {
            map.Clear();
            hasNullKey = false;
            nullValue = default(TValue);
        }

        private void Expunge()
        {
            List<WeakKey>? dead = null;
            foreach (WeakKey k in map.Keys)
            {
                if (!k.IsAlive)
                {
                    (dead ?? (dead = new List<WeakKey>())).Add(k);
                }
            }
            if (dead != null)
            {
                foreach (WeakKey k in dead)
                {
                    map.Remove(k);
                }
            }
        }

        /// <summary>A key wrapper: weak when stored, strong when used for a lookup.</summary>
        private sealed class WeakKey : IEquatable<WeakKey>
        {
            private readonly WeakReference? weak;
            private readonly object? strong;
            private readonly int hash;

            internal WeakKey(object key, bool stored)
            {
                hash = key.GetHashCode();
                if (stored)
                {
                    weak = new WeakReference(key);
                }
                else
                {
                    strong = key;
                }
            }

            internal bool IsAlive => strong != null || weak!.IsAlive;

            private object? Target => strong ?? weak!.Target;

            public bool Equals(WeakKey? other)
            {
                if (ReferenceEquals(this, other))
                {
                    return true;
                }
                if (other == null)
                {
                    return false;
                }
                object? a = Target;
                object? b = other.Target;
                return a != null && b != null && hash == other.hash && a.Equals(b);
            }

            public override bool Equals(object? obj)
            {
                return Equals(obj as WeakKey);
            }

            public override int GetHashCode()
            {
                return hash;
            }
        }
    }
}
