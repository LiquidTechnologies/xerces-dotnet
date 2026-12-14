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
// (org/apache/xerces/jaxp/validation/DraconianErrorHandler.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary><see cref="ErrorHandler"/> that throws all errors and fatal errors.</summary>
    internal sealed class DraconianErrorHandler : ErrorHandler
    {
        /// <summary>Singleton instance.</summary>
        private static readonly DraconianErrorHandler ERROR_HANDLER_INSTANCE = new DraconianErrorHandler();

        private DraconianErrorHandler()
        {
        }

        /// <summary>Returns the one and only instance of this error handler.</summary>
        public static DraconianErrorHandler GetInstance()
        {
            return ERROR_HANDLER_INSTANCE;
        }

        /// <summary>Warning: Ignore.</summary>
        public void Warning(SAXParseException e)
        {
            // noop
        }

        /// <summary>Error: Throws back SAXParseException.</summary>
        public void Error(SAXParseException e)
        {
            throw e;
        }

        /// <summary>Fatal Error: Throws back SAXParseException.</summary>
        public void FatalError(SAXParseException e)
        {
            throw e;
        }
    }
}
