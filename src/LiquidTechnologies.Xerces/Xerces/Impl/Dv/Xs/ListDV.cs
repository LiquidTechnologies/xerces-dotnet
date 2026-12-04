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
// (org/apache/xerces/impl/dv/xs/ListDV.java, commit d1046958).

using System;
using System.Runtime.CompilerServices;
using System.Text;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Represent the schema list types</summary>
    public class ListDV : TypeValidator
    {
        public override short AllowedFacets
        {
            get
            {
                return (XSSimpleTypeDefinitionConstants.FACET_LENGTH | XSSimpleTypeDefinitionConstants.FACET_MINLENGTH | XSSimpleTypeDefinitionConstants.FACET_MAXLENGTH | XSSimpleTypeDefinitionConstants.FACET_PATTERN | XSSimpleTypeDefinitionConstants.FACET_ENUMERATION | XSSimpleTypeDefinitionConstants.FACET_WHITESPACE );
            }
        }

        // this method should never be called: XSSimpleTypeDecl is responsible for
        // calling the item type for the convertion
        public override object GetActualValue(string content, ValidationContext context)
        {
            return content;
        }

        // length of a list type is the number of items in the list
        public override int GetDataLength(object value)
        {
            return ((ListData)value).Length;
        }

        internal sealed class ListData : AbstractList, ObjectList
        {
            internal readonly object[] data;

            private string canonical;

            public ListData(object[] data)
            {
                this.data = data;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            public override string ToString()
            {
                if (canonical == null) {
                    int len = data.Length;
                    StringBuilder buf = new StringBuilder();
                    if (len > 0) {
                        buf.Append(LiquidTechnologies.Xerces.Compat.JavaString.ValueOf(data[0]));
                    }
                    for (int i = 1; i < len; i++) {
                        buf.Append(' ');
                        buf.Append(LiquidTechnologies.Xerces.Compat.JavaString.ValueOf(data[i]));
                    }
                    canonical = buf.ToString();
                }
                return canonical;
            }

            public int Length
            {
                get
                {
                    return data.Length;
                }
            }

            public override bool Equals(object obj)
            {
                if (!(obj is ListData))
                    return false;
                object[] odata = ((ListData)obj).data;

                int count = data.Length;
                if (count != odata.Length)
                    return false;

                for (int i = 0 ; i < count ; i++) {
                    if (!data[i].Equals(odata[i]))
                        return false;
                }//end of loop

                //everything went fine.
                return true;
            }

            public override int GetHashCode()
            {
                int hash = 0;
                for (int i = 0; i < data.Length; ++i) {
                    hash ^= data[i].JavaHashCode();
                }
                return hash;
            }

            public override bool Contains(object item)
            {
                for (int i = 0;i < data.Length; i++) {
                    if (item == data[i]) {
                        return true;
                    }
                }
                return false;
            }

            public object Item(int index)
            {
                if (index < 0 || index >= data.Length) {
                    return null;
                }
                return data[index];
            }

            /*
            * List methods
            */
            public override object Get(int index)
            {
                if (index >= 0 && index < data.Length) {
                    return data[index];
                }
                throw new ArgumentOutOfRangeException("Index: " + index);
            }

            public override int Size()
            {
                return Length;
            }
        }
    }
}
