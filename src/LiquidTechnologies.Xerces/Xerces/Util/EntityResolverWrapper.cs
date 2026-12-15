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
// (org/apache/xerces/util/EntityResolverWrapper.java, commit 12a1d295).

using System;
using System.IO;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>This class wraps a SAX entity resolver in an XNI entity resolver.</summary>
    /// <seealso cref="EntityResolver"/>
    public class EntityResolverWrapper : XMLEntityResolver
    {
        //
        // Data
        //
        /// <summary>The SAX entity resolver.</summary>
        protected internal EntityResolver fEntityResolver;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public EntityResolverWrapper()
        {
        }

        /// <summary>Wraps the specified SAX entity resolver.</summary>
        public EntityResolverWrapper(EntityResolver entityResolver)
        {
            EntityResolver = entityResolver;
        }

        // setEntityResolver(EntityResolver)
        /// <summary>Returns the SAX entity resolver.</summary>
        public virtual EntityResolver EntityResolver
        {
            get
            {
                return fEntityResolver;
            }
            // <summary>Sets the SAX entity resolver.</summary>
            set
            {
                fEntityResolver = value;
            }
        }

        // getEntityResolver():EntityResolver
        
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

            // When both pubId and sysId are null, the user's entity resolver
            // can do nothing about it. We'd better not bother calling it.
            // This happens when the resourceIdentifier is a GrammarDescription,
            // which describes a schema grammar of some namespace, but without
            // any schema location hint. -Sg
            string pubId = resourceIdentifier.PublicId;
            string sysId = resourceIdentifier.ExpandedSystemId;
            if (pubId == null && sysId == null)
                return null;

            // resolve entity using SAX entity resolver
            if (fEntityResolver != null && resourceIdentifier != null) {
                try {
                    InputSource inputSource = fEntityResolver.ResolveEntity(pubId, sysId);
                    if (inputSource != null) {
                        string publicId = inputSource.PublicId;
                        string systemId = inputSource.SystemId;
                        string baseSystemId = resourceIdentifier.BaseSystemId;
                        Stream byteStream = inputSource.ByteStream;
                        TextReader charStream = inputSource.CharacterStream;
                        string encoding = inputSource.Encoding;
                        XMLInputSource xmlInputSource =
                            new XMLInputSource(publicId, systemId, baseSystemId);
                        xmlInputSource.ByteStream = byteStream;
                        xmlInputSource.CharacterStream = charStream;
                        xmlInputSource.Encoding = encoding;
                        return xmlInputSource;
                    }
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

        // resolveEntity(String,String,String):XMLInputSource
    }
}
