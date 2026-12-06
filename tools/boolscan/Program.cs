// Lists places where converted code turns a bool, double, float or object into text in a way that
// differs from Java: string concatenation and StringBuilder.Append/Insert with such an operand.
// usage: boolscan <source dir> <reference dir or dll>...
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

class Program
{
    static int Main(string[] args)
    {
        string src = Path.GetFullPath(args[0]);
        var parse = new CSharpParseOptions(LanguageVersion.Latest);
        var trees = Directory.GetFiles(src, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar)
                     && !f.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar))
            .Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f), parse, f)).ToList();
        var refs = new List<MetadataReference>();
        foreach (string r in args.Skip(1))
        {
            IEnumerable<string> files = Directory.Exists(r) ? Directory.GetFiles(r, "*.dll") : new[] { r };
            foreach (string f in files)
            {
                if (!string.Equals(Path.GetFileNameWithoutExtension(f), Path.GetFileName(src), StringComparison.OrdinalIgnoreCase))
                {
                    refs.Add(MetadataReference.CreateFromFile(f));
                }
            }
        }
        var comp = CSharpCompilation.Create("scan", trees, refs,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));
        var errors = comp.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
        Console.Error.WriteLine("compile errors: " + errors.Count);
        foreach (var e in errors.Take(10)) Console.Error.WriteLine(e);
        var counts = new SortedDictionary<string, int>();
        foreach (var tree in trees)
        {
            var model = comp.GetSemanticModel(tree);
            foreach (var node in tree.GetRoot().DescendantNodes())
            {
                if (node is BinaryExpressionSyntax bin && bin.IsKind(SyntaxKind.AddExpression))
                {
                    var t = model.GetTypeInfo(bin).Type;
                    if (t?.SpecialType != SpecialType.System_String) continue;
                    foreach (var side in new[] { bin.Left, bin.Right })
                    {
                        string k = Kind(model.GetTypeInfo(side).Type);
                        if (k != null) Report(counts, "concat-" + k, side, tree);
                    }
                }
                else if (node is AssignmentExpressionSyntax asg && asg.IsKind(SyntaxKind.AddAssignmentExpression))
                {
                    if (model.GetTypeInfo(asg.Left).Type?.SpecialType != SpecialType.System_String) continue;
                    string k = Kind(model.GetTypeInfo(asg.Right).Type);
                    if (k != null) Report(counts, "concat-assign-" + k, asg.Right, tree);
                }
                else if (node is InterpolationSyntax hole)
                {
                    if (hole.FormatClause != null) continue;
                    string k = Kind(model.GetTypeInfo(hole.Expression).Type);
                    if (k != null) Report(counts, "interp-" + k, hole.Expression, tree);
                }
                else if (node is InvocationExpressionSyntax inv)
                {
                    var m = model.GetSymbolInfo(inv).Symbol as IMethodSymbol;
                    if (m == null) continue;
                    string container = m.ContainingType?.ToDisplayString();
                    // x.ToString() / Convert.ToString(x) on bool, double, float
                    if (m.Name == "ToString" && m.Parameters.Length == 0 && inv.Expression is MemberAccessExpressionSyntax ma)
                    {
                        string k1 = Kind(model.GetTypeInfo(ma.Expression).Type);
                        if (k1 != null && k1 != "object") Report(counts, "tostring-" + k1, ma.Expression, tree);
                        continue;
                    }
                    if (container == "System.Convert" && m.Name == "ToString" && m.Parameters.Length == 1)
                    {
                        string k2 = Kind(m.Parameters[0].Type);
                        if (k2 != null) Report(counts, "convert-" + k2, inv, tree);
                        continue;
                    }
                    // TextWriter/Console Write(bool|double|float|object), as Java's print(boolean) etc.
                    if ((m.Name == "Write" || m.Name == "WriteLine") && m.Parameters.Length == 1
                        && (container == "System.Console" || InheritsFrom(m.ContainingType, "System.IO.TextWriter")))
                    {
                        var warg = inv.ArgumentList.Arguments[0].Expression;
                        string k3 = Kind(m.Parameters[0].Type);
                        if (k3 == "object") k3 = Kind(model.GetTypeInfo(warg).Type) ?? "object";
                        if (k3 != null) Report(counts, "write-" + k3, warg, tree);
                        continue;
                    }
                    if (container != "System.Text.StringBuilder") continue;
                    if (m.Name != "Append" && m.Name != "Insert") continue;
                    var p = m.Parameters.LastOrDefault();
                    if (p == null || m.Parameters.Length > 2) continue;
                    var arg = inv.ArgumentList.Arguments.Last().Expression;
                    string k = Kind(p.Type);
                    if (k == "object") k = Kind(model.GetTypeInfo(arg).Type) ?? "object";
                    if (k != null) Report(counts, m.Name.ToLowerInvariant() + "-" + k, arg, tree);
                }
            }
        }
        foreach (var kv in counts) Console.Error.WriteLine(kv.Key + ": " + kv.Value);
        return 0;
    }

    static bool InheritsFrom(INamedTypeSymbol t, string name)
    {
        for (; t != null; t = t.BaseType)
        {
            if (t.ToDisplayString() == name) return true;
        }
        return false;
    }

    static string Kind(ITypeSymbol t)
    {
        if (t == null) return null;
        switch (t.SpecialType)
        {
            case SpecialType.System_Boolean: return "bool";
            case SpecialType.System_Double: return "double";
            case SpecialType.System_Single: return "float";
            case SpecialType.System_Object: return "object";
        }
        return null;
    }

    static void Report(SortedDictionary<string, int> counts, string kind, SyntaxNode n, SyntaxTree tree)
    {
        counts[kind] = counts.TryGetValue(kind, out int c) ? c + 1 : 1;
        var pos = tree.GetLineSpan(n.Span);
        Console.WriteLine(kind + "\t" + pos.Path + ":" + (pos.StartLinePosition.Line + 1) + "\t" + n.ToString().Replace("\n", " ").Replace("\r", ""));
    }
}
