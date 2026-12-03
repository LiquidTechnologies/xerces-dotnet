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
// (org/apache/xerces/impl/dtd/XMLSimpleType.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dv;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    public class XMLSimpleType
    {
        //
        // Constants
        //
        /// <summary>TYPE_CDATA</summary>
        public const short TYPE_CDATA = 0;

        /// <summary>TYPE_ENTITY</summary>
        public const short TYPE_ENTITY = 1;

        /// <summary>TYPE_ENUMERATION</summary>
        public const short TYPE_ENUMERATION = 2;

        /// <summary>TYPE_ID</summary>
        public const short TYPE_ID = 3;

        /// <summary>TYPE_IDREF</summary>
        public const short TYPE_IDREF = 4;

        /// <summary>TYPE_NMTOKEN</summary>
        public const short TYPE_NMTOKEN = 5;

        /// <summary>TYPE_NOTATION</summary>
        public const short TYPE_NOTATION = 6;

        /// <summary>TYPE_NAMED</summary>
        public const short TYPE_NAMED = 7;

        /// <summary>DEFAULT_TYPE_DEFAULT</summary>
        public const short DEFAULT_TYPE_DEFAULT = 3;

        /// <summary>DEFAULT_TYPE_FIXED</summary>
        public const short DEFAULT_TYPE_FIXED = 1;

        /// <summary>DEFAULT_TYPE_IMPLIED</summary>
        public const short DEFAULT_TYPE_IMPLIED = 0;

        /// <summary>DEFAULT_TYPE_REQUIRED</summary>
        public const short DEFAULT_TYPE_REQUIRED = 2;

        //
        // Data
        //
        /// <summary>type</summary>
        public short type;

        /// <summary>name</summary>
        public string name;

        /// <summary>enumeration</summary>
        public string[] enumeration;

        /// <summary>list</summary>
        public bool list;

        /// <summary>defaultType</summary>
        public short defaultType;

        /// <summary>defaultValue</summary>
        public string defaultValue;

        /// <summary>non-normalized defaultValue</summary>
        public string nonNormalizedDefaultValue;

        /// <summary>datatypeValidator</summary>
        public DatatypeValidator datatypeValidator;

        //
        // Methods
        //
        /// <summary>setValues</summary>
        /// <param name="type"></param>
        /// <param name="name"></param>
        /// <param name="enumeration"></param>
        /// <param name="list"></param>
        /// <param name="defaultType"></param>
        /// <param name="defaultValue"></param>
        /// <param name="nonNormalizedDefaultValue"></param>
        /// <param name="datatypeValidator"></param>
        public virtual void SetValues(short type, string name, string[] enumeration, bool list, short defaultType, string defaultValue, string nonNormalizedDefaultValue, DatatypeValidator datatypeValidator)
        {

            this.type              = type;
            this.name              = name;
            // REVISIT: Should this be a copy? -Ac
            if (enumeration != null && enumeration.Length > 0) {
                this.enumeration = new string[enumeration.Length];
                Array.Copy(enumeration, 0, this.enumeration, 0, this.enumeration.Length);
            }
            else {
                this.enumeration = null;
            }
            this.list              = list;
            this.defaultType       = defaultType;
            this.defaultValue      = defaultValue;
            this.nonNormalizedDefaultValue      = nonNormalizedDefaultValue;
            this.datatypeValidator = datatypeValidator;
        }

        // setValues(short,String,String[],boolean,short,String,String,DatatypeValidator)
        /// <summary>Set values.</summary>
        public virtual void SetValues(XMLSimpleType simpleType)
        {

            type = simpleType.type;
            name = simpleType.name;
            // REVISIT: Should this be a copy? -Ac
            if (simpleType.enumeration != null && simpleType.enumeration.Length > 0) {
                enumeration = new string[simpleType.enumeration.Length];
                Array.Copy(simpleType.enumeration, 0, enumeration, 0, enumeration.Length);
            }
            else {
                enumeration = null;
            }
            list = simpleType.list;
            defaultType = simpleType.defaultType;
            defaultValue = simpleType.defaultValue;
            nonNormalizedDefaultValue = simpleType.nonNormalizedDefaultValue;
            datatypeValidator = simpleType.datatypeValidator;
        }

        // setValues(XMLSimpleType)
        /// <summary>clear</summary>
        public virtual void Clear()
        {
            this.type              = -1;
            this.name              = null;
            this.enumeration       = null;
            this.list              = false;
            this.defaultType       = -1;
            this.defaultValue      = null;
            this.nonNormalizedDefaultValue      = null;
            this.datatypeValidator = null;
        }

        // clear
    }
}
