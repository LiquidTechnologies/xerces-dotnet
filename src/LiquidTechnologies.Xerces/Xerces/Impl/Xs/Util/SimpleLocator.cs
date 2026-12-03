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
// (org/apache/xerces/impl/xs/util/SimpleLocator.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Xs.Util
{
    /// <summary>An XMLLocator implementation used for schema error reporting.</summary>
    public sealed class SimpleLocator : XMLLocator
    {
        private string lsid;

        private string esid;

        private int line;

        private int column;

        private int charOffset;

        public SimpleLocator()
        {
        }

        public SimpleLocator(string lsid, string esid, int line, int column) : this(lsid, esid, line, column, -1)
        {
        }

        public void SetValues(string lsid, string esid, int line, int column)
        {
            SetValues(lsid, esid, line, column, -1);
        }

        public SimpleLocator(string lsid, string esid, int line, int column, int offset)
        {
            this.line = line;
            this.column = column;
            this.lsid = lsid;
            this.esid = esid;
            charOffset = offset;
        }

        public void SetValues(string lsid, string esid, int line, int column, int offset)
        {
            this.line = line;
            this.column = column;
            this.lsid = lsid;
            this.esid = esid;
            charOffset = offset;
        }

        public int LineNumber
        {
            get
            {
                return line;
            }
            set
            {
                this.line = value;
            }
        }

        public int ColumnNumber
        {
            get
            {
                return column;
            }
            set
            {
                this.column = value;
            }
        }

        public int CharacterOffset
        {
            get
            {
                return charOffset;
            }
            set
            {
                charOffset = value;
            }
        }

        public string PublicId
        {
            get
            {
                return null;
            }
            // <seealso cref="LiquidTechnologies.Xerces.Xni.XMLResourceIdentifier.SetPublicId"/>
            set
            {
            }
        }

        public string ExpandedSystemId
        {
            get
            {
                return esid;
            }
            // <seealso cref="LiquidTechnologies.Xerces.Xni.XMLResourceIdentifier.SetExpandedSystemId"/>
            set
            {
                esid = value;
            }
        }

        public string LiteralSystemId
        {
            get
            {
                return lsid;
            }
            // <seealso cref="LiquidTechnologies.Xerces.Xni.XMLResourceIdentifier.SetLiteralSystemId"/>
            set
            {
                lsid = value;
            }
        }

        public string BaseSystemId
        {
            get
            {
                return null;
            }
            // <seealso cref="LiquidTechnologies.Xerces.Xni.XMLResourceIdentifier.SetBaseSystemId"/>
            set
            {
            }
        }

        /// <summary>
        /// Returns the encoding of the current entity.
        /// Since these locators are used in the construction of
        /// XMLParseExceptions, which know nothing about encodings, there is
        /// no point in having this object deal intelligently
        /// with encoding information.
        /// </summary>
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
