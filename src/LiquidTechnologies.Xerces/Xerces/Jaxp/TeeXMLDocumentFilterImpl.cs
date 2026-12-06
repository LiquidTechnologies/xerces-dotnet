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
// (org/apache/xerces/jaxp/TeeXMLDocumentFilterImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Jaxp
{
    /// <summary>XMLDocumentHandler which forks the pipeline to two other components.</summary>
    internal class TeeXMLDocumentFilterImpl : XMLDocumentFilter
    {
        /// <summary>
        /// The next component in the pipeline who receives the event.
        /// This component receives events after the "side" handler
        /// receives them.
        /// </summary>
        private XMLDocumentHandler next;

        /// <summary>The component who intercepts events.</summary>
        private XMLDocumentHandler side;

        /// <summary>The source of the event.</summary>
        private XMLDocumentSource source;

        public virtual XMLDocumentHandler Side
        {
            get
            {
                return side;
            }
            set
            {
                this.side = value;
            }
        }

        public virtual XMLDocumentSource DocumentSource
        {
            get
            {
                return source;
            }
            set
            {
                this.source = value;
            }
        }

        public virtual XMLDocumentHandler DocumentHandler
        {
            get
            {
                return next;
            }
            set
            {
                next = value;
            }
        }

        //
        //
        //  XMLDocumentHandler implementation
        //
        //
        public virtual void Characters(XMLString text, Augmentations augs)
        {
            side.Characters(text, augs);
            next.Characters(text, augs);
        }

        public virtual void Comment(XMLString text, Augmentations augs)
        {
            side.Comment(text, augs);
            next.Comment(text, augs);
        }

        public virtual void DoctypeDecl(string rootElement, string publicId, string systemId, Augmentations augs)
        {
            side.DoctypeDecl(rootElement, publicId, systemId, augs);
            next.DoctypeDecl(rootElement, publicId, systemId, augs);
        }

        public virtual void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            side.EmptyElement(element, attributes, augs);
            next.EmptyElement(element, attributes, augs);
        }

        public virtual void EndCDATA(Augmentations augs)
        {
            side.EndCDATA(augs);
            next.EndCDATA(augs);
        }

        public virtual void EndDocument(Augmentations augs)
        {
            side.EndDocument(augs);
            next.EndDocument(augs);
        }

        public virtual void EndElement(QName element, Augmentations augs)
        {
            side.EndElement(element, augs);
            next.EndElement(element, augs);
        }

        public virtual void EndGeneralEntity(string name, Augmentations augs)
        {
            side.EndGeneralEntity(name, augs);
            next.EndGeneralEntity(name, augs);
        }

        public virtual void IgnorableWhitespace(XMLString text, Augmentations augs)
        {
            side.IgnorableWhitespace(text, augs);
            next.IgnorableWhitespace(text, augs);
        }

        public virtual void ProcessingInstruction(string target, XMLString data, Augmentations augs)
        {
            side.ProcessingInstruction(target, data, augs);
            next.ProcessingInstruction(target, data, augs);
        }

        public virtual void StartCDATA(Augmentations augs)
        {
            side.StartCDATA(augs);
            next.StartCDATA(augs);
        }

        public virtual void StartDocument(XMLLocator locator, string encoding, NamespaceContext namespaceContext, Augmentations augs)
        {
            side.StartDocument(locator, encoding, namespaceContext, augs);
            next.StartDocument(locator, encoding, namespaceContext, augs);
        }

        public virtual void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            side.StartElement(element, attributes, augs);
            next.StartElement(element, attributes, augs);
        }

        public virtual void StartGeneralEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augs)
        {
            side.StartGeneralEntity(name, identifier, encoding, augs);
            next.StartGeneralEntity(name, identifier, encoding, augs);
        }

        public virtual void TextDecl(string version, string encoding, Augmentations augs)
        {
            side.TextDecl(version, encoding, augs);
            next.TextDecl(version, encoding, augs);
        }

        public virtual void XmlDecl(string version, string encoding, string standalone, Augmentations augs)
        {
            side.XmlDecl(version, encoding, standalone, augs);
            next.XmlDecl(version, encoding, standalone, augs);
        }
    }
}
