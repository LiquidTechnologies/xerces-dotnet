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
// (org/apache/xerces/impl/validation/ValidationState.java, commit 12a1d295).

using System;
using System.Collections;
using System.Globalization;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Dv.Xs;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;

namespace LiquidTechnologies.Xerces.Impl.Validation
{
    /// <summary>
    /// Implementation of the ValidationContext interface. Used to establish an
    /// environment for simple type validation.
    /// </summary>
    public class ValidationState : ValidationContext
    {
        //
        // private data
        //
        private bool fExtraChecking = true;

        private bool fFacetChecking = true;

        private bool fNormalize = true;

        private bool fNamespaces = true;

        private EntityState fEntityState = null;

        private NamespaceContext fNamespaceContext = null;

        private SymbolTable fSymbolTable = null;

        private CultureInfo fLocale = null;

        //REVISIT: Should replace with a lighter structure.
        private readonly Hashtable fIdTable = new Hashtable();

        private readonly System.Collections.Specialized.OrderedDictionary fIdRefTable = new System.Collections.Specialized.OrderedDictionary(); // PORT: Java LinkedHashMap

        private static readonly object fNullValue = new object();

        private TypeValidatorHelper fTypeValidatorHelper = null;

        private short fXMLVersion = Constants.XML_VERSION_1_0;

        //
        // public methods
        //
        public virtual void SetExtraChecking(bool newValue)
        {
            fExtraChecking = newValue;
        }

        public virtual void SetFacetChecking(bool newValue)
        {
            fFacetChecking = newValue;
        }

        public virtual void SetNormalizationRequired(bool newValue)
        {
            fNormalize = newValue;
        }

        public virtual void SetUsingNamespaces(bool newValue)
        {
            fNamespaces = newValue;
        }

        public virtual void SetEntityState(EntityState state)
        {
            fEntityState = state;
        }

        public virtual void SetNamespaceSupport(NamespaceContext @namespace)
        {
            fNamespaceContext = @namespace;
        }

        public virtual void SetSymbolTable(SymbolTable sTable)
        {
            fSymbolTable = sTable;
        }

        /// <summary>
        /// return null if all IDREF values have a corresponding ID value;
        /// otherwise return an iterator for all the IDREF values without
        /// a matching ID value.
        /// </summary>
        public virtual Iterator CheckIDRefID()
        {
            System.Collections.Specialized.OrderedDictionary missingIDs = null; // PORT: a Java LinkedHashSet
            Iterator iter = fIdRefTable.Keys.ToIterator();
            string key;
            while (iter.HasNext()) {
                key = (string) iter.Next();
                if (!ContainsID(key)) {
                    if (missingIDs == null) {
                        missingIDs = new System.Collections.Specialized.OrderedDictionary();
                    }
                    missingIDs[key] = key;
                }
            }
            return (missingIDs != null) ? missingIDs.Keys.ToIterator() : null;
        }

        protected internal virtual bool ContainsID(string name)
        {
            return fIdTable.ContainsKey(name);
        }

        public virtual void Reset()
        {
            fExtraChecking = true;
            fFacetChecking = true;
            fNamespaces = true;
            fIdTable.Clear();
            fIdRefTable.Clear();
            fEntityState = null;
            fNamespaceContext = null;
            fSymbolTable = null;
        }

        /// <summary>
        /// The same validation state can be used to validate more than one (schema)
        /// validation roots. Entity/Namespace/Symbol are shared, but each validation
        /// root needs its own id/idref tables. So we need this method to reset only
        /// the two tables.
        /// </summary>
        public virtual void ResetIDTables()
        {
            fIdTable.Clear();
            fIdRefTable.Clear();
        }

        //
        // implementation of ValidationContext methods
        //
        
        // whether to do extra id/idref/entity checking
        public virtual bool NeedExtraChecking()
        {
            return fExtraChecking;
        }

        // whether to validate against facets
        public virtual bool NeedFacetChecking()
        {
            return fFacetChecking;
        }

        public virtual bool NeedToNormalize()
        {
            return fNormalize;
        }

        public virtual bool UseNamespaces()
        {
            return fNamespaces;
        }

        // entity
        public virtual bool IsEntityDeclared(string name)
        {
            if (fEntityState !=null) {
                return fEntityState.IsEntityDeclared(GetSymbol(name));
            }
            return false;
        }

        public virtual bool IsEntityUnparsed(string name)
        {
            if (fEntityState !=null) {
                return fEntityState.IsEntityUnparsed(GetSymbol(name));
            }
            return false;
        }

        // id
        public virtual bool IsIdDeclared(string name)
        {
            return fIdTable.ContainsKey(name);
        }

        public virtual void AddId(string name)
        {
            fIdTable[name] = fNullValue;
        }

        // idref
        public virtual void AddIdRef(string name)
        {
            fIdRefTable[name] = fNullValue;
        }

        // get symbols
        public virtual string GetSymbol(string symbol)
        {
            if (fSymbolTable != null)
                return fSymbolTable.AddSymbol(symbol);
            // if there is no symbol table, we return java-internalized string,
            // because symbol table strings are also java-internalzied.
            // this guarantees that the returned string from this method can be
            // compared by reference with other symbol table string. -SG
            return symbol.Intern();
        }

        // qname, notation
        public virtual string GetURI(string prefix)
        {
            if (fNamespaceContext !=null) {
                return fNamespaceContext.GetURI(prefix);
            }
            return null;
        }

        public virtual CultureInfo Locale
        {
            get
            {
                return fLocale;
            }
            set
            {
                fLocale = value;
            }
        }

        public virtual TypeValidatorHelper TypeValidatorHelper
        {
            get
            {
                return fTypeValidatorHelper;
            }
            set
            {
                fTypeValidatorHelper = value;
            }
        }

        public virtual short DatatypeXMLVersion
        {
            get
            {
                return fXMLVersion;
            }
            set
            {
                fXMLVersion = value;
            }
        }
    }
}
