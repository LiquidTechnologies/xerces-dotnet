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
// (jaxp/JAXP12Tests.java, commit d1046958).

using System;
using LiquidTechnologies.Apis.Javax.Xml.Parsers;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using LiquidTechnologies.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using static LiquidTechnologies.Xerces.Jaxp.JAXPConstants;

namespace LiquidTechnologies.Xerces.Tests.Jaxp
{
    /// <summary>Test JAXP 1.2 specific features</summary>
    [TestFixture]
    [NonParallelizable] // PORT: sets the default parser configuration (DefaultParserConfiguration)
    public class JAXP12Tests
    {
        private string savedConfiguration;

        [TearDown]
        public void RestoreConfiguration()
        {
            DefaultParserConfiguration.Restore(savedConfiguration);
        }

        protected internal DocumentBuilderFactory dbf;

        protected internal DocumentBuilder db;

        protected internal DocumentBuilder dbn;

        protected internal DocumentBuilder dbnv;

        internal SAXParserFactory spf;

        internal SAXParser spn;

        internal SAXParser spnv;

        private class MyErrorHandler : ErrorHandler
        {
            public virtual void FatalError(SAXParseException x)
            {
                x.PrintStackTrace();
                Assert.Fail("ErrorHandler#fatalError() should not have been" +
                     " called: " +
                     x.Message +
                     " [line = " + x.LineNumber + ", systemId = " +
                     x.SystemId + "]");
            }

            public virtual void Error(SAXParseException x)
            {
                x.PrintStackTrace();
                Assert.Fail("ErrorHandler#error() should not have been called: " +
                     x.Message +
                     " [line = " + x.LineNumber + ", systemId = " +
                     x.SystemId + "]");
            }

            public virtual void Warning(SAXParseException x)
            {
                x.PrintStackTrace();
                Assert.Fail("ErrorHandler#warning() should not have been called: "
                     + x.Message +
                     " [line = " + x.LineNumber + ", systemId = " +
                     x.SystemId + "]");
            }
        }

        /// <summary>Overrides method error() to see if it was ever called</summary>
        private class ErrorHandlerCheck : MyErrorHandler
        {
            internal bool? gotError = false;

            public override void Error(SAXParseException x)
            {
                gotError = true;
                throw x;
            }

            public virtual object Status
            {
                get
                {
                    return gotError;
                }
            }
        }

        [SetUp]
        public void SetUp()
        {
            savedConfiguration = DefaultParserConfiguration.Use(DefaultParserConfiguration.Xml11); // PORT: the parsers name XIncludeAwareParserConfiguration (Phase 8)
            dbf = DocumentBuilderFactory.NewInstance();
            db = dbf.NewDocumentBuilder();  // non-namespaceAware version
            dbf.IsNamespaceAware = true;
            dbn = dbf.NewDocumentBuilder(); // namespaceAware version
            dbn.SetErrorHandler(new MyErrorHandler());
            dbf.IsValidating = true;
            dbnv = dbf.NewDocumentBuilder(); // validating version
            dbnv.SetErrorHandler(new MyErrorHandler());

            spf = SAXParserFactory.NewInstance();
            spf.IsNamespaceAware = true;
            spn = spf.NewSAXParser();
            spf.IsValidating = true;
            spnv = spf.NewSAXParser();
        }

        /// <summary>
        /// Should not cause a validation error.  Problem is that you get same
        /// result if no validation is occurring at all.  See other tests that
        /// checks that validation actually occurs.
        /// </summary>
        [Test]
        public void TestSaxParseXSD()
        {
            spnv.SetProperty(JAXP_SCHEMA_LANGUAGE, W3C_XML_SCHEMA);
            XMLReader xr = spnv.XMLReader;
            xr.ErrorHandler = new MyErrorHandler();
            xr.Parse(new InputData("personal-schema.xml"));
        }

        /// <summary>
        /// Should cause a validation error.  Checks that validation is indeed
        /// occurring.  Warning: does not actually check for particular
        /// validation error, but assumes any exception thrown is a validation
        /// error of the type we expect.
        /// </summary>
        [Test]
        public void TestSaxParseXSD2()
        {
            spnv.SetProperty(JAXP_SCHEMA_LANGUAGE, W3C_XML_SCHEMA);
            XMLReader xr = spnv.XMLReader;

            ErrorHandlerCheck meh = new ErrorHandlerCheck();
            xr.ErrorHandler = meh;
            try {
                xr.Parse(new InputData("personal-schema-err.xml"));
                Assert.Fail("ErrorHandler.error() should have thrown a SAXParseException");
            } catch (SAXException) {
                ClassicAssert.AreEqual(true, meh.Status, "Should have caused validation error.");
            }
        }

