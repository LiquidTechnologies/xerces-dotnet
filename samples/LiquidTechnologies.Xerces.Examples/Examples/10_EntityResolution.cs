/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 10, entity resolution and catalogs.

using System;
using System.IO;
using System.Xml.Resolvers;
using LiquidTechnologies.Xerces.SystemXml;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// Entity resolution: supply DTDs, external entities and schema documents from somewhere other than
    /// their URLs (local copies, resources, a cache). Every helper takes a .NET
    /// <see cref="System.Xml.XmlResolver"/>. Xerces-J's XML catalog resolver is not part of the port;
    /// <see cref="XmlPreloadedResolver"/> serves as a simple in-memory catalog.
    /// </summary>
    public static class EntityResolutionExample
    {
        public static void Run()
        {
            // A "catalog": these URLs are never fetched; the resolver answers from memory.
            var catalog = new XmlPreloadedResolver();
            catalog.Add(new Uri("http://example.com/dtd/letter.dtd"),
                "<!ELEMENT letter (#PCDATA)> <!ENTITY company 'Example Ltd'>");
            catalog.Add(new Uri("http://example.com/schemas/types.xsd"),
                "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>" +
                "<xs:simpleType name='code'><xs:restriction base='xs:string'><xs:length value='3'/></xs:restriction></xs:simpleType>" +
                "</xs:schema>");

            // A DTD and an entity from the catalog
            string letter = "<!DOCTYPE letter SYSTEM 'http://example.com/dtd/letter.dtd'><letter>From &company;</letter>";
            var settings = new XercesXmlReaderSettings { XmlResolver = catalog };
            Console.WriteLine(XercesDom.LoadXml(letter, settings).DocumentElement.TextContent);

            // A schema include from the catalog (relative to the schema's base URI)
            var schemas = new XercesSchemaSet { XmlResolver = catalog };
            schemas.Add(new StringReader(
                "<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema'>" +
                "<xs:include schemaLocation='types.xsd'/><xs:element name='airport' type='code'/></xs:schema>"),
                "http://example.com/schemas/airport.xsd");
            Console.WriteLine("LHR: " + schemas.Validate(new StringReader("<airport>LHR</airport>")).IsValid);
            Console.WriteLine("LOND: " + schemas.Validate(new StringReader("<airport>LOND</airport>")).IsValid);
        }
    }
}
