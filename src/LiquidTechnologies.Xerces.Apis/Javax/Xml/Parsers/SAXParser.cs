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

// $Id: SAXParser.java 584483 2007-10-14 02:54:48Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/parsers/SAXParser.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers
{
    /// <summary>
    /// Defines the API that wraps an <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader"/>
    /// implementation class. In JAXP 1.0, this class wrapped the
    /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser"/> interface, however this interface was
    /// replaced by the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader"/>. For ease
    /// of transition, this class continues to support the same name
    /// and interface as well as supporting new methods.
    ///
    /// An instance of this class can be obtained from the
    /// <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.SAXParserFactory.NewSAXParser"/> method.
    /// Once an instance of this class is obtained, XML can be parsed from
    /// a variety of input sources. These input sources are InputStreams,
    /// Files, URLs, and SAX InputSources.
    ///
    /// This static method creates a new factory instance based
    /// on a system property setting or uses the platform default
    /// if no property has been defined.
    ///
    /// The system property that controls which Factory implementation
    /// to create is named <c>&quot;javax.xml.parsers.SAXParserFactory&quot;</c>.
    /// This property names a class that is a concrete subclass of this
    /// abstract class. If no property is defined, a platform default
    /// will be used.
    ///
    /// As the content is parsed by the underlying parser, methods of the
    /// given <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.HandlerBase"/> or the
    /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.DefaultHandler"/> are called.
    ///
    /// Implementors of this class which wrap an underlaying implementation
    /// can consider using the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.ParserAdapter"/>
    /// class to initially adapt their SAX1 implementation to work under
    /// this revised class.
    /// </summary>
    public abstract class SAXParser
    {
        private static readonly bool DEBUG = false;

        /// <summary>
        /// Protected constructor to prevent instantiation.
        /// Use <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.SAXParserFactory.NewSAXParser"/>.
        /// </summary>
        protected internal SAXParser()
        {
        }

        /// <summary>
        /// Reset this <c>SAXParser</c> to its original configuration.
        ///
        /// <c>SAXParser</c> is reset to the same state as when it was created with
        /// <see cref="SAXParserFactory.NewSAXParser"/>.
        /// <c>reset()</c> is designed to allow the reuse of existing <c>SAXParser</c>s
        /// thus saving resources associated with the creation of new <c>SAXParser</c>s.
        ///
        /// The reset <c>SAXParser</c> is not guaranteed to have the same <see cref="Schema"/>
        /// <c>Object</c>, e.g. <see cref="object.Equals(Object">obj)</see>.  It is guaranteed to have a functionally equal
        /// <c>Schema</c>.
        /// </summary>
        public virtual void Reset()
        {

            // implementors should override this method
            throw new NotSupportedException(
                "This SAXParser, \"" + this.GetType().Name + "\", does not support the reset functionality."
                + "  Specification \"" + JaxpInfo.SpecificationTitle + "\""
                + " version \"" + JaxpInfo.SpecificationVersion + "\""
                );
        }

        /// <summary>
        /// Parse the content of the given <see cref="Stream"/>
        /// instance as XML using the specified <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.HandlerBase"/>.
        /// <i> Use of the DefaultHandler version of this method is recommended as
        /// the HandlerBase class has been deprecated in SAX 2.0</i>.
        /// </summary>
        /// <param name="is">InputStream containing the content to be parsed.</param>
        /// <param name="hb">The SAX HandlerBase to use.</param>
        /// <exception cref="ArgumentException">If the given InputStream is null.</exception>
        /// <exception cref="SAXException">If parse produces a SAX error.</exception>
        /// <exception cref="IOException">
        /// If an IO error occurs interacting with the
        ///   <c>InputStream</c>.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual void Parse(System.IO.Stream @is, HandlerBase? hb)
        {
            if (@is == null) {
                throw new ArgumentException("InputStream cannot be null");
            }

            InputSource input = new InputSource(@is);
            this.Parse(input, hb);
        }

        /// <summary>
        /// Parse the content of the given <see cref="Stream"/>
        /// instance as XML using the specified <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.HandlerBase"/>.
        /// <i> Use of the DefaultHandler version of this method is recommended as
        /// the HandlerBase class has been deprecated in SAX 2.0</i>.
        /// </summary>
        /// <param name="is">InputStream containing the content to be parsed.</param>
        /// <param name="hb">The SAX HandlerBase to use.</param>
        /// <param name="systemId">The systemId which is needed for resolving relative URIs.</param>
        /// <exception cref="ArgumentException">
        /// If the given <c>InputStream</c> is
        ///   <c>null</c>.
        /// </exception>
        /// <exception cref="IOException">
        /// If any IO error occurs interacting with the
        ///   <c>InputStream</c>.
        /// </exception>
        /// <exception cref="SAXException">If any SAX errors occur during processing.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual void Parse(System.IO.Stream @is, HandlerBase? hb, string? systemId)
        {
            if (@is == null) {
                throw new ArgumentException("InputStream cannot be null");
            }

            InputSource input = new InputSource(@is);
            input.SystemId = systemId;
            this.Parse(input, hb);
        }

        /// <summary>
        /// Parse the content of the given <see cref="Stream"/>
        /// instance as XML using the specified
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.DefaultHandler"/>.
        /// </summary>
        /// <param name="is">InputStream containing the content to be parsed.</param>
        /// <param name="dh">The SAX DefaultHandler to use.</param>
        /// <exception cref="ArgumentException">If the given InputStream is null.</exception>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any SAX errors occur during processing.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual void Parse(System.IO.Stream @is, DefaultHandler? dh)
        {
            if (@is == null) {
                throw new ArgumentException("InputStream cannot be null");
            }

            InputSource input = new InputSource(@is);
            this.Parse(input, dh);
        }

        /// <summary>
        /// Parse the content of the given <see cref="Stream"/>
        /// instance as XML using the specified
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.DefaultHandler"/>.
        /// </summary>
        /// <param name="is">InputStream containing the content to be parsed.</param>
        /// <param name="dh">The SAX DefaultHandler to use.</param>
        /// <param name="systemId">The systemId which is needed for resolving relative URIs.</param>
        /// <exception cref="ArgumentException">If the given InputStream is null.</exception>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any SAX errors occur during processing.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual void Parse(System.IO.Stream @is, DefaultHandler? dh, string? systemId)
        {
            if (@is == null) {
                throw new ArgumentException("InputStream cannot be null");
            }

            InputSource input = new InputSource(@is);
            input.SystemId = systemId;
            this.Parse(input, dh);
        }

        /// <summary>
        /// Parse the content described by the giving Uniform Resource
        /// Identifier (URI) as XML using the specified
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.HandlerBase"/>.
        /// <i> Use of the DefaultHandler version of this method is recommended as
        /// the <c>HandlerBase</c> class has been deprecated in SAX 2.0</i>
        /// </summary>
        /// <param name="uri">The location of the content to be parsed.</param>
        /// <param name="hb">The SAX HandlerBase to use.</param>
        /// <exception cref="ArgumentException">If the uri is null.</exception>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any SAX errors occur during processing.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual void Parse(string uri, HandlerBase? hb)
        {
            if (uri == null) {
                throw new ArgumentException("uri cannot be null");
            }

            InputSource input = new InputSource(uri);
            this.Parse(input, hb);
        }

        /// <summary>
        /// Parse the content described by the giving Uniform Resource
        /// Identifier (URI) as XML using the specified
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.DefaultHandler"/>.
        /// </summary>
        /// <param name="uri">The location of the content to be parsed.</param>
        /// <param name="dh">The SAX DefaultHandler to use.</param>
        /// <exception cref="ArgumentException">If the uri is null.</exception>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any SAX errors occur during processing.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual void Parse(string uri, DefaultHandler? dh)
        {
            if (uri == null) {
                throw new ArgumentException("uri cannot be null");
            }

            InputSource input = new InputSource(uri);
            this.Parse(input, dh);
        }

        /// <summary>
        /// Parse the content of the file specified as XML using the
        /// specified <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.HandlerBase"/>.
        /// <i> Use of the DefaultHandler version of this method is recommended as
        /// the HandlerBase class has been deprecated in SAX 2.0</i>
        /// </summary>
        /// <param name="f">The file containing the XML to parse</param>
        /// <param name="hb">The SAX HandlerBase to use.</param>
        /// <exception cref="ArgumentException">If the File object is null.</exception>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any SAX errors occur during processing.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual void Parse(FileInfo f, HandlerBase? hb)
        {
            if (f == null) {
                throw new ArgumentException("File cannot be null");
            }

            string? escapedURI = FilePathToURI.Filepath2URI(f.FullName);

            if (DEBUG) {
                Console.Out.WriteLine("Escaped URI = " + escapedURI);
            }

            InputSource input = new InputSource(escapedURI);
            this.Parse(input, hb);
        }

        /// <summary>
        /// Parse the content of the file specified as XML using the
        /// specified <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.DefaultHandler"/>.
        /// </summary>
        /// <param name="f">The file containing the XML to parse</param>
        /// <param name="dh">The SAX DefaultHandler to use.</param>
        /// <exception cref="ArgumentException">If the File object is null.</exception>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any SAX errors occur during processing.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual void Parse(FileInfo f, DefaultHandler? dh)
        {
            if (f == null) {
                throw new ArgumentException("File cannot be null");
            }

            string? escapedURI = FilePathToURI.Filepath2URI(f.FullName);

            if (DEBUG) {
                Console.Out.WriteLine("Escaped URI = " + escapedURI);
            }

            InputSource input = new InputSource(escapedURI);
            this.Parse(input, dh);
        }

        /// <summary>
        /// Parse the content given <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.InputSource"/>
        /// as XML using the specified
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.HandlerBase"/>.
        /// <i> Use of the DefaultHandler version of this method is recommended as
        /// the HandlerBase class has been deprecated in SAX 2.0</i>
        /// </summary>
        /// <param name="is">The InputSource containing the content to be parsed.</param>
        /// <param name="hb">The SAX HandlerBase to use.</param>
        /// <exception cref="ArgumentException">
        /// If the <c>InputSource</c> object
        ///   is <c>null</c>.
        /// </exception>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any SAX errors occur during processing.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual void Parse(InputSource @is, HandlerBase? hb)
        {
            if (@is == null) {
                throw new ArgumentException("InputSource cannot be null");
            }

            Parser parser = this.Parser;
            if (hb != null) {
                parser.SetDocumentHandler(hb);
                parser.SetEntityResolver(hb);
                parser.SetErrorHandler(hb);
                parser.SetDTDHandler(hb);
            }
            parser.Parse(@is);
        }

        /// <summary>
        /// Parse the content given <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.InputSource"/>
        /// as XML using the specified
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.DefaultHandler"/>.
        /// </summary>
        /// <param name="is">The InputSource containing the content to be parsed.</param>
        /// <param name="dh">The SAX DefaultHandler to use.</param>
        /// <exception cref="ArgumentException">
        /// If the <c>InputSource</c> object
        ///   is <c>null</c>.
        /// </exception>
        /// <exception cref="IOException">If any IO errors occur.</exception>
        /// <exception cref="SAXException">If any SAX errors occur during processing.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>
        public virtual void Parse(InputSource @is, DefaultHandler? dh)
        {
            if (@is == null) {
                throw new ArgumentException("InputSource cannot be null");
            }

            XMLReader reader = this.XMLReader;
            if (dh != null) {
                reader.ContentHandler = dh;
                reader.EntityResolver = dh;
                reader.ErrorHandler = dh;
                reader.DTDHandler = dh;
            }
            reader.Parse(@is);
        }

        /// <summary>
        /// Returns the SAX parser that is encapsulated by the
        /// implementation of this class.
        /// </summary>
        /// <returns>
        /// The SAX parser that is encapsulated by the
        ///         implementation of this class.
        /// </returns>
        /// <exception cref="SAXException">If any SAX errors occur during processing.</exception>
        public abstract LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Parser Parser { get; }

        /// <summary>
        /// Returns the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader"/> that is encapsulated by the
        /// implementation of this class.
        /// </summary>
        /// <returns>
        /// The XMLReader that is encapsulated by the
        ///         implementation of this class.
        /// </returns>
        /// <exception cref="SAXException">If any SAX errors occur during processing.</exception>
        public abstract LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader XMLReader { get; }

        /// <summary>
        /// Indicates whether or not this parser is configured to
        /// understand namespaces.
        /// </summary>
        /// <returns>
        /// true if this parser is configured to
        ///         understand namespaces; false otherwise.
        /// </returns>
        public abstract bool IsNamespaceAware { get; }

        /// <summary>
        /// Indicates whether or not this parser is configured to
        /// validate XML documents.
        /// </summary>
        /// <returns>
        /// true if this parser is configured to
        ///         validate XML documents; false otherwise.
        /// </returns>
        public abstract bool IsValidating { get; }

        /// <summary>
        /// Sets the particular property in the underlying implementation of
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader"/>.
        /// A list of the core features and properties can be found at
        /// <a href="http://sax.sourceforge.net/?selected=get-set">
        /// http://sax.sourceforge.net/?selected=get-set</a>.
        /// </summary>
        /// <param name="name">The name of the property to be set.</param>
        /// <param name="value">The value of the property to be set.</param>
        /// <exception cref="SAXNotRecognizedException">
        /// When the underlying XMLReader does
        ///   not recognize the property name.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// When the underlying XMLReader
        ///  recognizes the property name but doesn't support the property.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.SetProperty"/>
        public abstract void SetProperty(string name, object? value);

        /// <summary>
        /// Returns the particular property requested for in the underlying
        /// implementation of <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader"/>.
        /// </summary>
        /// <param name="name">The name of the property to be retrieved.</param>
        /// <returns>Value of the requested property.</returns>
        /// <exception cref="SAXNotRecognizedException">
        /// When the underlying XMLReader does
        ///    not recognize the property name.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// When the underlying XMLReader
        ///  recognizes the property name but doesn't support the property.
        /// </exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.GetProperty"/>
        public abstract object? GetProperty(string name);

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
        ///      the <see cref="SAXParserFactory.IsXIncludeAware"/>
        ///      when this parser was created from factory.
        /// </returns>
        /// <exception cref="NotSupportedException">
        /// For backward compatibility, when implementations for
        ///      earlier versions of JAXP is used, this exception will be
        ///      thrown.
        /// </exception>
        /// <seealso cref="SAXParserFactory.SetXIncludeAware"/>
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
