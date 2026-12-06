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
// (org/apache/xerces/parsers/SecureProcessingConfiguration.java, commit 12a1d295).

using System;
using System.IO;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Grammars;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Xni.XMLDTDHandlerConstants;

namespace LiquidTechnologies.Xerces.Parsers
{
    /// <summary>This configuration enhances Xerces support for the JAXP secure processing feature.</summary>
    public sealed class SecureProcessingConfiguration : XIncludeAwareParserConfiguration
    {
        //
        // Constants
        //
        /// <summary>Property identifier: security manager.</summary>
        private static readonly string SECURITY_MANAGER_PROPERTY = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        /// <summary>Property identifier: entity resolver.</summary>
        private static readonly string ENTITY_RESOLVER_PROPERTY = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        /// <summary>Feature identifier: external general entities.</summary>
        private new static readonly string EXTERNAL_GENERAL_ENTITIES = Constants.SAX_FEATURE_PREFIX + Constants.EXTERNAL_GENERAL_ENTITIES_FEATURE;

        /// <summary>Feature identifier: external parameter entities.</summary>
        private new static readonly string EXTERNAL_PARAMETER_ENTITIES = Constants.SAX_FEATURE_PREFIX + Constants.EXTERNAL_PARAMETER_ENTITIES_FEATURE;

        /// <summary>Feature identifier: load external DTD.</summary>
        private new static readonly string LOAD_EXTERNAL_DTD = Constants.XERCES_FEATURE_PREFIX + Constants.LOAD_EXTERNAL_DTD_FEATURE;

        /// <summary>Set to true for debugging</summary>
        private static readonly bool DEBUG = IsDebugEnabled();

        /// <summary>Cache the contents of the jaxp.properties file, if used.</summary>
        private static JavaProperties jaxpProperties = null; // PORT: java.util.Properties

        /// <summary>Cache the timestamp of the jaxp.properties file, if used.</summary>
        private static long lastModified = -1;

        /// <summary>Xerces SecurityManager default value for entity expansion limit. *</summary>
        private const int SECURITY_MANAGER_DEFAULT_ENTITY_EXPANSION_LIMIT = 100000;

        /// <summary>Xerces SecurityManager default value of number of nodes created. *</summary>
        private const int SECURITY_MANAGER_DEFAULT_MAX_OCCUR_NODE_LIMIT = 3000;

        private const string ENTITY_EXPANSION_LIMIT_PROPERTY_NAME = "jdk.xml.entityExpansionLimit";

        private const string MAX_OCCUR_LIMIT_PROPERTY_NAME = "jdk.xml.maxOccur";

        private const string TOTAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME = "jdk.xml.totalEntitySizeLimit";

        private const string MAX_GENERAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME = "jdk.xml.maxGeneralEntitySizeLimit";

        private const string MAX_PARAMETER_ENTITY_SIZE_LIMIT_PROPERTY_NAME = "jdk.xml.maxParameterEntitySizeLimit";

        private const string RESOLVE_EXTERNAL_ENTITIES_PROPERTY_NAME = "jdk.xml.resolveExternalEntities";

        private const int ENTITY_EXPANSION_LIMIT_DEFAULT_VALUE = 64000;

        private const int MAX_OCCUR_LIMIT_DEFAULT_VALUE = 5000;

        private const int TOTAL_ENTITY_SIZE_LIMIT_DEFAULT_VALUE = 50000000;

        private const int MAX_GENERAL_ENTITY_SIZE_LIMIT_DEFAULT_VALUE = int.MaxValue;

        private const int MAX_PARAMETER_ENTITY_SIZE_LIMIT_DEFAULT_VALUE = int.MaxValue;

        private static readonly bool RESOLVE_EXTERNAL_ENTITIES_DEFAULT_VALUE = true;

        internal readonly int ENTITY_EXPANSION_LIMIT_SYSTEM_VALUE;

        internal readonly int MAX_OCCUR_LIMIT_SYSTEM_VALUE;

