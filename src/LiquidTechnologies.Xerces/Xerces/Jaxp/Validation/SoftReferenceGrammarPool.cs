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
// (org/apache/xerces/jaxp/validation/SoftReferenceGrammarPool.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni.Grammars;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>
    /// This grammar pool is a memory sensitive cache. The grammars
    /// stored in the pool are softly reachable and may be cleared by
    /// the garbage collector in response to memory demand. Equality
    /// of <c>XMLSchemaDescription</c>s is determined using both
    /// the target namespace for the schema and schema location.
    /// </summary>
    internal sealed class SoftReferenceGrammarPool : XMLGrammarPool
    {
        //
        // Constants
        //
        /// <summary>Default size.</summary>
        internal const int TABLE_SIZE = 11;

        /// <summary>Zero length grammar array.</summary>
        internal static readonly Grammar[] ZERO_LENGTH_GRAMMAR_ARRAY = new Grammar [0];

        //
        // Data
        //
        /// <summary>Grammars.</summary>
        internal Entry[] fGrammars = null;

        /// <summary>Flag indicating whether this pool is locked</summary>
        internal bool fPoolIsLocked;

        /// <summary>The number of grammars in the pool</summary>
        internal int fGrammarCount = 0;

        /// <summary>Reference queue for cleared grammar references</summary>
        internal readonly ReferenceQueue fReferenceQueue = new ReferenceQueue();

        //
        // Constructors
        //
        /// <summary>Constructs a grammar pool with a default number of buckets.</summary>
        public SoftReferenceGrammarPool()
        {
            fGrammars = new Entry[TABLE_SIZE];
            fPoolIsLocked = false;
        }

        // <init>()
        /// <summary>Constructs a grammar pool with a specified number of buckets.</summary>
        public SoftReferenceGrammarPool(int initialCapacity)
        {
            fGrammars = new Entry[initialCapacity];
            fPoolIsLocked = false;
        }

        //
        // XMLGrammarPool methods
        //
        
        /* <p> Retrieve the initial known set of grammars. This method is
        * called by a validator before the validation starts. The application
        * can provide an initial set of grammars available to the current
        * validation attempt. </p>
        *
        * @param grammarType The type of the grammar, from the
        *  		  <code>org.apache.xerces.xni.grammars.XMLGrammarDescription</code>
        *  		  interface.
        * @return 		  The set of grammars the validator may put in its "bucket"
        */
        public Grammar[] RetrieveInitialGrammarSet(string grammarType)
        {
            lock (fGrammars) {
                Clean();
                // Return no grammars. This allows the garbage collector to sift
                // out grammars which are not in use when memory demand is high.
                // It also allows the pool to return the "right" schema grammar
                // based on schema locations.
                return ZERO_LENGTH_GRAMMAR_ARRAY;
            }
        }

        // retrieveInitialGrammarSet (String): Grammar[]
        
        /* <p> Return the final set of grammars that the validator ended up
        * with. This method is called after the validation finishes. The
        * application may then choose to cache some of the returned grammars.</p>
        * <p>In this implementation, we make our choice based on whether this object
        * is "locked"--that is, whether the application has instructed
        * us not to accept any new grammars.</p>
        *
        * @param grammarType The type of the grammars being returned;
        * @param grammars 	  An array containing the set of grammars being
        *  		  returned; order is not significant.
        */
        public void CacheGrammars(string grammarType, Grammar[] grammars)
        {
            lock (fGrammars) {
                if (!fPoolIsLocked) {
                    for (int i = 0; i < grammars.Length; ++i) {
                        PutGrammar(grammars[i]);
                    }
                }
            }
        }

        // cacheGrammars(String, Grammar[]);
        
        /* <p> This method requests that the application retrieve a grammar
        * corresponding to the given GrammarIdentifier from its cache.
        * If it cannot do so it must return null; the parser will then
        * call the EntityResolver. </p>
        * <strong>An application must not call its EntityResolver itself
        * from this method; this may result in infinite recursions.</strong>
        *
        * This implementation chooses to use the root element name to identify a DTD grammar
        * and the target namespace to identify a Schema grammar.
        *
        * @param desc The description of the Grammar being requested.
        * @return     The Grammar corresponding to this description or null if
        *  	   no such Grammar is known.
        */
        public Grammar RetrieveGrammar(XMLGrammarDescription desc)
        {
            return GetGrammar(desc);
        }

        // retrieveGrammar(XMLGrammarDescription):  Grammar
        
        //
        // Public methods
        //
        /// <summary>
        /// Puts the specified grammar into the grammar pool and associates it to
        /// its root element name or its target namespace.
        /// </summary>
        /// <param name="grammar">The Grammar.</param>
        public void PutGrammar(Grammar grammar)
        {
            lock (fGrammars) {
                if (!fPoolIsLocked) {
                    Clean();
                    XMLGrammarDescription desc = grammar.GrammarDescription;
                    int hash = HashCode(desc);
                    int index = (hash & 0x7FFFFFFF) % fGrammars.Length;
                    for (Entry entry1 = fGrammars[index]; entry1 != null; entry1 = entry1.next) {
                        if (entry1.hash == hash && Equals(entry1.desc, desc)) {
                            if (entry1.grammar.Get() != grammar) {
                                // Detach the old reference so it cannot remove this
                                // entry1 if it is already waiting in the reference queue.
                                entry1.grammar.entry = null;
                                entry1.grammar = new SoftGrammarReference(entry1, grammar, fReferenceQueue);
                            }
                            return;
                        }
                    }
                    // create a new entry
                    Entry entry = new Entry(hash, index, desc, grammar, fGrammars[index], fReferenceQueue);
                    fGrammars[index] = entry;
                    fGrammarCount++;
                }
            }
        }

        // putGrammar(Grammar)
        /// <summary>
        /// Returns the grammar associated to the specified grammar description.
        /// Currently, the root element name is used as the key for DTD grammars
        /// and the target namespace  is used as the key for Schema grammars.
        /// </summary>
        /// <param name="desc">The Grammar Description.</param>
        public Grammar GetGrammar(XMLGrammarDescription desc)
        {
            lock (fGrammars) {
                Clean();
                int hash = HashCode(desc);
                int index = (hash & 0x7FFFFFFF) % fGrammars.Length;
                for (Entry entry = fGrammars[index]; entry != null; entry = entry.next) {
                    Grammar tempGrammar = (Grammar) entry.grammar.Get();
                    /** If the soft reference has been cleared, remove this entry from the pool. */
                    if (tempGrammar == null) {
                        RemoveEntry(entry);
                    }
                    else if ((entry.hash == hash) && Equals(entry.desc, desc)) {
                        return tempGrammar;
                    }
                }
                return null;
            }
        }

        // getGrammar(XMLGrammarDescription):Grammar
        /// <summary>
        /// Removes the grammar associated to the specified grammar description from the
        /// grammar pool and returns the removed grammar. Currently, the root element name
        /// is used as the key for DTD grammars and the target namespace  is used
        /// as the key for Schema grammars.
        /// </summary>
        /// <param name="desc">The Grammar Description.</param>
        /// <returns>The removed grammar.</returns>
        public Grammar RemoveGrammar(XMLGrammarDescription desc)
        {
            lock (fGrammars) {
                Clean();
                int hash = HashCode(desc);
                int index = (hash & 0x7FFFFFFF) % fGrammars.Length;
                for (Entry entry = fGrammars[index]; entry != null; entry = entry.next) {
                    if ((entry.hash == hash) && Equals(entry.desc, desc)) {
                        return RemoveEntry(entry);
                    }
                }
                return null;
            }
        }

        // removeGrammar(XMLGrammarDescription):Grammar
        /// <summary>
        /// Returns true if the grammar pool contains a grammar associated
        /// to the specified grammar description. Currently, the root element name
        /// is used as the key for DTD grammars and the target namespace  is used
        /// as the key for Schema grammars.
        /// </summary>
        /// <param name="desc">The Grammar Description.</param>
        public bool ContainsGrammar(XMLGrammarDescription desc)
        {
            lock (fGrammars) {
                Clean();
                int hash = HashCode(desc);
                int index = (hash & 0x7FFFFFFF) % fGrammars.Length;
                for (Entry entry = fGrammars[index]; entry != null ; entry = entry.next) {
                    Grammar tempGrammar = (Grammar) entry.grammar.Get();
                    /** If the soft reference has been cleared, remove this entry from the pool. */
                    if (tempGrammar == null) {
                        RemoveEntry(entry);
                    }
                    else if ((entry.hash == hash) && Equals(entry.desc, desc)) {
                        return true;
                    }
                }
                return false;
            }
        }

        // containsGrammar(XMLGrammarDescription):boolean
        
        /* <p> Sets this grammar pool to a "locked" state--i.e.,
        * no new grammars will be added until it is "unlocked".
        */
        public void LockPool()
        {
            lock (fGrammars) {
                fPoolIsLocked = true;
            }
        }

        // lockPool()
        
        /* <p> Sets this grammar pool to an "unlocked" state--i.e.,
        * new grammars will be added when putGrammar or cacheGrammars
        * are called.
        */
        public void UnlockPool()
        {
            lock (fGrammars) {
                fPoolIsLocked = false;
            }
        }

        // unlockPool()
        
        /*
        * <p>This method clears the pool-i.e., removes references
        * to all the grammars in it.</p>
        */
        public void Clear()
        {
            lock (fGrammars) {
                for (int i=0; i<fGrammars.Length; i++) {
                    if(fGrammars[i] != null) {
                        fGrammars[i].Clear();
                        fGrammars[i] = null;
                    }
                }
                fGrammarCount = 0;
            }
        }

        // clear()
        /// <summary>
        /// This method checks whether two grammars are the same. Currently, we compare
        /// the root element names for DTD grammars and the target namespaces for Schema grammars.
        /// The application can override this behaviour and add its own logic.
        /// </summary>
        /// <param name="desc1">The grammar description</param>
        /// <param name="desc2">The grammar description of the grammar to be compared to</param>
        /// <returns>True if the grammars are equal, otherwise false</returns>
        public bool Equals(XMLGrammarDescription desc1, XMLGrammarDescription desc2)
        {
            if (desc1 is XMLSchemaDescription) {
                if (!(desc2 is XMLSchemaDescription)) {
                    return false;
                }
                XMLSchemaDescription sd1 = (XMLSchemaDescription) desc1;
                XMLSchemaDescription sd2 = (XMLSchemaDescription) desc2;
                string targetNamespace = sd1.TargetNamespace;
                if (targetNamespace != null) {
                    if (!targetNamespace.Equals(sd2.TargetNamespace, StringComparison.Ordinal)) {
                        return false;
                    }
                }
                else if (sd2.TargetNamespace != null) {
                    return false;
                }
                // The JAXP 1.3 spec says that the implementation can assume that
                // if two schema location hints are the same they always resolve
                // to the same document. In the default grammar pool implementation
                // we only look at the target namespaces. Here we also compare
                // location hints.
                string expandedSystemId = sd1.ExpandedSystemId;
                if (expandedSystemId != null) {
                    if (!expandedSystemId.Equals(sd2.ExpandedSystemId, StringComparison.Ordinal)) {
                        return false;
                    }
                }
                else if (sd2.ExpandedSystemId != null) {
                    return false;
                }
                return true;
            }
            return desc1.Equals(desc2);
        }

        /// <summary>Returns the hash code value for the given grammar description.</summary>
        /// <param name="desc">The grammar description</param>
        /// <returns>The hash code value</returns>
        public int HashCode(XMLGrammarDescription desc)
        {
            if (desc is XMLSchemaDescription) {
                XMLSchemaDescription sd = (XMLSchemaDescription) desc;
                string targetNamespace = sd.TargetNamespace;
                string expandedSystemId = sd.ExpandedSystemId;
                int hash = (targetNamespace != null) ? targetNamespace.JavaHashCode() : 0;
                hash ^= (expandedSystemId != null) ? expandedSystemId.JavaHashCode() : 0;
                return hash;
            }
            return desc.JavaHashCode();
        }

        /// <summary>Removes the given entry from the pool</summary>
        /// <param name="entry">the entry to remove</param>
        /// <returns>The grammar attached to this entry</returns>
        private Grammar RemoveEntry(Entry entry)
        {
            if (entry.prev != null) {
                entry.prev.next = entry.next;
            }
            else {
                fGrammars[entry.bucket] = entry.next;
            }
            if (entry.next != null) {
                entry.next.prev = entry.prev;
            }
            --fGrammarCount;
            entry.grammar.entry = null;
            return (Grammar) entry.grammar.Get();
        }

        /// <summary>Removes stale entries from the pool.</summary>
        private void Clean()
        {
            SoftReference @ref = fReferenceQueue.Poll();
            while (@ref != null) {
                SoftGrammarReference grammarRef = (SoftGrammarReference) @ref;
                Entry entry = grammarRef.entry;
                // The entry may have been cleared, or its grammar reference may
                // have been replaced, since this reference was queued. Only remove
                // the entry if this is still its current grammar reference.
                if (entry != null && entry.grammar == grammarRef) {
                    RemoveEntry(entry);
                }
                @ref = fReferenceQueue.Poll();
            }
        }

        /// <summary>
        /// This class is a grammar pool entry. Each entry acts as a node
        /// in a doubly linked list.
        /// </summary>
        // PORT: Java uses this internal type in protected internal member signatures; C# needs the same access.
        internal sealed class Entry
        {
            public int hash;

            public int bucket;

            public Entry prev;

            public Entry next;

            public XMLGrammarDescription desc;

            public SoftGrammarReference grammar;

            internal Entry(int hash, int bucket, XMLGrammarDescription desc, Grammar grammar, Entry next, ReferenceQueue queue)
            {
                this.hash = hash;
                this.bucket = bucket;
                this.prev = null;
                this.next = next;
                if (next != null) {
                    next.prev = this;
                }
                this.desc = desc;
                this.grammar = new SoftGrammarReference(this, grammar, queue);
            }

            // clear this entry; useful to promote garbage collection
            // since reduces reference count of objects to be destroyed
            internal void Clear()
            {
                desc = null;
                if (grammar != null) {
                    // Detach the reference so it cannot remove this cleared entry
                    // if it is already waiting in the reference queue.
                    grammar.entry = null;
                    grammar = null;
                }
                if(next != null) {
                    next.Clear();
                    next = null;
                }
            }

            // clear()
        }

        // class Entry
        /// <summary>
        /// This class stores a soft reference to a grammar object. It keeps a reference
        /// to its associated entry, so that it can be easily removed from the pool.
        /// </summary>
        internal sealed class SoftGrammarReference : SoftReference
        {
            public Entry entry;

            internal SoftGrammarReference(Entry entry, Grammar grammar, ReferenceQueue queue) : base(grammar, queue)
            {

                this.entry = entry;
            }
        }

        // class SoftGrammarReference
    }
}
