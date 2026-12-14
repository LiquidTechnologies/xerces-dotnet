/*******************************************************************************
 * Copyright (c) 2005, 2010 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0
 *     Mukul Gandhi - bug 276134 - improvements to schema aware primitive type support
 *                                 for attribute/element nodes  
 *     Jesper Steen Moller - Fixed namespace awareness
 *     David Carver  - bug 281186 - implementation of fn:id and fn:idref.  Correct
 *                                  loading of grammars if non-validating.
 *     Mukul Gandhi - bug 280798 -  PsychoPath XPath 2.0 support for JDK 1.4
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/XercesLoader.java, xercesj/xpath20 commit be006f92).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>Xerces loader class. The loading is always namespace aware.</summary>
    public class XercesLoader : DOMLoader
    {
        private static readonly string NONVALIDATING_LOAD_DTD_GRAMMAR = "http://apache.org/xml/features/nonvalidating/load-dtd-grammar";

        public static readonly string NAMESPACES_FEATURE = "http://xml.org/sax/features/namespaces";

        public static readonly string VALIDATION_FEATURE = "http://xml.org/sax/features/validation";

        public static readonly string SCHEMA_VALIDATION_FEATURE = "http://apache.org/xml/features/validation/schema";

        public static readonly string SCHEMA_FULL_CHECKING_FEATURE = "http://apache.org/xml/features/validation/schema-full-checking";

        public static readonly string DYNAMIC_VALIDATION_FEATURE = "http://apache.org/xml/features/validation/dynamic";

        public static readonly string LOAD_EXTERNAL_DTD_FEATURE = "http://apache.org/xml/features/nonvalidating/load-external-dtd";

        public static readonly string JAXP_SCHEMA_LANGUAGE = "http://java.sun.com/xml/jaxp/properties/schemaLanguage";

        public static readonly string W3C_XML_SCHEMA = "http://www.w3.org/2001/XMLSchema";

        public static readonly string DOCUMENT_IMPLEMENTATION_PROPERTY = "http://apache.org/xml/properties/dom/document-class-name";

        public const string DOCUMENT_PSVI_IMPLEMENTATION = "org.apache.xerces.dom.PSVIDocumentImpl";

        internal bool _validating;

        internal Schema _schema = null;

        /// <summary>Constructor for Xerces loader.</summary>
        public XercesLoader()
        {
            _validating = false;
        }

        public XercesLoader(Schema schema)
        {
            _validating = false;
            _schema = schema;
        }

        /// <summary>The Xerces loader loads the XML document</summary>
        /// <param name="in">is the input stream.</param>
        /// <exception cref="DOMLoaderException">DOM loader exception.</exception>
        /// <returns>The loaded document.</returns>
        public virtual Document Load(Stream @in)
        {

            DocumentBuilderFactory factory = DocumentBuilderFactory.NewInstance();

            factory.IsNamespaceAware = true;
            factory.SetAttribute(SCHEMA_VALIDATION_FEATURE,
                    JavaBoolean.ValueOf(_validating));
            factory.SetAttribute(LOAD_EXTERNAL_DTD_FEATURE, true);
            factory.SetAttribute(NONVALIDATING_LOAD_DTD_GRAMMAR, true);
            factory.SetAttribute(DOCUMENT_IMPLEMENTATION_PROPERTY,
                    DOCUMENT_PSVI_IMPLEMENTATION);
            factory.IsCoalescing = true;

            if (_schema != null) {
              factory.Schema = _schema;
            }
            else {
              factory.IsValidating = _validating;
            }

            try {
                DocumentBuilder builder = factory.NewDocumentBuilder();

                if (_validating) {
                    builder.SetErrorHandler(new ThrowingErrorHandler());
                }
                return builder.Parse(@in);
            } catch (SAXException e) {
                //throw new DOMLoaderException("SAX exception: " + e.getMessage());
                e.PrintStackTrace();
            } catch (ParserConfigurationException e) {
                throw new DOMLoaderException("Parser configuration exception: "
                        + e.Message);
            } catch (IOException e) {
                throw new DOMLoaderException("IO exception: " + e.Message);
            }

            return null;
        }

        /// <summary>Set validating boolean.</summary>
        /// <param name="x">is the value to set the validating boolean to.</param>
        public virtual void Set_validating(bool x)
        {
            _validating = x;
        }

        // PORT: Java anonymous ErrorHandler in load(): every SAX error and warning is thrown.
        private sealed class ThrowingErrorHandler : ErrorHandler
        {
            public void FatalError(SAXParseException e)
            {
                throw e;
            }

            public void Error(SAXParseException e)
            {
                throw e;
            }

            public void Warning(SAXParseException e)
            {
                throw e; // XXX
            }
        }
    }
}
