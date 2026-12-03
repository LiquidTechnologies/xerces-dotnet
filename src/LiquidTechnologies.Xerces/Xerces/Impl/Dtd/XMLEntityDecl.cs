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
// (org/apache/xerces/impl/dtd/XMLEntityDecl.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl.Dtd
{
    public class XMLEntityDecl
    {
        //
        // Data
        //
        /// <summary>name</summary>
        public string name;

        /// <summary>publicId</summary>
        public string publicId;

        /// <summary>systemId</summary>
        public string systemId;

        /// <summary>baseSystemId</summary>
        public string baseSystemId;

        /// <summary>notation</summary>
        public string notation;

        /// <summary>isPE</summary>
        public bool isPE;

        /** inExternal */
        /// <summary><strong>Note:</strong> flag of where the entity is defined, not whether it is a external entity</summary>
        public bool inExternal;

        /// <summary>Value.</summary>
        public string value;

        /// <summary>Number of parameter entity references expanded in the replacement text.</summary>
        public int paramEntityRefs;

        //
        // Methods
        //
        /// <summary>setValues</summary>
        /// <param name="name"></param>
        /// <param name="publicId"></param>
        /// <param name="systemId"></param>
        /// <param name="baseSystemId"></param>
        /// <param name="notation"></param>
        /// <param name="isPE"></param>
        /// <param name="inExternal"></param>
        public virtual void SetValues(string name, string publicId, string systemId, string baseSystemId, string notation, bool isPE, bool inExternal)
        {
            SetValues(name, publicId, systemId, baseSystemId, notation, null, isPE, inExternal);
        }

        /// <summary>setValues</summary>
        /// <param name="name"></param>
        /// <param name="publicId"></param>
        /// <param name="systemId"></param>
        /// <param name="baseSystemId"></param>
        /// <param name="value"></param>
        /// <param name="notation"></param>
        /// <param name="isPE"></param>
        /// <param name="inExternal"></param>
        public virtual void SetValues(string name, string publicId, string systemId, string baseSystemId, string notation, string value, bool isPE, bool inExternal)
        {
            this.name         = name;
            this.publicId     = publicId;
            this.systemId     = systemId;
            this.baseSystemId = baseSystemId;
            this.notation     = notation;
            this.value        = value;
            this.isPE         = isPE;
            this.inExternal   = inExternal;
            this.paramEntityRefs = 0;
        }

        // setValues(String,String,String,String,String,boolean,boolean)
        /// <summary>clear</summary>
        public virtual void Clear()
        {
            this.name         = null;
            this.publicId     = null;
            this.systemId     = null;
            this.baseSystemId = null;
            this.notation     = null;
            this.value        = null;
            this.isPE         = false;
            this.inExternal   = false;
            this.paramEntityRefs = 0;
        }

        // clear
    }
}
