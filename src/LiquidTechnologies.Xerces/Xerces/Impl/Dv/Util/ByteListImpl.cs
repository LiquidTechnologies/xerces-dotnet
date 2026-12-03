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
// (org/apache/xerces/impl/dv/util/ByteListImpl.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;
using LiquidTechnologies.Xerces.Xs.Datatypes;

namespace LiquidTechnologies.Xerces.Impl.Dv.Util
{
    /// <summary>Implementation of <c>org.apache.xerces.xs.datatypes.ByteList</c>.</summary>
    public class ByteListImpl : AbstractList, ByteList
    {
        // actually data stored in a byte array
        protected internal readonly sbyte[] data;

        // canonical representation of the data
        protected internal string canonical;

        public ByteListImpl(sbyte[] data)
        {
            this.data = data;
        }

        /// <summary>
        /// The number of <c>byte</c>s in the list. The range of
        /// valid child object indices is 0 to <c>length-1</c> inclusive.
        /// </summary>
        public virtual int Length
        {
            get
            {
                return data.Length;
            }
        }

        /// <summary>
        /// Checks if the <c>byte</c> <c>item</c> is a
        /// member of this list.
        /// </summary>
        /// <param name="item">
        /// <c>byte</c> whose presence in this list
        ///   is to be tested.
        /// </param>
        /// <returns>
        /// True if this list contains the <c>byte</c>
        ///   <c>item</c>.
        /// </returns>
        public virtual bool Contains(sbyte item)
        {
            for (int i = 0; i < data.Length; ++i) {
                if (data[i] == item) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Returns the <c>index</c>th item in the collection. The index
        /// starts at 0.
        /// </summary>
        /// <param name="index">index into the collection.</param>
        /// <returns>
        /// The <c>byte</c> at the <c>index</c>th
        ///   position in the <c>ByteList</c>.
        /// </returns>
        /// <exception cref="XSException">
        /// INDEX_SIZE_ERR: if <c>index</c> is greater than or equal to the
        ///   number of objects in the list.
        /// </exception>
        public virtual sbyte Item(int index)
        {

            if(index < 0 || index > data.Length - 1) {
                throw new XSException(XSException.INDEX_SIZE_ERR, null);
            }
            return data[index];
        }

        /*
        * List methods
        */
        public override object Get(int index)
        {
            if (index >= 0 && index < data.Length) {
                return JavaByte.ValueOf(data[index]);
            }
            throw new ArgumentOutOfRangeException("Index: " + index);
        }

        public override int Size()
        {
            return Length;
        }

        public virtual sbyte[] ToByteArray()
        {
            sbyte[] ret = new sbyte[data.Length];
            Array.Copy(data, 0, ret, 0, data.Length);
            return ret;
        }
    }
}
