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
// (org/apache/xerces/impl/xs/util/LSInputListImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    /// <summary>Contains a list of LSInputs.</summary>
    public sealed class LSInputListImpl : AbstractList, LSInputList
    {
        /// <summary>An immutable empty list.</summary>
        public static readonly LSInputListImpl EMPTY_LIST = new LSInputListImpl(new LSInput[0], 0);

        // The array to hold all data
        private readonly LSInput[] fArray;

        // Number of elements in this list
        private readonly int fLength;

        /// <summary>Construct an LSInputList implementation</summary>
        /// <param name="array">the data array</param>
        /// <param name="length">the number of elements</param>
        public LSInputListImpl(LSInput[] array, int length)
        {
            fArray = array;
            fLength = length;
        }

        /// <summary>
        /// The number of <c>LSInput</c>s in the list. The range of valid
        /// child object indices is 0 to <c>length-1</c> inclusive.
        /// </summary>
        public int Length
        {
            get
            {
                return fLength;
            }
        }

        /// <summary>
        /// Returns the <c>index</c>th item in the collection or
        /// <c>null</c> if <c>index</c> is greater than or equal to
        /// the number of objects in the list. The index starts at 0.
        /// </summary>
        /// <param name="index">index into the collection.</param>
        /// <returns>
        /// The <c>LSInput</c> at the <c>index</c>th
        ///   position in the <c>LSInputList</c>, or <c>null</c> if
        ///   the index specified is not valid.
        /// </returns>
        public LSInput Item(int index)
        {
            if (index < 0 || index >= fLength) {
                return null;
            }
            return fArray[index];
        }

        /*
        * List methods
        */
        public override object Get(int index)
        {
            if (index >= 0 && index < fLength) {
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
            object[] a = new object[fLength];
            ToArray0(a);
            return a;
        }

        public override object[] ToArray(object[] a)
        {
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
