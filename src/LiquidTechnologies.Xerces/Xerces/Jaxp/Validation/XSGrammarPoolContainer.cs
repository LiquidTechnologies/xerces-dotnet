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
// (org/apache/xerces/jaxp/validation/XSGrammarPoolContainer.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xni.Grammars;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary>A container for grammar pools which only contain schema grammars.</summary>
    public interface XSGrammarPoolContainer
    {
        /// <summary>Returns the grammar pool contained inside the container.</summary>
        /// <returns>the grammar pool contained inside the container</returns>
        XMLGrammarPool GrammarPool { get; }

        /// <summary>
        /// Returns whether the schema components contained in this object
        /// can be considered to be a fully composed schema and should be
        /// used to the exclusion of other schema components which may be
        /// present elsewhere.
        /// </summary>
        /// <returns>
        /// whether the schema components contained in this object
        /// can be considered to be a fully composed schema
        /// </returns>
        bool IsFullyComposed { get; }

        /// <summary>
        /// Returns the initial value of a feature for validators created
        /// using this grammar pool container or null if the validators
        /// should use the default value.
        /// </summary>
        bool? GetFeature(string featureId);

        /// <summary>
        /// Returns the version of the schema components contained in this
        /// object.
        /// </summary>
        /// <returns>
        /// the version of the schema components contained in this
        /// object
        /// </returns>
        string XMLSchemaVersion { get; }
    }
}
