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
// (org/apache/xerces/xni/parser/XMLConfigurationException.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Xni.Parser
{
    /// <summary>
    /// An XNI parser configuration exception. This exception class extends
    /// <c>XNIException</c> in order to differentiate between general
    /// parsing errors and configuration errors.
    /// </summary>
    public class XMLConfigurationException : XNIException
    {
        //
        // Constants
        //
        /// <summary>Exception type: identifier not recognized.</summary>
        public const short NOT_RECOGNIZED = 0;

        /// <summary>Exception type: identifier not supported.</summary>
        public const short NOT_SUPPORTED = 1;

        //
        // Data
        //
        /// <summary>Exception type.</summary>
        protected internal short fType;

        /// <summary>Identifier.</summary>
        protected internal string fIdentifier;

        //
        // Constructors
        //
        /// <summary>
        /// Constructs a configuration exception with the specified type
        /// and feature/property identifier.
        /// </summary>
        /// <param name="type">The type of the exception.</param>
        /// <param name="identifier">The feature or property identifier.</param>
        /// <seealso cref="NOT_RECOGNIZED"/>
        /// <seealso cref="NOT_SUPPORTED"/>
        public XMLConfigurationException(short type, string identifier) : base(identifier)
        {

            fType = type;
            fIdentifier = identifier;
        }

        // <init>(short,String)
        /// <summary>
        /// Constructs a configuration exception with the specified type,
        /// feature/property identifier, and error message
        /// </summary>
        /// <param name="type">The type of the exception.</param>
        /// <param name="identifier">The feature or property identifier.</param>
        /// <param name="message">The error message.</param>
        /// <seealso cref="NOT_RECOGNIZED"/>
        /// <seealso cref="NOT_SUPPORTED"/>
        public XMLConfigurationException(short type, string identifier, string message) : base(message)
        {

            fType = type;
            fIdentifier = identifier;
        }

        // <init>(short,String,String)
        
        //
        // Public methods
        //
        /// <summary>Returns the exception type.</summary>
        /// <returns>the exception type</returns>
        /// <seealso cref="NOT_RECOGNIZED"/>
        /// <seealso cref="NOT_SUPPORTED"/>
        public virtual short Type
        {
            get
            {
                return fType;
            }
        }

        // getType():short
        /// <summary>Returns the feature or property identifier.</summary>
        /// <returns>the feature or property identifier</returns>
        public virtual string Identifier
        {
            get
            {
                return fIdentifier;
            }
        }

        // getIdentifier():String
    }
}
