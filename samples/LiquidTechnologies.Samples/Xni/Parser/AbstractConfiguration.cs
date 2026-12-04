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
// (xni/parser/AbstractConfiguration.java, commit d1046958).

using System;
using System.Collections;
using System.Globalization;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Samples.Xni.Parser
{
    /// <summary>
    /// This abstract parser configuration simply helps manage components,
    /// features and properties, and other tasks common to all parser
    /// configurations. In order to subclass this configuration and use
    /// it effectively, the subclass is required to do the following:
    /// <ul>
    /// <li>
    ///  Add all configurable components using the <c>addComponent</c>
    ///  method,</li>
    /// <li>Implement the <c>parse</c> method, and</li>
    /// <li>Call the <c>resetComponents</c> before parsing.</li>
    /// </ul>
    /// </summary>
    public abstract class AbstractConfiguration : XMLParserConfiguration
    {
        //
        // Data
        //
        
        // features and properties
        /// <summary>Recognized features.</summary>
        protected internal readonly ArrayList fRecognizedFeatures = new ArrayList();

        /// <summary>Recognized properties.</summary>
        protected internal readonly ArrayList fRecognizedProperties = new ArrayList();

        /// <summary>Features.</summary>
        protected internal readonly Hashtable fFeatures = new Hashtable();

        /// <summary>Properties.</summary>
        protected internal readonly Hashtable fProperties = new Hashtable();

        // other parser configuration fields
        /// <summary>The registered entity resolver.</summary>
        protected internal XMLEntityResolver fEntityResolver;

        /// <summary>The registered error handler.</summary>
        protected internal XMLErrorHandler fErrorHandler;

        /// <summary>The registered document handler.</summary>
        protected internal XMLDocumentHandler fDocumentHandler;

        /// <summary>The registered DTD handler.</summary>
        protected internal XMLDTDHandler fDTDHandler;

        /// <summary>The registered DTD content model handler.</summary>
        protected internal XMLDTDContentModelHandler fDTDContentModelHandler;

        /// <summary>Locale for error messages.</summary>
        protected internal CultureInfo fLocale;

        // components
        /// <summary>List of configurable components.</summary>
        protected internal readonly ArrayList fComponents = new ArrayList();

        //
        // XMLParserConfiguration methods
        //
        /// <summary>
        /// Allows a parser to add parser specific features to be recognized
        /// and managed by the parser configuration.
        /// </summary>
        /// <param name="featureIds">
        /// An array of the additional feature identifiers
        ///                   to be recognized.
        /// </param>
        public virtual void AddRecognizedFeatures(string[] featureIds)
        {
            int length = featureIds != null ? featureIds.Length : 0;
            for (int i = 0; i < length; i++) {
                string featureId = featureIds[i];
                if (!fRecognizedFeatures.Contains(featureId)) {
                    fRecognizedFeatures.Add(featureId);
                }
            }
        }

        // addRecognizedFeatures(String[])
        /// <summary>
        /// Sets the state of a feature. This method is called by the parser
        /// and gets propagated to components in this parser configuration.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="state">The state of the feature.</param>
        /// <exception cref="XMLConfigurationException">
        /// Thrown if there is a configuration
        ///                                   error.
        /// </exception>
        public virtual void SetFeature(string featureId, bool state)
        {
            if (!fRecognizedFeatures.Contains(featureId)) {
                short type = XMLConfigurationException.NOT_RECOGNIZED;
                throw new XMLConfigurationException(type, featureId);
            }
            fFeatures[featureId] = state ? true : false;
            int length = fComponents.Count;
            for (int i = 0; i < length; i++) {
                XMLComponent component = (XMLComponent)fComponents[i];
                component.SetFeature(featureId, state);
            }
        }

        // setFeature(String,boolean)
        /// <summary>Returns the state of a feature.</summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <exception cref="XMLConfigurationException">
        /// Thrown if there is a configuration
        ///                                   error.
        /// </exception>
        public virtual bool GetFeature(string featureId)
        {
            if (!fRecognizedFeatures.Contains(featureId)) {
                short type = XMLConfigurationException.NOT_RECOGNIZED;
                throw new XMLConfigurationException(type, featureId);
            }
            bool? state = (bool?)fFeatures[featureId];
            return state != null ? state.Value : false;
        }

        // getFeature(String):boolean
        /// <summary>
        /// Allows a parser to add parser specific properties to be recognized
        /// and managed by the parser configuration.
        /// </summary>
        /// <param name="propertyIds">
        /// An array of the additional property identifiers
        ///                    to be recognized.
        /// </param>
        public virtual void AddRecognizedProperties(string[] propertyIds)
        {
            int length = propertyIds != null ? propertyIds.Length : 0;
            for (int i = 0; i < length; i++) {
                string propertyId = propertyIds[i];
                if (!fRecognizedProperties.Contains(propertyId)) {
                    fRecognizedProperties.Add(propertyId);
                }
            }
        }

        // addRecognizedProperties(String[])
        /// <summary>
        /// Sets the value of a property. This method is called by the parser
        /// and gets propagated to components in this parser configuration.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The value of the property.</param>
        /// <exception cref="XMLConfigurationException">
        /// Thrown if there is a configuration
        ///                                   error.
        /// </exception>
        public virtual void SetProperty(string propertyId, object value)
        {
            if (!fRecognizedProperties.Contains(propertyId)) {
                short type = XMLConfigurationException.NOT_RECOGNIZED;
                throw new XMLConfigurationException(type, propertyId);
            }
            if (value != null) {
                fProperties[propertyId] = value;
            }
            else {
                fProperties.Remove(propertyId);
            }
            int length = fComponents.Count;
            for (int i = 0; i < length; i++) {
                XMLComponent component = (XMLComponent)fComponents[i];
                component.SetProperty(propertyId, value);
            }
        }

        // setProperty(String,Object)
        /// <summary>Returns the value of a property.</summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <exception cref="XMLConfigurationException">
        /// Thrown if there is a configuration
        ///                                   error.
        /// </exception>
        public virtual object GetProperty(string propertyId)
        {
            if (!fRecognizedProperties.Contains(propertyId)) {
                short type = XMLConfigurationException.NOT_RECOGNIZED;
                throw new XMLConfigurationException(type, propertyId);
            }
            object value = fProperties[propertyId];
            return value;
        }

        // setEntityResolver(XMLEntityResolver)
        /// <summary>Returns the registered entity resolver.</summary>
        public virtual XMLEntityResolver EntityResolver
        {
            get
            {
                return fEntityResolver;
            }
            // <summary>Sets the entity resolver.</summary>
            // <param name="resolver">The new entity resolver.</param>
            set
            {
                fEntityResolver = value;
            }
        }

        // setErrorHandler(XMLErrorHandler)
        /// <summary>Returns the registered error handler.</summary>
        public virtual XMLErrorHandler ErrorHandler
        {
            get
            {
                return fErrorHandler;
            }
            // <summary>Sets the error handler.</summary>
            // <param name="handler">The error resolver.</param>
            set
            {
                fErrorHandler = value;
            }
        }

        // setDocumentHandler(XMLDocumentHandler)
        /// <summary>Returns the registered document handler.</summary>
        public virtual XMLDocumentHandler DocumentHandler
        {
            get
            {
                return fDocumentHandler;
            }
            // <summary>Sets the document handler to receive information about the document.</summary>
            // <param name="handler">The document handler.</param>
            set
            {
                fDocumentHandler = value;
            }
        }

        // setDTDHandler(XMLDTDHandler)
        /// <summary>Returns the registered DTD handler.</summary>
        public virtual XMLDTDHandler DTDHandler
        {
            get
            {
                return fDTDHandler;
            }
            // <summary>Sets the DTD handler.</summary>
            // <param name="handler">The DTD handler.</param>
            set
            {
                fDTDHandler = value;
            }
        }

        // setDTDContentModelHandler(XMLDTDContentModelHandler)
        /// <summary>Returns the registered DTD content model handler.</summary>
        public virtual XMLDTDContentModelHandler DTDContentModelHandler
        {
            get
            {
                return fDTDContentModelHandler;
            }
            // <summary>Sets the DTD content model handler.</summary>
            // <param name="handler">The DTD content model handler.</param>
            set
            {
                fDTDContentModelHandler = value;
            }
        }

        // getDTDContentModelHandler():XMLDTDContentModelHandler
        /// <summary>
        /// Parse an XML document.
        ///
        /// The parser can use this method to instruct this configuration
        /// to begin parsing an XML document from any valid input source
        /// (a character stream, a byte stream, or a URI).
        ///
        /// Parsers may not invoke this method while a parse is in progress.
        /// Once a parse is complete, the parser may then parse another XML
        /// document.
        ///
        /// This method is synchronous: it will not return until parsing
        /// has ended.  If a client application wants to terminate
        /// parsing early, it should throw an exception.
        ///
        /// <strong>Note:</strong> This method needs to be implemented
        /// by the subclass.
        /// </summary>
        /// <param name="source">
        /// The input source for the top-level of the
        ///               XML document.
        /// </param>
        /// <exception cref="XNIException">
        /// Any XNI exception, possibly wrapping
        ///                         another exception.
        /// </exception>
        /// <exception cref="IOException">
        /// An IO exception from the parser, possibly
        ///                         from a byte stream or character stream
        ///                         supplied by the parser.
        /// </exception>
        public abstract void Parse(XMLInputSource inputSource);

        // setLocale(Locale)
        /// <summary>Returns the locale.</summary>
        public virtual CultureInfo Locale
        {
            get
            {
                return fLocale;
            }
            // <summary>Set the locale to use for messages.</summary>
            // <param name="locale">The locale object to use for localization of messages.</param>
            // <exception cref="XNIException">
            // Thrown if the parser does not support the
            //                         specified locale.
            // </exception>
            set
            {
                fLocale = value;
            }
        }

        // getLocale():Locale
        
        //
        // Protected methods
        //
        /// <summary>
        /// Adds a component to list of configurable components. If the
        /// same component is added multiple times, the component is
        /// added only the first time.
        ///
        /// This method helps manage the components in the configuration.
        /// Therefore, all subclasses should call this method to add the
        /// components specific to the configuration.
        /// </summary>
        /// <param name="component">The component to add.</param>
        /// <seealso cref="ResetComponents"/>
        protected internal virtual void AddComponent(XMLComponent component)
        {
            if (!fComponents.Contains(component)) {
                fComponents.Add(component);
                AddRecognizedFeatures(component.RecognizedFeatures);
                AddRecognizedProperties(component.RecognizedProperties);
            }
        }

        // addComponent(XMLComponent)
        /// <summary>
        /// Resets all of the registered components. Before the subclassed
        /// configuration begins parsing, it should call this method to
        /// reset the components.
        /// </summary>
        /// <seealso cref="AddComponent"/>
        protected internal virtual void ResetComponents()
        {
            int length = fComponents.Count;
            for (int i = 0; i < length; i++) {
                XMLComponent component = (XMLComponent)fComponents[i];
                component.Reset(this);
            }
        }

        // resetComponents()
        /// <summary>
        /// This method tries to open the necessary stream for the given
        /// XMLInputSource. If the input source already has a character
        /// stream (java.io.Reader) or a byte stream (java.io.InputStream)
        /// set, this method returns immediately. However, if no character
        /// or byte stream is already open, this method attempts to open
        /// an input stream using the source's system identifier.
        /// </summary>
        /// <param name="source">The input source to open.</param>
        protected internal virtual void OpenInputSourceStream(XMLInputSource source)
        {
            if (source.CharacterStream != null) {
                return;
            }
            Stream stream = source.ByteStream;
            if (stream == null) {
                string systemId = source.SystemId;
                try {
                    Uri url = JavaUrl.NewUrl(systemId);
                    stream = url.OpenStream();
                }
                catch (MalformedURLException) {
                    stream = new FileStream(systemId, FileMode.Open, FileAccess.Read); // PORT: Java FileInputStream
                }
                source.ByteStream = stream;
            }
        }

        // openInputSourceStream(XMLInputSource)
    }
}
