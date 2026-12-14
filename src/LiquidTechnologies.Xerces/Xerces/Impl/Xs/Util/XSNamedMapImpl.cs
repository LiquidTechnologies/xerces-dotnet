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
// (org/apache/xerces/impl/xs/util/XSNamedMapImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    /// <summary>Contains the map between qnames and XSObject's.</summary>
    public class XSNamedMapImpl : AbstractMap, XSNamedMap
    {
        /// <summary>An immutable empty map.</summary>
        public static readonly XSNamedMapImpl EMPTY_MAP = new XSNamedMapImpl(new XSObject[0], 0);

        // components of these namespaces are stored in this map
        internal readonly string[] fNamespaces;

        // number of namespaces
        internal readonly int fNSNum;

        // each entry contains components in one namespace
        internal readonly SymbolHash[] fMaps;

        // store all components from all namespace.
        // used when this map is accessed as a list.
        internal XSObject[] fArray = null;

        // store the number of components.
        // used when this map is accessed as a list.
        internal int fLength = -1;

        // Set of Map.Entry<QName,XSObject> for the java.util.Map methods
        private ICollection fEntrySet = null;

        /// <summary>Construct an XSNamedMap implementation for one namespace</summary>
        /// <param name="namespace">the namespace to which the components belong</param>
        /// <param name="map">the map from local names to components</param>
        public XSNamedMapImpl(string @namespace, SymbolHash map)
        {
            fNamespaces = new string[] {@namespace};
            fMaps = new SymbolHash[] {map};
            fNSNum = 1;
        }

        /// <summary>Construct an XSNamedMap implementation for a list of namespaces</summary>
        /// <param name="namespaces">the namespaces to which the components belong</param>
        /// <param name="maps">the maps from local names to components</param>
        /// <param name="num">the number of namespaces</param>
        public XSNamedMapImpl(string[] namespaces, SymbolHash[] maps, int num)
        {
            fNamespaces = namespaces;
            fMaps = maps;
            fNSNum = num;
        }

        /// <summary>Construct an XSNamedMap implementation one namespace from an array</summary>
        /// <param name="array">containing all components</param>
        /// <param name="length">number of components</param>
        public XSNamedMapImpl(XSObject[] array, int length)
        {
            if (length == 0) {
                fNamespaces = null;
                fMaps = null;
                fNSNum = 0;
                fArray = array;
                fLength = 0;
                return;
            }
            // because all components are from the same target namesapce,
            // get the namespace from the first one.
            fNamespaces = new string[]{array[0].Namespace};
            fMaps = null;
            fNSNum = 1;
            // copy elements to the Vector
            fArray = array;
            fLength = length;
        }

        /// <summary>
        /// The number of <c>XSObjects</c> in the <c>XSObjectList</c>.
        /// The range of valid child object indices is 0 to <c>length-1</c>
        /// inclusive.
        /// </summary>
        public virtual int Length
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                if (fLength == -1) {
                    fLength = 0;
                    for (int i = 0; i < fNSNum; i++) {
                        fLength += fMaps[i].Length;
                    }
                }
                return fLength;
            }
        }

        /// <summary>
        /// Retrieves an <c>XSObject</c> specified by local name and
        /// namespace URI.
        /// <br>Per XML Namespaces, applications must use the value <c>null</c> as the
        /// <c>namespace</c> parameter for methods if they wish to specify
        /// no namespace.
        /// </summary>
        /// <param name="namespace">
        /// The namespace URI of the <c>XSObject</c> to
        ///   retrieve, or <c>null</c> if the <c>XSObject</c> has no
        ///   namespace.
        /// </param>
        /// <param name="localName">
        /// The local name of the <c>XSObject</c> to
        ///   retrieve.
        /// </param>
        /// <returns>
        /// A <c>XSObject</c> (of any type) with the specified local
        ///   name and namespace URI, or <c>null</c> if they do not
        ///   identify any object in this map.
        /// </returns>
        public virtual XSObject ItemByName(string @namespace, string localName)
        {
            for (int i = 0; i < fNSNum; i++) {
                if (IsEqual(@namespace, fNamespaces[i])) {
                    // when this map is created from SymbolHash's
                    // get the component from SymbolHash
                    if (fMaps != null) {
                        return (XSObject)fMaps[i].Get(localName);
                    }
                    // Otherwise (it's created from an array)
                    // go through the array to find a matching name
                    XSObject ret;
                    for (int j = 0; j < fLength; j++) {
                        ret = fArray[j];
                        if (ret.Name.Equals(localName, StringComparison.Ordinal)) {
                            return ret;
                        }
                    }
                    return null;
                }
            }
            return null;
        }

        /// <summary>
        /// Returns the <c>index</c>th item in the collection or
        /// <c>null</c> if <c>index</c> is greater than or equal to
        /// the number of objects in the list. The index starts at 0.
        /// </summary>
        /// <param name="index">index into the collection.</param>
        /// <returns>
        /// The <c>XSObject</c> at the <c>index</c>th
        ///   position in the <c>XSObjectList</c>, or <c>null</c> if
        ///   the index specified is not valid.
        /// </returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public virtual XSObject Item(int index)
        {
            if (fArray == null) {
                // calculate the total number of elements
                _ = Length;
                fArray = new XSObject[fLength];
                int pos = 0;
                // get components from all SymbolHashes
                for (int i = 0; i < fNSNum; i++) {
                    pos += fMaps[i].GetValues(fArray, pos);
                }
            }
            if (index < 0 || index >= fLength) {
                return null;
            }
            return fArray[index];
        }

        internal static bool IsEqual(string one, string two)
        {
            return (one != null) ? one.Equals(two, StringComparison.Ordinal) : (two == null);
        }

        /*
        * java.util.Map methods
        */
        public override bool ContainsKey(object key)
        {
            return (Get(key) != null);
        }

        public override object Get(object key)
        {
            if (key is QName) {
                QName name = (QName) key;
                string namespaceURI = name.NamespaceURI;
                if (XMLConstants.NULL_NS_URI.Equals(namespaceURI, StringComparison.Ordinal)) {
                    namespaceURI = null;
                }
                string localPart = name.LocalPart;
                return ItemByName(namespaceURI, localPart);
            }
            return null;
        }

        public override int Size()
        {
            return Length;
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public override ICollection EntrySet()
        {
            // Defer creation of the entry set until it is actually needed.
            if (fEntrySet == null) {
                int length = Length;
                XSNamedMapEntry[] entries = new XSNamedMapEntry[length];
                for (int i = 0; i < length; ++i) {
                    XSObject xso = Item(i);
                    entries[i] = new XSNamedMapEntry(new QName(xso.Namespace, xso.Name), xso);
                }
                // Create a view of this immutable map.
                fEntrySet = new EntrySetView(entries, length);
            }
            return fEntrySet;
        }

        /// <summary>An entry in the XSNamedMap. *</summary>
        /// <summary>PORT: Java anonymous AbstractSet of entrySet(), over the entries it captured.</summary>
        private sealed class EntrySetView : AbstractSet
        {
            private readonly XSNamedMapEntry[] entries;
            private readonly int length;

            internal EntrySetView(XSNamedMapEntry[] entries, int length)
            {
                this.entries = entries;
                this.length = length;
            }

            public override Iterator Iterator()
            {
                return new EntryIterator(entries, length);
            }

            public override int Size()
            {
                return length;
            }
        }

        /// <summary>PORT: Java anonymous Iterator of the entrySet() view.</summary>
        private sealed class EntryIterator : Iterator
        {
            private readonly XSNamedMapEntry[] entries;
            private readonly int length;
            private int index = 0;

            internal EntryIterator(XSNamedMapEntry[] entries, int length)
            {
                this.entries = entries;
                this.length = length;
            }

            public bool HasNext()
            {
                return (index < length);
            }

            public object Next()
            {
                if (index < length) {
                    return entries[index++];
                }
                throw new InvalidOperationException();
            }

            public void Remove()
            {
                throw new NotSupportedException();
            }
        }

        private sealed class XSNamedMapEntry : MapEntry
        {
            private readonly QName key;

            private readonly XSObject value;

            public XSNamedMapEntry(QName key, XSObject value)
            {
                this.key = key;
                this.value = value;
            }

            public object Key
            {
                get
                {
                    return key;
                }
            }

            public object Value
            {
                get
                {
                    return value;
                }
            }

            public object SetValue(object value)
            {
                throw new NotSupportedException();
            }

            public override bool Equals(object o)
            {
                if (o is DictionaryEntry) {
                    DictionaryEntry e = (DictionaryEntry) o;
                    object otherKey = e.Key;
                    object otherValue = e.Value;
                    return (key == null ? otherKey == null : key.Equals(otherKey)) &&
                        (value == null ? otherValue == null : value.Equals(otherValue));
                }
                return false;
            }

            public override int GetHashCode()
            {
                return (key == null ? 0 : key.JavaHashCode())
                    ^ (value == null ? 0 : value.JavaHashCode());
            }

            public override string ToString()
            {
                StringBuilder buffer = new StringBuilder();
                buffer.Append(JavaString.ValueOf(key));
                buffer.Append('=');
                buffer.Append(JavaString.ValueOf(value));
                return buffer.ToString();
            }
        }
    }
}
