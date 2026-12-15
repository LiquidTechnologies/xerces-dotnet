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
// (org/apache/xerces/util/DOMInputSource.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>An <c>XMLInputSource</c> analogue to <c>javax.xml.transform.dom.DOMSource</c>.</summary>
    public sealed class DOMInputSource : XMLInputSource
    {
        private Node fNode;

        public DOMInputSource() : this(null)
        {
        }

        public DOMInputSource(Node node) : base(null, GetSystemIdFromNode(node), null)
        {

            fNode = node;
        }

        public DOMInputSource(Node node, string systemId) : base(null, systemId, null)
        {

            fNode = node;
        }

        public Node Node
        {
            get
            {
                return fNode;
            }
            set
            {
                fNode = value;
            }
        }

        private static string GetSystemIdFromNode(Node node)
        {
            if (node != null) {
                try {
                    return node.BaseURI;
                }
                // PORT: Java catches NoSuchMethodError here (a DOM Level 2 implementation without
                // getBaseURI). .NET has no equivalent; the catch below covers any failure.
                // There was a failure for some other reason
                // Ignore it as well.
                catch (Exception) {
                    return null;
                }
            }
            return null;
        }
    }
}
