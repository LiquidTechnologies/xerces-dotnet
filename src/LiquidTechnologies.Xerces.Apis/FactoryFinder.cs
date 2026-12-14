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
// Replaces the per-package javax/xml/*/FactoryFinder.java and SecuritySupport.java copies of
// xml-commons-external (see docs/PortingConventions.md §4.5).

using System;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis
{
    /// <summary>
    /// Locates JAXP/StAX factory implementations. Replaces the Java <c>FactoryFinder</c> classes:
    /// the implementation class is taken from the system property named by the factory ID
    /// (<see cref="JavaSystem.GetProperty(string)"/>), else the fallback class name, and is
    /// resolved with <see cref="JavaClass"/>. There are no class loaders, <c>jaxp.properties</c>
    /// or <c>META-INF/services</c> lookups.
    /// </summary>
    internal static class FactoryFinder
    {
        /// <summary>Finds the implementation for <paramref name="factoryId"/>.</summary>
        /// <exception cref="ConfigurationError">if the class cannot be found or instantiated.</exception>
        internal static object Find(string factoryId, string fallbackClassName)
        {
            string? className = null;
            try
            {
                className = JavaSystem.GetProperty(factoryId);
            }
            catch (Exception)
            {
                // ignore, as in Java
            }
            if (className == null || className.Length == 0)
            {
                if (fallbackClassName == null)
                {
                    throw new ConfigurationError("Provider for " + factoryId + " cannot be found", null);
                }
                className = fallbackClassName;
            }
            return NewInstance(className, null, true);
        }

        /// <summary>Finds the implementation for <paramref name="factoryId"/> (class loader ignored).</summary>
        internal static object Find(string factoryId, object? classLoader, string fallbackClassName)
        {
            return Find(factoryId, fallbackClassName);
        }

        /// <summary>Creates an instance of the named class (class loader ignored).</summary>
        internal static object NewInstance(string className, object? classLoader)
        {
            return NewInstance(className, classLoader, true);
        }

        /// <summary>Creates an instance of the named class (class loader and fallback flag ignored).</summary>
        internal static object NewInstance(string className, object? classLoader, bool doFallback)
        {
            try
            {
                return JavaClass.NewInstance(className);
            }
            catch (TypeLoadException x)
            {
                throw new ConfigurationError("Provider " + className + " not found", x);
            }
            catch (Exception x)
            {
                throw new ConfigurationError("Provider " + className + " could not be instantiated: " + x, x);
            }
        }

        /// <summary>Error thrown when a factory cannot be found or created.</summary>
        [Serializable]
        internal sealed class ConfigurationError : Exception
        {
            internal ConfigurationError(string msg, Exception? x) : base(msg, x)
            {
                Exception = x;
            }

            /// <summary>The underlying exception, if any.</summary>
            internal Exception? Exception { get; }
        }
    }

    /// <summary>
    /// Replaces the Java <c>SecuritySupport</c> classes: there are no class loaders or security
    /// manager in the port.
    /// </summary>
    internal static class SecuritySupport
    {
        /// <summary>Always <c>null</c> (no class loaders).</summary>
        internal static object? GetContextClassLoader()
        {
            return null;
        }

        /// <summary>Reads a system property.</summary>
        internal static string? GetSystemProperty(string propName)
        {
            return JavaSystem.GetProperty(propName);
        }
    }
}
