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
// (org/apache/xerces/xs/XSTypeAlternative.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>
    /// This interface represents the XML schema type alternative
    /// component. Type alternative component was first introduced
    /// in the XML schema structures 1.1 specification as a means
    /// of implementing conditional type assignment.
    /// </summary>
    public interface XSTypeAlternative : XSObject
    {
        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c>.</summary>
        XSObjectList Annotations { get; }

        /// <summary>[test]: a restricted XPath 2.0 expression or null.</summary>
        string TestStr { get; }

        /// <summary>[type definition]: a valid type definition component</summary>
        XSTypeDefinition TypeDefinition { get; }
    }
}
