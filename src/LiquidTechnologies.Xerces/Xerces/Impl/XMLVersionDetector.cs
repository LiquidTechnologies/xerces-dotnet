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
// (org/apache/xerces/impl/XMLVersionDetector.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Io;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// This class scans the version of the document to determine
    /// which scanner to use: XML 1.1 or XML 1.0.
    /// The version is scanned using XML 1.1. scanner.
    /// </summary>
    public class XMLVersionDetector
    {
        //
        // Constants
        //
        private static readonly char[] XML11_VERSION = new char[]{'1', '.', '1'};

        // property identifiers
        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: entity manager.</summary>
        protected internal static readonly string ENTITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_MANAGER_PROPERTY;

        //
        // Data
        //
        /// <summary>Symbol: "version".</summary>
        protected internal const string fVersionSymbol = "version";

        // symbol:  [xml]:
        protected internal const string fXMLSymbol = "[xml]";

        /// <summary>Symbol table.</summary>
        protected internal SymbolTable fSymbolTable;

        /// <summary>Error reporter.</summary>
        protected internal XMLErrorReporter fErrorReporter;

        /// <summary>Entity manager.</summary>
        protected internal XMLEntityManager fEntityManager;

        protected internal string fEncoding = null;

        private readonly char[] fExpectedVersionString = {'<', '?', 'x', 'm', 'l', ' ', 'v', 'e', 'r', 's', 
                    'i', 'o', 'n', '=', ' ', ' ', ' ', ' ', ' '};

        /// <param name="componentManager">The component manager.</param>
        /// <exception cref="XNIException">
        /// Throws exception if required features and
        ///                      properties cannot be found.
        /// </exception>
        public virtual void Reset(XMLComponentManager componentManager)
        {

            // Xerces properties
            fSymbolTable = (SymbolTable)componentManager.GetProperty(SYMBOL_TABLE);
            fErrorReporter = (XMLErrorReporter)componentManager.GetProperty(ERROR_REPORTER);
            fEntityManager = (XMLEntityManager)componentManager.GetProperty(ENTITY_MANAGER);
            for(int i=14; i<fExpectedVersionString.Length; i++ )
                fExpectedVersionString[i] = ' ';
        }

        // reset(XMLComponentManager)
        /// <summary>
        /// Reset the reference to the appropriate scanner given the version of the
        /// document and start document scanning.
        /// </summary>
        /// <param name="scanner">- the scanner to use</param>
        /// <param name="version">- the version of the document (XML 1.1 or XML 1.0).</param>
        public virtual void StartDocumentParsing(XMLEntityHandler scanner, short version)
        {

            if (version == Constants.XML_VERSION_1_0){
                fEntityManager.SetScannerVersion(Constants.XML_VERSION_1_0);
            }
            else {
                fEntityManager.SetScannerVersion(Constants.XML_VERSION_1_1);
            }
            // Make sure the locator used by the error reporter is the current entity scanner.
            fErrorReporter.SetDocumentLocator(fEntityManager.EntityScanner);

            // Note: above we reset fEntityScanner in the entity manager, thus in startEntity
            // in each scanner fEntityScanner field must be reset to reflect the change.
            //
            fEntityManager.SetEntityHandler(scanner);

            scanner.StartEntity(fXMLSymbol, fEntityManager.CurrentResourceIdentifier, fEncoding, null);
        }

        /// <summary>
        /// This methods scans the XML declaration to find out the version
        /// (and provisional encoding)  of the document.
        /// The scanning is doing using XML 1.1 scanner.
        /// </summary>
        /// <param name="inputSource"></param>
        /// <returns>
        /// short - Constants.XML_VERSION_1_1 if document version 1.1,
        ///                  otherwise Constants.XML_VERSION_1_0
        /// </returns>
        /// <exception cref="IOException"></exception>
        public virtual short DetermineDocVersion(XMLInputSource inputSource)
        {
            fEncoding = fEntityManager.SetupCurrentEntity(fXMLSymbol, inputSource, false, true);

            // Must use XML 1.0 scanner to handle whitespace correctly
            // in the XML declaration.
            fEntityManager.SetScannerVersion(Constants.XML_VERSION_1_0);
            XMLEntityScanner scanner = fEntityManager.EntityScanner;
            try {
                if (!scanner.SkipString("<?xml")) {
                    // definitely not a well-formed 1.1 doc!
                    return Constants.XML_VERSION_1_0;
                }
                if (!scanner.SkipDeclSpaces()) {
                    FixupCurrentEntity(fEntityManager, fExpectedVersionString, 5);
                    return Constants.XML_VERSION_1_0;
                }
                if (!scanner.SkipString("version")) {
                    FixupCurrentEntity(fEntityManager, fExpectedVersionString, 6);
                    return Constants.XML_VERSION_1_0;
                }
                scanner.SkipDeclSpaces();
                // Check if the next character is '='. If it is then consume it.
                if (scanner.PeekChar() != '=') {
                    FixupCurrentEntity(fEntityManager, fExpectedVersionString, 13);
                    return Constants.XML_VERSION_1_0;
                }
                scanner.ScanChar();
                scanner.SkipDeclSpaces();
                int quoteChar = scanner.ScanChar();
                fExpectedVersionString[14] = (char) quoteChar;
                for (int versionPos = 0; versionPos < XML11_VERSION.Length; versionPos++) {
                    fExpectedVersionString[15 + versionPos] = (char) scanner.ScanChar();
                }
                // REVISIT:  should we check whether this equals quoteChar?
                fExpectedVersionString[18] = (char) scanner.ScanChar();
                FixupCurrentEntity(fEntityManager, fExpectedVersionString, 19);
                int matched = 0;
                for (; matched < XML11_VERSION.Length; matched++) {
                    if (fExpectedVersionString[15 + matched] != XML11_VERSION[matched])
                        break;
                }
                return (matched == XML11_VERSION.Length) ?
                        Constants.XML_VERSION_1_1 :
                        Constants.XML_VERSION_1_0;
            }
            // encoding errors
            catch (MalformedByteSequenceException e) {
                fErrorReporter.ReportError(e.Domain, e.Key,
                    e.Arguments, XMLErrorReporter.SEVERITY_FATAL_ERROR, e);
                return Constants.XML_VERSION_ERROR;
            }
            catch (CharConversionException e) {
                fErrorReporter.ReportError(
                        XMLMessageFormatter.XML_DOMAIN,
                        "CharConversionFailure",
                        null,
                        XMLErrorReporter.SEVERITY_FATAL_ERROR, e);
                return Constants.XML_VERSION_ERROR;
            }
            // premature end of file
            catch (EndOfStreamException) {
                fErrorReporter.ReportError(
                    XMLMessageFormatter.XML_DOMAIN,
                    "PrematureEOF",
                    null,
                    XMLErrorReporter.SEVERITY_FATAL_ERROR);
                return Constants.XML_VERSION_ERROR;
            }
        }

        // This method prepends "length" chars from the char array,
        // from offset 0, to the manager's fCurrentEntity.ch.
        private void FixupCurrentEntity(XMLEntityManager manager, char[] scannedChars, int length)
        {
            XMLEntityManager.ScannedEntity currentEntity = manager.CurrentEntity;
            if(currentEntity.count-currentEntity.position+length > currentEntity.ch.Length) {
                //resize array; this case is hard to imagine...
                char[] tempCh = currentEntity.ch;
                currentEntity.ch = new char[length+currentEntity.count-currentEntity.position+1];
                Array.Copy(tempCh, 0, currentEntity.ch, 0, tempCh.Length);
            }
            if(currentEntity.position < length) {
                // have to move sensitive stuff out of the way...
                Array.Copy(currentEntity.ch, currentEntity.position, currentEntity.ch, length, currentEntity.count-currentEntity.position);
                currentEntity.count += length-currentEntity.position;
            } else {
                // have to reintroduce some whitespace so this parses:
                for(int i=length; i<currentEntity.position; i++)
                    currentEntity.ch[i]=' ';
            }
            // prepend contents...
            Array.Copy(scannedChars, 0, currentEntity.ch, 0, length);
            currentEntity.position = 0;
            currentEntity.baseCharOffset = 0;
            currentEntity.startPosition = 0;
            currentEntity.columnNumber = currentEntity.lineNumber = 1;
        }
    }
}
