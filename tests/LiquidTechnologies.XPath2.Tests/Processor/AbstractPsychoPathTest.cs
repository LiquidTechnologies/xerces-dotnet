/*******************************************************************************
 * Copyright (c) 2009 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 * 
 * Contributors:
 *     David Carver (STAR) - initial API and implementation
 *     Jin Mingjan - bug 262765 -  extractXPathExpression and getExpectedResults
 *     Jesper S Moller - bug 283214 - fix IF THEN ELSE parsing and update grammars
 *     Jesper S Moller - bug 283214 - fix XML result serialization
 *     Jesper S Moller - bug 283404 - fixed locale  
 *     Jesper S Moller - bug 281159 - fix document URIs and also filter XML namespace
 *     Jesper S Moller - bug 275610 - Avoid big time and memory overhead for externals
 *     Jesper Steen Moeller - bug 282096 - make test harness handle all string encoding
 *     Jesper Steen Moller  - bug 280555 - Add pluggable collation support
 *     Mukul Gandhi - bug 338494 - prohibiting xpath expressions starting with / or // to be parsed. to support XSD 1.1.
 *     Mukul Gandhi - Adding support for XSD 1.1 schemas
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/test/AbstractPsychoPathTest.java, xercesj/xpath20 commit be006f92).

using System;
using System.Collections.Generic;
using System.IO;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Processor.Internal.Types.Userdefined;
using LiquidTechnologies.XPath2.Tests.Osgi;
using LiquidTechnologies.XPath2.Tests.Processor.Testsuite.Userdefined;
using LiquidTechnologies.XPath2.Tests.XmlUnit;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Ext;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Dom;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xs;
using XSConstants = LiquidTechnologies.Xerces.Xs.XSConstants;

namespace LiquidTechnologies.XPath2.Tests.Processor
{
    public class AbstractPsychoPathTest : XMLTestCase
    {
        protected internal Document domDoc = null;

        protected internal Document domDoc2 = null;

        protected internal Bundle bundle = null;

        private DynamicContext dynamicContext = null;

        private const string INPUT_CONTEXT = "input-context";

        private const string INPUT_CONTEXT1 = "input-context1";

        private const string INPUT_CONTEXT2 = "input-context2";

        // private static final String S_COMMENT1 = "(:";
        private const string S_COMMENT2 = ":)";

        private const string DECLARE_NAMESPACE = "declare namespace";

        private const string IMPORT_SCHEMA_NAMESPACE = "import schema namespace";

        private const string REGEX_DN = " namespace\\s+(\\w[-_\\w]*)\\s*=\\s*['\"]([^;]*)['\"];";

        private static Dictionary<string, string> inputMap = new Dictionary<string, string>(
			3);

        protected internal override void SetUp()
        {
            base.SetUp();
            bundle = Platform
                    .GetBundle("org.w3c.xqts.testsuite");

            if (bundle == null) {
                JavaSystem.SetProperty("javax.xml.parsers.DocumentBuilderFactory", "org.apache.xerces.jaxp.DocumentBuilderFactoryImpl");
            }
            JavaSystem.SetProperty("javax.xml.validation.SchemaFactory:http://www.w3.org/2001/XMLSchema","org.apache.xerces.jaxp.validation.XMLSchemaFactory");
            JavaSystem.SetProperty("javax.xml.validation.SchemaFactory:http://www.w3.org/2001/XMLSchema/v1.1","org.apache.xerces.jaxp.validation.XMLSchema11Factory");
        }

        protected internal virtual void LoadDOMDocument(Uri fileURL)
        {
            Stream @is = TestResolve(fileURL);
            DOMLoader domloader = new XercesLoader();
            domloader.Set_validating(false);
            domDoc = domloader.Load(@is);
            domDoc.DocumentURI = fileURL.ToString();
        }

        private Stream TestResolve(Uri url)
        {
            if (url.GetProtocol().Equals("http", StringComparison.Ordinal)) {
                // PORT: Java AbstractPsychoPathTest.class.getResourceAsStream (the test class path)
                return Platform.GetResourceAsStream("/org/eclipse/wst/xml/xpath2/processor/test/" + url.GetFile());
            } else {
                return url.OpenStream();
            }
        }

        protected internal virtual InputSource GetTestSource(string systemId)
        {
            if (systemId.StartsWith("http://", StringComparison.Ordinal)) {
                try {
                    Uri u = JavaUrl.NewUrl(systemId);
                    InputSource inputSource = new InputSource(TestResolve(u));
                    inputSource.SystemId = systemId;
                    return inputSource;
                } catch (MalformedURLException e) {
                    throw new Exception(e.GetType().FullName + ": " + e.Message, e);
                } catch (IOException e) {
                    throw new Exception(e.GetType().FullName + ": " + e.Message, e);
                }
            }
            return new InputSource(systemId);
        }

        protected internal virtual EntityResolver MakeTestResolver()
        {
            return new TestResolver(this);
        }

        protected internal virtual void LoadDOMDocument(Uri fileURL, Schema schema)
        {
            Stream @is = TestResolve(fileURL);
            DOMLoader domloader = new XercesLoader(schema);
            domloader.Set_validating(false);
            domDoc = domloader.Load(@is);
            domDoc.DocumentURI = fileURL.ToString();
        }

        protected internal virtual void Load2DOMDocument(Uri fileURL, Uri fileURL2)
        {
            Stream @is = TestResolve(fileURL);
            Stream is2 = TestResolve(fileURL2);

            DOMLoader domloader = new XercesLoader();
            domloader.Set_validating(false);
            domDoc = domloader.Load(@is);
            domDoc.DocumentURI = fileURL.ToString();
            domDoc2 = domloader.Load(is2);
            domDoc2.DocumentURI = fileURL2.ToString();
            @is.Close();
            is2.Close();
        }

        protected internal override void TearDown()
        {
            base.TearDown();
            domDoc = null;
            domDoc2 = null;
            dynamicContext = null;
        }

        protected internal virtual XSModel Grammar
        {
            get
            {
                ElementPSVI rootPSVI = (ElementPSVI) domDoc.DocumentElement;
                XSModel schema = rootPSVI.SchemaInformation;
                return schema;
            }
        }

        protected internal virtual void LoadDOMDocument(Uri fileURL, Uri schemaURL)
        {
            Stream @is = TestResolve(fileURL);
            Stream schemaIs = TestResolve(schemaURL);
            Schema jaxpSchema = GetSchema(schemaIs);
            DOMLoader domloader = new XercesLoader(jaxpSchema);
            domloader.Set_validating(false);
            domDoc = domloader.Load(@is);
        }

        protected internal virtual void LoadDOMDocumentXS11(Uri fileURL, Uri schemaURL)
        {
            Stream schemaIs = TestResolve(schemaURL);
            Schema jaxpSchema = GetSchemaXS11(schemaIs);
            Validator v = jaxpSchema.NewValidator();
            PSVIDocumentImpl resultDoc = new PSVIDocumentImpl();
            v.Validate(new DOMSource(GetDomDocument(fileURL.ToString())), new DOMResult(resultDoc));
            domDoc = (Document)resultDoc;
        }

        private Document GetDomDocument(string docUri)
        {
            DocumentBuilderFactory dBf = DocumentBuilderFactory.NewInstance();
            dBf.IsNamespaceAware = true;
            DocumentBuilder dBuilder = dBf.NewDocumentBuilder();
            return dBuilder.Parse(docUri);
        }

        private Schema GetSchema(Stream schemaIs)
        {
            SchemaFactory sf = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
            Schema schema = sf.NewSchema(new StreamSource(schemaIs));
            return schema;
        }

        private Schema GetSchemaXS11(Stream schemaIs)
        {
            SchemaFactory sf = SchemaFactory.NewInstance("http://www.w3.org/2001/XMLSchema/v1.1");
            Schema schema = sf.NewSchema(new StreamSource(schemaIs));
            return schema;
        }

        protected internal virtual XSModel GetGrammar(Uri schemaURL)
        {
            Stream schemaIs = TestResolve(schemaURL);
            SchemaFactory sf = SchemaFactory.NewInstance(XMLConstants.W3C_XML_SCHEMA_NS_URI);
            Schema schema = sf.NewSchema(new StreamSource(schemaIs));
            XSGrammarPoolContainer poolContainer = (XSGrammarPoolContainer) schema;
            XMLGrammarPool pool = poolContainer.GrammarPool;
            Grammar[] grammars = pool.RetrieveInitialGrammarSet(XMLGrammarDescriptionConstants.XML_SCHEMA);
            XSGrammar[] xsGrammars = new XSGrammar[grammars.Length];
            Array.Copy(grammars, 0, xsGrammars, 0, grammars.Length);
            return xsGrammars[0].ToXSModel(xsGrammars);
        }

        protected internal virtual XSModel GetGrammarXS11(Uri schemaURL)
        {
            Stream schemaIs = TestResolve(schemaURL);
            SchemaFactory sf = SchemaFactory.NewInstance("http://www.w3.org/2001/XMLSchema/v1.1");
            Schema schema = sf.NewSchema(new StreamSource(schemaIs));
            XSGrammarPoolContainer poolContainer = (XSGrammarPoolContainer) schema;
            XMLGrammarPool pool = poolContainer.GrammarPool;
            Grammar[] grammars = pool.RetrieveInitialGrammarSet(XMLGrammarDescriptionConstants.XML_SCHEMA);
            XSGrammar[] xsGrammars = new XSGrammar[grammars.Length];
            Array.Copy(grammars, 0, xsGrammars, 0, grammars.Length);
            return xsGrammars[0].ToXSModel(xsGrammars);
        }

        protected internal virtual DefaultDynamicContext SetupDynamicContext(XSModel schema)
        {
            DefaultDynamicContext dc = new DefaultDynamicContext(schema, domDoc);
            dynamicContext = dc;

            dc.Add_namespace("xs", "http://www.w3.org/2001/XMLSchema");
            dc.Add_namespace("xsd", "http://www.w3.org/2001/XMLSchema");
            dc.Add_namespace("fn", "http://www.w3.org/2005/xpath-functions");
            dc.Add_namespace("xml", "http://www.w3.org/XML/1998/namespace");

            dc.Add_function_library(new FnFunctionLibrary());
            dc.Add_function_library(new XSCtrLibrary());
            SetupVariables(dc);
            return dc;
        }

        protected internal virtual void AddXPathDefaultNamespace(string uri)
        {
            dynamicContext.Add_namespace(null, uri);
        }

        protected internal virtual XPath CompileXPath(DynamicContext dc, string xpath)
        {
            XPathParser xpp = new JFlexCupParser();
            XPath path = xpp.Parse(xpath);

            StaticChecker name_check = new StaticNameResolver(dc);
            name_check.Check(path);
            return path;
        }

        protected internal virtual XPath CompileXPath(DynamicContext dc, string xpath, bool isRootlessAccess)
        {
            XPathParser xpp = new JFlexCupParser();
            XPath path = null;
            if (isRootlessAccess) {
               path = xpp.Parse(xpath, isRootlessAccess);
            }
            else {
                path = xpp.Parse(xpath);
            }

            StaticChecker name_check = new StaticNameResolver(dc);
            name_check.Check(path);
            return path;
        }

        protected internal virtual string GetExpectedResult(string xqFile)
        {
            return GetExpectedResult(xqFile, true);
        }

        protected internal virtual string GetExpectedResultNoEscape(string xqFile)
        {
            return GetExpectedResult(xqFile, false);
        }

        protected internal virtual string GetExpectedResult(string xqFile, bool unescape)
        {
            string resultFile = xqFile;
            //
            if (resultFile.Length < 10) { // <9 enough? like XPST0001
                return resultFile;
            }
            string content = "";
            //
            Stream isrf;
            try {
                isrf = bundle.GetEntry(resultFile).OpenStream();
                // PORT: Java BufferedReader(new InputStreamReader(isrf, "UTF-8"))
                TextReader rfreader = new StreamReader(isrf, new System.Text.UTF8Encoding(false), false);
                // XXX:assume char buffer 2048 is long enough;1024 maybe enough
                // Exception: Axes085, NodeTest003/04/05,...
                int bufferLength = 2048;
                if ((resultFile.IndexOf("Axes085", StringComparison.Ordinal) != -1)
                        || (resultFile.IndexOf("NodeTest003", StringComparison.Ordinal) != -1)
                        || (resultFile.IndexOf("NodeTest004", StringComparison.Ordinal) != -1)
                        || (resultFile.IndexOf("NodeTest005", StringComparison.Ordinal) != -1)) {
                    bufferLength = 40000;
                } else if (resultFile.IndexOf("ForExpr013", StringComparison.Ordinal) != -1) {
                    bufferLength = 433500;
                } else if (resultFile.IndexOf("ForExpr016", StringComparison.Ordinal) != -1
                        || (resultFile.IndexOf("ReturnExpr011", StringComparison.Ordinal) != -1)
                        || (resultFile.IndexOf("sgml-queries-results-q1", StringComparison.Ordinal) != -1)
                        || (resultFile.IndexOf("sgml-queries-results-q2", StringComparison.Ordinal) != -1)) {
                    bufferLength = 10240;
                }
                char[] cbuf = new char[bufferLength];
                int nByte = rfreader.ReadBlock(cbuf, 0, cbuf.Length);
                AssertTrue(resultFile, nByte < bufferLength);// assert nice buffer
                // length

                content = new string(cbuf).JavaTrim();
                rfreader.Close();
                isrf.Close();

            } catch (IOException e) {
                throw new Exception("Can't load expected result from : " + xqFile, e);
            }
            if (unescape && content.Contains("&")) return ResolveCharacterReferences(content);
            return content;
        }

        public virtual string UnwrapResult(string expectedResult, string elemName)
        {
            return TrimSurrounding(expectedResult, "<"+ elemName + ">", "</" + elemName + ">");
        }

        protected internal virtual string GetExpectedResult(string resultFile, string elemName)
        {
            return UnwrapResult(GetExpectedResult(resultFile), elemName);
        }

        public virtual string ExtractXPathExpressionNoEscape(string xqFile, string inputFile)
        {
            return ExtractXPathExpression(xqFile, inputFile, false);
        }

        public virtual string ExtractXPathExpression(string xqFile, string inputFile)
        {
            return ExtractXPathExpression(xqFile, inputFile, true);
        }

        public virtual string ExtractXPathExpression(string xqFile, string inputFile, bool unescape)
        {
            // get the xpath2 expr from xq file, first
            char[] cbuf = new char[2048];//
            string content = null;
            string xpath2Expr = null;

            try {
                Uri entryUrl = bundle.GetEntry(xqFile);
                Stream isxq = TestResolve(entryUrl);
                if (dynamicContext.Base_uri().String_value() == null)
                    dynamicContext.Set_base_uri(entryUrl.ToString());
                // PORT: Java BufferedReader(new InputStreamReader(isxq, Charset.forName("UTF-8")))
                TextReader xqreader = new StreamReader(isxq, new System.Text.UTF8Encoding(false), false);
                int nByte = xqreader.ReadBlock(cbuf, 0, cbuf.Length);
                AssertTrue(xqFile, nByte < 2048);
                content = new string(cbuf).JavaTrim();
                //
                if (content.IndexOf(INPUT_CONTEXT, StringComparison.Ordinal) != -1
                        && content.IndexOf(INPUT_CONTEXT1, StringComparison.Ordinal) == -1
                        && content.IndexOf(INPUT_CONTEXT2, StringComparison.Ordinal) == -1) {
                    inputMap.Put(INPUT_CONTEXT, inputFile);
                } else if (content.IndexOf(INPUT_CONTEXT1, StringComparison.Ordinal) == -1) {
                    inputMap.Put(INPUT_CONTEXT1, inputFile);
                } else if (content.IndexOf(INPUT_CONTEXT2, StringComparison.Ordinal) != -1) {
                    inputMap.Put(INPUT_CONTEXT2, inputFile);
                }
                //
                if (content.IndexOf(DECLARE_NAMESPACE, StringComparison.Ordinal) != -1 || content.IndexOf(IMPORT_SCHEMA_NAMESPACE, StringComparison.Ordinal) != -1) {
                    SetupNamespace(content);
                }
                //
                AssertTrue(content.LastIndexOf(S_COMMENT2, StringComparison.Ordinal) != -1);// assert to get
                xpath2Expr = content.Substring(content.LastIndexOf(S_COMMENT2, StringComparison.Ordinal) + 2)
                        .JavaTrim();
                xqreader.Close();
                isxq.Close();
            } catch (IOException e) {
                throw new Exception("Can't extract XPath expression from XQuery file : " + xqFile, e);
            }
            if (unescape && xpath2Expr.Contains("&")) {
                return ResolveCharacterReferences(xpath2Expr);
            } else {
                return xpath2Expr;
            }
        }

        protected internal virtual string ExtractXPathExpression(string xqFile, string inputFile, string tagName)
        {
            return UnwrapQuery(ExtractXPathExpression(xqFile, inputFile), tagName);
        }

        protected internal virtual string UnwrapQuery(string xpath2Expr, string tag)
        {
            string str = "<" + tag + ">";
            string endStr = "</" + tag + ">";
            string withoutTag = TrimSurrounding(xpath2Expr, str, endStr);
            if (withoutTag != xpath2Expr) {
                // also trim off the braces { }
                xpath2Expr = TrimSurrounding(withoutTag, "{", "}");
            }
            return xpath2Expr;
        }

        protected internal virtual string TrimSurrounding(string xpath2Expr, string str, string endStr)
        {
            int indexOfStart = xpath2Expr.IndexOf(str, StringComparison.Ordinal);
            int indexOfEnd = xpath2Expr.IndexOf(endStr, StringComparison.Ordinal);
            if (indexOfStart >= 0 && indexOfEnd >= 0) {
                xpath2Expr = xpath2Expr.Substring(indexOfStart + str.Length, indexOfEnd - (indexOfStart + str.Length)).JavaTrim();
            }
            return xpath2Expr;
        }

        protected internal virtual void SetupNamespace(string content)
        {
            if (dynamicContext == null) return; // Can't set it up if nonexistent
            // PORT: java.util.regex is the engine's port of it (XPath2.Processor.Regex)
            LiquidTechnologies.XPath2.Processor.Regex.Pattern p = LiquidTechnologies.XPath2.Processor.Regex.Pattern.Compile(REGEX_DN);
            LiquidTechnologies.XPath2.Processor.Regex.Matcher m = p.Matcher(content);
            while (m.Find()) {
                AssertTrue(m.GroupCount() == 2);//
                dynamicContext.Add_namespace(m.Group(1), m.Group(2));
            }
        }

        protected internal virtual DynamicContext SetupVariables(DynamicContext dc)
        {
            dc.Add_variable(new QName("x"));
            dc.Add_variable(new QName("var"));

            if (domDoc != null) {
                AnyType docType = new DocType(domDoc);
                dc.Set_variable(new QName("input-context1"), docType);
                dc.Set_variable(new QName("input-context"), docType);
                if (domDoc2 == null) {
                    dc.Set_variable(new QName("input-context2"), docType);
                } else {
                    dc.Set_variable(new QName("input-context2"), (AnyType) new DocType(domDoc2));
                }
            }
            return dc;
        }

        protected internal virtual string BuildResultString(ResultSequence rs)
        {
            string actual = "";
            Iterator iterator = rs.Iterator();
            while (iterator.HasNext()) {
                AnyType anyType = (AnyType) iterator.Next();

                actual = actual + anyType.String_value() + " ";
            }

            return actual.JavaTrim();
        }

        protected internal virtual string BuildXMLResultString(ResultSequence rs)
        {
            DOMImplementationLS domLS = (DOMImplementationLS) domDoc.Implementation.GetFeature("LS", "3.0");
            LSOutput outputText = domLS.CreateLSOutput();
            LSSerializer serializer = domLS.CreateLSSerializer();
            // PORT: Java ByteArrayOutputStream
            MemoryStream outputStream = new MemoryStream();
            outputText.ByteStream = outputStream;

            string actual = "";
            Iterator iterator = rs.Iterator();
            bool queueSpace = false;
            while (iterator.HasNext()) {
                AnyType aat = (AnyType) iterator.Next();
                if (aat is NodeType) {
                    NodeType nodeType = (NodeType) aat;
                    Node node = nodeType.Node_value();
                    serializer.Write(node, outputText);
                    queueSpace = false;
                } else {
                    if (queueSpace) outputText.ByteStream.WriteByte(32);
                    byte[] bytes = System.Text.Encoding.UTF8.GetBytes(aat.String_value());
                    outputText.ByteStream.Write(bytes, 0, bytes.Length);
                    queueSpace = true;
                }
            }

            actual = System.Text.Encoding.UTF8.GetString(outputStream.ToArray());
            actual = actual.Replace("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", "");
            actual = actual.Replace("<?xml version=\"1.0\" encoding=\"ISO-8859-1\"?>", "");
            outputStream.Close();
            return actual.JavaTrim();
        }

        protected internal virtual string FormatResultString(string resultFile)
        {
            DOMLoader domloader = new XercesLoader(null);
            domloader.Set_validating(false);
            Stream @is = bundle.GetEntry(resultFile).OpenStream();
            Document resultDoc = domloader.Load(@is);

            DOMImplementationLS domLS = (DOMImplementationLS) resultDoc.Implementation.GetFeature("LS", "3.0");
            LSSerializer serializer = domLS.CreateLSSerializer();

            string actual = serializer.WriteToString(resultDoc.DocumentElement);

            actual = actual.Replace("<?xml version=\"1.0\" encoding=\"UTF-16\"?>", "");
            return actual.JavaTrim();
        }

        protected internal virtual string RemoveIrrelevantNamespaces(string expectedResult)
        {
            expectedResult = expectedResult.ReplaceAll(" xmlns:xml=\"http://www.w3.org/XML/1998/namespace\"", "");
            expectedResult = expectedResult.ReplaceAll(" xmlns:foo=\"http://www.example.com/foo\"", "");
            expectedResult = expectedResult.ReplaceAll(" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"", "");
            return expectedResult;
        }

        protected internal virtual string ResolveCharacterReferences(string xpath)
        {
            string docText = "<doc>" + xpath + "</doc>";
            Stream @is;
            try {
                // PORT: Java ByteArrayInputStream(docText.getBytes("UTF-8"))
                @is = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(docText));
                DOMLoader domloader = new XercesLoader();
                domloader.Set_validating(false);
                Document temp = domloader.Load(@is);
                return temp.DocumentElement.FirstChild.TextContent;
            } catch (ArgumentException e) {
                throw new Exception(e.GetType().FullName + ": " + e.Message, e);
            } catch (DOMLoaderException e) {
                throw new Exception(e.GetType().FullName + ": " + e.Message, e);
            }
        }

        protected internal virtual void AddUserDefinedSimpleTypes(XSModel schema, DynamicContext dc)
        {
            XSNamedMap xstypes = schema.GetComponents(XSConstants.TYPE_DEFINITION);
            if (xstypes.Length == 0) {
                return;
            }

            dc.Add_namespace("myType", "http://www.w3.org/XQueryTest/userDefinedTypes");
            UserDefinedCtrLibrary udl = new UserDefinedCtrLibrary("http://www.w3.org/XQueryTest/userDefinedTypes");

            for (int i = 0; i < xstypes.Length; i++) {
                XSObject xsobject = xstypes.Item(i);
                if ("http://www.w3.org/XQueryTest/userDefinedTypes".Equals(xsobject.Namespace, StringComparison.Ordinal)) {
                    if (xsobject is XSSimpleTypeDefinition) {
                        if (((XSSimpleTypeDefinition) xsobject).Numeric) {
                            if (xsobject.Name.Equals("floatBased", StringComparison.Ordinal) || xsobject.Name.Equals("shoesize", StringComparison.Ordinal)) {
                                XercesFloatUserDefined fudt = new XercesFloatUserDefined(xsobject);
                                udl.Add_type(fudt);

                            } else {
                                XercesIntegerUserDefined iudt = new XercesIntegerUserDefined(xsobject);
                                udl.Add_type(iudt);
                            }
                        }  else {
                            if (xsobject.Name.Equals("QNameBased", StringComparison.Ordinal)) {
                                XercesQNameUserDefined qudt = new XercesQNameUserDefined(xsobject);
                                udl.Add_type(qudt);
                            } else {
                              XercesUserDefined udt = new XercesUserDefined(xsobject);
                              udl.Add_type(udt);
                            }
                        }
                    }
                }
            }

            dc.Add_function_library(udl);
        }

        protected internal virtual void AssertXPathTrue(string xpath, DynamicContext dc, Document domDoc)
        {
            XSBoolean result = EvaluateSimpleXPath<XSBoolean>(xpath, dc, domDoc, typeof(XSBoolean));
            AssertEquals(true, result.Value());
        }

        protected internal virtual void AssertXPathFalse(string xpath, DynamicContext dc, Document domDoc)
        {
            XSBoolean result = EvaluateSimpleXPath<XSBoolean>(xpath, dc, domDoc, typeof(XSBoolean));
            AssertEquals(false, result.Value());
        }

        protected internal virtual T EvaluateSimpleXPath<T>(string xpath, DynamicContext dc, Document doc, Type resultClass)
            where T : AnyType
        {
            XPath path;
            try {
                path = CompileXPath(dc, xpath);
            }
            catch (XPathParserException e) {
                throw new Exception("XPath parse: " + e.Message, e);
            }
            catch (StaticError e) {
                throw new Exception("Static error: " + e.Message, e);
            }

            Evaluator eval = new DefaultEvaluator(dc, doc);
            ResultSequence rs;
            try {
                rs = eval.Evaluate(path);
            }
            catch (DynamicError e) {
                throw new Exception("Evaluation error: " + e.Message, e);
            }
            AssertEquals("Expected single result from \'" + xpath + "\'", 1, rs.Size());

            AnyType result = rs.First();
            AssertTrue("Exected XPath result instanceof class " + resultClass.Name + " from \'" + xpath + "\', got " + result.GetType(), resultClass.IsInstance(result));

            return (T)result;
        }

        // PORT: Java anonymous EntityResolver2 in makeTestResolver.
        private sealed class TestResolver : EntityResolver2
        {
            private readonly AbstractPsychoPathTest outer;

            internal TestResolver(AbstractPsychoPathTest outer)
            {
                this.outer = outer;
            }

            public InputSource ResolveEntity(string publicId, string systemId)
            {
                if (systemId.StartsWith("http://", StringComparison.Ordinal)) {
                    Uri u;
                    try {
                        u = JavaUrl.NewUrl(systemId);
                        return new InputSource(outer.TestResolve(u));
                    } catch (MalformedURLException e) {
                        throw new Exception(e.GetType().FullName + ": " + e.Message, e);
                    } catch (IOException e) {
                        throw new Exception(e.GetType().FullName + ": " + e.Message, e);
                    }
                }
                return new InputSource(systemId);
            }

            public InputSource GetExternalSubset(string publicId, string systemId)
            {
                return ResolveEntity(publicId, systemId);
            }

            public InputSource ResolveEntity(string name,
                    string publicId,
                    string baseURI,
                    string systemId)
            {
                return ResolveEntity(publicId, systemId);
            }
        }
    }
}
