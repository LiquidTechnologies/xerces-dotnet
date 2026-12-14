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

// $Id: DatatypeConfigurationException.java 569987 2007-08-27 04:08:46Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/datatype/DatatypeConfigurationException.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Datatype
{
    /// <summary>Indicates a serious configuration error.</summary>
    public class DatatypeConfigurationException : Exception
    {
        /// <summary>
        /// Create a new <c>DatatypeConfigurationException</c> with
        /// no specified detail message and cause.
        /// </summary>
        public DatatypeConfigurationException() : base()
        {
        }

        /// <summary>
        /// Create a new <c>DatatypeConfigurationException</c> with
        /// the specified detail message.
        /// </summary>
        /// <param name="message">The detail message.</param>
        public DatatypeConfigurationException(string? message) : base(message)
        {
        }

        /// <summary>
        /// Create a new <c>DatatypeConfigurationException</c> with
        /// the specified detail message and cause.
        /// </summary>
        /// <param name="message">The detail message.</param>
        /// <param name="cause">The cause.  A <c>null</c> value is permitted, and indicates that the cause is nonexistent or unknown.</param>
        public DatatypeConfigurationException(string? message, Exception? cause) : base(message, cause)
        {
        }

        /// <summary>
        /// Create a new <c>DatatypeConfigurationException</c> with
        /// the specified cause.
        /// </summary>
        /// <param name="cause">The cause.  A <c>null</c> value is permitted, and indicates that the cause is nonexistent or unknown.</param>
        public DatatypeConfigurationException(Exception? cause) : base(cause == null ? null : cause.ToString(), cause)
        {
        }
    }
}
