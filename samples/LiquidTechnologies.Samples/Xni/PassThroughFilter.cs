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
// (xni/PassThroughFilter.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Samples.Xni
{
    /// <summary>
    /// This sample demonstrates how to implement a simple pass-through
    /// filter for the document "streaming" information set using XNI.
    /// This filter could be used in a pipeline of XNI parser components
    /// that communicate document events.
    ///
    /// <strong>Note:</strong> This sample does not contain a
    /// <c>main</c> method and cannot be run. It is only for
    /// demonstration purposes.
    /// </summary>
    public class PassThroughFilter : XMLDocumentHandler
    {
        //
        // Data
        //
        /// <summary>The document handler.</summary>
        protected internal XMLDocumentHandler fDocumentHandler;

        /// <summary>The document source</summary>
        protected internal XMLDocumentSource fDocumentSource;

        //
        // Public methods
        //
        /// <summary>Sets the document handler.</summary>
        /// <param name="handler">The new document handler.</param>
        public virtual void SetDocumentHandler(XMLDocumentHandler handler)
        {
            fDocumentHandler = handler;
        }

        // setDocumentHandler(XMLDocumentHandler)
        
        //
        // XMLDocumentHandler methods
        //
        /// <summary>The start of the document.</summary>
        /// <param name="locator">
        /// The document locator, or null if the document
        ///                 location cannot be reported during the parsing
        ///                 of this document. However, it is <em>strongly</em>
        ///                 recommended that a locator be supplied that can
        ///                 at least report the system identifier of the
        ///                 document.
        /// </param>
        /// <param name="encoding">
        /// The auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.StartDocument(locator, encoding, namespaceContext, augs);
            }
        }

        // startDocument(XMLLocator,String)
        /// <summary>
        /// Notifies of the presence of an XMLDecl line in the document. If
        /// present, this method will be called immediately following the
        /// startDocument call.
        /// </summary>
        /// <param name="version">The XML version.</param>
        /// <param name="encoding">
        /// The IANA encoding name of the document, or null if
        ///                   not specified.
        /// </param>
        /// <param name="standalone">The standalone value, or null if not specified.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.XmlDecl(version, encoding, standalone, augs);
            }
        }

        // xmlDecl(String,String,String
        /// <summary>Notifies of the presence of the DOCTYPE line in the document.</summary>
        /// <param name="rootElement">The name of the root element.</param>
        /// <param name="publicId">
        /// The public identifier if an external DTD or null
        ///                    if the external DTD is specified using SYSTEM.
        /// </param>
        /// <param name="systemId">
        /// The system identifier if an external DTD, null
        ///                    otherwise.
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.DoctypeDecl(rootElement, publicId, systemId, augs);
            }
        }

        // doctypeDecl(String,String,String)
        /// <summary>A comment.</summary>
        /// <param name="text">The text in the comment.</param>
        /// <exception cref="XNIException">Thrown by application to signal an error.</exception>
        public virtual void Comment(XMLString text, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.Comment(text, augs);
            }
        }

        // comment(XMLString)
        /// <summary>
        /// A processing instruction. Processing instructions consist of a
        /// target name and, optionally, text data. The data is only meaningful
        /// to the application.
        ///
        /// Typically, a processing instruction's data will contain a series
        /// of pseudo-attributes. These pseudo-attributes follow the form of
        /// element attributes but are <strong>not</strong> parsed or presented
        /// to the application as anything other than text. The application is
        /// responsible for parsing the data.
        /// </summary>
        /// <param name="target">The target.</param>
        /// <param name="data">The data or null if none specified.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.ProcessingInstruction(target, data, augs);
            }
        }

        // processingInstruction(String,XMLString)
        /// <summary>The start of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.StartElement(element, attributes, augs);
            }
        }

        // startElement(QName,XMLAttributes)
        /// <summary>An empty element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.EmptyElement(element, attributes, augs);
            }
        }

        // emptyElement(QName,XMLAttributes)
        /// <summary>The end of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndElement(QName element, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.EndElement(element, augs);
            }
        }

        // endElement(QName)
        /// <summary>
        /// This method notifies the start of an entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">the name of the entity.</param>
        /// <param name="encoding">
        /// the auto-detected IANA encoding name of the entity
        ///                 stream. This value will be null in those situations
        ///                 where the entity encoding is not auto-detected (e.g.
        ///                 internal entities or a document entity that is
        ///                 parsed from a java.io.Reader).
        /// </param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.StartGeneralEntity(name, identifier, encoding, augs);
            }
        }

        // startGeneralEntity(String,XMLResourceIdentifier,String,Augmentations)
        /// <summary>
        /// Notifies of the presence of a TextDecl line in an entity. If present,
        /// this method will be called immediately following the startEntity call.
        ///
        /// <strong>Note:</strong> This method will never be called for the
        /// document entity; it is only called for external general entities
        /// referenced in document content.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="version">The XML version, or null if not specified.</param>
        /// <param name="encoding">The IANA encoding name of the entity.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void TextDecl(string version, string encoding, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.TextDecl(version, encoding, augs);
            }
        }

        // textDecl(String,String)
        /// <summary>
        /// This method notifies the end of an entity.
        ///
        /// <strong>Note:</strong> This method is not called for entity references
        /// appearing as part of attribute values.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndGeneralEntity(string name, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.EndGeneralEntity(name, augs);
            }
        }

        // endGeneralEntity(String,Augmentations)
        /// <summary>Character content.</summary>
        /// <param name="text">The content.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void Characters(XMLString text, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.Characters(text, augs);
            }
        }

        // characters(XMLString)
        /// <summary>
        /// Ignorable whitespace. For this method to be called, the document
        /// source must have some way of determining that the text containing
        /// only whitespace characters should be considered ignorable. For
        /// example, the validator can determine if a length of whitespace
        /// characters in the document are ignorable based on the element
        /// content model.
        /// </summary>
        /// <param name="text">The ignorable whitespace.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.IgnorableWhitespace(text, augs);
            }
        }

        // ignorableWhitespace(XMLString)
        /// <summary>The start of a CDATA section.</summary>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void StartCDATA(Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.StartCDATA(augs);
            }
        }

        // startCDATA()
        /// <summary>The end of a CDATA section.</summary>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndCDATA(Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.EndCDATA(augs);
            }
        }

        // endCDATA()
        /// <summary>The end of the document.</summary>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public virtual void EndDocument(Augmentations augs)
        {
            if (fDocumentHandler != null) {
                fDocumentHandler.EndDocument(augs);
            }
        }

        /// <summary>Returns the document source.</summary>
        public virtual XMLDocumentSource DocumentSource
        {
            get
            {
                return fDocumentSource;
            }
            // <summary>Sets the document source.</summary>
            set
            {
                fDocumentSource = value;
            }
        }
    }
}
