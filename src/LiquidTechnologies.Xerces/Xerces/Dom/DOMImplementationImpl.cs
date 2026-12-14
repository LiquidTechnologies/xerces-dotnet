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
// (org/apache/xerces/dom/DOMImplementationImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.DOMImplementationLSConstants;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// The DOMImplementation class is description of a particular
    /// implementation of the Document Object Model. As such its data is
    /// static, shared by all instances of this implementation.
    ///
    /// The DOM API requires that it be a real object rather than static
    /// methods. However, there's nothing that says it can't be a singleton,
    /// so that's how I've implemented it.
    ///
    /// </summary>
    public class DOMImplementationImpl : CoreDOMImplementationImpl, DOMImplementation
    {
        //
        // Data
        //
        
        // static
        /// <summary>Dom implementation singleton.</summary>
        internal new static readonly DOMImplementationImpl singleton = new DOMImplementationImpl();

        [Obsolete("Use <see cref=\"DOMImplementation\"/> instead.")]
        public DOMImplementationImpl()
        {
        }

        //
        // Public methods
        //
        /// <summary>NON-DOM: Obtain and return the single shared object</summary>
        public new static DOMImplementation GetDOMImplementation()
        {
            return singleton;
        }

        //
        // DOMImplementation methods
        //
        /// <summary>
        /// Test if the DOM implementation supports a specific "feature" --
        /// currently meaning language and level thereof.
        /// </summary>
        /// <param name="feature">
        /// The package name of the feature to test.
        /// In Level 1, supported values are "HTML" and "XML" (case-insensitive).
        /// At this writing, org.apache.xerces.dom supports only XML.
        /// </param>
        /// <param name="version">
        /// The version number of the feature being tested.
        /// This is interpreted as "Version of the DOM API supported for the
        /// specified Feature", and in Level 1 should be "1.0"
        /// </param>
        /// <returns>
        /// true iff this implementation is compatable with the
        /// specified feature and version.
        /// </returns>
        public override bool HasFeature(string feature, string version)
        {

            bool result = base.HasFeature(feature, version);
            if (!result) {
                bool anyVersion = version == null || version.Length == 0;
                if (feature.StartsWith("+", StringComparison.Ordinal)) {
                    feature = feature.Substring(1);
                }
                return (
                    (feature.EqualsIgnoreCase("Events")
                        && (anyVersion || version.Equals("2.0", StringComparison.Ordinal)))
                        || (feature.EqualsIgnoreCase("MutationEvents")
                            && (anyVersion || version.Equals("2.0", StringComparison.Ordinal)))
                        || (feature.EqualsIgnoreCase("Traversal")
                            && (anyVersion || version.Equals("2.0", StringComparison.Ordinal)))
                        || (feature.EqualsIgnoreCase("Range")
                            && (anyVersion || version.Equals("2.0", StringComparison.Ordinal)))
                        || (feature.EqualsIgnoreCase("MutationEvents")
                            && (anyVersion || version.Equals("2.0", StringComparison.Ordinal))));
            }
            return result;
        }

        // hasFeature(String,String):boolean
        
        //
        // Protected methods
        //
        protected internal override CoreDocumentImpl CreateDocument(DocumentType doctype)
        {
            return new DocumentImpl(doctype);
        }
    }
}
