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
// (xni/UpperCaseFilter.java, commit d1046958).

using System;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Samples.Xni
{
    /// <summary>
    /// This sample demonstrates how to create a filter for the document
    /// "streaming" information set that turns element names into upper
    /// case.
    ///
    /// <strong>Note:</strong> This sample does not contain a
    /// <c>main</c> method and cannot be run. It is only for
    /// demonstration purposes.
    /// </summary>
    public class UpperCaseFilter : PassThroughFilter
    {
        //
        // Data
        //
        /// <summary>
        /// Temporary QName structure used by the <c>toUpperCase</c>
        /// method. It should not be used anywhere else.
        /// </summary>
        /// <seealso cref="ToUpperCase"/>
        private readonly QName fQName = new QName();

        //
        // XMLDocumentHandler methods
        //
        /// <summary>The start of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void StartElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            base.StartElement(ToUpperCase(element), attributes, augs);
        }

        // startElement(QName,XMLAttributes)
        /// <summary>An empty element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <param name="attributes">The element attributes.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void EmptyElement(QName element, XMLAttributes attributes, Augmentations augs)
        {
            base.EmptyElement(ToUpperCase(element), attributes, augs);
        }

        // emptyElement(QName,XMLAttributes)
        /// <summary>The end of an element.</summary>
        /// <param name="element">The name of the element.</param>
        /// <exception cref="XNIException">Thrown by handler to signal an error.</exception>
        public override void EndElement(QName element, Augmentations augs)
        {
            base.EndElement(ToUpperCase(element), augs);
        }

        // endElement(QName)
        
        //
        // Protected methods
        //
        /// <summary>
        /// This method upper-cases the prefix, localpart, and rawname
        /// fields in the specified QName and returns a different
        /// QName object containing the upper-cased string values.
        /// </summary>
        /// <param name="qname">The QName to upper-case.</param>
        protected internal virtual QName ToUpperCase(QName qname)
        {
            string prefix = qname.prefix != null
                          ? qname.prefix.ToUpperInvariant() : null;
            string localpart = qname.localpart != null
                             ? qname.localpart.ToUpperInvariant() : null;
            string rawname = qname.rawname != null
                           ? qname.rawname.ToUpperInvariant() : null;
            string uri = qname.uri;
            fQName.SetValues(prefix, localpart, rawname, uri);
            return fQName;
        }

        // toUpperCase(QName):QName
    }
}
