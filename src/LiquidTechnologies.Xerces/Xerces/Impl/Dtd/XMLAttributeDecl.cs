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
// (org/apache/xerces/impl/dtd/XMLAttributeDecl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    public class XMLAttributeDecl
    {
        //
        // Data
        //
        /// <summary>name</summary>
        public readonly QName name = new QName();

        /// <summary>simpleType</summary>
        public readonly XMLSimpleType simpleType = new XMLSimpleType();

        /// <summary>optional</summary>
        public bool optional;

        //
        // Methods
        //
        /// <summary>setValues</summary>
        /// <param name="name"></param>
        /// <param name="simpleType"></param>
        /// <param name="optional"></param>
        public virtual void SetValues(QName name, XMLSimpleType simpleType, bool optional)
        {
            this.name.SetValues(name);
            this.simpleType.SetValues(simpleType);
            this.optional   = optional;
        }

        // setValues
        /// <summary>clear</summary>
        public virtual void Clear()
        {
            this.name.Clear();
            this.simpleType.Clear();
            this.optional   = false;
        }

        // clear
    }
}
