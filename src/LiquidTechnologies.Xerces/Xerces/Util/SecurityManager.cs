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
// (org/apache/xerces/util/SecurityManager.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// This class is a container for parser settings that relate to
    /// security, or more specifically, it is intended to be used to prevent denial-of-service
    /// attacks from being launched against a system running Xerces.
    /// Any component that is aware of a denial-of-service attack that can arise
    /// from its processing of a certain kind of document may query its Component Manager
    /// for the property (http://apache.org/xml/properties/security-manager)
    /// whose value will be an instance of this class.
    /// If no value has been set for the property, the component should proceed in the "usual" (spec-compliant)
    /// manner.  If a value has been set, then it must be the case that the component in
    /// question needs to know what method of this class to query.  This class
    /// will provide defaults for all known security issues, but will also provide
    /// setters so that those values can be tailored by applications that care.
    /// </summary>
    public sealed class SecurityManager
    {
        //
        // Constants
        //
        /// <summary>Default value for entity expansion limit. *</summary>
        private const int DEFAULT_ENTITY_EXPANSION_LIMIT = 100000;

        /// <summary>Default value of number of nodes created. *</summary>
        private const int DEFAULT_MAX_OCCUR_NODE_LIMIT = 3000;

        //
        // Data
        //
        /// <summary>Entity expansion limit. *</summary>
        private int entityExpansionLimit;

        /// <summary>W3C XML Schema maxOccurs limit. *</summary>
        private int maxOccurLimit;

        /// <summary>
        /// Default constructor.  Establishes default values
        /// for known security vulnerabilities.
        /// </summary>
        public SecurityManager()
        {
            entityExpansionLimit = DEFAULT_ENTITY_EXPANSION_LIMIT;
            maxOccurLimit = DEFAULT_MAX_OCCUR_NODE_LIMIT ;
        }

        /// <summary>
        /// Returns the number of entity expansions
        /// that the parser permits in a document.
        /// </summary>
        /// <returns>
        /// the number of entity expansions
        /// permitted in a document
        /// </returns>
        public int EntityExpansionLimit
        {
            get
            {
                return entityExpansionLimit;
            }
            // <summary>
            // Sets the number of entity expansions that the
            // parser should permit in a document.
            // </summary>
            // <param name="limit">
            // the number of entity expansions
            // permitted in a document
            // </param>
            set
            {
                entityExpansionLimit = value;
            }
        }

        /// <summary>
        /// Returns the limit of the number of content model nodes
        /// that may be created when building a grammar for a W3C
        /// XML Schema that contains maxOccurs attributes with values
        /// other than "unbounded".
        /// </summary>
        /// <returns>
        /// the maximum value for maxOccurs other
        /// than "unbounded"
        /// </returns>
        public int MaxOccurNodeLimit
        {
            get
            {
                return maxOccurLimit;
            }
            // <summary>
            // Sets the limit of the number of content model nodes
            // that may be created when building a grammar for a W3C
            // XML Schema that contains maxOccurs attributes with values
            // other than "unbounded".
            // </summary>
            // <param name="limit">
            // the maximum value for maxOccurs other
            // than "unbounded"
            // </param>
            set
            {
                maxOccurLimit = value;
            }
        }
    }
}
