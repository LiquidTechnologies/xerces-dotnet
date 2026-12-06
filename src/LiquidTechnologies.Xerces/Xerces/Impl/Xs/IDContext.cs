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
// (org/apache/xerces/impl/xs/IDContext.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>XML Schema 1.1 - ID value handling</summary>
    public sealed class IDContext // PORT: public in C#: a wider member signature uses it (Java: narrower access).
    {
        private const int INITIAL_MATCH_SIZE = 16;

        /// <summary>Table that stores the ID depth matched for a given element depth</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private int[] fElementIDTable;

        /// <summary>ID Depth</summary>
        private int fIDDepth = 0;

        /// <summary>
        /// Current ID Scope
        ///
        /// Represents the id matched to current element (attribute handling) or to
        /// its parent (simple content handling)
        /// </summary>
        private int fIDScope = 0;

        /// <summary>
        /// Current Element scope
        ///
        /// Represents the current element depth (attribute handling) or its parent
        /// (simple content handling)
        /// </summary>
        private int fElementScope = -1;

        /// <summary>Element depth</summary>
        private int fElementDepth = 0;

        // ID Mapping Table
        /// <summary>Default table size.</summary>
        private const int fTableSize = 101;

        /// <summary>Buckets.</summary>
        private readonly Entry[] fBuckets;

        /// <summary>Number of elements.</summary>
        private int fNum = 0;

        internal IDContext()
        {
            fElementIDTable = new int[INITIAL_MATCH_SIZE];
            fBuckets = new Entry[fTableSize];
        }

        internal void Clear()
        {
            if (fNum > 0) {
                for (int i=0; i<fTableSize; i++) {
                    fBuckets[i] = null;
                }
            }

            fElementDepth = fIDDepth = fNum = 0;
            fElementScope = fIDScope = -1;
        }

        internal void SetCurrentScopeToParent()
        {
            if (fElementScope > 0) {
                fIDScope = fElementIDTable[--fElementScope];
            }
            else {
                fElementScope = fIDScope = -1;
            }
        }

        internal void PopContext()
        {
            --fElementDepth;
        }

        internal void PushContext()
        {
            if (fElementDepth == fElementIDTable.Length) {
                ResizeElementDepthIDTable();
            }
            fElementScope = fElementDepth++;
            fElementIDTable[fElementScope] = fIDScope = 0;
        }

        private void ResizeElementDepthIDTable()
        {
            int newSize = fElementDepth << 1;
            int[] newArray = new int[newSize];

            Array.Copy(fElementIDTable, 0, newArray, 0, fElementDepth);
            fElementIDTable = newArray;
        }

        internal bool IsDeclared(string id)
        {
            int idDepth = Get(id);
            // did not find a match in the table
            if (idDepth == -1) {
                // root element with simple content of type ID is invalid
                return fIDScope == -1;
            }

            return idDepth != fIDScope;
        }

        internal bool ContainsID(string name)
        {
            int bucket = (name.JavaHashCode() & 0x7FFFFFFF) % fTableSize;
            for (Entry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                if (name.Equals(entry.key, StringComparison.Ordinal))
                    return true;
            }
            return false;
        }

        private int Get(string key)
        {
            int bucket = (key.JavaHashCode() & 0x7FFFFFFF) % fTableSize;
            for (Entry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                if (key.Equals(entry.key, StringComparison.Ordinal))
                    return entry.value;
            }
            return -1;
        }

        internal void Add(string id)
        {
            int bucket = (id.JavaHashCode() & 0x7FFFFFFF) % fTableSize;
            Entry entry = Search(id, bucket);

            if (entry == null) {
                if (fElementIDTable[fElementScope] == 0) {
                    fElementIDTable[fElementScope] = fIDScope = ++fIDDepth;
                }
                entry = new Entry(id, fIDScope, fBuckets[bucket]);
                fBuckets[bucket] = entry;
                fNum++;
            }
        }

        private Entry Search(string id, int bucket)
        {
            for (Entry entry = fBuckets[bucket]; entry != null; entry = entry.next) {
                if (id.Equals(entry.key, StringComparison.Ordinal)) {
                    return entry;
                }
            }

            return null;
        }

        /// <summary>
        /// This class is a key table entry. Each entry acts as a node
        /// in a linked list.
        /// </summary>
        private sealed class Entry
        {
            /// <summary>key/value</summary>
            public string key;

            public int value;

            /// <summary>The next entry.</summary>
            public Entry next;

            public Entry()
            {
                key = null;
                value = -1;
                next = null;
            }

            public Entry(string key, int value, Entry next)
            {
                this.key = key;
                this.value = value;
                this.next = next;
            }
        }

        // entry
    }
}
