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
// (org/apache/xerces/util/DOMErrorHandlerWrapper.java, commit 12a1d295).

using System;
using System.Collections;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Util
{
    /// <summary>This class handles DOM errors .</summary>
    /// <seealso cref="DOMErrorHandler"/>
    public class DOMErrorHandlerWrapper : XMLErrorHandler, DOMErrorHandler
    {
        // It keeps the reference of DOMErrorHandler of application
        protected internal DOMErrorHandler fDomErrorHandler;

        // Error Status
        internal bool eStatus = true;

        // Print writer
        protected internal TextWriter fOut;

        // some components may set error node
        // @see DOMNormalizer.
        public Node fCurrentNode;

        /// <summary>Error code for comparisons. *</summary>
        protected internal readonly XMLErrorCode fErrorCode = new XMLErrorCode(null, null);

        protected internal readonly DOMErrorImpl fDOMError = new DOMErrorImpl();

        //
        // Constructors
        //
        
        // Default constructor /
        public DOMErrorHandlerWrapper()
        {
            fOut = JavaWriters.PrintWriter(Console.Error);
        }

        public DOMErrorHandlerWrapper(DOMErrorHandler domErrorHandler)
        {
            fDomErrorHandler = domErrorHandler;
        }

        // setErrorHandler(ErrorHandler)
        public virtual DOMErrorHandler ErrorHandler
        {
            get
            {
                return fDomErrorHandler;
            }
            // <summary>Sets the DOM error handler.</summary>
            set
            {
                fDomErrorHandler = value;
            }
        }

        //getErrorHandler()
        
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
            fDOMError.fSeverity = DOMErrorConstants.SEVERITY_WARNING;
            fDOMError.fException = exception;
            // REVISIT: May need to lookup from DOMErrorTypeMap in the future.
            fDOMError.fType = key;
            fDOMError.fRelatedData = fDOMError.fMessage = exception.Message;
            DOMLocatorImpl locator = fDOMError.fLocator;
            if (locator != null) {
                locator.fColumnNumber = exception.ColumnNumber;
                locator.fLineNumber = exception.LineNumber;
                locator.fUtf16Offset = exception.CharacterOffset;
                locator.fUri = exception.ExpandedSystemId;
                locator.fRelatedNode = fCurrentNode;
            }
            if (fDomErrorHandler != null) {
                fDomErrorHandler.HandleError(fDOMError);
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
            fDOMError.fSeverity = DOMErrorConstants.SEVERITY_ERROR;
            fDOMError.fException = exception;
            // REVISIT: May need to lookup from DOMErrorTypeMap in the future.
            fDOMError.fType = key;
            fDOMError.fRelatedData = fDOMError.fMessage = exception.Message;
            DOMLocatorImpl locator = fDOMError.fLocator;
            if (locator != null) {
                locator.fColumnNumber = exception.ColumnNumber;
                locator.fLineNumber = exception.LineNumber;
                locator.fUtf16Offset = exception.CharacterOffset;
                locator.fUri = exception.ExpandedSystemId;
                locator.fRelatedNode= fCurrentNode;
            }
            if (fDomErrorHandler != null) {
                fDomErrorHandler.HandleError(fDOMError);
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
            fDOMError.fSeverity = DOMErrorConstants.SEVERITY_FATAL_ERROR;
            fDOMError.fException = exception;
            fErrorCode.SetValues(domain, key);
            string domErrorType = DOMErrorTypeMap.GetDOMErrorType(fErrorCode);
            fDOMError.fType = (domErrorType != null) ? domErrorType : key;
            fDOMError.fRelatedData = fDOMError.fMessage = exception.Message;
            DOMLocatorImpl locator = fDOMError.fLocator;
            if (locator != null) {
                locator.fColumnNumber = exception.ColumnNumber;
                locator.fLineNumber = exception.LineNumber;
                locator.fUtf16Offset = exception.CharacterOffset;
                locator.fUri = exception.ExpandedSystemId;
                locator.fRelatedNode = fCurrentNode;
            }
            if (fDomErrorHandler != null) {
                fDomErrorHandler.HandleError(fDOMError);
            }
        }

        // fatalError(String,String,XMLParseException)
        public virtual bool HandleError(DOMError error)
        {
            PrintError(error);
            return eStatus;
        }

        /// <summary>Prints the error message.</summary>
        private void PrintError(DOMError error)
        {
            int severity = error.Severity;
            fOut.Write("[");
            if ( severity == DOMErrorConstants.SEVERITY_WARNING) {
                fOut.Write("Warning");
            } else if ( severity == DOMErrorConstants.SEVERITY_ERROR) {
                fOut.Write("Error");
            } else {
                fOut.Write("FatalError");
                eStatus = false ; //REVISIT: Abort processing if fatal error, do we need to??
            }
            fOut.Write("] ");
            DOMLocator locator = error.Location;
            if (locator != null) {
                fOut.Write(locator.LineNumber);
                fOut.Write(":");
                fOut.Write(locator.ColumnNumber);
                fOut.Write(":");
                fOut.Write(locator.ByteOffset);
                fOut.Write(",");
                fOut.Write(locator.Utf16Offset);
                Node node = locator.RelatedNode;
                if (node != null) {
                    fOut.Write("[");
                    fOut.Write(node.NodeName);
                    fOut.Write("]");
                }
                string systemId = locator.Uri;
                if (systemId != null) {
                    int index = systemId.LastIndexOf('/');
                    if (index != -1)
                        systemId = systemId.Substring(index + 1);
                    fOut.Write(": ");
                    fOut.Write(systemId);
                }

            }

            fOut.Write(":");
            fOut.Write(error.Message);
            fOut.WriteLine();
            fOut.Flush();
        }

        // printError(DOMError)
        /// <summary>
        /// A convenience class for converting between internal
        /// error codes and DOM error types.
        /// </summary>
        private class DOMErrorTypeMap
        {
            /// <summary>Map for converting internal error codes to DOM error types. *</summary>
            private static Hashtable fgDOMErrorTypeTable;

            static DOMErrorTypeMap()
            {
                // initialize error type table: internal error codes (represented by domain and key) need to be mapped to a DOM error type.

                // REVISIT: do well-formedness issues involving XML declaration <?xml ... ?> need to be added to hash table (no XML declaration node in DOM, but Document includes xmlEncoding, xmlStandalone, xmlVersion, etc.

                fgDOMErrorTypeTable = new Hashtable();
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "InvalidCharInCDSect")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "InvalidCharInContent")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "TwoColonsInQName")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "ColonNotLegalWithNS")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "InvalidCharInProlog")] = "wf-invalid-character";  // e.g. in Processing Instruction

                // InvalidCharInXMLDecl omitted because XML declaration is not a DOM Node
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "CDEndInContent")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "CDSectUnterminated")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "DoctypeNotAllowed")] = "doctype-not-allowed";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "ETagRequired")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "ElementUnterminated")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "EqRequiredInAttribute")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "OpenQuoteExpected")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "CloseQuoteExpected")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "ETagUnterminated")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MarkupNotRecognizedInContent")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "DoctypeIllegalInContent")] = "doctype-not-allowed";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "InvalidCharInAttValue")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "InvalidCharInPI")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "InvalidCharInInternalSubset")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "QuoteRequiredInAttValue")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "LessthanInAttValue")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "AttributeValueUnterminated")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "PITargetRequired")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "SpaceRequiredInPI")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "PIUnterminated")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "ReservedPITarget")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "PI_NOT_IN_ONE_ENTITY")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "PINotInOneEntity")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "EncodingDeclInvalid")] = "unsupported-encoding";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "EncodingByteOrderUnsupported")] = "unsupported-encoding";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "InvalidCharInEntityValue")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "InvalidCharInExternalSubset")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "InvalidCharInIgnoreSect")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "InvalidCharInPublicID")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "InvalidCharInSystemID")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "SpaceRequiredAfterSYSTEM")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "QuoteRequiredInSystemID")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "SystemIDUnterminated")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "SpaceRequiredAfterPUBLIC")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "QuoteRequiredInPublicID")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "PublicIDUnterminated")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "PubidCharIllegal")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "SpaceRequiredBetweenPublicAndSystem")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_ROOT_ELEMENT_TYPE_IN_DOCTYPEDECL")] = "wf-invalid-character-in-node-name";  // considered error in name of node (which follows !DOCTYPE)
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_ROOT_ELEMENT_TYPE_REQUIRED")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "DoctypedeclUnterminated")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "PEReferenceWithinMarkup")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_MARKUP_NOT_RECOGNIZED_IN_DTD")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_ELEMENT_TYPE_IN_ELEMENTDECL")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_ELEMENT_TYPE_REQUIRED_IN_ELEMENTDECL")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_CONTENTSPEC_IN_ELEMENTDECL")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_CONTENTSPEC_REQUIRED_IN_ELEMENTDECL")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "ElementDeclUnterminated")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_OPEN_PAREN_OR_ELEMENT_TYPE_REQUIRED_IN_CHILDREN")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_CLOSE_PAREN_REQUIRED_IN_CHILDREN")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_ELEMENT_TYPE_REQUIRED_IN_MIXED_CONTENT")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_CLOSE_PAREN_REQUIRED_IN_MIXED")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MixedContentUnterminated")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_ELEMENT_TYPE_IN_ATTLISTDECL")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_ELEMENT_TYPE_REQUIRED_IN_ATTLISTDECL")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_ATTRIBUTE_NAME_IN_ATTDEF")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "AttNameRequiredInAttDef")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_ATTTYPE_IN_ATTDEF")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "AttTypeRequiredInAttDef")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_DEFAULTDECL_IN_ATTDEF")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_DUPLICATE_ATTRIBUTE_DEFINITION")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_AFTER_NOTATION_IN_NOTATIONTYPE")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_OPEN_PAREN_REQUIRED_IN_NOTATIONTYPE")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_NAME_REQUIRED_IN_NOTATIONTYPE")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "NotationTypeUnterminated")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_NMTOKEN_REQUIRED_IN_ENUMERATION")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "EnumerationUnterminated")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_DISTINCT_TOKENS_IN_ENUMERATION")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_DISTINCT_NOTATION_IN_ENUMERATION")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_AFTER_FIXED_IN_DEFAULTDECL")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "IncludeSectUnterminated")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "IgnoreSectUnterminated")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "NameRequiredInPEReference")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "SemicolonRequiredInPEReference")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_ENTITY_NAME_IN_ENTITYDECL")] = "wf-invalid-character-in-node-name";  // considered error in name of node (which follows !ENTITY)
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_PERCENT_IN_PEDECL")] = "wf-invalid-character-in-node-name";  // considered error in name of node (which follows !ENTITY %)
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_ENTITY_NAME_IN_PEDECL")] = "wf-invalid-character-in-node-name";  // considered error in name of node (which follows !ENTITY %)
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_ENTITY_NAME_REQUIRED_IN_ENTITYDECL")] = "wf-invalid-character-in-node-name";  // considered error in name of node (which follows !ENTITY)
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_AFTER_ENTITY_NAME_IN_ENTITYDECL")] = "wf-invalid-character-in-node-name";  // considered error in name of node
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_NOTATION_NAME_IN_UNPARSED_ENTITYDECL")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_NDATA_IN_UNPARSED_ENTITYDECL")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_NOTATION_NAME_REQUIRED_FOR_UNPARSED_ENTITYDECL")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "EntityDeclUnterminated")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_DUPLICATE_ENTITY_DEFINITION")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "ExternalIDRequired")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_PUBIDLITERAL_IN_EXTERNALID")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_AFTER_PUBIDLITERAL_IN_EXTERNALID")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_SYSTEMLITERAL_IN_EXTERNALID")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_URI_FRAGMENT_IN_SYSTEMID")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_BEFORE_NOTATION_NAME_IN_NOTATIONDECL")] = "wf-invalid-character-in-node-name";  // considered error in name of node, which follows !NOTATION
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_NOTATION_NAME_REQUIRED_IN_NOTATIONDECL")] = "wf-invalid-character-in-node-name";  // considered error in name of node, which follows !NOTATION
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "MSG_SPACE_REQUIRED_AFTER_NOTATION_NAME_IN_NOTATIONDECL")] = "wf-invalid-character-in-node-name";  // considered error in name of node, which follows !NOTATION
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "ExternalIDorPublicIDRequired")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "NotationDeclUnterminated")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "ReferenceToExternalEntity")] = "wf-invalid-character";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "ReferenceToUnparsedEntity")] = "wf-invalid-character";

                // REVISIT: do EntityNotDeclared, RecursiveReference, RecursiveGeneralReference, RecursivePEReference belong here?
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "EncodingNotSupported")] = "unsupported-encoding";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "EncodingRequired")] = "unsupported-encoding";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "IllegalQName")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "ElementXMLNSPrefix")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "ElementPrefixUnbound")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "AttributePrefixUnbound")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "EmptyPrefixedAttName")] = "wf-invalid-character-in-node-name";
                fgDOMErrorTypeTable[new XMLErrorCode(XMLMessageFormatter.XML_DOMAIN, "PrefixDeclared")] = "wf-invalid-character-in-node-name";
            }

            public static string GetDOMErrorType(XMLErrorCode error)
            {
                return (string) fgDOMErrorTypeTable[error];
            }

            private DOMErrorTypeMap()
            {
            }
        }
    }
}
