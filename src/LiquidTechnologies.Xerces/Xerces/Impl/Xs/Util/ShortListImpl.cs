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
// (org/apache/xerces/impl/xs/util/ShortListImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    /// <summary>Contains a list of shorts.</summary>
    public sealed class ShortListImpl : AbstractList, ShortList
    {
        /// <summary>An immutable empty list.</summary>
        public static readonly ShortListImpl EMPTY_LIST = new ShortListImpl(new short[0], 0);

        // The array to hold all data
        private readonly short[] fArray;

        // Number of elements in this list
        private readonly int fLength;

        /// <summary>Construct an XSObjectList implementation</summary>
        /// <param name="array">the data array</param>
        /// <param name="length">the number of elements</param>
        public ShortListImpl(short[] array, int length)
        {
            fArray = array;
            fLength = length;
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
        /// Checks if the <c>unsigned short</c> <c>item</c> is a
        /// member of this list.
        /// </summary>
        /// <param name="item">
        /// <c>unsigned short</c> whose presence in this list
        ///   is to be tested.
        /// </param>
        /// <returns>
        /// True if this list contains the <c>unsigned short</c>
        ///   <c>item</c>.
        /// </returns>
        public bool Contains(short item)
        {
            for (int i = 0; i < fLength; i++) {
                if (fArray[i] == item) {
                    return true;
                }
            }
            return false;
        }

        public short Item(int index)
        {
            if (index < 0 || index >= fLength) {
                throw new XSException(XSException.INDEX_SIZE_ERR, null);
            }
            return fArray[index];
        }

        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is ShortList)) {
                return false;
            }
            ShortList rhs = (ShortList)obj;

            if (fLength != rhs.Length) {
                return false;
            }
            for (int i = 0;i < fLength; ++i) {
                if (fArray[i] != rhs.Item(i)) {
                    return false;
                }
            }
            return true;
        }

        /*
        * List methods
        */
        public override object Get(int index)
        {
            if (index >= 0 && index < fLength) {
                return JavaShort.ValueOf(fArray[index]);
            }
            throw new ArgumentOutOfRangeException("Index: " + index);
        }

        public override int Size()
        {
            return Length;
        }

        /// <summary>PORT: Java overrides equals(Object) only and keeps Object.hashCode().</summary>
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
