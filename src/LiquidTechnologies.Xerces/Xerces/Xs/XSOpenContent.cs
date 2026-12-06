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
// (org/apache/xerces/xs/XSOpenContent.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>This interface represents an openContent.</summary>
    public interface XSOpenContent : XSObject
    {
        /// <summary>A mode type: none, interleave, suffix.</summary>
        short ModeType { get; }

        /// <summary>A wildcard declaration</summary>
        XSWildcard Wildcard { get; }

        // TODO: do we have two different implementations (i.e. XSOenContentDecl and XSDefaultOpenContentDecl)
        //       and add that method only to XSDefaultOpenContentDecl
        /// <summary>
        /// A flag that indicates whether a default open content is applied
        /// when the content type of a complex type declaration is empty
        /// </summary>
        bool AppliesToEmpty();
    }

    /// <summary>Constants of <see cref="XSOpenContent"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class XSOpenContentConstants
    {
        /// <summary>Mode type</summary>
        public const short MODE_NONE = 0;

        public const short MODE_INTERLEAVE = 1;

        public const short MODE_SUFFIX = 2;
    }
}
