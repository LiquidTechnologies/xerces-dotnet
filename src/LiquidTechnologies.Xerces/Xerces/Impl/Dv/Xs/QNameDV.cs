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
// (org/apache/xerces/impl/dv/xs/QNameDV.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs.Datatypes;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Dv.Xs
{
    /// <summary>Represent the schema type "QName" and "NOTATION"</summary>
    public class QNameDV : TypeValidator
    {
        public override short AllowedFacets
        {
            get
            {
                return (XSSimpleTypeDefinitionConstants.FACET_LENGTH | XSSimpleTypeDefinitionConstants.FACET_MINLENGTH | XSSimpleTypeDefinitionConstants.FACET_MAXLENGTH | XSSimpleTypeDefinitionConstants.FACET_PATTERN | XSSimpleTypeDefinitionConstants.FACET_ENUMERATION | XSSimpleTypeDefinitionConstants.FACET_WHITESPACE);
            }
        }

        public override object GetActualValue(string content, ValidationContext context)
        {

            // "prefix:localpart" or "localpart"
            // get prefix and local part out of content
            string prefix, localpart;
            int colonptr = content.IndexOf(":", StringComparison.Ordinal);
            if (colonptr > 0) {
                prefix = context.GetSymbol(content.Substring(0, colonptr));
                localpart = content.Substring(colonptr+1);
            } else {
                prefix = "";
                localpart = content;
            }

            // both prefix (if any) a nd localpart must be valid NCName
            if (prefix.Length > 0 && !XMLChar.IsValidNCName(prefix))
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "QName"});

            if(!XMLChar.IsValidNCName(localpart))
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{content, "QName"});

            // resove prefix to a uri, report an error if failed
            string uri = context.GetURI(prefix);
            if (prefix.Length > 0 && uri == null)
                throw new InvalidDatatypeValueException("UndeclaredPrefix", new object[]{content, prefix});

            return new XQName(prefix, context.GetSymbol(localpart), context.GetSymbol(content), uri);
        }

        // REVISIT: qname and notation shouldn't support length facets.
        //          now we just return the length of the rawname
        public override int GetDataLength(object value)
        {
            return ((XQName)value).rawname.Length;
        }

        /// <summary>represent QName data</summary>
        private sealed class XQName : QName, XSQName
        {
            /// <summary>Constructs a QName with the specified values.</summary>
            public XQName(string prefix, string localpart, string rawname, string uri)
            {
                SetValues(prefix, localpart, rawname, uri);
            }

            // <init>(String,String,String,String)
            /// <summary>Returns true if the two objects are equal.</summary>
            public override bool Equals(object @object)
            {
                if (@object is QName) {
                    QName qname = (QName)@object;
                    return uri == qname.uri && localpart == qname.localpart;
                }
                return false;
            }

            // equals(Object):boolean
            public override string ToString()
            {
                return rawname;
            }

            public LiquidTechnologies.Apis.Javax.Xml.Namespace.QName JAXPQName
            {
                get
                {
                    return new LiquidTechnologies.Apis.Javax.Xml.Namespace.QName(uri, localpart, prefix);
                }
            }

            public QName XNIQName
            {
                get
                {
                    return this;
                }
            }

            /// <summary>PORT: Java overrides equals(Object) only and keeps Object.hashCode().</summary>
            public override int GetHashCode()
            {
                return base.GetHashCode();
            }
        }
    }
}
