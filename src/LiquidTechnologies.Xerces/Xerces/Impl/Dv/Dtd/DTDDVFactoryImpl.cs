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
// (org/apache/xerces/impl/dv/dtd/DTDDVFactoryImpl.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dv.Dtd
{
    /// <summary>the factory to create/return built-in schema DVs and create user-defined DVs</summary>
    public class DTDDVFactoryImpl : DTDDVFactory
    {
        internal static readonly Hashtable fBuiltInTypes = new Hashtable();

        static DTDDVFactoryImpl()
        {
            CreateBuiltInTypes();
        }

        /// <summary>return a dtd type of the given name</summary>
        /// <param name="name">the name of the datatype</param>
        /// <returns>the datatype validator of the given name</returns>
        public override DatatypeValidator GetBuiltInDV(string name)
        {
            return (DatatypeValidator)fBuiltInTypes[name];
        }

        /// <summary>get all built-in DVs, which are stored in a hashtable keyed by the name</summary>
        /// <returns>a hashtable which contains all datatypes</returns>
        public override Hashtable BuiltInTypes
        {
            get
            {
                return (Hashtable)fBuiltInTypes.Clone();
            }
        }

        // create all built-in types
        internal static void CreateBuiltInTypes()
        {

            DatatypeValidator dvTemp;

            fBuiltInTypes["string"] = new StringDatatypeValidator();
            fBuiltInTypes["ID"] = new IDDatatypeValidator();
            dvTemp = new IDREFDatatypeValidator();
            fBuiltInTypes["IDREF"] = dvTemp;
            fBuiltInTypes["IDREFS"] = new ListDatatypeValidator(dvTemp);
            dvTemp = new ENTITYDatatypeValidator();
            fBuiltInTypes["ENTITY"] = new ENTITYDatatypeValidator();
            fBuiltInTypes["ENTITIES"] = new ListDatatypeValidator(dvTemp);
            fBuiltInTypes["NOTATION"] = new NOTATIONDatatypeValidator();
            dvTemp = new NMTOKENDatatypeValidator();
            fBuiltInTypes["NMTOKEN"] = dvTemp;
            fBuiltInTypes["NMTOKENS"] = new ListDatatypeValidator(dvTemp);
        }

        //createBuiltInTypes()
    }
}
