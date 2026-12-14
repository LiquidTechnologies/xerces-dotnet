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
// (org/apache/xerces/impl/xs/XSImplementationImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xs;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls.DOMImplementationLSConstants;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>
    /// Implements XSImplementation interface that allows one to retrieve an instance of <c>XSLoader</c>.
    /// This interface should be implemented on the same object that implements
    /// DOMImplementation.
    /// </summary>
    public class XSImplementationImpl : PSVIDOMImplementationImpl, XSImplementation
    {
        //
        // Data
        //
        
        // static
        /// <summary>Dom implementation singleton.</summary>
        internal new static readonly XSImplementationImpl singleton = new XSImplementationImpl();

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
        /// the version number of the feature being tested.
        /// This is interpreted as "Version of the DOM API supported for the
        /// specified Feature", and in Level 1 should be "1.0"
        /// </param>
        /// <returns>
        /// true iff this implementation is compatable with the specified
        /// feature and version.
        /// </returns>
        public override bool HasFeature(string feature, string version)
        {

            return (feature.EqualsIgnoreCase("XS-Loader") && (version == null || version.Equals("1.0", StringComparison.Ordinal)) ||
            base.HasFeature(feature, version));
        }

        // hasFeature(String,String):boolean
        
        /* (non-Javadoc)
        * @see org.apache.xerces.xs.XSImplementation#createXSLoader(org.apache.xerces.xs.StringList)
        */
        public virtual XSLoader CreateXSLoader(StringList versions)
        {
            XSLoader loader = new XSLoaderImpl();
            if (versions == null){
                return loader;
            }
            for (int i=0; i<versions.Length;i++){
                if (!versions.Item(i).Equals("1.0", StringComparison.Ordinal)){
                    string msg =
                        DOMMessageFormatter.FormatMessage(
                            DOMMessageFormatter.DOM_DOMAIN,
                            "FEATURE_NOT_SUPPORTED",
                            new object[] { versions.Item(i) });
                    throw new XSException(XSException.NOT_SUPPORTED_ERR, msg);
                }
            }
            return loader;
        }

        public virtual StringList CreateStringList(string[] values)
        {
            int length = (values != null) ? values.Length : 0;
            return (length != 0) ? new StringListImpl((string[]) values.Clone(), length) : StringListImpl.EMPTY_LIST;
        }

        public virtual LSInputList CreateLSInputList(LSInput[] values)
        {
            int length = (values != null) ? values.Length : 0;
            return (length != 0) ? new LSInputListImpl((LSInput[]) values.Clone(), length) : LSInputListImpl.EMPTY_LIST;
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.xs.XSImplementation#getRecognizedVersions()
        */
        public virtual StringList RecognizedVersions
        {
            get
            {
                StringListImpl list = new StringListImpl(new string[]{"1.0"}, 1);
                return list;
            }
        }
    }
}
