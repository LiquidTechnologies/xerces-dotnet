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
// (org/apache/xerces/impl/validation/ConfigurableValidationState.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Validation
{
    /// <summary>
    /// An extension of ValidationState which can be configured to turn
    /// off checking for ID/IDREF errors and unparsed entity errors.
    /// </summary>
    public class ConfigurableValidationState : ValidationState
    {
        /// <summary>Whether to check for ID/IDREF errors</summary>
        protected internal bool fIdIdrefChecking;

        /// <summary>Whether to check for unparsed entity errors</summary>
        private bool fUnparsedEntityChecking;

        /// <summary>
        /// Creates a new ConfigurableValidationState.
        /// By default, error checking for both ID/IDREFs
        /// and unparsed entities are turned on.
        /// </summary>
        public ConfigurableValidationState() : base()
        {

            fIdIdrefChecking = true;
            fUnparsedEntityChecking = true;
        }

        /// <summary>Turns checking for ID/IDREF errors on and off.</summary>
        /// <param name="setting">
        /// true to turn on error checking,
        ///                 false to turn off error checking
        /// </param>
        public void SetIdIdrefChecking(bool setting)
        {
            fIdIdrefChecking = setting;
        }

        /// <summary>Turns checking for unparsed entity errors on and off.</summary>
        /// <param name="setting">
        /// true to turn on error checking,
        ///                 false to turn off error checking
        /// </param>
        public void SetUnparsedEntityChecking(bool setting)
        {
            fUnparsedEntityChecking = setting;
        }

        /// <summary>Checks if all IDREFs have a corresponding ID.</summary>
        /// <returns>
        /// null, if ID/IDREF checking is turned off
        ///         otherwise, returns the value of the super implementation
        /// </returns>
        public sealed override Iterator CheckIDRefID()
        {
            return (fIdIdrefChecking) ? base.CheckIDRefID() : null;
        }

        /// <summary>Checks if an ID has already been declared.</summary>
        /// <returns>
        /// false, if ID/IDREF checking is turned off
        ///         otherwise, returns the value of the super implementation
        /// </returns>
        public override bool IsIdDeclared(string name)
        {
            return (fIdIdrefChecking) ? base.IsIdDeclared(name) : false;
        }

        /// <summary>Checks if an entity is declared.</summary>
        /// <returns>
        /// true, if unparsed entity checking is turned off
        ///         otherwise, returns the value of the super implementation
        /// </returns>
        public sealed override bool IsEntityDeclared(string name)
        {
            return (fUnparsedEntityChecking) ? base.IsEntityDeclared(name) : true;
        }

        /// <summary>Checks if an entity is unparsed.</summary>
        /// <returns>
        /// true, if unparsed entity checking is turned off
        ///         otherwise, returns the value of the super implementation
        /// </returns>
        public sealed override bool IsEntityUnparsed(string name)
        {
            return (fUnparsedEntityChecking) ? base.IsEntityUnparsed(name) : true;
        }

        /// <summary>Adds the ID, if ID/IDREF checking is enabled.</summary>
        /// <param name="name">the ID to add</param>
        public override void AddId(string name)
        {
            if (fIdIdrefChecking) {
                base.AddId(name);
            }
        }

        /// <summary>Adds the IDREF, if ID/IDREF checking is enabled.</summary>
        /// <param name="name">the IDREF to add</param>
        public sealed override void AddIdRef(string name)
        {
            if (fIdIdrefChecking) {
                base.AddIdRef(name);
            }
        }
    }
}
