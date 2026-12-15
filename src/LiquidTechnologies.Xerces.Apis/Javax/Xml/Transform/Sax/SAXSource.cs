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

// $Id: SAXSource.java 446598 2006-09-15 12:55:40Z jeremias $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/sax/SAXSource.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax
{
    /// <summary>
    /// Acts as an holder for SAX-style Source.
    ///
    /// Note that XSLT requires namespace support. Attempting to transform an
    /// input source that is not
    /// generated with a namespace-aware parser may result in errors.
    /// Parsers can be made namespace aware by calling the
    /// <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.SAXParserFactory.SetNamespaceAware(boolean">awareness)</see> method.
    /// </summary>
    public class SAXSource : Source
    {
        /// <summary>
        /// If <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerFactory.GetFeature"/>
        /// returns true when passed this value as an argument,
        /// the Transformer supports Source input of this type.
        /// </summary>
        public const string FEATURE = "http://javax.xml.transform.sax.SAXSource/feature";

        /// <summary>
        /// Zero-argument default constructor.  If this constructor is used, and
        /// no SAX source is set using
        /// <see cref="SetInputSource(InputSource">inputSource)</see> , then the
        /// <c>Transformer</c> will
        /// create an empty source <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.InputSource"/> using
        /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.InputSource.InputSource">new InputSource()</see>.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Transformer.Transform"/>
        public SAXSource()
        {
        }

        /// <summary>
        /// Create a <c>SAXSource</c>, using an <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader"/>
        /// and a SAX InputSource. The <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Transformer"/>
        /// or <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax.SAXTransformerFactory"/> will set itself
        /// to be the reader's <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/>, and then will call
        /// reader.parse(inputSource).
        /// </summary>
        /// <param name="reader">An XMLReader to be used for the parse.</param>
        /// <param name="inputSource">
        /// A SAX input source reference that must be non-null
        /// and that will be passed to the reader parse method.
        /// </param>
        public SAXSource(XMLReader? reader, InputSource? inputSource)
        {
            this.reader      = reader;
            this.inputSource = inputSource;
        }

        /// <summary>
        /// Create a <c>SAXSource</c>, using a SAX <c>InputSource</c>.
        /// The <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Transformer"/> or
        /// <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax.SAXTransformerFactory"/> creates a
        /// reader via <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers.XMLReaderFactory"/>
        /// (if setXMLReader is not used), sets itself as
        /// the reader's <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/>, and calls
        /// reader.parse(inputSource).
        /// </summary>
        /// <param name="inputSource">
        /// An input source reference that must be non-null
        /// and that will be passed to the parse method of the reader.
        /// </param>
        public SAXSource(InputSource? inputSource)
        {
            this.inputSource = inputSource;
        }

        /// <summary>Get the XMLReader to be used for the Source.</summary>
        /// <returns>A valid XMLReader or XMLFilter reference, or null.</returns>
        public virtual XMLReader? XMLReader
        {
            get
            {
                return reader;
            }
            // <summary>Set the XMLReader to be used for the Source.</summary>
            // <param name="reader">A valid XMLReader or XMLFilter reference.</param>
            set
            {
                this.reader = value;
            }
        }

        /// <summary>Get the SAX InputSource to be used for the Source.</summary>
        /// <returns>A valid InputSource reference, or null.</returns>
        public virtual InputSource? InputSource
        {
            get
            {
                return inputSource;
            }
            // <summary>Set the SAX InputSource to be used for the Source.</summary>
            // <param name="inputSource">A valid InputSource reference.</param>
            set
            {
                this.inputSource = value;
            }
        }

        /// <summary>
        /// Get the base ID (URI or system ID) from where URIs
        /// will be resolved.
        /// </summary>
        /// <returns>Base URL for the <c>Source</c>, or <c>null</c>.</returns>
        public virtual string? SystemId
        {
            get
            {

                if (inputSource == null) {
                    return null;
                } else {
                    return inputSource.SystemId;
                }
            }
            // <summary>
            // Set the system identifier for this Source.  If an input source
            // has already been set, it will set the system ID or that
            // input source, otherwise it will create a new input source.
            //
            // The system identifier is optional if there is a byte stream
            // or a character stream, but it is still useful to provide one,
            // since the application can use it to resolve relative URIs
            // and can include it in error messages and warnings (the parser
            // will attempt to open a connection to the URI only if
            // no byte stream or character stream is specified).
            // </summary>
            // <param name="systemId">The system identifier as a URI string.</param>
            set
            {

                if (null == inputSource) {
                    inputSource = new InputSource(value);
                } else {
                    inputSource.SystemId = value;
                }
            }
        }

        /// <summary>The XMLReader to be used for the source tree input. May be null.</summary>
        private XMLReader? reader;

        /// <summary>
        /// The SAX InputSource to be used for the source tree input.
        /// Should not be <c>null<c>.
        /// </summary>
        private InputSource? inputSource;

        /// <summary>
        /// Attempt to obtain a SAX InputSource object from a Source
        /// object.
        /// </summary>
        /// <param name="source">Must be a non-null Source reference.</param>
        /// <returns>An InputSource, or null if Source can not be converted.</returns>
        public static InputSource? SourceToInputSource(Source? source)
        {

            if (source is SAXSource) {
                return ((SAXSource) source).InputSource;
            } else if (source is StreamSource) {
                StreamSource ss      = (StreamSource) source;
                InputSource  isource = new InputSource(ss.SystemId);

                isource.ByteStream = ss.InputStream;
                isource.CharacterStream = ss.Reader;
                isource.PublicId = ss.PublicId;

                return isource;
            } else {
                return null;
            }
        }
    }
}
