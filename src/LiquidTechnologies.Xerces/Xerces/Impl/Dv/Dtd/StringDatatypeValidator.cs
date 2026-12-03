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
// (org/apache/xerces/impl/dv/dtd/StringDatatypeValidator.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dv.Dtd
{
    /// <summary>
    /// StringValidator validates that XML content is a W3C string type.
    /// The string datatype represents character strings in XML. The
    /// value space of string is the set of finite-length sequences
    /// of characters (as defined in [XML 1.0 Recommendation
    /// (Second Edition)]) that match the Char production
    /// from [XML 1.0 Recommendation (Second Edition)].
    /// A character is an atomic unit of communication; it
    /// is not further specified except to note that every
    /// character has a corresponding Universal Code Set
    /// code point ([ISO 10646],[Unicode] and [Unicode3]),
    /// which is an integer.
    /// </summary>
    public class StringDatatypeValidator : DatatypeValidator
    {
        // construct a string datatype validator
        public StringDatatypeValidator()
        {
        }

        /// <summary>
        /// Checks that "content" string is valid string value.
        /// If invalid, a Datatype validation exception is thrown.
        /// </summary>
        /// <param name="content">the string value that needs to be validated</param>
        /// <param name="context">the validation context</param>
        /// <exception cref="InvalidDatatypeValueException">if the content is invalid according to the rules for the validators</exception>
        public virtual void Validate(string content, ValidationContext context)
        {
        }
    }
}
