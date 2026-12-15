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

// $Id: XMLOutputFactory.java 670283 2008-06-22 01:04:09Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/stream/XMLOutputFactory.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream
{
    public abstract class XMLOutputFactory
    {
        public const string IS_REPAIRING_NAMESPACES = "javax.xml.stream.isRepairingNamespaces";

        private const string PROPERTY_NAME = "javax.xml.stream.XMLOutputFactory";

        // PORT: Java falls back to Woodstox (com.ctc.wstx.stax.WstxOutputFactory) here, which has no .NET
        // build; the port falls back to its System.Xml.XmlWriter-backed factory (LiquidTechnologies.Xerces.SystemXml).
        private const string DEFAULT_FACTORY = "LiquidTechnologies.Xerces.SystemXml.Stax.XmlWriterOutputFactory";

        protected internal XMLOutputFactory()
        {
        }

        public static XMLOutputFactory NewInstance()
        {
            try {
                return (XMLOutputFactory) FactoryFinder.Find(PROPERTY_NAME, DEFAULT_FACTORY);
            }
            catch (FactoryFinder.ConfigurationError e) {
                throw new FactoryConfigurationError(e.Exception, e.Message);
            }
        }

        public static XMLInputFactory NewInstance(string factoryId, object? classLoader)
        {
            if (classLoader == null) {
                classLoader = SecuritySupport.GetContextClassLoader();
            }
            try {
                return (XMLInputFactory) FactoryFinder.Find(factoryId,
                        classLoader, "LiquidTechnologies.Xerces.SystemXml.Stax.XmlReaderInputFactory"); // PORT: see XMLInputFactory.DEFAULT_FACTORY
            }
            catch (FactoryFinder.ConfigurationError e) {
                throw new FactoryConfigurationError(e.Exception, e.Message);
            }
        }

        public abstract XMLStreamWriter CreateXMLStreamWriter(TextWriter stream);

        public abstract XMLStreamWriter CreateXMLStreamWriter(System.IO.Stream stream);

        public abstract XMLStreamWriter CreateXMLStreamWriter(System.IO.Stream stream, string? encoding);

        public abstract XMLStreamWriter CreateXMLStreamWriter(LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Result? result);

        public abstract XMLEventWriter CreateXMLEventWriter(LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Result? result);

        public abstract XMLEventWriter CreateXMLEventWriter(System.IO.Stream stream);

        public abstract XMLEventWriter CreateXMLEventWriter(System.IO.Stream stream, string? encoding);

        public abstract XMLEventWriter CreateXMLEventWriter(TextWriter stream);

        public abstract void SetProperty(string? name, object? value);

        public abstract object? GetProperty(string? name);

        public abstract bool IsPropertySupported(string? name);
    }
}
