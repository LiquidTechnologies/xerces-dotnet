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
// (org/apache/xerces/impl/xs/models/XSCMRepeatingLeaf.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl.Xs.Models
{
    /// <summary>A compound content model leaf node which carries occurence information.</summary>
    public sealed class XSCMRepeatingLeaf : XSCMLeaf
    {
        private readonly int fMinOccurs;

        private readonly int fMaxOccurs;

        public XSCMRepeatingLeaf(int type, object leaf, int minOccurs, int maxOccurs, int id, int position) : base(type, leaf, id, position)
        {

            fMinOccurs = minOccurs;
            fMaxOccurs = maxOccurs;
        }

        internal int MinOccurs
        {
            get
            {
                return fMinOccurs;
            }
        }

        internal int MaxOccurs
        {
            get
            {
                return fMaxOccurs;
            }
        }
    }
}
