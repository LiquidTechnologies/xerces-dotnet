/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Xml;
using LiquidTechnologies.XPath2.Processor;
using LiquidTechnologies.XPath2.Processor.Ast;
using LiquidTechnologies.XPath2.Processor.Functions;
using LiquidTechnologies.XPath2.Processor.Internal.Types;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using XPathQName = LiquidTechnologies.XPath2.Processor.Internal.Types.QName;

namespace LiquidTechnologies.Xerces.SystemXml
{
    /// <summary>
    /// A compiled XPath 2.0 expression, evaluated by the PsychoPath engine that XML Schema 1.1 uses for
    /// assertions: the dynamic context, function libraries, parser, static check and evaluator in one
    /// object, with results as .NET values.
    /// </summary>
    /// <remarks>
    /// <para>The <c>fn</c> and <c>xs</c> prefixes are bound; give other prefixes in the namespaces of
    /// <see cref="Compile"/>. Variables (<c>$name</c>) are declared when compiling and given values when
    /// evaluating.</para>
    /// <para>Results are mapped to .NET types: <c>xs:string</c> and the other string types, <c>xs:anyURI</c>
    /// and <c>xs:untypedAtomic</c> to <see cref="string"/>; <c>xs:boolean</c> to <see cref="bool"/>;
    /// <c>xs:integer</c> and its subtypes to <see cref="long"/> (<see cref="BigInteger"/> when too large);
    /// <c>xs:decimal</c> to <see cref="decimal"/>; <c>xs:double</c> to <see cref="double"/>;
    /// <c>xs:float</c> to <see cref="float"/>; nodes to Xerces DOM <see cref="Node"/>s; other types (dates,
    /// durations, QNames...) to their XPath string value.</para>
    /// <para>Evaluate an expression on one thread at a time.</para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var expr = XercesXPath2Expression.Compile("count(//person[@age ge $min])", variables: new[] { "min" });
    /// long n = expr.EvaluateScalar&lt;long&gt;(document, new Dictionary&lt;string, object&gt; { ["min"] = 18 });
    /// </code>
    /// </example>
    public sealed class XercesXPath2Expression
    {
        private readonly XPath fXPath;
        private readonly Dictionary<string, string> fNamespaces;
        private readonly string[] fVariables;

        private XercesXPath2Expression(string expression, XPath xpath, Dictionary<string, string> namespaces, string[] variables)
        {
            Expression = expression;
            fXPath = xpath;
            fNamespaces = namespaces;
            fVariables = variables;
        }

        /// <summary>The expression text.</summary>
        public string Expression { get; }

        /// <summary>
        /// Parses and checks an expression. Throws <see cref="XercesXPath2Exception"/> for a syntax error
        /// or an unknown prefix, function or variable.
        /// </summary>
        /// <param name="expression">The XPath 2.0 expression.</param>
        /// <param name="namespaces">Prefixes to bind (prefix to namespace URI), in addition to <c>fn</c> and <c>xs</c>.</param>
        /// <param name="variables">The names of the variables the expression uses (without the <c>$</c>).</param>
        public static XercesXPath2Expression Compile(string expression, IEnumerable<KeyValuePair<string, string>>? namespaces = null, IEnumerable<string>? variables = null)
        {
            if (expression == null)
            {
                throw new ArgumentNullException(nameof(expression));
            }
            var bound = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["fn"] = FnFunctionLibrary.XPATH_FUNCTIONS_NS,
                ["xs"] = XSCtrLibrary.XML_SCHEMA_NS,
            };
            if (namespaces != null)
            {
                foreach (KeyValuePair<string, string> binding in namespaces)
                {
                    bound[binding.Key] = binding.Value;
                }
            }
            string[] names = variables == null ? new string[0] : new List<string>(variables).ToArray();
            try
            {
                XPath xpath = new JFlexCupParser().Parse(expression);
                var result = new XercesXPath2Expression(expression, xpath, bound, names);
                new StaticNameResolver(result.CreateContext(null)).Check(xpath);
                return result;
            }
            catch (XPathException e)
            {
                throw new XercesXPath2Exception(expression, e);
            }
        }

