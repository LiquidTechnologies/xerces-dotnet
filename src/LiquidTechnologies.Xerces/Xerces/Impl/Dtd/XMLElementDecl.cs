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
// (org/apache/xerces/impl/dtd/XMLElementDecl.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Impl.Dtd.Models;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    public class XMLElementDecl
    {
        //
        // Constants
        //
        /// <summary>TYPE_ANY</summary>
        public const short TYPE_ANY = 0;

        /// <summary>TYPE_EMPTY</summary>
        public const short TYPE_EMPTY = 1;

        /// <summary>TYPE_MIXED</summary>
        public const short TYPE_MIXED = 2;

        /// <summary>TYPE_CHILDREN</summary>
        public const short TYPE_CHILDREN = 3;

        /// <summary>TYPE_SIMPLE</summary>
        public const short TYPE_SIMPLE = 4;

        //
        // Data
        //
        /// <summary>name</summary>
        public readonly QName name = new QName();

        /// <summary>scope</summary>
        public int scope = -1;

        /// <summary>type</summary>
        public short type = -1;

        /// <summary>contentModelValidator</summary>
        public ContentModelValidator contentModelValidator;

        /// <summary>simpleType</summary>
        public readonly XMLSimpleType simpleType = new XMLSimpleType();

        //
        // Methods
        //
        /// <summary>setValues</summary>
        /// <param name="name"></param>
        /// <param name="scope"></param>
        /// <param name="type"></param>
        /// <param name="contentModelValidator"></param>
        /// <param name="simpleType"></param>
        public virtual void SetValues(QName name, int scope, short type, ContentModelValidator contentModelValidator, XMLSimpleType simpleType)
        {
            this.name.SetValues(name);
            this.scope                 = scope;
            this.type                  = type;
            this.contentModelValidator = contentModelValidator;
            this.simpleType.SetValues(simpleType);
        }

        // setValues
        /// <summary>clear</summary>
        public virtual void Clear()
        {
            this.name.Clear();
            this.type          = -1;
            this.scope         = -1;
            this.contentModelValidator = null;
            this.simpleType.Clear();
        }

        // clear
    }
}
