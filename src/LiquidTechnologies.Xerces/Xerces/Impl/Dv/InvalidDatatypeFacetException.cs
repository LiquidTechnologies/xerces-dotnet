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
// (org/apache/xerces/impl/dv/InvalidDatatypeFacetException.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl.Dv
{
    /// <summary>
    /// Datatype exception for invalid facet. This exception is only used by
    /// schema datatypes.
    /// </summary>
    public class InvalidDatatypeFacetException : DatatypeException
    {
        /// <summary>
        /// Create a new datatype exception by providing an error code and a list
        /// of error message substitution arguments.
        /// </summary>
        /// <param name="key">error code</param>
        /// <param name="args">error arguments</param>
        public InvalidDatatypeFacetException(string key, object[] args) : base(key, args)
        {
        }
    }
}
