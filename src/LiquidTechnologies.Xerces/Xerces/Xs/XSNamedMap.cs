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
// (org/apache/xerces/xs/XSNamedMap.java, commit d1046958).

using System;
using System.Collections;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>
    /// Objects implementing the <c>XSNamedMap</c> interface are used to
    /// represent immutable collections of XML Schema components that can be
    /// accessed by name. Note that <c>XSNamedMap</c> does not inherit from
    /// <c>XSObjectList</c>. The <c>XSObject</c>s in
    /// <c>XSNamedMap</c>s are not maintained in any particular order.
    /// </summary>
    public interface XSNamedMap : IDictionary
    {
        /// <summary>
        /// The number of <c>XSObjects</c> in the <c>XSObjectList</c>.
        /// The range of valid child object indices is 0 to <c>length-1</c>
        /// inclusive.
        /// </summary>
        int Length { get; }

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
        XSObject Item(int index);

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
        XSObject ItemByName(string @namespace, string localName);
    }
}
