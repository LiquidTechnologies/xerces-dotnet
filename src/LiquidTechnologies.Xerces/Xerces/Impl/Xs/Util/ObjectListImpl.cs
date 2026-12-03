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
// (org/apache/xerces/impl/xs/util/ObjectListImpl.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs.Datatypes;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    /// <summary>Contains a list of Objects.</summary>
    public sealed class ObjectListImpl : AbstractList, ObjectList
    {
        /// <summary>An immutable empty list.</summary>
        public static readonly ObjectListImpl EMPTY_LIST = new ObjectListImpl(new object[0], 0);

        // The array to hold all data
        private readonly object[] fArray;

        // Number of elements in this list
        private readonly int fLength;

        public ObjectListImpl(object[] array, int length)
        {
            fArray = array;
            fLength = length;
        }

        public int Length
        {
            get
            {
                return fLength;
            }
        }

        public override bool Contains(object item)
        {
            if (item == null) {
                for (int i = 0; i < fLength; i++) {
                    if (fArray[i] == null)
                        return true;
                }
            }
            else {
                for (int i = 0; i < fLength; i++) {
                    if (item.Equals(fArray[i]))
                        return true;
                }
            }
            return false;
        }

        public object Item(int index)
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
