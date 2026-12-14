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
// (org/apache/xerces/util/DOMEntityResolverWrapper.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>This class wraps DOM entity resolver to XNI entity resolver.</summary>
    /// <seealso cref="LSResourceResolver"/>
    public class DOMEntityResolverWrapper : XMLEntityResolver
    {
        //
        // Data
        //
        /// <summary>XML 1.0 type constant according to DOM L3 LS CR spec "http://www.w3.org/TR/2003/CR-DOM-Level-3-LS-20031107"</summary>
        private static readonly string XML_TYPE = "http://www.w3.org/TR/REC-xml";

        /// <summary>XML Schema constant according to DOM L3 LS CR spec "http://www.w3.org/TR/2003/CR-DOM-Level-3-LS-20031107"</summary>
        private static readonly string XSD_TYPE = "http://www.w3.org/2001/XMLSchema";

        /// <summary>The DOM entity resolver.</summary>
        protected internal LSResourceResolver fEntityResolver;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public DOMEntityResolverWrapper()
        {
        }

        /// <summary>Wraps the specified DOM entity resolver.</summary>
        public DOMEntityResolverWrapper(LSResourceResolver entityResolver)
        {
            EntityResolver = entityResolver;
        }

        // setEntityResolver(LSResourceResolver)
        /// <summary>Returns the DOM entity resolver.</summary>
        public virtual LSResourceResolver EntityResolver
        {
            get
            {
                return fEntityResolver;
            }
            // <summary>Sets the DOM entity resolver.</summary>
            set
            {
                fEntityResolver = value;
            }
        }

        // getEntityResolver():LSResourceResolver
        
        //
        // XMLEntityResolver methods
        //
        /// <summary>
        /// Resolves an external parsed entity. If the entity cannot be
        /// resolved, this method should return null.
        /// </summary>
        /// <param name="resourceIdentifier">description of the resource to be resolved</param>
        /// <exception cref="XNIException">Thrown on general error.</exception>
        /// <exception cref="IOException">
        /// Thrown if resolved entity stream cannot be
        ///                      opened or some other i/o error occurs.
        /// </exception>
        public virtual XMLInputSource ResolveEntity(XMLResourceIdentifier resourceIdentifier)
        {
            // resolve entity using DOM entity resolver
            if (fEntityResolver != null) {
                // For entity resolution the type of the resource would be  XML TYPE
                // DOM L3 LS spec mention only the XML 1.0 recommendation right now
                LSInput inputSource =
                    resourceIdentifier == null
                        ? fEntityResolver.ResolveResource(
                            null,
                            null,
                            null,
                            null,
                            null)
                        : fEntityResolver.ResolveResource(
                            GetType(resourceIdentifier),
                            resourceIdentifier.Namespace,
                            resourceIdentifier.PublicId,
                            resourceIdentifier.LiteralSystemId,
                            resourceIdentifier.BaseSystemId);
                if (inputSource != null) {
                    string publicId = inputSource.PublicId;
                    string systemId = inputSource.SystemId;
                    string baseSystemId = inputSource.BaseURI;
                    Stream byteStream = inputSource.ByteStream;
                    TextReader charStream = inputSource.CharacterStream;
                    string encoding = inputSource.Encoding;
                    string data = inputSource.StringData;

                    /**
                     * An LSParser looks at inputs specified in LSInput in
                     * the following order: characterStream, byteStream,
                     * stringData, systemId, publicId.
                     */
                    XMLInputSource xmlInputSource =
                        new XMLInputSource(publicId, systemId, baseSystemId);

                    if (charStream != null) {
                        xmlInputSource.CharacterStream = charStream;
                    }
                    else if (byteStream != null) {
                        xmlInputSource.ByteStream = (Stream) byteStream;
                    }
                    else if (data != null && data.Length != 0) {
                        xmlInputSource.CharacterStream = new StringReader(data);
                    }
                    xmlInputSource.Encoding = encoding;
                    return xmlInputSource;
                }
            }

            // unable to resolve entity
            return null;
        }

        // resolveEntity(String,String,String):XMLInputSource
        /// <summary>Determines the type of resource being resolved *</summary>
        private string GetType(XMLResourceIdentifier resourceIdentifier)
        {
            if (resourceIdentifier is XMLGrammarDescription) {
                XMLGrammarDescription desc = (XMLGrammarDescription) resourceIdentifier;
                if (XMLGrammarDescriptionConstants.XML_SCHEMA.Equals(desc.GrammarType, StringComparison.Ordinal)) {
                    return XSD_TYPE;
                }
            }
            return XML_TYPE;
        }

        // getType(XMLResourceIdentifier):String
    }
}
