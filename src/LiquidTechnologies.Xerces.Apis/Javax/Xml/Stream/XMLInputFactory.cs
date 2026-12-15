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

// $Id: XMLInputFactory.java 670283 2008-06-22 01:04:09Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/stream/XMLInputFactory.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream.Util;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Stream
{
    public abstract class XMLInputFactory
    {
        public const string ALLOCATOR = "javax.xml.stream.allocator";

        public const string IS_COALESCING = "javax.xml.stream.isCoalescing";

        public const string IS_NAMESPACE_AWARE = "javax.xml.stream.isNamespaceAware";

        public const string IS_REPLACING_ENTITY_REFERENCES = "javax.xml.stream.isReplacingEntityReferences";

        public const string IS_SUPPORTING_EXTERNAL_ENTITIES = "javax.xml.stream.isSupportingExternalEntities";

        public const string IS_VALIDATING = "javax.xml.stream.isValidating";

        public const string REPORTER = "javax.xml.stream.reporter";

        public const string RESOLVER = "javax.xml.stream.resolver";

        public const string SUPPORT_DTD = "javax.xml.stream.supportDTD";

        private const string PROPERTY_NAME = "javax.xml.stream.XMLInputFactory";

        // PORT: Java falls back to Woodstox (com.ctc.wstx.stax.WstxInputFactory) here, which has no .NET
        // build; the port falls back to its System.Xml.XmlReader-backed factory (LiquidTechnologies.Xerces.SystemXml).
        private const string DEFAULT_FACTORY = "LiquidTechnologies.Xerces.SystemXml.Stax.XmlReaderInputFactory";

        protected internal XMLInputFactory()
        {
        }

        public static XMLInputFactory NewInstance()
        {
            try {
                return (XMLInputFactory) FactoryFinder.Find(PROPERTY_NAME, DEFAULT_FACTORY);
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
                return (XMLInputFactory) FactoryFinder.Find(factoryId, classLoader, DEFAULT_FACTORY);
            }
            catch (FactoryFinder.ConfigurationError e) {
                throw new FactoryConfigurationError(e.Exception, e.Message);
            }
        }

        public abstract XMLStreamReader CreateXMLStreamReader(TextReader reader);

        public abstract XMLStreamReader CreateXMLStreamReader(LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Source? source);

        public abstract XMLStreamReader CreateXMLStreamReader(System.IO.Stream stream);

        public abstract XMLStreamReader CreateXMLStreamReader(System.IO.Stream stream, string? encoding);

        public abstract XMLStreamReader CreateXMLStreamReader(string? systemId, System.IO.Stream stream);

        public abstract XMLStreamReader CreateXMLStreamReader(string? systemId, TextReader reader);

        public abstract XMLEventReader CreateXMLEventReader(TextReader reader);

        public abstract XMLEventReader CreateXMLEventReader(string? systemId, TextReader reader);

        public abstract XMLEventReader CreateXMLEventReader(XMLStreamReader reader);

        public abstract XMLEventReader CreateXMLEventReader(LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Source? source);

        public abstract XMLEventReader CreateXMLEventReader(System.IO.Stream stream);

        public abstract XMLEventReader CreateXMLEventReader(System.IO.Stream stream, string? encoding);

        public abstract XMLEventReader CreateXMLEventReader(string? systemId, System.IO.Stream stream);

        public abstract XMLStreamReader CreateFilteredReader(XMLStreamReader reader, StreamFilter filter);

        public abstract XMLEventReader CreateFilteredReader(XMLEventReader reader, EventFilter filter);

        public abstract XMLResolver? XMLResolver { get; set; }

        public abstract XMLReporter? XMLReporter { get; set; }

        public abstract void SetProperty(string? name, object? value);

        public abstract object? GetProperty(string? name);

        public abstract bool IsPropertySupported(string? name);

        public abstract XMLEventAllocator? EventAllocator { get; set; }
    }
}
