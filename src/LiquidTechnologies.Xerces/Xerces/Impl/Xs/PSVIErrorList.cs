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
// (org/apache/xerces/impl/xs/PSVIErrorList.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>StringList implementation for schema error codes and error messages.</summary>
    internal sealed class PSVIErrorList : AbstractList, StringList
    {
        private readonly string[] fArray;

        private readonly int fLength;

        private readonly int fOffset;

        public PSVIErrorList(string[] array, bool even)
        {
            fArray = array;
            fLength = (fArray.Length >> 1);
            fOffset = even ? 0 : 1;
        }

        public bool Contains(string item)
        {
            if (item == null) {
                for (int i = 0; i < fLength; ++i) {
                    if (fArray[(i << 1) + fOffset] == null) {
                        return true;
                    }
                }
            }
            else {
                for (int i = 0; i < fLength; ++i) {
                    if (item.Equals(fArray[(i << 1) + fOffset], StringComparison.Ordinal)) {
                        return true;
                    }
                }
            }
            return false;
        }

        public int Length
        {
            get
            {
                return fLength;
            }
        }

        public string Item(int index)
        {
            if (index < 0 || index >= fLength) {
                return null;
            }
            return fArray[(index << 1) + fOffset];
        }

        /*
        * List methods
        */
        public override object Get(int index)
        {
            if (index >= 0 && index < fLength) {
                return fArray[(index << 1) + fOffset];
            }
            throw new ArgumentOutOfRangeException("Index: " + index);
        }

        public override int Size()
        {
            return Length;
        }
    }
}