        /// <summary>Evaluates the expression with a document as the context item, and returns the result
        /// sequence as .NET values.</summary>
        public IReadOnlyList<object> Evaluate(Document document, IDictionary<string, object>? variables = null)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }
            return Run(document, null, variables);
        }

        /// <summary>Evaluates the expression with a node (an element, say) as the context item.</summary>
        public IReadOnlyList<object> Evaluate(Node contextNode, IDictionary<string, object>? variables = null)
        {
            if (contextNode == null)
            {
                throw new ArgumentNullException(nameof(contextNode));
            }
            if (contextNode is Document document)
            {
                return Run(document, null, variables);
            }
            return Run(contextNode.OwnerDocument!, contextNode, variables);
        }

        /// <summary>Evaluates the expression over a copy of an <see cref="XmlDocument"/>. The nodes in the
        /// result belong to the copy (Xerces DOM nodes).</summary>
        public IReadOnlyList<object> Evaluate(XmlDocument document, IDictionary<string, object>? variables = null)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }
            return Run(XmlDocumentConverter.ToXercesDocument(document), null, variables);
        }

        /// <summary>The single item of the result, converted to <typeparamref name="T"/>
        /// (<see cref="Convert.ChangeType(object, Type, IFormatProvider)"/> when it is not one already);
        /// <c>default</c> for an empty result. Throws <see cref="XercesXPath2Exception"/> when there is
        /// more than one item.</summary>
        public T? EvaluateScalar<T>(Document document, IDictionary<string, object>? variables = null)
        {
            return Single<T>(Evaluate(document, variables));
        }

        /// <summary>The single item of the result for a context node, converted to <typeparamref name="T"/>.</summary>
        public T? EvaluateScalar<T>(Node contextNode, IDictionary<string, object>? variables = null)
        {
            return Single<T>(Evaluate(contextNode, variables));
        }

        /// <summary>The single item of the result over an <see cref="XmlDocument"/>, converted to <typeparamref name="T"/>.</summary>
        public T? EvaluateScalar<T>(XmlDocument document, IDictionary<string, object>? variables = null)
        {
            return Single<T>(Evaluate(document, variables));
        }

        /// <summary>The expression text.</summary>
        public override string ToString() => Expression;

        private T? Single<T>(IReadOnlyList<object> items)
        {
            if (items.Count == 0)
            {
                return default(T);
            }
            if (items.Count > 1)
            {
                throw new XercesXPath2Exception(Expression, "The result has " + items.Count + " items; one was expected.");
            }
            object item = items[0];
            if (item is T typed)
            {
                return typed;
            }
            Type target = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            if (item is BigInteger big)
            {
                item = (decimal)big;
            }
            return (T)Convert.ChangeType(item, target, CultureInfo.InvariantCulture);
        }

        private DefaultDynamicContext CreateContext(Document? document)
        {
            var context = new DefaultDynamicContext(null, document);
            foreach (KeyValuePair<string, string> binding in fNamespaces)
            {
                context.Add_namespace(binding.Key, binding.Value);
            }
            context.Add_function_library(new FnFunctionLibrary());
            context.Add_function_library(new XSCtrLibrary());
            foreach (string name in fVariables)
            {
                context.Add_variable(new XPathQName(name));
            }
            return context;
        }

        private IReadOnlyList<object> Run(Document document, Node? contextNode, IDictionary<string, object>? variables)
        {
            try
            {
                DefaultDynamicContext context = CreateContext(document);
                if (variables != null)
                {
                    foreach (KeyValuePair<string, object> variable in variables)
                    {
                        if (Array.IndexOf(fVariables, variable.Key) < 0)
                        {
                            throw new ArgumentException("The variable $" + variable.Key + " was not declared when the expression was compiled.", nameof(variables));
                        }
                        context.Set_variable(new XPathQName(variable.Key), ToXPath(variable.Value));
                    }
                }
                new StaticNameResolver(context).Check(fXPath);
                DefaultEvaluator evaluator = contextNode == null ? new DefaultEvaluator(context, document) : new DefaultEvaluator(context, document, contextNode);
                ResultSequence sequence = evaluator.Evaluate(fXPath);
                var items = new List<object>(sequence.Size());
                for (int i = 0; i < sequence.Size(); i++)
                {
                    items.Add(FromXPath(sequence.Get(i)));
                }
                return items.AsReadOnly();
            }
            catch (XPathException e)
            {
                throw new XercesXPath2Exception(Expression, e);
            }
        }

        private static AnyType? ToXPath(object? value)
        {
            switch (value)
            {
                case null:
                    return null;
                case AnyType xpathValue:
                    return xpathValue;
                case string s:
                    return new XSString(s);
                case bool b:
                    return new XSBoolean(b);
                case int i:
                    return new XSInteger(new BigInteger(i));
                case long l:
                    return new XSInteger(new BigInteger(l));
                case BigInteger big:
                    return new XSInteger(big);
                case decimal d:
                    return new XSDecimal(d.ToString(CultureInfo.InvariantCulture));
                case double d:
                    return new XSDouble(d);
                case float f:
                    return new XSFloat(f);
                case Node node:
                    return NodeType.Dom_to_xpath(node);
                default:
                    return new XSString(Convert.ToString(value, CultureInfo.InvariantCulture));
            }
        }

        private static object FromXPath(AnyType item)
        {
            switch (item)
            {
                case NodeType node:
                    return node.Node_value();
                case XSBoolean b:
                    return b.Value();
                case XSInteger integer:
                    BigInteger value = integer.Int_value();
                    return value >= long.MinValue && value <= long.MaxValue ? (object)(long)value : value;
                case XSDecimal d:
                    return decimal.Parse(d.String_value(), NumberStyles.Float, CultureInfo.InvariantCulture);
                case XSDouble d:
                    return d.Double_value();
                case XSFloat f:
                    return f.Float_value();
                default:
                    return item.String_value();
            }
        }
    }

    /// <summary>An XPath 2.0 expression could not be compiled or evaluated.</summary>
    [Serializable]
    public class XercesXPath2Exception : Exception
    {
        internal XercesXPath2Exception(string expression, XPathException inner)
            : base(Describe(expression, inner), inner)
        {
            Expression = expression;
            ErrorCode = (inner as DynamicError)?.Code() ?? (inner as StaticError)?.Code();
        }

        internal XercesXPath2Exception(string expression, string message) : base(message)
        {
            Expression = expression;
        }

        /// <summary>The expression.</summary>
        public string Expression { get; }

        /// <summary>The XPath error code (for example <c>XPST0008</c>), when there is one.</summary>
        public string? ErrorCode { get; }

        private static string Describe(string expression, XPathException e)
        {
            string reason = e.Reason() ?? e.Message;
            return "XPath 2.0 expression '" + expression + "': " + reason;
        }
    }
}
