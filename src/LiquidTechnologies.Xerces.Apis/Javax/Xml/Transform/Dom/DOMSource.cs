/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// $Id: DOMSource.java 446598 2006-09-15 12:55:40Z jeremias $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/dom/DOMSource.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom
{
    /// <summary>
    /// Acts as a holder for a transformation Source tree in the
    /// form of a Document Object Model (DOM) tree.
    ///
    /// Note that XSLT requires namespace support. Attempting to transform a DOM
    /// that was not contructed with a namespace-aware parser may result in errors.
    /// Parsers can be made namespace aware by calling
    /// <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.DocumentBuilderFactory.SetNamespaceAware(boolean">awareness)</see>.
    /// </summary>
    public class DOMSource : Source
    {
        /// <summary><c>Node</c> to serve as DOM source.</summary>
        private Node? node;

        /// <summary>
        /// The base ID (URL or system ID) from where URLs
        /// will be resolved.
        /// </summary>
        private string? systemID;

        /// <summary>
        /// If <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerFactory.GetFeature"/>
        /// returns true when passed this value as an argument,
        /// the Transformer supports Source input of this type.
        /// </summary>
        public const string FEATURE = "http://javax.xml.transform.dom.DOMSource/feature";

        /// <summary>
        /// Zero-argument default constructor.  If this constructor is used, and
        /// no DOM source is set using <see cref="SetNode(Node">node)</see> , then the
        /// <c>Transformer</c> will
        /// create an empty source <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Document"/> using
        /// <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.DocumentBuilder.NewDocument"/>.
        /// </summary>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Transformer.Transform"/>
        public DOMSource()
        {
        }

        /// <summary>
        /// Create a new input source with a DOM node.  The operation
        /// will be applied to the subtree rooted at this node.  In XSLT,
        /// a "/" pattern still means the root of the tree (not the subtree),
        /// and the evaluation of global variables and parameters is done
        /// from the root node also.
        /// </summary>
        /// <param name="n">The DOM node that will contain the Source tree.</param>
        public DOMSource(Node? n)
        {
            Node = n;
        }

        /// <summary>
        /// Create a new input source with a DOM node, and with the
        /// system ID also passed in as the base URI.
        /// </summary>
        /// <param name="node">The DOM node that will contain the Source tree.</param>
        /// <param name="systemID">Specifies the base URI associated with node.</param>
        public DOMSource(Node? node, string? systemID)
        {
            Node = node;
            SystemId = systemID;
        }

        /// <summary>Get the node that represents a Source DOM tree.</summary>
        /// <returns>The node that is to be transformed.</returns>
        public virtual Node? Node
        {
            get
            {
                return node;
            }
            // <summary>Set the node that will represents a Source DOM tree.</summary>
            // <param name="node">The node that is to be transformed.</param>
            set
            {
                this.node = value;
            }
        }

        /// <summary>
        /// Get the base ID (URL or system ID) from where URLs
        /// will be resolved.
        /// </summary>
        /// <returns>Base URL for this DOM tree.</returns>
        public virtual string? SystemId
        {
            get
            {
                return this.systemID;
            }
            // <summary>
            // Set the base ID (URL or system ID) from where URLs
            // will be resolved.
            // </summary>
            // <param name="systemID">Base URL for this DOM tree.</param>
            set
            {
                this.systemID = value;
            }
        }
    }
}
