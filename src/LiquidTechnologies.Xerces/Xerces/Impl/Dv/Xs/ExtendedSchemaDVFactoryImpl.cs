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
// (org/apache/xerces/impl/dv/xs/ExtendedSchemaDVFactoryImpl.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>
    /// A special factory to create/return built-in schema DVs and create user-defined DVs
    /// that includes anyAtomicType, yearMonthDuration and dayTimeDuration
    /// </summary>
    public class ExtendedSchemaDVFactoryImpl : BaseSchemaDVFactory
    {
        internal static SymbolHash fBuiltInTypes = new SymbolHash();

        static ExtendedSchemaDVFactoryImpl()
        {
            CreateBuiltInTypes();
        }

        // create all built-in types
        internal static void CreateBuiltInTypes()
        {
            string ANYATOMICTYPE     = "anyAtomicType";
            string DURATION          = "duration";
            string YEARMONTHDURATION = "yearMonthDuration";
            string DAYTIMEDURATION   = "dayTimeDuration";
            string ERROR             = "error";

            CreateBuiltInTypes(fBuiltInTypes, XSSimpleTypeDecl.fAnyAtomicType);

            // add anyAtomicType
            fBuiltInTypes.Put(ANYATOMICTYPE, XSSimpleTypeDecl.fAnyAtomicType);

            // add error
            fBuiltInTypes.Put(ERROR, XSSimpleTypeDecl.fError);

            // add 2 duration types
            XSSimpleTypeDecl durationDV = (XSSimpleTypeDecl)fBuiltInTypes.Get(DURATION);
            fBuiltInTypes.Put(YEARMONTHDURATION, new XSSimpleTypeDecl(durationDV, YEARMONTHDURATION, XSSimpleTypeDecl.DV_YEARMONTHDURATION, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSSimpleTypeDecl.YEARMONTHDURATION_DT));
            fBuiltInTypes.Put(DAYTIMEDURATION, new XSSimpleTypeDecl(durationDV, DAYTIMEDURATION, XSSimpleTypeDecl.DV_DAYTIMEDURATION, XSSimpleTypeDefinitionConstants.ORDERED_PARTIAL, false, false, false, true, XSSimpleTypeDecl.DAYTIMEDURATION_DT));
        }

        //createBuiltInTypes()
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
        public override XSSimpleType GetBuiltInType(string name)
        {
            return (XSSimpleType)fBuiltInTypes.Get(name);
        }

        /// <summary>
        /// get all built-in simple types, which are stored in a hashtable keyed by
        /// the name
        /// </summary>
        /// <returns>a hashtable which contains all built-in simple types</returns>
        public override SymbolHash BuiltInTypes
        {
            get
            {
                return (SymbolHash)fBuiltInTypes.MakeClone();
            }
        }
    }
}
