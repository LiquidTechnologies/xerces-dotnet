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
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/apache/xerces/impl/Version.java, commit 12a1d295).

using System;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>This class defines the version number of the parser.</summary>
    public class Version
    {
        //
        // Data
        //
        /// <summary>Version string.</summary>
        [Obsolete("getVersion() should be used instead.")]
        public static string fVersion = BuildVersion.Value;  // PORT: set by the build (LiquidTechnologies.Xerces.csproj)

        private const string fImmutableVersion = BuildVersion.Value;  // PORT: set by the build

        // public methods
        
        /* Print out the version information.
        * @return the version of the parser.
        */
        public static string GetVersion()
        {
            return fImmutableVersion;
        }

        // getVersion():  String
        
        //
        // MAIN
        //
        /// <summary>
        /// Prints out the version number to System.out. This is needed
        /// for the build system.
        /// </summary>
        public static void Main(string[] argv)
        {
            Console.Out.WriteLine(fVersion);
        }
    }
}
