/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 4, XML Schema 1.0 validation.

using System;
using System.Xml;
using LiquidTechnologies.Xerces.SystemXml;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// XML Schema 1.0 validation with <see cref="XercesSchemaSet"/>: add the schema documents, then
    /// validate files, streams, readers or an <see cref="XmlDocument"/>. Every error is collected, with
    /// its XML Schema error code and location.
    /// </summary>
    public static class Xsd10ValidationExample
    {
        public static void Run()
        {
            var schemas = new XercesSchemaSet();
            schemas.Add(Program.Data("order.xsd"));

            XercesValidationResult good = schemas.Validate(Program.Data("order.xml"));
            Console.WriteLine("order.xml valid: " + good.IsValid);

            XercesValidationResult bad = schemas.Validate(Program.Data("order-invalid.xml"));
            Console.WriteLine("order-invalid.xml valid: " + bad.IsValid);
            foreach (XercesValidationError error in bad.Errors)
            {
                // Key is the XML Schema constraint that failed, e.g. cvc-pattern-valid
                Console.WriteLine($"  line {error.LineNumber}, col {error.LinePosition}: [{error.Key}] {error.Message}");
            }

            // An XmlDocument (or any XmlReader) validates the same way.
            var document = new XmlDocument();
            document.Load(Program.Data("order.xml").FullName);
            Console.WriteLine("XmlDocument valid: " + schemas.Validate(document).IsValid);

            // To fail fast instead: schemas.Validate(...).ThrowIfInvalid();
        }
    }
}