        /// <summary>Check that setting schemaSource overrides xsi: hint in instance doc</summary>
        [Test]
        public void TestSaxParseSchemaSource()
        {
            spnv.SetProperty(JAXP_SCHEMA_LANGUAGE, W3C_XML_SCHEMA);
            spnv.SetProperty(JAXP_SCHEMA_SOURCE, new InputData("personal.xsd"));
            XMLReader xr = spnv.XMLReader;
            xr.ErrorHandler = new MyErrorHandler();
            xr.Parse(new InputData("personal-schema-badhint.xml"));
            xr.Parse(new InputData("personal-schema-nohint.xml"));
        }

        /// <summary>
        /// Turn on DTD validation and expect an error b/c instance doc has no
        /// doctypedecl
        /// </summary>
        [Test]
        public void TestSaxParseNoXSD()
        {
            XMLReader xr = spnv.XMLReader;

            ErrorHandlerCheck meh = new ErrorHandlerCheck();
            xr.ErrorHandler = meh;
            try {
                xr.Parse(new InputData("personal-schema.xml"));
                Assert.Fail("ErrorHandler.error() should have thrown a SAXParseException");
            } catch (SAXException) {
                ClassicAssert.AreEqual(true, meh.Status, "Should have caused validation error.");
            }
        }

        /// <summary>
        /// Should not cause a validation error.  Problem is that you get same
        /// result if no validation is occurring at all.  See other tests that
        /// checks that validation actually occurs.
        /// </summary>
        [Test]
        public void TestDomParseXSD()
        {
            dbf.IsNamespaceAware = true;
            dbf.IsValidating = true;
            dbf.SetAttribute(JAXP_SCHEMA_LANGUAGE, W3C_XML_SCHEMA);
            DocumentBuilder mydb = dbf.NewDocumentBuilder();
            mydb.SetErrorHandler(new MyErrorHandler());
            mydb.Parse(new InputData("personal-schema.xml"));
        }

        /// <summary>
        /// Should cause a validation error.  Checks that validation is indeed
        /// occurring.  Warning: does not actually check for particular
        /// validation error, but assumes any exception thrown is a validation
        /// error of the type we expect.
        /// </summary>
        [Test]
        public void TestDomParseXSD2()
        {
            dbf.IsNamespaceAware = true;
            dbf.IsValidating = true;
            dbf.SetAttribute(JAXP_SCHEMA_LANGUAGE, W3C_XML_SCHEMA);
            DocumentBuilder mydb = dbf.NewDocumentBuilder();

            ErrorHandlerCheck meh = new ErrorHandlerCheck();
            mydb.SetErrorHandler(meh);
            try {
                mydb.Parse(new InputData("personal-schema-err.xml"));
                Assert.Fail("ErrorHandler.error() should have thrown a SAXParseException");
            } catch (SAXException) {
                ClassicAssert.AreEqual(true, meh.Status, "Should have caused validation error.");
            }
        }

        /// <summary>Check that setting schemaSource overrides xsi: hint in instance doc</summary>
        [Test]
        public void TestDomParseSchemaSource()
        {
            dbf.IsNamespaceAware = true;
            dbf.IsValidating = true;
            dbf.SetAttribute(JAXP_SCHEMA_LANGUAGE, W3C_XML_SCHEMA);
            dbf.SetAttribute(JAXP_SCHEMA_SOURCE, new InputData("personal.xsd"));
            DocumentBuilder mydb = dbf.NewDocumentBuilder();
            mydb.SetErrorHandler(new MyErrorHandler());
            mydb.Parse(new InputData("personal-schema-badhint.xml"));
            mydb.Parse(new InputData("personal-schema-nohint.xml"));
        }

        /// <summary>
        /// Turn on DTD validation and expect an error b/c instance doc has no
        /// doctypedecl
        /// </summary>
        [Test]
        public void TestDomParseNoXSD()
        {
            dbf.IsNamespaceAware = true;
            dbf.IsValidating = true;
            DocumentBuilder mydb = dbf.NewDocumentBuilder();

            ErrorHandlerCheck meh = new ErrorHandlerCheck();
            mydb.SetErrorHandler(meh);
            try {
                mydb.Parse(new InputData("personal-schema.xml"));
                Assert.Fail("ErrorHandler.error() should have thrown a SAXParseException");
            } catch (SAXException) {
                ClassicAssert.AreEqual(true, meh.Status, "Should have caused validation error.");
            }
        }
    }
}
