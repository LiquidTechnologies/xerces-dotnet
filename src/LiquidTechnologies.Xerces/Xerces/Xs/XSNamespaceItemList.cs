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
// (org/apache/xerces/xs/XSNamespaceItemList.java, commit 12a1d295).

using System;
using System.Collections;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>
    /// The <c>XSNamesaceItemList</c> interface provides the abstraction of
    /// an immutable ordered collection of <c>XSNamespaceItem</c>s, without
    /// defining or constraining how this collection is implemented.
    /// </summary>
    public interface XSNamespaceItemList : IList
    {
        /// <summary>
        /// The number of <c>XSNamespaceItem</c>s in the list. The range of
        /// valid child object indices is 0 to <c>length-1</c> inclusive.
        /// </summary>
        int Length { get; }

        /// <summary>
        /// Returns the <c>index</c>th item in the collection or
        /// <c>null</c> if <c>index</c> is greater than or equal to
        /// the number of objects in the list. The index starts at 0.
        /// </summary>
        /// <param name="index">index into the collection.</param>
        /// <returns>
        /// The <c>XSNamespaceItem</c> at the <c>index</c>th
        ///   position in the <c>XSNamespaceItemList</c>, or
        ///   <c>null</c> if the index specified is not valid.
        /// </returns>
        XSNamespaceItem Item(int index);
    }
}
