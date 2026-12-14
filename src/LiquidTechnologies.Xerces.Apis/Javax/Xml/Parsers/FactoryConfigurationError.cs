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

// $Id: FactoryConfigurationError.java 569980 2007-08-27 03:58:15Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/parsers/FactoryConfigurationError.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers
{
    /// <summary>
    /// Thrown when a problem with configuration with the Parser Factories
    /// exists. This error will typically be thrown when the class of a
    /// parser factory specified in the system properties cannot be found
    /// or instantiated.
    /// </summary>
    public class FactoryConfigurationError : Exception
    {
        /// <summary><c>Exception</c> that represents the error.</summary>
        private Exception? exception;

        /// <summary>
        /// Create a new <c>FactoryConfigurationError</c> with no
        /// detail message.
        /// </summary>
        public FactoryConfigurationError() : base()
        {
            this.ctorMessage = null;
            this.exception = null;
        }

        /// <summary>
        /// Create a new <c>FactoryConfigurationError</c> with
        /// the <c>String </c> specified as an error message.
        /// </summary>
        /// <param name="msg">The error message for the exception.</param>
        public FactoryConfigurationError(string? msg) : base(msg)
        {
            this.ctorMessage = msg;
            this.exception = null;
        }

        /// <summary>
        /// Create a new <c>FactoryConfigurationError</c> with a
        /// given <c>Exception</c> base cause of the error.
        /// </summary>
        /// <param name="e">
        /// The exception to be encapsulated in a
        /// FactoryConfigurationError.
        /// </param>
        public FactoryConfigurationError(Exception e) : base(e.ToString())
        {
            this.ctorMessage = e.ToString();
            this.exception = e;
        }

        /// <summary>
        /// Create a new <c>FactoryConfigurationError</c> with the
        /// given <c>Exception</c> base cause and detail message.
        /// </summary>
        /// <param name="e">
        /// The exception to be encapsulated in a
        /// FactoryConfigurationError
        /// </param>
        /// <param name="msg">The detail message.</param>
        public FactoryConfigurationError(Exception? e, string? msg) : base(msg)
        {
            this.ctorMessage = msg;
            this.exception = e;
        }

        /// <summary>
        /// Return the message (if any) for this error . If there is no
        /// message for the exception and there is an encapsulated
        /// exception then the message of that exception, if it exists will be
        /// returned. Else the name of the encapsulated exception will be
        /// returned.
        /// </summary>
        /// <returns>The error message.</returns>
        public override string? Message
        {
            get
            {
                string? message = ctorMessage;

                if (message == null && exception != null) {
                    return exception.Message;
                }

                return message;
            }
        }

        /// <summary>
        /// Return the actual exception (if any) that caused this exception to
        /// be raised.
        /// </summary>
        /// <returns>The encapsulated exception, or null if there is none.</returns>
        public virtual Exception? Exception
        {
            get
            {
                return exception;
            }
        }

        // PORT: the constructor's message (may be null, unlike .NET Exception.Message, which
        // never is); used where Java tests super.getMessage() for null.
        private readonly string? ctorMessage;
    }
}
