/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: entry point of the samples executable (Java runs each sample class directly).

using System;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Samples
{
    /// <summary>
    /// Runs a sample by its Java class name, as <c>java sax.Counter data/personal.xml</c> does:
    /// <c>LiquidTechnologies.Samples sax.Counter data/personal.xml</c>.
    /// </summary>
    public static class Program
    {
        private static readonly Dictionary<string, Action<string[]>> Samples = new Dictionary<string, Action<string[]>>(StringComparer.Ordinal)
        {
            { "sax.Counter", Sax.Counter.Main },
            { "sax.DocumentTracer", Sax.DocumentTracer.Main },
            { "sax.Writer", Sax.Writer.Main },
            { "dom.Counter", Dom.Counter.Main },
            { "dom.Writer", Dom.Writer.Main },
            { "dom.DOM3", Dom.DOM3.Main },
            { "dom.DOMAddLines", Dom.DOMAddLines.Main },
            { "dom.DOMGenerate", Dom.DOMGenerate.Main },
            { "dom.ElementPrinter", Dom.ElementPrinter.Main },
            { "dom.GetElementsByTagName", Dom.GetElementsByTagName.Main },
            { "jaxp.DatatypeAPIUsage", Jaxp.DatatypeAPIUsage.Main },
            { "jaxp.ParserAPIUsage", Jaxp.ParserAPIUsage.Main },
            { "jaxp.SourceValidator", Jaxp.SourceValidator.Main },
            { "jaxp.TypeInfoWriter", Jaxp.TypeInfoWriter.Main },
            // PORT: jaxp.InlineSchemaValidator is not ported: it selects its schemas and validation
            // roots with javax.xml.xpath, which Java gets from the JDK (Xalan), not from Xerces, and
            // the port has no XPath API. The Swing samples (ui.*, dom.traversal.IteratorView and
            // TreeWalkerView) are outside the scope of the port.
            { "simpletype.DatatypeInterfaceUsage", Simpletype.DatatypeInterfaceUsage.Main },
            { "simpletype.SimpleTypeUsage", Simpletype.SimpleTypeUsage.Main },
            { "socket.DelayedInput", Socket.DelayedInput.Main },
            { "socket.KeepSocketOpen", Socket.KeepSocketOpen.Main },
            { "xni.Counter", Xni.Counter.Main },
            { "xni.DocumentTracer", Xni.DocumentTracer.Main },
            { "xni.Writer", Xni.Writer.Main },
            { "xni.XMLGrammarBuilder", Xni.XMLGrammarBuilder.Main },
            { "xs.QueryXS", Xs.QueryXS.Main },
            { "xs.XSSerializer", Xs.XSSerializer.Main },
        };

        static Program()
        {
            // The dom samples load their parser wrapper by Java class name (-p dom.wrappers.Xerces);
            // the sax and xni samples take the xni sample parsers and configurations the same way.
            JavaClass.Register("dom.wrappers.Xerces", typeof(Dom.Wrappers.Xerces));
            JavaClass.Register("xni.parser.CSVParser", typeof(Xni.Parser.CSVParser));
            JavaClass.Register("xni.parser.CSVConfiguration", typeof(Xni.Parser.CSVConfiguration));
            JavaClass.Register("xni.parser.PSVIParser", typeof(Xni.Parser.PSVIParser));
            JavaClass.Register("xni.parser.PSVIConfiguration", typeof(Xni.Parser.PSVIConfiguration));
            JavaClass.Register("xni.parser.NonValidatingParserConfiguration", typeof(Xni.Parser.NonValidatingParserConfiguration));
        }

        /// <summary>
        /// Runs the sample named by the first argument with the remaining arguments. Leading
        /// <c>-Dkey=value</c> arguments set Java system properties, as the <c>java</c> launcher does.
        /// </summary>
        public static int Main(string[] args)
        {
            int first = 0;
            while (first < args.Length && args[first].StartsWith("-D", StringComparison.Ordinal))
            {
                string prop = args[first].Substring(2);
                int eq = prop.IndexOf("=", StringComparison.Ordinal);
                JavaSystem.SetProperty(eq < 0 ? prop : prop.Substring(0, eq), eq < 0 ? "" : prop.Substring(eq + 1));
                first++;
            }
            if (first > 0)
            {
                string[] tail = new string[args.Length - first];
                Array.Copy(args, first, tail, 0, tail.Length);
                args = tail;
            }
            if (args.Length == 0 || !Samples.TryGetValue(args[0], out Action<string[]> sample))
            {
                Console.Error.WriteLine("usage: LiquidTechnologies.Samples (-Dkey=value ...) <sample> (options) uri ...");
                Console.Error.WriteLine();
                Console.Error.WriteLine("samples:");
                foreach (string name in Samples.Keys)
                {
                    Console.Error.WriteLine("  " + name);
                }
                return 1;
            }
            string[] rest = new string[args.Length - 1];
            Array.Copy(args, 1, rest, 0, rest.Length);
            sample(rest);
            return 0;
        }
    }
}
