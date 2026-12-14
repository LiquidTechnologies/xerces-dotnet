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
// (org/apache/xerces/impl/XMLEntityManager.java, commit 12a1d295).

using System;
using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.Xml.Sax;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl.Dtd;
using LiquidTechnologies.Xerces.Impl.Io;
using LiquidTechnologies.Xerces.Impl.Msg;
using LiquidTechnologies.Xerces.Impl.Validation;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xni.Parser;
using static LiquidTechnologies.Xerces.Apis.Org.W3c.Dom.NodeConstants;

namespace LiquidTechnologies.Xerces.Impl
{
    /// <summary>
    /// The entity manager handles the registration of general and parameter
    /// entities; resolves entities; and starts entities. The entity manager
    /// is a central component in a standard parser configuration and this
    /// class works directly with the entity scanner to manage the underlying
    /// xni.
    ///
    /// This component requires the following features and properties from the
    /// component manager that uses it:
    /// <ul>
    ///  <li>http://xml.org/sax/features/validation</li>
    ///  <li>http://xml.org/sax/features/external-general-entities</li>
    ///  <li>http://xml.org/sax/features/external-parameter-entities</li>
    ///  <li>http://apache.org/xml/features/allow-java-encodings</li>
    ///  <li>http://apache.org/xml/properties/internal/symbol-table</li>
    ///  <li>http://apache.org/xml/properties/internal/error-reporter</li>
    ///  <li>http://apache.org/xml/properties/internal/entity-resolver</li>
    /// </ul>
    /// </summary>
    public class XMLEntityManager : XMLComponent, XMLEntityResolver
    {
        //
        // Constants
        //
        /// <summary>Default buffer size (2048).</summary>
        public const int DEFAULT_BUFFER_SIZE = 2048;

        /// <summary>Default buffer size before we've finished with the XMLDecl:</summary>
        public const int DEFAULT_XMLDECL_BUFFER_SIZE = 64;

        /// <summary>Default internal entity buffer size (512).</summary>
        public const int DEFAULT_INTERNAL_BUFFER_SIZE = 512;

        // feature identifiers
        /// <summary>Feature identifier: validation.</summary>
        protected internal static readonly string VALIDATION = Constants.SAX_FEATURE_PREFIX + Constants.VALIDATION_FEATURE;

        /// <summary>Feature identifier: external general entities.</summary>
        protected internal static readonly string EXTERNAL_GENERAL_ENTITIES = Constants.SAX_FEATURE_PREFIX + Constants.EXTERNAL_GENERAL_ENTITIES_FEATURE;

        /// <summary>Feature identifier: external parameter entities.</summary>
        protected internal static readonly string EXTERNAL_PARAMETER_ENTITIES = Constants.SAX_FEATURE_PREFIX + Constants.EXTERNAL_PARAMETER_ENTITIES_FEATURE;

        /// <summary>Feature identifier: allow Java encodings.</summary>
        protected internal static readonly string ALLOW_JAVA_ENCODINGS = Constants.XERCES_FEATURE_PREFIX + Constants.ALLOW_JAVA_ENCODINGS_FEATURE;

        /// <summary>Feature identifier: warn on duplicate EntityDef</summary>
        protected internal static readonly string WARN_ON_DUPLICATE_ENTITYDEF = Constants.XERCES_FEATURE_PREFIX +Constants.WARN_ON_DUPLICATE_ENTITYDEF_FEATURE;

        /// <summary>Feature identifier: standard uri conformant</summary>
        protected internal static readonly string STANDARD_URI_CONFORMANT = Constants.XERCES_FEATURE_PREFIX +Constants.STANDARD_URI_CONFORMANT_FEATURE;

        protected internal static readonly string PARSER_SETTINGS = Constants.XERCES_FEATURE_PREFIX + Constants.PARSER_SETTINGS;

        // property identifiers
        /// <summary>Property identifier: symbol table.</summary>
        protected internal static readonly string SYMBOL_TABLE = Constants.XERCES_PROPERTY_PREFIX + Constants.SYMBOL_TABLE_PROPERTY;

        /// <summary>Property identifier: error reporter.</summary>
        protected internal static readonly string ERROR_REPORTER = Constants.XERCES_PROPERTY_PREFIX + Constants.ERROR_REPORTER_PROPERTY;

        /// <summary>Property identifier: entity resolver.</summary>
        protected internal static readonly string ENTITY_RESOLVER = Constants.XERCES_PROPERTY_PREFIX + Constants.ENTITY_RESOLVER_PROPERTY;

        // property identifier:  ValidationManager
        protected internal static readonly string VALIDATION_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.VALIDATION_MANAGER_PROPERTY;

        /// <summary>property identifier: buffer size.</summary>
        protected internal static readonly string BUFFER_SIZE = Constants.XERCES_PROPERTY_PREFIX + Constants.BUFFER_SIZE_PROPERTY;

        /// <summary>property identifier: security manager.</summary>
        protected internal static readonly string SECURITY_MANAGER = Constants.XERCES_PROPERTY_PREFIX + Constants.SECURITY_MANAGER_PROPERTY;

        // recognized features and properties
        /// <summary>Recognized features.</summary>
        private static readonly string[] RECOGNIZED_FEATURES = {
        VALIDATION,
        EXTERNAL_GENERAL_ENTITIES,
        EXTERNAL_PARAMETER_ENTITIES,
        ALLOW_JAVA_ENCODINGS,
        WARN_ON_DUPLICATE_ENTITYDEF,
        STANDARD_URI_CONFORMANT
    };

        /// <summary>Feature defaults.</summary>
        private static readonly bool?[] FEATURE_DEFAULTS = {
        null,
        true,
        true,
        false,
        false,
        false
    };

        /// <summary>Recognized properties.</summary>
        private static readonly string[] RECOGNIZED_PROPERTIES = {
        SYMBOL_TABLE,
        ERROR_REPORTER,
        ENTITY_RESOLVER,
        VALIDATION_MANAGER,
        BUFFER_SIZE,
        SECURITY_MANAGER,
    };

        /// <summary>Property defaults.</summary>
        private static readonly object[] PROPERTY_DEFAULTS = {
        null,
        null,
        null,
        null,
        JavaInteger.ValueOf(DEFAULT_BUFFER_SIZE),
        null,
    };

        private const string XMLEntity = "[xml]";

        private const string DTDEntity = "[dtd]";

        // debugging
        /// <summary>
        /// Debug printing of buffer. This debugging flag works best when you
        /// resize the DEFAULT_BUFFER_SIZE down to something reasonable like
        /// 64 characters.
        /// </summary>
        private static readonly bool DEBUG_BUFFER = false;

        /// <summary>Debug some basic entities.</summary>
        private static readonly bool DEBUG_ENTITIES = false;

        /// <summary>Debug switching readers for encodings.</summary>
        private static readonly bool DEBUG_ENCODINGS = false;

        // should be diplayed trace resolving messages
        private static readonly bool DEBUG_RESOLVER = false;

        //
        // Data
        //
        
        // features
        /// <summary>
        /// Validation. This feature identifier is:
        /// http://xml.org/sax/features/validation
        /// </summary>
        protected internal bool fValidation;

        /// <summary>
        /// External general entities. This feature identifier is:
        /// http://xml.org/sax/features/external-general-entities
        /// </summary>
        protected internal bool fExternalGeneralEntities = true;

        /// <summary>
        /// External parameter entities. This feature identifier is:
        /// http://xml.org/sax/features/external-parameter-entities
        /// </summary>
        protected internal bool fExternalParameterEntities = true;

        /// <summary>
        /// Allow Java encoding names. This feature identifier is:
        /// http://apache.org/xml/features/allow-java-encodings
        /// </summary>
        protected internal bool fAllowJavaEncodings;

        /// <summary>
        /// warn on duplicate Entity declaration.
        ///  http://apache.org/xml/features/warn-on-duplicate-entitydef
        /// </summary>
        protected internal bool fWarnDuplicateEntityDef;

        /// <summary>
        /// standard uri conformant (strict uri).
        /// http://apache.org/xml/features/standard-uri-conformant
        /// </summary>
        protected internal bool fStrictURI;

        // properties
        /// <summary>
        /// Symbol table. This property identifier is:
        /// http://apache.org/xml/properties/internal/symbol-table
        /// </summary>
        protected internal SymbolTable fSymbolTable;

        /// <summary>
        /// Error reporter. This property identifier is:
        /// http://apache.org/xml/properties/internal/error-reporter
        /// </summary>
        protected internal XMLErrorReporter fErrorReporter;

        /// <summary>
        /// Entity resolver. This property identifier is:
        /// http://apache.org/xml/properties/internal/entity-resolver
        /// </summary>
        protected internal XMLEntityResolver fEntityResolver;

        /// <summary>
        /// Validation manager. This property identifier is:
        /// http://apache.org/xml/properties/internal/validation-manager
        /// </summary>
        protected internal ValidationManager fValidationManager;

        // settings
        /// <summary>
        /// Buffer size. We get this value from a property. The default size
        /// is used if the input buffer size property is not specified.
        /// REVISIT: do we need a property for internal entity buffer size?
        /// </summary>
        protected internal int fBufferSize = DEFAULT_BUFFER_SIZE;

        // stores defaults for entity expansion limit if it has
        // been set on the configuration.
        protected internal SecurityManager fSecurityManager = null;

        /// <summary>
        /// True if the document entity is standalone. This should really
        /// only be set by the document source (e.g. XMLDocumentScanner).
        /// </summary>
        protected internal bool fStandalone;

        /// <summary>True if the current document contains parameter entity references.</summary>
        protected internal bool fHasPEReferences;

        // are the entities being parsed in the external subset?
        // NOTE:  this *is not* the same as whether they're external entities!
        protected internal bool fInExternalSubset = false;

        // handlers
        /// <summary>Entity handler.</summary>
        protected internal XMLEntityHandler fEntityHandler;

        // scanner
        /// <summary>Current entity scanner.</summary>
        protected internal XMLEntityScanner fEntityScanner;

        /// <summary>XML 1.0 entity scanner.</summary>
        protected internal XMLEntityScanner fXML10EntityScanner;

        /// <summary>XML 1.1 entity scanner.</summary>
        protected internal XMLEntityScanner fXML11EntityScanner;

        // entity expansion limit (contains useful data if and only if
        // fSecurityManager is non-null)
        protected internal int fEntityExpansionLimit = 0;

        // entity currently being expanded:
        protected internal int fEntityExpansionCount = 0;

        // entities
        /// <summary>Entities.</summary>
        protected internal readonly Hashtable fEntities = new Hashtable();

        /// <summary>Entity stack.</summary>
        protected internal readonly JavaStack fEntityStack = new JavaStack();

        /// <summary>Current entity.</summary>
        protected internal ScannedEntity fCurrentEntity;

        // shared context
        /// <summary>Shared declared entities.</summary>
        protected internal Hashtable fDeclaredEntities;

        // temp vars
        /// <summary>Resource identifier.</summary>
        private readonly XMLResourceIdentifierImpl fResourceIdentifier = new XMLResourceIdentifierImpl();

        /// <summary>Augmentations for entities.</summary>
        private readonly Augmentations fEntityAugs = new AugmentationsImpl();

        /// <summary>Pool of byte buffers for single byte and variable width encodings, such as US-ASCII and UTF-8.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly ByteBufferPool fSmallByteBufferPool;

        /// <summary>Pool of byte buffers for 2-byte encodings, such as UTF-16. *</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly ByteBufferPool fLargeByteBufferPool;

        /// <summary>Temporary storage for the current entity's byte buffer.</summary>
        private byte[] fTempByteBuffer = null;

        /// <summary>Pool of character buffers.</summary>
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        private readonly CharacterBufferPool fCharacterBufferPool;

        //
        // Constructors
        //
        /// <summary>Default constructor.</summary>
        public XMLEntityManager() : this(null)
        {
        }

        // <init>()
        /// <summary>
        /// Constructs an entity manager that shares the specified entity
        /// declarations during each parse.
        ///
        /// <strong>REVISIT:</strong> We might want to think about the "right"
        /// way to expose the list of declared entities. For now, the knowledge
        /// how to access the entity declarations is implicit.
        /// </summary>
        public XMLEntityManager(XMLEntityManager entityManager)
        {
            fSmallByteBufferPool = new ByteBufferPool(fBufferSize);
            fLargeByteBufferPool = new ByteBufferPool(fBufferSize << 1);
            fCharacterBufferPool = new CharacterBufferPool(fBufferSize, DEFAULT_INTERNAL_BUFFER_SIZE);

                    // save shared entity declarations
                    fDeclaredEntities = entityManager != null
                                      ? entityManager.DeclaredEntities : null;

                    SetScannerVersion(Constants.XML_VERSION_1_0);
        }

        // setStandalone(boolean)
        /// <summary>Returns true if the document entity is standalone.</summary>
        public virtual bool IsStandalone
        {
            get
            {
                return fStandalone;
            }
            // <summary>Sets whether the document entity is standalone.</summary>
            // <param name="standalone">True if document entity is standalone.</param>
            set
            {
                fStandalone = value;
            }
        }

        // isStandalone():boolean
        /// <summary>
        /// Notifies the entity manager that the current document
        /// being processed contains parameter entity references.
        /// </summary>
        internal void NotifyHasPEReferences()
        {
            fHasPEReferences = true;
        }

        // notifyHasPEReferences
        /// <summary>Returns true if the document contains parameter entity references.</summary>
        internal bool HasPEReferences()
        {
            return fHasPEReferences;
        }

        // hasPEReferences():boolean
        /// <summary>
        /// Sets the entity handler. When an entity starts and ends, the
        /// entity handler is notified of the change.
        /// </summary>
        /// <param name="entityHandler">The new entity handler.</param>
        public virtual void SetEntityHandler(XMLEntityHandler entityHandler)
        {
            fEntityHandler = entityHandler;
        }

