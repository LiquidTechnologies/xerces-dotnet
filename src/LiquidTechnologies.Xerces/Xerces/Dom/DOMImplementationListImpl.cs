/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 * 
 * http://www.apache.org/licenses/LICENSE-2.0
 * 
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/dom/DOMImplementationListImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>This class implements the DOM Level 3 Core interface DOMImplementationList.</summary>
    public class DOMImplementationListImpl : DOMImplementationList
    {
        // A collection of DOMImplementations
        private readonly List<DOMImplementation> fImplementations;

        /// <summary>Construct an empty list of DOMImplementations</summary>
        public DOMImplementationListImpl()
        {
            fImplementations = new();
        }

        /// <summary>Construct from a list of DOMImplementation (shared, as in Java).</summary>
        public DOMImplementationListImpl(List<DOMImplementation> @params)
        {
            fImplementations = @params;
        }

        /// <summary>Construct from a raw ArrayList or Vector of DOMImplementation.</summary>
        /// <remarks>PORT: Java's (ArrayList) and (Vector) constructors both take a raw list; Vector maps
        /// to ArrayList, so one constructor copies the raw list into the typed list.</remarks>
        public DOMImplementationListImpl(IList @params)
        {
            fImplementations = new List<DOMImplementation>();
            foreach (object o in @params) {
                fImplementations.Add((DOMImplementation) o);
            }
        }

        /// <summary>Returns the indexth item in the collection.</summary>
        /// <param name="index">the index of the DOMImplementation from the list to return</param>
        public virtual DOMImplementation Item(int index)
        {
            int length = Length;
            if (index >= 0 && index < length) {
                return fImplementations[index];
            }
            return null;
        }

        /// <summary>Returns the number of DOMImplementations in the list.</summary>
        /// <returns>An integer indicating the number of DOMImplementations.</returns>
        public virtual int Length
        {
            get
            {
                return fImplementations.Count;
            }
        }
    }
}
