/*******************************************************************************
 * Copyright (c) 2021 Mukul Gandhi, and others
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 *
 * Contributors:
 *     Mukul Gandhi - initial API and implementation
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/client/XPath2EvaluationUtil.java, xercesj/xpath20 commit be006f92).

using System;
using System.IO;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Functions;
using LiquidTechnologies.XPath2.Processor.Internal;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Client
{
    public class XPath2EvaluationUtil
    {
        public static Document LoadDOMDocument(Uri xmlDocUrl)
        {
            Stream @is = xmlDocUrl.OpenStream();
            DOMLoader domloader = new XercesLoader();
            domloader.Set_validating(false);
            Document domDoc = domloader.Load(@is);
            domDoc.DocumentURI = xmlDocUrl.ToString();

            return domDoc;
        }

        public static Document LoadDOMDocument(Uri xmlDocUrl, Uri schemaDocUrl)
        {
            Stream @is = xmlDocUrl.OpenStream();
            Stream schemaIs = schemaDocUrl.OpenStream();
            Schema jaxpSchema = GetSchema(schemaIs);
            DOMLoader domloader = new XercesLoader(jaxpSchema);
            domloader.Set_validating(false);
            Document domDoc = domloader.Load(@is);

            return domDoc;
        }

        public static DynamicContext SetupDynamicContext(XSModel schema, Document document)
        {
            DynamicContext dc = new DefaultDynamicContext(schema, document);

            dc.Add_namespace("xs", "http://www.w3.org/2001/XMLSchema");
            dc.Add_namespace("xsd", "http://www.w3.org/2001/XMLSchema");
            dc.Add_namespace("fn", "http://www.w3.org/2005/xpath-functions");
            dc.Add_namespace("xml", "http://www.w3.org/XML/1998/namespace");

            dc.Add_function_library(new FnFunctionLibrary());
            dc.Add_function_library(new XSCtrLibrary());

            return dc;
        }

        public static XPath CompileXPath(DynamicContext dc, string xpath)
        {
            XPathParser xpp = new JFlexCupParser();
            XPath path = xpp.Parse(xpath);

            StaticChecker name_check = new StaticNameResolver(dc);
            name_check.Check(path);

            return path;
        }

        public static void SetEvaluationContext(DynamicContext dc, Node contextNode)
        {
            ResultSequence contextNodeResultSet = ResultSequenceFactory.Create_new();
            if (contextNode is Element) {
               contextNodeResultSet.Add(new ElementType((Element)contextNode));
            }
            else if (contextNode is Attr) {
               contextNodeResultSet.Add(new AttrType((Attr)contextNode));
            }
            dc.Set_focus(new Focus(contextNodeResultSet));
        }

        private static Schema GetSchema(Stream schemaIs)
        {
            SchemaFactory sf = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
            Schema schema = sf.NewSchema(new StreamSource(schemaIs));
            return schema;
        }
    }
}
