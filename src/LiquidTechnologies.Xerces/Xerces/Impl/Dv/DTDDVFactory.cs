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
// (org/apache/xerces/impl/dv/DTDDVFactory.java, commit d1046958).

using System;
using System.Collections;

namespace LiquidTechnologies.Xerces.Impl.Dv
{
    /// <summary>
    /// The factory to create and return DTD types. The implementation should
    /// store the created datatypes in static data, so that they can be shared by
    /// multiple parser instance, and multiple threads.
    /// </summary>
    public abstract class DTDDVFactory
    {
        private const string DEFAULT_FACTORY_CLASS = "org.apache.xerces.impl.dv.dtd.DTDDVFactoryImpl";

        /// <summary>Get an instance of the default DTDDVFactory implementation.</summary>
        /// <returns>an instance of DTDDVFactory implementation</returns>
        /// <exception cref="DVFactoryException">
        /// cannot create an instance of the specified
        ///                                class name or the default class name
        /// </exception>
        public static DTDDVFactory GetInstance()
        {
            return GetInstance(DEFAULT_FACTORY_CLASS);
        }

        /// <summary>Get an instance of DTDDVFactory implementation.</summary>
        /// <param name="factoryClass">name of the implementation to load.</param>
        /// <returns>an instance of DTDDVFactory implementation</returns>
        /// <exception cref="DVFactoryException">
        /// cannot create an instance of the specified
        ///                                class name or the default class name
        /// </exception>
        public static DTDDVFactory GetInstance(string factoryClass)
        {
            try {
                // if the class name is not specified, use the default one
                return (DTDDVFactory)
                    (ObjectFactory.NewInstance(factoryClass, ObjectFactory.FindClassLoader(), true));
            }
            catch (InvalidCastException) {
                throw new DVFactoryException("DTD factory class " + factoryClass + " does not extend from DTDDVFactory.");
            }
        }

        // can't create a new object of this class
        protected internal DTDDVFactory()
        {
        }

        /// <summary>return a dtd type of the given name</summary>
        /// <param name="name">the name of the datatype</param>
        /// <returns>the datatype validator of the given name</returns>
        public abstract DatatypeValidator GetBuiltInDV(string name);

        /// <summary>get all built-in DVs, which are stored in a hashtable keyed by the name</summary>
        /// <returns>a hashtable which contains all datatypes</returns>
        public abstract Hashtable BuiltInTypes { get; }
    }
}
