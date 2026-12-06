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
// (org/apache/xerces/xni/XNIException.java, commit 12a1d295).

using System;
using System.Runtime.CompilerServices;

namespace LiquidTechnologies.Xerces.Xni
{
    /// <summary>
    /// This exception is the base exception of all XNI exceptions. It
    /// can be constructed with an error message or used to wrap another
    /// exception object.
    ///
    /// <strong>Note:</strong> By extending the Java
    /// <c>RuntimeException</c>, XNI handlers and components are
    /// not required to catch XNI exceptions but may explicitly catch
    /// them, if so desired.
    ///
    /// </summary>
    public class XNIException : Exception
    {
        //
        // Data
        //
        /// <summary>The wrapped exception.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private Exception fException;

        //
        // Constructors
        //
        /// <summary>Constructs an XNI exception with a message.</summary>
        /// <param name="message">The exception message.</param>
        public XNIException(string message) : base(message)
        {
            fException = this;
        }

        // <init>(String)
        /// <summary>Constructs an XNI exception with a wrapped exception.</summary>
        /// <param name="exception">The wrapped exception.</param>
        public XNIException(Exception exception) : base(exception.Message, exception)
        {
            fException = this;

            fException = exception;
        }

        // <init>(Exception)
        /// <summary>Constructs an XNI exception with a message and wrapped exception.</summary>
        /// <param name="message">The exception message.</param>
        /// <param name="exception">The wrapped exception.</param>
        public XNIException(string message, Exception exception) : base(message, exception)
        {
            fException = this;

            fException = exception;
        }

        // <init>(Exception,String)
        
        //
        // Public methods
        //
        /// <summary>Returns the wrapped exception.</summary>
        /// <returns>the wrapped exception</returns>
        public virtual Exception Exception
        {
            get
            {
                return fException != this ? fException : null;
            }
        }

        // getException():Exception
        /// <summary>
        /// Initializes the cause of this <c>XNIException</c>.
        /// The value must be an instance of <c>Exception</c> or
        /// <c>null</c>.
        /// </summary>
        /// <param name="throwable">the cause</param>
        /// <returns>this exception</returns>
        /// <exception cref="InvalidOperationException">if a cause has already been set</exception>
        /// <exception cref="ArgumentException">if the cause is this exception</exception>
        /// <exception cref="InvalidCastException">if the cause is not assignable to <c>Exception</c></exception>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public virtual Exception InitCause(Exception throwable)
        {
            if (fException != this) {
                // TODO: Add error message.
                throw new InvalidOperationException();
            }
            if (throwable == this) {
                // TODO: Add error message.
                throw new ArgumentException();
            }
            fException = (Exception) throwable;
            return this;
        }

        // initCause(Throwable):Throwable
        /// <summary>Returns the cause of this <c>XNIException</c>.</summary>
        public virtual Exception Cause
        {
            get
            {
                return Exception;
            }
        }

        // getCause():Throwable
    }
}
