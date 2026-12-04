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
// (org/apache/xerces/impl/XML11NamespaceBinder.java, commit d1046958).

using System;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// This class performs namespace binding on the startElement and endElement
    /// method calls in accordance with Namespaces in XML 1.1.  It extends the standard,
    /// Namespace-1.0-compliant binder in order to do this.
    /// </summary>
    public class XML11NamespaceBinder : XMLNamespaceBinder
    {
        //
        // Constants
        //
        
        //
        // Data
        //
        
        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XML11NamespaceBinder()
        {
        }

        // <init>()
        //
        // Public methods
        //
        
        //
        // Protected methods
        //
        
        // returns true iff the given prefix is bound to "" *and*
        // this is disallowed by the version of XML namespaces in use.
        protected internal override bool PrefixBoundToNullURI(string uri, string localpart)
        {
            return false;
        }

        // prefixBoundToNullURI(String, String):  boolean
    }
}
