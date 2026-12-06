/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 8, grammar caching.

using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using LiquidTechnologies.Xerces.SystemXml;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// Grammar caching: parse a schema once, validate many documents with it. A compiled
    /// <see cref="XercesSchemaSet"/> is Xerces' grammar cache, and can be shared by threads. The same set
    /// can validate while loading DOM documents (<see cref="XercesXmlReaderSettings.SchemaSet"/>).
    /// </summary>
    public static class GrammarCachingExample
    {
        public static void Run()
        {
            var schemas = new XercesSchemaSet();
            schemas.Add(Program.Data("order.xsd"));
            schemas.Compile();   // parse and check the schema once (or let the first Validate do it)

            string good = File.ReadAllText(Program.Data("order.xml").FullName);
            string bad = File.ReadAllText(Program.Data("order-invalid.xml").FullName);

            // 1,000 validations on several threads, one compiled schema
            var timer = Stopwatch.StartNew();
            int invalid = 0;
            Parallel.For(0, 1000, i =>
            {
                if (!schemas.Validate(new StringReader(i % 10 == 0 ? bad : good)).IsValid)
                {
                    System.Threading.Interlocked.Increment(ref invalid);
                }
            });
            Console.WriteLine($"1000 documents validated in {timer.ElapsedMilliseconds} ms; {invalid} invalid");

            // validate while building a DOM, with the same compiled schemas
            var settings = new XercesXmlReaderSettings { SchemaSet = schemas };
            settings.ValidationEventHandler += (s, e) => Console.WriteLine("  " + e.Message);
            XercesDom.Load(new StringReader(good), settings);
            Console.WriteLine("loaded and validated order.xml");
        }
    }
}
