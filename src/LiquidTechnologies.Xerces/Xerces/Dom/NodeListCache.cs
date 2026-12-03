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
// (org/apache/xerces/dom/NodeListCache.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// This class is used, via a pool managed on CoreDocumentImpl, in ParentNode to
    /// improve performance of the NodeList accessors, getLength() and item(i).
    /// </summary>
    [Serializable]
    public class NodeListCache // PORT: public in C#: a wider member signature uses it (Java: narrower access).
    {
        /// <summary>Cached node list length.</summary>
        internal int fLength = -1;

        /// <summary>Last requested node index.</summary>
        internal int fChildIndex = -1;

        /// <summary>Last requested node.</summary>
        internal ChildNode fChild;

        /// <summary>Owner of this cache</summary>
        internal ParentNode fOwner;

        /// <summary>
        /// Pointer to the next object on the list,
        /// only meaningful when actully stored in the free list.
        /// </summary>
        internal NodeListCache next;

        internal NodeListCache(ParentNode owner)
        {
            fOwner = owner;
        }
    }
}
