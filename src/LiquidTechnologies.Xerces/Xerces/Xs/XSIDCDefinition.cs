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
// (org/apache/xerces/xs/XSIDCDefinition.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>
    /// This interface represents the Identity-constraint Definition schema
    /// component.
    /// </summary>
    public interface XSIDCDefinition : XSObject
    {
        /// <summary>[identity-constraint category]: one of key, keyref or unique.</summary>
        short Category { get; }

        /// <summary>[selector]: a restricted XPath 1.0 expression.</summary>
        string SelectorStr { get; }

        /// <summary>[fields]: a non-empty list of restricted  XPath 1.0 expressions.</summary>
        StringList FieldStrs { get; }

        /// <summary>
        /// [referenced key]: required if [identity-constraint category] is keyref,
        /// <c>null</c> otherwise. An identity-constraint definition with [
        /// identity-constraint category] equal to key or unique.
        /// </summary>
        XSIDCDefinition RefKey { get; }

        /// <summary>A sequence of [annotations] or an empty  <c>XSObjectList</c>.</summary>
        XSObjectList Annotations { get; }
    }

    /// <summary>Constants of <see cref="XSIDCDefinition"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XSIDCDefinitionConstants
    {
        // Identity Constraints
        /// <summary>
        /// See the definition of <c>key</c> in the identity-constraint
        /// category.
        /// </summary>
        public const short IC_KEY = 1;

        /// <summary>
        /// See the definition of <c>keyref</c> in the identity-constraint
        /// category.
        /// </summary>
        public const short IC_KEYREF = 2;

        /// <summary>
        /// See the definition of <c>unique</c> in the identity-constraint
        /// category.
        /// </summary>
        public const short IC_UNIQUE = 3;
    }
}
