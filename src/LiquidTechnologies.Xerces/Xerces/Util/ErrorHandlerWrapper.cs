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
// (org/apache/xerces/util/ErrorHandlerWrapper.java, commit d1046958).

using System;
using System.Text;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>This class wraps a SAX error handler in an XNI error handler.</summary>
    /// <seealso cref="ErrorHandler"/>
    public class ErrorHandlerWrapper : XMLErrorHandler
    {
        //
        // Data
        //
        /// <summary>The SAX error handler.</summary>
        protected internal ErrorHandler fErrorHandler;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public ErrorHandlerWrapper()
        {
        }

        /// <summary>Wraps the specified SAX error handler.</summary>
        public ErrorHandlerWrapper(ErrorHandler errorHandler)
        {
            ErrorHandler = errorHandler;
        }

        // setErrorHandler(ErrorHandler)
        /// <summary>Returns the SAX error handler.</summary>
        public virtual ErrorHandler ErrorHandler
        {
            get
            {
                return fErrorHandler;
            }
            // <summary>Sets the SAX error handler.</summary>
            set
            {
                fErrorHandler = value;
            }
        }

        // getErrorHandler():ErrorHandler
        
        //
        // XMLErrorHandler methods
        //
        /// <summary>
        /// Reports a warning. Warnings are non-fatal and can be safely ignored
        /// by most applications.
        /// </summary>
        /// <param name="domain">
        /// The domain of the warning. The domain can be any
        ///                  string but is suggested to be a valid URI. The
        ///                  domain can be used to conveniently specify a web
        ///                  site location of the relevent specification or
        ///                  document pertaining to this warning.
        /// </param>
        /// <param name="key">
        /// The warning key. This key can be any string and
        ///                  is implementation dependent.
        /// </param>
        /// <param name="exception">Exception.</param>
        /// <exception cref="XNIException">
        /// Thrown to signal that the parser should stop
        ///                      parsing the document.
        /// </exception>
        public virtual void Warning(string domain, string key, XMLParseException exception)
        {

            if (fErrorHandler != null) {
                SAXParseException saxException = CreateSAXParseException(exception);

                try {
                    fErrorHandler.Warning(saxException);
                }
                catch (SAXParseException e) {
                    throw CreateXMLParseException(e);
                }
                catch (SAXException e) {
                    throw CreateXNIException(e);
                }
            }
        }

        // warning(String,String,XMLParseException)
        /// <summary>
        /// Reports an error. Errors are non-fatal and usually signify that the
        /// document is invalid with respect to its grammar(s).
        /// </summary>
        /// <param name="domain">
        /// The domain of the error. The domain can be any
        ///                  string but is suggested to be a valid URI. The
        ///                  domain can be used to conveniently specify a web
        ///                  site location of the relevent specification or
        ///                  document pertaining to this error.
        /// </param>
        /// <param name="key">
        /// The error key. This key can be any string and
        ///                  is implementation dependent.
        /// </param>
        /// <param name="exception">Exception.</param>
        /// <exception cref="XNIException">
        /// Thrown to signal that the parser should stop
        ///                      parsing the document.
        /// </exception>
        public virtual void Error(string domain, string key, XMLParseException exception)
        {

            if (fErrorHandler != null) {
                SAXParseException saxException = CreateSAXParseException(exception);

                try {
                    fErrorHandler.Error(saxException);
                }
                catch (SAXParseException e) {
                    throw CreateXMLParseException(e);
                }
                catch (SAXException e) {
                    throw CreateXNIException(e);
                }
            }
        }

        // error(String,String,XMLParseException)
        /// <summary>
        /// Report a fatal error. Fatal errors usually occur when the document
        /// is not well-formed and signifies that the parser cannot continue
        /// normal operation.
        ///
        /// <strong>Note:</strong> The error handler should <em>always</em>
        /// throw an <c>XNIException</c> from this method. This exception
        /// can either be the same exception that is passed as a parameter to
        /// the method or a new XNI exception object. If the registered error
        /// handler fails to throw an exception, the continuing operation of
        /// the parser is undetermined.
        /// </summary>
        /// <param name="domain">
        /// The domain of the fatal error. The domain can be
        ///                  any string but is suggested to be a valid URI. The
        ///                  domain can be used to conveniently specify a web
        ///                  site location of the relevent specification or
        ///                  document pertaining to this fatal error.
        /// </param>
        /// <param name="key">
        /// The fatal error key. This key can be any string
        ///                  and is implementation dependent.
        /// </param>
        /// <param name="exception">Exception.</param>
        /// <exception cref="XNIException">
        /// Thrown to signal that the parser should stop
        ///                      parsing the document.
        /// </exception>
        public virtual void FatalError(string domain, string key, XMLParseException exception)
        {

            if (fErrorHandler != null) {
                SAXParseException saxException = CreateSAXParseException(exception);

                try {
                    fErrorHandler.FatalError(saxException);
                }
                catch (SAXParseException e) {
                    throw CreateXMLParseException(e);
                }
                catch (SAXException e) {
                    throw CreateXNIException(e);
                }
            }
        }

        // fatalError(String,String,XMLParseException)
        
        //
        // Protected methods
        //
        /// <summary>Creates a SAXParseException from an XMLParseException.</summary>
        protected internal static SAXParseException CreateSAXParseException(XMLParseException exception)
        {
            return new SAXParseException(exception.Message,
                                         exception.PublicId,
                                         exception.ExpandedSystemId,
                                         exception.LineNumber,
                                         exception.ColumnNumber,
                                         exception.Exception);
        }

        // createSAXParseException(XMLParseException):SAXParseException
        /// <summary>Creates an XMLParseException from a SAXParseException.</summary>
        protected internal static XMLParseException CreateXMLParseException(SAXParseException exception)
        {
            string fPublicId = exception.PublicId;
            string fExpandedSystemId = exception.SystemId;
            int fLineNumber = exception.LineNumber;
            int fColumnNumber = exception.ColumnNumber;
            XMLLocator location = new SAXExceptionLocator(fPublicId, fExpandedSystemId, fColumnNumber, fLineNumber);
            return new XMLParseException(location, exception.Message,exception);
        }

        // PORT: Java anonymous XMLLocator in createXMLParseException.
        private sealed class SAXExceptionLocator : XMLLocator
        {
            private readonly string fPublicId;
            private readonly string fExpandedSystemId;
            private readonly int fColumnNumber;
            private readonly int fLineNumber;

            internal SAXExceptionLocator(string publicId, string expandedSystemId, int columnNumber, int lineNumber)
            {
                fPublicId = publicId;
                fExpandedSystemId = expandedSystemId;
                fColumnNumber = columnNumber;
                fLineNumber = lineNumber;
            }

            public string PublicId => fPublicId;
            public string ExpandedSystemId => fExpandedSystemId;
            public string BaseSystemId => null;
            public string LiteralSystemId => null;
            public int ColumnNumber => fColumnNumber;
            public int LineNumber => fLineNumber;
            public int CharacterOffset => -1;
            public string Encoding => null;
            public string XMLVersion => null;
        }

        // createXMLParseException(SAXParseException):XMLParseException
        /// <summary>
        /// Creates an XNIException from a SAXException.
        /// NOTE:  care should be taken *not* to call this with a SAXParseException; this will
        /// lose information!!!
        /// </summary>
        protected internal static XNIException CreateXNIException(SAXException exception)
        {
            return new XNIException(exception.Message,exception);
        }

        // createXNIException(SAXException):XMLParseException
    }
}
