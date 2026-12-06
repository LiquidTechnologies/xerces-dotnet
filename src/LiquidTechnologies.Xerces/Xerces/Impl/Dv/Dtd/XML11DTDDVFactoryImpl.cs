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
// (org/apache/xerces/impl/dv/dtd/XML11DTDDVFactoryImpl.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dv.Dtd
{
    /// <summary>the factory to create/return built-in XML 1.1 DVs and create user-defined DVs</summary>
    public class XML11DTDDVFactoryImpl : DTDDVFactoryImpl
    {
        internal static readonly Hashtable fXML11BuiltInTypes = new Hashtable();

        /// <summary>
        /// return a dtd type of the given name
        /// This will call the super class if and only if it does not
        /// recognize the passed-in name.
        /// </summary>
        /// <param name="name">the name of the datatype</param>
        /// <returns>the datatype validator of the given name</returns>
        public override DatatypeValidator GetBuiltInDV(string name)
        {
            if(fXML11BuiltInTypes[name] != null) {
                return (DatatypeValidator)fXML11BuiltInTypes[name];
            }
            return (DatatypeValidator)fBuiltInTypes[name];
        }

        /// <summary>
        /// get all built-in DVs, which are stored in a hashtable keyed by the name
        /// New XML 1.1 datatypes are inserted.
        /// </summary>
        /// <returns>a hashtable which contains all datatypes</returns>
        public override Hashtable BuiltInTypes
        {
            get
            {
                Hashtable toReturn = (Hashtable)fBuiltInTypes.Clone();
                Iterator entries = fXML11BuiltInTypes.ToIterator();
                while (entries.HasNext()) {
                    DictionaryEntry entry = (DictionaryEntry) entries.Next();
                    object key = entry.Key;
                    object dv = entry.Value;
                    toReturn[key] = dv;
                }
                return toReturn;
            }
        }

        static XML11DTDDVFactoryImpl()
        {
            fXML11BuiltInTypes["XML11ID"] = new XML11IDDatatypeValidator();
            DatatypeValidator dvTemp = new XML11IDREFDatatypeValidator();
            fXML11BuiltInTypes["XML11IDREF"] = dvTemp;
            fXML11BuiltInTypes["XML11IDREFS"] = new ListDatatypeValidator(dvTemp);
            dvTemp = new XML11NMTOKENDatatypeValidator();
            fXML11BuiltInTypes["XML11NMTOKEN"] = dvTemp;
            fXML11BuiltInTypes["XML11NMTOKENS"] = new ListDatatypeValidator(dvTemp);
        }

        // <clinit>
    }
}
