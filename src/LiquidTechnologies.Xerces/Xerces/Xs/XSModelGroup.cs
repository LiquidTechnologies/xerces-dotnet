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
// (org/apache/xerces/xs/XSModelGroup.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>This interface represents the Model Group schema component.</summary>
    public interface XSModelGroup : XSTerm
    {
        /// <summary>
        /// [compositor]: one of all, choice or sequence. The valid constant values
        /// are:
        /// <c>COMPOSITOR_SEQUENCE, COMPOSITOR_CHOICE, COMPOSITOR_ALL</c>.
        /// </summary>
        short Compositor { get; }

        /// <summary>
        /// A list of [particles] if it exists, otherwise an empty
        /// <c>XSObjectList</c>.
        /// </summary>
        XSObjectList Particles { get; }

        /// <summary>
        /// An annotation if it exists, otherwise <c>null</c>. If not null
        /// then the first [annotation] from the sequence of annotations.
        /// </summary>
        XSAnnotation Annotation { get; }

        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c>.</summary>
        XSObjectList Annotations { get; }
    }

    /// <summary>Constants of <see cref="XSModelGroup"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XSModelGroupConstants
    {
        // Content model compositors
        /// <summary>This constant value signifies a sequence operator.</summary>
        public const short COMPOSITOR_SEQUENCE = 1;

        /// <summary>This constant value signifies a choice operator.</summary>
        public const short COMPOSITOR_CHOICE = 2;

        /// <summary>
        /// This content model represents a simplified version of the SGML
        /// &amp;-Connector and is limited to the top-level of any content model.
        /// No element in the all content model may appear more than once.
        /// </summary>
        public const short COMPOSITOR_ALL = 3;
    }
}
