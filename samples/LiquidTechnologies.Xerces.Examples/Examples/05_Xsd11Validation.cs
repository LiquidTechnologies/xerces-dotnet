/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 5, XML Schema 1.1 validation.

using System;
using System.IO;
using LiquidTechnologies.Xerces.SystemXml;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// XML Schema 1.1: the same <see cref="XercesSchemaSet"/>, created for
    /// <see cref="XercesSchemaVersion.Xsd11"/>. Data/shipment11.xsd uses an assertion
    /// (<c>xs:assert</c>, an XPath 2.0 test) and conditional type assignment (<c>xs:alternative</c>).
    /// </summary>
    public static class Xsd11ValidationExample
    {
        public static void Run()
        {
            var schemas = new XercesSchemaSet(XercesSchemaVersion.Xsd11);
            schemas.Add(Program.Data("shipment11.xsd"));

            string[] shipments =
            {
                // fine: 10 + 40 <= 60, and the freight parcel has 'handling' and weighs more than 30
                "<shipment maxWeight='60'><parcel weight='10'/><parcel kind='freight' weight='40' handling='crane'/></shipment>",
                // too heavy overall: the shipment's assertion fails
                "<shipment maxWeight='20'><parcel weight='10'/><parcel weight='15'/></shipment>",
                // kind='freight' makes this a FreightParcel: 'handling' is required and the weight too low
                "<shipment maxWeight='60'><parcel kind='freight' weight='5'/></shipment>",
            };
            foreach (string xml in shipments)
            {
                XercesValidationResult result = schemas.Validate(new StringReader(xml));
                Console.WriteLine(result.IsValid ? "valid" : "invalid:");
                foreach (XercesValidationError error in result.Errors)
                {
                    Console.WriteLine($"  [{error.Key}] {error.Message}");
                }
            }
        }
    }
}
