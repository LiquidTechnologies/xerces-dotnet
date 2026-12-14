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

// $Id: OutputKeys.java 569994 2007-08-27 04:28:57Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/OutputKeys.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform
{
    /// <summary>
    /// Provides string constants that can be used to set
    /// output properties for a Transformer, or to retrieve
    /// output properties from a Transformer or Templates object.
    /// All the fields in this class are read-only.
    /// </summary>
    public class OutputKeys
    {
        /// <summary>
        /// Default constructor is private on purpose.  This class is
        /// only for static variable access, and should never be constructed.
        /// </summary>
        private OutputKeys()
        {
        }

        /// <summary>
        /// method = "xml" | "html" | "text" | <var>expanded name</var>.
        ///
        /// The value of the method property identifies the overall method that
        /// should be used for outputting the result tree.  Other non-namespaced
        /// values may be used, such as "xhtml", but, if accepted, the handling
        /// of such values is implementation defined.  If any of the method values
        /// are not accepted and are not namespace qualified,
        /// then <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Transformer.SetOutputProperty"/>
        /// or <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Transformer.SetOutputProperties"/> will
        /// throw a <see cref="ArgumentException"/>.
        /// </summary>
        public const string METHOD = "method";

        /// <summary>
        /// version = <var>nmtoken</var>.
        ///
        /// <c>version</c> specifies the version of the output
        /// method.
        /// When the output method is "xml", the version value specifies the
        /// version of XML to be used for outputting the result tree. The default
        /// value for the xml output method is 1.0. When the output method is
        /// "html", the version value indicates the version of the HTML.
        /// The default value for the xml output method is 4.0, which specifies
        /// that the result should be output as HTML conforming to the HTML 4.0
        /// Recommendation [HTML].  If the output method is "text", the version
        /// property is ignored.
        /// </summary>
        public const string VERSION = "version";

        /// <summary>
        /// encoding = <var>string</var>.
        ///
        /// <c>encoding</c> specifies the preferred character
        /// encoding that the Transformer should use to encode sequences of
        /// characters as sequences of bytes. The value of the encoding property should be
        /// treated case-insensitively. The value must only contain characters in
        /// the range #x21 to #x7E (i.e., printable ASCII characters). The value
        /// should either be a <c>charset</c> registered with the Internet
        /// Assigned Numbers Authority <a href="#IANA">[IANA]</a>,
        /// <a href="#RFC2278">[RFC2278]</a> or start with <c>X-</c>.
        /// </summary>
        public const string ENCODING = "encoding";

        /// <summary>
        /// omit-xml-declaration = "yes" | "no".
        ///
        /// <c>omit-xml-declaration</c> specifies whether the XSLT
        /// processor should output an XML declaration; the value must be
        /// <c>yes</c> or <c>no</c>.
        /// </summary>
        public const string OMIT_XML_DECLARATION = "omit-xml-declaration";

        /// <summary>
        /// standalone = "yes" | "no".
        ///
        /// <c>standalone</c> specifies whether the Transformer
        /// should output a standalone document declaration; the value must be
        /// <c>yes</c> or <c>no</c>.
        /// </summary>
        public const string STANDALONE = "standalone";

        /// <summary>
        /// doctype-public = <var>string</var>.
        /// See the documentation for the <see cref="DOCTYPE_SYSTEM"/> property
        /// for a description of what the value of the key should be.
        /// </summary>
        public const string DOCTYPE_PUBLIC = "doctype-public";

        /// <summary>
        /// doctype-system = <var>string</var>.
        /// <c>doctype-system</c> specifies the system identifier
        /// to be used in the document type declaration.
        /// If the doctype-system property is specified, the xml output method
        /// should output a document type declaration immediately before the first
        /// element. The name following &lt;!DOCTYPE should be the name of the first
        /// element. If doctype-public property is also specified, then the xml
        /// output method should output PUBLIC followed by the public identifier
        /// and then the system identifier; otherwise, it should output SYSTEM
        /// followed by the system identifier. The internal subset should be empty.
        /// The value of the doctype-public property should be ignored unless the doctype-system
        /// property is specified.
        /// If the doctype-public or doctype-system properties are specified,
        /// then the html output method should output a document type declaration
        /// immediately before the first element. The name following &lt;!DOCTYPE
        /// should be HTML or html. If the doctype-public property is specified,
        /// then the output method should output PUBLIC followed by the specified
        /// public identifier; if the doctype-system property is also specified,
        /// it should also output the specified system identifier following the
        /// public identifier. If the doctype-system property is specified but
        /// the doctype-public property is not specified, then the output method
        /// should output SYSTEM followed by the specified system identifier.
        ///
        /// <c>doctype-system</c> specifies the system identifier
        /// to be used in the document type declaration.
        /// </summary>
        public const string DOCTYPE_SYSTEM = "doctype-system";

        /// <summary>
        /// cdata-section-elements = <var>expanded names</var>.
        ///
        /// <c>cdata-section-elements</c> specifies a whitespace delimited
        /// list of the names of elements whose text node children should be output
        /// using CDATA sections. Note that these names must use the format
        /// described in the section Qualfied Name Representation in
        /// <see cref="javax.xml.transform"/>.
        /// </summary>
        public const string CDATA_SECTION_ELEMENTS = "cdata-section-elements";

        /// <summary>
        /// indent = "yes" | "no".
        ///
        /// <c>indent</c> specifies whether the Transformer may
        /// add additional whitespace when outputting the result tree; the value
        /// must be <c>yes</c> or <c>no</c>.  
        /// </summary>
        public const string INDENT = "indent";

        /// <summary>
        /// media-type = <var>string</var>.
        ///
        /// <c>media-type</c> specifies the media type (MIME
        /// content type) of the data that results from outputting the result
        /// tree. The <c>charset</c> parameter should not be specified
        /// explicitly; instead, when the top-level media type is
        /// <c>text</c>, a <c>charset</c> parameter should be added
        /// according to the character encoding actually used by the output
        /// method.  
        /// </summary>
        public const string MEDIA_TYPE = "media-type";
    }
}
