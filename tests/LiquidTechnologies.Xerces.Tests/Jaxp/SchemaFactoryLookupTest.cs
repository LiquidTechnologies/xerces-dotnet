/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: SchemaFactory.newInstance finds the Xerces factories with no system property
// (Java finds them through META-INF/services in the Xerces jar; the port's SchemaFactoryFinder has
// them built in).

using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using NUnit.Framework;

namespace LiquidTechnologies.Xerces.Tests.Jaxp
{
    [TestFixture]
    public class SchemaFactoryLookupTest
    {
        private const string XSD10 = "http://www.w3.org/XML/XMLSchema/v1.0";
        private const string XSD11 = "http://www.w3.org/XML/XMLSchema/v1.1";

        [TestCase("http://www.w3.org/2001/XMLSchema", typeof(XMLSchemaFactory))]
        [TestCase(XSD10, typeof(XMLSchemaFactory))]
        [TestCase(XSD11, typeof(XMLSchema11Factory))]
        public void NewInstanceFindsXercesFactory(string language, System.Type expected)
        {
            Assert.That(JavaSystem.GetProperty("javax.xml.validation.SchemaFactory:" + language), Is.Null);
            SchemaFactory factory = SchemaFactory.NewInstance(language);
            Assert.That(factory, Is.InstanceOf(expected));
            Assert.That(factory.IsSchemaLanguageSupported(language), Is.True);
        }

        [Test]
        public void Xsd11FactoryValidatesAssertions()
        {
            const string schema =
                "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>"
                + "<xs:element name='range'><xs:complexType>"
                + "<xs:attribute name='min' type='xs:int'/><xs:attribute name='max' type='xs:int'/>"
                + "<xs:assert test='@min le @max'/>"
                + "</xs:complexType></xs:element></xs:schema>";
            Validator validator = SchemaFactory.NewInstance(XSD11).NewSchema(new StreamSource(new StringReader(schema))).NewValidator();
            validator.Validate(new StreamSource(new StringReader("<range min='1' max='5'/>")));
            SAXParseException e = Assert.Throws<SAXParseException>(() =>
                validator.Validate(new StreamSource(new StringReader("<range min='5' max='1'/>"))));
            // the message PACKAGE.md shows
            Assert.That(e.Message, Is.EqualTo("cvc-assertion: Assertion evaluation ('@min le @max') for element 'range' on schema type '#AnonType_range' did not succeed. "));
        }
    }
}
