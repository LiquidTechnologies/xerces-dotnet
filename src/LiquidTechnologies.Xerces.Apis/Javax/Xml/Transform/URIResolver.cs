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

// $Id: URIResolver.java 446598 2006-09-15 12:55:40Z jeremias $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/URIResolver.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform
{
    /// <summary>
    /// An object that implements this interface that can be called by the processor
    /// to turn a URI used in document(), xsl:import, or xsl:include into a Source object.
    /// </summary>
    public interface URIResolver
    {
        /// <summary>
        /// Called by the processor when it encounters
        /// an xsl:include, xsl:import, or document() function.
        /// </summary>
        /// <param name="href">An href attribute, which may be relative or absolute.</param>
        /// <param name="base">
        /// The base URI against which the first argument will be made
        /// absolute if the absolute URI is required.
        /// </param>
        /// <returns>
        /// A Source object, or null if the href cannot be resolved,
        /// and the processor should try to resolve the URI itself.
        /// </returns>
        /// <exception cref="TransformerException">
        /// if an error occurs when trying to
        /// resolve the URI.
        /// </exception>
        Source? Resolve(string href, string? @base);
    }
}
