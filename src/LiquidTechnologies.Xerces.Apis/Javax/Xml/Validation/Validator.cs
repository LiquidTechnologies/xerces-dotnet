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
// $Id: Validator.java 888884 2009-12-09 17:36:46Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/validation/Validator.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Ls;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation
{
    /// <summary>
    /// A processor that checks an XML document against <see cref="Schema"/>.
    ///
    ///
    /// A validator is a thread-unsafe and non-reentrant object.
    /// In other words, it is the application's responsibility to make
    /// sure that one <see cref="Validator"/> object is not used from
    /// more than one thread at any given time, and while the <c>validate</c>
    /// method is invoked, applications may not recursively call
    /// the <c>validate</c> method.
    ///
    ///
    /// Note that while the <see cref="Validate"/> and <see cref="Validate(javax.xml.transform.Source,">javax.xml.transform.Result)</see>
    /// methods take a <see cref="Source"/> instance, the <c>Source</c>
    /// instance must be a <c>SAXSource</c>, <c>DOMSource</c>, <c>StAXSource</c> or <c>StreamSource</c>.
    /// </summary>
    public abstract class Validator
    {
        /// <summary>
        /// Constructor for derived classes.
        ///
        ///
        /// The constructor does nothing.
        ///
        ///
        /// Derived classes must create <see cref="Validator"/> objects that have
        /// <c>null</c> <see cref="ErrorHandler"/> and
        /// <c>null</c> <see cref="LSResourceResolver"/>.
        /// </summary>
        protected internal Validator()
        {
        }

        /// <summary>
        /// Reset this <c>Validator</c> to its original configuration.
        ///
        /// <c>Validator</c> is reset to the same state as when it was created with
        /// <see cref="Schema.NewValidator"/>.
        /// <c>reset()</c> is designed to allow the reuse of existing <c>Validator</c>s
        /// thus saving resources associated with the creation of new <c>Validator</c>s.
        ///
        /// The reset <c>Validator</c> is not guaranteed to have the same <see cref="LSResourceResolver"/> or <see cref="ErrorHandler"/>
        /// <c>Object</c>s, e.g. <see cref="object.Equals(Object">obj)</see>.  It is guaranteed to have a functionally equal
        /// <c>LSResourceResolver</c> and <c>ErrorHandler</c>.
        /// </summary>
        public abstract void Reset();

        /// <summary>
        /// Validates the specified input.
        ///
        ///
        /// This is just a convenience method of:
        /// <pre>
        /// validate(source,null);
        /// </pre>
        /// </summary>
        /// <seealso cref="SetErrorHandler"/>
        public virtual void Validate(Source source)
        {
            Validate(source, null);
        }

        /// <summary>
        /// Validates the specified input and send the augmented validation
        /// result to the specified output.
        ///
        ///
        /// This method places the following restrictions on the types of
        /// the <see cref="Source"/>/<see cref="Result"/> accepted.
        ///
        /// <h4><see cref="Source"/>/<see cref="Result"/> accepted:</h4>
        /// <table border=1>
        /// <thead>
        ///  <tr>
        ///   <td></td>
        ///   <td><see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax.SAXSource"/></td>
        ///   <td><see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom.DOMSource"/></td>
        ///   <td><see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax.StAXSource"/></td>
        ///   <td><see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream.StreamSource"/></td>
        ///  </tr>
        /// </thead>
        /// <tbody>
        ///  <tr>
        ///   <td><c>null</c></td>
        ///   <td>OK</td>
        ///   <td>OK</td>
        ///   <td>OK</td>
        ///   <td>OK</td>
        ///  </tr>
        ///  <tr>
        ///   <td><see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax.SAXResult"/></td>
        ///   <td>OK</td>
        ///   <td>Err</td>
        ///   <td>Err</td>
        ///   <td>Err</td>
        ///  </tr>
        ///  <tr>
        ///   <td><see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom.DOMResult"/></td>
        ///   <td>Err</td>
        ///   <td>OK</td>
        ///   <td>Err</td>
        ///   <td>Err</td>
        ///  </tr>
        ///  <tr>
        ///   <td><see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax.StAXResult"/></td>
        ///   <td>Err</td>
        ///   <td>Err</td>
        ///   <td>OK</td>
        ///   <td>Err</td>
        ///  </tr>
        ///  <tr>
        ///   <td><see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream.StreamResult"/></td>
        ///   <td>Err</td>
        ///   <td>Err</td>
        ///   <td>Err</td>
        ///   <td>OK</td>
        ///  </tr>
        /// </tbody>
        /// </table>
        ///
        ///
        /// To validate one <see cref="Source"/> into another kind of <see cref="Result"/>, use the identity transformer
        /// (see <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.TransformerFactory.NewTransformer"/>).
        ///
        ///
        /// Errors found during the validation is sent to the specified
        /// <see cref="ErrorHandler"/>.
        ///
        ///
        /// If a document is valid, or if a document contains some errors
        /// but none of them were fatal and the <see cref="ErrorHandler"/> didn't
        /// throw any exception, then the method returns normally.
        /// </summary>
        /// <param name="source">XML to be validated. Must not be null.</param>
        /// <param name="result">
        /// The <see cref="Result"/> object that receives (possibly augmented)
        ///      XML. This parameter can be null if the caller is not interested
        ///      in it.
        ///
        ///      Note that when a <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom.DOMResult"/> is used,
        ///      a validator might just pass the same DOM node from
        ///      <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom.DOMSource"/> to
        ///      <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom.DOMResult"/>
        ///      (in which case <c>source.getNode()==result.getNode()</c>),
        ///      it might copy the entire DOM tree, or it might alter the
        ///      node given by the source.
        /// </param>
        /// <exception cref="ArgumentException">
        /// If the <see cref="Result"/> type doesn't match the <see cref="Source"/> type,
        ///      or if the specified source is not a
        ///      <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax.SAXSource"/>,
        ///      <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Dom.DOMSource"/>,
        ///      <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stax.StAXSource"/> or
        ///      <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Stream.StreamSource"/>.
        /// </exception>
        /// <exception cref="SAXException">
        /// If the <see cref="ErrorHandler"/> throws a <see cref="SAXException"/> or
        ///      if a fatal error is found and the <see cref="ErrorHandler"/> returns
        ///      normally.
        /// </exception>
        /// <exception cref="IOException">
        /// If the validator is processing a
        ///      <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Transform.Sax.SAXSource"/> and the
        ///      underlying <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.XMLReader"/> throws an
        ///      <see cref="IOException"/>.
        /// </exception>
        /// <exception cref="NullReferenceException">If the <c>source</c> parameter is null.</exception>
        /// <seealso cref="Validate"/>
        public abstract void Validate(Source source, Result? result);

        /// <summary>Gets the current <see cref="ErrorHandler"/> set to this <see cref="Validator"/>.</summary>
        /// <returns>
        /// This method returns the object that was last set through
        ///      the <see cref="SetErrorHandler"/> method, or null
        ///      if that method has never been called since this <see cref="Validator"/>
        ///      has created.
        /// </returns>
        /// <seealso cref="SetErrorHandler"/>
        public abstract ErrorHandler? ErrorHandler { get; set; }

        /// <summary>Gets the current <see cref="LSResourceResolver"/> set to this <see cref="Validator"/>.</summary>
        /// <returns>
        /// This method returns the object that was last set through
        ///      the <see cref="SetResourceResolver"/> method, or null
        ///      if that method has never been called since this <see cref="Validator"/>
        ///      has created.
        /// </returns>
        /// <seealso cref="SetErrorHandler"/>
        public abstract LSResourceResolver? ResourceResolver { get; set; }

        /// <summary>
        /// Look up the value of a feature flag.
        ///
        /// The feature name is any fully-qualified URI.  It is
        /// possible for a <see cref="Validator"/> to recognize a feature name but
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
        ///            <see cref="Validator"/> recognizes the feature name but
        ///            cannot determine its value at this time.
        /// </exception>
        /// <exception cref="NullReferenceException">When the name parameter is null.</exception>
        /// <seealso cref="SetFeature"/>
        public virtual bool GetFeature(string name)
        {
            if(name==null) throw new NullReferenceException("the name parameter is null");
            throw new SAXNotRecognizedException(name);
        }

        /// <summary>
        /// Set the value of a feature flag.
        ///
        ///
        /// Feature can be used to control the way a <see cref="Validator"/>
        /// parses schemas, although <see cref="Validator"/>s are not required
        /// to recognize any specific property names.
        ///
        /// The feature name is any fully-qualified URI.  It is
        /// possible for a <see cref="Validator"/> to expose a feature value but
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
        ///            <see cref="Validator"/> recognizes the feature name but
        ///            cannot set the requested value.
        /// </exception>
        /// <exception cref="NullReferenceException">When the name parameter is null.</exception>
        /// <seealso cref="GetFeature"/>
        public virtual void SetFeature(string name, bool value)
        {
            if(name==null) throw new NullReferenceException("the name parameter is null");
            throw new SAXNotRecognizedException(name);
        }

        /// <summary>
        /// Set the value of a property.
        ///
        /// The property name is any fully-qualified URI.  It is
        /// possible for a <see cref="Validator"/> to recognize a property name but
        /// to be unable to change the current value.
        /// Some property values may be immutable or mutable only
        /// in specific contexts, such as before, during, or after
        /// a validation.
        ///
        /// <see cref="Validator"/>s are not required to recognize setting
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
        ///            <see cref="Validator"/> recognizes the property name but
        ///            cannot set the requested value.
        /// </exception>
        /// <exception cref="NullReferenceException">When the name parameter is null.</exception>
        public virtual void SetProperty(string name, object? @object)
        {
            if(name==null) throw new NullReferenceException("the name parameter is null");
            throw new SAXNotRecognizedException(name);
        }

        /// <summary>
        /// Look up the value of a property.
        ///
        /// The property name is any fully-qualified URI.  It is
        /// possible for a <see cref="Validator"/> to recognize a property name but
        /// temporarily be unable to return its value.
        /// Some property values may be available only in specific
        /// contexts, such as before, during, or after a validation.
        ///
        /// <see cref="Validator"/>s are not required to recognize any specific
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
            if(name==null) throw new NullReferenceException("the name parameter is null");
            throw new SAXNotRecognizedException(name);
        }
    }
}
