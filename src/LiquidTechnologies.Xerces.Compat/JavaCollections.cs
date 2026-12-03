/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System.Collections;
using System.Collections.Generic;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Java <c>Map</c> semantics for generic dictionaries. The non-generic <c>Hashtable</c> indexer
    /// already returns <c>null</c> for a missing key, so ported raw-type code uses the indexer; the
    /// generic <see cref="Dictionary{TKey, TValue}"/> indexer throws instead, so ported generic code
    /// keeps the Java method names.
    /// </summary>
    public static class JavaCollections
    {
        /// <summary>Java <c>Map.get</c>: the value, or <c>default</c> when the key is missing.</summary>
        public static TValue Get<TKey, TValue>(this IDictionary<TKey, TValue> map, TKey key)
        {
            return map.TryGetValue(key, out TValue v) ? v : default;
        }

        /// <summary>Java <c>Map.put</c>: stores the value and returns the previous one (or <c>default</c>).</summary>
        public static TValue Put<TKey, TValue>(this IDictionary<TKey, TValue> map, TKey key, TValue value)
        {
            map.TryGetValue(key, out TValue old);
            map[key] = value;
            return old;
        }

        /// <summary>
        /// Java <c>Map.put</c> on a raw map, where the previous value is used (statements use the
        /// indexer instead).
        /// </summary>
        public static object JavaPut(this IDictionary map, object key, object value)
        {
            object old = map[key];
            map[key] = value;
            return old;
        }

        /// <summary>Java <c>Map.remove</c> on a raw map: removes the key and returns its value (or <c>null</c>).</summary>
        public static object JavaRemove(this IDictionary map, object key)
        {
            object old = map[key];
            map.Remove(key);
            return old;
        }

        /// <summary>Java <c>Vector.setSize</c>: truncates, or pads with <c>default</c>.</summary>
        public static void SetSize<T>(this List<T> list, int newSize)
        {
            if (newSize < list.Count)
            {
                list.RemoveRange(newSize, list.Count - newSize);
            }
            while (list.Count < newSize)
            {
                list.Add(default);
            }
        }

        /// <summary>Java <c>Map.remove</c>: removes the key and returns its value (or <c>default</c>).</summary>
        public static TValue JavaRemove<TKey, TValue>(this IDictionary<TKey, TValue> map, TKey key)
        {
            if (map.TryGetValue(key, out TValue old))
            {
                map.Remove(key);
            }
            return old;
        }

        /// <summary>Java <c>List.remove(int index)</c>: removes and returns the element.</summary>
        public static T JavaRemoveAt<T>(this List<T> list, int index)
        {
            T old = list[index];
            list.RemoveAt(index);
            return old;
        }

        /// <summary>Java <c>List.remove(int index)</c> on a raw list: removes and returns the element.</summary>
        public static object JavaRemoveAt(this System.Collections.IList list, int index)
        {
            object old = list[index];
            list.RemoveAt(index);
            return old;
        }

        /// <summary>Java <c>Collection.isEmpty()</c> for any collection.</summary>
        public static bool JavaIsEmpty(this System.Collections.IEnumerable c)
        {
            if (c is System.Collections.ICollection col)
            {
                return col.Count == 0;
            }
            System.Collections.IEnumerator e = c.GetEnumerator();
            return !e.MoveNext();
        }
    }
}
