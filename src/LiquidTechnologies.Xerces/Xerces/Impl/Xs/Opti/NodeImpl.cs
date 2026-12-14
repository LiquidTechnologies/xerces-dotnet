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
// (org/apache/xerces/impl/xs/opti/NodeImpl.java, commit 12a1d295).

using System;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    public class NodeImpl : DefaultNode
    {
        internal string prefix;

        internal string localpart;

        internal string rawname;

        internal string uri;

        internal short nodeType;

        internal bool hidden;

        public NodeImpl()
        {
        }

        public NodeImpl(string prefix, string localpart, string rawname, string uri, short nodeType)
        {
            this.prefix = prefix;
            this.localpart = localpart;
            this.rawname = rawname;
            this.uri = uri;
            this.nodeType = nodeType;
        }

        public override string NodeName
        {
            get
            {
                return rawname;
            }
        }

        public override string NamespaceURI
        {
            get
            {
                return uri;
            }
        }

        public override string Prefix
        {
            get
            {
                return prefix;
            }
        }

        public override string LocalName
        {
            get
            {
                return localpart;
            }
        }

        public override short NodeType
        {
            get
            {
                return nodeType;
            }
        }

        // other methods
        public virtual void SetReadOnly(bool hide, bool deep)
        {
            hidden = hide;
        }

        public virtual bool ReadOnly
        {
            get
            {
                return hidden;
            }
        }

        /// <summary>NON-DOM method for debugging convenience.</summary>
        public override string ToString()
        {
            return "[" + NodeName + ": " + NodeValue + "]";
        }
    }
}