        internal readonly int TOTAL_ENTITY_SIZE_LIMIT_SYSTEM_VALUE;

        internal readonly int MAX_GENERAL_ENTITY_SIZE_LIMIT_SYSTEM_VALUE;

        internal readonly int MAX_PARAMETER_ENTITY_SIZE_LIMIT_SYSTEM_VALUE;

        internal readonly bool RESOLVE_EXTERNAL_ENTITIES_SYSTEM_VALUE;

        //
        // Fields
        //
        private readonly bool fJavaSecurityManagerEnabled;

        private bool fLimitSpecified;

        private SecurityManager fSecurityManager;

        private InternalEntityMonitor fInternalEntityMonitor;

        private readonly ExternalEntityMonitor fExternalEntityMonitor;

        private int fTotalEntitySize = 0;

        /// <summary>Default constructor.</summary>
        public SecureProcessingConfiguration() : this(null, null, null)
        {
        }

        // <init>()
        /// <summary>Constructs a parser configuration using the specified symbol table.</summary>
        /// <param name="symbolTable">the symbol table to use</param>
        public SecureProcessingConfiguration(SymbolTable symbolTable) : this(symbolTable, null, null)
        {
        }

        // <init>(SymbolTable)
        /// <summary>
        /// Constructs a parser configuration using the specified symbol table and
        /// grammar pool.
        /// </summary>
        /// <param name="symbolTable">the symbol table to use</param>
        /// <param name="grammarPool">the grammar pool to use</param>
        public SecureProcessingConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool) : this(symbolTable, grammarPool, null)
        {
        }

        // <init>(SymbolTable,XMLGrammarPool)
        /// <summary>
        /// Constructs a parser configuration using the specified symbol table,
        /// grammar pool, and parent settings.
        /// </summary>
        /// <param name="symbolTable">the symbol table to use</param>
        /// <param name="grammarPool">the grammar pool to use</param>
        /// <param name="parentSettings">the parent settings</param>
        public SecureProcessingConfiguration(SymbolTable symbolTable, XMLGrammarPool grammarPool, XMLComponentManager parentSettings) : base(symbolTable, grammarPool, parentSettings)
        {

            fJavaSecurityManagerEnabled = (JavaSystem.GetSecurityManager() != null);
            ENTITY_EXPANSION_LIMIT_SYSTEM_VALUE = GetPropertyValue(ENTITY_EXPANSION_LIMIT_PROPERTY_NAME, ENTITY_EXPANSION_LIMIT_DEFAULT_VALUE);
            MAX_OCCUR_LIMIT_SYSTEM_VALUE = GetPropertyValue(MAX_OCCUR_LIMIT_PROPERTY_NAME, MAX_OCCUR_LIMIT_DEFAULT_VALUE);
            TOTAL_ENTITY_SIZE_LIMIT_SYSTEM_VALUE = GetPropertyValue(TOTAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, TOTAL_ENTITY_SIZE_LIMIT_DEFAULT_VALUE);
            MAX_GENERAL_ENTITY_SIZE_LIMIT_SYSTEM_VALUE = GetPropertyValue(MAX_GENERAL_ENTITY_SIZE_LIMIT_PROPERTY_NAME, MAX_GENERAL_ENTITY_SIZE_LIMIT_DEFAULT_VALUE);
            MAX_PARAMETER_ENTITY_SIZE_LIMIT_SYSTEM_VALUE = GetPropertyValue(MAX_PARAMETER_ENTITY_SIZE_LIMIT_PROPERTY_NAME, MAX_PARAMETER_ENTITY_SIZE_LIMIT_DEFAULT_VALUE);
            RESOLVE_EXTERNAL_ENTITIES_SYSTEM_VALUE = GetPropertyValue(RESOLVE_EXTERNAL_ENTITIES_PROPERTY_NAME, RESOLVE_EXTERNAL_ENTITIES_DEFAULT_VALUE);
            if (fJavaSecurityManagerEnabled || fLimitSpecified) {
                if (!RESOLVE_EXTERNAL_ENTITIES_SYSTEM_VALUE) {
                    base.SetFeature(EXTERNAL_GENERAL_ENTITIES, false);
                    base.SetFeature(EXTERNAL_PARAMETER_ENTITIES, false);
                    base.SetFeature(LOAD_EXTERNAL_DTD, false);
                }
                fSecurityManager = new LiquidTechnologies.Xerces.Util.SecurityManager();
                fSecurityManager.EntityExpansionLimit = ENTITY_EXPANSION_LIMIT_SYSTEM_VALUE;
                fSecurityManager.MaxOccurNodeLimit = MAX_OCCUR_LIMIT_SYSTEM_VALUE;
                base.SetProperty(SECURITY_MANAGER_PROPERTY, fSecurityManager);
            }
            fExternalEntityMonitor = new ExternalEntityMonitor(this);
            base.SetProperty(ENTITY_RESOLVER_PROPERTY, fExternalEntityMonitor);
        }

