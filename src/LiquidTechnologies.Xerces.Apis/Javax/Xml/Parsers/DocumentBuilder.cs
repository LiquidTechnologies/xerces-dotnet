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

// $Id: DocumentBuilder.java 584483 2007-10-14 02:54:48Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/parsers/DocumentBuilder.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers
{
    /// <summary>
    /// Defines the API to obtain DOM Document instances from an XML
    /// document. Using this class, an application programmer can obtain a
    /// <see cref="Document"/> from XML.
    ///
    /// An instance of this class can be obtained from the
    /// <see cref="DocumentBuilderFactory.NewDocumentBuilder"/> method. Once
    /// an instance of this class is obtained, XML can be parsed from a
    /// variety of input sources. These input sources are InputStreams,
    /// Files, URLs, and SAX InputSources.
    ///
    /// Note that this class reuses several classes from the SAX API. This
    /// does not require that the implementor of the underlying DOM
    /// implementation use a SAX parser to parse XML document into a
    /// <c>Document</c>. It merely requires that the implementation
    /// communicate with the application using these existing APIs.
    /// </summary>
    public abstract class DocumentBuilder
    {
        private static readonly bool DEBUG = false;

        /// <summary>Protected constructor</summary>
        protected internal DocumentBuilder()
        {
        }

        /// <summary>
        /// Reset this <c>DocumentBuilder</c> to its original configuration.
        ///
        /// <c>DocumentBuilder</c> is reset to the same state as when it was created with
        /// <see cref="DocumentBuilderFactory.NewDocumentBuilder"/>.
        /// <c>reset()</c> is designed to allow the reuse of existing <c>DocumentBuilder</c>s
        /// thus saving resources associated with the creation of new <c>DocumentBuilder</c>s.
        ///
        /// The reset <c>DocumentBuilder</c> is not guaranteed to have the same <see cref="EntityResolver"/> or <see cref="ErrorHandler"/>
        /// <c>Object</c>s, e.g. <see cref="object.Equals(Object">obj)</see>.  It is guaranteed to have a functionally equal
        /// <c>EntityResolver</c> and <c>ErrorHandler</c>.
        /// </summary>
        public virtual void Reset()
        {

            // implementors should override this method
            throw new NotSupportedException(
                "This DocumentBuilder, \"" + this.GetType().Name + "\", does not support the reset functionality."
                + "  Specification \"" + JaxpInfo.SpecificationTitle + "\""
                + " version \"" + JaxpInfo.SpecificationVersion + "\""
                );
        }

        /// <summary>
        /// Parse the content of the given <c>InputStream</c> as an XML
        /// document and return a new DOM <see cref="Document"/> object.
        /// An <c>IllegalArgumentException</c> is thrown if the
        /// <c>InputStream</c> is null.
        /// </summary>
        /// <param name="is">InputStream containing the content to be parsed.</param>
        /// <returns>
        /// <c>Document</c> result of parsing the
        ///  <c>InputStream</c>
        /// </returns>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any parse errors occur.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual Document Parse(System.IO.Stream @is)
        {
            if (@is == null) {
                throw new ArgumentException("InputStream cannot be null");
            }

            InputSource @in = new InputSource(@is);
            return Parse(@in);
        }

        /// <summary>
        /// Parse the content of the given <c>InputStream</c> as an
        /// XML document and return a new DOM <see cref="Document"/> object.
        /// An <c>IllegalArgumentException</c> is thrown if the
        /// <c>InputStream</c> is null.
        /// </summary>
        /// <param name="is">InputStream containing the content to be parsed.</param>
        /// <param name="systemId">Provide a base for resolving relative URIs.</param>
        /// <returns>A new DOM Document object.</returns>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any parse errors occur.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual Document Parse(System.IO.Stream @is, string? systemId)
        {
            if (@is == null) {
                throw new ArgumentException("InputStream cannot be null");
            }

            InputSource @in = new InputSource(@is);
            @in.SystemId = systemId;
            return Parse(@in);
        }

        /// <summary>
        /// Parse the content of the given URI as an XML document
        /// and return a new DOM <see cref="Document"/> object.
        /// An <c>IllegalArgumentException</c> is thrown if the
        /// URI is <c>null</c> null.
        /// </summary>
        /// <param name="uri">The location of the content to be parsed.</param>
        /// <returns>A new DOM Document object.</returns>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any parse errors occur.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual Document Parse(string uri)
        {
            if (uri == null) {
                throw new ArgumentException("URI cannot be null");
            }

            InputSource @in = new InputSource(uri);
            return Parse(@in);
        }

        /// <summary>
        /// Parse the content of the given file as an XML document
        /// and return a new DOM <see cref="Document"/> object.
        /// An <c>IllegalArgumentException</c> is thrown if the
        /// <c>File</c> is <c>null</c> null.
        /// </summary>
        /// <param name="f">The file containing the XML to parse.</param>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any parse errors occur.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        /// <returns>A new DOM Document object.</returns>
        public virtual Document Parse(FileInfo f)
        {
            if (f == null) {
                throw new ArgumentException("File cannot be null");
            }

            string? escapedURI = FilePathToURI.Filepath2URI(f.FullName);

            if (DEBUG) {
                Console.Out.WriteLine("Escaped URI = " + escapedURI);
            }

            InputSource @in = new InputSource(escapedURI);
            return Parse(@in);
        }

        /// <summary>
        /// Parse the content of the given input source as an XML document
        /// and return a new DOM <see cref="Document"/> object.
        /// An <c>IllegalArgumentException</c> is thrown if the
        /// <c>InputSource</c> is <c>null</c> null.
        /// </summary>
        /// <param name="is">InputSource containing the content to be parsed.</param>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any parse errors occur.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        /// <returns>A new DOM Document object.</returns>
        public abstract Document Parse(InputSource @is);

        /// <summary>
        /// Indicates whether or not this parser is configured to
        /// understand namespaces.
        /// </summary>
        /// <returns>
        /// true if this parser is configured to understand
        ///         namespaces; false otherwise.
        /// </returns>
        public abstract bool IsNamespaceAware { get; }

        /// <summary>
        /// Indicates whether or not this parser is configured to
        /// validate XML documents.
        /// </summary>
        /// <returns>
        /// true if this parser is configured to validate
        ///         XML documents; false otherwise.
        /// </returns>
        public abstract bool IsValidating { get; }

        /// <summary>
        /// Specify the <see cref="EntityResolver"/> to be used to resolve
        /// entities present in the XML document to be parsed. Setting
        /// this to <c>null</c> will result in the underlying
        /// implementation using it's own default implementation and
        /// behavior.
        /// </summary>
        /// <param name="er">
        /// The <c>EntityResolver</c> to be used to resolve entities
        ///           present in the XML document to be parsed.
        /// </param>
        public abstract void SetEntityResolver(EntityResolver? er);

        /// <summary>
        /// Specify the <see cref="ErrorHandler"/> to be used by the parser.
        /// Setting this to <c>null</c> will result in the underlying
        /// implementation using it's own default implementation and
        /// behavior.
        /// </summary>
        /// <param name="eh">The <c>ErrorHandler</c> to be used by the parser.</param>
        public abstract void SetErrorHandler(ErrorHandler? eh);

        /// <summary>
        /// Obtain a new instance of a DOM <see cref="Document"/> object
        /// to build a DOM tree with.
        /// </summary>
        /// <returns>A new instance of a DOM Document object.</returns>
        public abstract Document NewDocument();

        /// <summary>Obtain an instance of a <see cref="DOMImplementation"/> object.</summary>
        /// <returns>A new instance of a <c>DOMImplementation</c>.</returns>
        public abstract DOMImplementation DOMImplementation { get; }

        /// <summary>
        /// Get a reference to the the <see cref="Schema"/> being used by
        /// the XML processor.
        ///
        /// If no schema is being used, <c>null</c> is returned.
        /// </summary>
        /// <returns>
        /// <see cref="Schema"/> being used or <c>null</c>
        ///  if none in use
        /// </returns>
        /// <exception cref="NotSupportedException">
        /// For backward compatibility, when implementations for
        ///      earlier versions of JAXP is used, this exception will be
        ///      thrown.
        /// </exception>
        public virtual Schema? Schema
        {
            get
            {
                throw new NotSupportedException(
                    "This parser does not support specification \""
                    + JaxpInfo.SpecificationTitle
                    + "\" version \""
                    + JaxpInfo.SpecificationVersion
                    + "\""
                    );
            }
        }

        /// <summary>Get the XInclude processing mode for this parser.</summary>
        /// <returns>
        /// the return value of
        ///      the <see cref="DocumentBuilderFactory.IsXIncludeAware"/>
        ///      when this parser was created from factory.
        /// </returns>
        /// <exception cref="NotSupportedException">
        /// For backward compatibility, when implementations for
        ///      earlier versions of JAXP is used, this exception will be
        ///      thrown.
        /// </exception>
        /// <seealso cref="DocumentBuilderFactory.SetXIncludeAware"/>
        public virtual bool IsXIncludeAware
        {
            get
            {
                throw new NotSupportedException(
                    "This parser does not support specification \""
                    + JaxpInfo.SpecificationTitle
                    + "\" version \""
                    + JaxpInfo.SpecificationVersion
                    + "\""
                    );
            }
        }
    }
}
