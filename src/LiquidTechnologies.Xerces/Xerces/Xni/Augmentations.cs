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
// (org/apache/xerces/xni/Augmentations.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Xni
{
    /// <summary>
    /// The Augmentations interface defines a table of additional data that may
    /// be passed along the document pipeline. The information can contain extra
    /// arguments or infoset augmentations, for example PSVI. This additional
    /// information is identified by a String key.
    ///
    /// <strong>Note:</strong>
    /// Methods that receive Augmentations are required to copy the information
    /// if it is to be saved for use beyond the scope of the method.
    /// The Augmentations content is volatile, and maybe modified by any method in
    /// any component in the pipeline. Therefore, methods passed this structure
    /// should not save any reference to the structure.
    /// </summary>
    public interface Augmentations
    {
        /// <summary>Add additional information identified by a key to the Augmentations structure.</summary>
        /// <param name="key">Identifier, can't be <c>null</c></param>
        /// <param name="item">Additional information</param>
        /// <returns>
        /// the previous value of the specified key in the Augmentations structure,
        ///         or <c>null</c> if it did not have one.
        /// </returns>
        object PutItem(string key, object item);

        /// <summary>Get information identified by a key from the Augmentations structure</summary>
        /// <param name="key">Identifier, can't be <c>null</c></param>
        /// <returns>
        /// the value to which the key is mapped in the Augmentations structure;
        ///         <c>null</c> if the key is not mapped to any value.
        /// </returns>
        object GetItem(string key);

        /// <summary>Remove additional info from the Augmentations structure</summary>
        /// <param name="key">Identifier, can't be <c>null</c></param>
        /// <returns>
        /// the previous value of the specified key in the Augmentations structure,
        ///         or <c>null</c> if it did not have one.
        /// </returns>
        object RemoveItem(string key);

        /// <summary>Returns an enumeration of the keys in the Augmentations structure.</summary>
        /// <returns>an <see cref="Enumeration"/> of the keys in the Augmentations structure</returns>
        Enumeration Keys();

        /// <summary>Remove all objects from the Augmentations structure.</summary>
        void RemoveAllItems();
    }
}
