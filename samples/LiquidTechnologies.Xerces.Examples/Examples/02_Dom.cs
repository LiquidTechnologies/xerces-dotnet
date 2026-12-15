/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 2, DOM parsing and serialization.

using System;
using System.IO;
using System.Xml;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.SystemXml;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// DOM: load a document into a tree, change it, and write it out. <see cref="XercesDom"/> loads from
    /// .NET inputs and saves to .NET outputs; the tree is the W3C DOM (<see cref="Document"/>,
    /// <see cref="Element"/>), as in Xerces-J.
    /// </summary>
    public static class DomExample
    {
        private const string Ns = "urn:example:order";

        public static void Run()
        {
            Document order = XercesDom.Load(Program.Data("order.xml"));

            // Add a line with the DOM API
            Element item = order.CreateElementNS(Ns, "item");
            item.SetAttribute("sku", "EF-9012");
            item.SetAttribute("qty", "3");
            item.SetAttribute("price", "4.50");
            order.DocumentElement.AppendChild(item);

            NodeList items = order.GetElementsByTagNameNS(Ns, "item");
            Console.WriteLine("Lines: " + items.Length);

            // Write it indented to any TextWriter or Stream ...
            var output = new StringWriter();
            XercesDom.Save(order, output, new XercesWriterSettings { Indent = true });
            Console.WriteLine(output);

            // ... or get the XML text of any node
            Console.WriteLine("New line: " + item.ToXmlString());

            // Hand the document to code that wants System.Xml
            XmlDocument copy = order.ToXmlDocument();
            Console.WriteLine("XmlDocument root: " + copy.DocumentElement.LocalName);
        }
    }
}
