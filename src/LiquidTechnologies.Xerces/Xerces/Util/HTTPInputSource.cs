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
// (org/apache/xerces/util/HTTPInputSource.java, commit d1046958).

using System;
using System.Collections;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>
    /// This class represents an input source for an XML resource
    /// retrievable over HTTP. In addition to the properties
    /// provided by an <c>XMLInputSource</c> an HTTP input
    /// source also has HTTP request properties and a preference
    /// whether HTTP redirects will be followed. Note that these
    /// properties will only be used if reading this input source
    /// will induce an HTTP connection.
    /// </summary>
    public sealed class HTTPInputSource : XMLInputSource
    {
        //
        // Data
        //
        /// <summary>Preference for whether HTTP redirects should be followed. *</summary>
        internal bool fFollowRedirects = true;

        /// <summary>HTTP request properties. *</summary>
        internal IDictionary fHTTPRequestProperties = new Hashtable();

        //
        // Constructors
        //
        /// <summary>
        /// Constructs an input source from just the public and system
        /// identifiers, leaving resolution of the entity and opening of
        /// the input stream up to the caller.
        /// </summary>
        /// <param name="publicId">the public identifier, if known</param>
        /// <param name="systemId">
        /// the system identifier. This value should
        ///                     always be set, if possible, and can be
        ///                     relative or absolute. If the system identifier
        ///                     is relative, then the base system identifier
        ///                     should also be set.
        /// </param>
        /// <param name="baseSystemId">
        /// the base system identifier. This value should
        ///                     always be an absolute base URI applicable to the system identifier.
        /// </param>
        public HTTPInputSource(string publicId, string systemId, string baseSystemId) : base(publicId, systemId, baseSystemId)
        {
        }

        // <init>(String,String,String)
        /// <summary>
        /// Constructs an input source from a XMLResourceIdentifier
        /// object, leaving resolution of the entity and opening of
        /// the input stream up to the caller.
        /// </summary>
        /// <param name="resourceIdentifier">the XMLResourceIdentifier containing the information</param>
        public HTTPInputSource(XMLResourceIdentifier resourceIdentifier) : base(resourceIdentifier)
        {
        }

        // <init>(XMLResourceIdentifier)
        /// <summary>Constructs an input source from a byte stream.</summary>
        /// <param name="publicId">the public identifier, if known</param>
        /// <param name="systemId">
        /// the system identifier. This value should
        ///                     always be set, if possible, and can be
        ///                     relative or absolute. If the system identifier
        ///                     is relative, then the base system identifier
        ///                     should also be set.
        /// </param>
        /// <param name="baseSystemId">
        /// the base system identifier. This value should
        ///                     always be an absolute base URI applicable to the system identifier.
        /// </param>
        /// <param name="byteStream">The byte stream.</param>
        /// <param name="encoding">The encoding of the byte stream, if known.</param>
        public HTTPInputSource(string publicId, string systemId, string baseSystemId, Stream byteStream, string encoding) : base(publicId, systemId, baseSystemId, byteStream, encoding)
        {
        }

        // <init>(String,String,String,InputStream,String)
        /// <summary>Constructs an input source from a character stream.</summary>
        /// <param name="publicId">the public identifier, if known</param>
        /// <param name="systemId">
        /// the system identifier. This value should
        ///                     always be set, if possible, and can be
        ///                     relative or absolute. If the system identifier
        ///                     is relative, then the base system identifier
        ///                     should also be set.
        /// </param>
        /// <param name="baseSystemId">
        /// the base system identifier. This value should
        ///                     always be an absolute base URI applicable to the system identifier.
        /// </param>
        /// <param name="charStream">the character stream</param>
        /// <param name="encoding">
        /// the original encoding of the byte stream
        ///                     used by the reader, if known
        /// </param>
        public HTTPInputSource(string publicId, string systemId, string baseSystemId, TextReader charStream, string encoding) : base(publicId, systemId, baseSystemId, charStream, encoding)
        {
        }

        // <init>(String,String,String,Reader,String)
        
        //
        // Public methods
        //
        /// <summary>
        /// Returns the preference whether HTTP redirects should
        /// be followed. By default HTTP redirects will be followed.
        /// </summary>
        public bool FollowHTTPRedirects
        {
            get
            {
                return fFollowRedirects;
            }
            // <summary>
            // Sets the preference whether HTTP redirects should
            // be followed. By default HTTP redirects will be followed.
            // </summary>
            set
            {
                fFollowRedirects = value;
            }
        }

        // setFollowHTTPRedirects(boolean)
        /// <summary>
        /// Returns the value of the request property
        /// associated with the given property name.
        /// </summary>
        /// <param name="key">the name of the request property</param>
        /// <returns>
        /// the value of the request property or
        /// <c>null</c> if this property has not
        /// been set
        /// </returns>
        public string GetHTTPRequestProperty(string key)
        {
            return (string) fHTTPRequestProperties[key];
        }

        // getHTTPRequestProperty(String):String
        /// <summary>
        /// Returns an iterator for the request properties this
        /// input source contains. Each object returned by the
        /// iterator is an instance of <c>java.util.Map.Entry</c>
        /// where each key and value are a pair of strings corresponding
        /// to the name and value of a request property.
        /// </summary>
        /// <returns>
        /// an iterator for the request properties this
        /// input source contains
        /// </returns>
        public Iterator HTTPRequestProperties
        {
            get
            {
                // PORT: iterates DictionaryEntry values (Java: Map.Entry).
                return ((IEnumerable) fHTTPRequestProperties).ToIterator();
            }
        }

        // getHTTPRequestProperties():Iterator
        /// <summary>
        /// Sets the value of the request property
        /// associated with the given property name.
        /// </summary>
        /// <param name="key">the name of the request property</param>
        /// <param name="value">the value of the request property</param>
        public void SetHTTPRequestProperty(string key, string value)
        {
            if (value != null) {
                fHTTPRequestProperties[key] = value;
            }
            else {
                fHTTPRequestProperties.Remove(key);
            }
        }

        // setHTTPRequestProperty(String,String)
    }
}
