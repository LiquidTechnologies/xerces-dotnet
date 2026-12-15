/*******************************************************************************
 * Copyright (c) 2009-2010 Standards for Technology in Automotive Retail and others.
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * which accompanies this distribution, and is available at
 * http://www.eclipse.org/legal/epl-v10.html
 * 
 * Contributors:
 *     David Carver (STAR) - initial API and implementation
 *     Mukul Gandhi - bug 273719 - improvements to fn:string-length function
 *     Mukul Gandhi - bug 273795 - improvements to fn:substring function
 *     Mukul Gandhi - bug 274471 - improvements to fn:string function
 *     Mukul Gandhi - bug 274725 - improvements to fn:base-uri function
 *     Mukul Gandhi - bug 274731 - improvements to fn:document-uri function
 *     Mukul Gandhi - bug 274784 - improvements to xs:boolean data type
 *     Mukul Gandhi - bug 274805 - improvements to xs:integer data type
 *     Mukul Gandhi - bug 274952 - implements xs:long data type
 *     Mukul Gandhi - bug 277599 - implements xs:nonPositiveInteger data type
 *     Mukul Gandhi - bug 277602 - implements xs:negativeInteger data type
 *     Mukul Gandhi - bug 277599 - implements xs:nonPositiveInteger data type
 *     Mukul Gandhi - bug 277608   implements xs:short data type
 *                    bug 277609   implements xs:nonNegativeInteger data type
 *                    bug 277629   implements xs:unsignedLong data type
 *                    bug 277632   implements xs:positiveInteger data type
 *                    bug 277639   implements xs:byte data type
 *                    bug 277642   implements xs:unsignedInt data type
 *                    bug 277645   implements xs:unsignedShort data type
 *                    bug 277650   implements xs:unsignedByte data type
 *                    bug 279373   improvements to multiply operation on xs:yearMonthDuration
 *                                 data type.
 *                    bug 279376   improvements to xs:yearMonthDuration division operation
 *                    bug 281046   implementation of xs:base64Binary data type                                
 *  Jesper S Moller - bug 286061   correct handling of quoted string 
 *  Jesper S Moller - bug 280555 - Add pluggable collation support
 *  Jesper S Moller - bug 297958   Fix fn:nilled for elements
 *  Mukul Gandhi    - bug 298519   improvements to fn:number implementation, catering
 *                                 to node arguments.
 *  Mukul Gandhi    - bug 301539   fix for "context undefined" bug in case of zero
 *                                 arity of fn:name function.
 *  Mukul Gandhi    - bug 309585   implementation of xs:normalizedString data type                             
 * Jesper S Moller  - bug 311480 - fix problem with name matching on keywords 
 * Jesper S Moller  - bug 312191 - instance of test fails with partial matches
 *  Mukul Gandhi    - bug 318313 - improvements to computation of typed values of nodes,
 *                                 when validated by XML Schema primitive types
 *  Mukul Gandhi    - bug 323900 - improving computing the typed value of element &
 *                                 attribute nodes, where the schema type of nodes
 *                                 are simple, with varieties 'list' and 'union'.
 *  Mukul Gandhi    - bug 325262 - providing ability to store an XPath2 sequence into
 *                                 an user-defined variable.
 *  Mukul Gandhi    - bug 334478   implementation of xs:token data type
 *  Mukul Gandhi    - bug 334842 - improving support for the data types Name, NCName, ENTITY, 
 *                                 ID, IDREF and NMTOKEN.
 *  Mukul Gandhi    - bug 338494 - prohibiting xpath expressions starting with / or // to be parsed.
 *  Mukul Gandhi    - bug 338999 - improving compliance of function 'fn:subsequence'. implementing full arity support.
 *  Mukul Gandhi    - bug 339025 - fixes to fn:distinct-values function. ability to find distinct values on node items.
 *  Mukul Gandhi    - bug 341862 - improvements to computation of typed value of xs:boolean nodes.
 *  Mukul Gandhi    - bug 343224 - allow user defined simpleType definitions to be available in in-scope schema types 
 *  Mukul Gandhi    - bug 353373 - "preceding" & "following" axes behavior is erroneous
 *  Mukul Gandhi	- bug 360306 - improvements to "resolve-QName" function and xs:QName type implementation
 *  Mukul Gandhi	               added a test case for improvements to "eq" function for anyURI                
 *******************************************************************************/
// Ported to C# by Liquid Technologies from the Eclipse PsychoPath XPath 2.0 processor
// (org/eclipse/wst/xml/xpath2/processor/test/TestBugs.java, xercesj/xpath20 commit be006f92).

