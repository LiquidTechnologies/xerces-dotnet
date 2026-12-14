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
// (javax/xml/validation/SchemaFactoryFinder.java, commit 12a1d295).
// PORT: reduced to the system property and built-in default lookups; no class loaders,
// jaxp.properties or META-INF/services.

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation
{
    /// <summary>Implementation of <see cref="SchemaFactory.NewInstance(string)"/>.</summary>
    internal sealed class SchemaFactoryFinder
    {
        private const string W3C_XML_SCHEMA10_NS_URI = "http://www.w3.org/XML/XMLSchema/v1.0";
        private const string W3C_XML_SCHEMA11_NS_URI = "http://www.w3.org/XML/XMLSchema/v1.1";

        /// <summary>Creates a finder (the class loader is ignored).</summary>
        public SchemaFactoryFinder(object? loader)
        {
        }

        /// <summary>
        /// Creates a factory for the schema language: the class named by the system property
        /// <c>javax.xml.validation.SchemaFactory:</c><i>schemaLanguage</i>, else the Xerces default
        /// for W3C XML Schema 1.0/1.1. Returns <c>null</c> if none is available.
        /// </summary>
        public SchemaFactory? NewFactory(string schemaLanguage)
        {
            if (schemaLanguage == null)
            {
                throw new NullReferenceException();
            }
            string propertyName = "javax.xml.validation.SchemaFactory:" + schemaLanguage;
            try
            {
                string? r = JavaSystem.GetProperty(propertyName);
                if (r != null && r.Length > 0)
                {
                    SchemaFactory? sf = CreateInstance(r);
                    if (sf != null)
                    {
                        return sf;
                    }
                }
            }
            catch (Exception)
            {
                // ignore, as in Java
            }
            if (schemaLanguage == XMLConstants.W3C_XML_SCHEMA_NS_URI || schemaLanguage == W3C_XML_SCHEMA10_NS_URI)
            {
                return CreateInstance("org.apache.xerces.jaxp.validation.XMLSchemaFactory");
            }
            if (schemaLanguage == W3C_XML_SCHEMA11_NS_URI)
            {
                return CreateInstance("org.apache.xerces.jaxp.validation.XMLSchema11Factory");
            }
            return null;
        }

        /// <summary>Creates an instance of the named factory class, or <c>null</c> on failure.</summary>
        public SchemaFactory? CreateInstance(string className)
        {
            try
            {
                return JavaClass.NewInstance(className) as SchemaFactory;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
