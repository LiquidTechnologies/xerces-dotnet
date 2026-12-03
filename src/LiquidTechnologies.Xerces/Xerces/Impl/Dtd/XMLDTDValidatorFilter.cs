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
// (org/apache/xerces/impl/dtd/XMLDTDValidatorFilter.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    /// <summary>
    /// Defines a DTD Validator filter to allow
    /// components to query the DTD validator.
    /// </summary>
    public interface XMLDTDValidatorFilter : XMLDocumentFilter
    {
        /// <summary>Returns true if the validator has a DTD grammar</summary>
        /// <returns>true if the validator has a DTD grammar</returns>
        bool HasGrammar();

        /// <summary>Return true if validator must validate the document</summary>
        /// <returns>true if validator must validate the document</returns>
        bool Validate();
    }
}