using System;
using System.Numerics;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.XPath2.Tests.Osgi;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.XPath2.Tests.Processor
{
    public class TestBugs : AbstractPsychoPathTest
    {
        private const string URN_X_ECLIPSE_XPATH20_FUNKY_COLLATOR = "urn:x-eclipse:xpath20:funky-collator";

        private new Bundle bundle;

        protected internal override void SetUp()
        {
            // TODO Auto-generated method stub
            base.SetUp();
            bundle = Platform
                    .GetBundle("org.eclipse.wst.xml.xpath2.processor.tests");
        }

        public virtual void TestNamesWhichAreKeywords()
        {
            // Bug 273719
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug311480.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // String xpath = "($input-context/atomic:root/atomic:integer) union ($input-context/atomic:root/atomic:integer)";
            string xpath = "(/element/eq eq 'eq') or //child::xs:*";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestStringLengthWithElementArg()
        {
            // Bug 273719
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug273719.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "string-length(x) > 2";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestBug273795Arity2()
        {
            // Bug 273795
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug273795.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // test with arity 2
            string xpath = "substring(x, 3) = 'happy'";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestBug273795Arity3()
        {
            // Bug 273795
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug273795.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // test with arity 3
            string xpath = "substring(x, 3, 4) = 'happ'";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestStringFunctionBug274471()
        {
            // Bug 274471
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug274471.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "x/string() = 'unhappy'";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestStringLengthFunctionBug274471()
        {
            // Bug 274471. string-length() with arity 0
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug274471.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "x/string-length() = 7";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestNormalizeSpaceFunctionBug274471()
        {
            // Bug 274471. normalize-space() with arity 0
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug274471.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "x/normalize-space() = 'unhappy'";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestAnyUriEqualityBug()
        {
            // Bug 274719
            // reusing the XML document from another bug
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug274471.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "xs:anyURI('abc') eq xs:anyURI('abc')";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestBaseUriBug()
        {
            // Bug 274725

            // DocumentBuilderFactory dbf = DocumentBuilderFactory.newInstance();
            // DocumentBuilder docBuilder = dbf.newDocumentBuilder();
            LoadDOMDocument(JavaUrl.NewUrl("http://resolved-locally/xml/note.xml"));

            // for testing this bug, we read the XML document from the web.
            // this ensures, that base-uri property of DOM is not null.
            // domDoc = docBuilder.parse("http://resolved-locally/xml/note.xml");

            // we pass XSModel as null for this test case. Otherwise, we would
            // get an exception.
            DynamicContext dc = SetupDynamicContext(null);

            string xpath = "base-uri(note) eq xs:anyURI('http://resolved-locally/xml/note.xml')";

            // please note: The below XPath would also work, with base-uri using
            // arity 0.
            // String xpath =
            // "note/base-uri() eq xs:anyURI('http://resolved-locally/xml/note.xml')";

            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestDocumentUriBug()
        {
            // Bug 274731
            DocumentBuilderFactory dbf = DocumentBuilderFactory.NewInstance();
            DocumentBuilder docBuilder = dbf.NewDocumentBuilder();

            InputSource inputSource = GetTestSource("http://resolved-locally/xml/note.xml");
            domDoc = docBuilder.Parse(inputSource);

            DynamicContext dc = SetupDynamicContext(null);

            string xpath = "document-uri(/) eq xs:anyURI('http://resolved-locally/xml/note.xml')";

            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = "false";

            if (result != null) {
                actual = result.String_value();
            }

            AssertEquals("true", actual);
        }

        public virtual void TestBooleanTypeBug()
        {
            // Bug 274784
            // reusing the XML document from another bug
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug273719.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "xs:boolean('1') eq xs:boolean('true')";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestDateConstructorBug()
        {
            // Bug 274792
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug274792.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "xs:date(x) eq xs:date('2009-01-01')";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestIntegerDataTypeBug()
        {
            // Bug 274805
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug274805.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "xs:integer(x) gt 100";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestLongDataType()
        {
            // Bug 274952
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // long min value is -9223372036854775808
            // and max value can be 9223372036854775807
            string xpath = "xs:long('9223372036854775807') gt 0";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestIntDataType()
        {
            // Bug 275105
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // int min value is -2147483648
            // and max value can be 2147483647
            string xpath = "xs:int('2147483647') gt 0";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestSchemaAwarenessForAttributes()
        {
            // Bug 276134
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug276134.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug276134.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "person/@dob eq xs:date('2006-12-10')";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestSchemaAwarenessForElements()
        {
            // Bug 276134
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug276134_2.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug276134_2.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "person/dob eq xs:date('2006-12-10')";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestNilled()
        {
            // This is a terrible shortcoming in the test suite, I'd say
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bugNilled.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bugNilled.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            AssertTrue(EvaluateBoolean(dc, "empty( nilled( / ) )"));
            AssertTrue(EvaluateBoolean(dc, "empty( nilled( /root/@attr1 ) )"));
            AssertTrue(EvaluateBoolean(dc, "empty( nilled( /root/element1/text() ) )"));

            AssertFalse(EvaluateBoolean(dc, "nilled(/root/element1)"));
            AssertTrue(EvaluateBoolean(dc, "nilled(/root/element2)"));
            AssertFalse(EvaluateBoolean(dc, "nilled(/root/element3)"));
            AssertFalse(EvaluateBoolean(dc, "nilled(/root/element4)"));
        }

        // I can't stand to see so much duplicated code!!!
        private bool EvaluateBoolean(DynamicContext dc, string xpath)
        {
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            return result.Value();
        }

        public virtual void TestXSNonPositiveInteger()
        {
            // Bug 277599
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");

            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // min value of xs:nonPositiveInteger is -INF
            // max value is 0
            string xpath = "xs:nonPositiveInteger('0') eq 0";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXSNegativeInteger()
        {
            // Bug 277602
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");

            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // min value of xs:negativeInteger is -INF
            // max value is -1
            string xpath = "xs:negativeInteger('-1') eq -1";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXSShort()
        {
            // Bug 277608
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");

            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // min value of xs:short is -32768
            // max value of xs:short is 32767
            string xpath = "xs:short('-32768') eq -32768";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXSNonNegativeInteger()
        {
            // Bug 277609
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");

            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // min value of xs:nonNegativeInteger is 0
            // max value of xs:nonNegativeInteger is INF
            string xpath = "xs:nonNegativeInteger('0') eq 0";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXSUnsignedLong()
        {
            // Bug 277629
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");

            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // min value of xs:unsignedLong is 0
            // max value of xs:unsignedLong is 18446744073709551615
            string xpath = "xs:unsignedLong('0') eq 0";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXSPositiveInteger()
        {
            // Bug 277632
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");

            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // min value of xs:positiveInteger is 1
            // max value of xs:positiveInteger is INF
            string xpath = "xs:positiveInteger('1') eq 1";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXSByte()
        {
            // Bug 277639
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");

            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // min value of xs:byte is -128
            // max value of xs:byte is 127
            string xpath = "xs:byte('-128') eq -128";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXSUnsignedInt()
        {
            // Bug 277642
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");

            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // min value of xs:unsignedInt is 0
            // max value of xs:unsignedInt is 4294967295
            string xpath = "xs:unsignedInt('4294967295') eq xs:unsignedInt('4294967295')";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXSUnsignedShort()
        {
            // Bug 277645
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // min value of xs:unsignedShort is 0
            // max value of xs:unsignedShort is 65535
            string xpath = "xs:unsignedShort('65535') eq 65535";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXSYearMonthDurationMultiply()
        {
            // Bug 279373
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "xs:yearMonthDuration('P2Y11M') * 2.3";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSDuration result = (XSDuration) rs.First();

            string actual = result.String_value();

            AssertEquals("P6Y9M", actual);
        }

        public virtual void TestXSYearMonthDurationDivide1()
        {
            // Bug 279376
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "xs:yearMonthDuration('P2Y11M') div 1.5";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSDuration result = (XSDuration) rs.First();

            string actual = result.String_value();

            AssertEquals("P1Y11M", actual);
        }

        public virtual void TestXSYearMonthDurationDivide2()
        {
            // Bug 279376
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "xs:yearMonthDuration('P3Y4M') div xs:yearMonthDuration('-P1Y4M')";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSDecimal result = (XSDecimal) rs.First();

            string actual = result.String_value();

            AssertEquals("-2.5", actual);
        }

        public virtual void TestXSDayTimeDurationMultiply()
        {
            // Bug 279377
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "xs:dayTimeDuration('PT2H10M') * 2.1";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSDuration result = (XSDuration) rs.First();

            string actual = result.String_value();

            AssertEquals("PT4H33M", actual);
        }

        public virtual void TestXSDayTimeDurationDivide()
        {
            // Bug 279377
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "xs:dayTimeDuration('P1DT2H30M10.5S') div 1.5";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSDuration result = (XSDuration) rs.First();

            string actual = result.String_value();

            AssertEquals("PT17H40M7S", actual);
        }

        public virtual void TestNegativeZeroDouble()
        {
            // Bug 279406
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "-(xs:double('0'))";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSDouble result = (XSDouble) rs.First();

            string actual = result.String_value();

            AssertEquals("-0", actual);
        }

        public virtual void TestNegativeZeroFloat()
        {
            // Bug 279406
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "-(xs:float('0'))";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSFloat result = (XSFloat) rs.First();

            string actual = result.String_value();

            AssertEquals("-0", actual);
        }

        public virtual void TestXSUnsignedByte()
        {
            // Bug 277650
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // min value of xs:unsignedByte is 0
            // max value of xs:unsignedByte is 255
            string xpath = "xs:unsignedByte('255') eq 255";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXSBase64Binary()
        {
            // Bug 281046
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "xs:base64Binary('cmxjZ3R4c3JidnllcmVuZG91aWpsbXV5Z2NhamxpcmJkaWFhbmFob2VsYXVwZmJ1Z2dmanl2eHlzYmhheXFtZXR0anV2dG1q') eq xs:base64Binary('cmxjZ3R4c3JidnllcmVuZG91aWpsbXV5Z2NhamxpcmJkaWFhbmFob2VsYXVwZmJ1Z2dmanl2eHlzYmhheXFtZXR0anV2dG1q')";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXSHexBinary()
        {
            // Bug 281054
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "xs:hexBinary('767479716c6a647663') eq xs:hexBinary('767479716c6a647663')";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestElementTypedValue()
        {
            // test for fix in ElementType.java, involving incorrectly computing
            // typed value of element node, in case of validating element node,
            // with a user defined simple XSD type.
            Uri fileURL = bundle.GetEntry("/bugTestFiles/elementTypedValueBug.xml");
            Uri schemaURL = bundle
                    .GetEntry("/bugTestFiles/elementTypedValueBug.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/Transportation/mode eq 'air'";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestBug286061_quoted_string_literals_no_normalize()
        {

            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "'\"\"'"; // the expression '""' contains no escapes

            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            string resultValue = rs.First().String_value();

            AssertEquals("\"\"", resultValue);
        }

        public virtual void TestBug286061_quoted_string_literals()
        {

            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "concat(  'Don''t try this' ,  \" at \"\"home\"\",\"  ,  ' she said'  )";

            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            string resultValue = rs.First().String_value();

            AssertEquals("Don't try this at \"home\", she said", resultValue);
        }

        public virtual void TestBug280555_collations()
        {
            // Setup context
            DefaultDynamicContext dc = SetupDynamicContext(null);
            dc.Set_collation_provider(CreateLengthCollatorProvider());
            Evaluator eval = new DefaultEvaluator(dc, domDoc);

            // Parse expression
            XPath path = CompileXPath(dc, " 'abc' < 'de' ");

            // Evaluate once
            XSBoolean bval = (XSBoolean) eval.Evaluate(path).First();
            AssertTrue("'abc' < 'def' for normal collations", bval.Value());

            // Evaluate again with the funny collator
            dc.Set_default_collation(URN_X_ECLIPSE_XPATH20_FUNKY_COLLATOR);
            XSBoolean bval2 = (XSBoolean) eval.Evaluate(path).First();
            AssertFalse("'abc' < 'def' for normal collations", bval2.Value());
        }

        public virtual void TestXPathDefaultNamespace()
        {
            // Test for the fix, for xpathDefaultNamespace
            Uri fileURL = bundle
                    .GetEntry("/bugTestFiles/xpathDefNamespaceTest.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            // set up XPath default namespace in Dynamic Context
            DynamicContext dc = SetupDynamicContext(schema);
            AddXPathDefaultNamespace("http://xyz");

            string xpath = "X/message = 'hello'";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXPathInstanceOf1()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/elementTypedValueBug.xml");
            Uri schemaURL = bundle
                    .GetEntry("/bugTestFiles/elementTypedValueBug.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/Transportation/mode instance of element()";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXPathInstanceOf2()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/elementTypedValueBug.xml");
            Uri schemaURL = bundle
                    .GetEntry("/bugTestFiles/elementTypedValueBug.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/Transportation/mode instance of element(mode)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXPathInstanceOf3()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/elementTypedValueBug.xml");
            Uri schemaURL = bundle
                    .GetEntry("/bugTestFiles/elementTypedValueBug.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/Transportation/mode instance of element(mode, modeType)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXPathInstanceOf4()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/elementTypedValueBug.xml");
            Uri schemaURL = bundle
                    .GetEntry("/bugTestFiles/elementTypedValueBug.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/Transportation/mode instance of element(mode, abc)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("false", actual);
        }

        public virtual void TestXPathInstanceOf5()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/x instance of element(x, x_Type)*";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXPathInstanceOf5_2()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "(/Example/x, /Example) instance of element(x, x_Type)+";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            AssertEquals(false, result.Value());
        }

        public virtual void TestXPathInstanceOf5_3()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "(/Example/x, /Example/x) instance of element(x, x_Type)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            AssertFalse(result.Value());
        }

        public virtual void TestXPathInstanceOf5_4()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "(/Example/x, /Example/x) instance of element(x, x_Type)+";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            AssertTrue(result.Value());
        }

        public virtual void TestXPathInstanceOf5_5()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            AssertXPathFalse("/Example/x instance of x_Type+", dc, domDoc);
            AssertXPathTrue("/Example/x instance of element(*, x_Type)+", dc, domDoc);
            AssertXPathTrue("/Example/x instance of element(x, x_Type)+", dc, domDoc);
            AssertXPathTrue("not (/Example/x instance of element(z, x_Type)+)", dc, domDoc);
            AssertXPathFalse("/Example/x[2]/@mesg instance of mesg_Type", dc, domDoc);
            AssertXPathTrue("/Example/x[2]/@mesg instance of attribute(mesg, mesg_Type)", dc, domDoc);
            AssertXPathTrue("not (/Example/x[2]/@mesg instance of attribute(cesc, mesg_Type))", dc, domDoc);
        }

        public virtual void TestXPathInstanceOf6()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/x instance of element(*, x_Type)*";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXPathInstanceOf7()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/x instance of element(x, x_Type)+";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXPathNotInstanceOf()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "/Example/x[1] instance of element(*, x_Type) and not (/Example/x[1] instance of element(*, y_Type))";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXPathInstanceNonExistantElement()
        {
            // Bug 298267
            Uri fileURL = bundle.GetEntry("/bugTestFiles/elementTypedValueBug.xml");
            Uri schemaURL = bundle
                    .GetEntry("/bugTestFiles/elementTypedValueBug.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/Transportation/mode instance of element(x)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("false", actual);
        }

        public virtual void TestFnNumber_Evaluation1()
        {
            // Bug 298519
            Uri fileURL = bundle.GetEntry("/bugTestFiles/fnNumberBug.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/fnNumberBug.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "number(Example/x) ge 18";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestFnNumber_Evaluation2()
        {
            // Bug 298519
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "number(xs:unsignedByte('20')) ge 18";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestAttrNode_Test1()
        {
            // Bug 298535
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/x[1]/@mesg instance of attribute()";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestAttrNode_Test2()
        {
            // Bug 298535
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/x[1]/@mesg instance of attribute(xx)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("false", actual);
        }

        public virtual void TestAttrNode_Test3()
        {
            // Bug 298535
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/x[1]/@mesg instance of attribute(*, mesg_Type)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestAttrNode_Test4()
        {
            // Bug 298535
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/x[1]/@mesg instance of attribute(*, abc)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("false", actual);
        }

        public virtual void TestAttrNode_Test5()
        {
            // Bug 298535
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/x[1]/@mesg instance of attribute(mesg, mesg_Type)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestAttrNode_Test6()
        {
            // Bug 298535
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/x[1]/@mesg instance of attribute(mesg, abc)";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("false", actual);
        }

        public virtual void TestAttrNode_Test7()
        {
            // Bug 298535
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/x/@mesg instance of attribute(mesg, mesg_Type)*";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestFnNameContextUndefined()
        {
            // Bug 301539
            Uri fileURL = bundle.GetEntry("/bugTestFiles/attrNodeTest.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "Example/*[1]/name() eq 'x'";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestXSNormalizedString()
        {
            // Bug 309585
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "xs:normalizedString('abcs\t') eq xs:normalizedString('abcs')";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);

            bool testSuccess = false;
            try {
              ResultSequence rs = eval.Evaluate(path);
            }
            catch (DynamicError) {
              // a 'DynamicError' exception indicates, that this test is a success
              testSuccess = true;
            }

            AssertTrue(testSuccess);
        }

        public virtual void TestParseElementKeywordsAsNodes()
        {
            // Bug 311480
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "/element/attribute";
            XPath path = CompileXPath(dc, xpath);
        }

        public virtual void TestTypedValueEnhancement_primitiveTypes()
        {
            // Bug 318313
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug318313.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug318313.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "X gt 99";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestTypedValueEnhancement_Bug323900_1()
        {
            // Bug 323900
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug323900_1.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug323900_1.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "data(X) instance of xs:integer+";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestTypedValueEnhancement_Bug323900_2()
        {
            // Bug 323900
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug323900_2.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug323900_2.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            // 1st test
            string xpath = "data(X) instance of xs:integer+";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("false", actual);
        }

        public virtual void TestTypedValueEnhancement_Bug323900_3()
        {
            // Bug 323900
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug323900_2.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug323900_2.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);
            string xpath = "data(X)";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            bool result1 = ((XSInteger) rs.Get(0)).Eq(new XSInteger(new BigInteger(1)), dc);
            bool result2 = ((XSInteger) rs.Get(1)).Eq(new XSInteger(new BigInteger(2)), dc);
            bool result3 = ((XSString) rs.Get(2)).Eq(new XSString("3.3"), dc);

            AssertEquals(true, result1 && result2 && result3);
        }

        public virtual void TestTypedValueEnhancement_Bug323900_4()
        {
            // Bug 323900
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug323900_3.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug323900_3.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);
            string xpath = "data(X)";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSString result = (XSString) rs.Get(0);
            AssertEquals("3.3", result.String_value());
        }

        public virtual void TestTypedValueEnhancement_Bug323900_5()
        {
            // Bug 323900
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug323900_4.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug323900_3.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);
            string xpath = "data(X)";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSInteger result = (XSInteger) rs.Get(0);
            AssertEquals("10", result.String_value());
        }

        public virtual void TestTypedValueEnhancement_BugUsingSeqIntoVariable_1()
        {
            // Bug 325262
            DynamicContext dc = SetupDynamicContext(null);

            ResultSequence rs = ResultSequenceFactory.Create_new();
            dc.Set_variable(new QName("value"), rs);

            string xpath = "deep-equal($value,())";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rsRes = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rsRes.Get(0);
            AssertEquals("true", result.String_value());
        }

        public virtual void TestTypedValueEnhancement_BugUsingSeqIntoVariable_2()
        {
            // Bug 325262
            DynamicContext dc = SetupDynamicContext(null);

            ResultSequence rs = ResultSequenceFactory.Create_new();
            rs.Add(new XSInteger(new BigInteger(2)));
            rs.Add(new XSInteger(new BigInteger(4)));
            rs.Add(new XSInteger(new BigInteger(6)));
            dc.Set_variable(new QName("value"), rs);

            // test a
            string xpath = "$value instance of xs:integer+";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rsRes = eval.Evaluate(path);
            XSBoolean result = (XSBoolean) rsRes.Get(0);
            AssertEquals("true", result.String_value());

            // test b
            xpath = "deep-equal($value, (2, 4, 6))";
            path = CompileXPath(dc, xpath);
            eval = new DefaultEvaluator(dc, domDoc);
            rsRes = eval.Evaluate(path);
            result = (XSBoolean) rsRes.Get(0);
            AssertEquals("true", result.String_value());
        }

        public virtual void TestTypedValueEnhancement_BugUsingSeqIntoVariable_3()
        {
            // Bug 325262
            DynamicContext dc = SetupDynamicContext(null);

            ResultSequence rs = ResultSequenceFactory.Create_new();
            rs.Add(new XSInteger(new BigInteger(2)));
            rs.Add(new XSInteger(new BigInteger(4)));
            rs.Add(new XSInteger(new BigInteger(6)));
            dc.Set_variable(new QName("value"), rs);

            string xpath = "count(data($value)) = 3";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rsRes = eval.Evaluate(path);
            XSBoolean result = (XSBoolean) rsRes.Get(0);
            AssertEquals("true", result.String_value());
        }

        public virtual void TestXSToken()
        {
            // Bug 334478
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // the strings in below are not valid tokens (they contain 2 consecutive spaces)
            string xpath = "xs:token('abcs  abcde') eq xs:token('abcs  abcde')";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);

            bool testSuccess = false;
            try {
               ResultSequence rs = eval.Evaluate(path);
            }
            catch (DynamicError) {
               // a 'DynamicError' exception indicates, that this test is a success
               testSuccess = true;
            }

            AssertTrue(testSuccess);
        }

        public virtual void TestBug334842()
        {
            // Bug 334842
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // test a)
            string xpath = "xs:Name('x:abc') eq xs:Name('x:abc')";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rsRes = eval.Evaluate(path);
            XSBoolean result = (XSBoolean) rsRes.Get(0);
            AssertEquals("true", result.String_value());

            // test b)
            xpath = "xs:NCName('x:abc') eq xs:NCName('x:abc')";
            path = CompileXPath(dc, xpath);
            try {
               rsRes = eval.Evaluate(path);
               AssertTrue(false);
            }
            catch (DynamicError) {
               // a 'DynamicError' exception indicates, that this test is a success
               AssertTrue(true);
            }

            // test c)
            xpath = "xs:NCName('abc') eq xs:NCName('abc')";
            path = CompileXPath(dc, xpath);
            rsRes = eval.Evaluate(path);
            result = (XSBoolean) rsRes.Get(0);
            AssertEquals("true", result.String_value());

            // test d)
            xpath = "xs:ID('x:abc') eq xs:ID('x:abc')";
            path = CompileXPath(dc, xpath);
            try {
               rsRes = eval.Evaluate(path);
               AssertTrue(false);
            }
            catch (DynamicError) {
               // a 'DynamicError' exception indicates, that this test is a success
               AssertTrue(true);
            }

            // test e)
            xpath = "xs:ID('abc') eq xs:ID('abc')";
            path = CompileXPath(dc, xpath);
            rsRes = eval.Evaluate(path);
            result = (XSBoolean) rsRes.Get(0);
            AssertEquals("true", result.String_value());
        }

        public virtual void TestDefNamespaceOnbuiltInTypes()
        {
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            // set up XPath default namespace in Dynamic Context
            DynamicContext dc = SetupDynamicContext(schema);
            dc.Set_variable(new QName("value"), new XSString("2.5"));
            AddXPathDefaultNamespace("http://www.w3.org/2001/XMLSchema");

            string xpath = "$value castable as double";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, (Document)null);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();

            string actual = result.String_value();

            AssertEquals("true", actual);
        }

        public virtual void TestExprParsingBeginnigWithRootNode_bug338494()
        {
            // Bug 338494
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // test a)
            string xpath = "/x";
            XPath path = null;
            try {
                path = CompileXPath(dc, xpath, true);
                // test fails
                AssertTrue(false);
            }
            catch(XPathParserException ex) {
                if ("Expression starts with / or //".Equals(ex.Message, StringComparison.Ordinal)) {
                    // test passes
                    AssertTrue(true);
                }
            }

            // test b)
            xpath = "//x";
            try {
                path = CompileXPath(dc, xpath, true);
                // test fails
                AssertTrue(false);
            }
            catch(XPathParserException ex) {
                if ("Expression starts with / or //".Equals(ex.Message, StringComparison.Ordinal)) {
                    // test passes
                    AssertTrue(true);
                }
            }

            // test c)
            xpath = "/";
            try {
                path = CompileXPath(dc, xpath, true);
                // test fails
                AssertTrue(false);
            }
            catch(XPathParserException ex) {
                if ("Expression starts with / or //".Equals(ex.Message, StringComparison.Ordinal)) {
                    // test passes
                    AssertTrue(true);
                }
            }

            // test d)
            xpath = "x/y[/a]";
            try {
                path = CompileXPath(dc, xpath, true);
                // test fails
                AssertTrue(false);
            }
            catch(XPathParserException ex) {
                if ("Expression starts with / or //".Equals(ex.Message, StringComparison.Ordinal)) {
                    // test passes
                    AssertTrue(true);
                }
            }

            // test e)
            xpath = ".//x";
            try {
                path = CompileXPath(dc, xpath, true);
                // test passes
                AssertTrue(true);
            }
            catch (XPathParserException) {
               // test fails
               AssertTrue(false);
            }
        }

        public virtual void TestBug338999_Fnsubsequence()
        {
            // bug 338999
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug338999.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug338999.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);

            // test a)
            string xpath = "count(subsequence(X/*, 2)) eq 2";
            XPath path = CompileXPath(dc, xpath);
            ResultSequence rs = eval.Evaluate(path);
            string actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test b)
            xpath = "subsequence(X/*, 2) instance of element(*, xs:integer)+";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test c)
            xpath = "deep-equal(subsequence((1,2,3,4), 2), (2,3,4))";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test d)
            // hetrogeneous sequence as input. arity 3 mode.
            xpath = "deep-equal(subsequence(('a', 1, 1.5), 2, 2), (1, 1.5))";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test e)
            // hetrogeneous sequence as input. arity 3 mode (startingLoc is < 0).
            xpath = "deep-equal(subsequence(('a', 1, 1.5, 'b'), -2, 3), ())";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);
        }

        public virtual void TestBug339025_distinctValuesOnNodeSequence()
        {
            // bug 339025
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug339025.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug339025.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);;
            Evaluator eval = new DefaultEvaluator(dc, domDoc);

            // test a)
            string xpath = "count(//a) = count(distinct-values(//a))";
            XPath path = CompileXPath(dc, xpath);
            ResultSequence rs = eval.Evaluate(path);
            string actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test b)
            xpath = "count(X/a) = count(distinct-values(X/a))";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test c)
            xpath = "count(//b) = count(distinct-values(//b))";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("false", actual);
        }

        public virtual void TestBug341862_TypedBooleanNode()
        {
            // bug 341862
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug341862.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug341862.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);;
            Evaluator eval = new DefaultEvaluator(dc, domDoc);

            // test a)
            string xpath = "/X/a[1] = true()";
            XPath path = CompileXPath(dc, xpath);
            ResultSequence rs = eval.Evaluate(path);
            string actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test b)
            xpath = "/X/a[1]/@att = true()";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test c)
            xpath = "/X/a[2] = true()";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test d)
            xpath = "/X/a[2]/@att = true()";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test e)
            xpath = "/X/a[3] = false()";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test f)
            xpath = "/X/a[3]/@att = false()";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test g)
            xpath = "/X/a[4] = false()";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test h)
            xpath = "/X/a[4]/@att = false()";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);
        }

        public virtual void TestBug_343224()
        {
            // bug 343224
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug343224.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug343224.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);

            // test a)
            string xpath = "X/a[1] castable as STATUS";
            XPath path = CompileXPath(dc, xpath);
            ResultSequence rs = eval.Evaluate(path);
            string actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test b)
            xpath = "X/a[2] castable as STATUS";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test c)
            xpath = "X/a[3] castable as STATUS";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("false", actual);
        }

        public virtual void TestReverse_axes()
        {
            // Bug 353373
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug353373_1.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // test (a)
            string xpath = "count(x/q/preceding-sibling::*) = 2";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            XSBoolean result = (XSBoolean) rs.First();
            string actual = result.String_value();
            AssertEquals("true", actual);

            // test (b)
            xpath = "deep-equal((x/q/preceding-sibling::*[1]/name(),x/q/preceding-sibling::*[2]/name()),('p','uu'))";
            path = CompileXPath(dc, xpath);
            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);
            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);

            // test (c)
            xpath = "count(//u/preceding::*) = 7";
            path = CompileXPath(dc, xpath);
            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);
            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);

            // test (d)
            xpath = "deep-equal((//u/preceding::*[1]/name(),//u/preceding::*[2]/name(),//u/preceding::*[3]/name(),//u/preceding::*[4]/name(),//u/preceding::*[5]/name(),//u/preceding::*[6]/name(),//u/preceding::*[7]/name()), " +
                               "('m2','m1','z','c','q','p','uu'))";
            path = CompileXPath(dc, xpath);
            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);
            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);

            // test (e)
            xpath = "count(//u/ancestor::*) = 2";
            path = CompileXPath(dc, xpath);
            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);
            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);

            // test (f)
            xpath = "deep-equal((//u/ancestor::*[1]/name(),//u/ancestor::*[2]/name()),('y','x'))";
            path = CompileXPath(dc, xpath);
            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);
            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);

            // test (g)
            xpath = "count(//u/ancestor-or-self::*) = 3";
            path = CompileXPath(dc, xpath);
            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);
            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);

            // test (h)
            xpath = "deep-equal((//u/ancestor-or-self::*[1]/name(),//u/ancestor-or-self::*[2]/name(),//u/ancestor-or-self::*[3]/name()),('u','y','x'))";
            path = CompileXPath(dc, xpath);
            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);
            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);
        }

        public virtual void TestForward_axes()
        {
            // Bug 353373
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug353373_2.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // test (a)
            string xpath = "count(x/q/following-sibling::*) = 2";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            XSBoolean result = (XSBoolean) rs.First();
            string actual = result.String_value();
            AssertEquals("true", actual);

            // test (b)
            xpath = "deep-equal((x/q/following-sibling::*[1]/name(),x/q/following-sibling::*[2]/name()),('c','y'))";
            path = CompileXPath(dc, xpath);
            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);
            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);

            // test (c)
            xpath = "count(//a5/following::*) = 8";
            path = CompileXPath(dc, xpath);
            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);
            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);

            // test (d)
            xpath = "deep-equal((//n1/following::*[1]/name(),//n1/following::*[2]/name(),//n1/following::*[3]/name(),//n1/following::*[4]/name(),//n1/following::*[5]/name(),//n1/following::*[6]/name(),//n1/following::*[7]/name(),//n1/following::*[8]/name())," +
                               "('p','q','c','y','z','m1','m2','u'))";
            path = CompileXPath(dc, xpath);
            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);
            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);
        }

        public virtual void TestInstanceOf_1()
        {
            // improvements to "instance of" checks

            // reusing files from another bug
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug276134.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug276134.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);

            // test a)
            string xpath = "/person/@id instance of attribute(*, xs:integer)";
            XPath path = CompileXPath(dc, xpath);
            ResultSequence rs = eval.Evaluate(path);
            string actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test b)
            xpath = "/person/@id instance of xs:integer";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("false", actual);
        }

        public virtual void TestInstanceOf_2()
        {
            // improvements to "instance of" checks

            // reusing files from another bug
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug276134.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug276134.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);

            // test a)
            string xpath = "/person/fname instance of element(*, xs:string)";
            XPath path = CompileXPath(dc, xpath);
            ResultSequence rs = eval.Evaluate(path);
            string actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test b)
            xpath = "/person/fname instance of xs:string";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("false", actual);
        }

        public virtual void TestResolveQName_1()
        {
            // Bug 360306
            Uri fileURL = bundle.GetEntry("/bugTestFiles/resQName.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // test (a)
            string xpath = "resolve-QName(/messages/message[1]/@kind, /messages) = xs:QName('xs:int')";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            XSBoolean result = (XSBoolean) rs.First();
            string actual = result.String_value();
            AssertEquals("true", actual);
        }

        public virtual void TestBug_namespaceUriFromQName_1()
        {
            // improving implementation of fn:namespace-uri-from-QName

            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("p", "http://cta023.com/p");

            // test (a)
            string xpath = "namespace-uri-from-QName(xs:QName('p:ppp')) = 'http://cta023.com/p'";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            XSBoolean result = (XSBoolean) rs.First();
            string actual = result.String_value();
            AssertEquals("true", actual);
        }

        public virtual void TestBug_namespaceUriFromQName_2()
        {
            // improving implementation of fn:namespace-uri-from-QName

            Uri fileURL = bundle.GetEntry("/bugTestFiles/namespaceUriFromQName_bug.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("a", "http://x.y");

            string xpath = "namespace-uri-from-QName(node-name(a:X)) = 'http://x.y'";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            XSBoolean result = (XSBoolean) rs.First();
            string actual = result.String_value();
            AssertEquals("true", actual);
        }

        public virtual void TestNonDocumentNodeAsRoot()
        {
            // a non-document node as root node of the XDM tree. introducing a new argument to DefaultEvaluator.

            // reusing files from another bug
            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug276134.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug276134.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            Evaluator eval = new DefaultEvaluator(dc, domDoc, domDoc.DocumentElement);

            // test a)
            string xpath = ". is root()";
            XPath path = CompileXPath(dc, xpath);
            ResultSequence rs = eval.Evaluate(path);
            string actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);

            // test b)
            xpath = "empty(..)";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            actual = ((XSBoolean) rs.First()).String_value();
            AssertEquals("true", actual);
        }

        public virtual void TestFnIndexOf_onQName1()
        {
            // fn:index-of finding QName values

            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug338999.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug338999.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "index-of(for $e in X/* return node-name($e), node-name(X/b))";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertTrue(rs.Size() > 0);
            string actual = ((XSInteger) rs.First()).String_value();
            AssertEquals("2", actual);
        }

        public virtual void TestFnIndexOf_onQName2()
        {
            // fn:index-of finding QName values

            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug338999.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug338999.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "index-of(for $e in X/* return node-name($e), xs:QName('b'))";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertTrue(rs.Size() > 0);
            string actual = ((XSInteger) rs.First()).String_value();
            AssertEquals("2", actual);
        }

        public virtual void TestFnIndexOf_onQName3()
        {
            // fn:index-of finding QName values

            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug338999.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug338999.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "index-of(for $e in X/* return node-name($e), fn:QName('', 'b'))";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertTrue(rs.Size() > 0);
            string actual = ((XSInteger) rs.First()).String_value();
            AssertEquals("2", actual);
        }

        public virtual void TestXSDateTimeCast()
        {
            // test explicit casts on xs:dateTime node references

            Uri fileURL = bundle.GetEntry("/bugTestFiles/dateTime1.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/dateTime1.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            // test a)
            string xpath = "exists(xs:dateTime(/test/@t1))";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();
            string actual = result.String_value();
            AssertEquals("true", actual);

            // test b)
            xpath = "/test/@t1 instance of attribute(t1, xs:dateTime)";
            path = CompileXPath(dc, xpath);

            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);

            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);

            // test c)
            xpath = "(xs:dateTime(/test/@t1) + xs:dayTimeDuration('P1D')) eq xs:dateTime('2010-10-06T10:05:05')";
            path = CompileXPath(dc, xpath);

            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);

            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);
        }

        public virtual void TestBug_362026()
        {
            // "instance of" must not atomize the LHS before the comparison check

            Uri fileURL = bundle.GetEntry("/bugTestFiles/bug362026.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bug362026.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            // test a)
            string xpath = "/X/Y instance of xs:integer";
            XPath path = CompileXPath(dc, xpath);

            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);

            XSBoolean result = (XSBoolean) rs.First();
            string actual = result.String_value();
            AssertEquals("false", actual);

            // test b)
            xpath = "/X/@att1 instance of xs:string";
            path = CompileXPath(dc, xpath);

            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);

            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("false", actual);

            // test c)
            xpath = "/X/Y instance of element(*, xs:integer)";
            path = CompileXPath(dc, xpath);

            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);

            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);

            // test d)
            xpath = "/X/@att1 instance of attribute(*, xs:string)";
            path = CompileXPath(dc, xpath);

            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);

            result = (XSBoolean) rs.First();
            actual = result.String_value();
            AssertEquals("true", actual);
        }

        public virtual void TestBugNonAsciiCharsHandling()
        {

            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);


            string xpath = "count(Einführung) le 1";
            try {
               XPath path = CompileXPath(dc, xpath, true);
            }
            catch (Exception) {
               AssertTrue(false);
            }
        }

        public virtual void TestBugEQ()
        {
            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "1 eq '1'";
            XPath path = CompileXPath(dc, xpath);
            bool successStatus = true;
            try {
                Evaluator eval = new DefaultEvaluator(dc, domDoc);
                ResultSequence rs = eval.Evaluate(path);
                AssertEquals(false, successStatus);
            }
            catch (DynamicError err) {
                if ("XPTY0004".Equals(err.Code(), StringComparison.Ordinal)) {
                    successStatus = false;
                }
            }
        }

        public virtual void TestBugFnIndexOf()
        {

            Uri fileURL = bundle.GetEntry("/bugTestFiles/indexOf1.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/indexOf1.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "deep-equal(index-of(X/a, 2), (1,4))";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());

            xpath = "deep-equal(index-of(X/b, 1), (1,3))";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());

            xpath = "deep-equal(index-of(X/@attr, 5), (3,4,5))";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());
        }

        public virtual void TestBugTypedValue()
        {

            Uri fileURL = bundle.GetEntry("/bugTestFiles/bugTypedValue1.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/bugTypedValue1.xsd");

            LoadDOMDocument(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammar(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "data(Z/X[1]/@val) instance of xs:date+";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());

            xpath = "count(data(Z/X[1]/@val)) eq 3";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());
        }

        public virtual void TestBugFnSumOnDurationTypes()
        {

            // use XSD 1.1 validation, for this test

            Uri fileURL = bundle.GetEntry("/bugTestFiles/FnSum1.xml");
            Uri schemaURL = bundle.GetEntry("/bugTestFiles/FnSum1.xsd");

            LoadDOMDocumentXS11(fileURL, schemaURL);

            // Get XSModel object for the Schema
            XSModel schema = GetGrammarXS11(schemaURL);

            DynamicContext dc = SetupDynamicContext(schema);
            dc.Add_namespace("tst", "http://www.rackspace.com/test/duration");

            string xpath = "xsd:dayTimeDuration('PT24H') = sum(tst:test/tst:d)";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());

            xpath = "xsd:dayTimeDuration('PT24H') = sum(for $d in tst:test/tst:d return $d)";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());
        }

        public virtual void TestXSAnyURI_bug()
        {

            Uri fileURL = bundle.GetEntry("/bugTestFiles/dashboard.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "count(/dashboard/widget/*[namespace-uri() eq 'http://jaspersoft.com/highcharts']) eq 1";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            XSBoolean result = (XSBoolean) rs.First();
            string actual = result.String_value();
            AssertEquals("true", actual);
        }

        public virtual void TestfnMatches_1()
        {

            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "matches('111-111-1111', '[0-9]{3}-[0-9]{3}-[0-9]{4}')";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());
        }

        public virtual void TestfnMatches_2()
        {

            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "matches('123', '[0-9]{3}', 'x')";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());
        }

        public virtual void TestfnMatches_3()
        {

            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // test a)
            string xpath = "matches('123', '[0 - 9]{3}', 'x')";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());

            // test b)
            xpath = "matches('123', '[0-9]{3} # comment1', 'x')";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            AssertEquals(false, ((XSBoolean) rs.First()).Value());

            // test c)
            xpath = "matches('\n', '.')";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            AssertEquals(false, ((XSBoolean) rs.First()).Value());

            // test d)
            xpath = "matches('\r', '.')";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            AssertEquals(false, ((XSBoolean) rs.First()).Value());

            // test e)
            xpath = "matches('abc', '.{3}')";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());

            // test f)
            xpath = "matches('ab\r', '.{3}')";
            path = CompileXPath(dc, xpath);
            rs = eval.Evaluate(path);
            AssertEquals(false, ((XSBoolean) rs.First()).Value());
        }

        public virtual void TestfnReplace()
        {

            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // test the fn:replace function, whose regex argument
            // has character class subtraction.
            string xpath = "replace('xyzpaqr','[a-z-[aeiuo]]','MN')";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertEquals("MNMNMNMNaMNMN", ((XSString) rs.First()).Value());
        }

        public virtual void TestfnTokenize_1()
        {

            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            string xpath = "deep-equal(tokenize('1,15,,24,50,', ','), ('1', '15', '', '24', '50', ''))";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());
        }

        public virtual void TestfnTokenize_2()
        {

            bundle = Platform.GetBundle("org.w3c.xqts.testsuite");
            Uri fileURL = bundle.GetEntry("/TestSources/emptydoc.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // test the fn:tokenize function, whose regex argument
            // has character class subtraction.
            string xpath = "deep-equal(tokenize('abc','[a-z-[aeiuo]]'), ('a','',''))";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());
        }

        public virtual void TestCdataNode_Test1()
        {
            Uri fileURL = bundle.GetEntry("/bugTestFiles/cdata_test1.xml");
            LoadDOMDocument(fileURL);

            // Get XML Schema Information for the Document
            XSModel schema = Grammar;

            DynamicContext dc = SetupDynamicContext(schema);

            // test a)
            string xpath = "/Test/count(text()) = 1";
            XPath path = CompileXPath(dc, xpath);
            Evaluator eval = new DefaultEvaluator(dc, domDoc);
            ResultSequence rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());

            // test b)
            xpath = "/Test/text() = '\n  blah\n'";
            path = CompileXPath(dc, xpath);
            eval = new DefaultEvaluator(dc, domDoc);
            rs = eval.Evaluate(path);
            AssertEquals(true, ((XSBoolean) rs.First()).Value());
        }

        private CollationProvider CreateLengthCollatorProvider()
        {
            return new LengthCollatorProvider();
        }

        // PORT: Java anonymous CollationProvider and Comparator<String> in createLengthCollatorProvider.
        private sealed class LengthCollatorProvider : CollationProvider
        {
            public Comparator Get_collation(string name) {
                if (name.Equals(URN_X_ECLIPSE_XPATH20_FUNKY_COLLATOR, StringComparison.Ordinal)) {
                    return new LengthComparator();
                }
                return null;
            }
        }

        private sealed class LengthComparator : Comparator
        {
            public int Compare(object o1, object o2) {
                return ((string) o1).Length - ((string) o2).Length;
            }
        }
    }
}
