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

// $Id: SchemaFactory.java 884952 2009-11-27 18:55:08Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/validation/SchemaFactory.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation
{
    /// <summary>
    /// Factory that creates <see cref="Schema"/> objects&#x2E; Entry-point to
    /// the validation API.
    ///
    ///
    /// <see cref="SchemaFactory"/> is a schema compiler. It reads external
    /// representations of schemas and prepares them for validation.
    ///
    ///
    /// The <see cref="SchemaFactory"/> class is not thread-safe. In other words,
    /// it is the application's responsibility to ensure that at most
    /// one thread is using a <see cref="SchemaFactory"/> object at any
    /// given moment. Implementations are encouraged to mark methods
    /// as <c>synchronized</c> to protect themselves from broken clients.
    ///
    ///
    /// <see cref="SchemaFactory"/> is not re-entrant. While one of the
    /// <c>newSchema</c> methods is being invoked, applications
    /// may not attempt to recursively invoke the <c>newSchema</c> method,
    /// even from the same thread.
    ///
    /// <h2><a name="schemaLanguage"></a>Schema Language</h2>
    ///
    /// This spec uses a namespace URI to designate a schema language.
    /// The following table shows the values defined by this specification.
    ///
    /// To be compliant with the spec, the implementation
    /// is only required to support W3C XML Schema 1.0. However,
    /// if it chooses to support other schema languages listed here,
    /// it must conform to the relevant behaviors described in this spec.
    ///
    ///
    /// Schema languages not listed here are expected to
    /// introduce their own URIs to represent themselves.
    /// The <see cref="SchemaFactory"/> class is capable of locating other
    /// implementations for other schema languages at run-time.
    ///
    ///
    /// Note that because the XML DTD is strongly tied to the parsing process
    /// and has a significant effect on the parsing process, it is impossible
    /// to define the DTD validation as a process independent from parsing.
    /// For this reason, this specification does not define the semantics for
    /// the XML DTD. This doesn't prohibit implementors from implementing it
    /// in a way they see fit, but <em>users are warned that any DTD
    /// validation implemented on this interface necessarily deviate from
    /// the XML DTD semantics as defined in the XML 1.0</em>.
    ///
    /// <table border="1" cellpadding="2">
    ///   <thead>
    ///     <tr>
    ///       <th>value</th>
    ///       <th>language</th>
    ///     </tr>
    ///   </thead>
    ///   <tbody>
    ///     <tr>
    ///       <td><see cref="XMLConstants.W3C_XML_SCHEMA_NS_URI"/> ("<c>http://www.w3.org/2001/XMLSchema</c>")</td>
    ///       <td><a href="http://www.w3.org/TR/xmlschema-1">W3C XML Schema 1.0</a></td>
    ///     </tr>
    ///     <tr>
    ///       <td><see cref="XMLConstants.RELAXNG_NS_URI"/> ("<c>http://relaxng.org/ns/structure/1.0</c>")</td>
    ///       <td><a href="http://www.relaxng.org/">RELAX NG 1.0</a></td>
    ///     </tr>
    ///   </tbody>
    /// </table>
    /// </summary>
    public abstract class SchemaFactory
    {
        /// <summary>
        /// Constructor for derived classes.
        ///
        /// The constructor does nothing.
        ///
        /// Derived classes must create <see cref="SchemaFactory"/> objects that have
        /// <c>null</c> <see cref="ErrorHandler"/> and
        /// <c>null</c> <see cref="LSResourceResolver"/>.
        /// </summary>
        protected internal SchemaFactory()
        {
        }

        /// <summary>
        /// Lookup an implementation of the <c>SchemaFactory</c> that supports the specified
        /// schema language and return it.
        ///
        /// To find a <c>SchemaFactory</c> object for a given schema language,
        /// this method looks the following places in the following order
        /// where "the class loader" refers to the context class loader:
        /// <ol>
        ///  <li>
        ///     If the system property
        ///     <c>"javax.xml.validation.SchemaFactory:<i>schemaLanguage</i>"</c>
        ///     is present (where <i>schemaLanguage</i> is the parameter
        ///     to this method), then its value is read
        ///     as a class name. The method will try to
        ///     create a new instance of this class by using the class loader,
        ///     and returns it if it is successfully created.
        ///   </li>
        ///   <li>
        ///     <c>$java.home/lib/jaxp.properties</c> is read and
        ///     the value associated with the key being the system property above
        ///     is looked for. If present, the value is processed just like above.
        ///   </li>
        ///   <li>
        ///     The class loader is asked for service provider provider-configuration files matching
        ///     <c>javax.xml.validation.SchemaFactory</c> in the resource directory META-INF/services.
        ///     See the JAR File Specification for file format and parsing rules.
        ///     Each potential service provider is required to implement the method:
        ///     <pre>
        ///        <see cref="IsSchemaLanguageSupported(String">schemaLanguage)</see>
        ///     </pre>
        ///     The first service provider found in class loader order that supports the specified schema language is returned.
        ///   </li>
        ///   <li>
        ///     Platform default <c>SchemaFactory</c> is located
        ///     in a implementation specific way. There must be a platform default
        ///     <c>SchemaFactory</c> for W3C XML Schema.
        ///   </li>
        /// </ol>
        ///
        /// If everything fails, <see cref="ArgumentException"/> will be thrown.
        ///
        /// <strong>Tip for Trouble-shooting:</strong>
        /// See <see cref="Properties.Load"/> for
        /// exactly how a property file is parsed. In particular, colons ':'
        /// need to be escaped in a property file, so make sure schema language
        /// URIs are properly escaped in it. For example:
        /// <pre>
        /// http\://www.w3.org/2001/XMLSchema=org.acme.foo.XSSchemaFactory
        /// </pre>
        /// </summary>
        /// <param name="schemaLanguage">
        /// Specifies the schema language which the returned
        ///      SchemaFactory will understand. See
        ///      <a href="#schemaLanguage">the list of available
        ///      schema languages</a> for the possible values.
        /// </param>
        /// <returns>New instance of a <c>SchemaFactory</c></returns>
        /// <exception cref="ArgumentException">If no implementation of the schema language is available.</exception>
        /// <exception cref="NullReferenceException">If the <c>schemLanguage</c> parameter is null.</exception>
        public static SchemaFactory NewInstance(string schemaLanguage)
        {
            object? cl;
            cl = SecuritySupport.GetContextClassLoader();


            SchemaFactory? f = new SchemaFactoryFinder(cl).NewFactory(schemaLanguage);
            if (f == null) {
                throw new ArgumentException(schemaLanguage);
            }
            return f;
        }

        /// <returns>New instance of a <c>SchemaFactory</c></returns>
        /// <exception cref="ArgumentException">If no implementation of the schema language is available.</exception>
        /// <exception cref="NullReferenceException">If the <c>schemLanguage</c> parameter is null.</exception>
        public static SchemaFactory NewInstance(string schemaLanguage, string factoryClassName, object? classLoader)
        {
            if (schemaLanguage == null) {
                throw new NullReferenceException();
            }
            if (factoryClassName == null) {
                throw new ArgumentException("factoryClassName cannot be null.");
            }
            if (classLoader == null) {
                classLoader = SecuritySupport.GetContextClassLoader();
            }
            SchemaFactory? f = new SchemaFactoryFinder(classLoader).CreateInstance(factoryClassName);
            if (f == null || !f.IsSchemaLanguageSupported(schemaLanguage)) {
                throw new ArgumentException(schemaLanguage);
            }
            return f;
        }

        /// <summary>Is specified schema supported by this <c>SchemaFactory</c>?</summary>
        /// <param name="schemaLanguage">
        /// Specifies the schema language which the returned <c>SchemaFactory</c> will understand.
        ///    <c>schemaLanguage</c> must specify a <a href="#schemaLanguage">valid</a> schema language.
        /// </param>
        /// <returns><c>true</c> if <c>SchemaFactory</c> supports <c>schemaLanguage</c>, else <c>false</c>.</returns>
        /// <exception cref="NullReferenceException">If <c>schemaLanguage</c> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">
        /// If <c>schemaLanguage.length() == 0</c>
        ///   or <c>schemaLanguage</c> does not specify a <a href="#schemaLanguage">valid</a> schema language.
        /// </exception>
        public abstract bool IsSchemaLanguageSupported(string schemaLanguage);

        /// <summary>
        /// Look up the value of a feature flag.
        ///
        /// The feature name is any fully-qualified URI.  It is
        /// possible for a <see cref="SchemaFactory"/> to recognize a feature name but
        /// temporarily be unable to return its value.
        ///
        /// Implementors are free (and encouraged) to invent their own features,
        /// using names built on their own URIs.
        /// </summary>
        /// <param name="name">The feature name, which is a non-null fully-qualified URI.</param>
        /// <returns>The current value of the feature (true or false).</returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the feature
        ///            value can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            <see cref="SchemaFactory"/> recognizes the feature name but
        ///            cannot determine its value at this time.
        /// </exception>
        /// <exception cref="NullReferenceException">if the name parameter is null.</exception>
        /// <seealso cref="SetFeature"/>
        public virtual bool GetFeature(string name)
        {

            if (name == null) {
                throw new NullReferenceException("the name parameter is null");
            }
            throw new SAXNotRecognizedException(name);
        }

        /// <summary>
        /// Set the value of a feature flag.
        ///
        ///
        /// Feature can be used to control the way a <see cref="SchemaFactory"/>
        /// parses schemas, although <see cref="SchemaFactory"/>s are not required
        /// to recognize any specific feature names.
        ///
        /// The feature name is any fully-qualified URI.  It is
        /// possible for a <see cref="SchemaFactory"/> to expose a feature value but
        /// to be unable to change the current value.
        ///
        /// All implementations are required to support the <see cref="XMLConstants.FEATURE_SECURE_PROCESSING"/> feature.
        /// When the feature is:
        /// <ul>
        ///   <li>
        ///     <c>true</c>: the implementation will limit XML processing to conform to implementation limits.
        ///     Examples include entity expansion limits and XML Schema constructs that would consume large amounts of resources.
        ///     If XML processing is limited for security reasons, it will be reported via a call to the registered
        ///     <see cref="ErrorHandler.FatalError(SAXParseException">exception)</see>.
        ///     See <see cref="SetErrorHandler(ErrorHandler">errorHandler)</see>.
        ///   </li>
        ///   <li>
        ///     <c>false</c>: the implementation will processing XML according to the XML specifications without
        ///     regard to possible implementation limits.
        ///   </li>
        /// </ul>
        /// </summary>
        /// <param name="name">The feature name, which is a non-null fully-qualified URI.</param>
        /// <param name="value">The requested value of the feature (true or false).</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the feature
        ///            value can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            <see cref="SchemaFactory"/> recognizes the feature name but
        ///            cannot set the requested value.
        /// </exception>
        /// <exception cref="NullReferenceException">if the name parameter is null.</exception>
        /// <seealso cref="GetFeature"/>
        public virtual void SetFeature(string name, bool value)
        {

            if (name == null) {
                throw new NullReferenceException("the name parameter is null");
            }
            throw new SAXNotRecognizedException(name);
        }

        /// <summary>
        /// Set the value of a property.
        ///
        /// The property name is any fully-qualified URI.  It is
        /// possible for a <see cref="SchemaFactory"/> to recognize a property name but
        /// to be unable to change the current value.
        ///
        /// <see cref="SchemaFactory"/>s are not required to recognize setting
        /// any specific property names.
        /// </summary>
        /// <param name="name">The property name, which is a non-null fully-qualified URI.</param>
        /// <param name="object">The requested value for the property.</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the property
        ///            value can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            <see cref="SchemaFactory"/> recognizes the property name but
        ///            cannot set the requested value.
        /// </exception>
        /// <exception cref="NullReferenceException">if the name parameter is null.</exception>
        public virtual void SetProperty(string name, object? @object)
        {

            if (name == null) {
                throw new NullReferenceException("the name parameter is null");
            }
            throw new SAXNotRecognizedException(name);
        }

        /// <summary>
        /// Look up the value of a property.
        ///
        /// The property name is any fully-qualified URI.  It is
        /// possible for a <see cref="SchemaFactory"/> to recognize a property name but
        /// temporarily be unable to return its value.
        ///
        /// <see cref="SchemaFactory"/>s are not required to recognize any specific
        /// property names.
        ///
        /// Implementors are free (and encouraged) to invent their own properties,
        /// using names built on their own URIs.
        /// </summary>
        /// <param name="name">The property name, which is a non-null fully-qualified URI.</param>
        /// <returns>The current value of the property.</returns>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the property
        ///            value can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            XMLReader recognizes the property name but
        ///            cannot determine its value at this time.
        /// </exception>
        /// <exception cref="NullReferenceException">if the name parameter is null.</exception>
        /// <seealso cref="SetProperty"/>
        public virtual object? GetProperty(string name)
        {

            if (name == null) {
                throw new NullReferenceException("the name parameter is null");
            }
            throw new SAXNotRecognizedException(name);
        }

        /// <summary>Gets the current <see cref="ErrorHandler"/> set to this <see cref="SchemaFactory"/>.</summary>
        /// <returns>
        /// This method returns the object that was last set through
        ///      the <see cref="SetErrorHandler"/> method, or null
        ///      if that method has never been called since this <see cref="SchemaFactory"/>
        ///      has created.
        /// </returns>
        /// <seealso cref="SetErrorHandler"/>
        public abstract ErrorHandler? ErrorHandler { get; set; }

        /// <summary>Gets the current <see cref="LSResourceResolver"/> set to this <see cref="SchemaFactory"/>.</summary>
        /// <returns>
        /// This method returns the object that was last set through
        ///      the <see cref="SetResourceResolver"/> method, or null
        ///      if that method has never been called since this <see cref="SchemaFactory"/>
        ///      has created.
        /// </returns>
        /// <seealso cref="SetErrorHandler"/>
        public abstract LSResourceResolver? ResourceResolver { get; set; }

        /// <summary>
        /// Parses the specified source as a schema and returns it as a schema.
        ///
        /// This is a convenience method for <see cref="NewSchema(Source[]">schemas)</see>.
        /// </summary>
        /// <param name="schema">Source that represents a schema.</param>
        /// <returns>New <c>Schema</c> from parsing <c>schema</c>.</returns>
        /// <exception cref="SAXException">If a SAX error occurs during parsing.</exception>
        /// <exception cref="NullReferenceException">if <c>schema</c> is null.</exception>
        public virtual Schema NewSchema(Source schema)
        {
            return NewSchema(new Source[]{schema});
        }

        /// <summary>
        /// Parses the specified <c>File</c> as a schema and returns it as a <c>Schema</c>.
        ///
        /// This is a convenience method for <see cref="NewSchema(Source">schema)</see>.
        /// </summary>
        /// <param name="schema">File that represents a schema.</param>
        /// <returns>New <c>Schema</c> from parsing <c>schema</c>.</returns>
        /// <exception cref="SAXException">If a SAX error occurs during parsing.</exception>
        /// <exception cref="NullReferenceException">if <c>schema</c> is null.</exception>
        public virtual Schema NewSchema(FileInfo schema)
        {
            return NewSchema(new StreamSource(schema));
        }

        /// <summary>
        /// Parses the specified <c>URL</c> as a schema and returns it as a <c>Schema</c>.
        ///
        /// This is a convenience method for <see cref="NewSchema(Source">schema)</see>.
        /// </summary>
        /// <param name="schema"><c>URL</c> that represents a schema.</param>
        /// <returns>New <c>Schema</c> from parsing <c>schema</c>.</returns>
        /// <exception cref="SAXException">If a SAX error occurs during parsing.</exception>
        /// <exception cref="NullReferenceException">if <c>schema</c> is null.</exception>
        public virtual Schema NewSchema(Uri schema)
        {
            return NewSchema(new StreamSource(schema.OriginalString));
        }

        /// <summary>
        /// Parses the specified source(s) as a schema and returns it as a schema.
        ///
        ///
        /// The callee will read all the <see cref="Source"/>s and combine them into a
        /// single schema. The exact semantics of the combination depends on the schema
        /// language that this <see cref="SchemaFactory"/> object is created for.
        ///
        ///
        /// When an <see cref="ErrorHandler"/> is set, the callee will report all the errors
        /// found in sources to the handler. If the handler throws an exception, it will
        /// abort the schema compilation and the same exception will be thrown from
        /// this method. Also, after an error is reported to a handler, the callee is allowed
        /// to abort the further processing by throwing it. If an error handler is not set,
        /// the callee will throw the first error it finds in the sources.
        ///
        /// <h2>W3C XML Schema 1.0</h2>
        ///
        /// The resulting schema contains components from the specified sources.
        /// The same result would be achieved if all these sources were
        /// imported, using appropriate values for schemaLocation and namespace,
        /// into a single schema document with a different targetNamespace
        /// and no components of its own, if the import elements were given
        /// in the same order as the sources.  Section 4.2.3 of the XML Schema
        /// recommendation describes the options processors have in this
        /// regard.  While a processor should be consistent in its treatment of
        /// JAXP schema sources and XML Schema imports, the behaviour between
        /// JAXP-compliant parsers may vary; in particular, parsers may choose
        /// to ignore all but the first &lt;import> for a given namespace,
        /// regardless of information provided in schemaLocation.
        ///
        ///
        /// If the parsed set of schemas includes error(s) as
        /// specified in the section 5.1 of the XML Schema spec, then
        /// the error must be reported to the <see cref="ErrorHandler"/>.
        ///
        /// <h2>RELAX NG</h2>
        ///
        /// For RELAX NG, this method must throw <see cref="NotSupportedException"/>
        /// if <c>schemas.length!=1</c>.
        /// </summary>
        /// <param name="schemas">
        /// inputs to be parsed. <see cref="SchemaFactory"/> is required
        ///      to recognize <see cref="StreamSource"/>,
        ///      <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax.SAXSource"/>,
        ///      <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom.DOMSource"/>
        ///      and <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax.StAXSource"/>.
        /// </param>
        /// <returns>
        /// Always return a non-null valid <see cref="Schema"/> object.
        ///      Note that when an error has been reported, there is no
        ///      guarantee that the returned <see cref="Schema"/> object is
        ///      meaningful.
        /// </returns>
        /// <exception cref="SAXException">
        /// If an error is found during processing the specified inputs.
        ///      When an <see cref="ErrorHandler"/> is set, errors are reported to
        ///      there first. See <see cref="SetErrorHandler"/>.
        /// </exception>
        /// <exception cref="NullReferenceException">
        /// If the <c>schemas</c> parameter itself is null or
        ///      any item in the array is null.
        /// </exception>
        /// <exception cref="ArgumentException">If any item in the array is not recognized by this method.</exception>
        /// <exception cref="NotSupportedException">If the schema language doesn't support this operation.</exception>
        public abstract Schema NewSchema(Source[] schemas);

        /// <summary>
        /// Creates a special <see cref="Schema"/> object.
        ///
        ///
        /// The exact semantics of the returned <see cref="Schema"/> object depends
        /// on the schema language that this <see cref="SchemaFactory"/> is created
        /// for.
        ///
        ///
        /// Also, implementations are allowed to use implementation-specific
        /// property/feature to alter the semantics of this method.
        ///
        ///
        /// <h2>W3C XML Schema 1.0</h2>
        ///
        /// For XML Schema, this method creates a <see cref="Schema"/> object that
        /// performs validation by using location hints specified in documents.
        ///
        ///
        /// The returned <see cref="Schema"/> object assumes that if documents
        /// refer to the same URL in the schema location hints,
        /// they will always resolve to the same schema document. This
        /// assumption allows implementations to reuse parsed results of
        /// schema documents so that multiple validations against the same
        /// schema will run faster.
        ///
        ///
        /// Note that the use of schema location hints introduces a
        /// vulnerability to denial-of-service attacks.
        ///
        ///
        /// <h2>RELAX NG</h2>
        ///
        /// RELAX NG does not support this operation.
        /// </summary>
        /// <returns>Always return non-null valid <see cref="Schema"/> object.</returns>
        /// <exception cref="NotSupportedException">If this operation is not supported by the callee.</exception>
        /// <exception cref="SAXException">If this operation is supported but failed for some reason.</exception>
        public abstract Schema NewSchema();
    }
}
