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
// (org/apache/xerces/xs/XSNotationDeclaration.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>This interface represents the Notation Declaration schema component.</summary>
    public interface XSNotationDeclaration : XSObject
    {
        /// <summary>
        /// The URI reference representing the system identifier for the notation
        /// declaration, if present, <c>null</c> otherwise.
        /// </summary>
        string SystemId { get; }

        /// <summary>
        /// The string representing the public identifier for this notation
        /// declaration, if present; <c>null</c> otherwise.
        /// </summary>
        string PublicId { get; }

        /// <summary>
        /// An annotation if it exists, otherwise <c>null</c>. If not null
        /// then the first [annotation] from the sequence of annotations.
        /// </summary>
        XSAnnotation Annotation { get; }

        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c>.</summary>
        XSObjectList Annotations { get; }
    }
}
