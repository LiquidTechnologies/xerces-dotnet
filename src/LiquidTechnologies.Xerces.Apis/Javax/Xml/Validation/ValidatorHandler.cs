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
// $Id: ValidatorHandler.java 446598 2006-09-15 12:55:40Z jeremias $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/validation/ValidatorHandler.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation
{
    /// <summary>
    /// Streaming validator that works on SAX stream.
    ///
    ///
    /// A <see cref="ValidatorHandler"/> object is a thread-unsafe, non-reentrant object.
    /// In other words, it is the application's responsibility to make
    /// sure that one <see cref="ValidatorHandler"/> object is not used from
    /// more than one thread at any given time.
    ///
    ///
    /// <see cref="ValidatorHandler"/> checks if the SAX events follow
    /// the set of constraints described in the associated <see cref="Schema"/>,
    /// and additionally it may modify the SAX events (for example
    /// by adding default values, etc.)
    ///
    ///
    /// <see cref="ValidatorHandler"/> extends from <see cref="ContentHandler"/>,
    /// but it refines the underlying <see cref="ContentHandler"/> in
    /// the following way:
    /// <ol>
    ///  <li>startElement/endElement events must receive non-null String
    ///      for <c>uri</c>, <c>localName</c>, and <c>qname</c>,
    ///      even though SAX allows some of them to be null.
    ///      Similarly, the user-specified <see cref="ContentHandler"/> will receive non-null
    ///      Strings for all three parameters.
    ///
    ///  <li>Applications must ensure that <see cref="ValidatorHandler"/>'s
    ///      <see cref="ContentHandler.StartPrefixMapping"/> and
    ///      <see cref="ContentHandler.EndPrefixMapping"/> are invoked
    ///      properly. Similarly, the user-specified <see cref="ContentHandler"/>
    ///      will receive startPrefixMapping/endPrefixMapping events.
    ///      If the <see cref="ValidatorHandler"/> introduces additional namespace
    ///      bindings, the user-specified <see cref="ContentHandler"/> will receive
    ///      additional startPrefixMapping/endPrefixMapping events.
    ///
    ///  <li><see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes"/> for the
    ///      <see cref="ContentHandler.StartElement"/> method
    ///      may or may not include xmlns* attributes.
    /// </ol>
    ///
    ///
    /// A <see cref="ValidatorHandler"/> is automatically reset every time
    /// the startDocument method is invoked.
    ///
    /// <h2>Recognized Properties and Features</h2>
    ///
    /// This spec defines the following feature that must be recognized
    /// by all <see cref="ValidatorHandler"/> implementations.
    ///
    /// <h3><c>http://xml.org/sax/features/namespace-prefixes</c></h3>
    ///
    /// This feature controls how a <see cref="ValidatorHandler"/> introduces
    /// namespace bindings that were not present in the original SAX event
    /// stream.
    /// When this feature is set to true, it must make
    /// sure that the user's <see cref="ContentHandler"/> will see
    /// the corresponding <c>xmlns*</c> attribute in
    /// the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes"/> object of the
    /// <see cref="ContentHandler.StartElement"/>
    /// callback. Otherwise, <c>xmlns*</c> attributes must not be
    /// added to <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes"/> that's passed to the
    /// user-specified <see cref="ContentHandler"/>.
    ///
    /// (Note that regardless of this switch, namespace bindings are
    /// always notified to applications through
    /// <see cref="ContentHandler.StartPrefixMapping"/> and
    /// <see cref="ContentHandler.EndPrefixMapping"/> methods of the
    /// <see cref="ContentHandler"/> specified by the user.)
    ///
    ///
    /// Note that this feature does <em>NOT</em> affect the way
    /// a <see cref="ValidatorHandler"/> receives SAX events. It merely
    /// changes the way it augments SAX events.
    ///
    /// This feature is set to <c>false</c> by default.
    /// </summary>
    public abstract class ValidatorHandler : ContentHandler
    {
        /// <summary>
        /// Constructor for derived classes.
        ///
        ///
        /// The constructor does nothing.
        ///
        ///
        /// Derived classes must create <see cref="ValidatorHandler"/> objects that have
        /// <c>null</c> <see cref="ErrorHandler"/> and
        /// <c>null</c> <see cref="LSResourceResolver"/>.
        /// </summary>
        protected internal ValidatorHandler()
        {
        }

        /// <summary>
        /// Gets the <see cref="ContentHandler"/> which receives the
        /// augmented validation result.
        /// </summary>
        /// <returns>
        /// This method returns the object that was last set through
        ///      the <see cref="ContentHandler"/> method, or null
        ///      if that method has never been called since this <see cref="ValidatorHandler"/>
        ///      has created.
        /// </returns>
        /// <seealso cref="SetContentHandler"/>
        public abstract ContentHandler? ContentHandler { get; set; }

        /// <summary>Gets the current <see cref="ErrorHandler"/> set to this <see cref="ValidatorHandler"/>.</summary>
        /// <returns>
        /// This method returns the object that was last set through
        ///      the <see cref="SetErrorHandler"/> method, or null
        ///      if that method has never been called since this <see cref="ValidatorHandler"/>
        ///      has created.
        /// </returns>
        /// <seealso cref="SetErrorHandler"/>
        public abstract ErrorHandler? ErrorHandler { get; set; }

        /// <summary>Gets the current <see cref="LSResourceResolver"/> set to this <see cref="ValidatorHandler"/>.</summary>
        /// <returns>
        /// This method returns the object that was last set through
        ///      the <see cref="SetResourceResolver"/> method, or null
        ///      if that method has never been called since this <see cref="ValidatorHandler"/>
        ///      has created.
        /// </returns>
        /// <seealso cref="SetErrorHandler"/>
        public abstract LSResourceResolver? ResourceResolver { get; set; }

        /// <summary>
        /// Obtains the <see cref="TypeInfoProvider"/> implementation of this
        /// <see cref="ValidatorHandler"/>.
        ///
        ///
        /// The obtained <see cref="TypeInfoProvider"/> can be queried during a parse
        /// to access the type information determined by the validator.
        ///
        ///
        /// Some schema languages do not define the notion of type,
        /// for those languages, this method may not be supported.
        /// However, to be compliant with this specification, implementations
        /// for W3C XML Schema 1.0 must support this operation.
        /// </summary>
        /// <returns>
        /// null if the validator / schema language does not support
        ///      the notion of <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfo"/>.
        ///      Otherwise a non-null valid <see cref="TypeInfoProvider"/>.
        /// </returns>
        public abstract TypeInfoProvider TypeInfoProvider { get; }

        /// <summary>
        /// Look up the value of a feature flag.
        ///
        /// The feature name is any fully-qualified URI.  It is
        /// possible for a <see cref="ValidatorHandler"/> to recognize a feature name but
        /// temporarily be unable to return its value.
        /// Some feature values may be available only in specific
        /// contexts, such as before, during, or after a validation.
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
        ///            <see cref="ValidatorHandler"/> recognizes the feature name but
        ///            cannot determine its value at this time.
        /// </exception>
        /// <exception cref="NullReferenceException">When the name parameter is null.</exception>
        /// <seealso cref="SetFeature"/>
        public virtual bool GetFeature(string name)
        {
            if(name==null)
                throw new NullReferenceException();
            throw new SAXNotRecognizedException(name);
        }

        /// <summary>
        /// Set the value of a feature flag.
        ///
        ///
        /// Feature can be used to control the way a <see cref="ValidatorHandler"/>
        /// parses schemas, although <see cref="ValidatorHandler"/>s are not required
        /// to recognize any specific property names.
        ///
        /// The feature name is any fully-qualified URI.  It is
        /// possible for a <see cref="ValidatorHandler"/> to expose a feature value but
        /// to be unable to change the current value.
        /// Some feature values may be immutable or mutable only
        /// in specific contexts, such as before, during, or after
        /// a validation.
        /// </summary>
        /// <param name="name">The feature name, which is a non-null fully-qualified URI.</param>
        /// <param name="value">The requested value of the feature (true or false).</param>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotRecognizedException">
        /// If the feature
        ///            value can't be assigned or retrieved.
        /// </exception>
        /// <exception cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.SAXNotSupportedException">
        /// When the
        ///            <see cref="ValidatorHandler"/> recognizes the feature name but
        ///            cannot set the requested value.
        /// </exception>
        /// <exception cref="NullReferenceException">When the name parameter is null.</exception>
        /// <seealso cref="GetFeature"/>
        public virtual void SetFeature(string name, bool value)
        {
            if(name==null)
                throw new NullReferenceException();
            throw new SAXNotRecognizedException(name);
        }

        /// <summary>
        /// Set the value of a property.
        ///
        /// The property name is any fully-qualified URI.  It is
        /// possible for a <see cref="ValidatorHandler"/> to recognize a property name but
        /// to be unable to change the current value.
        /// Some property values may be immutable or mutable only
        /// in specific contexts, such as before, during, or after
        /// a validation.
        ///
        /// <see cref="ValidatorHandler"/>s are not required to recognize setting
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
        ///            <see cref="ValidatorHandler"/> recognizes the property name but
        ///            cannot set the requested value.
        /// </exception>
        /// <exception cref="NullReferenceException">When the name parameter is null.</exception>
        public virtual void SetProperty(string name, object? @object)
        {
            if(name==null)
                throw new NullReferenceException();
            throw new SAXNotRecognizedException(name);
        }

        /// <summary>
        /// Look up the value of a property.
        ///
        /// The property name is any fully-qualified URI.  It is
        /// possible for a <see cref="ValidatorHandler"/> to recognize a property name but
        /// temporarily be unable to return its value.
        /// Some property values may be available only in specific
        /// contexts, such as before, during, or after a validation.
        ///
        /// <see cref="ValidatorHandler"/>s are not required to recognize any specific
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
        /// <exception cref="NullReferenceException">When the name parameter is null.</exception>
        /// <seealso cref="SetProperty"/>
        public virtual object? GetProperty(string name)
        {
            if(name==null)
                throw new NullReferenceException();
            throw new SAXNotRecognizedException(name);
        }

        // PORT: C# abstract classes must declare the interface members they leave to subclasses.

        /// <inheritdoc/>
        public abstract void SetDocumentLocator(Locator locator);

        /// <inheritdoc/>
        public abstract void StartDocument();

        /// <inheritdoc/>
        public abstract void EndDocument();

        /// <inheritdoc/>
        public abstract void StartPrefixMapping(string prefix, string uri);

        /// <inheritdoc/>
        public abstract void EndPrefixMapping(string prefix);

        /// <inheritdoc/>
        public abstract void StartElement(string uri, string localName, string qName, Attributes atts);

        /// <inheritdoc/>
        public abstract void EndElement(string uri, string localName, string qName);

        /// <inheritdoc/>
        public abstract void Characters(char[] ch, int start, int length);

        /// <inheritdoc/>
        public abstract void IgnorableWhitespace(char[] ch, int start, int length);

        /// <inheritdoc/>
        public abstract void ProcessingInstruction(string target, string? data);

        /// <inheritdoc/>
        public abstract void SkippedEntity(string name);
    }
}
