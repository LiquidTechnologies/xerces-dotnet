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
// (org/apache/xerces/impl/xpath/XPathException.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Impl.Xpath
{
    /// <summary>XPath exception.</summary>
    public class XPathException : Exception
    {
        // Data
        
        // hold the value of the key this Exception refers to.
        private readonly string fKey;

        //
        // Constructors
        //
        /// <summary>Constructs an exception.</summary>
        public XPathException() : this("c-general-xpath")
        {
        }

        // <init>()
        /// <summary>Constructs an exception with the specified key.</summary>
        public XPathException(string key) : base()
        {

            fKey = key;
        }

        // <init>(String)
        public virtual string Key
        {
            get
            {
                return fKey;
            }
        }

        // getKey():  String
    }
}
