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
// (org/apache/xerces/impl/XMLErrorReporter.java, commit 12a1d295).

using System;
using System.Collections;
using System.Globalization;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// This class is a common element of all parser configurations and is
    /// used to report errors that occur. This component can be queried by
    /// parser components from the component manager using the following
    /// property ID:
    /// <pre>
    ///   http://apache.org/xml/properties/internal/error-reporter
    /// </pre>
    ///
    /// Errors are separated into domains that categorize a class of errors.
    /// In a parser configuration, the parser would register a
    /// <c>MessageFormatter</c> for each domain that is capable of
    /// localizing error messages and formatting them based on information
    /// about the error. Any parser component can invent new error domains
    /// and register additional message formatters to localize messages in
    /// those domains.
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://apache.org/xml/properties/internal/error-handler</li>
    /// </ul>
    ///
    /// This component can use the following features and properties but they
    /// are not required:
    /// <ul>
    ///  <li>http://apache.org/xml/features/continue-after-fatal-error</li>
    /// </ul>
    /// </summary>
    /// <seealso cref="MessageFormatter"/>
    public class XMLErrorReporter : XMLComponent
    {
        //
        // Constants
        //
        
        // severity
        /// <summary>
        /// Severity: warning. Warnings represent informational messages only
        /// that should not be considered serious enough to stop parsing or
        /// indicate an error in the document's validity.
        /// </summary>
        public const short SEVERITY_WARNING = 0;

        /// <summary>
        /// Severity: error. Common causes of errors are document structure and/or
        /// content that that does not conform to the grammar rules specified for
        /// the document. These are typically validation errors.
        /// </summary>
        public const short SEVERITY_ERROR = 1;

        /// <summary>
        /// Severity: fatal error. Fatal errors are errors in the syntax of the
        /// XML document or invalid byte sequences for a given encoding. The
        /// XML 1.0 Specification mandates that errors of this type are not
        /// recoverable.
        ///
        /// <strong>Note:</strong> The parser does have a "continue after fatal
        /// error" feature but it should be used with extreme caution and care.
        /// </summary>
        public const short SEVERITY_FATAL_ERROR = 2;

        // feature identifiers
        /// <summary>Feature identifier: continue after fatal error.</summary>
        protected internal static readonly string CONTINUE_AFTER_FATAL_ERROR = Constants.XERCES_FEATURE_PREFIX + Constants.CONTINUE_AFTER_FATAL_ERROR_FEATURE;

        // property identifiers
        /// <summary>Property identifier: error handler.</summary>
        protected internal static readonly string ERROR_HANDLER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_HANDLER_PROPERTY;

        // recognized features and properties
        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = {
        CONTINUE_AFTER_FATAL_ERROR,
    };

        /// <summary>Feature defaults.</summary>
        private static readonly bool?[] FEATURE_DEFAULTS = {
        null,
    };

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        ERROR_HANDLER,
    };

        /// <summary>Property defaults.</summary>
        private static readonly object[] PROPERTY_DEFAULTS = {
        null,
    };

        //
        // Data
        //
        /// <summary>The locale to be used to format error messages.</summary>
        protected internal CultureInfo fLocale;

        /// <summary>Mapping of Message formatters for domains.</summary>
        protected internal Hashtable fMessageFormatters;

        /// <summary>Error handler.</summary>
        protected internal XMLErrorHandler fErrorHandler;

        /// <summary>Document locator.</summary>
        protected internal XMLLocator fLocator;

        /// <summary>Continue after fatal error feature.</summary>
        protected internal bool fContinueAfterFatalError;

        /// <summary>
        /// Default error handler. This error handler is only used in the
        /// absence of a registered error handler so that errors are not
        /// "swallowed" silently. This is one of the most common "problems"
        /// reported by users of the parser.
        /// </summary>
        protected internal XMLErrorHandler fDefaultErrorHandler;

        /// <summary>A SAX proxy to the error handler contained in this error reporter.</summary>
        private ErrorHandler fSaxProxy = null;

        //
        // Constructors
        //
        /// <summary>Constructs an error reporter with a locator.</summary>
        public XMLErrorReporter()
        {

            // REVISIT: [Q] Should the locator be passed to the reportError
            //              method? Otherwise, there is no way for a parser
            //              component to store information about where an
            //              error occurred so as to report it later.
            //
            //              An example would be to record the location of
            //              IDREFs so that, at the end of the document, if
            //              there is no associated ID declared, the error
            //              could report the location information of the
            //              reference. -Ac
            //
            // NOTE: I added another reportError method that allows the
            //       caller to specify the location of the error being
            //       reported. -Ac

            fMessageFormatters = new Hashtable();
        }

        // setLocale(Locale)
        /// <summary>Gets the current locale.</summary>
        /// <returns>the current Locale</returns>
        public virtual CultureInfo Locale
        {
            get
            {
                return fLocale ;
            }
            // <summary>Sets the current locale.</summary>
            // <param name="locale">The new locale.</param>
            set
            {
                fLocale = value;
            }
        }

        // getLocale():  Locale
        /// <summary>Sets the document locator.</summary>
        /// <param name="locator">The locator.</param>
        public virtual void SetDocumentLocator(XMLLocator locator)
        {
            fLocator = locator;
        }

        // setDocumentLocator(XMLLocator)
        /// <summary>
        /// Registers a message formatter for the specified domain.
        ///
        /// <strong>Note:</strong> Registering a message formatter for a domain
        /// when there is already a formatter registered will cause the previous
        /// formatter to be lost. This method replaces any previously registered
        /// message formatter for the specified domain.
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="messageFormatter"></param>
        public virtual void PutMessageFormatter(string domain, MessageFormatter messageFormatter)
        {
            fMessageFormatters[domain] = messageFormatter;
        }

        // putMessageFormatter(String,MessageFormatter)
        /// <summary>
        /// Returns the message formatter associated with the specified domain,
        /// or null if no message formatter is registered for that domain.
        /// </summary>
        /// <param name="domain">The domain of the message formatter.</param>
        public virtual MessageFormatter GetMessageFormatter(string domain)
        {
            return (MessageFormatter)fMessageFormatters[domain];
        }

        // getMessageFormatter(String):MessageFormatter
        /// <summary>
        /// Removes the message formatter for the specified domain and
        /// returns the removed message formatter.
        /// </summary>
        /// <param name="domain">The domain of the message formatter.</param>
        public virtual MessageFormatter RemoveMessageFormatter(string domain)
        {
            return (MessageFormatter) fMessageFormatters.JavaRemove(domain);
        }

        // removeMessageFormatter(String):MessageFormatter
        /// <summary>
        /// Reports an error. The error message passed to the error handler
        /// is formatted for the locale by the message formatter installed
        /// for the specified error domain.
        /// </summary>
        /// <param name="domain">The error domain.</param>
        /// <param name="key">The key of the error message.</param>
        /// <param name="arguments">
        /// The replacement arguments for the error message,
        ///                  if needed.
        /// </param>
        /// <param name="severity">The severity of the error.</param>
        /// <returns>The formatted error message.</returns>
        /// <seealso cref="SEVERITY_WARNING"/>
        /// <seealso cref="SEVERITY_ERROR"/>
        /// <seealso cref="SEVERITY_FATAL_ERROR"/>
        public virtual string ReportError(string domain, string key, object[] arguments, short severity)
        {
            return ReportError(fLocator, domain, key, arguments, severity);
        }

        // reportError(String,String,Object[],short):String
        /// <summary>
        /// Reports an error. The error message passed to the error handler
        /// is formatted for the locale by the message formatter installed
        /// for the specified error domain.
        /// </summary>
        /// <param name="domain">The error domain.</param>
        /// <param name="key">The key of the error message.</param>
        /// <param name="arguments">
        /// The replacement arguments for the error message,
        ///                  if needed.
        /// </param>
        /// <param name="severity">The severity of the error.</param>
        /// <param name="exception">The exception to wrap.</param>
        /// <returns>The formatted error message.</returns>
        /// <seealso cref="SEVERITY_WARNING"/>
        /// <seealso cref="SEVERITY_ERROR"/>
        /// <seealso cref="SEVERITY_FATAL_ERROR"/>
        public virtual string ReportError(string domain, string key, object[] arguments, short severity, Exception exception)
        {
            return ReportError(fLocator, domain, key, arguments, severity, exception);
        }

        // reportError(String,String,Object[],short,Exception):String
        /// <summary>Reports an error at a specific location.</summary>
        /// <param name="location">The error location.</param>
        /// <param name="domain">The error domain.</param>
        /// <param name="key">The key of the error message.</param>
        /// <param name="arguments">
        /// The replacement arguments for the error message,
        ///                  if needed.
        /// </param>
        /// <param name="severity">The severity of the error.</param>
        /// <returns>The formatted error message.</returns>
        /// <seealso cref="SEVERITY_WARNING"/>
        /// <seealso cref="SEVERITY_ERROR"/>
        /// <seealso cref="SEVERITY_FATAL_ERROR"/>
        public virtual string ReportError(XMLLocator location, string domain, string key, object[] arguments, short severity)
        {
            return ReportError(location, domain, key, arguments, severity, null);
        }

        // reportError(XMLLocator,String,String,Object[],short):String
        /// <summary>Reports an error at a specific location.</summary>
        /// <param name="location">The error location.</param>
        /// <param name="domain">The error domain.</param>
        /// <param name="key">The key of the error message.</param>
        /// <param name="arguments">
        /// The replacement arguments for the error message,
        ///                  if needed.
        /// </param>
        /// <param name="severity">The severity of the error.</param>
        /// <param name="exception">The exception to wrap.</param>
        /// <returns>The formatted error message.</returns>
        /// <seealso cref="SEVERITY_WARNING"/>
        /// <seealso cref="SEVERITY_ERROR"/>
        /// <seealso cref="SEVERITY_FATAL_ERROR"/>
        public virtual string ReportError(XMLLocator location, string domain, string key, object[] arguments, short severity, Exception exception)
        {

            // REVISIT: [Q] Should we do anything about invalid severity
            //              parameter? -Ac

            // format error message and create parse exception
            MessageFormatter messageFormatter = GetMessageFormatter(domain);
            string message;
            if (messageFormatter != null) {
                message = messageFormatter.FormatMessage(fLocale, key, arguments);
            }
            else {
                StringBuilder str = new StringBuilder();
                str.Append(domain);
                str.Append('#');
                str.Append(key);
                int argCount = arguments != null ? arguments.Length : 0;
                if (argCount > 0) {
                    str.Append('?');
                    for (int i = 0; i < argCount; i++) {
                        str.Append(JavaString.ValueOf(arguments[i]));
                        if (i < argCount -1) {
                            str.Append('&');
                        }
                    }
                }
                message = str.ToString();
            }
            XMLParseException parseException = (exception != null) ?
                new XMLParseException(location, message, exception) :
                new XMLParseException(location, message);

            // get error handler
            XMLErrorHandler errorHandler = fErrorHandler;
            if (errorHandler == null) {
                if (fDefaultErrorHandler == null) {
                    fDefaultErrorHandler = new DefaultErrorHandler();
                }
                errorHandler = fDefaultErrorHandler;
            }

            // call error handler
            switch (severity) {
                case SEVERITY_WARNING: {
                    errorHandler.Warning(domain, key, parseException);
                    break;
                }
                case SEVERITY_ERROR: {
                    errorHandler.Error(domain, key, parseException);
                    break;
                }
                case SEVERITY_FATAL_ERROR: {
                    errorHandler.FatalError(domain, key, parseException);
                    if (!fContinueAfterFatalError) {
                        throw parseException;
                    }
                    break;
                }
            }
            return message;
        }

        // reportError(XMLLocator,String,String,Object[],short,Exception):String
        
        //
        // XMLComponent methods
        //
        public virtual void Reset(XMLComponentManager componentManager)
        {

            // features
            try {
                fContinueAfterFatalError = componentManager.GetFeature(CONTINUE_AFTER_FATAL_ERROR);
            }
            catch (XNIException) {
                fContinueAfterFatalError = false;
            }

            // properties
            fErrorHandler = (XMLErrorHandler)componentManager.GetProperty(ERROR_HANDLER);
        }

        // reset(XMLComponentManager)
        /// <summary>
        /// Returns a list of feature identifiers that are recognized by
        /// this component. This method may return null if no features
        /// are recognized by this component.
        /// </summary>
        public virtual string[] RecognizedFeatures
        {
            get
            {
                return (string[])(RECOGNIZED_FEATURES.Clone());
            }
        }

        // getRecognizedFeatures():String[]
        /// <summary>
        /// Sets the state of a feature. This method is called by the component
        /// manager any time after reset when a feature changes state.
        ///
        /// <strong>Note:</strong> Components should silently ignore features
        /// that do not affect the operation of the component.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="state">The state of the feature.</param>
        /// <exception cref="XMLConfigurationException">when a feature is not recognized or cannot be set</exception>
        public virtual void SetFeature(string featureId, bool state)
        {

            //
            // Xerces features
            //

            if (featureId.StartsWith(Constants.XERCES_FEATURE_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = featureId.Length - Constants.XERCES_FEATURE_PREFIX.Length;

                //
                // http://apache.org/xml/features/continue-after-fatal-error
                //   Allows the parser to continue after a fatal error.
                //   Normally, a fatal error would stop the parse.
                //
                if (suffixLength == Constants.CONTINUE_AFTER_FATAL_ERROR_FEATURE.Length &&
                    featureId.EndsWith(Constants.CONTINUE_AFTER_FATAL_ERROR_FEATURE, StringComparison.Ordinal)) {
                    fContinueAfterFatalError = state;
                }
            }
        }

        // setFeature(String,boolean)
        
        // return state of given feature or false if unsupported.
        public virtual bool GetFeature(string featureId)
        {

            //
            // Xerces features
            //

            if (featureId.StartsWith(Constants.XERCES_FEATURE_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = featureId.Length - Constants.XERCES_FEATURE_PREFIX.Length;

                //
                // http://apache.org/xml/features/continue-after-fatal-error
                //   Allows the parser to continue after a fatal error.
                //   Normally, a fatal error would stop the parse.
                //
                if (suffixLength == Constants.CONTINUE_AFTER_FATAL_ERROR_FEATURE.Length &&
                    featureId.EndsWith(Constants.CONTINUE_AFTER_FATAL_ERROR_FEATURE, StringComparison.Ordinal)) {
                    return fContinueAfterFatalError ;
                }
            }
            return false;
        }

        // setFeature(String,boolean)
        /// <summary>
        /// Returns a list of property identifiers that are recognized by
        /// this component. This method may return null if no properties
        /// are recognized by this component.
        /// </summary>
        public virtual string[] RecognizedProperties
        {
            get
            {
                return (string[])(RECOGNIZED_PROPERTIES.Clone());
            }
        }

        // getRecognizedProperties():String[]
        /// <summary>
        /// Sets the value of a property. This method is called by the component
        /// manager any time after reset when a property changes value.
        ///
        /// <strong>Note:</strong> Components should silently ignore properties
        /// that do not affect the operation of the component.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The value of the property.</param>
        /// <exception cref="XMLConfigurationException">when a property is not recognized or cannot be set</exception>
        public virtual void SetProperty(string propertyId, object value)
        {

            //
            // Xerces properties
            //

            if (propertyId.StartsWith(Constants.XERCES_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = propertyId.Length - Constants.XERCES_PROPERTY_PREFIX.Length;

                if (suffixLength == Constants.ERROR_HANDLER_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.ERROR_HANDLER_PROPERTY, StringComparison.Ordinal)) {
                    fErrorHandler = (XMLErrorHandler)value;
                }
            }
        }

        // setProperty(String,Object)
        /// <summary>
        /// Returns the default state for a feature, or null if this
        /// component does not want to report a default value for this
        /// feature.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        public virtual bool? GetFeatureDefault(string featureId)
        {
            for (int i = 0; i < RECOGNIZED_FEATURES.Length; i++) {
                if (RECOGNIZED_FEATURES[i].Equals(featureId, StringComparison.Ordinal)) {
                    return FEATURE_DEFAULTS[i];
                }
            }
            return null;
        }

        // getFeatureDefault(String):Boolean
        /// <summary>
        /// Returns the default state for a property, or null if this
        /// component does not want to report a default value for this
        /// property.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        public virtual object GetPropertyDefault(string propertyId)
        {
            for (int i = 0; i < RECOGNIZED_PROPERTIES.Length; i++) {
                if (RECOGNIZED_PROPERTIES[i].Equals(propertyId, StringComparison.Ordinal)) {
                    return PROPERTY_DEFAULTS[i];
                }
            }
            return null;
        }

        // getPropertyDefault(String):Object
        /// <summary>Get the internal XMLErrrorHandler.</summary>
        public virtual XMLErrorHandler ErrorHandler
        {
            get
            {
                return fErrorHandler;
            }
        }

        /// <summary>
        /// Gets the internal XMLErrorHandler
        /// as SAX ErrorHandler.
        /// </summary>
        public virtual ErrorHandler SAXErrorHandler
        {
            get
            {
                if (fSaxProxy == null) {
                    fSaxProxy = new SAXErrorHandlerProxy(this);
                }
                return fSaxProxy;
            }
        }

        // PORT: Java anonymous ErrorHandlerProxy in getSAXErrorHandler; reads the current handler.
        private sealed class SAXErrorHandlerProxy : ErrorHandlerProxy
        {
            private readonly XMLErrorReporter outer;

            internal SAXErrorHandlerProxy(XMLErrorReporter outer)
            {
                this.outer = outer;
            }

            protected internal override XMLErrorHandler ErrorHandler => outer.fErrorHandler;
        }
    }
}
