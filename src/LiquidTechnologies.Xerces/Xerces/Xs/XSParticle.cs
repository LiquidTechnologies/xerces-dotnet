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
// (org/apache/xerces/xs/XSParticle.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>This interface represents the Particle schema component.</summary>
    public interface XSParticle : XSObject
    {
        /// <summary>[min occurs]: determines the minimum number of terms that can occur.</summary>
        int MinOccurs { get; }

        /// <summary>
        /// [max occurs]: determines the maximum number of terms that can occur.
        /// To query for the value of unbounded use
        /// <c>maxOccursUnbounded</c>. When the value of
        /// <c>maxOccursUnbounded</c> is <c>true</c>, the value of
        /// <c>maxOccurs</c> is unspecified.
        /// </summary>
        int MaxOccurs { get; }

        /// <summary>[max occurs]: whether the maxOccurs value is unbounded.</summary>
        bool MaxOccursUnbounded { get; }

        /// <summary>[term]: one of a model group, a wildcard, or an element declaration.</summary>
        XSTerm Term { get; }

        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c>.</summary>
        XSObjectList Annotations { get; }
    }
}
