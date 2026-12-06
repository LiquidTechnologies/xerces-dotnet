/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 14, System.Xml interop.

using System;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using LiquidTechnologies.Xerces.SystemXml;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// Xerces inside System.Xml code: <see cref="XercesXmlReader"/> is an <see cref="XmlReader"/>, so it can
    /// load an <see cref="XDocument"/> or <see cref="XmlDocument"/> while Xerces validates; and an
    /// <see cref="XDocument"/> can be validated through its own reader.
    /// </summary>
    public static class SystemXmlExample
    {
        public static void Run()
        {
            var schemas = new XercesSchemaSet();
            schemas.Add(Program.Data("order.xsd"));

            // Load LINQ to XML through Xerces, validating as it reads
            var settings = new XercesXmlReaderSettings { SchemaSet = schemas };
            settings.ValidationEventHandler += (s, e) => Console.WriteLine("  invalid: " + e.Message);
            XDocument order;
            using (XmlReader reader = XercesXmlReader.Create(Program.Data("order.xml").FullName, settings))
            {
                order = XDocument.Load(reader);
            }
            XNamespace ns = "urn:example:order";
            Console.WriteLine("SKUs: " + string.Join(", ", order.Descendants(ns + "item").Select(i => (string)i.Attribute("sku"))));

            // Change it with LINQ to XML, then validate the result
            order.Root.Element(ns + "item").SetAttributeValue("qty", "-1");
            using (XmlReader reader = order.CreateReader())
            {
                XercesValidationResult result = schemas.Validate(reader);
                Console.WriteLine("After edit valid: " + result.IsValid + (result.IsValid ? "" : " (" + result.Errors[0].Key + ")"));
            }
        }
    }
}
