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
// (org/apache/xerces/impl/xs/opti/SchemaDOMImplementation.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Impl.Xs.Opti
{
    internal sealed class SchemaDOMImplementation : DOMImplementation
    {
        private static readonly SchemaDOMImplementation singleton = new SchemaDOMImplementation();

        /// <summary>NON-DOM: Obtain and return the single shared object</summary>
        public static DOMImplementation GetDOMImplementation()
        {
            return singleton;
        }

        private SchemaDOMImplementation()
        {
        }

        public Document CreateDocument(string namespaceURI, string qualifiedName, DocumentType doctype)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public DocumentType CreateDocumentType(string qualifiedName, string publicId, string systemId)
        {
            throw new DOMException(DOMException.NOT_SUPPORTED_ERR, "Method not supported");
        }

        public object GetFeature(string feature, string version)
        {
            if (singleton.HasFeature(feature, version)) {
                return singleton;
            }
            return null;
        }

        public bool HasFeature(string feature, string version)
        {
            bool anyVersion = version == null || version.Length == 0;
            return (feature.EqualsIgnoreCase("Core") || feature.EqualsIgnoreCase("XML")) &&
                (anyVersion || version.Equals("1.0", StringComparison.Ordinal) || version.Equals("2.0", StringComparison.Ordinal) || version.Equals("3.0", StringComparison.Ordinal));
        }
    }
}
