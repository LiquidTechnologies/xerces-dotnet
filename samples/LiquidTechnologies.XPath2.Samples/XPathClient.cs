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
// (org/eclipse/wst/xml/xpath2/client/XPathClient.java, xercesj/xpath20 commit be006f92).

using System;
using System.Text;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.XPath2.Client
{
    public class XPathClient
    {
        // change value of this variable, for local environment
        // PORT: the folder of the program, where the project copies xpath2client/data
        private static string DOC_BASE_PATH = new Uri(AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/') + System.IO.Path.DirectorySeparatorChar).AbsoluteUri;

        private static string XML_FILE_PATH1 = "xpath2client/data/xml/person.xml";

        private static string XSD_FILE_PATH1 = "xpath2client/data/xsd/person.xsd";

        public static void Main(string[] args)
        {
            XPathClient xPathClient = new XPathClient();
            xPathClient.Test1();
            xPathClient.Test2();
            xPathClient.Test3();
            xPathClient.Test4();
            xPathClient.Test5();
        }

        private void Test1()
        {
            try {
               Uri xmlDocUrl = JavaUrl.NewUrl(DOC_BASE_PATH + XML_FILE_PATH1);
               Document document = XPath2EvaluationUtil.LoadDOMDocument(xmlDocUrl);

               DynamicContext dc = XPath2EvaluationUtil.SetupDynamicContext(null, document);
               // because, no XSD schema is associated with XML instance document,
               // an explicit cast with 'number' function is needed in an xpath
               // expression.
               string xpath = "count(/persons/person[number(@id) ge 3])";
               XPath xPath = XPath2EvaluationUtil.CompileXPath(dc, xpath);
               Evaluator eval = new DefaultEvaluator(dc, document);
               ResultSequence rs = eval.Evaluate(xPath);

               XSInteger xsInteger = (XSInteger)rs.First();
               Console.Out.WriteLine("Node count : " + xsInteger.Value);
            }
            catch (Exception ex) {
               ex.PrintStackTrace();
            }
        }

        private void Test2()
        {
            try {
               Uri xmlDocUrl = JavaUrl.NewUrl(DOC_BASE_PATH + XML_FILE_PATH1);
               Uri xsdDocUrl = JavaUrl.NewUrl(DOC_BASE_PATH + XSD_FILE_PATH1);
               Document document = XPath2EvaluationUtil.LoadDOMDocument(xmlDocUrl,
                                                                        xsdDocUrl);

               DynamicContext dc = XPath2EvaluationUtil.SetupDynamicContext(null, document);
               string xpath = "count(/persons/person[@id ge 4])";
               XPath xPath = XPath2EvaluationUtil.CompileXPath(dc, xpath);
               Evaluator eval = new DefaultEvaluator(dc, document);
               ResultSequence rs = eval.Evaluate(xPath);

               XSInteger xsInteger = (XSInteger)rs.First();
               Console.Out.WriteLine("Node count : " + xsInteger.Value);
            }
            catch (Exception ex) {
               ex.PrintStackTrace();
            }
        }

        private void Test3()
        {
            try {
               Uri xmlDocUrl = JavaUrl.NewUrl(DOC_BASE_PATH + XML_FILE_PATH1);
               Uri xsdDocUrl = JavaUrl.NewUrl(DOC_BASE_PATH + XSD_FILE_PATH1);
               Document document = XPath2EvaluationUtil.LoadDOMDocument(xmlDocUrl,
                                                                        xsdDocUrl);

               DynamicContext dc = XPath2EvaluationUtil.SetupDynamicContext(null, document);
               string xpath = "/persons/person[position() = 3]/@id = 3";
               XPath xPath = XPath2EvaluationUtil.CompileXPath(dc, xpath);
               Evaluator eval = new DefaultEvaluator(dc, document);
               ResultSequence rs = eval.Evaluate(xPath);

               XSBoolean xsBoolean = (XSBoolean)rs.First();
               Console.Out.WriteLine("Result : " + JavaString.ValueOf(xsBoolean.Value())); // PORT: Java prints "true"
            }
            catch (Exception ex) {
               ex.PrintStackTrace();
            }
        }

        private void Test4()
        {
            // demonstrates, evaluating an XPath expression returning
            // a sequence, and printing some of the underlying content of
            // each item of the returned sequence
            try {
               Uri xmlDocUrl = JavaUrl.NewUrl(DOC_BASE_PATH + XML_FILE_PATH1);
               Document document = XPath2EvaluationUtil.LoadDOMDocument(xmlDocUrl);

               DynamicContext dc = XPath2EvaluationUtil.SetupDynamicContext(null, document);
               string xpath = "/persons/person";
               XPath xPath = XPath2EvaluationUtil.CompileXPath(dc, xpath);
               Evaluator eval = new DefaultEvaluator(dc, document);
               ResultSequence rs = eval.Evaluate(xPath);
               ListIterator iter = rs.Iterator();
               StringBuilder sBuffer = new StringBuilder();
               while (iter.HasNext()) {
                  ElementType item = (ElementType)iter.Next();
                  Element elemNode = (Element)item.Node_value();
                  Node fNameNode = (elemNode.GetElementsByTagName("fName")).Item(0);
                  if (iter.HasNext()) {
                     sBuffer.Append(fNameNode.TextContent + " : ");
                  }
                  else {
                     sBuffer.Append(fNameNode.TextContent);
                  }
               }
               Console.Out.WriteLine(sBuffer.ToString());
            }
            catch (Exception ex) {
               ex.PrintStackTrace();
            }
        }

        private void Test5()
        {
            // demonstrates, evaluating XPath expressions, with specific context nodes
            // somewhere within an XML instance document
            try {
               Uri xmlDocUrl = JavaUrl.NewUrl(DOC_BASE_PATH + XML_FILE_PATH1);
               Document document = XPath2EvaluationUtil.LoadDOMDocument(xmlDocUrl);

               DynamicContext dc = XPath2EvaluationUtil.SetupDynamicContext(null, document);
               Evaluator eval = new DefaultEvaluator(dc, document);

               NodeList nList = document.GetElementsByTagName("person");
               //   example 1
               //   an element /persons/person[5] is the context node
               Element contextElem = (Element)nList.Item(4);
               XPath2EvaluationUtil.SetEvaluationContext(dc, contextElem);

               string xpath = "fName/text()";
               XPath xPath = XPath2EvaluationUtil.CompileXPath(dc, xpath);
               ResultSequence rs = eval.Evaluate(xPath);
               Console.Out.WriteLine(((TextType)rs.Get(0)).String_value());

               //   example 2
               //   an attribute /persons/person[5]/@id is the context node
               Attr contextAttr = ((Element)nList.Item(4)).GetAttributeNode("id");
               XPath2EvaluationUtil.SetEvaluationContext(dc, contextAttr);

               xpath = "string()";
               xPath = XPath2EvaluationUtil.CompileXPath(dc, xpath);
               rs = eval.Evaluate(xPath);
               Console.Out.WriteLine(((XSString)rs.Get(0)).Value());
            }
            catch (Exception ex) {
               ex.PrintStackTrace();
            }
        }
    }
}
