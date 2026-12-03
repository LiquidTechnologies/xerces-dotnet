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
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace LiquidTechnologies.Xerces.Compat
{
    /// <summary>
    /// Replacement for the parts of <c>java.lang.System</c> used by Xerces: a process-wide,
    /// thread-safe system property table (seeded with the standard Java keys Xerces reads) and
    /// the time functions.
    /// </summary>
    public static class JavaSystem
    {
        private static readonly object fLock = new object();
        private static readonly Dictionary<string, string> fProperties = CreateDefaults();
        private static readonly Stopwatch fNanoClock = Stopwatch.StartNew();
        private static readonly long fNanoBase = DateTime.UtcNow.Ticks * 100L;

        private static Dictionary<string, string> CreateDefaults()
        {
            var p = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["line.separator"] = Environment.NewLine,
                ["file.separator"] = Path.DirectorySeparatorChar.ToString(),
                ["path.separator"] = Path.PathSeparator.ToString(),
                ["user.dir"] = Environment.CurrentDirectory,
                ["java.version"] = "1.8",
                ["file.encoding"] = "UTF-8",
            };
            return p;
        }

        /// <summary>Gets a system property, or <c>null</c> if it is not set.</summary>
        public static string GetProperty(string key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }
            lock (fLock)
            {
                if (key == "user.dir")
                {
                    // Java reads this once at startup; tests change the current directory, so track it.
                    return Environment.CurrentDirectory;
                }
                return fProperties.TryGetValue(key, out string value) ? value : null;
            }
        }

        /// <summary>Gets a system property, or <paramref name="def"/> if it is not set.</summary>
        public static string GetProperty(string key, string def)
        {
            return GetProperty(key) ?? def;
        }

        /// <summary>Sets a system property and returns its previous value.</summary>
        public static string SetProperty(string key, string value)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }
            lock (fLock)
            {
                fProperties.TryGetValue(key, out string old);
                fProperties[key] = value;
                return old;
            }
        }

        /// <summary>Removes a system property and returns its previous value.</summary>
        public static string ClearProperty(string key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }
            lock (fLock)
            {
                if (fProperties.TryGetValue(key, out string old))
                {
                    fProperties.Remove(key);
                }
                return old;
            }
        }

        /// <summary>Returns a snapshot copy of all system properties.</summary>
        public static IDictionary<string, string> GetProperties()
        {
            lock (fLock)
            {
                return new Dictionary<string, string>(fProperties, StringComparer.Ordinal);
            }
        }

        /// <summary>Milliseconds since 1970-01-01T00:00:00Z.</summary>
        public static long CurrentTimeMillis()
        {
            return (DateTime.UtcNow.Ticks - JavaDate.EpochTicks) / TimeSpan.TicksPerMillisecond;
        }

        /// <summary>A monotonic nanosecond clock (only differences are meaningful).</summary>
        public static long NanoTime()
        {
            return fNanoBase + (long)(fNanoClock.ElapsedTicks * (1.0e9 / Stopwatch.Frequency));
        }

        /// <summary>The identity hash code of an object (<c>System.identityHashCode</c>).</summary>
        public static int IdentityHashCode(object o)
        {
            return o == null ? 0 : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o);
        }
    }
}
