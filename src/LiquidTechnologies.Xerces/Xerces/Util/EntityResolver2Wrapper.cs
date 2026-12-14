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
// (org/apache/xerces/util/EntityResolver2Wrapper.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>This class wraps a SAX entity resolver (EntityResolver2) in an XNI entity resolver.</summary>
    public class EntityResolver2Wrapper : ExternalSubsetResolver
    {
        //
        // Data
        //
        /// <summary>An instance of SAX2 Extensions 1.1's EntityResolver2.</summary>
        protected internal EntityResolver2 fEntityResolver;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public EntityResolver2Wrapper()
        {
        }

        /// <summary>Creates a new instance wrapping the given SAX entity resolver.</summary>
        /// <param name="entityResolver">the SAX entity resolver to wrap</param>
        public EntityResolver2Wrapper(EntityResolver2 entityResolver)
        {
            EntityResolver = entityResolver;
        }

        // setEntityResolver(EntityResolver2)
        /// <summary>Returns the SAX entity resolver wrapped by this object.</summary>
        /// <returns>the SAX entity resolver wrapped by this object</returns>
        public virtual EntityResolver2 EntityResolver
        {
            get
            {
                return fEntityResolver;
            }
            // <summary>Sets the SAX entity resolver wrapped by this object.</summary>
            // <param name="entityResolver">the SAX entity resolver to wrap</param>
            set
            {
                fEntityResolver = value;
            }
        }

        // getEntityResolver():EntityResolver2
        
        //
        // ExternalSubsetResolver methods
        //
        /// <summary>
        /// Locates an external subset for documents which do not explicitly
        /// provide one. If no external subset is provided, this method should
        /// return <c>null</c>.
        /// </summary>
        /// <param name="grammarDescription">a description of the DTD</param>
        /// <exception cref="XNIException">Thrown on general error.</exception>
        /// <exception cref="IOException">
        /// Thrown if resolved entity stream cannot be
        ///                      opened or some other i/o error occurs.
        /// </exception>
        public virtual XMLInputSource GetExternalSubset(XMLDTDDescription grammarDescription)
        {

            if (fEntityResolver != null) {

                string name = grammarDescription.RootName;
                string baseURI = grammarDescription.BaseSystemId;

                // Resolve using EntityResolver2
                try {
                    InputSource inputSource = fEntityResolver.GetExternalSubset(name, baseURI);
                    return (inputSource != null) ? CreateXMLInputSource(inputSource, baseURI) : null;
                }
                // error resolving external subset
                catch (SAXException e) {
                    Exception ex = e.Exception;
                    if (ex == null) {
                        ex = e;
                    }
                    throw new XNIException(ex);
                }
            }

            // unable to resolve external subset
            return null;
        }

        // getExternalSubset(XMLDTDDescription):XMLInputSource
        
        //
        // XMLEntityResolver methods
        //
        /// <summary>
        /// Resolves an external parsed entity. If the entity cannot be
        /// resolved, this method should return null.
        /// </summary>
        /// <param name="resourceIdentifier">contains the physical co-ordinates of the resource to be resolved</param>
        /// <exception cref="XNIException">Thrown on general error.</exception>
        /// <exception cref="IOException">
        /// Thrown if resolved entity stream cannot be
        ///                      opened or some other i/o error occurs.
        /// </exception>
        public virtual XMLInputSource ResolveEntity(XMLResourceIdentifier resourceIdentifier)
        {

            if (fEntityResolver != null) {

                string pubId = resourceIdentifier.PublicId;
                string sysId = resourceIdentifier.LiteralSystemId;
                string baseURI = resourceIdentifier.BaseSystemId;
                string name = null;
                if (resourceIdentifier is XMLDTDDescription) {
                    name = "[dtd]";
                }
                else if (resourceIdentifier is XMLEntityDescription) {
                    name = ((XMLEntityDescription) resourceIdentifier).EntityName;
                }

                // When both pubId and sysId are null, the user's entity resolver
                // can do nothing about it. We'd better not bother calling it.
                // This happens when the resourceIdentifier is a GrammarDescription,
                // which describes a schema grammar of some namespace, but without
                // any schema location hint. -Sg
                if (pubId == null && sysId == null) {
                    return null;
                }

                // Resolve using EntityResolver2
                try {
                    InputSource inputSource =
                        fEntityResolver.ResolveEntity(name, pubId, baseURI, sysId);
                    return (inputSource != null) ? CreateXMLInputSource(inputSource, baseURI) : null;
                }
                // error resolving entity
                catch (SAXException e) {
                    Exception ex = e.Exception;
                    if (ex == null) {
                        ex = e;
                    }
                    throw new XNIException(ex);
                }
            }

            // unable to resolve entity
            return null;
        }

        // resolveEntity(XMLResourceIdentifier):XMLInputSource
        /// <summary>Creates an XMLInputSource from a SAX InputSource.</summary>
        private XMLInputSource CreateXMLInputSource(InputSource source, string baseURI)
        {

            string publicId = source.PublicId;
            string systemId = source.SystemId;
            string baseSystemId = baseURI;
            Stream byteStream = source.ByteStream;
            TextReader charStream = source.CharacterStream;
            string encoding = source.Encoding;
            XMLInputSource xmlInputSource =
                new XMLInputSource(publicId, systemId, baseSystemId);
            xmlInputSource.ByteStream = byteStream;
            xmlInputSource.CharacterStream = charStream;
            xmlInputSource.Encoding = encoding;
            return xmlInputSource;
        }

        // createXMLInputSource(InputSource,String):XMLInputSource
    }
}
