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
// (org/apache/xerces/dom/DOMXSImplementationSourceImpl.java, commit 12a1d295).

using System;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Impl.Xs;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Allows to retrieve <c>XSImplementation</c>, DOM Level 3 Core and LS implementations
    /// and PSVI implementation.
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407/core.html#DOMImplementationSource'>Document Object Model (DOM) Level 3 Core Specification</a>.
    ///
    /// </summary>
    public class DOMXSImplementationSourceImpl : DOMImplementationSourceImpl
    {
        /// <summary>A method to request a DOM implementation.</summary>
        /// <param name="features">
        /// A string that specifies which features are required.
        ///   This is a space separated list in which each feature is specified
        ///   by its name optionally followed by a space and a version number.
        ///   This is something like: "XML 1.0 Traversal Events 2.0"
        /// </param>
        /// <returns>
        /// An implementation that has the desired features, or
        ///   <c>null</c> if this source has none.
        /// </returns>
        public override DOMImplementation GetDOMImplementation(string features)
        {
            DOMImplementation impl = base.GetDOMImplementation(features);
            if (impl != null){
                return impl;
            }
            // if not try the PSVIDOMImplementation
            impl = PSVIDOMImplementationImpl.GetDOMImplementation();
            if (TestImpl(impl, features)) {
                return impl;
            }
            // if not try the XSImplementation
            impl = XSImplementationImpl.GetDOMImplementation();
            if (TestImpl(impl, features)) {
                return impl;
            }

            return null;
        }

        /// <summary>
        /// A method to request a list of DOM implementations that support the
        /// specified features and versions, as specified in .
        /// </summary>
        /// <param name="features">
        /// A string that specifies which features and versions
        ///   are required. This is a space separated list in which each feature
        ///   is specified by its name optionally followed by a space and a
        ///   version number. This is something like: "XML 3.0 Traversal +Events
        ///   2.0"
        /// </param>
        /// <returns>
        /// A list of DOM implementations that support the desired
        ///   features.
        /// </returns>
        public override DOMImplementationList GetDOMImplementationList(string features)
        {
            List<DOMImplementation> implementations = new();

            // first check whether the CoreDOMImplementation would do
            DOMImplementationList list = base.GetDOMImplementationList(features);
            // Add core DOMImplementations
            for (int i = 0; i < list.Length; ++i) {
                implementations.Add(list.Item(i));
            }

            DOMImplementation impl = PSVIDOMImplementationImpl.GetDOMImplementation();
            if (TestImpl(impl, features)) {
                implementations.Add(impl);
            }

            impl = XSImplementationImpl.GetDOMImplementation();
            if (TestImpl(impl, features)) {
                implementations.Add(impl);
            }
            return new DOMImplementationListImpl(implementations);
        }
    }
}
