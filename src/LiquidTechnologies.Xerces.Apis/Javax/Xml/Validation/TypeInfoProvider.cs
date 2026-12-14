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
// $Id: TypeInfoProvider.java 884939 2009-11-27 18:20:46Z mrglavas $
// Ported to C# by Liquid Technologies from Apache Xerces-J
// (javax/xml/validation/TypeInfoProvider.java, commit 12a1d295).

using System;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;

namespace LiquidTechnologies.Xerces.Apis.Javax.Xml.Validation
{
    /// <summary>
    /// This class provides access to the type information determined
    /// by <see cref="ValidatorHandler"/>.
    ///
    ///
    /// Some schema languages, such as W3C XML Schema, encourages a validator
    /// to report the "type" it assigns to each attribute/element.
    /// Those applications who wish to access this type information can invoke
    /// methods defined on this "interface" to access such type information.
    ///
    ///
    /// Implementation of this "interface" can be obtained through the
    /// <see cref="ValidatorHandler.TypeInfoProvider"/> method.
    /// </summary>
    /// <seealso cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.TypeInfo"/>
    public abstract class TypeInfoProvider
    {
        /// <summary>
        /// Constructor for the derived class.
        ///
        ///
        /// The constructor does nothing.
        /// </summary>
        protected internal TypeInfoProvider()
        {
        }

        /// <summary>
        /// Returns the immutable <see cref="TypeInfo"/> object for the current element.
        ///
        ///
        /// The method may only be called by the startElement and endElement event of
        /// the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/> that the application sets to the
        /// <see cref="ValidatorHandler"/>.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// If this method is called from other <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/>
        ///      methods.
        /// </exception>
        /// <returns>
        /// An immutable <see cref="TypeInfo"/> object that represents the
        ///      type of the current element.
        ///      Note that the caller can keep references to the obtained
        ///      <see cref="TypeInfo"/> longer than the callback scope.
        ///
        ///      Otherwise, this method returns
        ///      null if the validator is unable to
        ///      determine the type of the current element for some reason
        ///      (for example, if the validator is recovering from
        ///      an earlier error.)
        /// </returns>
        public abstract TypeInfo? ElementTypeInfo { get; }

        /// <summary>
        /// Returns the immutable <see cref="TypeInfo"/> object for the specified
        /// attribute of the current element.
        ///
        ///
        /// The method may only be called by the startElement event of
        /// the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/> that the application sets to the
        /// <see cref="ValidatorHandler"/>.
        /// </summary>
        /// <param name="index">
        /// The index of the attribute. The same index for
        ///      the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes"/> object passed to the
        ///      <c>startElement</c> callback.
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">If the index is invalid.</exception>
        /// <exception cref="InvalidOperationException">
        /// If this method is called from other <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/>
        ///      methods.
        /// </exception>
        /// <returns>
        /// An immutable <see cref="TypeInfo"/> object that represents the
        ///      type of the specified attribute.
        ///      Note that the caller can keep references to the obtained
        ///      <see cref="TypeInfo"/> longer than the callback scope.
        ///
        ///      Otherwise, this method returns
        ///      null if the validator is unable to
        ///      determine the type.
        /// </returns>
        public abstract TypeInfo? GetAttributeTypeInfo(int index);

        /// <summary>
        /// Returns <c>true</c> if the specified attribute is determined
        /// to be ID.
        ///
        ///
        /// Exactly how an attribute is "determined to be ID" is up to the
        /// schema language. In case of W3C XML Schema, this means
        /// that the actual type of the attribute is the built-in ID type
        /// or its derived type.
        ///
        ///
        /// A <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.DocumentBuilder"/> uses this information
        /// to properly implement <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Attr.IsId"/>.
        ///
        ///
        /// The method may only be called by the startElement event of
        /// the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/> that the application sets to the
        /// <see cref="ValidatorHandler"/>.
        /// </summary>
        /// <param name="index">
        /// The index of the attribute. The same index for
        ///      the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes"/> object passed to the
        ///      <c>startElement</c> callback.
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">If the index is invalid.</exception>
        /// <exception cref="InvalidOperationException">
        /// If this method is called from other <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/>
        ///      methods.
        /// </exception>
        /// <returns>
        /// true
        ///      if the type of the specified attribute is ID.
        /// </returns>
        public abstract bool IsIdAttribute(int index);

        /// <summary>
        /// Returns <c>false</c> if the attribute was added by the validator.
        ///
        ///
        /// This method provides information necessary for
        /// a <see cref="LiquidTechnologies.Xerces.Apis.Javax.Xml.Parsers.DocumentBuilder"/> to determine what
        /// the DOM tree should return from the <see cref="LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.Attr.Specified"/> method.
        ///
        ///
        /// The method may only be called by the startElement event of
        /// the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/> that the application sets to the
        /// <see cref="ValidatorHandler"/>.
        ///
        ///
        /// A general guideline for validators is to return true if
        /// the attribute was originally present in the pipeline, and
        /// false if it was added by the validator.
        /// </summary>
        /// <param name="index">
        /// The index of the attribute. The same index for
        ///      the <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.Attributes"/> object passed to the
        ///      <c>startElement</c> callback.
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">If the index is invalid.</exception>
        /// <exception cref="InvalidOperationException">
        /// If this method is called from other <see cref="LiquidTechnologies.Xerces.Apis.Org.Xml.Sax.ContentHandler"/>
        ///      methods.
        /// </exception>
        /// <returns>
        /// <c>true</c> if the attribute was present before the validator
        ///      processes input. <c>false</c> if the attribute was added
        ///      by the validator.
        /// </returns>
        public abstract bool IsSpecified(int index);
    }
}