        // setEntityHandler(XMLEntityHandler)
        
        // this simply returns the fResourceIdentifier object;
        // this should only be used with caution by callers that
        // carefully manage the entity manager's behaviour, so that
        // this doesn't returning meaningless or misleading data.
        // @return  a reference to the current fResourceIdentifier object
        public virtual XMLResourceIdentifier CurrentResourceIdentifier
        {
            get
            {
                return fResourceIdentifier;
            }
        }

        // this simply returns the fCurrentEntity object;
        // this should only be used with caution by callers that
        // carefully manage the entity manager's behaviour, so that
        // this doesn't returning meaningless or misleading data.
        // @return  a reference to the current fCurrentEntity object
        public virtual ScannedEntity CurrentEntity
        {
            get
            {
                return fCurrentEntity;
            }
        }

        /// <summary>
        /// Adds an internal entity declaration.
        ///
        /// <strong>Note:</strong> This method ignores subsequent entity
        /// declarations.
        ///
        /// <strong>Note:</strong> The name should be a unique symbol. The
        /// SymbolTable can be used for this purpose.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="text">The text of the entity.</param>
        /// <param name="paramEntityRefs">Count of direct and indirect references to parameter entities in the value of the entity.</param>
        /// <seealso cref="SymbolTable"/>
        public virtual void AddInternalEntity(string name, string text, int paramEntityRefs)
        {
            if (!fEntities.ContainsKey(name)) {
                Entity entity = new InternalEntity(name, text, fInExternalSubset, paramEntityRefs);
                fEntities[name] = entity;
            }
            else{
                if(fWarnDuplicateEntityDef){
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                 "MSG_DUPLICATE_ENTITY_DEFINITION",
                                                 new object[]{ name },
                                                 XMLErrorReporter.SEVERITY_WARNING );
                }
            }
        }

        // addInternalEntity(String,String,int)
        /// <summary>
        /// Adds an internal entity declaration.
        ///
        /// <strong>Note:</strong> This method ignores subsequent entity
        /// declarations.
        ///
        /// <strong>Note:</strong> The name should be a unique symbol. The
        /// SymbolTable can be used for this purpose.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="text">The text of the entity.</param>
        /// <seealso cref="SymbolTable"/>
        public virtual void AddInternalEntity(string name, string text)
        {
            AddInternalEntity(name, text, 0);
        }

        // addInternalEntity(String,String)
        /// <summary>
        /// Returns the number of direct and indirect references to parameter
        /// entities in the value of the entity. This value will only be
        /// non-zero for an internal parameter entity.
        /// </summary>
        /// <param name="entityName">The name of the entity to check.</param>
        /// <returns>Count of direct and indirect references to parameter entities in the value of the entity</returns>
        public virtual int GetParamEntityRefCount(string entityName)
        {
            if (entityName != null &&
                entityName.Length > 0 &&
                entityName[0] == '%') {
                Entity entity = (Entity) fEntities[entityName];
                if (entity != null && !entity.IsExternal) {
                    return ((InternalEntity) entity).paramEntityRefs;
                }
            }
            return 0;
        }

