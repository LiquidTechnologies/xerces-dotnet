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
// (org/apache/xerces/impl/xs/XMLSchemaException.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>This exception might be thrown by any constraint checking method.</summary>
    public class XMLSchemaException : Exception
    {
        // store a datatype error: error code plus the arguments
        internal string key;

        internal object[] args;

        // report an error
        public XMLSchemaException(string key, object[] args)
        {
            this.key = key;
            this.args = args;
        }

        public virtual string Key
        {
            get
            {
                return key;
            }
        }

        public virtual object[] Args
        {
            get
            {
                return args;
            }
        }
    }
}
