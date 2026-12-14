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
// (scd/BaseTest.java, XML Schema 1.1 merge commit 12a1d295).

using System;
using System.Collections;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Bootstrap;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Scd;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Tests.Scd
{
    /// <summary>
    /// Loads a schema and resolves schema component designators against it, printing the components
    /// found (a helper of the SCD tests, not a test itself).
    /// </summary>
    public class BaseTest : DOMErrorHandler
    {
        private SCDResolver resolver;

        private BaseTest()
        {
        }

        public BaseTest(string URI)
        {
            resolver = new SCDResolver(CreateXSModel(URI));
        }

        private XSModel CreateXSModel(string URI)
        {
            try {
                DOMImplementationRegistry registry = DOMImplementationRegistry.NewInstance();
                XSImplementation impl = (XSImplementation) registry.GetDOMImplementation("XS-Loader");
                XSLoader schemaLoader = impl.CreateXSLoader(null);
                DOMConfiguration config = schemaLoader.Config;
                // create Error Handler
                DOMErrorHandler errorHandler = new BaseTest();
                // set error handler
                config.SetParameter("error-handler", errorHandler);
                // set validation feature
                config.SetParameter("validate", true);
                // parse document
                Console.Out.WriteLine("Parsing " + URI + "...");
                return schemaLoader.LoadURI(URI);
            } catch (Exception e) {
                e.PrintStackTrace();
            }
            return null;
        }

        /// <summary>Test method for <see cref="SCDResolver.Resolve(string)"/>.</summary>
        public virtual XSObjectList TestResolveString(string s)
        {
            try {
                XSObjectList result = resolver.Resolve(s);
                PrintComps(result);
                return result;
            } catch (SCDException e) {
                Console.Error.WriteLine(e.Key);
                e.PrintStackTrace();
            }
            return new XSObjectListImpl();
        }

        /// <summary>Test method for <see cref="SCDResolver.Resolve(string, NamespaceContext)"/>.</summary>
        public virtual XSObjectList TestResolveStringNamespaceContext(string s, NamespaceContext nc)
        {
            try {
                XSObjectList result = resolver.Resolve(s, nc);
                PrintComps(result);
                return result;
            } catch (SCDException e) {
                Console.Error.WriteLine(e.Key);
                e.PrintStackTrace();
            }
            return new XSObjectListImpl();
        }

        /// <summary>Test method for <see cref="SCDResolver.Resolve(string, NamespaceContext, XSObject)"/>.</summary>
        public virtual XSObjectList TestResolveStringNamespaceContextXSObject(string s, NamespaceContext nc, XSObject comp)
        {
            try {
                XSObjectList result = resolver.Resolve(s, nc, comp);
                PrintComps(result);
                return result;
            } catch (SCDException e) {
                Console.Error.WriteLine(e.Key);
                e.PrintStackTrace();
            }
            return new XSObjectListImpl();
        }

        /// <summary>Test method for <see cref="SCDResolver.Resolve(string, XSObject)"/>.</summary>
        public virtual XSObjectList TestResolveStringXSObject(string s, XSObject comp)
        {
            try {
                XSObjectList result = resolver.Resolve(s, comp);
                PrintComps(result);
                return result;
            } catch (SCDException e) {
                Console.Error.WriteLine(e.Key);
                e.PrintStackTrace();
            }
            return new XSObjectListImpl();
        }

        private static readonly string[] typeNames = {"", "ATTRIBUTE_DECLARATION", "ELEMENT_DECLARATION", "TYPE_DEFINITION",
        "ATTRIBUTE_USE", "ATTRIBUTE_GROUP", "MODEL_GROUP_DEFINITION", "MODEL_GROUP", "PARTICLE", "WILDCARD",
        "IDENTITY_CONSTRAINT", "NOTATION_DECLARATION", "ANNOTATION", "FACET", "MULTIVALUE_FACET"};

        public static void PrintComps(IList comps)
        {
            Console.Out.WriteLine("\n{"+comps.Count+"} resulting components###\n[");
            for (int i = 0; i < comps.Count; ++i) { // TODO: this fails if the type is a Particle
                // PORT: JavaString.ValueOf writes a null namespace as "null", as Java's string concatenation does
                Console.Out.WriteLine("  " + typeNames[((XSObject)comps[i]).Type]
                                                    + " {" + JavaString.ValueOf(((XSObject)comps[i]).Namespace) + ", "+ ((XSObject)comps[i]).Name+"}");
            }
            Console.Out.WriteLine("]");
        }

        public virtual bool HandleError(DOMError error)
        {
            short severity = error.Severity;
            if (severity == DOMErrorConstants.SEVERITY_ERROR) {
                Console.Out.WriteLine("[SCD-Error]: " + error.Message);
            }

            if (severity == DOMErrorConstants.SEVERITY_WARNING) {
                Console.Out.WriteLine("[SCD-Warning]: " + error.Message);
            }
            return true;
        }
    }
}
