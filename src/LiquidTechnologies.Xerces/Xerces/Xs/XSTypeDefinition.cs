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
// (org/apache/xerces/xs/XSTypeDefinition.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>This interface represents a complex or simple type definition.</summary>
    public interface XSTypeDefinition : XSObject
    {
        /// <summary>Return whether this type definition is a simple type or complex type.</summary>
        /// <returns>either <c>SIMPLE_TYPE</c> or <c>COMPLEX_TYPE</c></returns>
        /// <seealso cref="SIMPLE_TYPE"/>
        /// <seealso cref="COMPLEX_TYPE"/>
        short TypeCategory { get; }

        /// <summary>{base type definition}: either a simple type definition or a complex type definition.</summary>
        /// <returns>the base type definition</returns>
        XSTypeDefinition BaseType { get; }

        /// <summary>
        /// {final}. For a complex type definition it is a subset of {extension, restriction}.
        /// For a simple type definition it is a subset of {extension, list, restriction, union}.
        /// </summary>
        /// <param name="restriction">
        /// Extension, restriction, list, union constants
        ///   (defined in <c>XSConstants</c>)
        /// </param>
        /// <returns>true if <c>restriction</c> is in the final set, otherwise false</returns>
        /// <seealso cref="XSConstants"/>
        bool IsFinal(short restriction);

        /// <summary>
        /// For complex types the returned value is a bit-combination of the subset
        /// of {<c>DERIVATION_EXTENSION, DERIVATION_RESTRICTION</c>}
        /// corresponding to <c>final</c> set of this type or
        /// <c>DERIVATION_NONE</c>. For simple types the returned value is
        /// a bit-combination of the subset of {
        /// <c>DERIVATION_RESTRICTION, DERIVATION_EXTENSION, DERIVATION_UNION, DERIVATION_LIST</c>
        /// } corresponding to <c>final</c> set of this type or
        /// <c>DERIVATION_NONE</c>.
        /// </summary>
        /// <returns>
        /// a bit-combination representing a subset of
        /// {<c>DERIVATION_EXTENSION, DERIVATION_RESTRICTION</c>}, of a subset of
        /// {<c>DERIVATION_RESTRICTION, DERIVATION_EXTENSION, DERIVATION_UNION, DERIVATION_LIST</c>}
        /// or <c>DERIVATION_NONE</c>
        /// </returns>
        short Final { get; }

        /// <summary>Convenience attribute. A boolean that specifies if the type definition is anonymous.</summary>
        /// <returns>true if the type definition is anonymous</returns>
        bool Anonymous { get; }

        /// <summary>
        /// Convenience method which checks if this type is derived from the given
        /// <c>ancestorType</c>.
        /// </summary>
        /// <param name="ancestorType">An ancestor type definition</param>
        /// <param name="derivationMethod">
        /// A bit-combination representing a subset of {
        ///   <c>DERIVATION_RESTRICTION, DERIVATION_EXTENSION, DERIVATION_UNION, DERIVATION_LIST</c>
        ///   }
        /// </param>
        /// <returns>
        /// true if this type is derived from <c>ancestorType</c>
        ///   using only derivation methods from the <c>derivationMethod</c>
        /// </returns>
        bool DerivedFromType(XSTypeDefinition ancestorType, short derivationMethod);

        /// <summary>
        /// Convenience method which checks if this type is derived from the given
        /// ancestor type.
        /// </summary>
        /// <param name="namespace">an ancestor type namespace</param>
        /// <param name="name">an ancestor type name</param>
        /// <param name="derivationMethod">
        /// a bit-combination representing a subset of {
        ///   <c>DERIVATION_RESTRICTION, DERIVATION_EXTENSION, DERIVATION_UNION, DERIVATION_LIST</c>
        ///   }
        /// </param>
        /// <returns>
        /// true if this type is derived from <c>ancestorType</c>
        ///   using only derivation methods from the <c>derivationMethod</c>
        /// </returns>
        bool DerivedFrom(string @namespace, string name, short derivationMethod);
    }

    /// <summary>Constants of <see cref="XSTypeDefinition"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XSTypeDefinitionConstants
    {
        /// <summary>The object describes a complex type.</summary>
        public const short COMPLEX_TYPE = 15;

        /// <summary>The object describes a simple type.</summary>
        public const short SIMPLE_TYPE = 16;
    }
}
