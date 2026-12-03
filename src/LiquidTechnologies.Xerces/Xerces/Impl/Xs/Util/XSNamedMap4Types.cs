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
// (org/apache/xerces/impl/xs/util/XSNamedMap4Types.java, commit d1046958).

using System;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    /// <summary>Contains the map between qnames and XSObject's.</summary>
    public sealed class XSNamedMap4Types : XSNamedMapImpl
    {
        // the type of component stored here: complex or simple type
        private readonly short fType;

        /// <summary>Construct an XSNamedMap implementation for one namespace</summary>
        /// <param name="namespace">the namespace to which the components belong</param>
        /// <param name="map">the map from local names to components</param>
        /// <param name="type">the type of components</param>
        public XSNamedMap4Types(string @namespace, SymbolHash map, short type) : base(@namespace, map)
        {

            fType = type;
        }

        /// <summary>Construct an XSNamedMap implementation for a list of namespaces</summary>
        /// <param name="namespaces">the namespaces to which the components belong</param>
        /// <param name="maps">the maps from local names to components</param>
        /// <param name="num">the number of namespaces</param>
        /// <param name="type">the type of components</param>
        public XSNamedMap4Types(string[] namespaces, SymbolHash[] maps, int num, short type) : base(namespaces, maps, num)
        {

            fType = type;
        }

        /// <summary>
        /// The number of <c>XSObjects</c> in the <c>XSObjectList</c>. The
        /// range of valid child node indices is 0 to <c>length-1</c>
        /// inclusive.
        /// </summary>
        public override int Length
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                if (fLength == -1) {
                    // first get the number of components for all types
                    int length = 0;
                    for (int i = 0; i < fNSNum; i++) {
                        length += fMaps[i].Length;
                    }
                    // then copy all types to an temporary array
                    int pos = 0;
                    XSObject[] array = new XSObject[length];
                    for (int i = 0; i < fNSNum; i++) {
                        pos += fMaps[i].GetValues(array, pos);
                    }
                    // then copy either simple or complex types to fArray,
                    // depending on which kind is required
                    fLength = 0;
                    fArray = new XSObject[length];
                    XSTypeDefinition type;
                    for (int i = 0; i < length; i++) {
                        type = (XSTypeDefinition)array[i];
                        if (type.TypeCategory == fType) {
                            fArray[fLength++] = type;
                        }
                    }
                }
                return fLength;
            }
        }

        /// <summary>
        /// Retrieves an <c>XSObject</c> specified by local name and namespace
        /// URI.
        /// </summary>
        /// <param name="namespace">
        /// The namespace URI of the <c>XSObject</c> to
        ///   retrieve.
        /// </param>
        /// <param name="localName">The local name of the <c>XSObject</c> to retrieve.</param>
        /// <returns>
        /// A <c>XSObject</c> (of any type) with the specified local
        ///   name and namespace URI, or <c>null</c> if they do not
        ///   identify any <c>XSObject</c> in this map.
        /// </returns>
        public override XSObject ItemByName(string @namespace, string localName)
        {
            for (int i = 0; i < fNSNum; i++) {
                if (IsEqual(@namespace, fNamespaces[i])) {
                    XSTypeDefinition type = (XSTypeDefinition)fMaps[i].Get(localName);
                    // only return it if it matches the required type
                    if (type != null && type.TypeCategory == fType) {
                        return type;
                    }
                    return null;
                }
            }
            return null;
        }

        /// <summary>
        /// Returns the <c>index</c>th item in the map. The index starts at
        /// 0. If <c>index</c> is greater than or equal to the number of
        /// nodes in the list, this returns <c>null</c>.
        /// </summary>
        /// <param name="index">
        /// The position in the map from which the item is to be
        ///   retrieved.
        /// </param>
        /// <returns>
        /// The <c>XSObject</c> at the <c>index</c>th position
        ///   in the <c>XSNamedMap</c>, or <c>null</c> if that is
        ///   not a valid index.
        /// </returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public override XSObject Item(int index)
        {
            if (fArray == null) {
                _ = Length;
            }
            if (index < 0 || index >= fLength) {
                return null;
            }
            return fArray[index];
        }
    }
}
