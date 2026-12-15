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

// $Id: TransformerConfigurationException.java 569994 2007-08-27 04:28:57Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/TransformerConfigurationException.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform
{
    /// <summary>Indicates a serious configuration error.</summary>
    public class TransformerConfigurationException : TransformerException
    {
        /// <summary>
        /// Create a new <c>TransformerConfigurationException</c> with no
        /// detail message.
        /// </summary>
        public TransformerConfigurationException() : base("Configuration Error")
        {
        }

        /// <summary>
        /// Create a new <c>TransformerConfigurationException</c> with
        /// the <c>String </c> specified as an error message.
        /// </summary>
        /// <param name="msg">The error message for the exception.</param>
        public TransformerConfigurationException(string? msg) : base(msg)
        {
        }

        /// <summary>
        /// Create a new <c>TransformerConfigurationException</c> with a
        /// given <c>Exception</c> base cause of the error.
        /// </summary>
        /// <param name="e">
        /// The exception to be encapsulated in a
        /// TransformerConfigurationException.
        /// </param>
        public TransformerConfigurationException(Exception e) : base(e)
        {
        }

        /// <summary>
        /// Create a new <c>TransformerConfigurationException</c> with the
        /// given <c>Exception</c> base cause and detail message.
        /// </summary>
        /// <param name="e">
        /// The exception to be encapsulated in a
        ///      TransformerConfigurationException
        /// </param>
        /// <param name="msg">The detail message.</param>
        public TransformerConfigurationException(string? msg, Exception e) : base(msg, e)
        {
        }

        /// <summary>
        /// Create a new TransformerConfigurationException from a message and a Locator.
        ///
        /// This constructor is especially useful when an application is
        /// creating its own exception from within a DocumentHandler
        /// callback.
        /// </summary>
        /// <param name="message">The error or warning message.</param>
        /// <param name="locator">The locator object for the error or warning.</param>
        public TransformerConfigurationException(string? message, SourceLocator? locator) : base(message, locator)
        {
        }

        /// <summary>Wrap an existing exception in a TransformerConfigurationException.</summary>
        /// <param name="message">
        /// The error or warning message, or null to
        ///                use the message from the embedded exception.
        /// </param>
        /// <param name="locator">The locator object for the error or warning.</param>
        /// <param name="e">Any exception.</param>
        public TransformerConfigurationException(string? message, SourceLocator? locator, Exception? e) : base(message, locator, e)
        {
        }
    }
}
