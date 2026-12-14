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
// (org/apache/xerces/xs/XSLoader.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;

namespace LiquidTechnologies.Xerces.Xs
{
    /// <summary>
    /// An interface that provides a method to load XML Schema documents. This
    /// interface uses the DOM Level 3 Core and Load and Save interfaces.
    /// </summary>
    public interface XSLoader
    {
        /// <summary>
        /// The configuration of a document. It maintains a table of recognized
        /// parameters. Using the configuration, it is possible to change the
        /// behavior of the load methods. The configuration may support the
        /// setting of and the retrieval of the following non-boolean parameters
        /// defined on the <c>DOMConfiguration</c> interface:
        /// <c>error-handler</c> (<c>DOMErrorHandler</c>) and
        /// <c>resource-resolver</c> (<c>LSResourceResolver</c>).
        /// <br> The following list of boolean parameters is defined:
        /// <dl>
        /// <dt>
        /// <c>"validate"</c></dt>
        /// <dd>
        /// <dl>
        /// <dt><c>true</c></dt>
        /// <dd>[required] (default) Validate an XML
        /// Schema during loading. If validation errors are found, the error
        /// handler is notified. </dd>
        /// <dt><c>false</c></dt>
        /// <dd>[optional] Do not
        /// report errors during the loading of an XML Schema document. </dd>
        /// </dl></dd>
        /// </dl>
        /// </summary>
        DOMConfiguration Config { get; }

        /// <summary>
        /// Parses the content of XML Schema documents specified as the list of URI
        /// references. If the URI contains a fragment identifier, the behavior
        /// is not defined by this specification.
        /// </summary>
        /// <param name="uriList">the list of URI locations</param>
        /// <returns>an XSModel representing the schema documents</returns>
        XSModel LoadURIList(StringList uriList);

        /// <summary>
        /// Parses the content of XML Schema documents specified as a list of
        /// <c>LSInput</c>s.
        /// </summary>
        /// <param name="is">
        /// the list of <c>LSInput</c>s from which the XML
        ///   Schema documents are to be read.
        /// </param>
        /// <returns>an <see cref="XSModel"/> representing the schema documents</returns>
        XSModel LoadInputList(LSInputList @is);

        /// <summary>
        /// Parse an XML Schema document from a location identified by a URI
        /// reference. If the URI contains a fragment identifier, the behavior is
        /// not defined by this specification.
        /// </summary>
        /// <param name="uri">the location of the XML Schema document to be read</param>
        /// <returns>an <see cref="XSModel"/> representing this schema</returns>
        XSModel LoadURI(string uri);

        /// <summary>
        /// Parse an XML Schema document from a resource identified by a
        /// <c>LSInput</c>.
        /// </summary>
        /// <param name="is">
        /// the <c>LSInput</c> from which the source document is
        ///   to be read.
        /// </param>
        /// <returns>an <see cref="XSModel"/> representing this schema.</returns>
        XSModel Load(LSInput @is);
    }
}
