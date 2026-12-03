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
// (org/apache/xerces/impl/dv/DatatypeValidator.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl.Dv
{
    /// <summary>
    /// The interface that a DTD datatype must implement. The implementation of this
    /// interface must be thread-safe.
    /// </summary>
    public interface DatatypeValidator
    {
        /// <summary>validate a given string against this DV</summary>
        /// <param name="content">the string value that needs to be validated</param>
        /// <param name="context">the validation context</param>
        void Validate(string content, ValidationContext context);
    }
}
