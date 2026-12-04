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
// (xni/parser/CSVConfiguration.java, commit d1046958).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Samples.Xni.Parser
{
    /// <summary>
    /// This example is a very simple parser configuration that can
    /// parse files with comma-separated values (CSV) to generate XML
    /// events. For example, the following CSV document:
    /// <pre>
    /// Andy Clark,16 Jan 1973,Cincinnati
    /// </pre>
    /// produces the following XML "document" as represented by the
    /// XNI streaming document information:
    /// <pre>
    /// &lt;?xml version='1.0' encoding='UTF-8' standalone='true'?&gt;
    /// &lt;!DOCTYPE csv [
    /// &lt;!ELEMENT csv (row)*&gt;
    /// &lt;!ELEMENT row (col)*&gt;
    /// &lt;!ELEMENT col (#PCDATA)&gt;
    /// ]&gt;
    /// &lt;csv&gt;
    ///  &lt;row&gt;
    ///   &lt;col&gt;Andy Clark&lt;/col&gt;
    ///   &lt;col&gt;16 Jan 1973&lt;/col&gt;
    ///   &lt;col&gt;Cincinnati&lt;/col&gt;
    ///  &lt;/row&gt;
    /// &lt;/csv&gt;
    /// </pre>
    /// </summary>
    public class CSVConfiguration : AbstractConfiguration
    {
        //
        // Constants
        //
        /// <summary>A QName for the &lt;csv&gt; element name.</summary>
        protected internal static readonly QName CSV = new QName(null, null, "csv", null);

        /// <summary>A QName for the &lt;row&gt; element name.</summary>
        protected internal static readonly QName ROW = new QName(null, null, "row", null);

        /// <summary>A QName for the &lt;col&gt; element name.</summary>
        protected internal static readonly QName COL = new QName(null, null, "col", null);

        /// <summary>An empty list of attributes.</summary>
        protected internal static readonly XMLAttributes EMPTY_ATTRS = new XMLAttributesImpl();

        /// <summary>A newline XMLString.</summary>
        private readonly XMLString NEWLINE = new XMLStringBuffer("\n");

        /// <summary>A newline + one space XMLString.</summary>
        private readonly XMLString NEWLINE_ONE_SPACE = new XMLStringBuffer("\n ");

        /// <summary>A newline + two spaces XMLString.</summary>
        private readonly XMLString NEWLINE_TWO_SPACES = new XMLStringBuffer("\n  ");

        //
        // Data
        //
        /// <summary>
        /// A string buffer for use in copying string into an XMLString
        /// object for passing to the characters method.
        /// </summary>
        private readonly XMLStringBuffer fStringBuffer = new XMLStringBuffer();

        //
        // XMLParserConfiguration methods
        //
        /// <summary>
        /// Parse an XML document.
        ///
        /// The parser can use this method to instruct this configuration
        /// to begin parsing an XML document from any valid input source
        /// (a character stream, a byte stream, or a URI).
        ///
        /// Parsers may not invoke this method while a parse is in progress.
        /// Once a parse is complete, the parser may then parse another XML
        /// document.
        ///
        /// This method is synchronous: it will not return until parsing
        /// has ended.  If a client application wants to terminate
        /// parsing early, it should throw an exception.
        /// </summary>
        /// <param name="source">
        /// The input source for the top-level of the
        ///               XML document.
        /// </param>
        /// <exception cref="XNIException">
        /// Any XNI exception, possibly wrapping
        ///                         another exception.
        /// </exception>
        /// <exception cref="IOException">
        /// An IO exception from the parser, possibly
        ///                         from a byte stream or character stream
        ///                         supplied by the parser.
        /// </exception>
        public override void Parse(XMLInputSource source)
        {

            // get reader
            OpenInputSourceStream(source);
            TextReader reader = source.CharacterStream;
            if (reader == null) {
                Stream stream = source.ByteStream;
                reader = new StreamReader(stream); // PORT: Java InputStreamReader (platform charset; UTF-8 here)
            }
            TextReader bufferedReader = reader; // PORT: Java BufferedReader (TextReader reads lines)

            // start document
            if (fDocumentHandler != null) {
                fDocumentHandler.StartDocument(null, "UTF-8", new NamespaceSupport(), null);
                fDocumentHandler.XmlDecl("1.0", "UTF-8", "true", null);
                fDocumentHandler.DoctypeDecl("csv", null, null, null);
            }
            if (fDTDHandler != null) {
                fDTDHandler.StartDTD(null, null);
                fDTDHandler.ElementDecl("csv", "(row)*", null);
                fDTDHandler.ElementDecl("row", "(col)*", null);
                fDTDHandler.ElementDecl("col", "(#PCDATA)", null);
            }
            if (fDTDContentModelHandler != null) {
                fDTDContentModelHandler.StartContentModel("csv", null);
                fDTDContentModelHandler.StartGroup(null);
                fDTDContentModelHandler.Element("row", null);
                fDTDContentModelHandler.EndGroup(null);
                short csvOccurs = XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_MORE;
                fDTDContentModelHandler.Occurrence(csvOccurs, null);
                fDTDContentModelHandler.EndContentModel(null);

                fDTDContentModelHandler.StartContentModel("row", null);
                fDTDContentModelHandler.StartGroup(null);
                fDTDContentModelHandler.Element("col", null);
                fDTDContentModelHandler.EndGroup(null);
                short rowOccurs = XMLDTDContentModelHandlerConstants.OCCURS_ZERO_OR_MORE;
                fDTDContentModelHandler.Occurrence(rowOccurs, null);
                fDTDContentModelHandler.EndContentModel(null);

                fDTDContentModelHandler.StartContentModel("col", null);
                fDTDContentModelHandler.StartGroup(null);
                fDTDContentModelHandler.Pcdata(null);
                fDTDContentModelHandler.EndGroup(null);
                fDTDContentModelHandler.EndContentModel(null);
            }
            if (fDTDHandler != null) {
                fDTDHandler.EndDTD(null);
            }
            if (fDocumentHandler != null) {
                fDocumentHandler.StartElement(CSV, EMPTY_ATTRS, null);
            }

            // read lines
            string line;
            while ((line = bufferedReader.ReadLine()) != null) {
                if (fDocumentHandler != null) {
                    fDocumentHandler.IgnorableWhitespace(NEWLINE_ONE_SPACE, null);
                    fDocumentHandler.StartElement(ROW, EMPTY_ATTRS, null);
                    StringTokenizer tokenizer = new StringTokenizer(line, ",");
                    while (tokenizer.HasMoreTokens()) {
                        fDocumentHandler.IgnorableWhitespace(NEWLINE_TWO_SPACES, null);
                        fDocumentHandler.StartElement(COL, EMPTY_ATTRS, null);
                        string token = tokenizer.NextToken();
                        fStringBuffer.Clear();
                        fStringBuffer.Append(token);
                        fDocumentHandler.Characters(fStringBuffer, null);
                        fDocumentHandler.EndElement(COL, null);
                    }
                    fDocumentHandler.IgnorableWhitespace(NEWLINE_ONE_SPACE, null);
                    fDocumentHandler.EndElement(ROW, null);
                }
            }
            bufferedReader.Close();

            // end document
            if (fDocumentHandler != null) {
                fDocumentHandler.IgnorableWhitespace(NEWLINE, null);
                fDocumentHandler.EndElement(CSV, null);
                fDocumentHandler.EndDocument(null);
            }
        }

        // parse(XMLInputSource)
        
        // NOTE: The following methods are overloaded to ignore setting
        //       of parser state so that this configuration does not
        //       throw configuration exceptions for features and properties
        //       that it doesn't care about.
        public override void SetFeature(string featureId, bool state)
        {
        }

        public override bool GetFeature(string featureId)
        {
            return false;
        }

        public override void SetProperty(string propertyId, object value)
        {
        }

        public override object GetProperty(string propertyId)
        {
            return null;
        }
    }
}
