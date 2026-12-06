/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: entry point of the examples (docs/UseCases.md lists the use cases).

using System;
using System.IO;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>Runs every example, or the ones named on the command line (by number or name).</summary>
    public static class Program
    {
        private static readonly (string Name, Action Run)[] Examples =
        {
            ("Sax", SaxExample.Run),                         //  1 SAX parsing
            ("Dom", DomExample.Run),                         //  2 DOM parsing and serialization
            ("Dtd", DtdValidationExample.Run),               //  3 DTD validation
            ("Xsd10", Xsd10ValidationExample.Run),           //  4 XML Schema 1.0 validation
            ("Xsd11", Xsd11ValidationExample.Run),           //  5 XML Schema 1.1 validation
            ("SchemaModel", SchemaModelExample.Run),         //  6 schema loading and XSModel inspection
            ("Psvi", PsviExample.Run),                       //  7 PSVI and type information
            ("GrammarCaching", GrammarCachingExample.Run),   //  8 grammar caching
            ("XInclude", XIncludeExample.Run),               //  9 XInclude
            ("EntityResolution", EntityResolutionExample.Run), // 10 entity resolution and catalogs
            ("Errors", ErrorHandlingExample.Run),            // 11 error handling
            ("Security", SecureProcessingExample.Run),       // 12 secure processing and limits
            ("XPath2", XPath2Example.Run),                   // 13 XPath 2.0
            ("SystemXml", SystemXmlExample.Run),             // 14 System.Xml interop
        };

        /// <summary>The folder of the example data files (copied next to the executable).</summary>
        public static string DataDir => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        /// <summary>A data file.</summary>
        public static FileInfo Data(string name) => new FileInfo(Path.Combine(DataDir, name));

        public static int Main(string[] args)
        {
            int failures = 0;
            for (int i = 0; i < Examples.Length; i++)
            {
                string number = (i + 1).ToString();
                if (args.Length > 0 && Array.FindIndex(args, a => a == number || string.Equals(a, Examples[i].Name, StringComparison.OrdinalIgnoreCase)) < 0)
                {
                    continue;
                }
                Console.WriteLine("=== " + number + ". " + Examples[i].Name);
                try
                {
                    Examples[i].Run();
                }
                catch (Exception e)
                {
                    failures++;
                    Console.WriteLine("Example failed: " + e);
                }
                Console.WriteLine();
            }
            return failures;
        }
    }
}
