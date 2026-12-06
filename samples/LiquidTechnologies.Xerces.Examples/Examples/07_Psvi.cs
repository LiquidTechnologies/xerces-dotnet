/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 7, PSVI and type information.

using System;
using System.Xml;
using LiquidTechnologies.Xerces.SystemXml;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// The post-schema-validation infoset (PSVI): after validation, the schema type of each element and
    /// attribute, its value as that type, and whether the value was in the document or filled in from a
    /// schema <c>default</c> or <c>fixed</c> value. <see cref="XercesXmlReader"/> is an ordinary
    /// <see cref="XmlReader"/> that also exposes Xerces' PSVI for the current node.
    /// </summary>
    public static class PsviExample
    {
        public static void Run()
        {
            var schemas = new XercesSchemaSet();
            schemas.Add(Program.Data("order.xsd"));

            var settings = new XercesXmlReaderSettings { SchemaSet = schemas, IgnoreWhitespace = true };
            using (XercesXmlReader reader = XercesXmlReader.Create(Program.Data("order.xml").FullName, settings))
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.EndElement)
                    {
                        // The element's PSVI is complete at its end tag. IsSchemaSpecified is true when the
                        // content came from the schema: <priority/> is empty, so it gets default="3" (and
                        // the reader reports the text "3" as the element's content)
                        ElementPSVI element = reader.ElementPsvi;
                        if (element != null && element.IsSchemaSpecified)
                        {
                            Console.WriteLine($"  {reader.LocalName}: content '{element.SchemaDefault}' from the schema");
                        }
                        continue;
                    }
                    if (reader.NodeType == XmlNodeType.Text)
                    {
                        Console.WriteLine($"  text '{reader.Value}'");
                        continue;
                    }
                    if (reader.NodeType != XmlNodeType.Element)
                    {
                        continue;
                    }
                    XSTypeDefinition type = reader.ElementPsvi?.TypeDefinition;
                    Console.WriteLine($"{reader.LocalName}: type {(type == null ? "?" : type.Anonymous ? "(anonymous)" : type.Name)}");
                    while (reader.MoveToNextAttribute())
                    {
                        if (reader.NamespaceURI.Length > 0)
                        {
                            continue;  // skip xmlns
                        }
                        // AttributePsvi: the attribute's schema type and its typed ("actual") value.
                        // An attribute missing from the document but given a default or fixed value in the
                        // schema is added by the validator: IsSchemaSpecified is true (and
                        // XmlReader.IsDefault is true)
                        AttributePSVI psvi = reader.AttributePsvi;
                        object value = psvi?.SchemaValue?.ActualValue;
                        string from = psvi != null && psvi.IsSchemaSpecified ? ", from the schema" : "";
                        Console.WriteLine($"  @{reader.LocalName} = '{reader.Value}': type {psvi?.TypeDefinition?.Name}, value {value} ({value?.GetType().Name}){from}");
                    }
                    reader.MoveToElement();
                }
            }
        }
    }
}
