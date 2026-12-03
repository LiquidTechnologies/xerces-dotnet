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
// (org/apache/xerces/xs/datatypes/XSDecimal.java, commit d1046958).

using System;
using System.Numerics;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Xs.Datatypes
{
    /// <summary>Interface to expose the value of 'decimal' and related datatypes.</summary>
    public interface XSDecimal
    {
        /// <summary>Returns the <c>BigDecimal</c> representation of this object.</summary>
        /// <returns>the <c>BigDecimal</c> representation of this object</returns>
        BigDecimal BigDecimal { get; }

        /// <summary>Returns the <c>BigInteger</c> representation of this object.</summary>
        /// <returns>the <c>BigInteger</c> representation of this object</returns>
        /// <exception cref="FormatException">if the value cannot be represented as a <c>BigInteger</c></exception>
        BigInteger BigInteger { get; }

        /// <summary>Returns the long value representation of this object.</summary>
        /// <returns>the long value representation of this object</returns>
        /// <exception cref="FormatException">if the value cannot be represented as a <c>long</c></exception>
        long Long { get; }

        /// <summary>Returns the int value representation of this object.</summary>
        /// <returns>the int value representation of this object</returns>
        /// <exception cref="FormatException">if the value cannot be represented as a <c>int</c></exception>
        int Int { get; }

        /// <summary>Returns the short value representation of this object.</summary>
        /// <returns>the short value representation of this object</returns>
        /// <exception cref="FormatException">if the value cannot be represented as a <c>short</c></exception>
        short Short { get; }

        /// <summary>Returns the byte value representation of this object.</summary>
        /// <returns>the byte value representation of this object</returns>
        /// <exception cref="FormatException">if the value cannot be represented as a <c>byte</c></exception>
        sbyte Byte { get; }
    }
}
