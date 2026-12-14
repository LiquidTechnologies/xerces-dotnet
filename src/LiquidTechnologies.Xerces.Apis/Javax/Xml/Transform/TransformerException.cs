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

// $Id: TransformerException.java 569994 2007-08-27 04:28:57Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/TransformerException.java, commit 12a1d295).

using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform
{
    /// <summary>
    /// This class specifies an exceptional condition that occurred
    /// during the transformation process.
    /// </summary>
    public class TransformerException : Exception
    {
        /// <summary>Field locator specifies where the error occurred</summary>
        internal SourceLocator? locator;

        /// <summary>
        /// Method getLocator retrieves an instance of a SourceLocator
        /// object that specifies where an error occurred.
        /// </summary>
        /// <returns>A SourceLocator object, or null if none was specified.</returns>
        public virtual SourceLocator? Locator
        {
            get
            {
                return locator;
            }
            // <summary>
            // Method setLocator sets an instance of a SourceLocator
            // object that specifies where an error occurred.
            // </summary>
            // <param name="location">A SourceLocator object, or null to clear the location.</param>
            set
            {
                locator = value;
            }
        }

        /// <summary>Field containedException specifies a wrapped exception.  May be null.</summary>
        internal Exception? containedException;

        /// <summary>This method retrieves an exception that this exception wraps.</summary>
        /// <returns>An Throwable object, or null.</returns>
        /// <seealso cref="Cause"/>
        public virtual Exception? Exception
        {
            get
            {
                return containedException;
            }
        }

        /// <summary>
        /// Returns the cause of this throwable or <c>null</c> if the
        /// cause is nonexistent or unknown.  (The cause is the throwable that
        /// caused this throwable to get thrown.)
        /// </summary>
        public virtual Exception? Cause
        {
            get
            {

                return ((containedException == this)
                        ? null
                        : containedException);
            }
        }

        /// <summary>
        /// Initializes the <i>cause</i> of this throwable to the specified value.
        /// (The cause is the throwable that caused this throwable to get thrown.)
        ///
        /// This method can be called at most once.  It is generally called from
        /// within the constructor, or immediately after creating the
        /// throwable.  If this throwable was created
        /// with <see cref="TransformerException"/> or
        /// <see cref="TransformerException"/>, this method cannot be called
        /// even once.
        /// </summary>
        /// <param name="cause">
        /// the cause (which is saved for later retrieval by the
        ///         <see cref="Cause"/> method).  (A <c>null</c> value is
        ///         permitted, and indicates that the cause is nonexistent or
        ///         unknown.)
        /// </param>
        /// <returns>a reference to this <c>Throwable</c> instance.</returns>
        /// <exception cref="ArgumentException">
        /// if <c>cause</c> is this
        ///         throwable.  (A throwable cannot
        ///         be its own cause.)
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// if this throwable was
        ///         created with <see cref="TransformerException"/> or
        ///         <see cref="TransformerException"/>, or this method has already
        ///         been called on this throwable.
        /// </exception>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public virtual Exception InitCause(Exception? cause)
        {

            if (this.containedException != null) {
                throw new InvalidOperationException("Can't overwrite cause");
            }

            if (cause == this) {
                throw new ArgumentException(
                    "Self-causation not permitted");
            }

            this.containedException = cause;

            return this;
        }

        /// <summary>Create a new TransformerException.</summary>
        /// <param name="message">The error or warning message.</param>
        public TransformerException(string? message) : base(message)
        {

            this.containedException = null;
            this.locator            = null;
        }

        /// <summary>Create a new TransformerException wrapping an existing exception.</summary>
        /// <param name="e">The exception to be wrapped.</param>
        public TransformerException(Exception e) : base(e.ToString(), e)
        {

            this.containedException = e;
            this.locator            = null;
        }

        /// <summary>
        /// Wrap an existing exception in a TransformerException.
        ///
        /// This is used for throwing processor exceptions before
        /// the processing has started.
        /// </summary>
        /// <param name="message">
        /// The error or warning message, or null to
        ///                use the message from the embedded exception.
        /// </param>
        /// <param name="e">Any exception</param>
        public TransformerException(string? message, Exception e) : base(((message == null) || (message.Length == 0))
              ? e.ToString()
              : message, e)
        {

            this.containedException = e;
            this.locator            = null;
        }

        /// <summary>
        /// Create a new TransformerException from a message and a Locator.
        ///
        /// This constructor is especially useful when an application is
        /// creating its own exception from within a DocumentHandler
        /// callback.
        /// </summary>
        /// <param name="message">The error or warning message.</param>
        /// <param name="locator">The locator object for the error or warning.</param>
        public TransformerException(string? message, SourceLocator? locator) : base(message)
        {

            this.containedException = null;
            this.locator            = locator;
        }

        /// <summary>Wrap an existing exception in a TransformerException.</summary>
        /// <param name="message">
        /// The error or warning message, or null to
        ///                use the message from the embedded exception.
        /// </param>
        /// <param name="locator">The locator object for the error or warning.</param>
        /// <param name="e">Any exception</param>
        public TransformerException(string? message, SourceLocator? locator, Exception? e) : base(message, e)
        {

            this.containedException = e;
            this.locator            = locator;
        }

        /// <summary>
        /// Get the error message with location information
        /// appended.
        /// </summary>
        /// <returns>
        /// A <c>String</c> representing the error message with
        ///         location information appended.
        /// </returns>
        public virtual string MessageAndLocation
        {
            get
            {

                StringBuilder sbuffer = new StringBuilder();
                string?      message = base.Message;

                if (null != message) {
                    sbuffer.Append(message);
                }

                if (null != locator) {
                    string? systemID = locator.SystemId;
                    int    line     = locator.LineNumber;
                    int    column   = locator.ColumnNumber;

                    if (null != systemID) {
                        sbuffer.Append("; SystemID: ");
                        sbuffer.Append(systemID);
                    }

                    if (0 != line) {
                        sbuffer.Append("; Line#: ");
                        sbuffer.Append(line);
                    }

                    if (0 != column) {
                        sbuffer.Append("; Column#: ");
                        sbuffer.Append(column);
                    }
                }

                return sbuffer.ToString();
            }
        }

        /// <summary>Get the location information as a string.</summary>
        /// <returns>
        /// A string with location info, or null
        /// if there is no location information.
        /// </returns>
        public virtual string? LocationAsString
        {
            get
            {

                if (null != locator) {
                    StringBuilder sbuffer  = new StringBuilder();
                    string?      systemID = locator.SystemId;
                    int          line     = locator.LineNumber;
                    int          column   = locator.ColumnNumber;

                    if (null != systemID) {
                        sbuffer.Append("; SystemID: ");
                        sbuffer.Append(systemID);
                    }

                    if (0 != line) {
                        sbuffer.Append("; Line#: ");
                        sbuffer.Append(line);
                    }

                    if (0 != column) {
                        sbuffer.Append("; Column#: ");
                        sbuffer.Append(column);
                    }

                    return sbuffer.ToString();
                } else {
                    return null;
                }
            }
        }

        /// <summary>
        /// Print the location information (if any) and the trace of this exception (including
        /// its inner exceptions) to the standard error stream.
        /// </summary>
        public virtual void PrintStackTrace()
        {
            PrintStackTrace(Console.Error);
        }

        /// <summary>
        /// Print the location information (if any) and the trace of this exception (including
        /// its inner exceptions) to the specified writer.
        /// </summary>
        /// <param name="s">The writer where the dump will be sent to; <c>null</c> means standard error.</param>
        public virtual void PrintStackTrace(TextWriter? s)
        {
            if (s == null) {
                s = Console.Error;
            }
            string? locInfo = LocationAsString;
            if (null != locInfo) {
                s.WriteLine(locInfo);
            }
            s.WriteLine(this);
            s.Flush();
        }
    }
}
