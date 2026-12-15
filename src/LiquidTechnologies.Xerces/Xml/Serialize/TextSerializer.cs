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


// Sep 14, 2000:
//  Fixed serializer to report IO exception directly, instead at
//  the end of document processing.
//  Reported by Patrick Higgins <phiggins@transzap.com>
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xml/serialize/TextSerializer.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Xml.Serialize
{
    /// <summary>
    /// Implements a text serializer supporting both DOM and SAX
    /// serializing. For usage instructions see <see cref="Serializer"/>.
    ///
    /// If an output stream is used, the encoding is taken from the
    /// output format (defaults to UTF-8). If a writer is
    /// used, make sure the writer uses the same encoding (if applies)
    /// as specified in the output format.
    ///
    ///
    /// The serializer supports both DOM and SAX. DOM serializing is done
    /// by calling <see cref="Serialize"/> and SAX serializing is done by firing
    /// SAX events and using the serializer as a document handler.
    ///
    ///
    /// If an I/O exception occurs while serializing, the serializer
    /// will not throw an exception directly, but only throw it
    /// at the end of serializing (either DOM or SAX's <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.DocumentHandler.EndDocument"/>.
    ///
    /// </summary>
    /// <seealso cref="Serializer"/>
    [Obsolete("This class was deprecated in Xerces 2.9.0. It is recommended that new applications use the DOM Level 3 LSSerializer or JAXP's Transformation API for XML (TrAX) for serializing XML and HTML. See the Xerces documentation for more information.")]
    public class TextSerializer : BaseMarkupSerializer
    {
        /// <summary>
        /// Constructs a new serializer. The serializer cannot be used without
        /// calling <see cref="SetOutputCharStream"/> or <see cref="SetOutputByteStream"/>
        /// first.
        /// </summary>
        public TextSerializer() : base(new OutputFormat( Method.TEXT, null, false ))
        {
        }

        public override void SetOutputFormat(OutputFormat format)
        {
            base.SetOutputFormat( format != null ? format : new OutputFormat( Method.TEXT, null, false ) );
        }

        //-----------------------------------------//
        // SAX content handler serializing methods //
        //-----------------------------------------//
        public override void StartElement(string namespaceURI, string localName, string rawName, Attributes attrs)
        {
            StartElement( rawName == null ? localName : rawName, null );
        }

        public override void EndElement(string namespaceURI, string localName, string rawName)
        {
            EndElement( rawName == null ? localName : rawName );
        }

        //------------------------------------------//
        // SAX document handler serializing methods //
        //------------------------------000---------//
        public override void StartElement(string tagName, AttributeList attrs)
        {
            bool      preserveSpace;
            ElementState state;

            try {
                state = ElementState;
                if ( IsDocumentState ) {
                    // If this is the root element handle it differently.
                    // If the first root element in the document, serialize
                    // the document's DOCTYPE. Space preserving defaults
                    // to that of the output format.
                    if ( ! _started )
                        StartDocument( tagName );
                }
                // For any other element, if first in parent, then
                // use the parnet's space preserving.
                preserveSpace = state.preserveSpace;

                // Do not change the current element state yet.
                // This only happens in endElement().

                // Ignore all other attributes of the element, only printing
                // its contents.

                // Now it's time to enter a new element state
                // with the tag name and space preserving.
                // We still do not change the curent element state.
                state = EnterElementState( null, null, tagName, preserveSpace );
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        public override void EndElement(string tagName)
        {
            try {
                EndElementIO( tagName );
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        public virtual void EndElementIO(string tagName)
        {
            ElementState state;

            // Works much like content() with additions for closing
            // an element. Note the different checks for the closed
            // element's state and the parent element's state.
            state = ElementState;
            // Leave the element state and update that of the parent
            // (if we're not root) to not empty and after element.
            state = LeaveElementState();
            state.afterElement = true;
            state.empty = false;
            if ( IsDocumentState )
                _printer.Flush();
        }

        public override void ProcessingInstructionIO(string target, string code)
        {
        }

        public override void Comment(string text)
        {
        }

        public override void Comment(char[] chars, int start, int length)
        {
        }

        public override void Characters(char[] chars, int start, int length)
        {
            ElementState state;

            try {
                state = Content();
                state.doCData = state.inCData = false;
                PrintText( chars, start, length, true, true );
            } catch ( IOException except ) {
                throw new SAXException( except );
            }
        }

        protected internal virtual void Characters(string text, bool unescaped)
        {
            ElementState state;

            state = Content();
            state.doCData = state.inCData = false;
            PrintText( text, true, true );
        }

        //------------------------------------------//
        // Generic node serializing methods methods //
        //------------------------------------------//
        /// <summary>
        /// Called to serialize the document's DOCTYPE by the root element.
        ///
        /// This method will check if it has not been called before (<see cref="_started"/>),
        /// will serialize the document type declaration, and will serialize all
        /// pre-root comments and PIs that were accumulated in the document
        /// (see <see cref="SerializePreRoot"/>). Pre-root will be serialized even if
        /// this is not the first root element of the document.
        ///
        /// </summary>
        /// <param name="rootTagName">unused</param>
        /// <exception cref="IOException">if an I/O error occurred while serializing</exception>
        protected internal virtual void StartDocument(string rootTagName)
        {
            // Required to stop processing the DTD, even though the DTD
            // is not printed.
            _printer.LeaveDTD();

            _started = true;
            // Always serialize these, even if not te first root element.
            SerializePreRoot();
        }

        /// <summary>
        /// Called to serialize a DOM element. Equivalent to calling <see cref="StartElement"/>, <see cref="EndElement"/> and serializing everything
        /// in between, but better optimized.
        /// </summary>
        protected internal override void SerializeElement(Element elem)
        {
            Node         child;
            ElementState state;
            bool      preserveSpace;
            string       tagName;

            tagName = elem.TagName;
            state = ElementState;
            if ( IsDocumentState ) {
                // If this is the root element handle it differently.
                // If the first root element in the document, serialize
                // the document's DOCTYPE. Space preserving defaults
                // to that of the output format.
                if ( ! _started )
                    StartDocument( tagName );
            }
            // For any other element, if first in parent, then
            // use the parnet's space preserving.
            preserveSpace = state.preserveSpace;

            // Do not change the current element state yet.
            // This only happens in endElement().

            // Ignore all other attributes of the element, only printing
            // its contents.

            // If element has children, then serialize them, otherwise
            // serialize en empty tag.
            if ( elem.HasChildNodes() ) {
                // Enter an element state, and serialize the children
                // one by one. Finally, end the element.
                state = EnterElementState( null, null, tagName, preserveSpace );
                child = elem.FirstChild;
                while ( child != null ) {
                    SerializeNode( child );
                    child = child.NextSibling;
                }
                EndElementIO( tagName );
            } else {
                if ( ! IsDocumentState ) {
                    // After element but parent element is no longer empty.
                    state.afterElement = true;
                    state.empty = false;
                }
            }
        }

        /// <summary>Serialize the DOM node. This method is unique to the Text serializer.</summary>
        /// <param name="node">the node to serialize</param>
        protected internal override void SerializeNode(Node node)
        {
            // Based on the node type call the suitable SAX handler.
            // Only comments entities and documents which are not
            // handled by SAX are serialized directly.
            switch ( node.NodeType ) {
            case NodeConstants.TEXT_NODE : {
                string text;

                text = node.NodeValue;
                if ( text != null )
                    Characters( node.NodeValue, true );
                break;
            }

            case NodeConstants.CDATA_SECTION_NODE : {
                string text;

                text = node.NodeValue;
                if ( text != null )
                    Characters( node.NodeValue, true );
                break;
            }

            case NodeConstants.COMMENT_NODE :
                break;

            case NodeConstants.ENTITY_REFERENCE_NODE :
                // Ignore.
                break;

            case NodeConstants.PROCESSING_INSTRUCTION_NODE :
                break;

            case NodeConstants.ELEMENT_NODE :
                SerializeElement( (Element) node );
                break;

            case NodeConstants.DOCUMENT_NODE :
                // !!! Fall through
            case NodeConstants.DOCUMENT_FRAGMENT_NODE : {
                Node         child;

                // By definition this will happen if the node is a document,
                // document fragment, etc. Just serialize its contents. It will
                // work well for other nodes that we do not know how to serialize.
                child = node.FirstChild;
                while ( child != null ) {
                    SerializeNode( child );
                    child = child.NextSibling;
                }
                break;
            }

            default:
                break;
            }
        }

        protected internal override ElementState Content()
        {
            ElementState state;

            state = ElementState;
            if ( ! IsDocumentState ) {
                // If this is the first content in the element,
                // change the state to not-empty.
                if ( state.empty )
                    state.empty = false;
                // Except for one content type, all of them
                // are not last element. That one content
                // type will take care of itself.
                state.afterElement = false;
            }
            return state;
        }

        protected internal override string GetEntityRef(int ch)
        {
            return null;
        }
    }
}
