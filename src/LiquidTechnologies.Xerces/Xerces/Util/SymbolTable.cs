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
// (org/apache/xerces/util/SymbolTable.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// This class is a symbol table implementation that guarantees that
    /// strings used as identifiers are unique references. Multiple calls
    /// to <c>addSymbol</c> will always return the same string
    /// reference.
    ///
    /// The symbol table performs the same task as <c>String.intern()</c>
    /// with the following differences:
    ///
    /// <ul>
    ///  <li>
    ///   A new string object does not need to be created in order to
    ///   retrieve a unique reference. Symbols can be added by using
    ///   a series of characters in a character array.
    ///  </li>
    ///  <li>
    ///   Users of the symbol table can provide their own symbol hashing
    ///   implementation. For example, a simple string hashing algorithm
    ///   may fail to produce a balanced set of hashcodes for symbols
    ///   that are <em>mostly</em> unique. Strings with similar leading
    ///   characters are especially prone to this poor hashing behavior.
    ///  </li>
    /// </ul>
    ///
    ///
    /// An instance of <c>SymbolTable</c> has two parameters that affect its
    /// performance: <i>initial capacity</i> and <i>load factor</i>.  The
    /// <i>capacity</i> is the number of <i>buckets</i> in the SymbolTable, and the
    /// <i>initial capacity</i> is simply the capacity at the time the SymbolTable
    /// is created.  Note that the SymbolTable is <i>open</i>: in the case of a "hash
    /// collision", a single bucket stores multiple entries, which must be searched
    /// sequentially.  The <i>load factor</i> is a measure of how full the SymbolTable
    /// is allowed to get before its capacity is automatically increased.
    /// When the number of entries in the SymbolTable exceeds the product of the load
    /// factor and the current capacity, the capacity is increased by calling the
    /// <c>rehash</c> method.
    ///
    ///
    /// Generally, the default load factor (.75) offers a good tradeoff between
    /// time and space costs.  Higher values decrease the space overhead but
    /// increase the time cost to look up an entry (which is reflected in most
    /// <c>SymbolTable</c> operations, including <c>addSymbol</c> and <c>containsSymbol</c>).
    ///
    ///
    /// The initial capacity controls a tradeoff between wasted space and the
    /// need for <c>rehash</c> operations, which are time-consuming.
    /// No <c>rehash</c> operations will <i>ever</i> occur if the initial
    /// capacity is greater than the maximum number of entries the
    /// <c>Hashtable</c> will contain divided by its load factor.  However,
    /// setting the initial capacity too high can waste space.
    ///
    ///
    /// If many entries are to be made into a <c>SymbolTable</c>,
    /// creating it with a sufficiently large capacity may allow the
    /// entries to be inserted more efficiently than letting it perform
    /// automatic rehashing as needed to grow the table.
    ///
    /// </summary>
    /// <seealso cref="SymbolHash"/>
    public class SymbolTable
    {
        //
        // Constants
        //
        /// <summary>Default table size.</summary>
        protected internal const int TABLE_SIZE = 101;

        /// <summary>Maximum hash collisions per bucket for a table with load factor == 1.</summary>
        protected internal const int MAX_HASH_COLLISIONS = 40;

        protected internal const int MULTIPLIERS_SIZE = 1 << 5;

        protected internal const int MULTIPLIERS_MASK = MULTIPLIERS_SIZE - 1;

        //
        // Data
        //
        /// <summary>Buckets.</summary>
        protected internal Entry[] fBuckets = null;

        /// <summary>actual table size *</summary>
        protected internal int fTableSize;

        /// <summary>The total number of entries in the hash table.</summary>
        protected internal int fCount;

        /// <summary>
        /// The table is rehashed when its size exceeds this threshold.  (The
        /// value of this field is (int)(capacity * loadFactor).)
        /// </summary>
        protected internal int fThreshold;

        /// <summary>The load factor for the SymbolTable.</summary>
        protected internal float fLoadFactor;

        /// <summary>
        /// A new hash function is selected and the table is rehashed when
        /// the number of keys in the bucket exceeds this threshold.
        /// </summary>
        protected internal readonly int fCollisionThreshold;

        /// <summary>
        /// Array of randomly selected hash function multipliers or <c>null</c>
        /// if the default String.hashCode() function should be used.
        /// </summary>
        protected internal int[] fHashMultipliers;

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
        public SymbolTable(int initialCapacity, float loadFactor)
        {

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
            fBuckets = new Entry[fTableSize];
            fThreshold = (int)(fTableSize * loadFactor);
            fCollisionThreshold = (int)(MAX_HASH_COLLISIONS * loadFactor);
            fCount = 0;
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
        public SymbolTable(int initialCapacity) : this(initialCapacity, 0.75f)
        {
        }

        /// <summary>
        /// Constructs a new, empty SymbolTable with a default initial capacity (101)
        /// and load factor, which is <c>0.75</c>.
        /// </summary>
        public SymbolTable() : this(TABLE_SIZE, 0.75f)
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
        public virtual string AddSymbol(string symbol)
        {

            // search for identical symbol
            int collisionCount = 0;
            int bucket = Hash(symbol) % fTableSize;
            for (Entry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                if (entry.symbol.Equals(symbol, StringComparison.Ordinal)) {
                    return entry.symbol;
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

            // create new entry
            Entry entry = new Entry(symbol, fBuckets[bucket]);
            fBuckets[bucket] = entry;
            ++fCount;
            return entry.symbol;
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
        public virtual string AddSymbol(char[] buffer, int offset, int length)
        {

            // search for identical symbol
            int collisionCount = 0;
            int bucket = Hash(buffer, offset, length) % fTableSize;
            for (Entry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                if (length == entry.characters.Length) {
                    for (int i = 0; i < length; i++) {
                        if (buffer[offset + i] != entry.characters[i]) {
                            ++collisionCount;
                            goto OUTER_continue;
                        }
                    }
                    return entry.symbol;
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
            Entry entry = new Entry(buffer, offset, length, fBuckets[bucket]);
            fBuckets[bucket] = entry;
            ++fCount;
            return entry.symbol;
        }

        // addSymbol0(char[],int,int,int,int):String
        /// <summary>
        /// Returns a hashcode value for the specified symbol. The value
        /// returned by this method must be identical to the value returned
        /// by the <c>hash(char[],int,int)</c> method when called
        /// with the character array that comprises the symbol string.
        /// </summary>
        /// <param name="symbol">The symbol to hash.</param>
        public virtual int Hash(string symbol)
        {
            if (fHashMultipliers == null) {
                return symbol.JavaHashCode() & 0x7FFFFFFF;
            }
            return Hash0(symbol);
        }

        // hash(String):int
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
        /// Returns a hashcode value for the specified symbol information.
        /// The value returned by this method must be identical to the value
        /// returned by the <c>hash(String)</c> method when called
        /// with the string object created from the symbol information.
        /// </summary>
        /// <param name="buffer">The character buffer containing the symbol.</param>
        /// <param name="offset">
        /// The offset into the character buffer of the start
        ///               of the symbol.
        /// </param>
        /// <param name="length">The length of the symbol.</param>
        public virtual int Hash(char[] buffer, int offset, int length)
        {
            if (fHashMultipliers == null) {
                int code = 0;
                for (int i = 0; i < length; ++i) {
                    code = code * 31 + buffer[offset + i];
                }
                return code & 0x7FFFFFFF;
            }
            return Hash0(buffer, offset, length);
        }

        // hash(char[],int,int):int
        private int Hash0(char[] buffer, int offset, int length)
        {
            int code = 0;
            int[] multipliers = fHashMultipliers;
            for (int i = 0; i < length; ++i) {
                code = code * multipliers[i & MULTIPLIERS_MASK] + buffer[offset + i];
            }
            return code & 0x7FFFFFFF;
        }

        // hash0(char[],int,int):int
        /// <summary>
        /// Increases the capacity of and internally reorganizes this
        /// SymbolTable, in order to accommodate and access its entries more
        /// efficiently.  This method is called automatically when the
        /// number of keys in the SymbolTable exceeds this hashtable's capacity
        /// and load factor.
        /// </summary>
        protected internal virtual void Rehash()
        {
            RehashCommon(fBuckets.Length * 2 + 1);
        }

        /// <summary>
        /// Randomly selects a new hash function and reorganizes this SymbolTable
        /// in order to more evenly distribute its entries across the table. This
        /// method is called automatically when the number keys in one of the
        /// SymbolTable's buckets exceeds the given collision threshold.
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

            fThreshold = (int)(newCapacity * fLoadFactor);
            fBuckets = newTable;
            fTableSize = fBuckets.Length;

            for (int i = oldCapacity ; i-- > 0 ;) {
                for (Entry old = oldTable[i] ; old != null ; ) {
                    Entry e = old;
                    old = old.next;

                    int index = Hash(e.symbol) % newCapacity;
                    e.next = newTable[index];
                    newTable[index] = e;
                }
            }
        }

        /// <summary>
        /// Returns true if the symbol table already contains the specified
        /// symbol.
        /// </summary>
        /// <param name="symbol">The symbol to look for.</param>
        public virtual bool ContainsSymbol(string symbol)
        {

            // search for identical symbol
            int bucket = Hash(symbol) % fTableSize;
            int length = symbol.Length;
            for (Entry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                if (length == entry.characters.Length) {
                    for (int i = 0; i < length; i++) {
                        if (symbol[i] != entry.characters[i]) {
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
        public virtual bool ContainsSymbol(char[] buffer, int offset, int length)
        {

            // search for identical symbol
            int bucket = Hash(buffer, offset, length) % fTableSize;
            for (Entry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                if (length == entry.characters.Length) {
                    for (int i = 0; i < length; i++) {
                        if (buffer[offset + i] != entry.characters[i]) {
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
        
        //
        // Classes
        //
        /// <summary>
        /// This class is a symbol table entry. Each entry acts as a node
        /// in a linked list.
        /// </summary>
        protected internal sealed class Entry
        {
            //
            // Data
            //
            /// <summary>Symbol.</summary>
            public readonly string symbol;

            /// <summary>
            /// Symbol characters. This information is duplicated here for
            /// comparison performance.
            /// </summary>
            public readonly char[] characters;

            /// <summary>The next entry.</summary>
            public Entry next;

            //
            // Constructors
            //
            /// <summary>
            /// Constructs a new entry from the specified symbol and next entry
            /// reference.
            /// </summary>
            public Entry(string symbol, Entry next)
            {
                this.symbol = symbol.Intern();
                characters = new char[symbol.Length];
                symbol.GetChars(0, characters.Length, characters, 0);
                this.next = next;
            }

            /// <summary>
            /// Constructs a new entry from the specified symbol information and
            /// next entry reference.
            /// </summary>
            public Entry(char[] ch, int offset, int length, Entry next)
            {
                characters = new char[length];
                Array.Copy(ch, offset, characters, 0, length);
                symbol = new string(characters).Intern();
                this.next = next;
            }
        }

        // class Entry
    }
}
