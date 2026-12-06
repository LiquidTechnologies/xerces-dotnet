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
// (org/apache/xerces/impl/xpath/regex/RangeTokenMapFactory.java, commit 12a1d295).

using System;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Impl;

namespace LiquidTechnologies.Xerces.Impl.Xpath.Regex
{
    public sealed class RangeTokenMapFactory
    {
        private static RangeTokenMap xmlMap = null;

        private static RangeTokenMap xml11Map = null;

        [MethodImpl(MethodImplOptions.Synchronized)]
        internal static RangeTokenMap GetXMLTokenMap(short xmlVersion)
        {
            if (xmlVersion == Constants.XML_VERSION_1_0) {
                if (xmlMap == null) {
                    xmlMap = XMLTokenMap.Instance();
                }

                return xmlMap;
            }

            if (xml11Map == null) {
                xml11Map = XML11TokenMap.Instance();
            }
            return xml11Map;
        }
    }
}
