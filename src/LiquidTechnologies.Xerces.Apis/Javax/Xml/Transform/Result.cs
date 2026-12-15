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

//  $Id: Result.java 446598 2006-09-15 12:55:40Z jeremias $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/Result.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform
{
    /// <summary>
    /// An object that implements this interface contains the information
    /// needed to build a transformation result tree.
    /// </summary>
    public interface Result
    {
        /// <summary>Get the system identifier that was set with setSystemId.</summary>
        /// <returns>
        /// The system identifier that was set with setSystemId,
        /// or null if setSystemId was not called.
        /// </returns>
        string? SystemId { get; set; }
    }

    /// <summary>Constants of <see cref="Result"/> (Java interface constants; see PortingConventions §3.2).</summary>
    public static class ResultConstants
    {
        /// <summary>
        /// The name of the processing instruction that is sent if the
        /// result tree disables output escaping.
        ///
        /// Normally, result tree serialization escapes & and < (and
        /// possibly other characters) when outputting text nodes.
        /// This ensures that the output is well-formed XML. However,
        /// it is sometimes convenient to be able to produce output that is
        /// almost, but not quite well-formed XML; for example,
        /// the output may include ill-formed sections that will
        /// be transformed into well-formed XML by a subsequent non-XML aware
        /// process. If a processing instruction is sent with this name,
        /// serialization should be output without any escaping. 
        ///
        /// Result DOM trees may also have PI_DISABLE_OUTPUT_ESCAPING and
        /// PI_ENABLE_OUTPUT_ESCAPING inserted into the tree.
        /// </summary>
        public const string PI_DISABLE_OUTPUT_ESCAPING = "javax.xml.transform.disable-output-escaping";

        /// <summary>
        /// The name of the processing instruction that is sent
        /// if the result tree enables output escaping at some point after having
        /// received a PI_DISABLE_OUTPUT_ESCAPING processing instruction.
        /// </summary>
        public const string PI_ENABLE_OUTPUT_ESCAPING = "javax.xml.transform.enable-output-escaping";
    }
}
