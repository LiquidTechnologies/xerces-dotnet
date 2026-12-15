/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements.  See the NOTICE file distributed with
 * this work for additional information regarding copyright ownership.
 * The ASF licenses this file to You under the Apache License, Version 2.0
 * (the "License"); you may not use this file except in compliance with
 * the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// $Id: DocumentBuilderFactory.java 884950 2009-11-27 18:46:18Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/parsers/DocumentBuilderFactory.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers
{
    /// <summary>
    /// Defines a factory API that enables applications to obtain a
    /// parser that produces DOM object trees from XML documents.
    /// </summary>
    public abstract class DocumentBuilderFactory
    {
        private bool validating = false;

        private bool namespaceAware = false;

        private bool whitespace = false;

        private bool expandEntityRef = true;

        private bool ignoreComments = false;

        private bool coalescing = false;

        protected internal DocumentBuilderFactory()
        {
        }

        /// <summary>
        /// Obtain a new instance of a
        /// <c>DocumentBuilderFactory</c>. This static method creates
        /// a new factory instance.
        /// This method uses the following ordered lookup procedure to determine
        /// the <c>DocumentBuilderFactory</c> implementation class to
        /// load:
        /// <ul>
        /// <li>
        /// Use the <c>javax.xml.parsers.DocumentBuilderFactory</c> system
        /// property.
        /// </li>
        /// <li>
        /// Use the properties file "lib/jaxp.properties" in the JRE directory.
        /// This configuration file is in standard <c>java.util.Properties
        /// </c> format and contains the fully qualified name of the
        /// implementation class with the key being the system property defined
        /// above.
        ///
        /// The jaxp.properties file is read only once by the JAXP implementation
        /// and it's values are then cached for future use.  If the file does not exist
        /// when the first attempt is made to read from it, no further attempts are
        /// made to check for its existence.  It is not possible to change the value
        /// of any property in jaxp.properties after it has been read for the first time.
        /// </li>
        /// <li>
        /// Use the Services API (as detailed in the JAR specification), if
        /// available, to determine the classname. The Services API will look
        /// for a classname in the file
        /// <c>META-INF/services/javax.xml.parsers.DocumentBuilderFactory</c>
        /// in jars available to the runtime.
        /// </li>
        /// <li>
        /// Platform default <c>DocumentBuilderFactory</c> instance.
        /// </li>
        /// </ul>
        ///
        /// Once an application has obtained a reference to a
        /// <c>DocumentBuilderFactory</c> it can use the factory to
        /// configure and obtain parser instances.
        ///
        ///
        /// <h2>Tip for Trouble-shooting</h2>
        /// Setting the <c>jaxp.debug</c> system property will cause
        /// this method to print a lot of debug messages
        /// to <c>System.err</c> about what it is doing and where it is looking at.
        ///
        ///  If you have problems loading <see cref="DocumentBuilder"/>s, try:
        /// <pre>
        /// java -Djaxp.debug=1 YourProgram ....
        /// </pre>
        /// </summary>
        /// <returns>New instance of a <c>DocumentBuilderFactory</c></returns>
        /// <exception cref="FactoryConfigurationError">
        /// if the implementation is not
        /// available or cannot be instantiated.
        /// </exception>
        public static DocumentBuilderFactory NewInstance()
        {
            try {
                return (DocumentBuilderFactory) FactoryFinder.Find(
                    /* The default property name according to the JAXP spec */
                    "javax.xml.parsers.DocumentBuilderFactory",
                    /* The fallback implementation class name */
                    "org.apache.xerces.jaxp.DocumentBuilderFactoryImpl");
            }
            catch (FactoryFinder.ConfigurationError e) {
                throw new FactoryConfigurationError(e.Exception, e.Message);
            }
        }

        /// <returns>New instance of a <c>DocumentBuilderFactory</c></returns>
        /// <exception cref="FactoryConfigurationError">
        /// if the implementation is not
        /// available or cannot be instantiated.
        /// </exception>
        public static DocumentBuilderFactory NewInstance(string factoryClassName, object? classLoader)
        {
            if (factoryClassName == null) {
                throw new FactoryConfigurationError("factoryClassName cannot be null.");
            }
            if (classLoader == null) {
                classLoader = SecuritySupport.GetContextClassLoader();
            }
            try {
                return (DocumentBuilderFactory) FactoryFinder.NewInstance(factoryClassName, classLoader, false);
            }
            catch (FactoryFinder.ConfigurationError e) {
                throw new FactoryConfigurationError(e.Exception, e.Message);
            }
        }

        /// <summary>
        /// Creates a new instance of a <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.DocumentBuilder"/>
        /// using the currently configured parameters.
        /// </summary>
        /// <exception cref="ParserConfigurationException">
        /// if a DocumentBuilder
        /// cannot be created which satisfies the configuration requested.
        /// </exception>
        /// <returns>A new instance of a DocumentBuilder.</returns>
        public abstract DocumentBuilder NewDocumentBuilder();

        /// <summary>
        /// Indicates whether or not the factory is configured to produce
        /// parsers which are namespace aware.
        /// </summary>
        /// <returns>
        /// true if the factory is configured to produce parsers which
        ///          are namespace aware; false otherwise.
        /// </returns>
        public virtual bool IsNamespaceAware
        {
            get
            {
                return namespaceAware;
            }
            // <summary>
            // Specifies that the parser produced by this code will
            // provide support for XML namespaces. By default the value of this is set
            // to <c>false</c>
            // </summary>
            // <param name="awareness">
            // true if the parser produced will provide support
            //                  for XML namespaces; false otherwise.
            // </param>
            set
            {
                this.namespaceAware = value;
            }
        }

        /// <summary>
        /// Indicates whether or not the factory is configured to produce
        /// parsers which validate the XML content during parse.
        /// </summary>
        /// <returns>
        /// true if the factory is configured to produce parsers
        ///          which validate the XML content during parse; false otherwise.
        /// </returns>
        public virtual bool IsValidating
        {
            get
            {
                return validating;
            }
            // <summary>
            // Specifies that the parser produced by this code will
            // validate documents as they are parsed. By default the value of this
            // is set to <c>false</c>.
            //
            //
            // Note that "the validation" here means
            // <a href="http://www.w3.org/TR/REC-xml#proc-types">a validating
            // parser</a> as defined in the XML recommendation.
            // In other words, it essentially just controls the DTD validation.
            // (except the legacy two properties defined in JAXP 1.2.
            // See <a href="#validationCompatibility">here</a> for more details.)
            //
            //
            //
            // To use modern schema languages such as W3C XML Schema or
            // RELAX NG instead of DTD, you can configure your parser to be
            // a non-validating parser by leaving the <see cref="SetValidating"/>
            // method <c>false</c>, then use the <see cref="SetSchema"/>
            // method to associate a schema to a parser.
            //
            // </summary>
            // <param name="validating">
            // true if the parser produced will validate documents
            //                   as they are parsed; false otherwise.
            // </param>
            set
            {
                this.validating = value;
            }
        }

        /// <summary>
        /// Indicates whether or not the factory is configured to produce
        /// parsers which ignore ignorable whitespace in element content.
        /// </summary>
        /// <returns>
        /// true if the factory is configured to produce parsers
        ///          which ignore ignorable whitespace in element content;
        ///          false otherwise.
        /// </returns>
        public virtual bool IsIgnoringElementContentWhitespace
        {
            get
            {
                return whitespace;
            }
            // <summary>
            // Specifies that the parsers created by this  factory must eliminate
            // whitespace in element content (sometimes known loosely as
            // 'ignorable whitespace') when parsing XML documents (see XML Rec
            // 2.10). Note that only whitespace which is directly contained within
            // element content that has an element only content model (see XML
            // Rec 3.2.1) will be eliminated. Due to reliance on the content model
            // this setting requires the parser to be in validating mode. By default
            // the value of this is set to <c>false</c>.
            // </summary>
            // <param name="whitespace">
            // true if the parser created must eliminate whitespace
            //                   in the element content when parsing XML documents;
            //                   false otherwise.
            // </param>
            set
            {
                this.whitespace = value;
            }
        }

        /// <summary>
        /// Indicates whether or not the factory is configured to produce
        /// parsers which expand entity reference nodes.
        /// </summary>
        /// <returns>
        /// true if the factory is configured to produce parsers
        ///          which expand entity reference nodes; false otherwise.
        /// </returns>
        public virtual bool IsExpandEntityReferences
        {
            get
            {
                return expandEntityRef;
            }
            // <summary>
            // Specifies that the parser produced by this code will
            // expand entity reference nodes. By default the value of this is set to
            // <c>true</c>
            // </summary>
            // <param name="expandEntityRef">
            // true if the parser produced will expand entity
            //                        reference nodes; false otherwise.
            // </param>
            set
            {
                this.expandEntityRef = value;
            }
        }

        /// <summary>
        /// Indicates whether or not the factory is configured to produce
        /// parsers which ignores comments.
        /// </summary>
        /// <returns>
        /// true if the factory is configured to produce parsers
        ///          which ignores comments; false otherwise.
        /// </returns>
        public virtual bool IsIgnoringComments
        {
            get
            {
                return ignoreComments;
            }
            // <summary>
            // Specifies that the parser produced by this code will
            // ignore comments. By default the value of this is set to <c>false
            // </c>.
            // </summary>
            // <param name="ignoreComments"><c>boolean</c> value to ignore comments during processing</param>
            set
            {
                this.ignoreComments = value;
            }
        }

        /// <summary>
        /// Indicates whether or not the factory is configured to produce
        /// parsers which converts CDATA nodes to Text nodes and appends it to
        /// the adjacent (if any) Text node.
        /// </summary>
        /// <returns>
        /// true if the factory is configured to produce parsers
        ///          which converts CDATA nodes to Text nodes and appends it to
        ///          the adjacent (if any) Text node; false otherwise.
        /// </returns>
        public virtual bool IsCoalescing
        {
            get
            {
                return coalescing;
            }
            // <summary>
            // Specifies that the parser produced by this code will
            // convert CDATA nodes to Text nodes and append it to the
            // adjacent (if any) text node. By default the value of this is set to
            // <c>false</c>
            // </summary>
            // <param name="coalescing">
            // true if the parser produced will convert CDATA nodes
            //                    to Text nodes and append it to the adjacent (if any)
            //                    text node; false otherwise.
            // </param>
            set
            {
                this.coalescing = value;
            }
        }

        /// <summary>
        /// Allows the user to set specific attributes on the underlying
        /// implementation.
        /// </summary>
        /// <param name="name">The name of the attribute.</param>
        /// <param name="value">The value of the attribute.</param>
        /// <exception cref="ArgumentException">
        /// thrown if the underlying
        /// implementation doesn't recognize the attribute.
        /// </exception>
        public abstract void SetAttribute(string name, object? value);

        /// <summary>
        /// Allows the user to retrieve specific attributes on the underlying
        /// implementation.
        /// </summary>
        /// <param name="name">The name of the attribute.</param>
        /// <returns>value The value of the attribute.</returns>
        /// <exception cref="ArgumentException">
        /// thrown if the underlying
        /// implementation doesn't recognize the attribute.
        /// </exception>
        public abstract object? GetAttribute(string name);

        /// <summary>
        /// Set a feature for this <c>DocumentBuilderFactory</c> and <c>DocumentBuilder</c>s created by this factory.
        ///
        ///
        /// Feature names are fully qualified <see cref="Uri"/>s.
        /// Implementations may define their own features.
        /// An <see cref="ParserConfigurationException"/> is thrown if this <c>DocumentBuilderFactory</c> or the
        /// <c>DocumentBuilder</c>s it creates cannot support the feature.
        /// It is possible for an <c>DocumentBuilderFactory</c> to expose a feature value but be unable to change its state.
        ///
        ///
        ///
        /// All implementations are required to support the <see cref="XMLConstants.FEATURE_SECURE_PROCESSING"/> feature.
        /// When the feature is:
        /// <ul>
        ///   <li>
        ///     <c>true</c>: the implementation will limit XML processing to conform to implementation limits.
        ///     Examples include entity expansion limits and XML Schema constructs that would consume large amounts of resources.
        ///     If XML processing is limited for security reasons, it will be reported via a call to the registered
        ///    <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ErrorHandler.FatalError(SAXParseException">exception)</see>.
        ///     See <see cref="DocumentBuilder.SetErrorHandler(org.xml.sax.ErrorHandler">errorHandler)</see>.
        ///   </li>
        ///   <li>
        ///     <c>false</c>: the implementation will processing XML according to the XML specifications without
        ///     regard to possible implementation limits.
        ///   </li>
        /// </ul>
        /// </summary>
        /// <param name="name">Feature name.</param>
        /// <param name="value">Is feature state <c>true</c> or <c>false</c>.</param>
        /// <exception cref="ParserConfigurationException">
        /// if this <c>DocumentBuilderFactory</c> or the <c>DocumentBuilder</c>s
        ///   it creates cannot support this feature.
        /// </exception>
        /// <exception cref="NullReferenceException">If the <c>name</c> parameter is null.</exception>
        public abstract void SetFeature(string name, bool value);

        /// <summary>
        /// Get the state of the named feature.
        ///
        ///
        /// Feature names are fully qualified <see cref="Uri"/>s.
        /// Implementations may define their own features.
        /// An <see cref="ParserConfigurationException"/> is thrown if this <c>DocumentBuilderFactory</c> or the
        /// <c>DocumentBuilder</c>s it creates cannot support the feature.
        /// It is possible for an <c>DocumentBuilderFactory</c> to expose a feature value but be unable to change its state.
        ///
        /// </summary>
        /// <param name="name">Feature name.</param>
        /// <returns>State of the named feature.</returns>
        /// <exception cref="ParserConfigurationException">
        /// if this <c>DocumentBuilderFactory</c>
        ///   or the <c>DocumentBuilder</c>s it creates cannot support this feature.
        /// </exception>
        public abstract bool GetFeature(string name);

        /// <summary>
        /// Gets the <see cref="Schema"/> object specified through
        /// the <see cref="SetSchema(Schema">schema)</see> method.
        /// </summary>
        /// <exception cref="NotSupportedException">
        /// For backward compatibility, when implementations for
        ///      earlier versions of JAXP is used, this exception will be
        ///      thrown.
        /// </exception>
        /// <returns>
        /// the <see cref="Schema"/> object that was last set through
        ///      the <see cref="SetSchema"/> method, or null
        ///      if the method was not invoked since a <see cref="DocumentBuilderFactory"/>
        ///      is created.
        /// </returns>
        public virtual Schema? Schema
        {
            get
            {
                throw new NotSupportedException(
                    "This parser does not support specification \""
                    + JaxpInfo.SpecificationTitle
                    + "\" version \""
                    + JaxpInfo.SpecificationVersion
                    + "\""
                    );
            }
            // <summary>
            // Set the <see cref="Schema"/> to be used by parsers created
            // from this factory.
            //
            //
            // When a <see cref="Schema"/> is non-null, a parser will use a validator
            // created from it to validate documents before it passes information
            // down to the application.
            //
            // When errors are found by the validator, the parser is responsible
            // to report them to the user-specified <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ErrorHandler"/>
            // (or if the error handler is not set, ignore them or throw them), just
            // like any other errors found by the parser itself.
            // In other words, if the user-specified <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ErrorHandler"/>
            // is set, it must receive those errors, and if not, they must be
            // treated according to the implementation specific
            // default error handling rules.
            //
            //
            // A validator may modify the outcome of a parse (for example by
            // adding default values that were missing in documents), and a parser
            // is responsible to make sure that the application will receive
            // modified DOM trees.
            //
            //
            // Initially, null is set as the <see cref="Schema"/>.
            //
            //
            // This processing will take effect even if
            // the <see cref="IsValidating"/> method returns <c>false</c>.
            //
            // It is an error to use
            // the <c>http://java.sun.com/xml/jaxp/properties/schemaSource</c>
            // property and/or the <c>http://java.sun.com/xml/jaxp/properties/schemaLanguage</c>
            // property in conjunction with a <see cref="Schema"/> object.
            // Such configuration will cause a <see cref="ParserConfigurationException"/>
            // exception when the <see cref="NewDocumentBuilder"/> is invoked.
            //
            //
            // <h4>Note for implementors</h4>
            //
            // A parser must be able to work with any <see cref="Schema"/>
            // implementation. However, parsers and schemas are allowed
            // to use implementation-specific custom mechanisms
            // as long as they yield the result described in the specification.
            // </summary>
            // <param name="schema"><c>Schema</c> to use or <c>null</c> to remove a schema.</param>
            // <exception cref="NotSupportedException">
            // For backward compatibility, when implementations for
            //      earlier versions of JAXP is used, this exception will be
            //      thrown.
            // </exception>
            set
            {
                throw new NotSupportedException(
                    "This parser does not support specification \""
                    + JaxpInfo.SpecificationTitle
                    + "\" version \""
                    + JaxpInfo.SpecificationVersion
                    + "\""
                    );
            }
        }

        /// <summary>Get state of XInclude processing.</summary>
        /// <returns>current state of XInclude processing</returns>
        /// <exception cref="NotSupportedException">
        /// For backward compatibility, when implementations for
        ///      earlier versions of JAXP is used, this exception will be
        ///      thrown.
        /// </exception>
        public virtual bool IsXIncludeAware
        {
            get
            {
                throw new NotSupportedException(
                    "This parser does not support specification \""
                    + JaxpInfo.SpecificationTitle
                    + "\" version \""
                    + JaxpInfo.SpecificationVersion
                    + "\""
                    );
            }
            // <summary>
            // Set state of XInclude processing.
            //
            // If XInclude markup is found in the document instance, should it be
            // processed as specified in <a href="http://www.w3.org/TR/xinclude/">
            // XML Inclusions (XInclude) Version 1.0</a>.
            //
            // XInclude processing defaults to <c>false</c>.
            // </summary>
            // <param name="state">
            // Set XInclude processing to <c>true</c> or
            //   <c>false</c>
            // </param>
            // <exception cref="NotSupportedException">
            // For backward compatibility, when implementations for
            //      earlier versions of JAXP is used, this exception will be
            //      thrown.
            // </exception>
            set
            {
                throw new NotSupportedException(
                    "This parser does not support specification \""
                    + JaxpInfo.SpecificationTitle
                    + "\" version \""
                    + JaxpInfo.SpecificationVersion
                    + "\""
                    );
            }
        }
    }
}
