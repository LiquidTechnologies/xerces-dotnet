/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */
// PORT-HANDWRITTEN: helper for tests that look up DOM methods by their Java names.

using System;
using System.Reflection;

namespace LiquidTechnologies.Xerces.Tests
{
    /// <summary>
    /// Finds the .NET member that a Java method name was ported to, for tests that call DOM methods
    /// by reflection (Java's <c>Class.getMethod(name, signature)</c>).
    /// </summary>
    internal static class JavaReflection
    {
        /// <summary>
        /// The method <paramref name="javaName"/> was ported to: the Pascal-case method, or, for a
        /// one-argument <c>setXxx</c>, the setter of the property <c>Xxx</c>. Null if there is none.
        /// </summary>
        public static MethodInfo GetMethod(Type type, string javaName, Type[] signature)
        {
            string name = char.ToUpperInvariant(javaName[0]) + javaName.Substring(1);
            MethodInfo method = type.GetMethod(name, signature);
            if (method == null && signature.Length == 1 && javaName.StartsWith("set", StringComparison.Ordinal))
            {
                PropertyInfo property = type.GetProperty(javaName.Substring(3), signature[0]);
                method = property?.GetSetMethod();
            }
            return method;
        }
    }
}
