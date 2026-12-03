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
// (org/apache/xerces/impl/XMLEntityHandler.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// The entity handler interface defines methods to report information
    /// about the start and end of entities.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Impl.XMLEntityScanner"/>
    public interface XMLEntityHandler
    {
        //
        // XMLEntityHandler methods
        //
        /// <summary>
        /// This method notifies of the start of an entity. The DTD has the
        /// pseudo-name of "[dtd]" parameter entity names start with '%'; and
        /// general entities are just specified by their name.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="identifier">The resource identifier.</param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        void StartEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs);

        /// <summary>
        /// This method notifies the end of an entity. The DTD has the pseudo-name
        /// of "[dtd]" parameter entity names start with '%'; and general entities
        /// are just specified by their name.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="augs">Additional information that may include infoset augmentations</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        void EndEntity(string name, Augmentations augs);
    }
}
