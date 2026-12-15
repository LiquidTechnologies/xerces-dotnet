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

// $Id: ErrorListener.java 569994 2007-08-27 04:28:57Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/ErrorListener.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform
{
    /// <summary>
    /// To provide customized error handling, implement this interface and
    /// use the <c>setErrorListener</c> method to register an instance of the
    /// implementation with the <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Transformer"/>.  The
    /// <c>Transformer</c> then reports all errors and warnings through this
    /// interface.
    ///
    /// If an application does <em>not</em> register its own custom
    /// <c>ErrorListener</c>, the default <c>ErrorListener</c>
    /// is used which reports all warnings and errors to <c>System.err</c>
    /// and does not throw any <c>Exception</c>s.
    /// Applications are <em>strongly</em> encouraged to register and use
    /// <c>ErrorListener</c>s that insure proper behavior for warnings and
    /// errors.
    ///
    /// For transformation errors, a <c>Transformer</c> must use this
    /// interface instead of throwing an <c>Exception</c>: it is up to the
    /// application to decide whether to throw an <c>Exception</c> for
    /// different types of errors and warnings.  Note however that the
    /// <c>Transformer</c> is not required to continue with the transformation
    /// after a call to <see cref="FatalError(TransformerException">exception)</see>.
    ///
    /// <c>Transformer</c>s may use this mechanism to report XML parsing
    /// errors as well as transformation errors.
    /// </summary>
    public interface ErrorListener
    {
        /// <summary>
        /// Receive notification of a warning.
        ///
        /// <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Transformer"/> can use this method to report
        /// conditions that are not errors or fatal errors.  The default behaviour
        /// is to take no action.
        ///
        /// After invoking this method, the Transformer must continue with
        /// the transformation. It should still be possible for the
        /// application to process the document through to the end.
        /// </summary>
        /// <param name="exception">
        /// The warning information encapsulated in a
        ///                  transformer exception.
        /// </param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerException">
        /// if the application
        /// chooses to discontinue the transformation.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerException"/>
        void Warning(TransformerException exception);

        /// <summary>
        /// Receive notification of a recoverable error.
        ///
        /// The transformer must continue to try and provide normal transformation
        /// after invoking this method.  It should still be possible for the
        /// application to process the document through to the end if no other errors
        /// are encountered.
        /// </summary>
        /// <param name="exception">
        /// The error information encapsulated in a
        ///                  transformer exception.
        /// </param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerException">
        /// if the application
        /// chooses to discontinue the transformation.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerException"/>
        void Error(TransformerException exception);

        /// <summary>
        /// Receive notification of a non-recoverable error.
        ///
        /// The <c>Transformer</c> must continue to try and provide normal
        /// transformation after invoking this method.  It should still be possible for the
        /// application to process the document through to the end if no other errors
        /// are encountered, but there is no guarantee that the output will be
        /// useable.
        /// </summary>
        /// <param name="exception">
        /// The error information encapsulated in a
        ///    <c>TransformerException</c>.
        /// </param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerException">
        /// if the application
        /// chooses to discontinue the transformation.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerException"/>
        void FatalError(TransformerException exception);
    }
}
