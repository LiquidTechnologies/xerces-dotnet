/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *      http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using System;
using System.Collections.Concurrent;
using System.Reflection;
using System.Text;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Replacement for <c>Class.forName</c> / <c>newInstance</c> and the JAXP
    /// <c>FactoryFinder</c>/<c>ObjectFactory</c> mechanism.
    /// </summary>
    /// <remarks>
    /// Xerces and JAXP name implementation classes by their Java class name, both in code
    /// (default implementations) and in configuration (system properties such as
    /// <c>javax.xml.parsers.DocumentBuilderFactory</c>). This class resolves such a name to a .NET
    /// type:
    /// <list type="number">
    /// <item>names registered with <see cref="Register(string, Func{object})"/>;</item>
    /// <item>the name mapped with the port's namespace rules (<c>org.apache.</c> → <c>LiquidTechnologies.</c>,
    /// other packages → <c>LiquidTechnologies.Xerces.Apis.</c>, PascalCase segments) and looked up in loaded
    /// assemblies and the port's own assemblies;</item>
    /// <item>the name used as a .NET type name (assembly-qualified or not).</item>
    /// </list>
    /// </remarks>
    public static class JavaClass
    {
        private static readonly string[] KnownAssemblies =
        {
            "LiquidTechnologies.Xerces", "LiquidTechnologies.Xerces.Apis", "LiquidTechnologies.Xerces.Compat",
            "LiquidTechnologies.Xerces.SystemXml",
        };

        private static readonly ConcurrentDictionary<string, Func<object>> fFactories =
            new ConcurrentDictionary<string, Func<object>>(StringComparer.Ordinal);

        private static readonly ConcurrentDictionary<string, Type> fTypes =
            new ConcurrentDictionary<string, Type>(StringComparer.Ordinal);

        /// <summary>Registers a factory for a Java class name (or any name).</summary>
        public static void Register(string className, Func<object> factory)
        {
            fFactories[className] = factory ?? throw new ArgumentNullException(nameof(factory));
        }

        /// <summary>Registers a .NET type for a Java class name (or any name).</summary>
        public static void Register(string className, Type type)
        {
            fTypes[className] = type ?? throw new ArgumentNullException(nameof(type));
        }

        /// <summary>
        /// Maps a Java class name to the .NET full type name produced by the port's naming rules,
        /// e.g. <c>org.apache.xerces.jaxp.DocumentBuilderFactoryImpl</c> →
        /// <c>LiquidTechnologies.Xerces.Jaxp.DocumentBuilderFactoryImpl</c>, and
        /// <c>org.apache.xerces.util.ObjectFactory$ConfigurationError</c> → <c>...ObjectFactory+ConfigurationError</c>.
        /// </summary>
        public static string MapJavaName(string javaClassName)
        {
            if (string.IsNullOrEmpty(javaClassName))
            {
                return javaClassName;
            }
            string[] parts = javaClassName.Split('.');
            int typeIndex = parts.Length - 1;
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length > 0 && char.IsUpper(parts[i][0]))
                {
                    typeIndex = i;
                    break;
                }
            }
            var sb = new StringBuilder();
            int start = 0;
            if (parts.Length > 2 && parts[0] == "org" && parts[1] == "apache")
            {
                sb.Append("LiquidTechnologies");
                start = 2;
            }
            else
            {
                sb.Append("LiquidTechnologies.Xerces.Apis");
            }
            for (int i = start; i < typeIndex; i++)
            {
                sb.Append('.');
                sb.Append(char.ToUpperInvariant(parts[i][0]));
                sb.Append(parts[i], 1, parts[i].Length - 1);
            }
            for (int i = typeIndex; i < parts.Length; i++)
            {
                sb.Append(i == typeIndex ? '.' : '+');
                sb.Append(parts[i].Replace('$', '+'));
            }
            return sb.ToString();
        }

        /// <summary>
        /// Resolves a class name to a type (<c>Class.forName</c>).
        /// </summary>
        /// <exception cref="TypeLoadException">if no type can be found.</exception>
        public static Type ForName(string className)
        {
            Type? t = TryForName(className);
            if (t == null)
            {
                throw new TypeLoadException("Class not found: " + className);
            }
            return t;
        }

        /// <summary>Resolves a class name to a type, or returns <c>null</c>.</summary>
        public static Type? TryForName(string className)
        {
            if (string.IsNullOrEmpty(className))
            {
                return null;
            }
            if (fTypes.TryGetValue(className, out Type cached))
            {
                return cached;
            }
            Type? t = Lookup(MapJavaName(className)) ?? Lookup(className);
            if (t != null)
            {
                fTypes[className] = t;
            }
            return t;
        }

        /// <summary>
        /// Creates an instance of the named class with its public parameterless constructor
        /// (<c>Class.forName(name).newInstance()</c>).
        /// </summary>
        public static object NewInstance(string className)
        {
            if (fFactories.TryGetValue(className, out Func<object> factory))
            {
                return factory();
            }
            Type t = ForName(className);
            return NewInstance(t);
        }

        /// <summary>Creates an instance of a type with its parameterless constructor.</summary>
        public static object NewInstance(Type type)
        {
            try
            {
                return Activator.CreateInstance(type);
            }
            catch (TargetInvocationException e) when (e.InnerException != null)
            {
                throw e.InnerException;
            }
        }

        private static Type? Lookup(string typeName)
        {
            Type t = Type.GetType(typeName, false);
            if (t != null)
            {
                return t;
            }
            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
            {
                t = a.GetType(typeName, false);
                if (t != null)
                {
                    return t;
                }
            }
            foreach (string name in KnownAssemblies)
            {
                Assembly a;
                try
                {
                    a = Assembly.Load(new AssemblyName(name));
                }
                catch (Exception)
                {
                    continue;
                }
                t = a.GetType(typeName, false);
                if (t != null)
                {
                    return t;
                }
            }
            return null;
        }
    }
}
