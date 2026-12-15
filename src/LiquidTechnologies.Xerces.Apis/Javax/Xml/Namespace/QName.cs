/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// $Id: QName.java 754581 2009-03-15 01:32:39Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/namespace/QName.java, commit 12a1d295).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Namespace
{
    /// <summary>
    /// <c>QName</c> represents a <strong>qualified name</strong>
    /// as defined in the XML specifications: <a
    /// href="http://www.w3.org/TR/xmlschema-2/#QName">XML Schema Part2:
    /// Datatypes specification</a>, <a
    /// href="http://www.w3.org/TR/REC-xml-names/#ns-qualnames">Namespaces
    /// in XML</a>, <a
    /// href="http://www.w3.org/XML/xml-names-19990114-errata">Namespaces
    /// in XML Errata</a>.
    ///
    /// The value of a <c>QName</c> contains a <strong>Namespace
    /// URI</strong>, <strong>local part</strong> and
    /// <strong>prefix</strong>.
    ///
    /// The prefix is included in <c>QName</c> to retain lexical
    /// information <strong><em>when present</em></strong> in an <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Source">XML input source</see>. The prefix is
    /// <strong><em>NOT</em></strong> used in <see cref="Equals">QName.equals(Object)</see> or to compute the <see cref="HashCode">QName.hashCode()</see>.  Equality and the hash code are defined using
    /// <strong><em>only</em></strong> the Namespace URI and local part.
    ///
    /// If not specified, the Namespace URI is set to <see cref="XMLConstants.NULL_NS_URI">XMLConstants.NULL_NS_URI</see>.
    /// If not specified, the prefix is set to <see cref="XMLConstants.DEFAULT_NS_PREFIX">XMLConstants.DEFAULT_NS_PREFIX</see>.
    ///
    /// <c>QName</c> is immutable.
    /// </summary>
    [Serializable]
    public class QName
    {
        /// <summary>Namespace URI of this <c>QName</c>.</summary>
        private readonly string namespaceURI;

        /// <summary>local part of this <c>QName</c>.</summary>
        private readonly string localPart;

        /// <summary>prefix of this <c>QName</c>.</summary>
        private string prefix;

        /// <summary><c>String</c> representation of this <c>QName</c>.</summary>
        private string? qNameAsString;

        /// <summary>
        /// <c>QName</c> constructor specifying the Namespace URI
        /// and local part.
        ///
        /// If the Namespace URI is <c>null</c>, it is set to
        /// <see cref="XMLConstants.NULL_NS_URI">XMLConstants.NULL_NS_URI</see>.  This value represents no
        /// explicitly defined Namespace as defined by the <a
        /// href="http://www.w3.org/TR/REC-xml-names/#ns-qualnames">Namespaces
        /// in XML</a> specification.  This action preserves compatible
        /// behavior with QName 1.0.  Explicitly providing the <see cref="XMLConstants.NULL_NS_URI">XMLConstants.NULL_NS_URI</see> value is the preferred coding
        /// style.
        ///
        /// If the local part is <c>null</c> an
        /// <c>IllegalArgumentException</c> is thrown.
        /// A local part of "" is allowed to preserve
        /// compatible behavior with QName 1.0. 
        ///
        /// When using this constructor, the prefix is set to <see cref="XMLConstants.DEFAULT_NS_PREFIX">XMLConstants.DEFAULT_NS_PREFIX</see>.
        ///
        /// The Namespace URI is not validated as a
        /// <a href="http://www.ietf.org/rfc/rfc2396.txt">URI reference</a>.
        /// The local part is not validated as a
        /// <a href="http://www.w3.org/TR/REC-xml-names/#NT-NCName">NCName</a>
        /// as specified in <a href="http://www.w3.org/TR/REC-xml-names/">Namespaces
        /// in XML</a>.
        /// </summary>
        /// <param name="namespaceURI">Namespace URI of the <c>QName</c></param>
        /// <param name="localPart">local part of the <c>QName</c></param>
        /// <seealso cref="QName"/>
        public QName(string? namespaceURI, string localPart) : this(namespaceURI, localPart, XMLConstants.DEFAULT_NS_PREFIX)
        {
        }

        /// <summary>
        /// <c>QName</c> constructor specifying the Namespace URI,
        /// local part and prefix.
        ///
        /// If the Namespace URI is <c>null</c>, it is set to
        /// <see cref="XMLConstants.NULL_NS_URI">XMLConstants.NULL_NS_URI</see>.  This value represents no
        /// explicitly defined Namespace as defined by the <a
        /// href="http://www.w3.org/TR/REC-xml-names/#ns-qualnames">Namespaces
        /// in XML</a> specification.  This action preserves compatible
        /// behavior with QName 1.0.  Explicitly providing the <see cref="XMLConstants.NULL_NS_URI">XMLConstants.NULL_NS_URI</see> value is the preferred coding
        /// style.
        ///
        /// If the local part is <c>null</c> an
        /// <c>IllegalArgumentException</c> is thrown.
        /// A local part of "" is allowed to preserve
        /// compatible behavior with QName 1.0. 
        ///
        /// If the prefix is <c>null</c>, an
        /// <c>IllegalArgumentException</c> is thrown.  Use <see cref="XMLConstants.DEFAULT_NS_PREFIX">XMLConstants.DEFAULT_NS_PREFIX</see> to explicitly indicate that no
        /// prefix is present or the prefix is not relevant.
        ///
        /// The Namespace URI is not validated as a
        /// <a href="http://www.ietf.org/rfc/rfc2396.txt">URI reference</a>.
        /// The local part and prefix are not validated as a
        /// <a href="http://www.w3.org/TR/REC-xml-names/#NT-NCName">NCName</a>
        /// as specified in <a href="http://www.w3.org/TR/REC-xml-names/">Namespaces
        /// in XML</a>.
        /// </summary>
        /// <param name="namespaceURI">Namespace URI of the <c>QName</c></param>
        /// <param name="localPart">local part of the <c>QName</c></param>
        /// <param name="prefix">prefix of the <c>QName</c></param>
        public QName(string? namespaceURI, string localPart, string prefix)
        {

            // map null Namespace URI to default to preserve compatibility with QName 1.0
            if (namespaceURI == null) {
                this.namespaceURI = XMLConstants.NULL_NS_URI;
            } else {
                this.namespaceURI = namespaceURI;
            }

            // local part is required.  "" is allowed to preserve compatibility with QName 1.0
            if (localPart == null) {
                throw new ArgumentException("local part cannot be \"null\" when creating a QName");
            }
            this.localPart = localPart;

            // prefix is required
            if (prefix == null) {
                throw new ArgumentException("prefix cannot be \"null\" when creating a QName");
            }
            this.prefix = prefix;
        }

        /// <summary>
        /// <c>QName</c> constructor specifying the local part.
        ///
        /// If the local part is <c>null</c> an
        /// <c>IllegalArgumentException</c> is thrown.
        /// A local part of "" is allowed to preserve
        /// compatible behavior with QName 1.0. 
        ///
        /// When using this constructor, the Namespace URI is set to
        /// <see cref="XMLConstants.NULL_NS_URI">XMLConstants.NULL_NS_URI</see> and the prefix is set to <see cref="XMLConstants.DEFAULT_NS_PREFIX">XMLConstants.DEFAULT_NS_PREFIX</see>.
        ///
        /// <em>In an XML context, all Element and Attribute names exist
        /// in the context of a Namespace.  Making this explicit during the
        /// construction of a <c>QName</c> helps prevent hard to
        /// diagnosis XML validity errors.  The constructors <see cref="QName(String">namespaceURI, String localPart) QName(String
        /// namespaceURI, String localPart)</see> and
        /// <see cref="QName(String">namespaceURI, String localPart, String prefix)</see>
        /// are preferred.</em>
        ///
        /// The local part is not validated as a
        /// <a href="http://www.w3.org/TR/REC-xml-names/#NT-NCName">NCName</a>
        /// as specified in <a href="http://www.w3.org/TR/REC-xml-names/">Namespaces
        /// in XML</a>.
        /// </summary>
        /// <param name="localPart">local part of the <c>QName</c></param>
        /// <seealso cref="QName"/>
        /// <seealso cref="QName"/>
        public QName(string localPart) : this(XMLConstants.NULL_NS_URI, localPart, XMLConstants.DEFAULT_NS_PREFIX)
        {
        }

        /// <summary>Get the Namespace URI of this <c>QName</c>.</summary>
        /// <returns>Namespace URI of this <c>QName</c></returns>
        public virtual string NamespaceURI
        {
            get
            {
                return namespaceURI;
            }
        }

        /// <summary>Get the local part of this <c>QName</c>.</summary>
        /// <returns>local part of this <c>QName</c></returns>
        public virtual string LocalPart
        {
            get
            {
                return localPart;
            }
        }

        /// <summary>
        /// Get the prefix of this <c>QName</c>.
        ///
        /// The prefix assigned to a <c>QName</c> might
        /// <strong><em>NOT</em></strong> be valid in a different
        /// context. For example, a <c>QName</c> may be assigned a
        /// prefix in the context of parsing a document but that prefix may
        /// be invalid in the context of a different document.
        /// </summary>
        /// <returns>prefix of this <c>QName</c></returns>
        public virtual string Prefix
        {
            get
            {
                return prefix;
            }
        }

        /// <summary>
        /// Test this <c>QName</c> for equality with another
        /// <c>Object</c>.
        ///
        /// If the <c>Object</c> to be tested is not a
        /// <c>QName</c> or is <c>null</c>, then this method
        /// returns <c>false</c>.
        ///
        /// Two <c>QName</c>s are considered equal if and only if
        /// both the Namespace URI and local part are equal. This method
        /// uses <c>String.equals()</c> to check equality of the
        /// Namespace URI and local part. The prefix is
        /// <strong><em>NOT</em></strong> used to determine equality.
        ///
        /// This method satisfies the general contract of <see cref="object.Equals">Object.equals(Object)</see>
        /// </summary>
        /// <param name="objectToTest">
        /// the <c>Object</c> to test for
        /// equality with this <c>QName</c>
        /// </param>
        /// <returns>
        /// <c>true</c> if the given <c>Object</c> is
        /// equal to this <c>QName</c> else <c>false</c>
        /// </returns>
        public sealed override bool Equals(object? objectToTest)
        {
            // Is this the same object?
            if (objectToTest == this) {
                return true;
            }
            // Is this a QName?
            if (objectToTest is QName) {
                QName qName = (QName) objectToTest;
                return localPart.Equals(qName.localPart, StringComparison.Ordinal) && namespaceURI.Equals(qName.namespaceURI, StringComparison.Ordinal);
            }
            return false;
        }

        /// <summary>
        /// Generate the hash code for this <c>QName</c>.
        ///
        /// The hash code is calculated using both the Namespace URI and
        /// the local part of the <c>QName</c>.  The prefix is
        /// <strong><em>NOT</em></strong> used to calculate the hash
        /// code.
        ///
        /// This method satisfies the general contract of <see cref="object.HashCode">Object.hashCode()</see>.
        /// </summary>
        /// <returns>hash code for this <c>QName</c> <c>Object</c></returns>
        public sealed override int GetHashCode()
        {
            return namespaceURI.GetHashCode() ^ localPart.GetHashCode();
        }

        /// <summary>
        /// <c>String</c> representation of this
        /// <c>QName</c>.
        ///
        /// The commonly accepted way of representing a <c>QName</c>
        /// as a <c>String</c> was <a href="http://jclark.com/xml/xmlns.htm">defined</a>
        /// by James Clark.  Although this is not a <em>standard</em>
        /// specification, it is in common use,  e.g. <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Transformer.SetParameter(String">name, Object value)</see>.
        /// This implementation represents a <c>QName</c> as:
        /// "{" + Namespace URI + "}" + local part.  If the Namespace URI
        /// <c>.equals(XMLConstants.NULL_NS_URI)</c>, only the
        /// local part is returned.  An appropriate use of this method is
        /// for debugging or logging for human consumption.
        ///
        /// Note the prefix value is <strong><em>NOT</em></strong>
        /// returned as part of the <c>String</c> representation.
        ///
        /// This method satisfies the general contract of <see cref="object.ToString">Object.toString()</see>.
        /// </summary>
        /// <returns><c>String</c> representation of this <c>QName</c></returns>
        public override string ToString()
        {
            string? _qNameAsString = qNameAsString;
            if (_qNameAsString == null) {
                int nsLength = namespaceURI.Length;
                if (nsLength == 0) {
                    _qNameAsString = localPart;
                }
                else {
                    StringBuilder buffer = new StringBuilder(nsLength + localPart.Length + 2);
                    buffer.Append('{');
                    buffer.Append(namespaceURI);
                    buffer.Append('}');
                    buffer.Append(localPart);
                    _qNameAsString = buffer.ToString();
                }
                qNameAsString = _qNameAsString;
            }
            return _qNameAsString;
        }

        /// <summary>
        /// <c>QName</c> derived from parsing the formatted
        /// <c>String</c>.
        ///
        /// If the <c>String</c> is <c>null</c> or does not conform to
        /// <see cref="ToString">QName.toString()</see> formatting, an
        /// <c>IllegalArgumentException</c> is thrown.
        ///
        /// <em>The <c>String</c> <strong>MUST</strong> be in the
        /// form returned by <see cref="ToString">QName.toString()</see>.</em>
        ///
        /// The commonly accepted way of representing a <c>QName</c>
        /// as a <c>String</c> was <a href="http://jclark.com/xml/xmlns.htm">defined</a>
        /// by James Clark.  Although this is not a <em>standard</em>
        /// specification, it is in common use,  e.g. <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Transformer.SetParameter(String">name, Object value)</see>.
        /// This implementation parses a <c>String</c> formatted
        /// as: "{" + Namespace URI + "}" + local part.  If the Namespace
        /// URI <c>.equals(XMLConstants.NULL_NS_URI)</c>, only the
        /// local part should be provided.
        ///
        /// The prefix value <strong><em>CANNOT</em></strong> be
        /// represented in the <c>String</c> and will be set to
        /// <see cref="XMLConstants.DEFAULT_NS_PREFIX">XMLConstants.DEFAULT_NS_PREFIX</see>.
        ///
        /// This method does not do full validation of the resulting
        /// <c>QName</c>.
        /// The Namespace URI is not validated as a
        /// <a href="http://www.ietf.org/rfc/rfc2396.txt">URI reference</a>.
        /// The local part is not validated as a
        /// <a href="http://www.w3.org/TR/REC-xml-names/#NT-NCName">NCName</a>
        /// as specified in
        /// <a href="http://www.w3.org/TR/REC-xml-names/">Namespaces in XML</a>.
        /// </summary>
        /// <param name="qNameAsString">
        /// <c>String</c> representation
        /// of the <c>QName</c>
        /// </param>
        /// <returns><c>QName</c> corresponding to the given <c>String</c></returns>
        /// <seealso cref="ToString"/>
        public static QName ValueOf(string qNameAsString)
        {

            // null is not valid
            if (qNameAsString == null) {
                throw new ArgumentException("cannot create QName from \"null\" or \"\" String");
            }

            // "" local part is valid to preserve compatible behavior with QName 1.0
            if (qNameAsString.Length == 0) {
                return new QName(
                    XMLConstants.NULL_NS_URI,
                    qNameAsString,
                    XMLConstants.DEFAULT_NS_PREFIX);
            }

            // local part only?
            if (qNameAsString[0] != '{') {
                return new QName(
                    XMLConstants.NULL_NS_URI,
                    qNameAsString,
                    XMLConstants.DEFAULT_NS_PREFIX);
            }

            // Namespace URI improperly specified?
            if (qNameAsString.StartsWith("{" + XMLConstants.NULL_NS_URI + "}", StringComparison.Ordinal)) {
                throw new ArgumentException(
                    "Namespace URI .equals(XMLConstants.NULL_NS_URI), "
                    + ".equals(\"" + XMLConstants.NULL_NS_URI + "\"), "
                    + "only the local part, "
                    + "\"" + qNameAsString.Substring(2 + XMLConstants.NULL_NS_URI.Length) + "\", "
                    + "should be provided.");
            }

            // Namespace URI and local part specified
            int endOfNamespaceURI = qNameAsString.IndexOf('}');
            if (endOfNamespaceURI == -1) {
                throw new ArgumentException(
                    "cannot create QName from \""
                        + qNameAsString
                        + "\", missing closing \"}\"");
            }
            return new QName(
                qNameAsString.Substring(1, endOfNamespaceURI - 1),
                qNameAsString.Substring(endOfNamespaceURI + 1),
                XMLConstants.DEFAULT_NS_PREFIX);
        }
    }
}
