/*******************************************************************************
 * Copyright (c) 2005, 2009 Andrea Bittau, University College London, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Andrea Bittau - initial API and implementation from the PsychoPath XPath 2.0 
 *     Jesper Steen Moller - Doc fixes
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/DOMBuilder.java, xercesj/xpath20 commit be006f92).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;

namespace LiquidTechnologies.XPath2.Processor
{
    /// <summary>The DOM builder loads an DOM from an InputStream. The loading is always namespace aware.</summary>
    public class DOMBuilder : DOMLoader
    {
        internal bool _validating;

        internal bool _namespace_aware;

        /// <summary>Constructor for DOM builder.</summary>
        public DOMBuilder()
        {
            _validating = false;
        }

        // XXX: fix error reporting
        /// <summary>Loads The XML document.</summary>
        /// <param name="in">is the input stream.</param>
        /// <exception cref="DOMLoaderException">DOM loader exception.</exception>
        /// <returns>The loaded document.</returns>
        public virtual Document Load(Stream @in)
        {

            DocumentBuilderFactory factory = DocumentBuilderFactory.NewInstance();

            factory.IsNamespaceAware = true;
            factory.IsValidating = _validating;

            try {
                DocumentBuilder builder = factory.NewDocumentBuilder();

                // if(_validating) {
                builder.SetErrorHandler(new ThrowingErrorHandler());
                // }
                return builder.Parse(@in);
            } catch (SAXException e) {
                throw new DOMLoaderException("SAX exception: " + e.Message);
            } catch (ParserConfigurationException e) {
                throw new DOMLoaderException("Parser configuration exception: "
                        + e.Message);
            } catch (IOException e) {
                throw new DOMLoaderException("IO exception: " + e.Message);
            }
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
