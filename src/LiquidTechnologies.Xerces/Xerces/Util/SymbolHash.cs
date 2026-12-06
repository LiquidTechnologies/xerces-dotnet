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
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/util/SymbolHash.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// This class is an unsynchronized hash table primarily used for String
    /// to Object mapping.
    ///
    /// The hash code uses the same algorithm as SymbolTable class.
    /// </summary>
    public class SymbolHash
    {
        //
        // Constants
        //
        /// <summary>Default table size.</summary>
        protected internal const int TABLE_SIZE = 101;

        /// <summary>Maximum hash collisions per bucket.</summary>
        protected internal const int MAX_HASH_COLLISIONS = 40;

        protected internal const int MULTIPLIERS_SIZE = 1 << 5;

        protected internal const int MULTIPLIERS_MASK = MULTIPLIERS_SIZE - 1;

        //
        // Data
        //
        /// <summary>Actual table size *</summary>
        protected internal int fTableSize;

        /// <summary>Buckets.</summary>
        protected internal Entry[] fBuckets;

        /// <summary>Number of elements.</summary>
        protected internal int fNum = 0;

        /// <summary>
        /// Array of randomly selected hash function multipliers or <c>null</c>
        /// if the default String.hashCode() function should be used.
        /// </summary>
        protected internal int[] fHashMultipliers;

        //
        // Constructors
        //
        /// <summary>Constructs a key table with the default size.</summary>
        public SymbolHash() : this(TABLE_SIZE)
        {
        }

        /// <summary>Constructs a key table with a given size.</summary>
        /// <param name="size">the size of the key table.</param>
        public SymbolHash(int size)
        {
            fTableSize = size;
            fBuckets = new Entry[fTableSize];
        }

        //
        // Public methods
        //
        /// <summary>
        /// Adds the key/value mapping to the key table. If the key already exists,
        /// the previous value associated with this key is overwritten by the new
        /// value.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public virtual void Put(object key, object value)
        {

            // search for identical key
            int collisionCount = 0;
            int hash = Hash(key);
            int bucket = hash % fTableSize;
            for (Entry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                if (key.Equals(entry.key)) {
                    // replace old value
                    entry.value = value;
                    return;
                }
                ++collisionCount;
            }

            if (fNum >= fTableSize) {
                // Rehash the table if the number of entries
                // would exceed the number of buckets.
                Rehash();
                bucket = hash % fTableSize;
            }
            else if (collisionCount >= MAX_HASH_COLLISIONS && key is string) {
                // Select a new hash function and rehash the table if
                // MAX_HASH_COLLISIONS is exceeded.
                Rebalance();
                bucket = Hash(key) % fTableSize;
            }

            // create new entry
            Entry newEntry = new Entry(key, value, fBuckets[bucket]);
            fBuckets[bucket] = newEntry;
            ++fNum;
        }

        /// <summary>Get the value associated with the given key.</summary>
        /// <param name="key"></param>
        /// <returns>the value associated with the given key.</returns>
        public virtual object Get(object key)
        {
            int bucket = Hash(key) % fTableSize;
            Entry entry = Search(key, bucket);
            if (entry != null) {
                return entry.value;
            }
            return null;
        }

        /// <summary>Get the number of key/value pairs stored in this table.</summary>
        /// <returns>the number of key/value pairs stored in this table.</returns>
        public virtual int Length
        {
            get
            {
                return fNum;
            }
        }

        /// <summary>Add all values to the given array. The array must have enough entry.</summary>
        /// <param name="elements">the array to store the elements</param>
        /// <param name="from">where to start store element in the array</param>
        /// <returns>number of elements copied to the array</returns>
        public virtual int GetValues(object[] elements, int from)
        {
            for (int i=0, j=0; i<fTableSize && j<fNum; i++) {
                for (Entry entry = fBuckets[i]; entry != null; entry = entry.next) {
                    elements[from+j] = entry.value;
                    j++;
                }
            }
            return fNum;
        }

        /// <summary>Return key/value pairs of all entries in the map</summary>
        public virtual object[] Entries
        {
            get
            {
                object[] entries = new object[fNum << 1];
                for (int i=0, j=0; i<fTableSize && j<fNum << 1; i++) {
                    for (Entry entry = fBuckets[i]; entry != null; entry = entry.next) {
                        entries[j] = entry.key;
                        entries[++j] = entry.value;
                        j++;
                    }
                }
                return entries;
            }
        }

        /// <summary>Make a clone of this object.</summary>
        public virtual SymbolHash MakeClone()
        {
            SymbolHash newTable = new SymbolHash(fTableSize);
            newTable.fNum = fNum;
            newTable.fHashMultipliers = fHashMultipliers != null ? (int[]) fHashMultipliers.Clone() : null;
            for (int i = 0; i < fTableSize; i++) {
                if (fBuckets[i] != null) {
                    newTable.fBuckets[i] = fBuckets[i].MakeClone();
                }
            }
            return newTable;
        }

        /// <summary>
        /// Remove all key/value association. This tries to save a bit of GC'ing
        /// by at least keeping the fBuckets array around.
        /// </summary>
        public virtual void Clear()
        {
            for (int i=0; i<fTableSize; i++) {
                fBuckets[i] = null;
            }
            fNum = 0;
            fHashMultipliers = null;
        }

        // clear():  void
        protected internal virtual Entry Search(object key, int bucket)
        {
            // search for identical key
            for (Entry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                if (key.Equals(entry.key))
                    return entry;
            }
            return null;
        }

        /// <summary>Returns a hashcode value for the specified key.</summary>
        /// <param name="key">The key to hash.</param>
        protected internal virtual int Hash(object key)
        {
            if (fHashMultipliers == null || !(key is string)) {
                return key.JavaHashCode() & 0x7FFFFFFF;
            }
            return Hash0((string) key);
        }

        // hash(Object):int
        private int Hash0(string symbol)
        {
            int code = 0;
            int length = symbol.Length;
            int[] multipliers = fHashMultipliers;
            for (int i = 0; i < length; ++i) {
                code = code * multipliers[i & MULTIPLIERS_MASK] + symbol[i];
            }
            return code & 0x7FFFFFFF;
        }

        // hash0(String):int
        /// <summary>
        /// Increases the capacity of and internally reorganizes this
        /// SymbolHash, in order to accommodate and access its entries more
        /// efficiently.  This method is called automatically when the
        /// number of keys in the SymbolHash exceeds its number of buckets.
        /// </summary>
        protected internal virtual void Rehash()
        {
            RehashCommon((fBuckets.Length << 1) + 1);
        }

        /// <summary>
        /// Randomly selects a new hash function and reorganizes this SymbolHash
        /// in order to more evenly distribute its entries across the table. This
        /// method is called automatically when the number keys in one of the
        /// SymbolHash's buckets exceeds MAX_HASH_COLLISIONS.
        /// </summary>
        protected internal virtual void Rebalance()
        {
            if (fHashMultipliers == null) {
                fHashMultipliers = new int[MULTIPLIERS_SIZE];
            }
            PrimeNumberSequenceGenerator.GenerateSequence(fHashMultipliers);
            RehashCommon(fBuckets.Length);
        }

        private void RehashCommon(int newCapacity)
        {

            int oldCapacity = fBuckets.Length;
            Entry[] oldTable = fBuckets;

            Entry[] newTable = new Entry[newCapacity];

            fBuckets = newTable;
            fTableSize = fBuckets.Length;

            for (int i = oldCapacity; i-- > 0;) {
                for (Entry old = oldTable[i]; old != null; ) {
                    Entry e = old;
                    old = old.next;

                    int index = Hash(e.key) % newCapacity;
                    e.next = newTable[index];
                    newTable[index] = e;
                }
            }
        }

        //
        // Classes
        //
        /// <summary>
        /// This class is a key table entry. Each entry acts as a node
        /// in a linked list.
        /// </summary>
        protected internal sealed class Entry
        {
            // key/value
            public object key;

            public object value;

            /// <summary>The next entry.</summary>
            public Entry next;

            public Entry()
            {
                key = null;
                value = null;
                next = null;
            }

            public Entry(object key, object value, Entry next)
            {
                this.key = key;
                this.value = value;
                this.next = next;
            }

            public Entry MakeClone()
            {
                Entry entry = new Entry();
                entry.key = key;
                entry.value = value;
                if (next != null)
                    entry.next = next.MakeClone();
                return entry;
            }
        }

        // entry
    }
}
