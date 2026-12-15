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

// $Id: SAXResult.java 446598 2006-09-15 12:55:40Z jeremias $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/transform/sax/SAXResult.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.ResultConstants;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax
{
    /// <summary>Acts as an holder for a transformation Result.</summary>
    public class SAXResult : Result
    {
        /// <summary>
        /// If <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerFactory.GetFeature"/>
        /// returns true when passed this value as an argument,
        /// the Transformer supports Result output of this type.
        /// </summary>
        public const string FEATURE = "http://javax.xml.transform.sax.SAXResult/feature";

        /// <summary>Zero-argument default constructor.</summary>
        public SAXResult()
        {
        }

        /// <summary>Create a SAXResult that targets a SAX2 <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/>.</summary>
        /// <param name="handler">Must be a non-null ContentHandler reference.</param>
        public SAXResult(ContentHandler? handler)
        {
            Handler = handler;
        }

        /// <summary>Get the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/> that is the Result.</summary>
        /// <returns>The ContentHandler that is to be transformation output.</returns>
        public virtual ContentHandler? Handler
        {
            get
            {
                return handler;
            }
            // <summary>Set the target to be a SAX2 <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/>.</summary>
            // <param name="handler">Must be a non-null ContentHandler reference.</param>
            set
            {
                this.handler = value;
            }
        }

        /// <summary>Get a SAX2 <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext.LexicalHandler"/> for the output.</summary>
        /// <returns>A <c>LexicalHandler</c>, or null.</returns>
        public virtual LexicalHandler? LexicalHandler
        {
            get
            {
                return lexhandler;
            }
            // <summary>
            // Set the SAX2 <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext.LexicalHandler"/> for the output.
            //
            // This is needed to handle XML comments and the like.  If the
            // lexical handler is not set, an attempt should be made by the
            // transformer to cast the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/> to a
            // <c>LexicalHandler</c>.
            // </summary>
            // <param name="handler">
            // A non-null <c>LexicalHandler</c> for
            // handling lexical parse events.
            // </param>
            set
            {
                this.lexhandler = value;
            }
        }

        /// <summary>Get the system identifier that was set with setSystemId.</summary>
        /// <returns>
        /// The system identifier that was set with setSystemId, or null
        /// if setSystemId was not called.
        /// </returns>
        public virtual string? SystemId
        {
            get
            {
                return systemId;
            }
            // <summary>
            // Method setSystemId Set the systemID that may be used in association
            // with the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/>.
            // </summary>
            // <param name="systemId">The system identifier as a URI string.</param>
            set
            {
                this.systemId = value;
            }
        }

        //////////////////////////////////////////////////////////////////////
        // Internal state.
        //////////////////////////////////////////////////////////////////////
        /// <summary>The handler for parse events.</summary>
        private ContentHandler? handler;

        /// <summary>The handler for lexical events.</summary>
        private LexicalHandler? lexhandler;

        /// <summary>
        /// The systemID that may be used in association
        /// with the node.
        /// </summary>
        private string? systemId;
    }
}
