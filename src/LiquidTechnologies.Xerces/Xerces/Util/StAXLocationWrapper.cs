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
// (org/apache/xerces/util/StAXLocationWrapper.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// A light wrapper around a StAX location. This is useful
    /// when bridging between StAX and XNI components.
    /// </summary>
    public sealed class StAXLocationWrapper : XMLLocator
    {
        private Location fLocation = null;

        public StAXLocationWrapper()
        {
        }

        public Location Location
        {
            get
            {
                return fLocation;
            }
            set
            {
                fLocation = value;
            }
        }

        /*
        * XMLLocator methods
        */
        public string PublicId
        {
            get
            {
                if (fLocation != null) {
                    return fLocation.PublicId;
                }
                return null;
            }
        }

        public string LiteralSystemId
        {
            get
            {
                if (fLocation != null) {
                    return fLocation.SystemId;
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
                if (fLocation != null) {
                    return fLocation.LineNumber;
                }
                return -1;
            }
        }

        public int ColumnNumber
        {
            get
            {
                if (fLocation != null) {
                    return fLocation.ColumnNumber;
                }
                return -1;
            }
        }

        public int CharacterOffset
        {
            get
            {
                if (fLocation != null) {
                    return fLocation.CharacterOffset;
                }
                return -1;
            }
        }

        public string Encoding
        {
            get
            {
                return null;
            }
        }

        public string XMLVersion
        {
            get
            {
                return null;
            }
        }
    }
}
