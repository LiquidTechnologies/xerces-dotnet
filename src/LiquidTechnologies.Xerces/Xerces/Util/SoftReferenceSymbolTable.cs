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
// (org/apache/xerces/util/SoftReferenceSymbolTable.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// This symbol table uses SoftReferences to its String entries, which means that table entries
    /// that have no references to them can be garbage collected when memory is needed.  Thus, in
    /// documents with very very large numbers of unique strings, using this SymbolTable will prevent
    /// an out of memory error from occurring.
    /// </summary>
    /// <seealso cref="SymbolTable"/>
    public class SoftReferenceSymbolTable : SymbolTable
    {
        /*
        * This variable masks the fBuckets variable used by SymbolTable.
        */
        protected internal new SREntry[] fBuckets = null;

        private readonly ReferenceQueue fReferenceQueue;

        //
        // Constructors
        //
        /// <summary>
        /// Constructs a new, empty SymbolTable with the specified initial
        /// capacity and the specified load factor.
        /// </summary>
        /// <param name="initialCapacity">the initial capacity of the SymbolTable.</param>
        /// <param name="loadFactor">the load factor of the SymbolTable.</param>
        /// <exception cref="ArgumentException">
        /// if the initial capacity is less
        ///             than zero, or if the load factor is nonpositive.
        /// </exception>
        public SoftReferenceSymbolTable(int initialCapacity, float loadFactor) : base(1, loadFactor)
        {
            /*
             * The Entry buckets in the base class are not used by this class.
             * We call super() with 1 as the initial capacity to minimize the
             * memory used by the field in the base class.
             */


            if (initialCapacity < 0) {
                throw new ArgumentException("Illegal Capacity: " + initialCapacity);
            }

            if (loadFactor <= 0 || float.IsNaN(loadFactor)) {
                throw new ArgumentException("Illegal Load: " + JavaFloat.ToString(loadFactor));
            }

            if (initialCapacity == 0) {
                initialCapacity = 1;
            }

            fLoadFactor = loadFactor;
            fTableSize = initialCapacity;
            fBuckets = new SREntry[fTableSize];
            fThreshold = (int)(fTableSize * loadFactor);
            fCount = 0;

            fReferenceQueue = new ReferenceQueue();
        }

        /// <summary>
        /// Constructs a new, empty SymbolTable with the specified initial capacity
        /// and default load factor, which is <c>0.75</c>.
        /// </summary>
        /// <param name="initialCapacity">the initial capacity of the hashtable.</param>
        /// <exception cref="ArgumentException">
        /// if the initial capacity is less
        ///            than zero.
        /// </exception>
        public SoftReferenceSymbolTable(int initialCapacity) : this(initialCapacity, 0.75f)
        {
        }

        /// <summary>
        /// Constructs a new, empty SymbolTable with a default initial capacity (101)
        /// and load factor, which is <c>0.75</c>.
        /// </summary>
        public SoftReferenceSymbolTable() : this(TABLE_SIZE, 0.75f)
        {
        }

        //
        // Public methods
        //
        /// <summary>
        /// Adds the specified symbol to the symbol table and returns a
        /// reference to the unique symbol. If the symbol already exists,
        /// the previous symbol reference is returned instead, in order
        /// guarantee that symbol references remain unique.
        /// </summary>
        /// <param name="symbol">The new symbol.</param>
        public override string AddSymbol(string symbol)
        {
            Clean();
            // search for identical symbol
            int collisionCount = 0;
            int bucket = Hash(symbol) % fTableSize;
            for (SREntry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                SREntryData data = (SREntryData)entry.Get();
                if (data == null) {
                    continue;
                }
                if (data.symbol.Equals(symbol, StringComparison.Ordinal)) {
                    return data.symbol;
                }
                ++collisionCount;
            }
            return AddSymbol0(symbol, bucket, collisionCount);
        }

        // addSymbol(String):String
        private string AddSymbol0(string symbol, int bucket, int collisionCount)
        {
            if (fCount >= fThreshold) {
                // Rehash the table if the threshold is exceeded
                Rehash();
                bucket = Hash(symbol) % fTableSize;
            }
            else if (collisionCount >= fCollisionThreshold) {
                // Select a new hash function and rehash the table if
                // the collision threshold is exceeded.
                Rebalance();
                bucket = Hash(symbol) % fTableSize;
            }

            // add new entry
            symbol = symbol.Intern();
            SREntry entry = new SREntry(symbol, fBuckets[bucket], bucket, fReferenceQueue);
            fBuckets[bucket] = entry;
            ++fCount;
            return symbol;
        }

        // addSymbol0(String,int,int):String
        /// <summary>
        /// Adds the specified symbol to the symbol table and returns a
        /// reference to the unique symbol. If the symbol already exists,
        /// the previous symbol reference is returned instead, in order
        /// guarantee that symbol references remain unique.
        /// </summary>
        /// <param name="buffer">The buffer containing the new symbol.</param>
        /// <param name="offset">The offset into the buffer of the new symbol.</param>
        /// <param name="length">The length of the new symbol in the buffer.</param>
        public override string AddSymbol(char[] buffer, int offset, int length)
        {
            Clean();
            // search for identical symbol
            int collisionCount = 0;
            int bucket = Hash(buffer, offset, length) % fTableSize;
            for (SREntry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                SREntryData data = (SREntryData)entry.Get();
                if (data == null) {
                    continue;
                }
                if (length == data.characters.Length) {
                    for (int i = 0; i < length; i++) {
                        if (buffer[offset + i] != data.characters[i]) {
                            ++collisionCount;
                            goto OUTER_continue;
                        }
                    }
                    return data.symbol;
                }
                ++collisionCount;
                OUTER_continue: ;
            }
            return AddSymbol0(buffer, offset, length, bucket, collisionCount);
        }

        // addSymbol(char[],int,int):String
        private string AddSymbol0(char[] buffer, int offset, int length, int bucket, int collisionCount)
        {
            if (fCount >= fThreshold) {
                // Rehash the table if the threshold is exceeded
                Rehash();
                bucket = Hash(buffer, offset, length) % fTableSize;
            }
            else if (collisionCount >= fCollisionThreshold) {
                // Select a new hash function and rehash the table if
                // the collision threshold is exceeded.
                Rebalance();
                bucket = Hash(buffer, offset, length) % fTableSize;
            }

            // add new entry
            string symbol = new string(buffer, offset, length).Intern();
            SREntry entry = new SREntry(symbol, buffer, offset, length, fBuckets[bucket], bucket, fReferenceQueue);
            fBuckets[bucket] = entry;
            ++fCount;
            return symbol;
        }

        // addSymbol0(char[],int,int,int,int):String
        /// <summary>
        /// Increases the capacity of and internally reorganizes this
        /// SymbolTable, in order to accommodate and access its entries more
        /// efficiently.  This method is called automatically when the
        /// number of keys in the SymbolTable exceeds this hashtable's capacity
        /// and load factor.
        /// </summary>
        protected internal override void Rehash()
        {
            RehashCommon(fBuckets.Length * 2 + 1);
        }

        /// <summary>
        /// Reduces the capacity of and internally reorganizes this
        /// SymbolTable, in order to accommodate and access its entries in
        /// a more memory efficient way. This method is called automatically when
        /// the number of keys in the SymbolTable drops below 25% of this
        /// hashtable's load factor (as a result of SoftReferences which have
        /// been cleared).
        /// </summary>
        protected internal virtual void Compact()
        {
            RehashCommon(((int) (fCount / fLoadFactor)) * 2 + 1);
        }

        /// <summary>
        /// Randomly selects a new hash function and reorganizes this SymbolTable
        /// in order to more evenly distribute its entries across the table. This
        /// method is called automatically when the number keys in one of the
        /// SymbolTable's buckets exceeds the given collision threshold.
        /// </summary>
        protected internal override void Rebalance()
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
            SREntry[] oldTable = fBuckets;
            SREntry[] newTable = new SREntry[newCapacity];

            fThreshold = (int)(newCapacity * fLoadFactor);
            fBuckets = newTable;
            fTableSize = fBuckets.Length;

            for (int i = oldCapacity ; i-- > 0 ;) {
                for (SREntry old = oldTable[i] ; old != null ; ) {
                    SREntry e = old;
                    old = old.next;

                    SREntryData data = (SREntryData)e.Get();
                    if (data != null) {
                        int index = Hash(data.symbol) % newCapacity;
                        if (newTable[index] != null) {
                            newTable[index].prev = e;
                        }
                        e.bucket = index;
                        e.next = newTable[index];
                        newTable[index] = e;
                    }
                    else {
                        e.bucket = -1;
                        e.next = null;
                        --fCount;
                    }
                    e.prev = null;
                }
            }
        }

        /// <summary>
        /// Returns true if the symbol table already contains the specified
        /// symbol.
        /// </summary>
        /// <param name="symbol">The symbol to look for.</param>
        public override bool ContainsSymbol(string symbol)
        {

            // search for identical symbol
            int bucket = Hash(symbol) % fTableSize;
            int length = symbol.Length;
            for (SREntry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                SREntryData data = (SREntryData)entry.Get();
                if (data == null) {
                    continue;
                }
                if (length == data.characters.Length) {
                    for (int i = 0; i < length; i++) {
                        if (symbol[i] != data.characters[i]) {
                            goto OUTER_continue;
                        }
                    }
                    return true;
                }
                OUTER_continue: ;
            }

            return false;
        }

        // containsSymbol(String):boolean
        /// <summary>
        /// Returns true if the symbol table already contains the specified
        /// symbol.
        /// </summary>
        /// <param name="buffer">The buffer containing the symbol to look for.</param>
        /// <param name="offset">The offset into the buffer.</param>
        /// <param name="length">The length of the symbol in the buffer.</param>
        public override bool ContainsSymbol(char[] buffer, int offset, int length)
        {

            // search for identical symbol
            int bucket = Hash(buffer, offset, length) % fTableSize;
            for (SREntry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                SREntryData data = (SREntryData)entry.Get();
                if (data == null) {
                    continue;
                }
                if (length == data.characters.Length) {
                    for (int i = 0; i < length; i++) {
                        if (buffer[offset + i] != data.characters[i]) {
                            goto OUTER_continue;
                        }
                    }
                    return true;
                }
                OUTER_continue: ;
            }

            return false;
        }

        // containsSymbol(char[],int,int):boolean
        private void RemoveEntry(SREntry entry)
        {
            int bucket = entry.bucket;
            if (bucket >= 0) {
                if (entry.next != null) {
                    entry.next.prev = entry.prev;
                }
                if (entry.prev != null) {
                    entry.prev.next = entry.next;
                }
                else {
                    fBuckets[bucket] = entry.next;
                }
                --fCount;
            }
        }

        /// <summary>Removes stale symbols from the table.</summary>
        private void Clean()
        {
            SREntry entry = (SREntry)fReferenceQueue.Poll();
            if (entry != null) {
                do {
                    RemoveEntry(entry);
                    entry = (SREntry)fReferenceQueue.Poll();
                }
                while (entry != null);
                // Reduce the number of buckets if the number of items
                // in the table has dropped below 25% of the threshold.
                if (fCount < (fThreshold >> 2)) {
                    Compact();
                }
            }
        }

        //
        // Classes
        //
        /// <summary>
        /// This class is a symbol table entry. Each entry acts as a node
        /// in a doubly-linked list.
        ///
        /// The "SR" stands for SoftReference.
        /// </summary>
        protected internal sealed class SREntry : SoftReference
        {
            /// <summary>The next entry.</summary>
            public SREntry next;

            /// <summary>The previous entry.</summary>
            public SREntry prev;

            /// <summary>The bucket this entry is contained in; -1 if it has been removed from the table.</summary>
            public int bucket;

            //
            // Constructors
            //
            /// <summary>
            /// Constructs a new entry from the specified symbol and next entry
            /// reference.
            /// </summary>
            public SREntry(string internedSymbol, SREntry next, int bucket, ReferenceQueue q) : base(new SREntryData(internedSymbol), q)
            {

                Initialize(next, bucket);
            }

            /// <summary>
            /// Constructs a new entry from the specified symbol information and
            /// next entry reference.
            /// </summary>
            public SREntry(string internedSymbol, char[] ch, int offset, int length, SREntry next, int bucket, ReferenceQueue q) : base(new SREntryData(internedSymbol, ch, offset, length), q)
            {

                Initialize(next, bucket);
            }

            private void Initialize(SREntry next, int bucket)
            {
                this.next = next;
                if (next != null) {
                    next.prev = this;
                }
                this.prev = null;
                this.bucket = bucket;
            }
        }

        // class Entry
        protected internal sealed class SREntryData
        {
            public readonly string symbol;

            public readonly char[] characters;

            public SREntryData(string internedSymbol)
            {
                this.symbol = internedSymbol;
                characters = new char[symbol.Length];
                symbol.GetChars(0, characters.Length, characters, 0);
            }

            public SREntryData(string internedSymbol, char[] ch, int offset, int length)
            {
                this.symbol = internedSymbol;
                characters = new char[length];
                Array.Copy(ch, offset, characters, 0, length);
            }
        }
    }
}