        internal void CheckEntitySizeLimits(int sizeOfEntity, int delta, bool isPE)
        {
            fTotalEntitySize += delta;
            if (fTotalEntitySize > TOTAL_ENTITY_SIZE_LIMIT_SYSTEM_VALUE) {
                fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                        "TotalEntitySizeLimitExceeded",
                        new object[] {JavaInteger.ValueOf(TOTAL_ENTITY_SIZE_LIMIT_SYSTEM_VALUE)},
                        XMLErrorReporter.SEVERITY_FATAL_ERROR);
            }
            if (isPE) {
                if (sizeOfEntity > MAX_PARAMETER_ENTITY_SIZE_LIMIT_SYSTEM_VALUE) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                            "MaxParameterEntitySizeLimitExceeded",
                            new object[] {JavaInteger.ValueOf(MAX_PARAMETER_ENTITY_SIZE_LIMIT_SYSTEM_VALUE)},
                            XMLErrorReporter.SEVERITY_FATAL_ERROR);
                }
            }
            else if (sizeOfEntity > MAX_GENERAL_ENTITY_SIZE_LIMIT_SYSTEM_VALUE) {
                fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                        "MaxGeneralEntitySizeLimitExceeded",
                        new object[] {JavaInteger.ValueOf(MAX_GENERAL_ENTITY_SIZE_LIMIT_SYSTEM_VALUE)},
                        XMLErrorReporter.SEVERITY_FATAL_ERROR);
            }
        }

        /// <summary>Returns the value of a property.</summary>
        /// <param name="propertyId">the property identifier</param>
        /// <returns>the value of the property</returns>
        /// <exception cref="XMLConfigurationException">
        /// Thrown for configuration error.
        ///                                   In general, components should
        ///                                   only throw this exception if
        ///                                   it is <strong>really</strong>
        ///                                   a critical error.
        /// </exception>
        public override object GetProperty(string propertyId)
        {
            if (SECURITY_MANAGER_PROPERTY.Equals(propertyId, StringComparison.Ordinal)) {
                return fSecurityManager;
            }
            else if (ENTITY_RESOLVER_PROPERTY.Equals(propertyId, StringComparison.Ordinal)) {
                return fExternalEntityMonitor;
            }
            return base.GetProperty(propertyId);
        }

        /// <summary>setProperty</summary>
        /// <param name="propertyId"></param>
        /// <param name="value"></param>
        public override void SetProperty(string propertyId, object value)
        {
            if (SECURITY_MANAGER_PROPERTY.Equals(propertyId, StringComparison.Ordinal)) {
                // Do not allow the Xerces SecurityManager to be
                // removed if the Java SecurityManager has been installed.
                if (value == null && fJavaSecurityManagerEnabled) {
                    return;
                }
                fSecurityManager = (SecurityManager) value;
                if (fSecurityManager != null) {
                    // Override SecurityManager default values with the system property / jaxp.properties / config default determined values.
                    if (fSecurityManager.EntityExpansionLimit == SECURITY_MANAGER_DEFAULT_ENTITY_EXPANSION_LIMIT) {
                        fSecurityManager.EntityExpansionLimit = ENTITY_EXPANSION_LIMIT_SYSTEM_VALUE;
                    }
                    if (fSecurityManager.MaxOccurNodeLimit == SECURITY_MANAGER_DEFAULT_MAX_OCCUR_NODE_LIMIT) {
                        fSecurityManager.MaxOccurNodeLimit = MAX_OCCUR_LIMIT_SYSTEM_VALUE;
                    }
                }
            }
            else if (ENTITY_RESOLVER_PROPERTY.Equals(propertyId, StringComparison.Ordinal)) {
                fExternalEntityMonitor.EntityResolver = (XMLEntityResolver) value;
                return;
            }
            base.SetProperty(propertyId, value);
        }

        /// <summary>Configures the XML 1.0 pipeline.</summary>
        protected internal override void ConfigurePipeline()
        {
            base.ConfigurePipeline();
            ConfigurePipelineCommon(true);
        }

        /// <summary>Configures the XML 1.1 pipeline.</summary>
        protected internal override void ConfigureXML11Pipeline()
        {
            base.ConfigureXML11Pipeline();
            ConfigurePipelineCommon(false);
        }

        private void ConfigurePipelineCommon(bool isXML10)
        {
            if (fSecurityManager != null) {
                fTotalEntitySize = 0;
                if (fInternalEntityMonitor == null) {
                    fInternalEntityMonitor = new InternalEntityMonitor(this);
                }
                // Reconfigure DTD pipeline. Insert internal entity decl monitor.
                XMLDTDScanner dtdScanner;
                XMLDTDProcessor dtdProcessor;
                if (isXML10) {
                    dtdScanner = fDTDScanner;
                    dtdProcessor = fDTDProcessor;
                }
                else {
                    dtdScanner = fXML11DTDScanner;
                    dtdProcessor = fXML11DTDProcessor;
                }
                dtdScanner.DTDHandler = fInternalEntityMonitor;
                fInternalEntityMonitor.DTDSource = dtdScanner;
                fInternalEntityMonitor.DTDHandler = dtdProcessor;
                dtdProcessor.DTDSource = fInternalEntityMonitor;
            }
        }

        private int GetPropertyValue(string propertyName, int defaultValue)
        {

            // Step #1: Use the system property first
            try {
                string propertyValue = SecuritySupport.GetSystemProperty(propertyName);
                if (propertyValue != null && propertyValue.Length > 0) {
                    if (DEBUG) {
                        DebugPrintln("found system property \"" + propertyName + "\", value=" + propertyValue);
                    }
                    int intValue = JavaInteger.ParseInt(propertyValue);
                    fLimitSpecified = true;
                    if (intValue > 0) {
                        return intValue;
                    }
                    // Treat 0 and negative numbers as no limit (i.e. max integer).
                    return int.MaxValue;
                }
            }
            // The VM ran out of memory or there was some other serious problem. Re-throw.
            catch (OutOfMemoryException) { // PORT: Java VirtualMachineError (.NET cannot catch a stack overflow)
                throw;
            }
            // ThreadDeath should always be re-thrown
            catch (System.Threading.ThreadAbortException) { // PORT: Java ThreadDeath
                throw;
            }
            catch (Exception e) {
                // Ignore all other exceptions/errors and continue w/ next location
                if (DEBUG) {
                    DebugPrintln(e.GetType().Name + ": " + e.Message);
                    e.PrintStackTrace();
                }
            }

            // Step #2: Use $java.home/lib/jaxp.properties
            try {
                bool fExists = false;
                FileInfo f = null;
                try {
                    string javah = SecuritySupport.GetSystemProperty("java.home");
                    string configFile = javah + System.IO.Path.DirectorySeparatorChar +
                            "lib" + System.IO.Path.DirectorySeparatorChar + "jaxp.properties";

                    f = new FileInfo(configFile);
                    fExists = SecuritySupport.GetFileExists(f);

                }
                catch (System.Security.SecurityException) {
                    // If there is a security exception, move on to next location.
                    lastModified = -1;
                    jaxpProperties = null;
                }

                lock (typeof(SecureProcessingConfiguration)) {

                    bool runBlock = false;
                    FileStream fis = null;

                    try {
                        if (lastModified >= 0) {
                            // File has been modified, or didn't previously exist.
                            // Need to reload properties
                            if ((fExists) &&
                                (lastModified < (lastModified = SecuritySupport.GetLastModified(f)))) {
                                runBlock = true;
                            }
                            else {
                                if (!fExists) {
                                    // file existed, but it's been deleted.
                                    lastModified = -1;
                                    jaxpProperties = null;
                                }
                            }
                        }
                        else {
                            if (fExists) {
                                // File didn't exist, but it does now.
                                runBlock = true;
                                lastModified = SecuritySupport.GetLastModified(f);
                            }
                        }

                        if (runBlock == true) {
                            // Try to read from $java.home/lib/jaxp.properties
                            jaxpProperties = new JavaProperties();

                            fis = SecuritySupport.GetFileInputStream(f);
                            jaxpProperties.Load(fis);
                        }

                    }
                    catch (Exception) {
                        lastModified = -1;
                        jaxpProperties = null;
                        // assert(x instanceof FileNotFoundException
                        //        || x instanceof SecurityException)
                        // In both cases, ignore and return the default value
                    }
                    finally {
                        // try to close the input stream if one was opened.
                        if (fis != null) {
                            try {
                                fis.Close();
                            }
                            // Ignore the exception.
                            catch (IOException) {}
                        }
                    }
                }

                if (jaxpProperties != null) {
                    string propertyValue = jaxpProperties.GetProperty(propertyName);
                    if (propertyValue != null && propertyValue.Length > 0) {
                        if (DEBUG) {
                            DebugPrintln("found \"" + propertyName + "\" in jaxp.properties, value=" + propertyValue);
                        }
                        int intValue = JavaInteger.ParseInt(propertyValue);
                        fLimitSpecified = true;
                        if (intValue > 0) {
                            return intValue;
                        }
                        // Treat 0 and negative numbers as no limit (i.e. max integer).
                        return int.MaxValue;
                    }
                }
            }
            // The VM ran out of memory or there was some other serious problem. Re-throw.
            catch (OutOfMemoryException) { // PORT: Java VirtualMachineError (.NET cannot catch a stack overflow)
                throw;
            }
            // ThreadDeath should always be re-thrown
            catch (System.Threading.ThreadAbortException) { // PORT: Java ThreadDeath
                throw;
            }
            catch (Exception e) {
                // Ignore all other exceptions/errors and return the default value.
                if (DEBUG) {
                    DebugPrintln(e.GetType().Name + ": " + e.Message);
                    e.PrintStackTrace();
                }
            }

            // Step #3: Return the default value.
            return defaultValue;
        }

        private bool GetPropertyValue(string propertyName, bool defaultValue)
        {

            // Step #1: Use the system property first
            try {
                string propertyValue = SecuritySupport.GetSystemProperty(propertyName);
                if (propertyValue != null && propertyValue.Length > 0) {
                    if (DEBUG) {
                        DebugPrintln("found system property \"" + propertyName + "\", value=" + propertyValue);
                    }
                    bool booleanValue = JavaBoolean.ValueOf(propertyValue).Value;
                    fLimitSpecified = true;
                    return booleanValue;
                }
            }
            // The VM ran out of memory or there was some other serious problem. Re-throw.
            catch (OutOfMemoryException) { // PORT: Java VirtualMachineError (.NET cannot catch a stack overflow)
                throw;
            }
            // ThreadDeath should always be re-thrown
            catch (System.Threading.ThreadAbortException) { // PORT: Java ThreadDeath
                throw;
            }
            catch (Exception e) {
                // Ignore all other exceptions/errors and continue w/ next location
                if (DEBUG) {
                    DebugPrintln(e.GetType().Name + ": " + e.Message);
                    e.PrintStackTrace();
                }
            }

            // Step #2: Use $java.home/lib/jaxp.properties
            try {
                bool fExists = false;
                FileInfo f = null;
                try {
                    string javah = SecuritySupport.GetSystemProperty("java.home");
                    string configFile = javah + System.IO.Path.DirectorySeparatorChar +
                            "lib" + System.IO.Path.DirectorySeparatorChar + "jaxp.properties";

                    f = new FileInfo(configFile);
                    fExists = SecuritySupport.GetFileExists(f);

                }
                catch (System.Security.SecurityException) {
                    // If there is a security exception, move on to next location.
                    lastModified = -1;
                    jaxpProperties = null;
                }

                lock (typeof(SecureProcessingConfiguration)) {

                    bool runBlock = false;
                    FileStream fis = null;

                    try {
                        if (lastModified >= 0) {
                            // File has been modified, or didn't previously exist.
                            // Need to reload properties
                            if ((fExists) &&
                                (lastModified < (lastModified = SecuritySupport.GetLastModified(f)))) {
                                runBlock = true;
                            }
                            else {
                                if (!fExists) {
                                    // file existed, but it's been deleted.
                                    lastModified = -1;
                                    jaxpProperties = null;
                                }
                            }
                        }
                        else {
                            if (fExists) {
                                // File didn't exist, but it does now.
                                runBlock = true;
                                lastModified = SecuritySupport.GetLastModified(f);
                            }
                        }

                        if (runBlock == true) {
                            // Try to read from $java.home/lib/jaxp.properties
                            jaxpProperties = new JavaProperties();

                            fis = SecuritySupport.GetFileInputStream(f);
                            jaxpProperties.Load(fis);
                        }

                    }
                    catch (Exception) {
                        lastModified = -1;
                        jaxpProperties = null;
                        // assert(x instanceof FileNotFoundException
                        //        || x instanceof SecurityException)
                        // In both cases, ignore and return the default value
                    }
                    finally {
                        // try to close the input stream if one was opened.
                        if (fis != null) {
                            try {
                                fis.Close();
                            }
                            // Ignore the exception.
                            catch (IOException) {}
                        }
                    }
                }

                if (jaxpProperties != null) {
                    string propertyValue = jaxpProperties.GetProperty(propertyName);
                    if (propertyValue != null && propertyValue.Length > 0) {
                        if (DEBUG) {
                            DebugPrintln("found \"" + propertyName + "\" in jaxp.properties, value=" + propertyValue);
                        }
                        bool booleanValue = JavaBoolean.ValueOf(propertyValue).Value;
                        fLimitSpecified = true;
                        return booleanValue;
                    }
                }
            }
            // The VM ran out of memory or there was some other serious problem. Re-throw.
            catch (OutOfMemoryException) { // PORT: Java VirtualMachineError (.NET cannot catch a stack overflow)
                throw;
            }
            // ThreadDeath should always be re-thrown
            catch (System.Threading.ThreadAbortException) { // PORT: Java ThreadDeath
                throw;
            }
            catch (Exception e) {
                // Ignore all other exceptions/errors and return the default value.
                if (DEBUG) {
                    DebugPrintln(e.GetType().Name + ": " + e.Message);
                    e.PrintStackTrace();
                }
            }

            // Step #3: Return the default value.
            return defaultValue;
        }

        //
        // Private static methods
        //
        /// <summary>Returns true if debug has been enabled.</summary>
        private static bool IsDebugEnabled()
        {
            try {
                string val = SecuritySupport.GetSystemProperty("xerces.debug");
                // Allow simply setting the prop to turn on debug
                return (val != null && (!"false".Equals(val, StringComparison.Ordinal)));
            }
            catch (System.Security.SecurityException) {}
            return false;
        }

        // isDebugEnabled()
        /// <summary>Prints a message to standard error if debugging is enabled.</summary>
        private static void DebugPrintln(string msg)
        {
            if (DEBUG) {
                Console.Error.WriteLine("XERCES: " + msg);
            }
        }

        // debugPrintln(String)
        /// <summary>
        /// XMLDTDFilter which checks limits imposed by the application
        /// on the sizes of general and parameter entities.
        /// </summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        internal sealed class InternalEntityMonitor : XMLDTDFilter
        {
            private readonly SecureProcessingConfiguration outer;

            /// <summary>DTD source and handler. *</summary>
            private XMLDTDSource fDTDSource;

            private XMLDTDHandler fDTDHandler;

            public InternalEntityMonitor(SecureProcessingConfiguration outer)
            {
                this.outer = outer;
            }

            /*
            * XMLDTDHandler methods
            */
            public void StartDTD(XMLLocator locator, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.StartDTD(locator, augmentations);
                }
            }

            public void StartParameterEntity(string name, XMLResourceIdentifier identifier, string encoding, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.StartParameterEntity(name, identifier, encoding, augmentations);
                }
            }

            public void TextDecl(string version, string encoding, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.TextDecl(version, encoding, augmentations);
                }
            }

            public void EndParameterEntity(string name, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.EndParameterEntity(name, augmentations);
                }
            }

            public void StartExternalSubset(XMLResourceIdentifier identifier, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.StartExternalSubset(identifier, augmentations);
                }
            }

            public void EndExternalSubset(Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.EndExternalSubset(augmentations);
                }
            }

            public void Comment(XMLString text, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.Comment(text, augmentations);
                }
            }

            public void ProcessingInstruction(string target, XMLString data, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.ProcessingInstruction(target, data, augmentations);
                }
            }

            public void ElementDecl(string name, string contentModel, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.ElementDecl(name, contentModel, augmentations);
                }
            }

            public void StartAttlist(string elementName, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.StartAttlist(elementName, augmentations);
                }
            }

            public void AttributeDecl(string elementName, string attributeName, string type, string[] enumeration, string defaultType, XMLString defaultValue, XMLString nonNormalizedDefaultValue, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.AttributeDecl(elementName, attributeName,
                            type, enumeration, defaultType,
                            defaultValue, nonNormalizedDefaultValue,
                            augmentations);
                }
            }

            public void EndAttlist(Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.EndAttlist(augmentations);
                }
            }

            public void InternalEntityDecl(string name, XMLString text, XMLString nonNormalizedText, Augmentations augmentations)
            {
                outer.CheckEntitySizeLimits(text.length, text.length, name != null && name.StartsWith("%", StringComparison.Ordinal));
                if (fDTDHandler != null) {
                    fDTDHandler.InternalEntityDecl(name, text,
                            nonNormalizedText, augmentations);
                }
            }

            public void ExternalEntityDecl(string name, XMLResourceIdentifier identifier, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.ExternalEntityDecl(name, identifier, augmentations);
                }
            }

            public void UnparsedEntityDecl(string name, XMLResourceIdentifier identifier, string notation, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.UnparsedEntityDecl(name, identifier, notation, augmentations);
                }
            }

            public void NotationDecl(string name, XMLResourceIdentifier identifier, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.NotationDecl(name, identifier, augmentations);
                }
            }

            public void StartConditional(short type, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.StartConditional(type, augmentations);
                }
            }

            public void IgnoredCharacters(XMLString text, Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.IgnoredCharacters(text, augmentations);
                }
            }

            public void EndConditional(Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.EndConditional(augmentations);
                }
            }

            public void EndDTD(Augmentations augmentations)
            {
                if (fDTDHandler != null) {
                    fDTDHandler.EndDTD(augmentations);
                }
            }

            public XMLDTDSource DTDSource
            {
                get
                {
                    return fDTDSource;
                }
                set
                {
                    fDTDSource = value;
                }
            }

            public XMLDTDHandler DTDHandler
            {
                get
                {
                    return fDTDHandler;
                }
                set
                {
                    fDTDHandler = value;
                }
            }
        }

        /// <summary>
        /// XMLEntityResolver which checks limits imposed by the application
        /// on the sizes of general and parameter entities.
        /// </summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        internal sealed class ExternalEntityMonitor : XMLEntityResolver
        {
            private readonly SecureProcessingConfiguration outer;

            internal ExternalEntityMonitor(SecureProcessingConfiguration outer)
            {
                this.outer = outer;
            }

            /// <summary>java.io.InputStream wrapper which check entity size limits.</summary>
            // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
            internal sealed class InputStreamMonitor : JavaFilterInputStream
            {
                private readonly ExternalEntityMonitor outer;

                private readonly bool isPE;

                private int size = 0;

                internal InputStreamMonitor(ExternalEntityMonitor outer, Stream @in, bool isPE) : base(@in)
                {
                    this.outer = outer;

                    this.isPE = isPE;
                }

                public override int ReadByte()
                {
                    int i = base.ReadByte();
                    if (i != -1) {
                        ++size;
                        outer.outer.CheckEntitySizeLimits(size, 1, isPE);
                    }
                    return i;
                }

                public override int Read(byte[] b, int off, int len)
                {
                    int i = base.Read(b, off, len);
                    if (i > 0) {
                        size += i;
                        outer.outer.CheckEntitySizeLimits(size, i, isPE);
                    }
                    return i;
                }
            }

            /// <summary>java.io.Reader wrapper which check entity size limits.</summary>
            // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
            internal sealed class ReaderMonitor : JavaFilterReader
            {
                private readonly ExternalEntityMonitor outer;

                private readonly bool isPE;

                private int size = 0;

                internal ReaderMonitor(ExternalEntityMonitor outer, TextReader @in, bool isPE) : base(@in)
                {
                    this.outer = outer;

                    this.isPE = isPE;
                }

                public override int Read()
                {
                    int i = base.Read();
                    if (i != -1) {
                        ++size;
                        outer.outer.CheckEntitySizeLimits(size, 1, isPE);
                    }
                    return i;
                }

                public override int Read(char[] cbuf, int off, int len)
                {
                    int i = base.Read(cbuf, off, len);
                    if (i > 0) {
                        size += i;
                        outer.outer.CheckEntitySizeLimits(size, i, isPE);
                    }
                    return i;
                }
            }

            private XMLEntityResolver fEntityResolver;

            public XMLInputSource ResolveEntity(XMLResourceIdentifier resourceIdentifier)
            {
                XMLInputSource source = null;
                if (fEntityResolver != null) {
                    source = fEntityResolver.ResolveEntity(resourceIdentifier);
                }
                if (outer.fSecurityManager != null && resourceIdentifier is XMLEntityDescription) {
                    string name = ((XMLEntityDescription) resourceIdentifier).EntityName;
                    bool isPE = name != null && name.StartsWith("%", StringComparison.Ordinal);
                    if (source == null) {
                        string publicId = resourceIdentifier.PublicId;
                        string systemId = resourceIdentifier.ExpandedSystemId;
                        string baseSystemId = resourceIdentifier.BaseSystemId;
                        source = new XMLInputSource(publicId, systemId, baseSystemId);
                    }
                    TextReader reader = source.CharacterStream;
                    if (reader != null) {
                        source.CharacterStream = new ReaderMonitor(this, reader, isPE);
                    }
                    else {
                        Stream stream = source.ByteStream;
                        if (stream != null) {
                            source.ByteStream = new InputStreamMonitor(this, stream, isPE);
                        }
                        else {
                            string systemId = resourceIdentifier.ExpandedSystemId;
                            Uri url = JavaUrl.NewUrl(systemId);
                            stream = url.OpenStream();
                            source.ByteStream = new InputStreamMonitor(this, stream, isPE);
                        }
                    }
                }
                return source;
            }

            // setEntityResolver(XMLEntityResolver)
            /// <summary>Returns the XNI entity resolver.</summary>
            public XMLEntityResolver EntityResolver
            {
                get
                {
                    return fEntityResolver;
                }
                // <summary>Sets the XNI entity resolver.</summary>
                set
                {
                    fEntityResolver = value;
                }
            }

            // getEntityResolver():XMLEntityResolver
        }
    }
}
