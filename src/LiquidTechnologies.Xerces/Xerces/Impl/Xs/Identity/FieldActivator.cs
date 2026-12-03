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
// (org/apache/xerces/impl/xs/identity/FieldActivator.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl.Xs.Identity
{
    /// <summary>
    /// Interface for a field activator. The field activator is responsible
    /// for activating fields within a specific scope; the caller merely
    /// requests the fields to be activated.
    /// </summary>
    public interface FieldActivator
    {
        //
        // FieldActivator methods
        //
        /// <summary>
        /// Start the value scope for the specified identity constraint. This
        /// method is called when the selector matches in order to initialize
        /// the value store.
        /// </summary>
        /// <param name="identityConstraint">The identity constraint.</param>
        /// <param name="initialDepth">the depth at which the selector began matching</param>
        void StartValueScopeFor(IdentityConstraint identityConstraint, int initialDepth);

        /// <summary>
        /// Request to activate the specified field. This method returns the
        /// matcher for the field.
        /// </summary>
        /// <param name="field">The field to activate.</param>
        /// <param name="initialDepth">the 0-indexed depth in the instance document at which the Selector began to match.</param>
        XPathMatcher ActivateField(Field field, int initialDepth);

        /// <summary>Ends the value scope for the specified identity constraint.</summary>
        /// <param name="identityConstraint">The identity constraint.</param>
        /// <param name="initialDepth">the 0-indexed depth where the Selector began to match.</param>
        void EndValueScopeFor(IdentityConstraint identityConstraint, int initialDepth);
    }
}
