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
// (org/apache/xerces/impl/xs/util/StringListImpl.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    /// <summary>Contains a list of Strings.</summary>
    public sealed class StringListImpl : AbstractList, StringList
    {
        /// <summary>An immutable empty list.</summary>
        public static readonly StringListImpl EMPTY_LIST = new StringListImpl(new string[0], 0);

        // The array to hold all data
        private readonly string[] fArray;

        // Number of elements in this list
        private readonly int fLength;

        // REVISIT: this is temp solution. In general we need to use this class
        //          instead of the Vector.
        private readonly ArrayList fVector;

        public StringListImpl(IList v)
        {
            fVector = (ArrayList) v; // PORT: raw Vector (ArrayList) from SchemaGrammar
            fLength = (v == null) ? 0 : v.Count;
            fArray = null;
        }

        /// <summary>Construct an XSObjectList implementation</summary>
        /// <param name="array">the data array</param>
        /// <param name="length">the number of elements</param>
        public StringListImpl(string[] array, int length)
        {
            fArray = array;
            fLength = length;
            fVector = null;
        }

        /// <summary>
        /// The number of <c>Objects</c> in the list. The range of valid
        /// child node indices is 0 to <c>length-1</c> inclusive.
        /// </summary>
        public int Length
        {
            get
            {
                return fLength;
            }
        }

        /// <summary>
        /// Checks if the <c>GenericString</c> <c>item</c> is a member
        /// of this list.
        /// </summary>
        /// <param name="item">
        /// <c>GenericString</c> whose presence in this list is
        ///   to be tested.
        /// </param>
        /// <returns>
        /// True if this list contains the <c>GenericString</c>
        ///   <c>item</c>.
        /// </returns>
        public bool Contains(string item)
        {
            if (fVector != null) {
                return fVector.Contains(item);
            }
            if (item == null) {
                for (int i = 0; i < fLength; i++) {
                    if (fArray[i] == null)
                        return true;
                }
            }
            else {
                for (int i = 0; i < fLength; i++) {
                    if (item.Equals(fArray[i], StringComparison.Ordinal))
                        return true;
                }
            }
            return false;
        }

        public string Item(int index)
        {
            if (index < 0 || index >= fLength) {
                return null;
            }
            if (fVector != null) {
                return (string)fVector[index];
            }
            return fArray[index];
        }

        /*
        * List methods
        */
        public override object Get(int index)
        {
            if (index >= 0 && index < fLength) {
                if (fVector != null) {
                    return fVector[index];
                }
                return fArray[index];
            }
            throw new ArgumentOutOfRangeException("Index: " + index);
        }

        public override int Size()
        {
            return Length;
        }

        public override object[] ToArray()
        {
            if (fVector != null) {
                return fVector.ToArray();
            }
            object[] a = new object[fLength];
            ToArray0(a);
            return a;
        }

        public override object[] ToArray(object[] a)
        {
            if (fVector != null) {
                return (object[]) fVector.ToArray(a.GetType().GetElementType());
            }
            if (a.Length < fLength) {
                Type arrayClass = a.GetType();
                Type componentType = arrayClass.GetElementType();
                a = (object[]) Array.CreateInstance(componentType, fLength);
            }
            ToArray0(a);
            if (a.Length > fLength) {
                a[fLength] = null;
            }
            return a;
        }

        private void ToArray0(object[] a)
        {
            if (fLength > 0) {
                Array.Copy(fArray, 0, a, 0, fLength);
            }
        }
    }
}
