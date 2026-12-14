using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace LiquidTechnologies.XPath2.Tests.Functions
{
    /// <summary>
    /// Compares the function library, constructors and operators with the Java engine on the
    /// expression corpus tools/oracle/xpath2/functions.txt (Oracle/Java-functions.txt, written by
    /// FunctionOracle.java), evaluated against TestFiles/Functions/context.xml. Not part of the
    /// xpath20 suite; the expression is evaluated exactly as FunctionOracle.evaluate does.
    /// </summary>
    [TestFixture]
    public class FunctionOracleTest
    {
        private static Document doc;

        /// <summary>Java exception classes and the .NET types the port throws in their place.</summary>
        private static readonly Dictionary<string, string> JavaExceptions = new Dictionary<string, string>
        {
            { "System.NullReferenceException", "java.lang.NullPointerException" },
            { "System.FormatException", "java.lang.NumberFormatException" },
            { "System.OverflowException", "java.lang.NumberFormatException" },
        };

        public static IEnumerable<TestCaseData> Cases()
        {
            string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "Oracle", "Java-functions.txt");
            int n = 0;
            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            {
                int tab = line.IndexOf("\t", StringComparison.Ordinal);
                string expr = Unescape(line.Substring(0, tab));
                n++;
                yield return new TestCaseData(expr, line.Substring(tab + 1)).SetName(n.ToString("D4", CultureInfo.InvariantCulture) + " " + Escape(expr));
            }
        }

        [TestCaseSource(nameof(Cases))]
        public void Evaluate(string expr, string expected)
        {
            string actual = Evaluate(expr, out Exception error);
            ClassicAssert.AreEqual(expected, actual, error == null ? expr : expr + Environment.NewLine + error);
        }

        private static Document Doc()
        {
            if (doc == null)
            {
                XercesLoader loader = new XercesLoader();
                loader.Set_validating(false);
                using (Stream @in = File.OpenRead(Path.Combine(TestContext.CurrentContext.TestDirectory, "Functions", "context.xml")))
                {
                    doc = loader.Load(@in);
                }
            }
            return doc;
        }

        /// <summary>As FunctionOracle.evaluate.</summary>
        internal static string Evaluate(string xpath, out Exception error)
        {
            error = null;
            Document doc = Doc();
            try
            {
                DefaultDynamicContext dc = new DefaultDynamicContext(null, doc);
                dc.Add_namespace("xs", "http://www.w3.org/2001/XMLSchema");
                dc.Add_namespace("xsd", "http://www.w3.org/2001/XMLSchema");
                dc.Add_namespace("fn", "http://www.w3.org/2005/xpath-functions");
                dc.Add_namespace("xml", "http://www.w3.org/XML/1998/namespace");
                dc.Add_namespace("p", "http://example.com/p");
                dc.Add_function_library(new FnFunctionLibrary());
                dc.Add_function_library(new XSCtrLibrary());
                XPath path = new JFlexCupParser().Parse(xpath);
                new StaticNameResolver(dc).Check(path);
                ResultSequence rs = new DefaultEvaluator(dc, doc).Evaluate(path);
                if (rs.Empty())
                {
                    return "(empty)";
                }
                StringBuilder sb = new StringBuilder();
                for (var it = rs.Iterator(); it.HasNext();)
                {
                    AnyType item = (AnyType)it.Next();
                    if (sb.Length > 0)
                    {
                        sb.Append('\t');
                    }
                    sb.Append(item.GetType().Name);
                    if (item is NodeType nt)
                    {
                        Node node = nt.Node_value();
                        if (node.NodeName != null)
                        {
                            sb.Append('<').Append(Escape(node.NodeName)).Append('>');
                        }
                    }
                    sb.Append(':').Append(Escape(item.String_value()));
                }
                return sb.ToString();
            }
            catch (DynamicError e)
            {
                return "!" + e.Code();
            }
            catch (StaticError e)
            {
                return "!" + e.Code();
            }
            catch (Exception e)
            {
                error = e;
                string name = e.GetType().FullName;
                return "!! " + (JavaExceptions.TryGetValue(name, out string java) ? java : name);
            }
        }

        private static string Escape(string s)
        {
            if (s == null)
            {
                return "(null)";
            }
            var sb = new StringBuilder();
            foreach (char c in s)
            {
                if (c < 0x20 || c > 0x7E || c == '\\')
                {
                    sb.Append("\\u").Append(((int)c).ToString("X4", CultureInfo.InvariantCulture));
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private static string Unescape(string s)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '\\' && i + 5 < s.Length && s[i + 1] == 'u')
                {
                    sb.Append((char)int.Parse(s.Substring(i + 2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                    i += 5;
                }
                else
                {
                    sb.Append(s[i]);
                }
            }
            return sb.ToString();
        }
    }
}
