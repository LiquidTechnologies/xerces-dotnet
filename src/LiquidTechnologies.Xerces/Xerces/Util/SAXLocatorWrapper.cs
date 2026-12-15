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
// (org/apache/xerces/util/SAXLocatorWrapper.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// A light wrapper around a SAX locator. This is useful
    /// when bridging between SAX and XNI components.
    /// </summary>
    public sealed class SAXLocatorWrapper : XMLLocator
    {
        private Locator fLocator = null;

        private Locator2 fLocator2 = null;

        public SAXLocatorWrapper()
        {
        }

        public Locator Locator
        {
            get
            {
                return fLocator;
            }
            set
            {
                fLocator = value;
                if (value is Locator2 || value == null) {
                    fLocator2 = (Locator2) value;
                }
            }
        }

        /*
        * XMLLocator methods
        */
        public string PublicId
        {
            get
            {
                if (fLocator != null) {
                    return fLocator.PublicId;
                }
                return null;
            }
        }

        public string LiteralSystemId
        {
            get
            {
                if (fLocator != null) {
                    return fLocator.SystemId;
                }
                return null;
            }
        }

        public string BaseSystemId
        {
            get
            {
                return null;
            }
        }

        public string ExpandedSystemId
        {
            get
            {
                return LiteralSystemId;
            }
        }

        public int LineNumber
        {
            get
            {
                if (fLocator != null) {
                    return fLocator.LineNumber;
                }
                return -1;
            }
        }

        public int ColumnNumber
        {
            get
            {
                if (fLocator != null) {
                    return fLocator.ColumnNumber;
                }
                return -1;
            }
        }

        public int CharacterOffset
        {
            get
            {
                return -1;
            }
        }

        public string Encoding
        {
            get
            {
                if (fLocator2 != null) {
                    return fLocator2.Encoding;
                }
                return null;
            }
        }

        public string XMLVersion
        {
            get
            {
                if (fLocator2 != null) {
                    return fLocator2.XMLVersion;
                }
                return null;
            }
        }
    }
}
