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
// (org/apache/xerces/util/LocatorProxy.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>Wraps <see cref="XMLLocator"/> and make it look like a SAX <see cref="Locator"/>.</summary>
    public class LocatorProxy : Locator2
    {
        //
        // Data
        //
        /// <summary>XML locator.</summary>
        private readonly XMLLocator fLocator;

        //
        // Constructors
        //
        /// <summary>Constructs an XML locator proxy.</summary>
        public LocatorProxy(XMLLocator locator)
        {
            fLocator = locator;
        }

        //
        // Locator methods
        //
        /// <summary>Public identifier.</summary>
        public virtual string PublicId
        {
            get
            {
                return fLocator.PublicId;
            }
        }

        /// <summary>System identifier.</summary>
        public virtual string SystemId
        {
            get
            {
                return fLocator.ExpandedSystemId;
            }
        }

        /// <summary>Line number.</summary>
        public virtual int LineNumber
        {
            get
            {
                return fLocator.LineNumber;
            }
        }

        /// <summary>Column number.</summary>
        public virtual int ColumnNumber
        {
            get
            {
                return fLocator.ColumnNumber;
            }
        }

        //
        // Locator2 methods
        //
        public virtual string XMLVersion
        {
            get
            {
                return fLocator.XMLVersion;
            }
        }

        public virtual string Encoding
        {
            get
            {
                return fLocator.Encoding;
            }
        }
    }
}
