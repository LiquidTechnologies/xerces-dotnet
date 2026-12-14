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

// $Id: SAXParserFactory.java 884950 2009-11-27 18:46:18Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/parsers/SAXParserFactory.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers
{
    /// <summary>
    /// Defines a factory API that enables applications to configure and
    /// obtain a SAX based parser to parse XML documents.
    /// </summary>
    public abstract class SAXParserFactory
    {
        /// <summary>Should Parsers be validating?</summary>
        private bool validating = false;

        /// <summary>Should Parsers be namespace aware?</summary>
        private bool namespaceAware = false;

        /// <summary>Protected constructor to force use of <see cref="NewInstance"/>.</summary>
        protected internal SAXParserFactory()
        {
        }

        /// <summary>
        /// Obtain a new instance of a <c>SAXParserFactory</c>. This
        /// static method creates a new factory instance
        /// This method uses the following ordered lookup procedure to determine
        /// the <c>SAXParserFactory</c> implementation class to
        /// load:
        /// <ul>
        /// <li>
        /// Use the <c>javax.xml.parsers.SAXParserFactory</c> system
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
        /// <c>META-INF/services/javax.xml.parsers.SAXParserFactory</c>
        /// in jars available to the runtime.
        /// </li>
        /// <li>
        /// Platform default <c>SAXParserFactory</c> instance.
        /// </li>
        /// </ul>
        ///
        /// Once an application has obtained a reference to a
        /// <c>SAXParserFactory</c> it can use the factory to
        /// configure and obtain parser instances.
        ///
        ///
        ///
        /// <h2>Tip for Trouble-shooting</h2>
        /// Setting the <c>jaxp.debug</c> system property will cause
        /// this method to print a lot of debug messages
        /// to <c>System.err</c> about what it is doing and where it is looking at.
        ///
        ///  If you have problems loading <see cref="SAXParser"/>s, try:
        /// <pre>
        /// java -Djaxp.debug=1 YourProgram ....
        /// </pre>
        /// </summary>
        /// <returns>A new instance of a SAXParserFactory.</returns>
        /// <exception cref="FactoryConfigurationError">
        /// if the implementation is
        /// not available or cannot be instantiated.
        /// </exception>
        public static SAXParserFactory NewInstance()
        {
            try {
                return (SAXParserFactory) FactoryFinder.Find(
                    /* The default property name according to the JAXP spec */
                    "javax.xml.parsers.SAXParserFactory",
                    /* The fallback implementation class name */
                    "org.apache.xerces.jaxp.SAXParserFactoryImpl");
            }
            catch (FactoryFinder.ConfigurationError e) {
                throw new FactoryConfigurationError(e.Exception, e.Message);
            }
        }

        /// <returns>A new instance of a SAXParserFactory.</returns>
        /// <exception cref="FactoryConfigurationError">
        /// if the implementation is
        /// not available or cannot be instantiated.
        /// </exception>
        public static SAXParserFactory NewInstance(string factoryClassName, object? classLoader)
        {
            if (factoryClassName == null) {
                throw new FactoryConfigurationError("factoryClassName cannot be null.");
            }
            if (classLoader == null) {
                classLoader = SecuritySupport.GetContextClassLoader();
            }
            try {
                return (SAXParserFactory) FactoryFinder.NewInstance(factoryClassName, classLoader, false);
            }
            catch (FactoryFinder.ConfigurationError e) {
                throw new FactoryConfigurationError(e.Exception, e.Message);
            }
        }

        /// <summary>
        /// Creates a new instance of a SAXParser using the currently
        /// configured factory parameters.
        /// </summary>
        /// <returns>A new instance of a SAXParser.</returns>
        /// <exception cref="ParserConfigurationException">
        /// if a parser cannot
        ///   be created which satisfies the requested configuration.
        /// </exception>
        /// <exception cref="SAXException">for SAX errors.</exception>
        public abstract SAXParser NewSAXParser();

        /// <summary>
        /// Indicates whether or not the factory is configured to produce
        /// parsers which are namespace aware.
        /// </summary>
        /// <returns>
        /// true if the factory is configured to produce
        ///         parsers which are namespace aware; false otherwise.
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
            // to <c>false</c>.
            // </summary>
            // <param name="awareness">
            // true if the parser produced by this code will
            //                  provide support for XML namespaces; false otherwise.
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
        /// true if the factory is configured to produce parsers which validate
        ///         the XML content during parse; false otherwise.
        /// </returns>
        public virtual bool IsValidating
        {
            get
            {
                return validating;
            }
            // <summary>
            // Specifies that the parser produced by this code will
            // validate documents as they are parsed. By default the value of this is
            // set to <c>false</c>.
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
            // true if the parser produced by this code will
            //                   validate documents as they are parsed; false otherwise.
            // </param>
            set
            {
                this.validating = value;
            }
        }

        /// <summary>
        /// Sets the particular feature in the underlying implementation of
        /// org.xml.sax.XMLReader.
        /// A list of the core features and properties can be found at
        /// <a href="http://www.saxproject.org/">http://www.saxproject.org/</a>
        ///
        /// All implementations are required to support the <see cref="XMLConstants.FEATURE_SECURE_PROCESSING"/> feature.
        /// When the feature is
        /// <ul>
        ///   <li>
        ///     <c>true</c>: the implementation will limit XML processing to conform to implementation limits.
        ///     Examples include entity expansion limits and XML Schema constructs that would consume large amounts of resources.
        ///     If XML processing is limited for security reasons, it will be reported via a call to the registered
        ///     <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ErrorHandler.FatalError(SAXParseException">exception)</see>.
        ///     See <see cref="SAXParser"/> <c>parse</c> methods for handler specification.
        ///   </li>
        ///   <li>
        ///     When the feature is <c>false</c>, the implementation will processing XML according to the XML specifications without
        ///     regard to possible implementation limits.
        ///   </li>
        /// </ul>
        /// </summary>
        /// <param name="name">The name of the feature to be set.</param>
        /// <param name="value">The value of the feature to be set.</param>
        /// <exception cref="ParserConfigurationException">
        /// if a parser cannot
        ///     be created which satisfies the requested configuration.
        /// </exception>
        /// <exception cref="SAXNotRecognizedException">
        /// When the underlying XMLReader does
        ///            not recognize the property name.
        /// </exception>
        /// <exception cref="SAXNotSupportedException">
        /// When the underlying XMLReader
        ///            recognizes the property name but doesn't support the
        ///            property.
        /// </exception>
        /// <exception cref="NullReferenceException">If the <c>name</c> parameter is null.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.SetFeature"/>
        public abstract void SetFeature(string name, bool value);

        /// <summary>
        /// Returns the particular property requested for in the underlying
        /// implementation of org.xml.sax.XMLReader.
        /// </summary>
        /// <param name="name">The name of the property to be retrieved.</param>
        /// <returns>Value of the requested property.</returns>
        /// <exception cref="ParserConfigurationException">if a parser cannot be created which satisfies the requested configuration.</exception>
        /// <exception cref="SAXNotRecognizedException">When the underlying XMLReader does not recognize the property name.</exception>
        /// <exception cref="SAXNotSupportedException">When the underlying XMLReader recognizes the property name but doesn't support the property.</exception>
        /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader.GetProperty"/>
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
        ///      if the method was not invoked since a <see cref="SAXParserFactory"/>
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
            // When a <see cref="Schema"/> is non-null, a parser will use a validator
            // created from it to validate documents before it passes information
            // down to the application.
            //
            // When warnings/errors/fatal errors are found by the validator, the parser must
            // handle them as if those errors were found by the parser itself.
            // In other words, if the user-specified <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ErrorHandler"/>
            // is set, it must receive those errors, and if not, they must be
            // treated according to the implementation specific
            // default error handling rules.
            //
            // A validator may modify the SAX event stream (for example by
            // adding default values that were missing in documents), and a parser
            // is responsible to make sure that the application will receive
            // those modified event stream.
            //
            // Initially, <c>null</c> is set as the <see cref="Schema"/>.
            //
            // This processing will take effect even if
            // the <see cref="IsValidating"/> method returns <c>false</c>.
            //
            // It is an error to use
            // the <c>http://java.sun.com/xml/jaxp/properties/schemaSource</c>
            // property and/or the <c>http://java.sun.com/xml/jaxp/properties/schemaLanguage</c>
            // property in conjunction with a non-null <see cref="Schema"/> object.
            // Such configuration will cause a <see cref="SAXException"/>
            // exception when those properties are set on a <see cref="SAXParser"/>.
            //
            // <h4>Note for implementors</h4>
            //
            // A parser must be able to work with any <see cref="Schema"/>
            // implementation. However, parsers and schemas are allowed
            // to use implementation-specific custom mechanisms
            // as long as they yield the result described in the specification.
            //
            // </summary>
            // <param name="schema"><c>Schema</c> to use, <c>null</c> to remove a schema.</param>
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
