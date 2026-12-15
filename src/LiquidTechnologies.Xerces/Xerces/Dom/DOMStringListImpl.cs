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
// (org/apache/xerces/dom/DOMStringListImpl.java, commit 12a1d295).

using System;
using System.Collections;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// DOM Level 3
    ///
    /// This class implements the DOM Level 3 Core interface DOMStringList.
    /// </summary>
    public class DOMStringListImpl : DOMStringList
    {
        // A collection of DOMString values
        private readonly List<string> fStrings;

        /// <summary>Construct an empty list of DOMStringListImpl</summary>
        public DOMStringListImpl()
        {
            fStrings = new();
        }

        /// <summary>Construct from a list of String values (shared, as in Java).</summary>
        public DOMStringListImpl(List<string> @params)
        {
            fStrings = @params;
        }

        /// <summary>Construct from a raw ArrayList or Vector of String values.</summary>
        /// <remarks>PORT: Java's (ArrayList) and (Vector) constructors both take a raw list; Vector maps
        /// to ArrayList, so one constructor copies the raw list into the typed list.</remarks>
        public DOMStringListImpl(IList @params)
        {
            fStrings = new List<string>();
            foreach (object o in @params) {
                fStrings.Add((string) o);
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.DOMStringList.Item"/>
        public virtual string Item(int index)
        {
            int length = Length;
            if (index >= 0 && index < length) {
                return (string) fStrings[index];
            }
            return null;
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.DOMStringList.Length"/>
        public virtual int Length
        {
            get
            {
                return fStrings.Count;
            }
        }

        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.DOMStringList.Contains"/>
        public virtual bool Contains(string param)
        {
            return fStrings.Contains(param);
        }

        /// <summary>
        /// DOM Internal:
        /// Add a <c>DOMString</c> to the list.
        /// </summary>
        /// <param name="param">A string to add to the list</param>
        public virtual void Add(string param)
        {
            fStrings.Add(param);
        }
    }
}
