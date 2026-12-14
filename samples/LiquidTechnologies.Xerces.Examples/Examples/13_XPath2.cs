/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 13, XPath 2.0.

using System;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.SystemXml;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// XPath 2.0 (the engine XML Schema 1.1 uses for assertions): compile an expression once, evaluate it
    /// over documents, and get .NET values back (strings, numbers, booleans, DOM nodes).
    /// </summary>
    public static class XPath2Example
    {
        public static void Run()
        {
            Document persons = XercesDom.Load(Program.Data("persons.xml"));
            var ns = new Dictionary<string, string> { ["p"] = "urn:example:persons" };

            // A number
            long londoners = XercesXPath2Expression.Compile("count(//p:person[p:city = 'London'])", ns)
                .EvaluateScalar<long>(persons);
            Console.WriteLine("Londoners: " + londoners);

            // A sequence of strings, with XPath 2.0 functions and a typed comparison on xs:date
            IReadOnlyList<object> names = XercesXPath2Expression.Compile(
                "for $p in //p:person[xs:date(@born) lt xs:date('1900-01-01')] return upper-case($p/p:name)", ns)
                .Evaluate(persons);
            Console.WriteLine("Born before 1900: " + string.Join(", ", names));

            // A variable, and DOM nodes in the result
            XercesXPath2Expression inCity = XercesXPath2Expression.Compile(
                "//p:person[p:city = $city]", ns, variables: new[] { "city" });
            foreach (Element person in inCity.Evaluate(persons, new Dictionary<string, object> { ["city"] = "New York" }))
            {
                Console.WriteLine($"In New York: person {person.GetAttribute("id")}, {person.FirstChild.TextContent}");
            }

            // Errors are XercesXPath2Exception, with the XPath error code
            try
            {
                XercesXPath2Expression.Compile("xs:integer('twelve')").Evaluate(persons);
            }
            catch (XercesXPath2Exception e)
            {
                Console.WriteLine($"{e.ErrorCode}: {e.Message}");
            }
        }
    }
}
