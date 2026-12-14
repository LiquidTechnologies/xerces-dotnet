/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: XSD 1.1 Phases 5 and 6. Values written into messages as Java writes them
// (not part of the Xerces-J suite).

using System;
using System.Globalization;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.Util;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Util
{
    /// <summary>
    /// C# writes <c>bool</c> as <c>True</c> and <c>float</c> in the current culture without
    /// <c>.0</c>; Java writes <c>true</c> and <c>-1.0</c>. These are the places a semantic scan of
    /// the port found where such a value reaches a message (phase2/p2_fix3.py, phase5/p5_fix7.py).
    /// </summary>
    [TestFixture]
    public class JavaTextParityTest
    {
        [Test]
        public void SymbolTableLoadFactorMessage()
        {
            CultureInfo saved = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("de-DE");
                var e = Assert.Throws<ArgumentException>(() => new SymbolTable(16, -0.5f));
                Assert.That(e.Message, Does.StartWith("Illegal Load: -0.5"));
                e = Assert.Throws<ArgumentException>(() => new SymbolTable(16, -1f));
                Assert.That(e.Message, Does.StartWith("Illegal Load: -1.0"));
                e = Assert.Throws<ArgumentException>(() => new SoftReferenceSymbolTable(16, -1f));
                Assert.That(e.Message, Does.StartWith("Illegal Load: -1.0"));
            }
            finally
            {
                CultureInfo.CurrentCulture = saved;
            }
        }

        private sealed class FirstError : ErrorHandler
        {
            internal string Message;

            public void Warning(SAXParseException exception)
            {
            }

            public void Error(SAXParseException exception)
            {
                Message = Message ?? exception.Message;
            }

            public void FatalError(SAXParseException exception)
            {
                throw exception;
            }
        }

        private static string Validate(string xsd, string xml)
        {
            var factory = new XMLSchemaFactory();
            var validator = factory.NewSchema(new StreamSource(new StringReader(xsd))).NewValidator();
            var errors = new FirstError();
            validator.ErrorHandler = errors;
            validator.Validate(new StreamSource(new StringReader(xml)));
            return errors.Message;
        }

        [Test]
        public void BooleanEnumerationMessage()
        {
            const string xsd = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>"
                + "<xs:simpleType name='u'><xs:union memberTypes='xs:boolean xs:int'/></xs:simpleType>"
                + "<xs:element name='a'><xs:simpleType><xs:restriction base='u'>"
                + "<xs:enumeration value='true'/><xs:enumeration value='7'/></xs:restriction></xs:simpleType></xs:element></xs:schema>";
            Assert.That(Validate(xsd, "<a>5</a>"),
                Is.EqualTo("cvc-enumeration-valid: Value '5' is not facet-valid with respect to enumeration '[true, 7]'. It must be a value from the enumeration."));
        }

        [Test]
        public void BooleanKeyMessage()
        {
            const string xsd = "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>"
                + "<xs:element name='r'><xs:complexType><xs:sequence>"
                + "<xs:element name='b' type='xs:boolean' maxOccurs='unbounded'/></xs:sequence></xs:complexType>"
                + "<xs:key name='k'><xs:selector xpath='b'/><xs:field xpath='.'/></xs:key></xs:element></xs:schema>";
            Assert.That(Validate(xsd, "<r><b>true</b><b>1</b></r>"),
                Is.EqualTo("cvc-identity-constraint.4.2.2: Duplicate key value [true] found for identity constraint \"k\" of element \"r\"."));
        }
    }
}
