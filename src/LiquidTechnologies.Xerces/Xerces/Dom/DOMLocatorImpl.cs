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
// (org/apache/xerces/dom/DOMLocatorImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// <c>DOMLocatorImpl</c> is an implementation that describes a location (e.g.
    /// where an error occurred).
    /// See also the <a href='http://www.w3.org/TR/2001/WD-DOM-Level-3-Core-20010913'>Document Object Model (DOM) Level 3 Core Specification</a>.
    ///
    /// </summary>
    public class DOMLocatorImpl : DOMLocator
    {
        //
        // Data
        //
        /// <summary>
        /// The column number where the error occurred,
        /// or -1 if there is no column number available.
        /// </summary>
        public int fColumnNumber = -1;

        /// <summary>
        /// The line number where the error occurred,
        /// or -1 if there is no line number available.
        /// </summary>
        public int fLineNumber = -1;

        /// <summary>related data node</summary>
        public Node fRelatedNode = null;

        /// <summary>
        /// The URI where the error occurred,
        /// or null if there is no URI available.
        /// </summary>
        public string fUri = null;

        /// <summary>
        /// The byte offset into the input source this locator is pointing to or -1
        /// if there is no byte offset available
        /// </summary>
        public int fByteOffset = -1;

        /// <summary>
        /// The UTF-16, as defined in [Unicode] and Amendment 1 of [ISO/IEC 10646],
        /// offset into the input source this locator is pointing to or -1 if there
        /// is no UTF-16 offset available.
        /// </summary>
        public int fUtf16Offset = -1;

        //
        // Constructors
        //
        public DOMLocatorImpl()
        {
        }

        public DOMLocatorImpl(int lineNumber, int columnNumber, string uri)
        {
            fLineNumber = lineNumber ;
            fColumnNumber = columnNumber ;
            fUri = uri;
        }

        // DOMLocatorImpl (int lineNumber, int columnNumber, String uri )
        public DOMLocatorImpl(int lineNumber, int columnNumber, int utf16Offset, string uri)
        {
            fLineNumber = lineNumber ;
            fColumnNumber = columnNumber ;
            fUri = uri;
            fUtf16Offset = utf16Offset;
        }

        // DOMLocatorImpl (int lineNumber, int columnNumber, int utf16Offset, String uri )
        public DOMLocatorImpl(int lineNumber, int columnNumber, int byteoffset, Node relatedData, string uri)
        {
            fLineNumber = lineNumber ;
            fColumnNumber = columnNumber ;
            fByteOffset = byteoffset ;
            fRelatedNode = relatedData ;
            fUri = uri;
        }

        // DOMLocatorImpl (int lineNumber, int columnNumber, int offset, Node errorNode, String uri )
        public DOMLocatorImpl(int lineNumber, int columnNumber, int byteoffset, Node relatedData, string uri, int utf16Offset)
        {
            fLineNumber = lineNumber ;
            fColumnNumber = columnNumber ;
            fByteOffset = byteoffset ;
            fRelatedNode = relatedData ;
            fUri = uri;
            fUtf16Offset = utf16Offset;
        }

        // DOMLocatorImpl (int lineNumber, int columnNumber, int offset, Node errorNode, String uri )
        /// <summary>
        /// The line number where the error occurred, or -1 if there is no line
        /// number available.
        /// </summary>
        public virtual int LineNumber
        {
            get
            {
                return fLineNumber;
            }
        }

        /// <summary>
        /// The column number where the error occurred, or -1 if there is no column
        /// number available.
        /// </summary>
        public virtual int ColumnNumber
        {
            get
            {
                return fColumnNumber;
            }
        }

        /// <summary>The URI where the error occurred, or null if there is no URI available.</summary>
        public virtual string Uri
        {
            get
            {
                return fUri;
            }
        }

        public virtual Node RelatedNode
        {
            get
            {
                return fRelatedNode;
            }
        }

        /// <summary>
        /// The byte offset into the input source this locator is pointing to or -1
        /// if there is no byte offset available
        /// </summary>
        public virtual int ByteOffset
        {
            get
            {
                return fByteOffset;
            }
        }

        /// <summary>
        /// The UTF-16, as defined in [Unicode] and Amendment 1 of [ISO/IEC 10646],
        /// offset into the input source this locator is pointing to or -1 if there
        /// is no UTF-16 offset available.
        /// </summary>
        public virtual int Utf16Offset
        {
            get
            {
                return fUtf16Offset;
            }
        }
    }
}
