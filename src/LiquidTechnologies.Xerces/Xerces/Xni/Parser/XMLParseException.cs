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
// (org/apache/xerces/xni/parser/XMLParseException.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Xni.Parser
{
    /// <summary>
    /// A parsing exception. This exception is different from the standard
    /// XNI exception in that it stores the location in the document (or
    /// its entities) where the exception occurred.
    /// </summary>
    public class XMLParseException : XNIException
    {
        //
        // Data
        //
        /// <summary>Public identifier.</summary>
        protected internal string fPublicId;

        /// <summary>literal System identifier.</summary>
        protected internal string fLiteralSystemId;

        /// <summary>expanded System identifier.</summary>
        protected internal string fExpandedSystemId;

        /// <summary>Base system identifier.</summary>
        protected internal string fBaseSystemId;

        /// <summary>Line number.</summary>
        protected internal int fLineNumber = -1;

        /// <summary>Column number.</summary>
        protected internal int fColumnNumber = -1;

        /// <summary>Character offset.</summary>
        protected internal int fCharacterOffset = -1;

        //
        // Constructors
        //
        /// <summary>Constructs an XML parse exception with an <c>XMLLocator</c> and a message.</summary>
        /// <param name="locator">an <c>XMLLocator</c></param>
        /// <param name="message">the exception message</param>
        public XMLParseException(XMLLocator locator, string message) : base(message)
        {

            if (locator != null) {
                fPublicId = locator.PublicId;
                fLiteralSystemId = locator.LiteralSystemId;
                fExpandedSystemId = locator.ExpandedSystemId;
                fBaseSystemId = locator.BaseSystemId;
                fLineNumber = locator.LineNumber;
                fColumnNumber = locator.ColumnNumber;
                fCharacterOffset = locator.CharacterOffset;
            }
        }

        // <init>(XMLLocator,String)
        /// <summary>Constructs an XML parse exception with an <c>XMLLocator</c>, a message, and a wrapped exception.</summary>
        /// <param name="locator">an <c>XMLLocator</c></param>
        /// <param name="message">the exception message</param>
        /// <param name="exception">the wrapped exception</param>
        public XMLParseException(XMLLocator locator, string message, Exception exception) : base(message, exception)
        {

            if (locator != null) {
                fPublicId = locator.PublicId;
                fLiteralSystemId = locator.LiteralSystemId;
                fExpandedSystemId = locator.ExpandedSystemId;
                fBaseSystemId = locator.BaseSystemId;
                fLineNumber = locator.LineNumber;
                fColumnNumber = locator.ColumnNumber;
                fCharacterOffset = locator.CharacterOffset;
            }
        }

        // <init>(XMLLocator,String,Exception)
        
        //
        // Public methods
        //
        /// <summary>Returns the public identifier.</summary>
        public virtual string PublicId
        {
            get
            {
                return fPublicId;
            }
        }

        // getPublicId():String
        /// <summary>Returns the expanded system identifier.</summary>
        public virtual string ExpandedSystemId
        {
            get
            {
                return fExpandedSystemId;
            }
        }

        // getExpandedSystemId():String
        /// <summary>Returns the literal system identifier.</summary>
        public virtual string LiteralSystemId
        {
            get
            {
                return fLiteralSystemId;
            }
        }

        // getLiteralSystemId():String
        /// <summary>Returns the URI against which the system identifier should be resolved.</summary>
        public virtual string BaseSystemId
        {
            get
            {
                return fBaseSystemId;
            }
        }

        // getBaseSystemId():String
        /// <summary>Returns the line number.</summary>
        public virtual int LineNumber
        {
            get
            {
                return fLineNumber;
            }
        }

        // getLineNumber():int
        /// <summary>Returns the row number.</summary>
        public virtual int ColumnNumber
        {
            get
            {
                return fColumnNumber;
            }
        }

        // getRowNumber():int
        /// <summary>Returns the character offset.</summary>
        public virtual int CharacterOffset
        {
            get
            {
                return fCharacterOffset;
            }
        }

        // getCharacterOffset():int
        
        //
        // Object methods
        //
        /// <summary>Returns a string representation of this object.</summary>
        public override string ToString()
        {

            StringBuilder str = new StringBuilder();
            if (fPublicId != null) {
                str.Append(fPublicId);
            }
            str.Append(':');
            if (fLiteralSystemId != null) {
                str.Append(fLiteralSystemId);
            }
            str.Append(':');
            if (fExpandedSystemId != null) {
                str.Append(fExpandedSystemId);
            }
            str.Append(':');
            if (fBaseSystemId != null) {
                str.Append(fBaseSystemId);
            }
            str.Append(':');
            str.Append(fLineNumber);
            str.Append(':');
            str.Append(fColumnNumber);
            str.Append(':');
            str.Append(fCharacterOffset);
            str.Append(':');
            string message = Message;
            if (message == null) {
                Exception exception = Exception;
                if (exception != null) {
                    message = exception.Message;
                }
            }
            if (message != null) {
                str.Append(message);
            }
            return str.ToString();
        }

        // toString():String
    }
}
