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
// (org/apache/xerces/jaxp/validation/XMLSchema11Factory.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Impl;

namespace LiquidTechnologies.Xerces.Jaxp.Validation
{
    /// <summary><see cref="SchemaFactory"/> for XML Schema.</summary>
    public sealed class XMLSchema11Factory : BaseSchemaFactory
    {
        public XMLSchema11Factory() : base(Constants.W3C_XML_SCHEMA11_NS_URI)
        {
        }

        public override bool IsSchemaLanguageSupported(string schemaLanguage)
        {
            if (schemaLanguage == null) {
                throw new NullReferenceException(JAXPValidationMessageFormatter.FormatMessage(Locale,
                        "SchemaLanguageNull", null));
            }
            if (schemaLanguage.Length == 0) {
                throw new ArgumentException(JAXPValidationMessageFormatter.FormatMessage(Locale,
                        "SchemaLanguageLengthZero", null));
            }
            // only W3C XML Schema 1.1 is supported
            return schemaLanguage.Equals(Constants.W3C_XML_SCHEMA11_NS_URI, StringComparison.Ordinal);
        }
    }
}
