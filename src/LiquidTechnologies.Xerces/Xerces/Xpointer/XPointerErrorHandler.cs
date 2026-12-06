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
// (org/apache/xerces/xpointer/XPointerErrorHandler.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Xpointer
{
    /// <summary>
    /// The Default XPointer error handler used by the XInclude implementation.
    /// XPointer error's are thrown so that they may be caught by the XInclude
    /// implementation and reported as resource errors.
    /// </summary>
    internal sealed class XPointerErrorHandler : XMLErrorHandler
    {
        //
        // Data
        //
        /// <summary>Print writer.</summary>
        internal TextWriter fOut;

        //
        // Constructors
        //
        /// <summary>
        /// Constructs an error handler that prints error messages to
        /// <c>System.err</c>.
        /// </summary>
        public XPointerErrorHandler() : this(JavaWriters.PrintWriter(Console.Error))
        {
        }

        // <init>()
        /// <summary>
        /// Constructs an error handler that prints error messages to the
        /// specified <c>PrintWriter</code.
        /// </summary>
        public XPointerErrorHandler(TextWriter @out)
        {
            fOut = @out;
        }

        // <init>(PrintWriter)
        
        //
        // ErrorHandler methods
        //
        /// <summary>Warning.</summary>
        public void Warning(string domain, string key, XMLParseException ex)
        {
            PrintError("Warning", ex);
        }

        // warning(XMLParseException)
        /// <summary>Error.</summary>
        public void Error(string domain, string key, XMLParseException ex)
        {
            PrintError("Error", ex);
            //throw ex;
        }

        // error(XMLParseException)
        /// <summary>Fatal error.</summary>
        public void FatalError(string domain, string key, XMLParseException ex)
        {
            PrintError("Fatal Error", ex);
            throw ex;
        }

        // fatalError(XMLParseException)
        
        //
        // Private methods
        //
        /// <summary>Prints the error message.</summary>
        private void PrintError(string type, XMLParseException ex)
        {

            fOut.Write("[");
            fOut.Write(type);
            fOut.Write("] ");
            string systemId = ex.ExpandedSystemId;
            if (systemId != null) {
                int index = systemId.LastIndexOf('/');
                if (index != -1)
                    systemId = systemId.Substring(index + 1);
                fOut.Write(systemId);
            }
            fOut.Write(':');
            fOut.Write(ex.LineNumber);
            fOut.Write(':');
            fOut.Write(ex.ColumnNumber);
            fOut.Write(": ");
            fOut.Write(ex.Message);
            fOut.WriteLine();
            fOut.Flush();
        }

        // printError(String,SAXParseException)
    }
}
