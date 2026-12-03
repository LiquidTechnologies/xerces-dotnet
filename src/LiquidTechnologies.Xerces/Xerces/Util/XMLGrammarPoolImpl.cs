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
// (org/apache/xerces/util/XMLGrammarPoolImpl.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni.Grammars;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// Stores grammars in a pool associated to a specific key. This grammar pool
    /// implementation stores two types of grammars: those keyed by the root element
    /// name, and those keyed by the grammar's target namespace.
    ///
    /// This is the default implementation of the GrammarPool interface.
    /// As we move forward, this will become more function-rich and robust.
    /// </summary>
    public class XMLGrammarPoolImpl : XMLGrammarPool
    {
        //
        // Constants
        //
        /// <summary>Default size.</summary>
        protected internal const int TABLE_SIZE = 11;

        //
        // Data
        //
        /// <summary>Grammars.</summary>
        protected internal Entry[] fGrammars = null;

        // whether this pool is locked
        protected internal bool fPoolIsLocked;

        // the number of grammars in the pool
        protected internal int fGrammarCount = 0;

        private static readonly bool DEBUG = false;

        //
        // Constructors
        //
        /// <summary>Constructs a grammar pool with a default number of buckets.</summary>
        public XMLGrammarPoolImpl()
        {
            fGrammars = new Entry[TABLE_SIZE];
            fPoolIsLocked = false;
        }

        // <init>()
        /// <summary>Constructs a grammar pool with a specified number of buckets.</summary>
        public XMLGrammarPoolImpl(int initialCapacity)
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
        public virtual Grammar[] RetrieveInitialGrammarSet(string grammarType)
        {
            lock (fGrammars) {
                int grammarSize = fGrammars.Length ;
                Grammar [] tempGrammars = new Grammar[fGrammarCount];
                int pos = 0;
                for (int i = 0; i < grammarSize; i++) {
                    for (Entry e = fGrammars[i]; e != null; e = e.next) {
                        if (e.desc.GrammarType.Equals(grammarType, StringComparison.Ordinal)) {
                            tempGrammars[pos++] = e.grammar;
                        }
                    }
                }
                Grammar[] toReturn = new Grammar[pos];
                Array.Copy(tempGrammars, 0, toReturn, 0, pos);
                return toReturn;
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
        public virtual void CacheGrammars(string grammarType, Grammar[] grammars)
        {
            lock (fGrammars) {
                if(!fPoolIsLocked) {
                    for (int i = 0; i < grammars.Length; i++) {
                        if(DEBUG) {
                            Console.Out.WriteLine("CACHED GRAMMAR " + (i+1) ) ;
                            Grammar temp = grammars[i] ;
                            //print(temp.getGrammarDescription());
                        }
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
        public virtual Grammar RetrieveGrammar(XMLGrammarDescription desc)
        {
            if(DEBUG){
                Console.Out.WriteLine("RETRIEVING GRAMMAR FROM THE APPLICATION WITH FOLLOWING DESCRIPTION :");
                //print(desc);
            }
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
        public virtual void PutGrammar(Grammar grammar)
        {
            lock (fGrammars) {
                if(!fPoolIsLocked) {
                    XMLGrammarDescription desc = grammar.GrammarDescription;
                    int hash = HashCode(desc);
                    int index = (hash & 0x7FFFFFFF) % fGrammars.Length;
                    for (Entry entry = fGrammars[index]; entry != null; entry = entry.next) {
                        if (entry.hash == hash && Equals(entry.desc, desc)) {
                            entry.grammar = grammar;
                            return;
                        }
                    }
                    // create a new entry
                    Entry newEntry = new Entry(hash, desc, grammar, fGrammars[index]);
                    fGrammars[index] = newEntry;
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
        public virtual Grammar GetGrammar(XMLGrammarDescription desc)
        {
                lock (fGrammars) {
                    int hash = HashCode(desc);
                int index = (hash & 0x7FFFFFFF) % fGrammars.Length;
                for (Entry entry = fGrammars[index] ; entry != null ; entry = entry.next) {
                    if ((entry.hash == hash) && Equals(entry.desc, desc)) {
                        return entry.grammar;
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
        public virtual Grammar RemoveGrammar(XMLGrammarDescription desc)
        {
            lock (fGrammars) {
                int hash = HashCode(desc);
            int index = (hash & 0x7FFFFFFF) % fGrammars.Length;
            for (Entry entry = fGrammars[index], prev = null ; entry != null ; prev = entry, entry = entry.next) {
                if ((entry.hash == hash) && Equals(entry.desc, desc)) {
                    if (prev != null) {
                            prev.next = entry.next;
                }
                else {
                    fGrammars[index] = entry.next;
                }
                    Grammar tempGrammar = entry.grammar;
                    entry.grammar = null;
                    fGrammarCount--;
                    return tempGrammar;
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
        public virtual bool ContainsGrammar(XMLGrammarDescription desc)
        {
                lock (fGrammars) {
                    int hash = HashCode(desc);
                int index = (hash & 0x7FFFFFFF) % fGrammars.Length;
                for (Entry entry = fGrammars[index] ; entry != null ; entry = entry.next) {
                    if ((entry.hash == hash) && Equals(entry.desc, desc)) {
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
        public virtual void LockPool()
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
        public virtual void UnlockPool()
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
        public virtual void Clear()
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
        public virtual bool Equals(XMLGrammarDescription desc1, XMLGrammarDescription desc2)
        {
            return desc1.Equals(desc2);
        }

        /// <summary>Returns the hash code value for the given grammar description.</summary>
        /// <param name="desc">The grammar description</param>
        /// <returns>The hash code value</returns>
        public virtual int HashCode(XMLGrammarDescription desc)
        {
            return desc.JavaHashCode();
        }

        /// <summary>
        /// This class is a grammar pool entry. Each entry acts as a node
        /// in a linked list.
        /// </summary>
        protected internal sealed class Entry
        {
            public int hash;

            public XMLGrammarDescription desc;

            public Grammar grammar;

            public Entry next;

            internal Entry(int hash, XMLGrammarDescription desc, Grammar grammar, Entry next)
            {
                this.hash = hash;
                this.desc = desc;
                this.grammar = grammar;
                this.next = next;
            }

            // clear this entry; useful to promote garbage collection
            // since reduces reference count of objects to be destroyed
            internal void Clear()
            {
                desc = null;
                grammar = null;
                if(next != null) {
                    next.Clear();
                    next = null;
                }
            }

            // clear()
        }

        // class Entry
        
        /* For DTD build we can't import here XSDDescription. Thus, this method is commented out.. */
        /* public void print(XMLGrammarDescription description){
        if(description.getGrammarType().equals(XMLGrammarDescription.XML_DTD)){
        
        }
        else if(description.getGrammarType().equals(XMLGrammarDescription.XML_SCHEMA)){
        XSDDescription schema = (XSDDescription)description ;
        System.out.println("Context = " + schema.getContextType());
        System.out.println("TargetNamespace = " + schema.getTargetNamespace());
        String [] temp = schema.getLocationHints();
        
        for (int i = 0 ; (temp != null && i < temp.length) ; i++){
        System.out.println("LocationHint " + i + " = "+ temp[i]);
        }
        
        System.out.println("Triggering Component = " + schema.getTriggeringComponent());
        System.out.println("EnclosingElementName =" + schema.getEnclosingElementName());
        
        }
        
        }//print
        */
    }
}
