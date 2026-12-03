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
// (org/apache/xerces/impl/dv/xs/HexBinaryDV.java, commit d1046958).

using System;
using System.Runtime.CompilerServices;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Util;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Represent the schema type "hexBinary"</summary>
    public class HexBinaryDV : TypeValidator
    {
        public override short AllowedFacets
        {
            get
            {
                return (XSSimpleTypeDefinitionConstants.FACET_LENGTH | XSSimpleTypeDefinitionConstants.FACET_MINLENGTH | XSSimpleTypeDefinitionConstants.FACET_MAXLENGTH | XSSimpleTypeDefinitionConstants.FACET_PATTERN | XSSimpleTypeDefinitionConstants.FACET_ENUMERATION | XSSimpleTypeDefinitionConstants.FACET_WHITESPACE );
            }
        }

        public override object GetActualValue(string content, ValidationContext context)
        {
            sbyte[] decoded = HexBin.Decode(content);
            if (decoded == null)
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "hexBinary"});

            return new XHex(decoded);
        }

        // length of a binary type is the number of bytes
        public override int GetDataLength(object value)
        {
            return ((XHex)value).Length;
        }

        private sealed class XHex : ByteListImpl
        {
            public XHex(sbyte[] data) : base(data)
            {
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            public override string ToString()
            {
                if (canonical == null) {
                    canonical = HexBin.Encode(data);
                }
                return canonical;
            }

            public override bool Equals(object obj)
            {
                if (!(obj is XHex))
                    return false;
                sbyte[] odata = ((XHex)obj).data;
                int len = data.Length;
                if (len != odata.Length)
                    return false;
                for (int i = 0; i < len; i++) {
                    if (data[i] != odata[i])
                        return false;
                }
                return true;
            }

            public override int GetHashCode()
            {
                int hash = 0;
                for (int i = 0; i < data.Length; ++i) {
                    hash = hash * 37 + (((int) data[i]) & 0xff);
                }
                return hash;
            }
        }
    }
}
