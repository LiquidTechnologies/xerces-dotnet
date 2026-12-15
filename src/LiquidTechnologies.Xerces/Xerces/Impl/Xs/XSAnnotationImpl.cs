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
// (org/apache/xerces/impl/xs/XSAnnotationImpl.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Parsers;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Xs.XSAnnotationConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>This is an implementation of the XSAnnotation schema component.</summary>
    public class XSAnnotationImpl : XSAnnotation
    {
        // Data
        
        // the content of the annotation node, including all children, along
        // with any non-schema attributes from its parent
        private string fData = null;

        // the grammar which owns this annotation; we get parsers
        // from here when we need them
        private SchemaGrammar fGrammar = null;

        // constructors
        public XSAnnotationImpl(string contents, SchemaGrammar grammar)
        {
            fData = contents;
            fGrammar = grammar;
        }

        /// <summary>
        /// Write contents of the annotation to the specified DOM object. If the
        /// specified <c>target</c> object is a DOM in-scope namespace
        /// declarations for <c>annotation</c> element are added as
        /// attributes nodes of the serialized <c>annotation</c>, otherwise
        /// the corresponding events for all in-scope namespace declaration are
        /// sent via specified document handler.
        /// </summary>
        /// <param name="target">
        /// A target pointer to the annotation target object, i.e.
        ///   <c>org.w3c.dom.Document</c>,
        ///   <c>org.xml.sax.ContentHandler</c>.
        /// </param>
        /// <param name="targetType">A target type.</param>
        /// <returns>
        /// If the <c>target</c> is recognized type and supported by
        ///   this implementation return true, otherwise return false.
        /// </returns>
        public virtual bool WriteAnnotation(object target, short targetType)
        {
            if(targetType == XSAnnotationConstants.W3C_DOM_ELEMENT || targetType == XSAnnotationConstants.W3C_DOM_DOCUMENT) {
                WriteToDOM((Node)target, targetType);
                return true;
            } else if (targetType == SAX_CONTENTHANDLER) {
                WriteToSAX((ContentHandler)target);
                return true;
            }
            return false;
        }

        /// <summary>A text representation of annotation.</summary>
        public virtual string AnnotationString
        {
            get
            {
                return fData;
            }
        }

        // XSObject methods
        /// <summary>
        /// The <c>type</c> of this object, i.e.
        /// <c>ELEMENT_DECLARATION</c>.
        /// </summary>
        public virtual short Type
        {
            get
            {
                return XSConstants.ANNOTATION;
            }
        }

        /// <summary>
        /// The name of type <c>NCName</c> of this declaration as defined in
        /// XML Namespaces.
        /// </summary>
        public virtual string Name
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// The [target namespace] of this object, or <c>null</c> if it is
        /// unspecified.
        /// </summary>
        public virtual string Namespace
        {
            get
            {
                return null;
            }
        }

        /// <summary>
        /// A namespace schema information item corresponding to the target
        /// namespace of the component, if it's globally declared; or null
        /// otherwise.
        /// </summary>
        public virtual XSNamespaceItem NamespaceItem
        {
            get
            {
                return null;
            }
        }

        // private methods
        private void WriteToSAX(ContentHandler handler)
        {
            // nothing must go wrong with this parse...
            SAXParser parser = fGrammar.SAXParser;
            // The parser is shared by all the annotations owned by the grammar,
            // so access to it must be serialized.
            lock (parser) {
                StringReader aReader = new StringReader(fData);
                InputSource aSource = new InputSource(aReader);
                parser.ContentHandler = handler;
                try {
                    parser.Parse(aSource);
                }
                catch (SAXException) {
                    // this should never happen!
                    // REVISIT:  what to do with this?; should really not
                    // eat it...
                }
                catch (IOException) {
                    // ditto with above
                }
                // Release the reference to the user's ContentHandler.
                parser.ContentHandler = null;
            }
        }

        // this creates the new Annotation element as the first child
        // of the Node
        private void WriteToDOM(Node target, short type)
        {
            Document futureOwner = (type == XSAnnotationConstants.W3C_DOM_ELEMENT) ?
                    target.OwnerDocument : (Document)target;
            DOMParser parser = fGrammar.DOMParser;
            Element annotation;
            // The parser is shared by all the annotations owned by the grammar,
            // so access to it must be serialized.
            lock (parser) {
                StringReader aReader = new StringReader(fData);
                InputSource aSource = new InputSource(aReader);
                try {
                    parser.Parse(aSource);
                }
                catch (SAXException) {
                    // this should never happen!
                    // REVISIT:  what to do with this?; should really not
                    // eat it...
                }
                catch (IOException) {
                    // ditto with above
                }
                Document aDocument = parser.Document;
                parser.DropDocumentReferences();
                annotation = aDocument.DocumentElement;
            }
            Node newElem = null;
            if (futureOwner is CoreDocumentImpl) {
                newElem = futureOwner.AdoptNode(annotation);
                // adoptNode will return null when the DOM implementations are not compatible.
                if (newElem == null) {
                    newElem = futureOwner.ImportNode(annotation, true);
                }
            }
            else {
                newElem = futureOwner.ImportNode(annotation, true);
            }
            target.InsertBefore(newElem, target.FirstChild);
        }
    }
}
