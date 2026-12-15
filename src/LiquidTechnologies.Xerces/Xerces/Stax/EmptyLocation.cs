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
// (org/apache/xerces/stax/EmptyLocation.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;

namespace LiquidTechnologies.Xerces.Stax
{
    /// <summary>
    /// Location which always returns <c>-1</c>
    /// and <c>null</c> from its methods.
    /// </summary>
    public sealed class EmptyLocation : Location
    {
        /// <summary>Singleton instance.</summary>
        private static readonly EmptyLocation EMPTY_LOCATION_INSTANCE = new EmptyLocation();

        private EmptyLocation()
        {
        }

        /// <summary>Returns the one and only instance of this class.</summary>
        public static EmptyLocation GetInstance()
        {
            return EMPTY_LOCATION_INSTANCE;
        }

        /// <summary>
        /// Return the line number where the current event ends,
        /// returns -1 if none is available.
        /// </summary>
        /// <returns>the current line number</returns>
        public int LineNumber
        {
            get
            {
                return -1;
            }
        }

        /// <summary>
        /// Return the column number where the current event ends,
        /// returns -1 if none is available.
        /// </summary>
        /// <returns>the current column number</returns>
        public int ColumnNumber
        {
            get
            {
                return -1;
            }
        }

        /// <summary>
        /// Return the byte or character offset into the input source this location
        /// is pointing to. If the input source is a file or a byte stream then
        /// this is the byte offset into that stream, but if the input source is
        /// a character media then the offset is the character offset.
        /// Returns -1 if there is no offset available.
        /// </summary>
        /// <returns>the current offset</returns>
        public int CharacterOffset
        {
            get
            {
                return -1;
            }
        }

        /// <summary>Returns the public ID of the XML</summary>
        /// <returns>the public ID, or null if not available</returns>
        public string PublicId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Returns the system ID of the XML</summary>
        /// <returns>the system ID, or null if not available</returns>
        public string SystemId
        {
            get
            {
                return null;
            }
        }
    }
}
