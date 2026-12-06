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
// (org/apache/xerces/xs/XSWildcard.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>This interface represents the Wildcard schema component.</summary>
    public interface XSWildcard : XSTerm
    {
        /// <summary>Namespace constraint: A constraint type: any, not, list.</summary>
        short ConstraintType { get; }

        /// <summary>
        /// Namespace constraint: For <c>constraintType</c>
        /// <c>NSCONSTRAINT_LIST</c>, the list contains allowed namespaces.
        /// For <c>constraintType</c> <c>NSCONSTRAINT_NOT</c>, the
        /// list contains disallowed namespaces. For <c>constraintType</c>
        /// <c>NSCONSTRAINT_ANY</c>, the <c>StringList</c> is empty.
        /// </summary>
        StringList NsConstraintList { get; }

        /// <summary>
        /// [process contents]: one of skip, lax or strict. Valid constants values
        /// are: <c>PC_LAX</c>, <c>PC_SKIP</c> and
        /// <c>PC_STRICT</c>.
        /// </summary>
        short ProcessContents { get; }

        /// <summary>
        /// An annotation if it exists, otherwise <c>null</c>. If not null
        /// then the first [annotation] from the sequence of annotations.
        /// </summary>
        XSAnnotation Annotation { get; }

        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c>.</summary>
        XSObjectList Annotations { get; }
    }

    /// <summary>Constants of <see cref="XSWildcard"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XSWildcardConstants
    {
        // Namespace Constraint
        /// <summary>Namespace Constraint: any namespace is allowed.</summary>
        public const short NSCONSTRAINT_ANY = 1;

        /// <summary>Namespace Constraint: namespaces in the list are not allowed.</summary>
        public const short NSCONSTRAINT_NOT = 2;

        /// <summary>Namespace Constraint: namespaces in the list are allowed.</summary>
        public const short NSCONSTRAINT_LIST = 3;

        // Process contents
        /// <summary>
        /// There must be a top-level declaration for the item available, or the
        /// item must have an xsi:type, and the item must be valid as appropriate.
        /// </summary>
        public const short PC_STRICT = 1;

        /// <summary>No constraints at all: the item must simply be well-formed XML.</summary>
        public const short PC_SKIP = 2;

        /// <summary>
        /// If the item, or any items among its [children] is an element
        /// information item, has a uniquely determined declaration available, it
        /// must be valid with respect to that definition, that is, validate
        /// where you can and do not worry when you cannot.
        /// </summary>
        public const short PC_LAX = 3;
    }
}
