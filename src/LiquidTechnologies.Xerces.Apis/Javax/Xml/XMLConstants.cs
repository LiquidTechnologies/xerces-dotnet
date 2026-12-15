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

// $Id: XMLConstants.java 584477 2007-10-14 02:44:03Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/XMLConstants.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml
{
    /// <summary>Utility class to contain basic XML values as constants.</summary>
    public sealed class XMLConstants
    {
        /// <summary>Private constructor to prevent instantiation.</summary>
        private XMLConstants()
        {
        }

        /// <summary>
        /// Namespace URI to use to represent that there is no Namespace.
        ///
        /// Defined by the Namespace specification to be "".
        /// </summary>
        public const string NULL_NS_URI = "";

        /// <summary>
        /// Prefix to use to represent the default XML Namespace.
        ///
        /// Defined by the XML specification to be "".
        /// </summary>
        public const string DEFAULT_NS_PREFIX = "";

        /// <summary>
        /// The official XML Namespace name URI.
        ///
        /// Defined by the XML specification to be
        /// "<c>http://www.w3.org/XML/1998/namespace</c>".
        /// </summary>
        public const string XML_NS_URI = "http://www.w3.org/XML/1998/namespace";

        /// <summary>
        /// The official XML Namespace prefix.
        ///
        /// Defined by the XML specification to be "<c>xml</c>".
        /// </summary>
        public const string XML_NS_PREFIX = "xml";

        /// <summary>
        /// The official XML attribute used for specifying XML Namespace
        /// declarations, <see cref="XMLNS_ATTRIBUTE">XMLConstants.XMLNS_ATTRIBUTE</see>, Namespace name URI.
        ///
        /// Defined by the XML specification to be
        /// "<c>http://www.w3.org/2000/xmlns/</c>".
        /// </summary>
        public const string XMLNS_ATTRIBUTE_NS_URI = "http://www.w3.org/2000/xmlns/";

        /// <summary>
        /// The official XML attribute used for specifying XML Namespace
        /// declarations.
        ///
        /// It is <strong><em>NOT</em></strong> valid to use as a
        /// prefix.  Defined by the XML specification to be
        /// "<c>xmlns</c>".
        /// </summary>
        public const string XMLNS_ATTRIBUTE = "xmlns";

        /// <summary>
        /// W3C XML Schema Namespace URI.
        ///
        /// Defined to be "<c>http://www.w3.org/2001/XMLSchema</c>".
        /// </summary>
        public const string W3C_XML_SCHEMA_NS_URI = "http://www.w3.org/2001/XMLSchema";

        /// <summary>
        /// W3C XML Schema Instance Namespace URI.
        ///
        /// Defined to be "<c>http://www.w3.org/2001/XMLSchema-instance</c>".
        /// </summary>
        public const string W3C_XML_SCHEMA_INSTANCE_NS_URI = "http://www.w3.org/2001/XMLSchema-instance";

        /// <summary>
        /// W3C XPath Datatype Namespace URI.
        ///
        /// Defined to be "<c>http://www.w3.org/2003/11/xpath-datatypes</c>".
        /// </summary>
        public const string W3C_XPATH_DATATYPE_NS_URI = "http://www.w3.org/2003/11/xpath-datatypes";

        /// <summary>
        /// XML Document Type Declaration Namespace URI as an arbitrary value.
        ///
        /// Since not formally defined by any existing standard, arbitrarily define to be "<c>http://www.w3.org/TR/REC-xml</c>".
        /// </summary>
        public const string XML_DTD_NS_URI = "http://www.w3.org/TR/REC-xml";

        /// <summary>
        /// RELAX NG Namespace URI.
        ///
        /// Defined to be "<c>http://relaxng.org/ns/structure/1.0</c>".
        /// </summary>
        public const string RELAXNG_NS_URI = "http://relaxng.org/ns/structure/1.0";

        /// <summary>
        /// Feature for secure processing.
        ///
        /// <ul>
        ///   <li>
        ///     <c>true</c> instructs the implementation to process XML securely.
        ///     This may set limits on XML constructs to avoid conditions such as denial of service attacks.
        ///   </li>
        ///   <li>
        ///     <c>false</c> instructs the implementation to process XML according to the letter of the XML specifications
        ///     ignoring security issues such as limits on XML constructs to avoid conditions such as denial of service attacks.
        ///   </li>
        /// </ul>
        /// </summary>
        public const string FEATURE_SECURE_PROCESSING = "http://javax.xml.XMLConstants/feature/secure-processing";
    }
}