        // getParamEntityRefCount(String)
        /// <summary>
        /// Adds an external entity declaration.
        ///
        /// <strong>Note:</strong> This method ignores subsequent entity
        /// declarations.
        ///
        /// <strong>Note:</strong> The name should be a unique symbol. The
        /// SymbolTable can be used for this purpose.
        /// </summary>
        /// <param name="name">the name of the entity</param>
        /// <param name="publicId">the public identifier of the entity</param>
        /// <param name="literalSystemId">the system identifier of the entity</param>
        /// <param name="baseSystemId">
        /// the base URL of the entity. This is the URL of the entity
        ///                     where <em>the entity is being added</em> and
        ///                     is used to expand the system identifier when
        ///                     the system identifier is a relative URI.
        ///                     When null the system identifier of the first
        ///                     external entity on the stack is used instead.
        /// </param>
        /// <seealso cref="SymbolTable"/>
        public virtual void AddExternalEntity(string name, string publicId, string literalSystemId, string baseSystemId)
        {
            if (!fEntities.ContainsKey(name)) {
                if (baseSystemId == null) {
                    // search for the first external entity on the stack
                    int size = fEntityStack.Count;
                    if (size == 0 && fCurrentEntity != null && fCurrentEntity.entityLocation != null) {
                        baseSystemId = fCurrentEntity.entityLocation.ExpandedSystemId;
                    }
                    for (int i = size - 1; i >= 0 ; i--) {
                        ScannedEntity externalEntity =
                            (ScannedEntity)fEntityStack[i];
                        if (externalEntity.entityLocation != null && externalEntity.entityLocation.ExpandedSystemId != null) {
                            baseSystemId = externalEntity.entityLocation.ExpandedSystemId;
                            break;
                        }
                    }
                }
                Entity entity = new ExternalEntity(name,
                    new XMLEntityDescriptionImpl(name, publicId, literalSystemId, baseSystemId,
                    ExpandSystemId(literalSystemId, baseSystemId, false)), null, fInExternalSubset);
                fEntities[name] = entity;
            }
            else{
                if(fWarnDuplicateEntityDef){
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                 "MSG_DUPLICATE_ENTITY_DEFINITION",
                                                 new object[]{ name },
                                                 XMLErrorReporter.SEVERITY_WARNING );
                }
            }
        }

        // addExternalEntity(String,String,String,String)
        /// <summary>Checks whether an entity given by name is external.</summary>
        /// <param name="entityName">The name of the entity to check.</param>
        /// <returns>
        /// True if the entity is external, false otherwise
        /// (including when the entity is not declared).
        /// </returns>
        public virtual bool IsExternalEntity(string entityName)
        {

            Entity entity = (Entity)fEntities[entityName];
            if (entity == null) {
                return false;
            }
            return entity.IsExternal;
        }

        /// <summary>
        /// Checks whether the declaration of an entity given by name is
        /// // in the external subset.
        /// </summary>
        /// <param name="entityName">The name of the entity to check.</param>
        /// <returns>
        /// True if the entity was declared in the external subset, false otherwise
        ///           (including when the entity is not declared).
        /// </returns>
        public virtual bool IsEntityDeclInExternalSubset(string entityName)
        {

            Entity entity = (Entity)fEntities[entityName];
            if (entity == null) {
                return false;
            }
            return entity.IsEntityDeclInExternalSubset;
        }

        /// <summary>
        /// Adds an unparsed entity declaration.
        ///
        /// <strong>Note:</strong> This method ignores subsequent entity
        /// declarations.
        ///
        /// <strong>Note:</strong> The name should be a unique symbol. The
        /// SymbolTable can be used for this purpose.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="publicId">The public identifier of the entity.</param>
        /// <param name="systemId">The system identifier of the entity.</param>
        /// <param name="notation">The name of the notation.</param>
        /// <seealso cref="SymbolTable"/>
        public virtual void AddUnparsedEntity(string name, string publicId, string systemId, string baseSystemId, string notation)
        {
            if (!fEntities.ContainsKey(name)) {
                Entity entity = new ExternalEntity(name,
                    new XMLEntityDescriptionImpl(name, publicId, systemId, baseSystemId, null),
                    notation, fInExternalSubset);
                fEntities[name] = entity;
            }
            else{
                if(fWarnDuplicateEntityDef){
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                                 "MSG_DUPLICATE_ENTITY_DEFINITION",
                                                 new object[]{ name },
                                                 XMLErrorReporter.SEVERITY_WARNING );
                }
            }
        }

        // addUnparsedEntity(String,String,String,String)
        /// <summary>Checks whether an entity given by name is unparsed.</summary>
        /// <param name="entityName">The name of the entity to check.</param>
        /// <returns>
        /// True if the entity is unparsed, false otherwise
        ///          (including when the entity is not declared).
        /// </returns>
        public virtual bool IsUnparsedEntity(string entityName)
        {

            Entity entity = (Entity)fEntities[entityName];
            if (entity == null) {
                return false;
            }
            return entity.IsUnparsed;
        }

        /// <summary>Checks whether an entity given by name is declared.</summary>
        /// <param name="entityName">The name of the entity to check.</param>
        /// <returns>True if the entity is declared, false otherwise.</returns>
        public virtual bool IsDeclaredEntity(string entityName)
        {

            Entity entity = (Entity)fEntities[entityName];
            return entity != null;
        }

        /// <summary>
        /// Resolves the specified public and system identifiers. This
        /// method first attempts to resolve the entity based on the
        /// EntityResolver registered by the application. If no entity
        /// resolver is registered or if the registered entity handler
        /// is unable to resolve the entity, then default entity
        /// resolution will occur.
        /// </summary>
        /// <param name="resourceIdentifier">The XMLResourceIdentifier for the resource to resolve.</param>
        /// <returns>
        /// Returns an input source that wraps the resolved entity.
        ///         This method will never return null.
        /// </returns>
        /// <exception cref="IOException">Thrown on i/o error.</exception>
        /// <exception cref="XNIException">Thrown by entity resolver to signal an error.</exception>
        public virtual XMLInputSource ResolveEntity(XMLResourceIdentifier resourceIdentifier)
        {
            if(resourceIdentifier == null ) return null;
            string publicId = resourceIdentifier.PublicId;
            string literalSystemId = resourceIdentifier.LiteralSystemId;
            string baseSystemId = resourceIdentifier.BaseSystemId;
            string expandedSystemId = resourceIdentifier.ExpandedSystemId;
            // if no base systemId given, assume that it's relative
            // to the systemId of the current scanned entity
            // Sometimes the system id is not (properly) expanded.
            // We need to expand the system id if:
            // a. the expanded one was null; or
            // b. the base system id was null, but becomes non-null from the current entity.
            bool needExpand = (expandedSystemId == null);
            // REVISIT:  why would the baseSystemId ever be null?  if we
            // didn't have to make this check we wouldn't have to reuse the
            // fXMLResourceIdentifier object...
            if (baseSystemId == null && fCurrentEntity != null && fCurrentEntity.entityLocation != null) {
                baseSystemId = fCurrentEntity.entityLocation.ExpandedSystemId;
                if (baseSystemId != null)
                    needExpand = true;
            }

            // give the entity resolver a chance
            XMLInputSource xmlInputSource = null;
            if (fEntityResolver != null) {
                if (needExpand) {
                    expandedSystemId = ExpandSystemId(literalSystemId, baseSystemId, false);
                }
                resourceIdentifier.BaseSystemId = baseSystemId;
                resourceIdentifier.ExpandedSystemId = expandedSystemId;
                xmlInputSource = fEntityResolver.ResolveEntity(resourceIdentifier);
            }

            // do default resolution
            // REVISIT: what's the correct behavior if the user provided an entity
            // resolver (fEntityResolver != null), but resolveEntity doesn't return
            // an input source (xmlInputSource == null)?
            // do we do default resolution, or do we just return null? -SG
            if (xmlInputSource == null) {
                // REVISIT: when systemId is null, I think we should return null.
                //          is this the right solution? -SG
                //if (systemId != null)
                xmlInputSource = new XMLInputSource(publicId, literalSystemId, baseSystemId);
            }

            if (DEBUG_RESOLVER) {
                Console.Error.WriteLine("XMLEntityManager.resolveEntity(" + publicId + ")");
                Console.Error.WriteLine(" = " + xmlInputSource);
            }

            return xmlInputSource;
        }

        // resolveEntity(XMLResourceIdentifier):XMLInputSource
        /// <summary>Starts a named entity.</summary>
        /// <param name="entityName">The name of the entity to start.</param>
        /// <param name="literal">
        /// True if this entity is started within a literal
        ///                   value.
        /// </param>
        /// <exception cref="IOException">Thrown on i/o error.</exception>
        /// <exception cref="XNIException">Thrown by entity handler to signal an error.</exception>
        public virtual void StartEntity(string entityName, bool literal)
        {

            // was entity declared?
            Entity entity = (Entity)fEntities[entityName];
            if (entity == null) {
                if (fEntityHandler != null) {
                    string encoding = null;
                    fResourceIdentifier.Clear();
                    fEntityAugs.RemoveAllItems();
                    fEntityAugs.PutItem(Constants.ENTITY_SKIPPED, true);
                    fEntityHandler.StartEntity(entityName, fResourceIdentifier, encoding, fEntityAugs);
                    fEntityAugs.RemoveAllItems();
                    fEntityAugs.PutItem(Constants.ENTITY_SKIPPED, true);
                    fEntityHandler.EndEntity(entityName, fEntityAugs);
                }
                return;
            }

            // should we skip external entities?
            bool external = entity.IsExternal;
            if (external) {
                bool unparsed = entity.IsUnparsed;
                bool parameter = entityName.StartsWith("%", StringComparison.Ordinal);
                bool general = !parameter;
                if (unparsed || (general && !fExternalGeneralEntities) ||
                    (parameter && !fExternalParameterEntities)) {
                    if (fEntityHandler != null) {
                        fResourceIdentifier.Clear();
                        string encoding = null;
                        ExternalEntity externalEntity = (ExternalEntity)entity;
                        //REVISIT:  since we're storing expandedSystemId in the
                        // externalEntity, how could this have got here if it wasn't already
                        // expanded??? - neilg
                        string extLitSysId = (externalEntity.entityLocation != null ? externalEntity.entityLocation.LiteralSystemId : null);
                        string extBaseSysId = (externalEntity.entityLocation != null ? externalEntity.entityLocation.BaseSystemId : null);
                        string expandedSystemId = ExpandSystemId(extLitSysId, extBaseSysId, false);
                        fResourceIdentifier.SetValues(
                                (externalEntity.entityLocation != null ? externalEntity.entityLocation.PublicId : null),
                                extLitSysId, extBaseSysId, expandedSystemId);
                        fEntityAugs.RemoveAllItems();
                        fEntityAugs.PutItem(Constants.ENTITY_SKIPPED, true);
                        fEntityHandler.StartEntity(entityName, fResourceIdentifier, encoding, fEntityAugs);
                        fEntityAugs.RemoveAllItems();
                        fEntityAugs.PutItem(Constants.ENTITY_SKIPPED, true);
                        fEntityHandler.EndEntity(entityName, fEntityAugs);
                    }
                    return;
                }
            }

            // is entity recursive?
            int size = fEntityStack.Count;
            for (int i = size; i >= 0; i--) {
                Entity activeEntity = i == size
                                    ? fCurrentEntity
                                    : (Entity)fEntityStack[i];
                if (activeEntity.name == entityName) {
                    StringBuilder path = new StringBuilder(entityName);
                    for (int j = i + 1; j < size; j++) {
                        activeEntity = (Entity)fEntityStack[j];
                        path.Append(" -> ");
                        path.Append(activeEntity.name);
                    }
                    path.Append(" -> ");
                    path.Append(fCurrentEntity.name);
                    path.Append(" -> ");
                    path.Append(entityName);
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                               "RecursiveReference",
                                               new object[] { entityName, path.ToString() },
                                               XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    if (fEntityHandler != null) {
                        fResourceIdentifier.Clear();
                        string encoding = null;
                        if (external) {
                            ExternalEntity externalEntity = (ExternalEntity)entity;
                            // REVISIT:  for the same reason above...
                            string extLitSysId = (externalEntity.entityLocation != null ? externalEntity.entityLocation.LiteralSystemId : null);
                            string extBaseSysId = (externalEntity.entityLocation != null ? externalEntity.entityLocation.BaseSystemId : null);
                            string expandedSystemId = ExpandSystemId(extLitSysId, extBaseSysId, false);
                            fResourceIdentifier.SetValues(
                                    (externalEntity.entityLocation != null ? externalEntity.entityLocation.PublicId : null),
                                    extLitSysId, extBaseSysId, expandedSystemId);
                        }
                        fEntityAugs.RemoveAllItems();
                        fEntityAugs.PutItem(Constants.ENTITY_SKIPPED, true);
                        fEntityHandler.StartEntity(entityName, fResourceIdentifier, encoding, fEntityAugs);
                        fEntityAugs.RemoveAllItems();
                        fEntityAugs.PutItem(Constants.ENTITY_SKIPPED, true);
                        fEntityHandler.EndEntity(entityName, fEntityAugs);
                    }
                    return;
                }
            }

            // resolve external entity
            XMLInputSource xmlInputSource = null;
            if (external) {
                ExternalEntity externalEntity = (ExternalEntity)entity;
                xmlInputSource = ResolveEntity(externalEntity.entityLocation);
            }

            // wrap internal entity
            else {
                InternalEntity internalEntity = (InternalEntity)entity;
                TextReader reader = new StringReader(internalEntity.text);
                xmlInputSource = new XMLInputSource(null, null, null, reader, null);
            }

            // start the entity
            StartEntity(entityName, xmlInputSource, literal, external);
        }

        // startEntity(String,boolean)
        /// <summary>
        /// Starts the document entity. The document entity has the "[xml]"
        /// pseudo-name.
        /// </summary>
        /// <param name="xmlInputSource">The input source of the document entity.</param>
        /// <exception cref="IOException">Thrown on i/o error.</exception>
        /// <exception cref="XNIException">Thrown by entity handler to signal an error.</exception>
        public virtual void StartDocumentEntity(XMLInputSource xmlInputSource)
        {
            StartEntity(XMLEntity, xmlInputSource, false, true);
        }

        // startDocumentEntity(XMLInputSource)
        /// <summary>
        /// Starts the DTD entity. The DTD entity has the "[dtd]"
        /// pseudo-name.
        /// </summary>
        /// <param name="xmlInputSource">The input source of the DTD entity.</param>
        /// <exception cref="IOException">Thrown on i/o error.</exception>
        /// <exception cref="XNIException">Thrown by entity handler to signal an error.</exception>
        public virtual void StartDTDEntity(XMLInputSource xmlInputSource)
        {
            StartEntity(DTDEntity, xmlInputSource, false, true);
        }

        // startDTDEntity(XMLInputSource)
        
        // indicate start of external subset so that
        // location of entity decls can be tracked
        public virtual void StartExternalSubset()
        {
            fInExternalSubset = true;
        }

        public virtual void EndExternalSubset()
        {
            fInExternalSubset = false;
        }

        /// <summary>
        /// Starts an entity.
        ///
        /// This method can be used to insert an application defined XML
        /// entity stream into the parsing stream.
        /// </summary>
        /// <param name="name">The name of the entity.</param>
        /// <param name="xmlInputSource">The input source of the entity.</param>
        /// <param name="literal">
        /// True if this entity is started within a
        ///                       literal value.
        /// </param>
        /// <param name="isExternal">whether this entity should be treated as an internal or external entity.</param>
        /// <exception cref="IOException">Thrown on i/o error.</exception>
        /// <exception cref="XNIException">Thrown by entity handler to signal an error.</exception>
        public virtual void StartEntity(string name, XMLInputSource xmlInputSource, bool literal, bool isExternal)
        {

            string encoding = SetupCurrentEntity(name, xmlInputSource, literal, isExternal);

            // when entity expansion limit is set by the Application, we need to
            // check for the entity expansion limit set by the parser, if number of entity
            // expansions exceeds the entity expansion limit, parser will throw fatal error.
            // Note that this is intentionally unbalanced; it counts
            // the number of expansions *per document*.
            if (fSecurityManager != null) {
                fEntityExpansionCount += GetParamEntityRefCount(name);
                if (fEntityExpansionCount++ > fEntityExpansionLimit) {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                            "EntityExpansionLimitExceeded",
                            new object[]{JavaInteger.ValueOf(fEntityExpansionLimit) },
                            XMLErrorReporter.SEVERITY_FATAL_ERROR );
                    // is there anything better to do than reset the counter?
                    // at least one can envision debugging applications where this might
                    // be useful...
                    fEntityExpansionCount = 0;
                }
            }

            // call handler
            if (fEntityHandler != null) {
                fEntityHandler.StartEntity(name, fResourceIdentifier, encoding, null);
            }
        }

        // startEntity(String,XMLInputSource)
        /// <summary>
        /// This method uses the passed-in XMLInputSource to make
        /// fCurrentEntity usable for reading.
        /// </summary>
        /// <param name="name">name of the entity (XML is it's the document entity)</param>
        /// <param name="xmlInputSource">
        /// the input source, with sufficient information
        ///      to begin scanning characters.
        /// </param>
        /// <param name="literal">
        /// True if this entity is started within a
        ///                       literal value.
        /// </param>
        /// <param name="isExternal">whether this entity should be treated as an internal or external entity.</param>
        /// <exception cref="IOException">
        /// if anything can't be read
        ///  XNIException    If any parser-specific goes wrong.
        /// </exception>
        /// <returns>the encoding of the new entity or null if a character stream was employed</returns>
        public virtual string SetupCurrentEntity(string name, XMLInputSource xmlInputSource, bool literal, bool isExternal)
        {
            // get information

            string publicId = xmlInputSource.PublicId;
            string literalSystemId = xmlInputSource.SystemId;
            string baseSystemId = xmlInputSource.BaseSystemId;
            string encoding = xmlInputSource.Encoding;
            bool encodingExternallySpecified = (encoding != null);
            bool? isBigEndian = null;
            fTempByteBuffer = null;

            // create reader
            Stream stream = null;
            TextReader reader = xmlInputSource.CharacterStream;
            // First chance checking strict URI
            string expandedSystemId = ExpandSystemId(literalSystemId, baseSystemId, fStrictURI);
            if (baseSystemId == null) {
                baseSystemId = expandedSystemId;
            }
            if (reader == null) {
                stream = xmlInputSource.ByteStream;
                if (stream == null) {
                    Uri location = JavaUrl.NewUrl(expandedSystemId);
                    URLConnection connect = location.OpenConnection();
                    if (!(connect is HttpURLConnection)) {
                        stream = connect.InputStream;
                    }
                    else {
                        bool followRedirects = true;

                        // setup URLConnection if we have an HTTPInputSource
                        if (xmlInputSource is HTTPInputSource) {
                            HttpURLConnection urlConnection = (HttpURLConnection) connect;
                            HTTPInputSource httpInputSource = (HTTPInputSource) xmlInputSource;

                            // set request properties
                            Iterator propIter = httpInputSource.HTTPRequestProperties;
                            while (propIter.HasNext()) {
                                DictionaryEntry entry = (DictionaryEntry) propIter.Next();
                                urlConnection.SetRequestProperty((string) entry.Key, (string) entry.Value);
                            }

                            // set preference for redirection
                            followRedirects = httpInputSource.FollowHTTPRedirects;
                            if (!followRedirects) {
                                urlConnection.SetInstanceFollowRedirects(followRedirects);
                            }
                        }

                        stream = connect.InputStream;

                        // REVISIT: If the URLConnection has external encoding
                        // information, we should be reading it here. It's located
                        // in the charset parameter of Content-Type. -- mrglavas

                        if (followRedirects) {
                            string redirect = connect.URL.ToString();
                            // E43: Check if the URL was redirected, and then
                            // update literal and expanded system IDs if needed.
                            if (!redirect.Equals(expandedSystemId, StringComparison.Ordinal)) {
                                literalSystemId = redirect;
                                expandedSystemId = redirect;
                            }
                        }
                    }
                }
                // wrap this stream in RewindableInputStream
                RewindableInputStream rewindableStream = new RewindableInputStream(this, stream);
                stream = rewindableStream;

                // perform auto-detect of encoding if necessary
                if (encoding == null) {
                    // read first four bytes and determine encoding
                    byte[] b4 = new byte[4];
                    int count = 0;
                    for (; count<4; count++ ) {
                        b4[count] = (byte)rewindableStream.ReadAndBuffer();
                    }
                    if (count == 4) {
                        EncodingInfo info = GetEncodingInfo(b4, count);
                        encoding = info.autoDetectedEncoding;
                        string readerEncoding = info.readerEncoding;
                        isBigEndian = info.isBigEndian;
                        stream.Reset();
                        if (info.hasBOM) {
                            // Special case UTF-8 files with BOM created by Microsoft
                            // tools. It's more efficient to consume the BOM than make
                            // the reader perform extra checks. -Ac
                            if (readerEncoding == "UTF-8") {
                                // UTF-8 BOM: 0xEF 0xBB 0xBF
                                stream.Skip(3);
                            }
                            // It's also more efficient to consume the UTF-16 BOM.
                            else if (readerEncoding == "UTF-16") {
                                // UTF-16 BE BOM: 0xFE 0xFF
                                // UTF-16 LE BOM: 0xFF 0xFE
                                stream.Skip(2);
                            }
                        }
                        reader = CreateReader(stream, readerEncoding, isBigEndian);
                    }
                    else {
                        reader = CreateReader(stream, encoding, isBigEndian);
                    }
                }

                // use specified encoding
                else {
                    encoding = encoding.ToUpperInvariant();

                    // If encoding is UTF-8, consume BOM if one is present.
                    if (encoding.Equals("UTF-8", StringComparison.Ordinal)) {
                        int[] b3 = new int[3];
                        int count = 0;
                        for (; count < 3; ++count) {
                            b3[count] = rewindableStream.ReadAndBuffer();
                            if (b3[count] == -1)
                                break;
                        }
                        if (count == 3) {
                            if (b3[0] != 0xEF || b3[1] != 0xBB || b3[2] != 0xBF) {
                                // First three bytes are not BOM, so reset.
                                stream.Reset();
                            }
                        }
                        else {
                            stream.Reset();
                        }
                        reader = CreateReader(stream, "UTF-8", isBigEndian);
                    }
                    // If encoding is UTF-16, we still need to read the first
                    // four bytes, in order to discover the byte order.
                    else if (encoding.Equals("UTF-16", StringComparison.Ordinal)) {
                        int[] b4 = new int[4];
                        int count = 0;
                        for (; count < 4; ++count) {
                            b4[count] = rewindableStream.ReadAndBuffer();
                            if (b4[count] == -1)
                                break;
                        }
                        stream.Reset();
                        if (count >= 2) {
                            int b0 = b4[0];
                            int b1 = b4[1];
                            if (b0 == 0xFE && b1 == 0xFF) {
                                // UTF-16, big-endian
                                isBigEndian = true;
                                stream.Skip(2);
                            }
                            else if (b0 == 0xFF && b1 == 0xFE) {
                                // UTF-16, little-endian
                                isBigEndian = false;
                                stream.Skip(2);
                            }
                            else if (count == 4) {
                                int b2 = b4[2];
                                int b3 = b4[3];
                                if (b0 == 0x00 && b1 == 0x3C && b2 == 0x00 && b3 == 0x3F) {
                                    // UTF-16, big-endian, no BOM
                                    isBigEndian = true;
                                }
                                if (b0 == 0x3C && b1 == 0x00 && b2 == 0x3F && b3 == 0x00) {
                                    // UTF-16, little-endian, no BOM
                                    isBigEndian = false;
                                }
                            }
                        }
                        reader = CreateReader(stream, "UTF-16", isBigEndian);
                    }
                    // If encoding is UCS-4, we still need to read the first four bytes
                    // in order to discover the byte order.
                    else if (encoding.Equals("ISO-10646-UCS-4", StringComparison.Ordinal)) {
                        int[] b4 = new int[4];
                        int count = 0;
                        for (; count < 4; ++count) {
                            b4[count] = rewindableStream.ReadAndBuffer();
                            if (b4[count] == -1)
                                break;
                        }
                        stream.Reset();

                        // Ignore unusual octet order for now.
                        if (count == 4) {
                            // UCS-4, big endian (1234)
                            if (b4[0] == 0x00 && b4[1] == 0x00 && b4[2] == 0x00 && b4[3] == 0x3C) {
                                isBigEndian = true;
                            }
                            // UCS-4, little endian (1234)
                            else if (b4[0] == 0x3C && b4[1] == 0x00 && b4[2] == 0x00 && b4[3] == 0x00) {
                                isBigEndian = false;
                            }
                        }
                        reader = CreateReader(stream, encoding, isBigEndian);
                    }
                    // If encoding is UCS-2, we still need to read the first four bytes
                    // in order to discover the byte order.
                    else if (encoding.Equals("ISO-10646-UCS-2", StringComparison.Ordinal)) {
                        int[] b4 = new int[4];
                        int count = 0;
                        for (; count < 4; ++count) {
                            b4[count] = rewindableStream.ReadAndBuffer();
                            if (b4[count] == -1)
                                break;
                        }
                        stream.Reset();

                        if (count == 4) {
                            // UCS-2, big endian
                            if (b4[0] == 0x00 && b4[1] == 0x3C && b4[2] == 0x00 && b4[3] == 0x3F) {
                                isBigEndian = true;
                            }
                            // UCS-2, little endian
                            else if (b4[0] == 0x3C && b4[1] == 0x00 && b4[2] == 0x3F && b4[3] == 0x00) {
                                isBigEndian = false;
                            }
                        }
                        reader = CreateReader(stream, encoding, isBigEndian);
                    }
                    else {
                        reader = CreateReader(stream, encoding, isBigEndian);
                    }
                }

                // read one character at a time so we don't jump too far
                // ahead, converting characters from the byte stream in
                // the wrong encoding
                if (DEBUG_ENCODINGS) {
                    Console.Out.WriteLine("$$$ no longer wrapping reader in OneCharReader");
                }
                //reader = new OneCharReader(reader);
            }

            // We've seen a new Reader.
            // Push it on the stack so we can close it later.
            fReaderStack.Push(reader);

            // push entity on stack
            if (fCurrentEntity != null) {
                fEntityStack.Push(fCurrentEntity);
            }

            // create entity
            fCurrentEntity = new ScannedEntity(this, name,
                    new XMLResourceIdentifierImpl(publicId, literalSystemId, baseSystemId, expandedSystemId),
                    stream, reader, fTempByteBuffer, encoding, literal, false, isExternal);
            fCurrentEntity.IsEncodingExternallySpecified = encodingExternallySpecified;
            fEntityScanner.SetCurrentEntity(fCurrentEntity);
            fResourceIdentifier.SetValues(publicId, literalSystemId, baseSystemId, expandedSystemId);
            return encoding;
        }

        //setupCurrentEntity(String, XMLInputSource, boolean, boolean):  String
        
        // set version of scanner to use
        public virtual void SetScannerVersion(short version)
        {
            if(version == Constants.XML_VERSION_1_0) {
                if(fXML10EntityScanner == null) {
                    fXML10EntityScanner = new XMLEntityScanner();
                }
                fXML10EntityScanner.Reset(fSymbolTable, this, fErrorReporter);
                fEntityScanner = fXML10EntityScanner;
                fEntityScanner.SetCurrentEntity(fCurrentEntity);
            } else {
                if(fXML11EntityScanner == null) {
                    fXML11EntityScanner = new XML11EntityScanner();
                }
                fXML11EntityScanner.Reset(fSymbolTable, this, fErrorReporter);
                fEntityScanner = fXML11EntityScanner;
                fEntityScanner.SetCurrentEntity(fCurrentEntity);
            }
        }

        // setScannerVersion(short)
        /// <summary>Returns the entity scanner.</summary>
        public virtual XMLEntityScanner EntityScanner
        {
            get
            {
                if(fEntityScanner == null) {
                    // default to 1.0
                    if(fXML10EntityScanner == null) {
                        fXML10EntityScanner = new XMLEntityScanner();
                    }
                    fXML10EntityScanner.Reset(fSymbolTable, this, fErrorReporter);
                    fEntityScanner = fXML10EntityScanner;
                }
                return fEntityScanner;
            }
        }

        // getEntityScanner():XMLEntityScanner
        
        // A stack containing all the open readers
        protected internal JavaStack fReaderStack = new JavaStack();

        /// <summary>Close all opened InputStreams and Readers opened by this parser.</summary>
        public virtual void CloseReaders()
        {
            // close all readers
            for (int i = fReaderStack.Count-1; i >= 0; i--) {
                try {
                    ((TextReader)fReaderStack.Pop()).Close();
                } catch (IOException) {
                    // ignore
                }
            }
        }

        //
        // XMLComponent methods
        //
        public virtual void Reset(XMLComponentManager componentManager)
        {

            bool parser_settings;
            try {
                    parser_settings = componentManager.GetFeature(PARSER_SETTINGS);
            } catch (XMLConfigurationException) {
                    parser_settings = true;
            }

            if (!parser_settings) {
                // parser settings have not been changed
                Reset();
                return;
            }

            // sax features
            try {
                fValidation = componentManager.GetFeature(VALIDATION);
            }
            catch (XMLConfigurationException) {
                fValidation = false;
            }
            try {
                fExternalGeneralEntities = componentManager.GetFeature(EXTERNAL_GENERAL_ENTITIES);
            }
            catch (XMLConfigurationException) {
                fExternalGeneralEntities = true;
            }
            try {
                fExternalParameterEntities = componentManager.GetFeature(EXTERNAL_PARAMETER_ENTITIES);
            }
            catch (XMLConfigurationException) {
                fExternalParameterEntities = true;
            }

            // xerces features
            try {
                fAllowJavaEncodings = componentManager.GetFeature(ALLOW_JAVA_ENCODINGS);
            }
            catch (XMLConfigurationException) {
                fAllowJavaEncodings = false;
            }

            try {
                fWarnDuplicateEntityDef = componentManager.GetFeature(WARN_ON_DUPLICATE_ENTITYDEF);
            }
            catch (XMLConfigurationException) {
                fWarnDuplicateEntityDef = false;
            }

            try {
                fStrictURI = componentManager.GetFeature(STANDARD_URI_CONFORMANT);
            }
            catch (XMLConfigurationException) {
                fStrictURI = false;
            }

            // xerces properties
            fSymbolTable = (SymbolTable)componentManager.GetProperty(SYMBOL_TABLE);
            fErrorReporter = (XMLErrorReporter)componentManager.GetProperty(ERROR_REPORTER);
            try {
                fEntityResolver = (XMLEntityResolver)componentManager.GetProperty(ENTITY_RESOLVER);
            }
            catch (XMLConfigurationException) {
                fEntityResolver = null;
            }
            try {
                fValidationManager = (ValidationManager)componentManager.GetProperty(VALIDATION_MANAGER);
            }
            catch (XMLConfigurationException) {
                fValidationManager = null;
            }
            try {
                fSecurityManager = (SecurityManager)componentManager.GetProperty(SECURITY_MANAGER);
            }
            catch (XMLConfigurationException) {
                fSecurityManager = null;
            }

            // reset general state
            Reset();
        }

        // reset(XMLComponentManager)
        
        // reset general state.  Should not be called other than by
        // a class acting as a component manager but not
        // implementing that interface for whatever reason.
        public virtual void Reset()
        {
            fEntityExpansionLimit = (fSecurityManager != null)?fSecurityManager.EntityExpansionLimit:0;

            // initialize state
            fStandalone = false;
            fHasPEReferences = false;
            fEntities.Clear();
            fEntityStack.Clear();
            fEntityExpansionCount = 0;

            fCurrentEntity = null;
            // reset scanner
            if(fXML10EntityScanner != null){
                fXML10EntityScanner.Reset(fSymbolTable, this, fErrorReporter);
            }
            if(fXML11EntityScanner != null) {
                fXML11EntityScanner.Reset(fSymbolTable, this, fErrorReporter);
            }

            // DEBUG
            if (DEBUG_ENTITIES) {
                AddInternalEntity("text", "Hello, World.");
                AddInternalEntity("empty-element", "<foo/>");
                AddInternalEntity("balanced-element", "<foo></foo>");
                AddInternalEntity("balanced-element-with-text", "<foo>Hello, World</foo>");
                AddInternalEntity("balanced-element-with-entity", "<foo>&text;</foo>");
                AddInternalEntity("unbalanced-entity", "<foo>");
                AddInternalEntity("recursive-entity", "<foo>&recursive-entity2;</foo>");
                AddInternalEntity("recursive-entity2", "<bar>&recursive-entity3;</bar>");
                AddInternalEntity("recursive-entity3", "<baz>&recursive-entity;</baz>");
                try {
                    AddExternalEntity("external-text", null, "external-text.ent", "test/external-text.xml");
                    AddExternalEntity("external-balanced-element", null, "external-balanced-element.ent", "test/external-balanced-element.xml");
                    AddExternalEntity("one", null, "ent/one.ent", "test/external-entity.xml");
                    AddExternalEntity("two", null, "ent/two.ent", "test/ent/one.xml");
                }
                catch (IOException) {
                    // should never happen
                }
            }

            // copy declared entities
            if (fDeclaredEntities != null) {
                Iterator entries = fDeclaredEntities.ToIterator();
                while (entries.HasNext()) {
                    DictionaryEntry entry = (DictionaryEntry) entries.Next();
                    object key = entry.Key;
                    object value = entry.Value;
                    fEntities[key] = value;
                }
            }
            fEntityHandler = null;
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

            // xerces features
            if (featureId.StartsWith(Constants.XERCES_FEATURE_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = featureId.Length - Constants.XERCES_FEATURE_PREFIX.Length;
                if (suffixLength == Constants.ALLOW_JAVA_ENCODINGS_FEATURE.Length &&
                    featureId.EndsWith(Constants.ALLOW_JAVA_ENCODINGS_FEATURE, StringComparison.Ordinal)) {
                    fAllowJavaEncodings = state;
                }
            }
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

            // Xerces properties
            if (propertyId.StartsWith(Constants.XERCES_PROPERTY_PREFIX, StringComparison.Ordinal)) {
                int suffixLength = propertyId.Length - Constants.XERCES_PROPERTY_PREFIX.Length;

                if (suffixLength == Constants.SYMBOL_TABLE_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.SYMBOL_TABLE_PROPERTY, StringComparison.Ordinal)) {
                    fSymbolTable = (SymbolTable)value;
                    return;
                }
                if (suffixLength == Constants.ERROR_REPORTER_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.ERROR_REPORTER_PROPERTY, StringComparison.Ordinal)) {
                    fErrorReporter = (XMLErrorReporter)value;
                    return;
                }
                if (suffixLength == Constants.ENTITY_RESOLVER_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.ENTITY_RESOLVER_PROPERTY, StringComparison.Ordinal)) {
                    fEntityResolver = (XMLEntityResolver)value;
                    return;
                }
                if (suffixLength == Constants.BUFFER_SIZE_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.BUFFER_SIZE_PROPERTY, StringComparison.Ordinal)) {
                    int? bufferSize = (int?)value;
                    if (bufferSize != null &&
                        bufferSize.Value > DEFAULT_XMLDECL_BUFFER_SIZE) {
                        fBufferSize = bufferSize.Value;
                        fEntityScanner.SetBufferSize(fBufferSize);
                        fSmallByteBufferPool.SetBufferSize(fBufferSize);
                        fLargeByteBufferPool.SetBufferSize(fBufferSize << 1);
                        fCharacterBufferPool.SetExternalBufferSize(fBufferSize);
                    }
                }
                if (suffixLength == Constants.SECURITY_MANAGER_PROPERTY.Length &&
                    propertyId.EndsWith(Constants.SECURITY_MANAGER_PROPERTY, StringComparison.Ordinal)) {
                    fSecurityManager = (SecurityManager)value;
                    fEntityExpansionLimit = (fSecurityManager != null)?fSecurityManager.EntityExpansionLimit:0;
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
        
        //
        // Public static methods
        //
        
        // current value of the "user.dir" property
        private static string gUserDir;

        // cached URI object for the current value of the escaped "user.dir" property stored as a URI
        private static URI gUserDirURI;

        // which ASCII characters need to be escaped
        private static readonly bool[] gNeedEscaping = new bool[128];

        // the first hex character if a character needs to be escaped
        private static readonly char[] gAfterEscaping1 = new char[128];

        // the second hex character if a character needs to be escaped
        private static readonly char[] gAfterEscaping2 = new char[128];

        private static readonly char[] gHexChs = {'0', '1', '2', '3', '4', '5', '6', '7',
                                           '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};

        // initialize the above 3 arrays
        static XMLEntityManager()
        {
            for (int i = 0; i <= 0x1f; i++) {
                gNeedEscaping[i] = true;
                gAfterEscaping1[i] = gHexChs[i >> 4];
                gAfterEscaping2[i] = gHexChs[i & 0xf];
            }
            gNeedEscaping[0x7f] = true;
            gAfterEscaping1[0x7f] = '7';
            gAfterEscaping2[0x7f] = 'F';
            char[] escChs = {' ', '<', '>', '#', '%', '"', '{', '}',
                             '|', '\\', '^', '~', '[', ']', '`'};
            int len = escChs.Length;
            char ch;
            for (int i = 0; i < len; i++) {
                ch = escChs[i];
                gNeedEscaping[ch] = true;
                gAfterEscaping1[ch] = gHexChs[ch >> 4];
                gAfterEscaping2[ch] = gHexChs[ch & 0xf];
            }
        }

        // To escape the "user.dir" system property, by using %HH to represent
        // special ASCII characters: 0x00~0x1F, 0x7F, ' ', '<', '>', '#', '%'
        // and '"'. It's a static method, so needs to be synchronized.
        // this method looks heavy, but since the system property isn't expected
        // to change often, so in most cases, we only need to return the URI
        // that was escaped before.
        // According to the URI spec, non-ASCII characters (whose value >= 128)
        // need to be escaped too.
        // REVISIT: don't know how to escape non-ASCII characters, especially
        // which encoding to use. Leave them for now.
        [MethodImpl(MethodImplOptions.Synchronized)]
        private static URI GetUserDir()
        {
            // get the user.dir property
            string userDir = "";
            try {
                // PORT: Java reads this in AccessController.doPrivileged (no security manager in .NET).
                userDir = JavaSystem.GetProperty("user.dir");
            }
            catch (System.Security.SecurityException) {}

            // return empty string if property value is empty string.
            if (userDir.Length == 0)
                return new URI("file", "", "", null, null);

            // compute the new escaped value if the new property value doesn't
            // match the previous one
            if (gUserDirURI != null && userDir.Equals(gUserDir, StringComparison.Ordinal)) {
                return gUserDirURI;
            }

            // record the new value as the global property value
            gUserDir = userDir;

            char separator = System.IO.Path.DirectorySeparatorChar;
            userDir = userDir.Replace(separator, '/');

            int len = userDir.Length, ch;
            StringBuilder buffer = new StringBuilder(len*3);
            // change C:/blah to /C:/blah
            if (len >= 2 && userDir[1] == ':') {
                ch = char.ToUpperInvariant(userDir[0]);
                if (ch >= 'A' && ch <= 'Z') {
                    buffer.Append('/');
                }
            }

            // for each character in the path
            int i = 0;
            for (; i < len; i++) {
                ch = userDir[i];
                // if it's not an ASCII character, break here, and use UTF-8 encoding
                if (ch >= 128)
                    break;
                if (gNeedEscaping[ch]) {
                    buffer.Append('%');
                    buffer.Append(gAfterEscaping1[ch]);
                    buffer.Append(gAfterEscaping2[ch]);
                    // record the fact that it's escaped
                }
                else {
                    buffer.Append((char)ch);
                }
            }

            // we saw some non-ascii character
            if (i < len) {
                // get UTF-8 bytes for the remaining sub-string
                byte[] bytes = null;
                sbyte b;
                try {
                    bytes = Encoding.UTF8.GetBytes(userDir.Substring(i));
                } catch (ArgumentException) {
                    // should never happen
                    return new URI("file", "", userDir, null, null);
                }
                len = bytes.Length;

                // for each byte
                for (i = 0; i < len; i++) {
                    // PORT: Java byte arrays are signed; the escaping below relies on that.
                    b = unchecked((sbyte)bytes[i]);
                    // for non-ascii character: make it positive, then escape
                    if (b < 0) {
                        ch = b + 256;
                        buffer.Append('%');
                        buffer.Append(gHexChs[ch >> 4]);
                        buffer.Append(gHexChs[ch & 0xf]);
                    }
                    else if (gNeedEscaping[b]) {
                        buffer.Append('%');
                        buffer.Append(gAfterEscaping1[b]);
                        buffer.Append(gAfterEscaping2[b]);
                    }
                    else {
                        buffer.Append((char)b);
                    }
                }
            }

            // change blah/blah to blah/blah/
            if (!userDir.EndsWith("/", StringComparison.Ordinal))
                buffer.Append('/');

            gUserDirURI = new URI("file", "", buffer.ToString(), null, null);

            return gUserDirURI;
        }

        /// <summary>
        /// Absolutizes a URI using the current value
        /// of the "user.dir" property as the base URI. If
        /// the URI is already absolute, this is a no-op.
        /// </summary>
        /// <param name="uri">the URI to absolutize</param>
        public static void AbsolutizeAgainstUserDir(URI uri)
        {
            uri.Absolutize(GetUserDir());
        }

        /// <summary>
        /// Expands a system id and returns the system id as a URI, if
        /// it can be expanded. A return value of null means that the
        /// identifier is already expanded. An exception thrown
        /// indicates a failure to expand the id.
        /// </summary>
        /// <param name="systemId">The systemId to be expanded.</param>
        /// <returns>
        /// Returns the URI string representing the expanded system
        ///         identifier. A null value indicates that the given
        ///         system identifier is already expanded.
        /// </returns>
        public static string ExpandSystemId(string systemId, string baseSystemId, bool strict)
        {

            // check if there is a system id before
            // trying to expand it.
            if (systemId == null) {
                return null;
            }

            // system id has to be a valid URI
            if (strict) {
                return ExpandSystemIdStrictOn(systemId, baseSystemId);
            }

            // Assume the URIs are well-formed. If it turns out they're not, try fixing them up.
            try {
                return ExpandSystemIdStrictOff(systemId, baseSystemId);
            }
            catch (URI.MalformedURIException) {
                // continue on...
            }

            // check for bad parameters id
            if (systemId.Length == 0) {
                return systemId;
            }

            // normalize id
            string id = FixURI(systemId);

            // normalize base
            URI @base = null;
            URI uri = null;
            try {
                if (baseSystemId == null || baseSystemId.Length == 0 ||
                    baseSystemId.Equals(systemId, StringComparison.Ordinal)) {
                    @base = GetUserDir();
                }
                else {
                    try {
                        @base = new URI(FixURI(baseSystemId).JavaTrim());
                    }
                    catch (URI.MalformedURIException) {
                        if (baseSystemId.IndexOf(':') != -1) {
                            // for xml schemas we might have baseURI with
                            // a specified drive
                            @base = new URI("file", "", FixURI(baseSystemId).JavaTrim(), null, null);
                        }
                        else {
                            @base = new URI(GetUserDir(), FixURI(baseSystemId));
                        }
                    }
                 }
                 // expand id
                 uri = new URI(@base, id.JavaTrim());
            }
            catch (Exception) {
                // let it go through

            }

            if (uri == null) {
                return systemId;
            }
            return uri.ToString();
        }

        // expandSystemId(String,String,boolean):String
        /// <summary>Helper method for expandSystemId(String,String,boolean):String</summary>
        private static string ExpandSystemIdStrictOn(string systemId, string baseSystemId)
        {

            URI systemURI = new URI(systemId, true);
            // If it's already an absolute one, return it
            if (systemURI.IsAbsoluteURI) {
                return systemId;
            }

            // If there isn't a base URI, use the working directory
            URI baseURI = null;
            if (baseSystemId == null || baseSystemId.Length == 0) {
                baseURI = GetUserDir();
            }
            else {
                baseURI = new URI(baseSystemId, true);
                if (!baseURI.IsAbsoluteURI) {
                    // assume "base" is also a relative uri
                    baseURI.Absolutize(GetUserDir());
                }
            }

            // absolutize the system identifier using the base URI
            systemURI.Absolutize(baseURI);

            // return the string rep of the new uri (an absolute one)
            return systemURI.ToString();

            // if any exception is thrown, it'll get thrown to the caller.
        }

        // expandSystemIdStrictOn(String,String):String
        /// <summary>Helper method for expandSystemId(String,String,boolean):String</summary>
        private static string ExpandSystemIdStrictOff(string systemId, string baseSystemId)
        {

            URI systemURI = new URI(systemId, true);
            // If it's already an absolute one, return it
            if (systemURI.IsAbsoluteURI) {
                if (systemURI.Scheme.Length > 1) {
                    return systemId;
                }
                /**
                 * If the scheme's length is only one character,
                 * it's likely that this was intended as a file
                 * path. Fixing this up in expandSystemId to
                 * maintain backwards compatibility.
                 */
                throw new URI.MalformedURIException();
            }

            // If there isn't a base URI, use the working directory
            URI baseURI = null;
            if (baseSystemId == null || baseSystemId.Length == 0) {
                baseURI = GetUserDir();
            }
            else {
                baseURI = new URI(baseSystemId, true);
                if (!baseURI.IsAbsoluteURI) {
                    // assume "base" is also a relative uri
                    baseURI.Absolutize(GetUserDir());
                }
            }

            // absolutize the system identifier using the base URI
            systemURI.Absolutize(baseURI);

            // return the string rep of the new uri (an absolute one)
            return systemURI.ToString();

            // if any exception is thrown, it'll get thrown to the caller.
        }

        // expandSystemIdStrictOff(String,String):String
        public static Stream CreateOutputStream(string uri)
        {
            // URI was specified. Handle relative URIs.
            string expanded = XMLEntityManager.ExpandSystemId(uri, null, true);
            Uri url = JavaUrl.NewUrl(expanded != null ? expanded : uri);
            Stream @out = null;
            string protocol = url.GetProtocol();
            string host = url.Host;
            // Use FileOutputStream if this URI is for a local file.
            if (protocol.Equals("file", StringComparison.Ordinal)
                    && (host == null || host.Length == 0 || host.Equals("localhost", StringComparison.Ordinal))) {
                FileInfo file = new FileInfo(GetPathWithoutEscapes(url.GetPath()));
                if (!file.Exists) {
                    // PORT: Java File.getParentFile()/mkdirs()
                    DirectoryInfo parent = file.Directory;
                    if (parent != null && !parent.Exists) {
                        parent.Create();
                    }
                }
                // PORT: Java FileOutputStream (creates or truncates)
                @out = new FileStream(file.FullName, FileMode.Create, FileAccess.Write);
            }
            // Try to write to some other kind of URI. Some protocols
            // won't support this, though HTTP should work.
            else {
                URLConnection urlCon = url.OpenConnection();
                urlCon.SetDoInput(false);
                urlCon.SetDoOutput(true);
                urlCon.SetUseCaches(false); // Enable tunneling.
                if (urlCon is HttpURLConnection) {
                    // The DOM L3 REC says if we are writing to an HTTP URI
                    // it is to be done with an HTTP PUT.
                    HttpURLConnection httpCon = (HttpURLConnection) urlCon;
                    httpCon.SetRequestMethod("PUT");
                }
                @out = urlCon.OutputStream;
            }
            return @out;
        }

        private static string GetPathWithoutEscapes(string origPath)
        {
            if (origPath != null && origPath.Length != 0 && origPath.IndexOf('%') != -1) {
                // Locate the escape characters
                StringTokenizer tokenizer = new StringTokenizer(origPath, "%");
                StringBuilder result = new StringBuilder(origPath.Length);
                int size = tokenizer.CountTokens();
                result.Append(tokenizer.NextToken());
                for(int i = 1; i < size; ++i) {
                    string token = tokenizer.NextToken();
                    // Decode the 2 digit hexadecimal number following % in '%nn'
                    result.Append((char)JavaInteger.ValueOf(token.Substring(0, 2), 16).Value);
                    result.Append(token.Substring(2));
                }
                return result.ToString();
            }
            return origPath;
        }

        //
        // Protected methods
        //
        /// <summary>Ends an entity.</summary>
        /// <exception cref="XNIException">Thrown by entity handler to signal an error.</exception>
        internal virtual void EndEntity()
        {

            // call handler
            if (DEBUG_BUFFER) {
                Console.Out.Write("(endEntity: ");
                Print(fCurrentEntity);
                Console.Out.WriteLine();
            }
            if (fEntityHandler != null) {
                fEntityHandler.EndEntity(fCurrentEntity.name, null);
            }

            // Close the reader for the current entity once we're
            // done with it, and remove it from our stack. If parsing
            // is halted at some point, the rest of the readers on
            // the stack will be closed during cleanup.
            try {
                fCurrentEntity.reader.Close();
            }
            catch (IOException) {
                // ignore
            }
            // REVISIT: We should never encounter underflow if the calls
            // to startEntity and endEntity are balanced, but guard
            // against the EmptyStackException for now. -- mrglavas
            if (!fReaderStack.JavaIsEmpty()) {
                fReaderStack.Pop();
            }

            // Release the character buffer back to the pool for reuse
            fCharacterBufferPool.ReturnBuffer(fCurrentEntity.fCharacterBuffer);

            // Release the byte buffer back to the pool for reuse
            if (fCurrentEntity.fByteBuffer != null) {
                if (fCurrentEntity.fByteBuffer.Length == fBufferSize) {
                    fSmallByteBufferPool.ReturnBuffer(fCurrentEntity.fByteBuffer);
                }
                else {
                    fLargeByteBufferPool.ReturnBuffer(fCurrentEntity.fByteBuffer);
                }
            }

            // Pop entity stack.
            fCurrentEntity = fEntityStack.Count > 0
                           ? (ScannedEntity)fEntityStack.Pop() : null;
            fEntityScanner.SetCurrentEntity(fCurrentEntity);
            if (DEBUG_BUFFER) {
                Console.Out.Write(")endEntity: ");
                Print(fCurrentEntity);
                Console.Out.WriteLine();
            }
        }

        // endEntity()
        /// <summary>
        /// Returns the IANA encoding name that is auto-detected from
        /// the bytes specified, with the endian-ness of that encoding where appropriate.
        /// </summary>
        /// <param name="b4">The first four bytes of the input.</param>
        /// <param name="count">The number of bytes actually read.</param>
        /// <returns>an instance of EncodingInfo which represents the auto-detected encoding.</returns>
        protected internal virtual EncodingInfo GetEncodingInfo(byte[] b4, int count)
        {

            if (count < 2) {
                return EncodingInfo.UTF_8;
            }

            // UTF-16, with BOM
            int b0 = b4[0] & 0xFF;
            int b1 = b4[1] & 0xFF;
            if (b0 == 0xFE && b1 == 0xFF) {
                // UTF-16, big-endian
                return EncodingInfo.UTF_16_BIG_ENDIAN_WITH_BOM;
            }
            if (b0 == 0xFF && b1 == 0xFE) {
                // UTF-16, little-endian
                return EncodingInfo.UTF_16_LITTLE_ENDIAN_WITH_BOM;
            }

            // default to UTF-8 if we don't have enough bytes to make a
            // good determination of the encoding
            if (count < 3) {
                return EncodingInfo.UTF_8;
            }

            // UTF-8 with a BOM
            int b2 = b4[2] & 0xFF;
            if (b0 == 0xEF && b1 == 0xBB && b2 == 0xBF) {
                return EncodingInfo.UTF_8_WITH_BOM;
            }

            // default to UTF-8 if we don't have enough bytes to make a
            // good determination of the encoding
            if (count < 4) {
                return EncodingInfo.UTF_8;
            }

            // other encodings
            int b3 = b4[3] & 0xFF;
            if (b0 == 0x00 && b1 == 0x00 && b2 == 0x00 && b3 == 0x3C) {
                // UCS-4, big endian (1234)
                return EncodingInfo.UCS_4_BIG_ENDIAN;
            }
            if (b0 == 0x3C && b1 == 0x00 && b2 == 0x00 && b3 == 0x00) {
                // UCS-4, little endian (4321)
                return EncodingInfo.UCS_4_LITTLE_ENDIAN;
            }
            if (b0 == 0x00 && b1 == 0x00 && b2 == 0x3C && b3 == 0x00) {
                // UCS-4, unusual octet order (2143)
                // REVISIT: What should this be?
                return EncodingInfo.UCS_4_UNUSUAL_BYTE_ORDER;
            }
            if (b0 == 0x00 && b1 == 0x3C && b2 == 0x00 && b3 == 0x00) {
                // UCS-4, unusual octect order (3412)
                // REVISIT: What should this be?
                return EncodingInfo.UCS_4_UNUSUAL_BYTE_ORDER;
            }
            if (b0 == 0x00 && b1 == 0x3C && b2 == 0x00 && b3 == 0x3F) {
                // UTF-16, big-endian, no BOM
                // (or could turn out to be UCS-2...
                // REVISIT: What should this be?
                return EncodingInfo.UTF_16_BIG_ENDIAN;
            }
            if (b0 == 0x3C && b1 == 0x00 && b2 == 0x3F && b3 == 0x00) {
                // UTF-16, little-endian, no BOM
                // (or could turn out to be UCS-2...
                return EncodingInfo.UTF_16_LITTLE_ENDIAN;
            }
            if (b0 == 0x4C && b1 == 0x6F && b2 == 0xA7 && b3 == 0x94) {
                // EBCDIC
                // a la xerces1, return CP037 instead of EBCDIC here
                return EncodingInfo.EBCDIC;
            }

            // default encoding
            return EncodingInfo.UTF_8;
        }

        // getEncodingName(byte[],int):Object[]
        /// <summary>
        /// Creates a reader capable of reading the given input stream in
        /// the specified encoding.
        /// </summary>
        /// <param name="inputStream">The input stream.</param>
        /// <param name="encoding">
        /// The encoding name that the input stream is
        ///                     encoded using. If the user has specified that
        ///                     Java encoding names are allowed, then the
        ///                     encoding name may be a Java encoding name;
        ///                     otherwise, it is an ianaEncoding name.
        /// </param>
        /// <param name="isBigEndian">
        /// For encodings (like uCS-4), whose names cannot
        ///                      specify a byte order, this tells whether the order is bigEndian. Null means
        ///                      unknown or not relevant.
        /// </param>
        /// <returns>Returns a reader.</returns>
        protected internal virtual TextReader CreateReader(Stream inputStream, string encoding, bool? isBigEndian)
        {

            // if the encoding is UTF-8 use the optimized UTF-8 reader
            if (encoding == "UTF-8" || encoding == null) {
                return CreateUTF8Reader(inputStream);
            }

            // If the encoding is UTF-16 use the optimized UTF-16 reader
            if (encoding == "UTF-16" && isBigEndian != null) {
                return CreateUTF16Reader(inputStream, isBigEndian.Value);
            }

            // try to use an optimized reader
            string ENCODING = encoding.ToUpperInvariant();
            if (ENCODING.Equals("UTF-8", StringComparison.Ordinal)) {
                return CreateUTF8Reader(inputStream);
            }
            if (ENCODING.Equals("UTF-16BE", StringComparison.Ordinal)) {
                return CreateUTF16Reader(inputStream, true);
            }
            if (ENCODING.Equals("UTF-16LE", StringComparison.Ordinal)) {
                return CreateUTF16Reader(inputStream, false);
            }
            if (ENCODING.Equals("ISO-10646-UCS-4", StringComparison.Ordinal)) {
                if(isBigEndian != null) {
                    bool isBE = isBigEndian.Value;
                    if(isBE) {
                        return new UCSReader(inputStream, UCSReader.UCS4BE);
                    } else {
                        return new UCSReader(inputStream, UCSReader.UCS4LE);
                    }
                } else {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                           "EncodingByteOrderUnsupported",
                                           new object[] { encoding },
                                           XMLErrorReporter.SEVERITY_FATAL_ERROR);
                }
            }
            if (ENCODING.Equals("ISO-10646-UCS-2", StringComparison.Ordinal)) {
                if(isBigEndian != null) { // should never happen with this encoding...
                    bool isBE = isBigEndian.Value;
                    if(isBE) {
                        return new UCSReader(inputStream, UCSReader.UCS2BE);
                    } else {
                        return new UCSReader(inputStream, UCSReader.UCS2LE);
                    }
                } else {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                           "EncodingByteOrderUnsupported",
                                           new object[] { encoding },
                                           XMLErrorReporter.SEVERITY_FATAL_ERROR);
                }
            }

            // check for valid name
            bool validIANA = XMLChar.IsValidIANAEncoding(encoding);
            bool validJava = XMLChar.IsValidJavaEncoding(encoding);
            if (!validIANA || (fAllowJavaEncodings && !validJava)) {
                fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                           "EncodingDeclInvalid",
                                           new object[] { encoding },
                                           XMLErrorReporter.SEVERITY_FATAL_ERROR);
                // NOTE: AndyH suggested that, on failure, we use ISO Latin 1
                //       because every byte is a valid ISO Latin 1 character.
                //       It may not translate correctly but if we failed on
                //       the encoding anyway, then we're expecting the content
                //       of the document to be bad. This will just prevent an
                //       invalid UTF-8 sequence to be detected. This is only
                //       important when continue-after-fatal-error is turned
                //       on. -Ac
                return CreateLatin1Reader(inputStream);
            }

            // try to use a Java reader
            string javaEncoding = EncodingMap.GetIANA2JavaMapping(ENCODING);
            if (javaEncoding == null) {
                if (fAllowJavaEncodings) {
                    javaEncoding = encoding;
                }
                else {
                    fErrorReporter.ReportError(XMLMessageFormatter.XML_DOMAIN,
                                           "EncodingDeclInvalid",
                                           new object[] { encoding },
                                           XMLErrorReporter.SEVERITY_FATAL_ERROR);
                    // see comment above.
                    return CreateLatin1Reader(inputStream);
                }
            }
            else if (javaEncoding.Equals("ASCII", StringComparison.Ordinal)) {
                return CreateASCIIReader(inputStream);
            }
            else if (javaEncoding.Equals("ISO8859_1", StringComparison.Ordinal)) {
                return CreateLatin1Reader(inputStream);
            }
            if (DEBUG_ENCODINGS) {
                Console.Out.Write("$$$ creating Java InputStreamReader: encoding="+javaEncoding);
                if (javaEncoding == encoding) {
                    Console.Out.Write(" (IANA encoding)");
                }
                Console.Out.WriteLine();
            }
            // PORT: Java InputStreamReader(inputStream, javaEncoding); .NET encodings are looked up by IANA name
            return JavaCharset.NewInputStreamReader(inputStream, ENCODING);
        }

        // createReader(InputStream,String, Boolean): Reader
        /// <summary>Create a new UTF-8 reader from the InputStream. *</summary>
        private TextReader CreateUTF8Reader(Stream stream)
        {
            if (DEBUG_ENCODINGS) {
                Console.Out.WriteLine("$$$ creating UTF8Reader");
            }
            if (fTempByteBuffer == null) {
                fTempByteBuffer = fSmallByteBufferPool.Buffer;
            }
            return new UTF8Reader(stream,
                    fTempByteBuffer,
                    fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN),
                    fErrorReporter.Locale);
        }

        // createUTF8Reader(InputStream):Reader
        /// <summary>Create a new UTF-16 reader from the InputStream. *</summary>
        private TextReader CreateUTF16Reader(Stream stream, bool isBigEndian)
        {
            if (DEBUG_ENCODINGS) {
                Console.Out.WriteLine("$$$ creating UTF16Reader");
            }
            if (fTempByteBuffer == null) {
                fTempByteBuffer = fLargeByteBufferPool.Buffer;
            }
            // The cached buffer is too small, we need a larger one.
            else if (fTempByteBuffer.Length == fBufferSize) {
                fSmallByteBufferPool.ReturnBuffer(fTempByteBuffer);
                fTempByteBuffer = fLargeByteBufferPool.Buffer;
            }
            return new UTF16Reader(stream,
                    fTempByteBuffer,
                    isBigEndian,
                    fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN),
                    fErrorReporter.Locale);
        }

        // createUTF16Reader(InputStream):Reader
        /// <summary>Create a new ASCII reader from the InputStream. *</summary>
        private TextReader CreateASCIIReader(Stream stream)
        {
            if (DEBUG_ENCODINGS) {
                Console.Out.WriteLine("$$$ creating ASCIIReader");
            }
            if (fTempByteBuffer == null) {
                fTempByteBuffer = fSmallByteBufferPool.Buffer;
            }
            return new ASCIIReader(stream,
                    fTempByteBuffer,
                    fErrorReporter.GetMessageFormatter(XMLMessageFormatter.XML_DOMAIN),
                    fErrorReporter.Locale);
        }

        // createASCIIReader(InputStream):Reader
        /// <summary>Create a new ISO-8859-1 reader from the InputStream. *</summary>
        private TextReader CreateLatin1Reader(Stream stream)
        {
            if (DEBUG_ENCODINGS) {
                Console.Out.WriteLine("$$$ creating Latin1Reader");
            }
            if (fTempByteBuffer == null) {
                fTempByteBuffer = fSmallByteBufferPool.Buffer;
            }
            return new Latin1Reader(stream, fTempByteBuffer);
        }

        // createLatin1Reader(InputStream):Reader
        
        //
        // Protected static methods
        //
        /// <summary>Fixes a platform dependent filename to standard URI form.</summary>
        /// <param name="str">The string to fix.</param>
        /// <returns>Returns the fixed URI string.</returns>
        protected internal static string FixURI(string str)
        {

            // handle platform dependent strings
            str = str.Replace(System.IO.Path.DirectorySeparatorChar, '/');

            StringBuilder sb = null;

            // Windows fix
            if (str.Length >= 2) {
                char ch1 = str[1];
                // change "C:blah" to "file:///C:blah"
                if (ch1 == ':') {
                    char ch0 = char.ToUpperInvariant(str[0]);
                    if (ch0 >= 'A' && ch0 <= 'Z') {
                        sb = new StringBuilder(str.Length + 8);
                        sb.Append("file:///");
                    }
                }
                // change "//blah" to "file://blah"
                else if (ch1 == '/' && str[0] == '/') {
                    sb = new StringBuilder(str.Length + 5);
                    sb.Append("file:");
                }
            }

            int pos = str.IndexOf(' ');
            // there is no space in the string
            // we just append "str" to the end of sb
            if (pos < 0) {
                if (sb != null) {
                    sb.Append(str);
                    str = sb.ToString();
                }
            }
            // otherwise, convert all ' ' to "%20".
            // Note: the following algorithm might not be very performant,
            // but people who want to use invalid URI's have to pay the price.
            else {
                if (sb == null)
                    sb = new StringBuilder(str.Length);
                // put characters before ' ' into the string buffer
                for (int i = 0; i < pos; i++)
                    sb.Append(str[i]);
                // and %20 for the space
                sb.Append("%20");
                // for the remamining part, also convert ' ' to "%20".
                for (int i = pos+1; i < str.Length; i++) {
                    if (str[i] == ' ')
                        sb.Append("%20");
                    else
                        sb.Append(str[i]);
                }
                str = sb.ToString();
            }

            // done
            return str;
        }

        // fixURI(String):String
        
        //
        // Package visible methods
        //
        /// <summary>
        /// Returns the hashtable of declared entities.
        ///
        /// <strong>REVISIT:</strong>
        /// This should be done the "right" way by designing a better way to
        /// enumerate the declared entities. For now, this method is needed
        /// by the constructor that takes an XMLEntityManager parameter.
        /// </summary>
        internal virtual Hashtable DeclaredEntities
        {
            get
            {
                return fEntities;
            }
        }

        // getDeclaredEntities():Hashtable
        public virtual void SetEntityDecls(DTDGrammar grammar)
        {
            XMLEntityDecl entityDecl = new XMLEntityDecl();
            int index = 0;
            while (grammar.GetEntityDecl(index++, entityDecl)) {
                entityDecl.name = fSymbolTable.AddSymbol(entityDecl.name);
                bool saveInExternalSubset = fInExternalSubset;
                fInExternalSubset = entityDecl.inExternal;
                if (entityDecl.systemId != null) {
                    if (entityDecl.notation != null) {
                        AddUnparsedEntity(entityDecl.name, entityDecl.publicId, entityDecl.systemId,
                                entityDecl.baseSystemId, entityDecl.notation);
                    }
                    else {
                        try {
                            AddExternalEntity(entityDecl.name, entityDecl.publicId, entityDecl.systemId,
                                    entityDecl.baseSystemId);
                        }
                        catch (IOException) {
                        }
                    }
                }
                else {
                    AddInternalEntity(entityDecl.name, entityDecl.value, entityDecl.paramEntityRefs);
                }
                fInExternalSubset = saveInExternalSubset;
            }
        }

        // setEntityDecls(DTDGrammar)
        /// <summary>Prints the contents of the buffer.</summary>
        internal static void Print(ScannedEntity currentEntity)
        {
            if (DEBUG_BUFFER) {
                if (currentEntity != null) {
                    Console.Out.Write('[');
                    Console.Out.Write(currentEntity.count);
                    Console.Out.Write(' ');
                    Console.Out.Write(currentEntity.position);
                    if (currentEntity.count > 0) {
                        Console.Out.Write(" \"");
                        for (int i = 0; i < currentEntity.count; i++) {
                            if (i == currentEntity.position) {
                                Console.Out.Write('^');
                            }
                            char c = currentEntity.ch[i];
                            switch (c) {
                                case '\n': {
                                    Console.Out.Write("\\n");
                                    break;
                                }
                                case '\r': {
                                    Console.Out.Write("\\r");
                                    break;
                                }
                                case '\t': {
                                    Console.Out.Write("\\t");
                                    break;
                                }
                                case '\\': {
                                    Console.Out.Write("\\\\");
                                    break;
                                }
                                default: {
                                    Console.Out.Write(c);
                                }
                                    break; // PORT: Java falls out of the switch
                            }
                        }
                        if (currentEntity.position == currentEntity.count) {
                            Console.Out.Write('^');
                        }
                        Console.Out.Write('"');
                    }
                    Console.Out.Write(']');
                    Console.Out.Write(" @ ");
                    Console.Out.Write(currentEntity.lineNumber);
                    Console.Out.Write(',');
                    Console.Out.Write(currentEntity.columnNumber);
                }
                else {
                    Console.Out.Write("*NO CURRENT ENTITY*");
                }
            }
        }

        // print(ScannedEntity)
        
        //
        // Classes
        //
        /// <summary>Entity information.</summary>
        public abstract class Entity
        {
            //
            // Data
            //
            /// <summary>Entity name.</summary>
            public string name;

            // whether this entity's declaration was found in the internal
            // or external subset
            public bool inExternalSubset;

            //
            // Constructors
            //
            /// <summary>Default constructor.</summary>
            public Entity()
            {
                Clear();
            }

            // <init>()
            /// <summary>Constructs an entity.</summary>
            public Entity(string name, bool inExternalSubset)
            {
                this.name = name;
                this.inExternalSubset = inExternalSubset;
            }

            // <init>(String)
            
            //
            // Public methods
            //
            /// <summary>Returns true if this entity was declared in the external subset.</summary>
            public virtual bool IsEntityDeclInExternalSubset
            {
                get
                {
                    return inExternalSubset;
                }
            }

            /// <summary>Returns true if this is an external entity.</summary>
            public abstract bool IsExternal { get; }

            /// <summary>Returns true if this is an unparsed entity.</summary>
            public abstract bool IsUnparsed { get; }

            /// <summary>Clears the entity.</summary>
            public virtual void Clear()
            {
                name = null;
                inExternalSubset = false;
            }

            // clear()
            /// <summary>Sets the values of the entity.</summary>
            public virtual void SetValues(Entity entity)
            {
                name = entity.name;
                inExternalSubset = entity.inExternalSubset;
            }

            // setValues(Entity)
        }

        // class Entity
        /// <summary>Internal entity.</summary>
        protected internal class InternalEntity : Entity
        {
            //
            // Data
            //
            /// <summary>Text value of entity.</summary>
            public string text;

            /// <summary>Count of direct and indirect references to parameter entities in the value of the entity.</summary>
            public int paramEntityRefs;

            //
            // Constructors
            //
            /// <summary>Default constructor.</summary>
            public InternalEntity()
            {
                Clear();
            }

            // <init>()
            /// <summary>Constructs an internal entity.</summary>
            public InternalEntity(string name, string text, bool inExternalSubset) : base(name, inExternalSubset)
            {

                this.text = text;
            }

            // <init>(String,String)
            /// <summary>Constructs an internal entity.</summary>
            public InternalEntity(string name, string text, bool inExternalSubset, int paramEntityRefs) : this(name, text, inExternalSubset)
            {

                this.paramEntityRefs = paramEntityRefs;
            }

            // <init>(String,String,int)
            
            //
            // Entity methods
            //
            /// <summary>Returns true if this is an external entity.</summary>
            public sealed override bool IsExternal
            {
                get
                {
                    return false;
                }
            }

            // isExternal():boolean
            /// <summary>Returns true if this is an unparsed entity.</summary>
            public sealed override bool IsUnparsed
            {
                get
                {
                    return false;
                }
            }

            // isUnparsed():boolean
            /// <summary>Clears the entity.</summary>
            public override void Clear()
            {
                base.Clear();
                text = null;
            }

            // clear()
            /// <summary>Sets the values of the entity.</summary>
            public override void SetValues(Entity entity)
            {
                base.SetValues(entity);
                text = null;
            }

            // setValues(Entity)
            /// <summary>Sets the values of the entity.</summary>
            public virtual void SetValues(InternalEntity entity)
            {
                base.SetValues(entity);
                text = entity.text;
            }

            // setValues(InternalEntity)
        }

        // class InternalEntity
        /// <summary>External entity.</summary>
        protected internal class ExternalEntity : Entity
        {
            //
            // Data
            //
            /// <summary>container for all relevant entity location information.</summary>
            public XMLResourceIdentifier entityLocation;

            /// <summary>Notation name for unparsed entity.</summary>
            public string notation;

            //
            // Constructors
            //
            /// <summary>Default constructor.</summary>
            public ExternalEntity()
            {
                Clear();
            }

            // <init>()
            /// <summary>Constructs an internal entity.</summary>
            public ExternalEntity(string name, XMLResourceIdentifier entityLocation, string notation, bool inExternalSubset) : base(name, inExternalSubset)
            {

                this.entityLocation = entityLocation;
                this.notation = notation;
            }

            // <init>(String,XMLResourceIdentifier, String)
            
            //
            // Entity methods
            //
            /// <summary>Returns true if this is an external entity.</summary>
            public sealed override bool IsExternal
            {
                get
                {
                    return true;
                }
            }

            // isExternal():boolean
            /// <summary>Returns true if this is an unparsed entity.</summary>
            public sealed override bool IsUnparsed
            {
                get
                {
                    return notation != null;
                }
            }

            // isUnparsed():boolean
            /// <summary>Clears the entity.</summary>
            public override void Clear()
            {
                base.Clear();
                entityLocation = null;
                notation = null;
            }

            // clear()
            /// <summary>Sets the values of the entity.</summary>
            public override void SetValues(Entity entity)
            {
                base.SetValues(entity);
                entityLocation = null;
                notation = null;
            }

            // setValues(Entity)
            /// <summary>Sets the values of the entity.</summary>
            public virtual void SetValues(ExternalEntity entity)
            {
                base.SetValues(entity);
                entityLocation = entity.entityLocation;
                notation = entity.notation;
            }

            // setValues(ExternalEntity)
        }

        // class ExternalEntity
        /// <summary>Entity state.</summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        public class ScannedEntity : Entity
        {
            private readonly XMLEntityManager outer;

            //
            // Data
            //
            
            // i/o
            /// <summary>Input stream.</summary>
            public Stream stream;

            /// <summary>Reader.</summary>
            public TextReader reader;

            // locator information
            /// <summary>entity location information</summary>
            public XMLResourceIdentifier entityLocation;

            /// <summary>Line number.</summary>
            public int lineNumber = 1;

            /// <summary>Column number.</summary>
            public int columnNumber = 1;

            // encoding
            /// <summary>Auto-detected encoding.</summary>
            public string encoding;

            /// <summary>
            /// Encoding has been set externally, for example
            /// using a SAX InputSource or a DOM LSInput.
            /// </summary>
            internal bool externallySpecifiedEncoding = false;

            // version
            /// <summary>XML version. *</summary>
            public string xmlVersion = "1.0";

            // status
            /// <summary>True if in a literal.</summary>
            public bool literal;

            // whether this is an external or internal scanned entity
            public bool isExternal;

            // buffer
            /// <summary>Character buffer.</summary>
            public char[] ch = null;

            /// <summary>Position in character buffer.</summary>
            public int position;

            /// <summary>Base character offset for computing absolute character offset.</summary>
            public int baseCharOffset;

            /// <summary>Start position in character buffer.</summary>
            public int startPosition;

            /// <summary>Count of characters in buffer.</summary>
            public int count;

            // to allow the reader/inputStream to behave efficiently:
            public bool mayReadChunks;

            /// <summary>Character buffer container.</summary>
            internal CharacterBuffer fCharacterBuffer;

            /// <summary>Byte buffer.</summary>
            internal byte[] fByteBuffer;

            //
            // Constructors
            //
            /// <summary>Constructs a scanned entity.</summary>
            public ScannedEntity(XMLEntityManager outer, string name, XMLResourceIdentifier entityLocation, Stream stream, TextReader reader, byte[] byteBuffer, string encoding, bool literal, bool mayReadChunks, bool isExternal) : base(name, outer.fInExternalSubset)
            {
                this.outer = outer;

                this.entityLocation = entityLocation;
                this.stream = stream;
                this.reader = reader;
                this.encoding = encoding;
                this.literal = literal;
                this.mayReadChunks = mayReadChunks;
                this.isExternal = isExternal;
                this.fCharacterBuffer = outer.fCharacterBufferPool.GetBuffer(isExternal);
                this.ch = fCharacterBuffer.ch;
                this.fByteBuffer = byteBuffer;
            }

            // <init>(StringXMLResourceIdentifier,InputStream,Reader,String,boolean, boolean)
            
            //
            // Entity methods
            //
            /// <summary>Returns true if this is an external entity.</summary>
            public sealed override bool IsExternal
            {
                get
                {
                    return isExternal;
                }
            }

            // isExternal():boolean
            /// <summary>Returns true if this is an unparsed entity.</summary>
            public sealed override bool IsUnparsed
            {
                get
                {
                    return false;
                }
            }

            // isUnparsed():boolean
            public virtual void SetReader(Stream stream, string encoding, bool? isBigEndian)
            {
                outer.fTempByteBuffer = fByteBuffer;
                reader = outer.CreateReader(stream, encoding, isBigEndian);
                fByteBuffer = outer.fTempByteBuffer;
            }

            // return the expanded system ID of the
            // first external entity on the stack, null
            // otherwise.
            public virtual string ExpandedSystemId
            {
                get
                {

                    // search for the first external entity on the stack
                    int size = outer.fEntityStack.Count;
                    for (int i = size - 1; i >= 0; --i) {
                       ScannedEntity externalEntity =
                            (ScannedEntity)outer.fEntityStack[i];

                        if (externalEntity.entityLocation != null &&
                                externalEntity.entityLocation.ExpandedSystemId != null) {
                            return externalEntity.entityLocation.ExpandedSystemId;
                        }
                    }
                    return null;
                }
            }

            // return literal systemId of
            // nearest external entity
            public virtual string LiteralSystemId
            {
                get
                {
                    // search for the first external entity on the stack
                    int size = outer.fEntityStack.Count;
                    for (int i = size - 1; i >= 0; --i) {
                       ScannedEntity externalEntity =
                            (ScannedEntity)outer.fEntityStack[i];

                        if (externalEntity.entityLocation != null &&
                                externalEntity.entityLocation.LiteralSystemId != null) {
                            return externalEntity.entityLocation.LiteralSystemId;
                        }
                    }
                    return null;
                }
            }

            // return line number of position in most
            // recent external entity
            public virtual int LineNumber
            {
                get
                {
                    // search for the first external entity on the stack
                    int size = outer.fEntityStack.Count;
                    for (int i = size - 1; i >= 0 ; --i) {
                        ScannedEntity firstExternalEntity = (ScannedEntity)outer.fEntityStack[i];
                        if (firstExternalEntity.IsExternal) {
                            return firstExternalEntity.lineNumber;
                        }
                    }
                    return -1;
                }
            }

            // return column number of position in most
            // recent external entity
            public virtual int ColumnNumber
            {
                get
                {
                    // search for the first external entity on the stack
                    int size = outer.fEntityStack.Count;
                    for (int i = size - 1; i >= 0; --i) {
                        ScannedEntity firstExternalEntity = (ScannedEntity)outer.fEntityStack[i];
                        if (firstExternalEntity.IsExternal) {
                            return firstExternalEntity.columnNumber;
                        }
                    }
                    return -1;
                }
            }

            // return character offset of position in most
            // recent external entity
            public virtual int CharacterOffset
            {
                get
                {
                    // search for the first external entity on the stack
                    int size = outer.fEntityStack.Count;
                    for (int i = size - 1; i >= 0; --i) {
                        ScannedEntity firstExternalEntity = (ScannedEntity)outer.fEntityStack[i];
                        if (firstExternalEntity.IsExternal) {
                            return firstExternalEntity.baseCharOffset + (firstExternalEntity.position - firstExternalEntity.startPosition);
                        }
                    }
                    return -1;
                }
            }

            // return encoding of most recent external entity
            public virtual string Encoding
            {
                get
                {
                    // search for the first external entity on the stack
                    int size = outer.fEntityStack.Count;
                    for (int i = size - 1; i >= 0; --i) {
                        ScannedEntity firstExternalEntity = (ScannedEntity)outer.fEntityStack[i];
                        if (firstExternalEntity.IsExternal) {
                            return firstExternalEntity.encoding;
                        }
                    }
                    return null;
                }
            }

            // return xml version of most recent external entity
            public virtual string XMLVersion
            {
                get
                {
                    // search for the first external entity on the stack
                    int size = outer.fEntityStack.Count;
                    for (int i = size - 1; i >= 0; --i) {
                        ScannedEntity firstExternalEntity = (ScannedEntity)outer.fEntityStack[i];
                        if (firstExternalEntity.IsExternal) {
                            return firstExternalEntity.xmlVersion;
                        }
                    }
                    return null;
                }
            }

            /// <summary>Returns whether the encoding of this entity was externally specified. *</summary>
            public virtual bool IsEncodingExternallySpecified
            {
                get
                {
                    return externallySpecifiedEncoding;
                }
                // <summary>Sets whether the encoding of this entity was externally specified. *</summary>
                set
                {
                    externallySpecifiedEncoding = value;
                }
            }

            //
            // Object methods
            //
            /// <summary>Returns a string representation of this object.</summary>
            public override string ToString()
            {

                StringBuilder str = new StringBuilder();
                str.Append("name=\"").Append(name).Append('"');
                str.Append(",ch=");
                str.Append(ch);
                str.Append(",position=").Append(position);
                str.Append(",count=").Append(count);
                str.Append(",baseCharOffset=").Append(baseCharOffset);
                str.Append(",startPosition=").Append(startPosition);
                return str.ToString();
            }

            // toString():String
        }

        // class ScannedEntity
        /// <summary>Information about auto-detectable encodings.</summary>
        // PORT: Java uses this private type in protected internal member signatures; C# needs the same access.
        protected internal class EncodingInfo
        {
            /// <summary>UTF-8 *</summary>
            public static readonly EncodingInfo UTF_8 = new EncodingInfo("UTF-8", null, false);

            /// <summary>UTF-8, with BOM *</summary>
            public static readonly EncodingInfo UTF_8_WITH_BOM = new EncodingInfo("UTF-8", null, true);

            /// <summary>UTF-16, big-endian *</summary>
            public static readonly EncodingInfo UTF_16_BIG_ENDIAN = new EncodingInfo("UTF-16BE", "UTF-16", true, false);

            /// <summary>UTF-16, big-endian with BOM *</summary>
            public static readonly EncodingInfo UTF_16_BIG_ENDIAN_WITH_BOM = new EncodingInfo("UTF-16BE", "UTF-16", true, true);

            /// <summary>UTF-16, little-endian *</summary>
            public static readonly EncodingInfo UTF_16_LITTLE_ENDIAN = new EncodingInfo("UTF-16LE", "UTF-16", false, false);

            /// <summary>UTF-16, little-endian with BOM *</summary>
            public static readonly EncodingInfo UTF_16_LITTLE_ENDIAN_WITH_BOM = new EncodingInfo("UTF-16LE", "UTF-16", false, true);

            /// <summary>UCS-4, big-endian *</summary>
            public static readonly EncodingInfo UCS_4_BIG_ENDIAN = new EncodingInfo("ISO-10646-UCS-4", true, false);

            /// <summary>UCS-4, little-endian *</summary>
            public static readonly EncodingInfo UCS_4_LITTLE_ENDIAN = new EncodingInfo("ISO-10646-UCS-4", false, false);

            /// <summary>UCS-4, unusual byte-order (2143) or (3412) *</summary>
            public static readonly EncodingInfo UCS_4_UNUSUAL_BYTE_ORDER = new EncodingInfo("ISO-10646-UCS-4", null, false);

            /// <summary>EBCDIC *</summary>
            public static readonly EncodingInfo EBCDIC = new EncodingInfo("CP037", null, false);

            public readonly string autoDetectedEncoding;

            public readonly string readerEncoding;

            public readonly bool? isBigEndian;

            public readonly bool hasBOM;

            private EncodingInfo(string autoDetectedEncoding, bool? isBigEndian, bool hasBOM) : this(autoDetectedEncoding, autoDetectedEncoding, isBigEndian, hasBOM)
            {
            }

            // <init>(String,Boolean,boolean)
            private EncodingInfo(string autoDetectedEncoding, string readerEncoding, bool? isBigEndian, bool hasBOM)
            {
                this.autoDetectedEncoding = autoDetectedEncoding;
                this.readerEncoding = readerEncoding;
                this.isBigEndian = isBigEndian;
                this.hasBOM = hasBOM;
            }

            // <init>(String,String,Boolean,boolean)
        }

        // class EncodingInfo
        /// <summary>Pool of byte buffers for the java.io.Readers.</summary>
        private sealed class ByteBufferPool
        {
            private const int DEFAULT_POOL_SIZE = 3;

            private int fPoolSize;

            private int fBufferSize;

            private byte[][] fByteBufferPool;

            private int fDepth;

            public ByteBufferPool(int bufferSize) : this(DEFAULT_POOL_SIZE, bufferSize)
            {
            }

            public ByteBufferPool(int poolSize, int bufferSize)
            {
                fPoolSize = poolSize;
                fBufferSize = bufferSize;
                fByteBufferPool = new byte[fPoolSize][];
                fDepth = 0;
            }

            /// <summary>Retrieves a byte buffer from the pool. *</summary>
            public byte[] Buffer
            {
                get
                {
                    return (fDepth > 0) ? fByteBufferPool[--fDepth] : new byte[fBufferSize];
                }
            }

            /// <summary>Returns byte buffer to pool. *</summary>
            public void ReturnBuffer(byte[] buffer)
            {
                if (fDepth < fByteBufferPool.Length) {
                    fByteBufferPool[fDepth++] = buffer;
                }
            }

            /// <summary>Sets the size of the buffers and dumps the old pool. *</summary>
            public void SetBufferSize(int bufferSize)
            {
                fBufferSize = bufferSize;
                fByteBufferPool = new byte[fPoolSize][];
                fDepth = 0;
            }
        }

        /// <summary>
        /// Buffer used in entity manager to reuse character arrays instead
        /// of creating new ones every time.
        /// </summary>
        internal sealed class CharacterBuffer
        {
            /// <summary>character buffer</summary>
            internal readonly char[] ch;

            /// <summary>whether the buffer is for an external or internal scanned entity</summary>
            internal readonly bool isExternal;

            public CharacterBuffer(bool isExternal, int size)
            {
                this.isExternal = isExternal;
                ch = new char[size];
            }
        }

        /// <summary>
        /// Stores a number of character buffers and provides it to the entity
        /// manager to use when an entity is seen.
        /// </summary>
        private sealed class CharacterBufferPool
        {
            private const int DEFAULT_POOL_SIZE = 3;

            private CharacterBuffer[] fInternalBufferPool;

            private CharacterBuffer[] fExternalBufferPool;

            private int fExternalBufferSize;

            private int fInternalBufferSize;

            private int fPoolSize;

            private int fInternalTop;

            private int fExternalTop;

            public CharacterBufferPool(int externalBufferSize, int internalBufferSize) : this(DEFAULT_POOL_SIZE, externalBufferSize, internalBufferSize)
            {
            }

            public CharacterBufferPool(int poolSize, int externalBufferSize, int internalBufferSize)
            {
                fExternalBufferSize = externalBufferSize;
                fInternalBufferSize = internalBufferSize;
                fPoolSize = poolSize;
                Init();
            }

            /// <summary>Initializes buffer pool. *</summary>
            private void Init()
            {
                fInternalBufferPool = new CharacterBuffer[fPoolSize];
                fExternalBufferPool = new CharacterBuffer[fPoolSize];
                fInternalTop = -1;
                fExternalTop = -1;
            }

            /// <summary>Retrieves buffer from pool. *</summary>
            public CharacterBuffer GetBuffer(bool external)
            {
                if (external) {
                    if (fExternalTop > -1) {
                        return (CharacterBuffer)fExternalBufferPool[fExternalTop--];
                    }
                    else {
                        return new CharacterBuffer(true, fExternalBufferSize);
                    }
                }
                else {
                    if (fInternalTop > -1) {
                        return (CharacterBuffer)fInternalBufferPool[fInternalTop--];
                    }
                    else {
                        return new CharacterBuffer(false, fInternalBufferSize);
                    }
                }
            }

            /// <summary>Returns buffer to pool. *</summary>
            public void ReturnBuffer(CharacterBuffer buffer)
            {
                if (buffer.isExternal) {
                    if (fExternalTop < fExternalBufferPool.Length - 1) {
                        fExternalBufferPool[++fExternalTop] = buffer;
                    }
                }
                else if (fInternalTop < fInternalBufferPool.Length - 1) {
                    fInternalBufferPool[++fInternalTop] = buffer;
                }
            }

            /// <summary>Sets the size of external buffers and dumps the old pool. *</summary>
            public void SetExternalBufferSize(int bufferSize)
            {
                fExternalBufferSize = bufferSize;
                fExternalBufferPool = new CharacterBuffer[fPoolSize];
                fExternalTop = -1;
            }
        }

        /// <summary>
        /// This class wraps the byte inputstreams we're presented with.
        /// We need it because java.io.InputStreams don't provide
        /// functionality to reread processed bytes, and they have a habit
        /// of reading more than one character when you call their read()
        /// methods.  This means that, once we discover the true (declared)
        /// encoding of a document, we can neither backtrack to read the
        /// whole doc again nor start reading where we are with a new
        /// reader.
        ///
        /// This class allows rewinding an inputStream by allowing a mark
        /// to be set, and the stream reset to that position.  <strong>The
        /// class assumes that it needs to read one character per
        /// invocation when it's read() method is inovked, but uses the
        /// underlying InputStream's read(char[], offset length) method--it
        /// won't buffer data read this way!</strong>
        /// </summary>
        // PORT: non-static inner class in Java: the outer instance is passed to the constructors.
        protected internal sealed class RewindableInputStream : JavaInputStream
        {
            private readonly XMLEntityManager outer;

            private Stream fInputStream;

            private byte[] fData;

            private int fStartOffset;

            private int fEndOffset;

            private int fOffset;

            private int fLength;

            private int fMark;

            public RewindableInputStream(XMLEntityManager outer, Stream @is)
            {
                this.outer = outer;
                fData = new byte[DEFAULT_XMLDECL_BUFFER_SIZE];
                fInputStream = @is;
                fStartOffset = 0;
                fEndOffset = -1;
                fOffset = 0;
                fLength = 0;
                fMark = 0;
            }

            public void SetStartOffset(int offset)
            {
                fStartOffset = offset;
            }

            public void Rewind()
            {
                fOffset = fStartOffset;
            }

            public int ReadAndBuffer()
            {
                if (fOffset == fData.Length) {
                    byte[] newData = new byte[fOffset << 1];
                    Array.Copy(fData, 0, newData, 0, fOffset);
                    fData = newData;
                }
                int b = fInputStream.ReadByte();
                if (b == -1) {
                    fEndOffset = fOffset;
                    return -1;
                }
                fData[fLength++] = (byte)b;
                fOffset++;
                return b & 0xff;
            }

            public override int ReadByte()
            {
                if (fOffset < fLength) {
                    return fData[fOffset++] & 0xff;
                }
                if (fOffset == fEndOffset) {
                    return -1;
                }
                if (outer.fCurrentEntity.mayReadChunks) {
                    return fInputStream.ReadByte();
                }
                return ReadAndBuffer();
            }

            public override int Read(byte[] b, int off, int len)
            {
                int bytesLeft = fLength - fOffset;
                if (bytesLeft == 0) {
                    if (fOffset == fEndOffset) {
                        return 0; // PORT: .NET signals end of input with 0 (Java: -1)
                    }
                    // better get some more for the voracious reader...
                    if (outer.fCurrentEntity.mayReadChunks) {
                        return fInputStream.Read(b, off, len);
                    }
                    int returnedVal = ReadAndBuffer();
                    if (returnedVal == -1) {
                        fEndOffset = fOffset;
                        return 0; // PORT: .NET signals end of input with 0 (Java: -1)
                    }
                    b[off] = (byte)returnedVal;
                    return 1;
                }
                if (len < bytesLeft) {
                    if (len <= 0) {
                        return 0;
                    }
                }
                else {
                    len = bytesLeft;
                }
                if (b != null) {
                    Array.Copy(fData, fOffset, b, off, len);
                }
                fOffset += len;
                return len;
            }

            public override long Skip(long n)
            {
                 int bytesLeft;
                 if (n <= 0) {
                     return 0;
                 }
                 bytesLeft = fLength - fOffset;
                 if (bytesLeft == 0) {
                     if (fOffset == fEndOffset) {
                         return 0;
                     }
                     return fInputStream.Skip(n);
                 }
                 if (n <= bytesLeft) {
                     fOffset += (int) n;
                     return n;
                 }
                 fOffset += bytesLeft;
                 if (fOffset == fEndOffset) {
                     return bytesLeft;
                 }
                 n -= bytesLeft;
                /*
                 * In a manner of speaking, when this class isn't permitting more
                 * than one byte at a time to be read, it is "blocking".  The
                 * available() method should indicate how much can be read without
                 * blocking, so while we're in this mode, it should only indicate
                 * that bytes in its buffer are available; otherwise, the result of
                 * available() on the underlying InputStream is appropriate.
                 */
                 return fInputStream.Skip(n) + bytesLeft;
            }

            public override int Available()
            {
                int bytesLeft = fLength - fOffset;
                if (bytesLeft == 0) {
                    if (fOffset == fEndOffset) {
                        return -1;
                    }
                    return outer.fCurrentEntity.mayReadChunks ? fInputStream.Available()
                                                        : 0;
                }
                return bytesLeft;
            }

            public override void Mark(int howMuch)
            {
                fMark = fOffset;
            }

            public override void Reset()
            {
                fOffset = fMark;
            }

            public override bool MarkSupported()
            {
                return true;
            }

            public override void Close()
            {
                if (fInputStream != null) {
                    fInputStream.Close();
                    fInputStream = null;
                }
            }
        }

        // end of RewindableInputStream class
    }
}
