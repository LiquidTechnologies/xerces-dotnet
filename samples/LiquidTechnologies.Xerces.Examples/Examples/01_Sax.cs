/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 1, SAX parsing.

using System;
using System.Collections.Generic;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Helpers;
using LiquidTechnologies.Xerces.SystemXml;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// SAX: the parser calls a handler for each start tag, end tag and run of text. Nothing is kept in
    /// memory, so it suits large documents. Subclass <see cref="DefaultHandler"/> and override the events
    /// you want.
    /// </summary>
    public static class SaxExample
    {
        /// <summary>Totals the order lines as the document streams past.</summary>
        private sealed class OrderTotaller : DefaultHandler
        {
            private readonly StringBuilder fText = new StringBuilder();
            public decimal Total;
            public int Lines;
            public string Customer;

            public override void StartElement(string uri, string localName, string qName, Attributes attributes)
            {
                fText.Length = 0;
                if (localName == "item")
                {
                    // Attributes are looked up by namespace URI and local name ("" for unprefixed attributes)
                    decimal price = decimal.Parse(attributes.GetValue("", "price"), System.Globalization.CultureInfo.InvariantCulture);
                    int qty = int.Parse(attributes.GetValue("", "qty"));
                    Total += price * qty;
                    Lines++;
                }
            }

            // Text can arrive in several pieces: collect it, use it at the end tag
            public override void Characters(char[] ch, int start, int length) => fText.Append(ch, start, length);

            public override void EndElement(string uri, string localName, string qName)
            {
                if (localName == "customer")
                {
                    Customer = fText.ToString();
                }
            }
        }

        public static void Run()
        {
            var handler = new OrderTotaller();

            // One call: a FileInfo (or Stream, TextReader, Uri or path) and the handler.
            XercesSax.Parse(Program.Data("order.xml"), handler);

            Console.WriteLine($"{handler.Customer}: {handler.Lines} lines, total {handler.Total}");
        }
    }
}
