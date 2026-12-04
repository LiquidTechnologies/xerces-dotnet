/*
 * Copyright Liquid Technologies.
 * Licensed under the Apache License, Version 2.0.
 */

using System;
using System.Reflection;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// The parts of <c>java.lang.reflect</c> the XPath 2.0 engine uses to pick an operator method by
    /// name (<c>FsEq</c>, <c>FsPlus</c>, ...). <c>Method</c> maps to <see cref="MethodInfo"/>,
    /// <c>InvocationTargetException</c> to <see cref="TargetInvocationException"/> and
    /// <c>NoSuchMethodException</c> to <see cref="MissingMethodException"/>.
    /// </summary>
    public static class JavaReflection
    {
        /// <summary>
        /// Java's <c>Class.getMethod(name, parameterTypes)</c>: the public method (static or instance,
        /// declared or inherited) with these parameter types. <paramref name="javaName"/> is the Java
        /// name; the port names methods with the first letter in upper case (<c>fs_eq_value</c> →
        /// <c>Fs_eq_value</c>, <c>eq</c> → <c>Eq</c>).
        /// </summary>
        /// <exception cref="MissingMethodException">there is no such method (Java's NoSuchMethodException).</exception>
        public static MethodInfo GetJavaMethod(this Type type, string javaName, params Type[] parameterTypes)
        {
            string name = javaName.Length == 0 ? javaName : char.ToUpperInvariant(javaName[0]) + javaName.Substring(1);
            MethodInfo m = type.GetMethod(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy,
                                          null, parameterTypes, null);
            if (m == null)
            {
                throw new MissingMethodException(type.FullName + "." + javaName);
            }
            return m;
        }

        /// <summary>Java's <c>Class.isInstance(o)</c>: false for null.</summary>
        public static bool IsInstance(this Type type, object o)
        {
            return o != null && type.IsInstanceOfType(o);
        }

        /// <summary>Java's <c>InvocationTargetException.getTargetException()</c>.</summary>
        public static Exception GetTargetException(this TargetInvocationException e)
        {
            return e.InnerException;
        }
    }
}
