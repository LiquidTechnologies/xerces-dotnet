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
// (org/apache/xerces/impl/ExternalSubsetResolver.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// This interface extends <c>XMLEntityResolver</c> providing
    /// a method to resolve external subsets for documents which do not
    /// explicitly provide one. The application can register an object that
    /// implements this interface with the parser configuration. If registered,
    /// it will be queried to locate an external subset when none is provided,
    /// even for documents that do not contain DOCTYPE declarations. If the
    /// registered external subset resolver does not provide an external subset
    /// for a given document, it should return <c>null</c>.
    /// </summary>
    public interface ExternalSubsetResolver : XMLEntityResolver
    {
        //
        // ExternalSubsetResolver methods
        //
        /// <summary>
        /// Locates an external subset for documents which do not explicitly
        /// provide one. If no external subset is provided, this method should
        /// return <c>null</c>.
        /// </summary>
        /// <param name="grammarDescription">a description of the DTD</param>
        /// <exception cref="XNIException">Thrown on general error.</exception>
        /// <exception cref="IOException">
        /// Thrown if resolved entity stream cannot be
        ///                      opened or some other i/o error occurs.
        /// </exception>
        XMLInputSource GetExternalSubset(XMLDTDDescription grammarDescription);
    }
}
