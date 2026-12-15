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
// (org/apache/xerces/dom/DOMImplementationSourceImpl.java, commit 12a1d295).

using System;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Dom
{
    /// <summary>
    /// Supply one the right implementation, based upon requested features. Each
    /// implemented <c>DOMImplementationSource</c> object is listed in the
    /// binding-specific list of available sources so that its
    /// <c>DOMImplementation</c> objects are made available.
    ///
    /// See also the <a href='http://www.w3.org/TR/2004/REC-DOM-Level-3-Core-20040407/core.html#DOMImplementationSource'>Document Object Model (DOM) Level 3 Core Specification</a>.
    /// </summary>
    public class DOMImplementationSourceImpl : DOMImplementationSource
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
        public virtual DOMImplementation GetDOMImplementation(string features)
        {
            // first check whether the CoreDOMImplementation would do
            DOMImplementation impl =
                CoreDOMImplementationImpl.GetDOMImplementation();
            if (TestImpl(impl, features)) {
                return impl;
            }
            // if not try the DOMImplementation
            impl = DOMImplementationImpl.GetDOMImplementation();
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
        public virtual DOMImplementationList GetDOMImplementationList(string features)
        {
            // first check whether the CoreDOMImplementation would do
            DOMImplementation impl = CoreDOMImplementationImpl.GetDOMImplementation();
            List<DOMImplementation> implementations = new();
            if (TestImpl(impl, features)) {
                implementations.Add(impl);
            }
            impl = DOMImplementationImpl.GetDOMImplementation();
            if (TestImpl(impl, features)) {
                implementations.Add(impl);
            }

            return new DOMImplementationListImpl(implementations);
        }

        internal virtual bool TestImpl(DOMImplementation impl, string features)
        {

            StringTokenizer st = new StringTokenizer(features);
            string feature = null;
            string version = null;

            if (st.HasMoreTokens()) {
               feature = st.NextToken();
            }
            while (feature != null) {
               bool isVersion = false;
               if (st.HasMoreTokens()) {
                   char c;
                   version = st.NextToken();
                   c = version[0];
                   switch (c) {
                   case '0': case '1': case '2': case '3': case '4':
                   case '5': case '6': case '7': case '8': case '9':
                       isVersion = true;
                       break; // PORT: Java falls out of the switch
                   }
               } else {
                   version = null;
               }
               if (isVersion) {
                   if (!impl.HasFeature(feature, version)) {
                       return false;
                   }
                   if (st.HasMoreTokens()) {
                       feature = st.NextToken();
                   } else {
                       feature = null;
                   }
               } else {
                   if (!impl.HasFeature(feature, null)) {
                       return false;
                   }
                   feature = version;
               }
            }
            return true;
        }
    }
}
