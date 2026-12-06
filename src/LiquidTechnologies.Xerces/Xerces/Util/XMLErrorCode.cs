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
// (org/apache/xerces/util/XMLErrorCode.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// A structure that represents an error code, characterized by
    /// a domain and a message key.
    /// </summary>
    public sealed class XMLErrorCode // PORT: public in C#: a wider member signature uses it (Java: narrower access).
    {
        //
        // Data
        //
        /// <summary>error domain *</summary>
        private string fDomain;

        /// <summary>message key *</summary>
        private string fKey;

        /// <summary>Constructs an XMLErrorCode with the given domain and key.</summary>
        /// <param name="domain">The error domain.</param>
        /// <param name="key">The key of the error message.</param>
        public XMLErrorCode(string domain, string key)
        {
            fDomain = domain;
            fKey = key;
        }

        /// <summary>Convenience method to set the values of an XMLErrorCode.</summary>
        /// <param name="domain">The error domain.</param>
        /// <param name="key">The key of the error message.</param>
        public void SetValues(string domain, string key)
        {
            fDomain = domain;
            fKey = key;
        }

        /// <summary>Indicates whether some other object is equal to this XMLErrorCode.</summary>
        /// <param name="obj">the object with which to compare.</param>
        public override bool Equals(object obj)
        {
            if (!(obj is XMLErrorCode))
                return false;
            XMLErrorCode err = (XMLErrorCode) obj;
            return (fDomain.Equals(err.fDomain, StringComparison.Ordinal) && fKey.Equals(err.fKey, StringComparison.Ordinal));
        }

        /// <summary>Returns a hash code value for this XMLErrorCode.</summary>
        /// <returns>a hash code value for this XMLErrorCode.</returns>
        public override int GetHashCode()
        {
            return fDomain.JavaHashCode() + fKey.JavaHashCode();
        }
    }
}
