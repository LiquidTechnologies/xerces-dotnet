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
// (schema/config/SpecialCaseErrorHandler.java, commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Tests.Schema.Config
{
    public class SpecialCaseErrorHandler : ErrorHandler
    {
        public static readonly bool DEBUG = false;

        private Hashtable errors;

        public SpecialCaseErrorHandler(string[] specialCases)
        {
            errors = new Hashtable();
            for (int i = 0; i < specialCases.Length; ++i) {
                errors[specialCases[i]] = false;
            }
        }

        public virtual void Reset()
        {
            for (Iterator iter = new ArrayList(errors.Keys).ToIterator(); iter.HasNext();) { // PORT: .NET forbids setting values while enumerating the keys
                string error = (string) iter.Next();
                errors[error] = false;
            }
        }

        public virtual void Warning(SAXParseException arg0)
        {
            if (DEBUG) {
                Console.Error.WriteLine(arg0.Message);
            }
        }

        public virtual void Error(SAXParseException arg0)
        {
            if (DEBUG) {
                Console.Error.WriteLine(arg0.Message);
            }
            for (Iterator iter = new ArrayList(errors.Keys).ToIterator(); iter.HasNext();) { // PORT: .NET forbids setting values while enumerating the keys
                string error = (string) iter.Next();
                if (arg0.Message.StartsWith(error, StringComparison.Ordinal)) {
                    errors[error] = true;
                }
            }
        }

        public virtual void FatalError(SAXParseException arg0)
        {
            throw arg0;
        }

        public virtual bool SpecialCaseFound(string key)
        {
            return ((bool?) errors[key]).Value;
        }
    }
}
