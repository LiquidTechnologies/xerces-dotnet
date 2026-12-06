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
// (org/apache/xerces/xs/XSException.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>
    /// The XML Schema API operations only raise exceptions in "exceptional"
    /// circumstances, i.e., when an operation is impossible to perform (either
    /// for logical reasons, because data is lost, or because the implementation
    /// has become unstable).
    /// Implementations should raise other exceptions under other circumstances.
    /// Some languages and object systems do not support the concept of
    /// exceptions. For such systems, error conditions may be indicated using
    /// native error reporting mechanisms. For some bindings, for example,
    /// methods may return error codes similar to those listed in the
    /// corresponding method descriptions.
    ///
    /// </summary>
    public class XSException : Exception
    {
        public XSException(short code, string message) : base(message)
        {

            this.code = code;
        }

        public short code;

        // ExceptionCode
        /// <summary>
        /// If the implementation does not support the requested type of object or
        /// operation.
        /// </summary>
        public const short NOT_SUPPORTED_ERR = 1;

        /// <summary>If index or size is negative, or greater than the allowed value</summary>
        public const short INDEX_SIZE_ERR = 2;
    }
}
