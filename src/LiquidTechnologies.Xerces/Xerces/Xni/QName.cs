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
// (org/apache/xerces/xni/QName.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Xni
{
    /// <summary>
    /// A structure that holds the components of an XML Namespaces qualified
    /// name.
    ///
    /// To be used correctly, the strings must be identical references for
    /// equal strings. Within the parser, these values are considered symbols
    /// and should always be retrieved from the <c>SymbolTable</c>.
    ///
    /// </summary>
    public class QName
    {
        //
        // Data
        //
        /// <summary>The qname's prefix. For example, the prefix for the qname "a:foo" is "a".</summary>
        public string prefix;

        /// <summary>The qname's local part. For example, the localpart for the qname "a:foo" is "foo".</summary>
        public string localpart;

        /// <summary>The qname's raw name. For example, the rawname for the qname "a:foo" is "a:foo".</summary>
        public string rawname;

        /// <summary>
        /// The URI to which the qname's prefix is bound. This binding must be
        /// performed by a XML Namespace-aware processor.
        /// </summary>
        public string uri;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public QName()
        {
            Clear();
        }

        // <init>()
        /// <summary>Constructs a QName with the specified values.</summary>
        /// <param name="prefix">the qname prefix (e.g. "a")</param>
        /// <param name="localpart">the qname local part (e.g. "foo")</param>
        /// <param name="rawname">the qname raw name (e.g. "a:foo")</param>
        /// <param name="uri">the URI binding (e.g. "http://foo.com/mybinding")</param>
        public QName(string prefix, string localpart, string rawname, string uri)
        {
            SetValues(prefix, localpart, rawname, uri);
        }

        // <init>(String,String,String,String)
        /// <summary>Constructs a copy of the specified QName.</summary>
        /// <param name="qname">the qualified name</param>
        public QName(QName qname)
        {
            SetValues(qname);
        }

        // <init>(QName)
        
        //
        // Public methods
        //
        /// <summary>Convenience method to set the values of the qname components.</summary>
        /// <param name="qname">the qualified name to be copied</param>
        public virtual void SetValues(QName qname)
        {
            prefix = qname.prefix;
            localpart = qname.localpart;
            rawname = qname.rawname;
            uri = qname.uri;
        }

        // setValues(QName)
        /// <summary>Convenience method to set the values of the qname components.</summary>
        /// <param name="prefix">the qname prefix. (e.g. "a")</param>
        /// <param name="localpart">the qname local part. (e.g. "foo")</param>
        /// <param name="rawname">the qname raw name. (e.g. "a:foo")</param>
        /// <param name="uri">the URI binding. (e.g. "http://foo.com/mybinding")</param>
        public virtual void SetValues(string prefix, string localpart, string rawname, string uri)
        {
            this.prefix = prefix;
            this.localpart = localpart;
            this.rawname = rawname;
            this.uri = uri;
        }

        // setValues(String,String,String,String)
        /// <summary>Clears the values of the qname components.</summary>
        public virtual void Clear()
        {
            prefix = null;
            localpart = null;
            rawname = null;
            uri = null;
        }

        // clear()
        
        //
        // Cloneable methods
        //
        /// <summary>Returns a clone of this object.</summary>
        /// <returns>a clone of this object</returns>
        public virtual object Clone()
        {
            return new QName(this);
        }

        // clone():Object
        
        //
        // Object methods
        //
        /// <summary>Returns the hashcode for this object.</summary>
        /// <returns>the hashcode for this object</returns>
        public override int GetHashCode()
        {
            if (uri != null) {
                return uri.JavaHashCode() +
                    ((localpart != null) ? localpart.JavaHashCode() : 0);
            }
            return (rawname != null) ? rawname.JavaHashCode() : 0;
        }

        // hashCode():int
        /// <summary>Returns true if the two objects are equal.</summary>
        /// <returns>true if the two objects are equal</returns>
        public override bool Equals(object @object)
        {
            if (@object is QName) {
                QName qname = (QName)@object;
                if (qname.uri != null) {
                    return uri == qname.uri && localpart == qname.localpart;
                }
                else if (uri == null) {
                    return rawname == qname.rawname;
                }
                // fall through and return not equal
            }
            return false;
        }

        // equals(Object):boolean
        /// <summary>Returns a string representation of this object.</summary>
        /// <returns>a string representation of this object</returns>
        public override string ToString()
        {

            StringBuilder str = new StringBuilder();
            bool comma = false;
            if (prefix != null) {
                str.Append("prefix=\"").Append(prefix).Append('"');
                comma = true;
            }
            if (localpart != null) {
                if (comma) {
                    str.Append(',');
                }
                str.Append("localpart=\"").Append(localpart).Append('"');
                comma = true;
            }
            if (rawname != null) {
                if (comma) {
                    str.Append(',');
                }
                str.Append("rawname=\"").Append(rawname).Append('"');
                comma = true;
            }
            if (uri != null) {
                if (comma) {
                    str.Append(',');
                }
                str.Append("uri=\"").Append(uri).Append('"');
            }
            return str.ToString();
        }

        // toString():String
    }
}
