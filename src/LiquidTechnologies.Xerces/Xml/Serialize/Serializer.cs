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
// (org/apache/xml/serialize/Serializer.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// Interface for a DOM serializer implementation, factory for DOM and SAX
    /// serializers, and static methods for serializing DOM documents.
    ///
    /// To serialize a document using SAX events, create a compatible serializer
    /// and pass it around as a <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler"/>. If an I/O error occurs while serializing, it will
    /// be thrown by <see cref="DocumentHandler.EndDocument"/>. The SAX serializer
    /// may also be used as <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DTDHandler"/>, <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext.DeclHandler"/> and
    /// <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext.LexicalHandler"/>.
    ///
    ///
    /// To serialize a DOM document or DOM element, create a compatible
    /// serializer and call it's <see cref="DOMSerializer.Serialize"/> or <see cref="DOMSerializer.Serialize"/> methods.
    /// Both methods would produce a full XML document, to serizlie only
    /// the portion of the document use <see cref="OutputFormat.SetOmitXMLDeclaration"/>
    /// and specify no document type.
    ///
    ///
    /// The <see cref="OutputFormat"/> dictates what underlying serialized is used
    /// to serialize the document based on the specified method. If the output
    /// format or method are missing, the default is an XML serializer with
    /// UTF-8 encoding and now indentation.
    ///
    /// </summary>
    /// <seealso cref="DocumentHandler"/>
    /// <seealso cref="ContentHandler"/>
    /// <seealso cref="OutputFormat"/>
    /// <seealso cref="DOMSerializer"/>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML and HTML. See the Xerces documentation for more information.")]
    public interface Serializer
    {
        /// <summary>
        /// Specifies an output stream to which the document should be
        /// serialized. This method should not be called while the
        /// serializer is in the process of serializing a document.
        /// </summary>
        /// <param name="output">an output stream to which the document should be serialized</param>
        void SetOutputByteStream(Stream output);

        /// <summary>
        /// Specifies a writer to which the document should be serialized.
        /// This method should not be called while the serializer is in
        /// the process of serializing a document.
        /// </summary>
        /// <param name="output">a writer to which the document should be serialized</param>
        void SetOutputCharStream(TextWriter output);

        /// <summary>
        /// Specifies an output format for this serializer. It the
        /// serializer has already been associated with an output format,
        /// it will switch to the new format. This method should not be
        /// called while the serializer is in the process of serializing
        /// a document.
        /// </summary>
        /// <param name="format">the output format to use</param>
        void SetOutputFormat(OutputFormat format);

        /// <summary>
        /// Return a <see cref="DocumentHandler"/> interface into this serializer.
        /// If the serializer does not support the <see cref="DocumentHandler"/>
        /// interface, it should return <c>null</c>.
        /// </summary>
        /// <returns>a <see cref="DocumentHandler"/> for the serializer implementation or <c>null</c></returns>
        /// <exception cref="IOException">if an I/O exception occurs in the implementation</exception>
        DocumentHandler AsDocumentHandler();

        /// <summary>
        /// Return a <see cref="ContentHandler"/> interface into this serializer.
        /// If the serializer does not support the <see cref="ContentHandler"/>
        /// interface, it should return <c>null</c>.
        /// </summary>
        /// <returns>a <see cref="ContentHandler"/> for the serializer implementation or <c>null</c></returns>
        /// <exception cref="IOException">if an I/O exception occurs in the implementation</exception>
        ContentHandler AsContentHandler();

        /// <summary>
        /// Return a <see cref="DOMSerializer"/> interface into this serializer.
        /// If the serializer does not support the <see cref="DOMSerializer"/>
        /// interface, it should return <c>null</c>.
        /// </summary>
        /// <returns>a <see cref="DOMSerializer"/> for the serializer implementation or <c>null</c></returns>
        /// <exception cref="IOException">if an I/O exception occurs in the implementation</exception>
        DOMSerializer AsDOMSerializer();
    }
}
