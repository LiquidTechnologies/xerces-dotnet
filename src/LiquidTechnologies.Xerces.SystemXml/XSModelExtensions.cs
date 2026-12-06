/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Collections.Generic;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.SystemXml
{
    /// <summary>
    /// LINQ-friendly access to a Xerces schema component model (<see cref="XSModel"/>): the global
    /// components of each kind as typed sequences, instead of <c>GetComponents(short)</c>, casts and index
    /// loops.
    /// </summary>
    /// <example>
    /// <code>
    /// foreach (XSElementDeclaration e in schemaSet.Model.ElementDeclarations())
    ///     Console.WriteLine(e.Name + ": " + e.TypeDefinition.Name);
    /// </code>
    /// </example>
    public static class XSModelExtensions
    {
        /// <summary>The global element declarations.</summary>
        public static IEnumerable<XSElementDeclaration> ElementDeclarations(this XSModel model)
        {
            return Components<XSElementDeclaration>(model, XSConstants.ELEMENT_DECLARATION);
        }

        /// <summary>The global attribute declarations.</summary>
        public static IEnumerable<XSAttributeDeclaration> AttributeDeclarations(this XSModel model)
        {
            return Components<XSAttributeDeclaration>(model, XSConstants.ATTRIBUTE_DECLARATION);
        }

        /// <summary>The global type definitions, simple and complex, including the built-in types of the
        /// XML Schema namespace.</summary>
        public static IEnumerable<XSTypeDefinition> TypeDefinitions(this XSModel model)
        {
            return Components<XSTypeDefinition>(model, XSConstants.TYPE_DEFINITION);
        }

        /// <summary>The global complex type definitions.</summary>
        public static IEnumerable<XSComplexTypeDefinition> ComplexTypeDefinitions(this XSModel model)
        {
            return Components<XSComplexTypeDefinition>(model, XSTypeDefinitionConstants.COMPLEX_TYPE);
        }

        /// <summary>The global simple type definitions, including the built-in types.</summary>
        public static IEnumerable<XSSimpleTypeDefinition> SimpleTypeDefinitions(this XSModel model)
        {
            return Components<XSSimpleTypeDefinition>(model, XSTypeDefinitionConstants.SIMPLE_TYPE);
        }

        /// <summary>The named model groups (<c>xs:group</c>).</summary>
        public static IEnumerable<XSModelGroupDefinition> ModelGroupDefinitions(this XSModel model)
        {
            return Components<XSModelGroupDefinition>(model, XSConstants.MODEL_GROUP_DEFINITION);
        }

        /// <summary>The attribute groups (<c>xs:attributeGroup</c>).</summary>
        public static IEnumerable<XSAttributeGroupDefinition> AttributeGroupDefinitions(this XSModel model)
        {
            return Components<XSAttributeGroupDefinition>(model, XSConstants.ATTRIBUTE_GROUP);
        }

        /// <summary>The global components of a kind (an <see cref="XSConstants"/> or
        /// <see cref="XSTypeDefinitionConstants"/> value).</summary>
        public static IEnumerable<T> Components<T>(this XSModel model, short kind) where T : XSObject
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }
            return model.GetComponents(kind).AsEnumerable<T>();
        }

        /// <summary>The items of a component map, typed.</summary>
        public static IEnumerable<T> AsEnumerable<T>(this XSNamedMap map) where T : XSObject
        {
            if (map == null)
            {
                yield break;
            }
            for (int i = 0; i < map.Length; i++)
            {
                yield return (T)map.Item(i);
            }
        }

        /// <summary>The items of a component list (particles, attribute uses, facets, annotations...), typed.</summary>
        public static IEnumerable<T> AsEnumerable<T>(this XSObjectList list) where T : XSObject
        {
            if (list == null)
            {
                yield break;
            }
            for (int i = 0; i < list.Length; i++)
            {
                yield return (T)list.Item(i);
            }
        }
    }
}
