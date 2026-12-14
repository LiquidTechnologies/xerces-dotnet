/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 11, error handling.

using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Jaxp.Validation;
using LiquidTechnologies.Xerces.SystemXml;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// Errors, the .NET way: a document that is not well-formed throws <see cref="XmlException"/>; validity
    /// errors are <see cref="XercesValidationError"/>s (or <see cref="XmlSchemaValidationException"/> when
    /// thrown); a bad schema throws <see cref="XercesSchemaException"/> listing every problem.
    /// </summary>
    public static class ErrorHandlingExample
    {
        public static void Run()
        {
            // 1. Not well-formed
            try
            {
                XercesDom.LoadXml("<order>\n  <item>\n</order>");
            }
            catch (XmlException e)
            {
                Console.WriteLine($"XmlException at {e.LineNumber}:{e.LinePosition}: {e.Message}");
            }

            // 2. Invalid: fail on the first error
            var schemas = new XercesSchemaSet();
            schemas.Add(Program.Data("order.xsd"));
            try
            {
                schemas.Validate(Program.Data("order-invalid.xml")).ThrowIfInvalid();
            }
            catch (XmlSchemaValidationException e)
            {
                Console.WriteLine($"XmlSchemaValidationException at line {e.LineNumber}: {e.Message}");
            }

            // 3. A broken schema: every error, at once
            var broken = new XercesSchemaSet();
            broken.Add(new StringReader(
                "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>" +
                "<xs:element name='a' type='noSuchType'/><xs:element name='b' minOccurs='1'/></xs:schema>"));
            try
            {
                broken.Compile();
            }
            catch (XercesSchemaException e)
            {
                Console.WriteLine($"XercesSchemaException with {e.Errors.Count} errors:");
                foreach (XercesValidationError error in e.Errors)
                {
                    Console.WriteLine("  " + error);
                }
            }

            // 4. Using the JAXP API directly? ToXmlException turns its SAXParseException into an XmlException.
            try
            {
                var validator = new XMLSchemaFactory().NewSchema(new StreamSource(Program.Data("order.xsd"))).NewValidator();
                validator.Validate(new StreamSource(Program.Data("order-invalid.xml")));
            }
            catch (SAXParseException e)
            {
                XmlException x = e.ToXmlException();
                Console.WriteLine($"JAXP error as XmlException at {x.LineNumber}:{x.LinePosition}");
            }
        }
    }
}
