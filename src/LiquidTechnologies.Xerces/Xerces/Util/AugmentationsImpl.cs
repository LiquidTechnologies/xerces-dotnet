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
// (org/apache/xerces/util/AugmentationsImpl.java, commit d1046958).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// This class provides an implementation for Augmentations interface.
    /// Augmentations interface defines a hashtable of additional data that could
    /// be passed along the document pipeline. The information can contain extra
    /// arguments or infoset augmentations, for example PSVI. This additional
    /// information is identified by a String key.
    /// </summary>
    public class AugmentationsImpl : Augmentations
    {
        private AugmentationsItemsContainer fAugmentationsContainer = new SmallContainer();

        /// <summary>Add additional information identified by a key to the Augmentations structure.</summary>
        /// <param name="key">Identifier, can't be <c>null</c></param>
        /// <param name="item">Additional information</param>
        /// <returns>
        /// the previous value of the specified key in the Augmentations strucutre,
        ///         or <c>null</c> if it did not have one.
        /// </returns>
        public virtual object PutItem(string key, object item)
        {
            object oldValue = fAugmentationsContainer.PutItem(key, item);

            if (oldValue == null && fAugmentationsContainer.IsFull) {
                fAugmentationsContainer = fAugmentationsContainer.Expand();
            }

            return oldValue;
        }

        /// <summary>Get information identified by a key from the Augmentations structure</summary>
        /// <param name="key">Identifier, can't be <c>null</c></param>
        /// <returns>
        /// the value to which the key is mapped in the Augmentations structure;
        ///         <c>null</c> if the key is not mapped to any value.
        /// </returns>
        public virtual object GetItem(string key)
        {
            return fAugmentationsContainer.GetItem(key);
        }

        /// <summary>Remove additional info from the Augmentations structure</summary>
        /// <param name="key">Identifier, can't be <c>null</c></param>
        public virtual object RemoveItem(string key)
        {
            return fAugmentationsContainer.RemoveItem(key);
        }

        /// <summary>Returns an enumeration of the keys in the Augmentations structure</summary>
        public virtual Enumeration Keys()
        {
            return fAugmentationsContainer.Keys();
        }

        /// <summary>Remove all objects from the Augmentations structure.</summary>
        public virtual void RemoveAllItems()
        {
            fAugmentationsContainer.Clear();
        }

        public override string ToString()
        {
            return fAugmentationsContainer.ToString();
        }

        internal abstract class AugmentationsItemsContainer
        {
            public abstract object PutItem(object key, object item);

            public abstract object GetItem(object key);

            public abstract object RemoveItem(object key);

            public abstract Enumeration Keys();

            public abstract void Clear();

            public abstract bool IsFull { get; }

            public abstract AugmentationsItemsContainer Expand();
        }

        internal sealed class SmallContainer : AugmentationsItemsContainer
        {
            internal const int SIZE_LIMIT = 10;

            internal readonly object[] fAugmentations = new object[SIZE_LIMIT*2];

            internal int fNumEntries = 0;

            public override Enumeration Keys()
            {
                return new SmallContainerKeyEnumeration(this);
            }

            public override object GetItem(object key)
            {
                for (int i = 0; i < fNumEntries*2; i = i + 2) {
                    if (fAugmentations[i].Equals(key)) {
                        return fAugmentations[i+1];
                    }
                }

                return null;
            }

            public override object PutItem(object key, object item)
            {
                for (int i = 0; i < fNumEntries*2; i = i + 2) {
                    if (fAugmentations[i].Equals(key)) {
                        object oldValue = fAugmentations[i+1];
                        fAugmentations[i+1] = item;

                        return oldValue;
                    }
                }

                fAugmentations[fNumEntries*2] = key;
                fAugmentations[fNumEntries*2+1] = item;
                fNumEntries++;

                return null;
            }

            public override object RemoveItem(object key)
            {
                for (int i = 0; i < fNumEntries*2; i = i + 2) {
                    if (fAugmentations[i].Equals(key)) {
                        object oldValue = fAugmentations[i+1];

                        for (int j = i; j < fNumEntries*2 - 2; j = j + 2) {
                            fAugmentations[j] = fAugmentations[j+2];
                            fAugmentations[j+1] = fAugmentations[j+3];
                        }

                        fAugmentations[fNumEntries*2-2] = null;
                        fAugmentations[fNumEntries*2-1] = null;
                        fNumEntries--;

                        return oldValue;
                    }
                }

                return null;
            }

            public override void Clear()
            {
                for (int i = 0; i < fNumEntries*2; i = i + 2) {
                    fAugmentations[i] = null;
                    fAugmentations[i+1] = null;
                }

                fNumEntries = 0;
            }

            public override bool IsFull
            {
                get
                {
                    return (fNumEntries == SIZE_LIMIT);
                }
            }

            public override AugmentationsItemsContainer Expand()
            {
                LargeContainer expandedContainer = new LargeContainer();

                for (int i = 0; i < fNumEntries*2; i = i + 2) {
                    expandedContainer.PutItem(fAugmentations[i],
                                              fAugmentations[i+1]);
                }

                return expandedContainer;
            }

            public override string ToString()
            {
                StringBuilder buff = new StringBuilder();
                buff.Append("SmallContainer - fNumEntries == ").Append(fNumEntries);

                for (int i = 0; i < SIZE_LIMIT*2; i=i+2) {
                    buff.Append("\nfAugmentations[");
                    buff.Append(i);
                    buff.Append("] == ");
                    buff.Append(fAugmentations[i]);
                    buff.Append("; fAugmentations[");
                    buff.Append(i+1);
                    buff.Append("] == ");
                    buff.Append(fAugmentations[i+1]);
                }

                return buff.ToString();
            }

            // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
            internal sealed class SmallContainerKeyEnumeration : Enumeration
            {
                private readonly SmallContainer outer;

                // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
                internal object[] enumArray;

                internal int next = 0;

                internal SmallContainerKeyEnumeration(SmallContainer outer)
                {
                    this.outer = outer;
                    enumArray = new object[outer.fNumEntries];
                                    for (int i = 0; i < outer.fNumEntries; i++) {
                                        enumArray[i] = outer.fAugmentations[i*2];
                                    }
                }

                public bool HasMoreElements()
                {
                    return next < enumArray.Length;
                }

                public object NextElement()
                {
                    if (next >= enumArray.Length) {
                        throw new InvalidOperationException();
                    }

                    object nextVal = enumArray[next];
                    enumArray[next] = null;
                    next++;

                    return nextVal;
                }
            }
        }

        internal sealed class LargeContainer : AugmentationsItemsContainer
        {
            private readonly Hashtable fAugmentations = new Hashtable();

            public override object GetItem(object key)
            {
                return fAugmentations[key];
            }

            public override object PutItem(object key, object item)
            {
                return fAugmentations.JavaPut(key, item);
            }

            public override object RemoveItem(object key)
            {
                return fAugmentations.JavaRemove(key);
            }

            public override Enumeration Keys()
            {
                return fAugmentations.Keys.ToEnumeration();
            }

            public override void Clear()
            {
                fAugmentations.Clear();
            }

            public override bool IsFull
            {
                get
                {
                    return false;
                }
            }

            public override AugmentationsItemsContainer Expand()
            {
                return this;
            }

            public override string ToString()
            {
                StringBuilder buff = new StringBuilder();
                buff.Append("LargeContainer");
                Iterator entries = fAugmentations.ToIterator();
                while (entries.HasNext()) {
                    DictionaryEntry entry = (DictionaryEntry) entries.Next();
                    buff.Append("\nkey == ");
                    buff.Append(entry.Key);
                    buff.Append("; value == ");
                    buff.Append(entry.Value);
                }
                return buff.ToString();
            }
        }
    }
}
