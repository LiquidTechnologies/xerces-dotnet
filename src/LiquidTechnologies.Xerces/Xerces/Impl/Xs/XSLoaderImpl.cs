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
// (org/apache/xerces/impl/xs/XSLoaderImpl.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs
{
    /// <summary>An implementation of XSLoader which wraps XMLSchemaLoader.</summary>
    public sealed class XSLoaderImpl : XSLoader, DOMConfiguration
    {
        /// <summary>
        /// Grammar pool. Need this to prevent us from
        /// getting two grammars from the same namespace.
        /// </summary>
        private readonly XSGrammarPool fGrammarPool = new XSGrammarMerger();

        /// <summary>Schema loader. *</summary>
        private readonly XMLSchemaLoader fSchemaLoader = new XMLSchemaLoader();

        /// <summary>No-args constructor.</summary>
        public XSLoaderImpl()
        {
            fSchemaLoader.SetProperty(XMLSchemaLoader.XMLGRAMMAR_POOL, fGrammarPool);
        }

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
        public DOMConfiguration Config
        {
            get
            {
                return this;
            }
        }

        /// <summary>
        /// Parses the content of XML Schema documents specified as the list of URI
        /// references. If the URI contains a fragment identifier, the behavior
        /// is not defined by this specification.
        /// </summary>
        /// <param name="uriList">The list of URI locations.</param>
        /// <returns>An XSModel representing the schema documents.</returns>
        public XSModel LoadURIList(StringList uriList)
        {
            int length = uriList.Length;
            try {
                fGrammarPool.Clear();
                for (int i = 0; i < length; ++i) {
                    fSchemaLoader.LoadGrammar(new XMLInputSource(null, uriList.Item(i), null));
                }
                return fGrammarPool.ToXSModel();
            }
            catch (Exception e) {
                fSchemaLoader.ReportDOMFatalError(e);
                return null;
            }
        }

        /// <summary>
        /// Parses the content of XML Schema documents specified as a list of
        /// <c>LSInput</c>s.
        /// </summary>
        /// <param name="is">
        /// The list of <c>LSInput</c>s from which the XML
        ///   Schema documents are to be read.
        /// </param>
        /// <returns>An XSModel representing the schema documents.</returns>
        public XSModel LoadInputList(LSInputList @is)
        {
            int length = @is.Length;
            try {
                fGrammarPool.Clear();
                for (int i = 0; i < length; ++i) {
                    fSchemaLoader.LoadGrammar(fSchemaLoader.Dom2xmlInputSource(@is.Item(i)));
                }
                return fGrammarPool.ToXSModel();
            }
            catch (Exception e) {
                fSchemaLoader.ReportDOMFatalError(e);
                return null;
            }
        }

        /// <summary>
        /// Parse an XML Schema document from a location identified by a URI
        /// reference. If the URI contains a fragment identifier, the behavior is
        /// not defined by this specification.
        /// </summary>
        /// <param name="uri">The location of the XML Schema document to be read.</param>
        /// <returns>An XSModel representing this schema.</returns>
        public XSModel LoadURI(string uri)
        {
            try {
                fGrammarPool.Clear();
                return ((XSGrammar) fSchemaLoader.LoadGrammar(new XMLInputSource(null, uri, null))).ToXSModel();
            }
            catch (Exception e){
                fSchemaLoader.ReportDOMFatalError(e);
                return null;
            }
        }

        /// <summary>
        /// Parse an XML Schema document from a resource identified by a
        /// <c>LSInput</c> .
        /// </summary>
        /// <param name="is">
        /// The <c>LSInput</c> from which the source
        ///   document is to be read.
        /// </param>
        /// <returns>An XSModel representing this schema.</returns>
        public XSModel Load(LSInput @is)
        {
            try {
                fGrammarPool.Clear();
                return ((XSGrammar) fSchemaLoader.LoadGrammar(fSchemaLoader.Dom2xmlInputSource(@is))).ToXSModel();
            }
            catch (Exception e) {
                fSchemaLoader.ReportDOMFatalError(e);
                return null;
            }
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.dom3.DOMConfiguration#setParameter(java.lang.String, java.lang.Object)
        */
        public void SetParameter(string name, object value)
        {
            fSchemaLoader.SetParameter(name, value);
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.dom3.DOMConfiguration#getParameter(java.lang.String)
        */
        public object GetParameter(string name)
        {
            return fSchemaLoader.GetParameter(name);
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.dom3.DOMConfiguration#canSetParameter(java.lang.String, java.lang.Object)
        */
        public bool CanSetParameter(string name, object value)
        {
            return fSchemaLoader.CanSetParameter(name, value);
        }

        /* (non-Javadoc)
        * @see org.apache.xerces.dom3.DOMConfiguration#getParameterNames()
        */
        public DOMStringList ParameterNames
        {
            get
            {
                return fSchemaLoader.ParameterNames;
            }
        }

        /// <summary>
        /// Grammar pool which merges grammars from the same namespace into one. This eliminates
        /// duplicate named components. It doesn't ensure that the grammar is consistent, however
        /// this no worse than than the behaviour of XMLSchemaLoader alone when used as an XSLoader.
        /// </summary>
        private sealed class XSGrammarMerger : XSGrammarPool
        {
            public XSGrammarMerger()
            {
            }

            public override void PutGrammar(Grammar grammar)
            {
                SchemaGrammar cachedGrammar =
                    ToSchemaGrammar(base.GetGrammar(grammar.GrammarDescription));
                if (cachedGrammar != null) {
                    SchemaGrammar newGrammar = ToSchemaGrammar(grammar);
                    if (newGrammar != null) {
                        MergeSchemaGrammars(cachedGrammar, newGrammar);
                    }
                }
                else {
                    base.PutGrammar(grammar);
                }
            }

            private SchemaGrammar ToSchemaGrammar(Grammar grammar)
            {
                return (grammar is SchemaGrammar) ? (SchemaGrammar) grammar : null;
            }

            private void MergeSchemaGrammars(SchemaGrammar cachedGrammar, SchemaGrammar newGrammar)
            {

                /** Add new top-level element declarations. **/
                XSNamedMap map = newGrammar.GetComponents(XSConstants.ELEMENT_DECLARATION);
                int length = map.Length;
                for (int i = 0; i < length; ++i) {
                    XSElementDecl decl = (XSElementDecl) map.Item(i);
                    if (cachedGrammar.GetGlobalElementDecl(decl.Name) == null) {
                        cachedGrammar.AddGlobalElementDecl(decl);
                    }
                }

                /** Add new top-level attribute declarations. **/
                map = newGrammar.GetComponents(XSConstants.ATTRIBUTE_DECLARATION);
                length = map.Length;
                for (int i = 0; i < length; ++i) {
                    XSAttributeDecl decl = (XSAttributeDecl) map.Item(i);
                    if (cachedGrammar.GetGlobalAttributeDecl(decl.Name) == null) {
                        cachedGrammar.AddGlobalAttributeDecl(decl);
                    }
                }

                /** Add new top-level type definitions. **/
                map = newGrammar.GetComponents(XSConstants.TYPE_DEFINITION);
                length = map.Length;
                for (int i = 0; i < length; ++i) {
                    XSTypeDefinition decl = (XSTypeDefinition) map.Item(i);
                    if (cachedGrammar.GetGlobalTypeDecl(decl.Name) == null) {
                        cachedGrammar.AddGlobalTypeDecl(decl);
                    }
                }

                /** Add new top-level attribute group definitions. **/
                map = newGrammar.GetComponents(XSConstants.ATTRIBUTE_GROUP);
                length = map.Length;
                for (int i = 0; i < length; ++i) {
                    XSAttributeGroupDecl decl = (XSAttributeGroupDecl) map.Item(i);
                    if (cachedGrammar.GetGlobalAttributeGroupDecl(decl.Name) == null) {
                        cachedGrammar.AddGlobalAttributeGroupDecl(decl);
                    }
                }

                /** Add new top-level model group definitions. **/
                map = newGrammar.GetComponents(XSConstants.MODEL_GROUP);
                length = map.Length;
                for (int i = 0; i < length; ++i) {
                    XSGroupDecl decl = (XSGroupDecl) map.Item(i);
                    if (cachedGrammar.GetGlobalGroupDecl(decl.Name) == null) {
                        cachedGrammar.AddGlobalGroupDecl(decl);
                    }
                }

                /** Add new top-level notation declarations. **/
                map = newGrammar.GetComponents(XSConstants.NOTATION_DECLARATION);
                length = map.Length;
                for (int i = 0; i < length; ++i) {
                    XSNotationDecl decl = (XSNotationDecl) map.Item(i);
                    if (cachedGrammar.GetGlobalNotationDecl(decl.Name) == null) {
                        cachedGrammar.AddGlobalNotationDecl(decl);
                    }
                }

                /**
                 * Add all annotations. Since these components are not named it's
                 * possible we'll add duplicate components. There isn't much we can
                 * do. It's no worse than XMLSchemaLoader when used as an XSLoader.
                 */
                XSObjectList annotations = newGrammar.Annotations;
                length = annotations.Length;
                for (int i = 0; i < length; ++i) {
                    cachedGrammar.AddAnnotation((XSAnnotationImpl) annotations.Item(i));
                }
            }

            public override bool ContainsGrammar(XMLGrammarDescription desc)
            {
                return false;
            }

            public override Grammar GetGrammar(XMLGrammarDescription desc)
            {
                return null;
            }

            public override Grammar RetrieveGrammar(XMLGrammarDescription desc)
            {
                return null;
            }

            public override Grammar[] RetrieveInitialGrammarSet(string grammarType)
            {
                return new Grammar[0];
            }
        }
    }
}
