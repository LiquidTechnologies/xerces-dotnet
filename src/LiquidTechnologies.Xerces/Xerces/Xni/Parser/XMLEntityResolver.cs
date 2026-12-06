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
// (org/apache/xerces/xni/parser/XMLEntityResolver.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Xni.Parser
{
    /// <summary>
    /// This interface is used to resolve external parsed entities. The
    /// application can register an object that implements this interface
    /// with the parser configuration in order to intercept entities and
    /// resolve them explicitly. If the registered entity resolver cannot
    /// resolve the entity, it should return <c>null</c> so that the
    /// parser will try to resolve the entity using a default mechanism.
    /// </summary>
    /// <seealso cref="XMLParserConfiguration"/>
    public interface XMLEntityResolver
    {
        //
        // XMLEntityResolver methods
        //
        /// <summary>
        /// Resolves an external parsed entity. If the entity cannot be
        /// resolved, this method should return null.
        /// </summary>
        /// <param name="resourceIdentifier">location of the XML resource to resolve</param>
        /// <exception cref="XNIException">Thrown on general error.</exception>
        /// <exception cref="IOException">
        /// Thrown if resolved entity stream cannot be
        ///                      opened or some other i/o error occurs.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Xni.XMLResourceIdentifier"/>
        XMLInputSource ResolveEntity(XMLResourceIdentifier resourceIdentifier);
    }
}
