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
// (org/apache/xerces/impl/xs/assertion/XSAssert.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Assertion
{
    /// <summary>
    /// This interface represents the XML Schema 1.1 assertion component. Assertion
    /// components were first introduced in the XML Schema structures 1.1
    /// specification, as a means of constraining the existence and values of
    /// related elements and attributes.
    /// </summary>
    public interface XSAssert : XSObject
    {
        /// <summary>A sequence of [annotations] or an empty <c>XSObjectList</c></summary>
        XSObjectList Annotations { get; }

        /// <summary>[test]: an XPath 2.0 expression</summary>
        Test Test { get; }

        /// <summary>The type associated with the assertion</summary>
        XSTypeDefinition TypeDefinition { get; }
    }
}
