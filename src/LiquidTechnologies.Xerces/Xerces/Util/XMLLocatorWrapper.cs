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
// (org/apache/xerces/util/XMLLocatorWrapper.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>A light wrapper around an <c>XMLLocator</c>.</summary>
    public sealed class XMLLocatorWrapper : XMLLocator
    {
        private XMLLocator fLocator = null;

        public XMLLocatorWrapper()
        {
        }

        public XMLLocator Locator
        {
            get
            {
                return fLocator;
            }
            set
            {
                fLocator = value;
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
                    return fLocator.LiteralSystemId;
                }
                return null;
            }
        }

        public string BaseSystemId
        {
            get
            {
                if (fLocator != null) {
                    return fLocator.BaseSystemId;
                }
                return null;
            }
        }

        public string ExpandedSystemId
        {
            get
            {
                if (fLocator != null) {
                    return fLocator.ExpandedSystemId;
                }
                return null;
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
                if (fLocator != null) {
                    return fLocator.CharacterOffset;
                }
                return -1;
            }
        }

        public string Encoding
        {
            get
            {
                if (fLocator != null) {
                    return fLocator.Encoding;
                }
                return null;
            }
        }

        public string XMLVersion
        {
            get
            {
                if (fLocator != null) {
                    return fLocator.XMLVersion;
                }
                return null;
            }
        }
    }
}
