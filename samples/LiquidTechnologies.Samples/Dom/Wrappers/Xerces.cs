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
// (dom/wrappers/Xerces.java, commit 12a1d295).

using System;
using LiquidTechnologies.Samples.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Parsers;

namespace LiquidTechnologies.Samples.Dom.Wrappers
{
    /// <summary>Wraps the Xerces DOM parser.</summary>
    public class Xerces : ParserWrapper, ParserWrapper.DocumentInfo, ErrorHandler
    {
        //
        // Data
        //
        /// <summary>Parser.</summary>
        protected internal DOMParser parser = new DOMParser();

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public Xerces()
        {
            parser.ErrorHandler = this;
        }

        // <init>()
        
        //
        // ParserWrapper methods
        //
        /// <summary>Parses the specified URI and returns the document.</summary>
        public virtual Document Parse(string uri)
        {
            parser.Parse(uri);
            return parser.Document;
        }

        // parse(String):Document
        /// <summary>Sets a feature.</summary>
        public virtual void SetFeature(string featureId, bool state)
        {
            parser.SetFeature(featureId, state);
        }

        // setFeature(String,boolean)
        /// <summary>Returns the document information.</summary>
        public virtual ParserWrapper.DocumentInfo GetDocumentInfo()
        {
            return this;
        }

        // getDocumentInfo():DocumentInfo
        
        //
        // DocumentInfo methods
        //
        /// <summary>Returns true if the specified text node is ignorable whitespace.</summary>
        public virtual bool IsIgnorableWhitespace(Text text)
        {
            return ((TextImpl)text).IsIgnorableWhitespace;
        }

        //
        // ErrorHandler methods
        //
        /// <summary>Warning.</summary>
        public virtual void Warning(SAXParseException ex)
        {
            PrintError("Warning", ex);
        }

        // warning(SAXParseException)
        /// <summary>Error.</summary>
        public virtual void Error(SAXParseException ex)
        {
            PrintError("Error", ex);
        }

        // error(SAXParseException)
        /// <summary>Fatal error.</summary>
        public virtual void FatalError(SAXParseException ex)
        {
            PrintError("Fatal Error", ex);
            throw ex;
        }

        // fatalError(SAXParseException)
        
        //
        // Protected methods
        //
        /// <summary>Prints the error message.</summary>
        protected internal virtual void PrintError(string type, SAXParseException ex)
        {

            Console.Error.Write("[");
            Console.Error.Write(type);
            Console.Error.Write("] ");
            string systemId = ex.SystemId;
            if (systemId != null) {
                int index = systemId.LastIndexOf('/');
                if (index != -1)
                    systemId = systemId.Substring(index + 1);
                Console.Error.Write(systemId);
            }
            Console.Error.Write(':');
            Console.Error.Write(ex.LineNumber);
            Console.Error.Write(':');
            Console.Error.Write(ex.ColumnNumber);
            Console.Error.Write(": ");
            Console.Error.Write(ex.Message);
            Console.Error.WriteLine();
            Console.Error.Flush();
        }

        // printError(String,SAXParseException)
    }
}
