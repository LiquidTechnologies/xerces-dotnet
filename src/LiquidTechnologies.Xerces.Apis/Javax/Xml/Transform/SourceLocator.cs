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

// $Id: SourceLocator.java 446598 2006-09-15 12:55:40Z jeremias $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/SourceLocator.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform
{
    /// <summary>
    /// This interface is primarily for the purposes of reporting where
    /// an error occurred in the XML source or transformation instructions.
    /// </summary>
    public interface SourceLocator
    {
        /// <summary>
        /// Return the public identifier for the current document event.
        ///
        /// The return value is the public identifier of the document
        /// entity or of the external parsed entity in which the markup that
        /// triggered the event appears.
        /// </summary>
        /// <returns>
        /// A string containing the public identifier, or
        ///         null if none is available.
        /// </returns>
        /// <seealso cref="SystemId"/>
        string? PublicId { get; }

        /// <summary>
        /// Return the system identifier for the current document event.
        ///
        /// The return value is the system identifier of the document
        /// entity or of the external parsed entity in which the markup that
        /// triggered the event appears.
        ///
        /// If the system identifier is a URL, the parser must resolve it
        /// fully before passing it to the application.
        /// </summary>
        /// <returns>
        /// A string containing the system identifier, or null
        ///         if none is available.
        /// </returns>
        /// <seealso cref="PublicId"/>
        string? SystemId { get; }

        /// <summary>
        /// Return the line number where the current document event ends.
        ///
        /// <strong>Warning:</strong> The return value from the method
        /// is intended only as an approximation for the sake of error
        /// reporting; it is not intended to provide sufficient information
        /// to edit the character content of the original XML document.
        ///
        /// The return value is an approximation of the line number
        /// in the document entity or external parsed entity where the
        /// markup that triggered the event appears.
        /// </summary>
        /// <returns>The line number, or -1 if none is available.</returns>
        /// <seealso cref="ColumnNumber"/>
        int LineNumber { get; }

        /// <summary>
        /// Return the character position where the current document event ends.
        ///
        /// <strong>Warning:</strong> The return value from the method
        /// is intended only as an approximation for the sake of error
        /// reporting; it is not intended to provide sufficient information
        /// to edit the character content of the original XML document.
        ///
        /// The return value is an approximation of the column number
        /// in the document entity or external parsed entity where the
        /// markup that triggered the event appears.
        /// </summary>
        /// <returns>The column number, or -1 if none is available.</returns>
        /// <seealso cref="LineNumber"/>
        int ColumnNumber { get; }
    }
}
