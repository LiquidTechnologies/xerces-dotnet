/*
 * Copyright (c) 2004 World Wide Web Consortium,
 *
 * (Massachusetts Institute of Technology, European Research Consortium for
 * Informatics and Mathematics, Keio University). All Rights Reserved. This
 * work is distributed under the W3C(r) Software License [1] in the hope that
 * it will be useful, but WITHOUT ANY WARRANTY; without even the implied
 * warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
 *
 * [1] http://www.w3.org/Consortium/Legal/2002/copyright-software-20021231
 */
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (org/w3c/dom/bootstrap/DOMImplementationRegistry.java, commit 12a1d295).

using System;
using System.Collections;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Bootstrap
{
    /// <summary>
    /// A factory that enables applications to obtain instances of
    /// <c>DOMImplementation</c>.
    ///
    ///
    /// Example:
    ///
    ///
    /// <pre class='example'>
    ///  // get an instance of the DOMImplementation registry
    ///  DOMImplementationRegistry registry =
    ///       DOMImplementationRegistry.newInstance();
    ///  // get a DOM implementation the Level 3 XML module
    ///  DOMImplementation domImpl =
    ///       registry.getDOMImplementation("XML 3.0");
    /// </pre>
    ///
    ///
    /// This provides an application with an implementation-independent starting
    /// point. DOM implementations may modify this class to meet new security
    /// standards or to provide *additional* fallbacks for the list of
    /// DOMImplementationSources.
    ///
    /// </summary>
    /// <seealso cref="DOMImplementation"/>
    /// <seealso cref="DOMImplementationSource"/>
    public sealed class DOMImplementationRegistry
    {
        /// <summary>
        /// The system property to specify the
        /// DOMImplementationSource class names.
        /// </summary>
        public const string PROPERTY = "org.w3c.dom.DOMImplementationSourceList";

        /// <summary>Default columns per line.</summary>
        private const int DEFAULT_LINE_LENGTH = 80;

        /// <summary>Default DOMImplementationSource.</summary>
        private const string DEFAULT_DOM_IMPLEMENTATION_SOURCE = "org.apache.xerces.dom.DOMXSImplementationSourceImpl";

        /// <summary>The list of DOMImplementationSources.</summary>
        private ArrayList sources;

        /// <summary>Private constructor.</summary>
        /// <param name="srcs">Vector List of DOMImplementationSources</param>
        private DOMImplementationRegistry(ArrayList srcs)
        {
            sources = srcs;
        }

        /// <summary>
        /// Obtain a new instance of a <c>DOMImplementationRegistry</c>.
        ///
        ///
        /// The <c>DOMImplementationRegistry</c> is initialized by the
        /// application or the implementation, depending on the context, by
        /// first checking the value of the Java system property
        /// <c>org.w3c.dom.DOMImplementationSourceList</c> and
        /// the the service provider whose contents are at
        /// "<c>META-INF/services/org.w3c.dom.DOMImplementationSourceList</c>"
        /// The value of this property is a white-space separated list of
        /// names of availables classes implementing the
        /// <c>DOMImplementationSource</c> interface. Each class listed
        /// in the class name list is instantiated and any exceptions
        /// encountered are thrown to the application.
        /// </summary>
        /// <returns>an initialized instance of DOMImplementationRegistry</returns>
        /// <exception cref="TypeLoadException">If any specified class can not be found</exception>
        /// <exception cref="MissingMethodException">If any specified class is an interface or abstract class</exception>
        /// <exception cref="MemberAccessException">If the default constructor of a specified class is not accessible</exception>
        /// <exception cref="InvalidCastException">
        /// If any specified class does not implement
        /// <c>DOMImplementationSource</c>
        /// </exception>
        public static DOMImplementationRegistry NewInstance()
        {
            ArrayList sources = new ArrayList();

            // PORT: no class loaders or META-INF/services; the system property or the default is used.
            string? p = JavaSystem.GetProperty(PROPERTY);
            if (p == null || p.Length == 0) {
                p = DEFAULT_DOM_IMPLEMENTATION_SOURCE;
            }
            foreach (string sourceName in p.Split(new[] { ' ', '\t', '\n', '\r', '\f' }, StringSplitOptions.RemoveEmptyEntries)) {
                DOMImplementationSource source =
                    (DOMImplementationSource) JavaClass.NewInstance(sourceName);
                sources.Add(source);
            }
            return new DOMImplementationRegistry(sources);
        }

        /// <summary>
        /// Return the first implementation that has the desired
        /// features, or <c>null</c> if none is found.
        /// </summary>
        /// <param name="features">
        /// A string that specifies which features are required. This is
        ///            a space separated list in which each feature is specified by
        ///            its name optionally followed by a space and a version number.
        ///            This is something like: "XML 1.0 Traversal +Events 2.0"
        /// </param>
        /// <returns>
        /// An implementation that has the desired features,
        ///         or <c>null</c> if none found.
        /// </returns>
        public DOMImplementation? GetDOMImplementation(string? features)
        {
            int size = sources.Count;
            for (int i = 0; i < size; i++) {
                DOMImplementationSource source =
                    (DOMImplementationSource) sources[i];
                DOMImplementation? impl = source.GetDOMImplementation(features);
                if (impl != null) {
                    return impl;
                }
            }
            return null;
        }

        /// <summary>
        /// Return a list of implementations that support the
        /// desired features.
        /// </summary>
        /// <param name="features">
        /// A string that specifies which features are required. This is
        ///            a space separated list in which each feature is specified by
        ///            its name optionally followed by a space and a version number.
        ///            This is something like: "XML 1.0 Traversal +Events 2.0"
        /// </param>
        /// <returns>A list of DOMImplementations that support the desired features.</returns>
        public DOMImplementationList GetDOMImplementationList(string? features)
        {
            ArrayList implementations = new ArrayList();
            int size = sources.Count;
            for (int i = 0; i < size; i++) {
                DOMImplementationSource source =
                    (DOMImplementationSource) sources[i];
                DOMImplementationList impls =
                    source.GetDOMImplementationList(features);
                for (int j = 0; j < impls.Length; j++) {
                    DOMImplementation? impl = impls.Item(j);
                    implementations.Add(impl);
                }
            }
            return new ImplementationList(implementations);
        }

        /// <summary>The <see cref="DOMImplementationList"/> returned by <see cref="GetDOMImplementationList"/>.</summary>
        private sealed class ImplementationList : DOMImplementationList
        {
            private readonly ArrayList implementations;

            internal ImplementationList(ArrayList implementations)
            {
                this.implementations = implementations;
            }

            public DOMImplementation? Item(int index)
            {
                if (index >= 0 && index < implementations.Count) {
                    return (DOMImplementation) implementations[index];
                }
                return null;
            }

            public int Length => implementations.Count;
        }

        /// <summary>Register an implementation.</summary>
        /// <param name="s">The source to be registered, may not be <c>null</c></param>
        public void AddSource(DOMImplementationSource s)
        {
            if (s == null) {
                throw new NullReferenceException();
            }
            if (!sources.Contains(s)) {
                sources.Add(s);
            }
        }
    }
}
