/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// $Id: Schema.java 446598 2006-09-15 12:55:40Z jeremias $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/validation/Schema.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation
{
    /// <summary>
    /// Immutable in-memory representation of grammar.
    ///
    ///
    /// This object represents a set of constraints that can be checked/
    /// enforced against an XML document.
    ///
    ///
    /// A <see cref="Schema"/> object is thread safe and applications are
    /// encouraged to share it across many parsers in many threads.
    ///
    ///
    /// A <see cref="Schema"/> object is immutable in the sense that it shouldn't
    /// change the set of constraints once it is created. In other words,
    /// if an application validates the same document twice against the same
    /// <see cref="Schema"/>, it must always produce the same result.
    ///
    ///
    /// A <see cref="Schema"/> object is usually created from <see cref="SchemaFactory"/>.
    ///
    ///
    /// Two kinds of validators can be created from a <see cref="Schema"/> object.
    /// One is <see cref="Validator"/>, which provides highly-level validation
    /// operations that cover typical use cases. The other is
    /// <see cref="ValidatorHandler"/>, which works on top of SAX for better
    /// modularity.
    ///
    ///
    /// This specification does not refine
    /// the <see cref="object.Equals"/> method.
    /// In other words, if you parse the same schema twice, you may
    /// still get <c>!schemaA.equals(schemaB)</c>.
    /// </summary>
    public abstract class Schema
    {
        /// <summary>
        /// Constructor for the derived class.
        ///
        ///
        /// The constructor does nothing.
        /// </summary>
        protected internal Schema()
        {
        }

        /// <summary>
        /// Creates a new <see cref="Validator"/> for this <see cref="Schema"/>.
        ///
        ///
        /// A validator enforces/checks the set of constraints this object
        /// represents.
        /// </summary>
        /// <returns>Always return a non-null valid object.</returns>
        public abstract Validator NewValidator();

        /// <summary>Creates a new <see cref="ValidatorHandler"/> for this <see cref="Schema"/>.</summary>
        /// <returns>Always return a non-null valid object.</returns>
        public abstract ValidatorHandler NewValidatorHandler();
    }
}
