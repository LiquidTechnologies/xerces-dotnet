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
// (org/apache/xerces/impl/dv/SchemaDVFactory.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv
{
    /// <summary>
    /// Defines a factory API that enables applications to 
    /// 1. to get the instance of specified SchemaDVFactory implementation 
    /// 2. to create/return built-in schema simple types 
    /// 3. to create user defined simple types. 
    ///
    /// Implementations of this abstract class can be used to get built-in simple
    /// types and create user-defined simle types. 
    ///
    /// The implementation should store the built-in datatypes in static data, so
    /// that they can be shared by multiple parser instance, and multiple threads.
    /// </summary>
    public abstract class SchemaDVFactory
    {
        private const string DEFAULT_FACTORY_CLASS = "org.apache.xerces.impl.dv.xs.SchemaDVFactoryImpl";

        /// <summary>Get a default instance of SchemaDVFactory implementation.</summary>
        /// <returns>an instance of SchemaDVFactory implementation</returns>
        /// <exception cref="DVFactoryException">
        /// cannot create an instance of the specified
        ///                                class name or the default class name
        /// </exception>
        public static SchemaDVFactory GetInstance()
        {
            return GetInstance(DEFAULT_FACTORY_CLASS);
        }

        //getInstance():  SchemaDVFactory
        /// <summary>Get an instance of SchemaDVFactory implementation.</summary>
        /// <param name="factoryClass">name of the schema factory implementation to instantiate.</param>
        /// <returns>an instance of SchemaDVFactory implementation</returns>
        /// <exception cref="DVFactoryException">
        /// cannot create an instance of the specified
        ///                                class name or the default class name
        /// </exception>
        public static SchemaDVFactory GetInstance(string factoryClass)
        {
            try {
                // if the class name is not specified, use the default one
                return (SchemaDVFactory)(ObjectFactory.NewInstance(
                    factoryClass, ObjectFactory.FindClassLoader(), true));
            }
            catch (InvalidCastException) {
                throw new DVFactoryException("Schema factory class " + factoryClass + " does not extend from SchemaDVFactory.");
            }
        }

        // can't create a new object of this class
        protected internal SchemaDVFactory()
        {
        }

        /// <summary>
        /// Get a built-in simple type of the given name
        /// REVISIT: its still not decided within the Schema WG how to define the
        ///          ur-types and if all simple types should be derived from a
        ///          complex type, so as of now we ignore the fact that anySimpleType
        ///          is derived from anyType, and pass 'null' as the base of
        ///          anySimpleType. It needs to be changed as per the decision taken.
        /// </summary>
        /// <param name="name">the name of the datatype</param>
        /// <returns>the datatype validator of the given name</returns>
        public abstract XSSimpleType GetBuiltInType(string name);

        /// <summary>
        /// get all built-in simple types, which are stored in a SymbolHash keyed by
        /// the name
        /// </summary>
        /// <returns>a SymbolHash which contains all built-in simple types</returns>
        public abstract SymbolHash BuiltInTypes { get; }

        /// <summary>
        /// Create a new simple type which is derived by restriction from another
        /// simple type.
        /// </summary>
        /// <param name="name">name of the new type, could be null</param>
        /// <param name="targetNamespace">target namespace of the new type, could be null</param>
        /// <param name="finalSet">value of "final"</param>
        /// <param name="base">base type of the new type</param>
        /// <param name="annotations">set of annotations</param>
        /// <returns>the newly created simple type</returns>
        public abstract XSSimpleType CreateTypeRestriction(string name, string targetNamespace, short finalSet, XSSimpleType @base, XSObjectList annotations);

        /// <summary>
        /// Create a new simple type which is derived by list from another simple
        /// type.
        /// </summary>
        /// <param name="name">name of the new type, could be null</param>
        /// <param name="targetNamespace">target namespace of the new type, could be null</param>
        /// <param name="finalSet">value of "final"</param>
        /// <param name="itemType">item type of the list type</param>
        /// <param name="annotations">set of annotations</param>
        /// <returns>the newly created simple type</returns>
        public abstract XSSimpleType CreateTypeList(string name, string targetNamespace, short finalSet, XSSimpleType itemType, XSObjectList annotations);

        /// <summary>
        /// Create a new simple type which is derived by union from a list of other
        /// simple types.
        /// </summary>
        /// <param name="name">name of the new type, could be null</param>
        /// <param name="targetNamespace">target namespace of the new type, could be null</param>
        /// <param name="finalSet">value of "final"</param>
        /// <param name="memberTypes">member types of the union type</param>
        /// <param name="annotations">set of annotations</param>
        /// <returns>the newly created simple type</returns>
        public abstract XSSimpleType CreateTypeUnion(string name, string targetNamespace, short finalSet, XSSimpleType[] memberTypes, XSObjectList annotations);
    }
}
