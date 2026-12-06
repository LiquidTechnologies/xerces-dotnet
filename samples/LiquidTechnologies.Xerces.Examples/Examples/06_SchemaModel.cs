/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: example 6, schema loading and XSModel inspection.

using System;
using System.Linq;
using LiquidTechnologies.Xerces.SystemXml;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Examples
{
    /// <summary>
    /// The schema component model: a compiled <see cref="XercesSchemaSet"/>'s <see cref="XercesSchemaSet.Model"/>
    /// is Xerces' <see cref="XSModel"/>, the schema as declarations, types, particles and facets.
    /// <see cref="XSModelExtensions"/> lists the components as typed sequences for LINQ.
    /// </summary>
    public static class SchemaModelExample
    {
        public static void Run()
        {
            var schemas = new XercesSchemaSet();
            schemas.Add(Program.Data("order.xsd"));
            XSModel model = schemas.Model;

            foreach (XSElementDeclaration element in model.ElementDeclarations())
            {
                Console.WriteLine($"element {element.Name} ({{{element.Namespace}}})");
                var type = (XSComplexTypeDefinition)element.TypeDefinition;

                // the content: a sequence (model group) of element particles
                var sequence = (XSModelGroup)type.Particle.Term;
                foreach (XSParticle particle in sequence.Particles.AsEnumerable<XSParticle>())
                {
                    string max = particle.MaxOccursUnbounded ? "unbounded" : particle.MaxOccurs.ToString();
                    Console.WriteLine($"  child {particle.Term.Name} [{particle.MinOccurs}..{max}]");
                }
            }

            // the named types the schema defines (the model also has the built-in xs: types)
            foreach (XSTypeDefinition type in model.TypeDefinitions().Where(t => t.Namespace == "urn:example:order"))
            {
                Console.WriteLine($"type {type.Name}, derived from {type.BaseType.Name}");
            }

            var sku = model.SimpleTypeDefinitions().Single(t => t.Name == "Sku");
            Console.WriteLine("Sku pattern: " + sku.LexicalPattern.Item(0));
        }
    }
}
