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
// (org/apache/xerces/impl/xs/util/XSObjectListImpl.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    /// <summary>Contains a list of XSObjects.</summary>
    public class XSObjectListImpl : AbstractList, XSObjectList
    {
        /// <summary>An immutable empty list.</summary>
        public static readonly XSObjectListImpl EMPTY_LIST = new XSObjectListImpl(new XSObject[0], 0);

        private static readonly ListIterator EMPTY_ITERATOR = new EmptyListIterator();

        /// <summary>PORT: Java anonymous ListIterator (no elements).</summary>
        private sealed class EmptyListIterator : ListIterator
        {
            public bool HasNext() {
                return false;
            }
            public object Next() {
                throw new InvalidOperationException();
            }
            public bool HasPrevious() {
                return false;
            }
            public object Previous() {
                throw new InvalidOperationException();
            }
            public int NextIndex() {
                return 0;
            }
            public int PreviousIndex() {
                return -1;
            }
            public void Remove() {
                throw new NotSupportedException();
            }
            public void Set(object @object) {
                throw new NotSupportedException();
            }
            public void Add(object @object) {
                throw new NotSupportedException();
            }

        }

        private const int DEFAULT_SIZE = 4;

        // The array to hold all data
        private XSObject[] fArray = null;

        // Number of elements in this list
        private int fLength = 0;

        public XSObjectListImpl()
        {
            fArray = new XSObject[DEFAULT_SIZE];
            fLength = 0;
        }

        /// <summary>Construct an XSObjectList implementation</summary>
        /// <param name="array">the data array</param>
        /// <param name="length">the number of elements</param>
        public XSObjectListImpl(XSObject[] array, int length)
        {
            fArray = array;
            fLength = length;
        }

        /// <summary>
        /// The number of <c>XSObjects</c> in the list. The range of valid
        /// child node indices is 0 to <c>length-1</c> inclusive.
        /// </summary>
        public virtual int Length
        {
            get
            {
                return fLength;
            }
        }

        /// <summary>
        /// Returns the <c>index</c>th item in the collection. The index
        /// starts at 0. If <c>index</c> is greater than or equal to the
        /// number of nodes in the list, this returns <c>null</c>.
        /// </summary>
        /// <param name="index">index into the collection.</param>
        /// <returns>
        /// The XSObject at the <c>index</c>th position in the
        ///   <c>XSObjectList</c>, or <c>null</c> if that is not a
        ///   valid index.
        /// </returns>
        public virtual XSObject Item(int index)
        {
            if (index < 0 || index >= fLength) {
                return null;
            }
            return fArray[index];
        }

        // clear this object
        public virtual void ClearXSObjectList()
        {
            for (int i=0; i<fLength; i++) {
                fArray[i] = null;
            }
            fArray = null;
            fLength = 0;
        }

        public virtual void AddXSObject(XSObject @object)
        {
            if (fLength == fArray.Length) {
                XSObject[] temp = new XSObject[fLength + 4];
                Array.Copy(fArray, 0, temp, 0, fLength);
                fArray = temp;
            }
            fArray[fLength++] = @object;
        }

        public virtual void AddXSObject(int index, XSObject @object)
        {
            fArray[index] = @object;
        }

        /*
        * List methods
        */
        public override bool Contains(object value)
        {
            return (value == null) ? ContainsNull() : ContainsObject(value);
        }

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

        public override Iterator Iterator()
        {
            return ListIterator0(0);
        }

        public override ListIterator ListIterator()
        {
            return ListIterator0(0);
        }

        public override ListIterator ListIterator(int index)
        {
            if (index >= 0 && index < fLength) {
                return ListIterator0(index);
            }
            throw new ArgumentOutOfRangeException("Index: " + index);
        }

        private ListIterator ListIterator0(int index)
        {
            return fLength == 0 ? EMPTY_ITERATOR : new XSObjectListIterator(this, index);
        }

        private bool ContainsObject(object value)
        {
            for (int i = fLength - 1; i >= 0; --i) {
                if (value.Equals(fArray[i])) {
                    return true;
                }
            }
            return false;
        }

        private bool ContainsNull()
        {
            for (int i = fLength - 1; i >= 0; --i) {
                if (fArray[i] == null) {
                    return true;
                }
            }
            return false;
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

        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        private sealed class XSObjectListIterator : ListIterator
        {
            private readonly XSObjectListImpl outer;

            private int index;

            public XSObjectListIterator(XSObjectListImpl outer, int index)
            {
                this.outer = outer;
                this.index = index;
            }

            public bool HasNext()
            {
                return (index < outer.fLength);
            }

            public object Next()
            {
                if (index < outer.fLength) {
                    return outer.fArray[index++];
                }
                throw new InvalidOperationException();
            }

            public bool HasPrevious()
            {
                return (index > 0);
            }

            public object Previous()
            {
                if (index > 0) {
                    return outer.fArray[--index];
                }
                throw new InvalidOperationException();
            }

            public int NextIndex()
            {
                return index;
            }

            public int PreviousIndex()
            {
                return index - 1;
            }

            public void Remove()
            {
                throw new NotSupportedException();
            }

            public void Set(object o)
            {
                throw new NotSupportedException();
            }

            public void Add(object o)
            {
                throw new NotSupportedException();
            }
        }
    }
}
