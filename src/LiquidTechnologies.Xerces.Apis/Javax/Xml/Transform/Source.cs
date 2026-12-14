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

// $Id: Source.java 446598 2006-09-15 12:55:40Z jeremias $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/Source.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform
{
    /// <summary>
    /// An object that implements this interface contains the information
    /// needed to act as source input (XML source or transformation instructions).
    /// </summary>
    public interface Source
    {
        /// <summary>Get the system identifier that was set with setSystemId.</summary>
        /// <returns>
        /// The system identifier that was set with setSystemId, or null
        /// if setSystemId was not called.
        /// </returns>
        string? SystemId { get; set; }
    }
}
