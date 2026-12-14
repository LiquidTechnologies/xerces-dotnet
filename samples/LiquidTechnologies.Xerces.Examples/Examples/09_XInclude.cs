/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 9, XInclude.

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.SystemXml;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// XInclude: <c>xi:include</c> elements are replaced by the documents they point to (or by their
    /// <c>xi:fallback</c>). The <c>href</c>s are relative to the document's location, so a document read
    /// from a stream needs a base URI.
    /// </summary>
    public static class XIncludeExample
    {
        public static void Run()
        {
            var settings = new XercesXmlReaderSettings { XIncludeAware = true };

            // From a file: the file's location is the base URI.
            Document book = XercesDom.Load(Program.Data("book.xml"), settings);
            Console.WriteLine(book.ToXmlString(new XercesWriterSettings { Indent = true, OmitXmlDeclaration = true }));

            // From a stream: say where it came from.
            using (Stream stream = File.OpenRead(Program.Data("book.xml").FullName))
            {
                string baseUri = new Uri(Program.Data("book.xml").FullName).AbsoluteUri;
                Document again = XercesDom.Load(stream, settings, baseUri);
                Console.WriteLine("chapters: " + again.GetElementsByTagName("chapter").Length);
            }
        }
    }
}
