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
// (org/apache/xerces/jaxp/DefaultValidationErrorHandler.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;

namespace LiquidTechnologies.Xerces.Jaxp
{
    internal class DefaultValidationErrorHandler : DefaultHandler
    {
        private static int ERROR_COUNT_LIMIT = 10;

        private int errorCount = 0;

        // XXX Fix message i18n
        public override void Error(SAXParseException e)
        {
            if (errorCount >= ERROR_COUNT_LIMIT) {
                // Ignore all errors after reaching the limit
                return;
            } else if (errorCount == 0) {
                // Print a warning before the first error
                Console.Error.WriteLine("Warning: validation was turned on but an org.xml.sax.ErrorHandler was not");
                Console.Error.WriteLine("set, which is probably not what is desired.  Parser will use a default");
                Console.Error.WriteLine("ErrorHandler to print the first " +
                                   ERROR_COUNT_LIMIT +               " errors.  Please call");
                Console.Error.WriteLine("the 'setErrorHandler' method to fix this.");
            }

            string systemId = e.SystemId;
            if (systemId == null) {
                systemId = "null";
            }
            string message = "Error: URI=" + systemId +
                " Line=" + e.LineNumber +
                ": " + e.Message;
            Console.Error.WriteLine(message);
            errorCount++;
        }
    }
}
