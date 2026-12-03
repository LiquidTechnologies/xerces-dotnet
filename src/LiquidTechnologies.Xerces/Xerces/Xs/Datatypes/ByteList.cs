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
// (org/apache/xerces/xs/datatypes/ByteList.java, commit d1046958).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Xs.Datatypes
{
    /// <summary>The <c>ByteList</c> is an immutable, ordered collection of <c>byte</c>.</summary>
    public interface ByteList : IList
    {
        /// <summary>
        /// The number of <c>byte</c>s in the list. The range of
        /// valid child object indices is 0 to <c>length-1</c> inclusive.
        /// </summary>
        /// <returns>the number of <c>byte</c>s in the list</returns>
        int Length { get; }

        /// <summary>Checks if the <c>byte</c> <c>item</c> is a member of this list.</summary>
        /// <param name="item"><c>byte</c> whose presence in this list is to be tested</param>
        /// <returns>true if this list contains the <c>byte</c> <c>item</c></returns>
        bool Contains(sbyte item);

        /// <summary>
        /// Returns the <c>index</c>th item in the collection. The index
        /// starts at 0.
        /// </summary>
        /// <param name="index">the index into the collection</param>
        /// <returns>the <c>byte</c> at the <c>index</c>th position in the <c>ByteList</c></returns>
        /// <exception cref="XSException">
        /// INDEX_SIZE_ERR: if <c>index</c> is greater than or
        /// equal to the number of objects in the list or less than zero
        /// </exception>
        sbyte Item(int index);

        /// <summary>Construct and return a byte array for bytes contained in this list.</summary>
        /// <returns>a byte array for bytes contained in this list</returns>
        sbyte[] ToByteArray();
    }
}
