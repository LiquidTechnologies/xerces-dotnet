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
// (org/apache/xerces/impl/xs/traversers/XSAttributeChecker.java, commit 12a1d295).

using System;
using System.Collections;
using System.Text;
using LiquidTechnologies.Xerces.Apis.Org.W3c.Dom;
using LiquidTechnologies.Xerces.Compat;
using LiquidTechnologies.Xerces.Impl;
using LiquidTechnologies.Xerces.Impl.Dv;
using LiquidTechnologies.Xerces.Impl.Xs;
using LiquidTechnologies.Xerces.Impl.Xs.Util;
using LiquidTechnologies.Xerces.Util;
using LiquidTechnologies.Xerces.Xni;
using LiquidTechnologies.Xerces.Xs;

namespace LiquidTechnologies.Xerces.Impl.Xs.Traversers
{
    /// <summary>
    /// Class <c>XSAttributeCheck</c> is used to check the validity of attributes
    /// appearing in the schema document. It
    /// - reports an error for invalid element (invalid namespace, invalid name)
    /// - reports an error for invalid attribute (invalid namespace, invalid name)
    /// - reports an error for invalid attribute value
    /// - return compiled values for attribute values
    /// - provide default value for missing optional attributes
    /// - provide default value for incorrect attribute values
    ///
    /// But it's the caller's responsibility to check whether a required attribute
    /// is present.
    ///
    /// Things need revisiting:
    /// - Whether to return non-schema attributes/values
    /// - Do we need to update NamespaceScope and ErrorReporter when reset()?
    /// - Should have the datatype validators return compiled value
    /// - use symbol table instead of many hashtables
    /// </summary>
    public class XSAttributeChecker
    {
        // REVISIT: only local element and attribute are different from others.
        //          it's possible to have either name or ref. all the others
        //          are only allowed to have one of name or ref, or neither of them.
        //          we'd better move such checking to the traverser.
        private const string ELEMENT_N = "element_n";

        private const string ELEMENT_R = "element_r";

        private const string ATTRIBUTE_N = "attribute_n";

        private const string ATTRIBUTE_R = "attribute_r";

        private const string UNIQUE_R = "unique_r";

        private const string KEY_R = "key_r";

        private const string KEYREF_R = "keyref_r";

        private static int ATTIDX_COUNT = 0;

        public static readonly int ATTIDX_ABSTRACT = ATTIDX_COUNT++;

        public static readonly int ATTIDX_AFORMDEFAULT = ATTIDX_COUNT++;

        public static readonly int ATTIDX_BASE = ATTIDX_COUNT++;

        public static readonly int ATTIDX_BLOCK = ATTIDX_COUNT++;

        public static readonly int ATTIDX_BLOCKDEFAULT = ATTIDX_COUNT++;

        public static readonly int ATTIDX_DEFAULT = ATTIDX_COUNT++;

        public static readonly int ATTIDX_EFORMDEFAULT = ATTIDX_COUNT++;

        public static readonly int ATTIDX_FINAL = ATTIDX_COUNT++;

        public static readonly int ATTIDX_FINALDEFAULT = ATTIDX_COUNT++;

        public static readonly int ATTIDX_FIXED = ATTIDX_COUNT++;

        public static readonly int ATTIDX_FORM = ATTIDX_COUNT++;

        public static readonly int ATTIDX_ID = ATTIDX_COUNT++;

        public static readonly int ATTIDX_ITEMTYPE = ATTIDX_COUNT++;

        public static readonly int ATTIDX_MAXOCCURS = ATTIDX_COUNT++;

        public static readonly int ATTIDX_MEMBERTYPES = ATTIDX_COUNT++;

        public static readonly int ATTIDX_MINOCCURS = ATTIDX_COUNT++;

        public static readonly int ATTIDX_MIXED = ATTIDX_COUNT++;

        public static readonly int ATTIDX_NAME = ATTIDX_COUNT++;

        public static readonly int ATTIDX_NAMESPACE = ATTIDX_COUNT++;

        public static readonly int ATTIDX_NAMESPACE_LIST = ATTIDX_COUNT++;

        public static readonly int ATTIDX_NILLABLE = ATTIDX_COUNT++;

        public static readonly int ATTIDX_NONSCHEMA = ATTIDX_COUNT++;

        public static readonly int ATTIDX_PROCESSCONTENTS = ATTIDX_COUNT++;

        public static readonly int ATTIDX_PUBLIC = ATTIDX_COUNT++;

        public static readonly int ATTIDX_REF = ATTIDX_COUNT++;

        public static readonly int ATTIDX_REFER = ATTIDX_COUNT++;

        public static readonly int ATTIDX_SCHEMALOCATION = ATTIDX_COUNT++;

        public static readonly int ATTIDX_SOURCE = ATTIDX_COUNT++;

        public static readonly int ATTIDX_SUBSGROUP = ATTIDX_COUNT++;

        public static readonly int ATTIDX_SYSTEM = ATTIDX_COUNT++;

        public static readonly int ATTIDX_TARGETNAMESPACE = ATTIDX_COUNT++;

        public static readonly int ATTIDX_TYPE = ATTIDX_COUNT++;

        public static readonly int ATTIDX_USE = ATTIDX_COUNT++;

        public static readonly int ATTIDX_VALUE = ATTIDX_COUNT++;

        public static readonly int ATTIDX_ENUMNSDECLS = ATTIDX_COUNT++;

        public static readonly int ATTIDX_VERSION = ATTIDX_COUNT++;

        public static readonly int ATTIDX_XML_LANG = ATTIDX_COUNT++;

        public static readonly int ATTIDX_XPATH = ATTIDX_COUNT++;

        public static readonly int ATTIDX_FROMDEFAULT = ATTIDX_COUNT++;

        //public static final int ATTIDX_OTHERVALUES       = ATTIDX_COUNT++;
        public static readonly int ATTIDX_ISRETURNED = ATTIDX_COUNT++;

        //  Schema 1.1
        public static readonly int ATTIDX_APPLIESTOEMPTY = ATTIDX_COUNT++;

        public static readonly int ATTIDX_DEFAULTATTRAPPLY = ATTIDX_COUNT++;

        public static readonly int ATTIDX_DEFAULTATTRIBUTES = ATTIDX_COUNT++;

        public static readonly int ATTIDX_MODE = ATTIDX_COUNT++;

        public static readonly int ATTIDX_NOTNAMESPACE = ATTIDX_COUNT++;

        public static readonly int ATTIDX_NOTQNAME = ATTIDX_COUNT++;

        public static readonly int ATTIDX_XPATHDEFAULTNS = ATTIDX_COUNT++;

        public static readonly int ATTIDX_INHERITABLE = ATTIDX_COUNT++;

        public static readonly int ATTIDX_XPATHDEFAULTNS_TWOPOUNDDFLT = ATTIDX_COUNT++;

        private static readonly XIntPool fXIntPool = new XIntPool();

        // constants to return
        private static readonly XInt INT_QUALIFIED = fXIntPool.GetXInt(SchemaSymbols.FORM_QUALIFIED);

        private static readonly XInt INT_UNQUALIFIED = fXIntPool.GetXInt(SchemaSymbols.FORM_UNQUALIFIED);

        private static readonly XInt INT_EMPTY_SET = fXIntPool.GetXInt(XSConstants.DERIVATION_NONE);

        private static readonly XInt INT_ANY_STRICT = fXIntPool.GetXInt(XSWildcardConstants.PC_STRICT);

        private static readonly XInt INT_ANY_LAX = fXIntPool.GetXInt(XSWildcardConstants.PC_LAX);

        private static readonly XInt INT_ANY_SKIP = fXIntPool.GetXInt(XSWildcardConstants.PC_SKIP);

        private static readonly XInt INT_ANY_ANY = fXIntPool.GetXInt(XSWildcardConstants.NSCONSTRAINT_ANY);

        private static readonly XInt INT_ANY_LIST = fXIntPool.GetXInt(XSWildcardConstants.NSCONSTRAINT_LIST);

        private static readonly XInt INT_ANY_NOT = fXIntPool.GetXInt(XSWildcardConstants.NSCONSTRAINT_NOT);

        private static readonly XInt INT_USE_OPTIONAL = fXIntPool.GetXInt(SchemaSymbols.USE_OPTIONAL);

        private static readonly XInt INT_USE_REQUIRED = fXIntPool.GetXInt(SchemaSymbols.USE_REQUIRED);

        private static readonly XInt INT_USE_PROHIBITED = fXIntPool.GetXInt(SchemaSymbols.USE_PROHIBITED);

        private static readonly XInt INT_WS_PRESERVE = fXIntPool.GetXInt(XSSimpleTypeConstants.WS_PRESERVE);

        private static readonly XInt INT_WS_REPLACE = fXIntPool.GetXInt(XSSimpleTypeConstants.WS_REPLACE);

        private static readonly XInt INT_WS_COLLAPSE = fXIntPool.GetXInt(XSSimpleTypeConstants.WS_COLLAPSE);

        private static readonly XInt INT_ET_OPTION = fXIntPool.GetXInt(XSSimpleTypeConstants.ET_OPTIONAL);

        private static readonly XInt INT_ET_REQUIRED = fXIntPool.GetXInt(XSSimpleTypeConstants.ET_REQUIRED);

        private static readonly XInt INT_ET_PROHIBITED = fXIntPool.GetXInt(XSSimpleTypeConstants.ET_PROHIBITED);

        private static readonly XInt INT_UNBOUNDED = fXIntPool.GetXInt(SchemaSymbols.OCCURRENCE_UNBOUNDED);

        private static readonly XInt INT_MODE_NONE = fXIntPool.GetXInt(XSOpenContentConstants.MODE_NONE);

        private static readonly XInt INT_MODE_INTERLEAVE = fXIntPool.GetXInt(XSOpenContentConstants.MODE_INTERLEAVE);

        private static readonly XInt INT_MODE_SUFFIX = fXIntPool.GetXInt(XSOpenContentConstants.MODE_SUFFIX);

        // used to store the map from element name to attribute list
        // for 14 global elements
        private static readonly Hashtable fEleAttrsMapG = new Hashtable(29);

        // for 39 local elements
        private static readonly Hashtable fEleAttrsMapL = new Hashtable(79);

        // XML Schema 1.1
        //
        // used to store the map from element name to attribute list
        // for 15 global elements
        private static readonly Hashtable fEleAttrs11MapG = new Hashtable(31);

        // for 47 local elements
        private static readonly Hashtable fEleAttrs11MapL = new Hashtable(102);

        // used to initialize fEleAttrsMap
        // step 1: all possible data types
        // DT_??? >= 0 : validate using a validator, which is initialized staticly
        // DT_??? <  0 : validate directly, which is done in "validate()"
        protected internal const int DT_ANYURI = 0;

        protected internal const int DT_ID = 1;

        protected internal const int DT_QNAME = 2;

        protected internal const int DT_STRING = 3;

        protected internal const int DT_TOKEN = 4;

        protected internal const int DT_NCNAME = 5;

        protected internal const int DT_XPATH = 6;

        protected internal const int DT_XPATH1 = 7;

        protected internal const int DT_LANGUAGE = 8;

        // used to store extra datatype validators
        protected internal const int DT_COUNT = DT_LANGUAGE + 1;

        private static readonly XSSimpleType[] fExtraDVs = new XSSimpleType[DT_COUNT];

        static XSAttributeChecker()
        {
            // PORT: Java static initializer 1 of 2 (C# allows one static constructor).
            {
                    // step 5: register all datatype validators for new types
                    // REVISIT: using 1.0 dataypes for validation
                    SchemaGrammar grammar = SchemaGrammar.GetS4SGrammar(Constants.SCHEMA_VERSION_1_0);
                    // anyURI
                    fExtraDVs[DT_ANYURI] = (XSSimpleType)grammar.GetGlobalTypeDecl(SchemaSymbols.ATTVAL_ANYURI);
                    // ID
                    fExtraDVs[DT_ID] = (XSSimpleType)grammar.GetGlobalTypeDecl(SchemaSymbols.ATTVAL_ID);
                    // QName
                    fExtraDVs[DT_QNAME] = (XSSimpleType)grammar.GetGlobalTypeDecl(SchemaSymbols.ATTVAL_QNAME);
                    // string
                    fExtraDVs[DT_STRING] = (XSSimpleType)grammar.GetGlobalTypeDecl(SchemaSymbols.ATTVAL_STRING);
                    // token
                    fExtraDVs[DT_TOKEN] = (XSSimpleType)grammar.GetGlobalTypeDecl(SchemaSymbols.ATTVAL_TOKEN);
                    // NCName
                    fExtraDVs[DT_NCNAME] = (XSSimpleType)grammar.GetGlobalTypeDecl(SchemaSymbols.ATTVAL_NCNAME);
                    // xpath = a subset of XPath expression
                    fExtraDVs[DT_XPATH] = fExtraDVs[DT_STRING];
                    // xpath = a subset of XPath expression
                    fExtraDVs[DT_XPATH] = fExtraDVs[DT_STRING];
                    // language
                    fExtraDVs[DT_LANGUAGE] = (XSSimpleType)grammar.GetGlobalTypeDecl(SchemaSymbols.ATTVAL_LANGUAGE);
                }

            // PORT: Java static initializer 2 of 2 (C# allows one static constructor).
            {
                    // step 2: all possible attributes for all elements
                    int attCount = 0;
                    int ATT_ABSTRACT_D           = attCount++;
                    int ATT_ATTRIBUTE_FD_D       = attCount++;
                    int ATT_BASE_R               = attCount++;
                    int ATT_BASE_N               = attCount++;
                    int ATT_BLOCK_N              = attCount++;
                    int ATT_BLOCK1_N             = attCount++;
                    int ATT_BLOCK_D_D            = attCount++;
                    int ATT_DEFAULT_N            = attCount++;
                    int ATT_ELEMENT_FD_D         = attCount++;
                    int ATT_FINAL_N              = attCount++;
                    int ATT_FINAL1_N             = attCount++;
                    int ATT_FINAL_D_D            = attCount++;
                    int ATT_FIXED_N              = attCount++;
                    int ATT_FIXED_D              = attCount++;
                    int ATT_FORM_N               = attCount++;
                    int ATT_ID_N                 = attCount++;
                    int ATT_ITEMTYPE_N           = attCount++;
                    int ATT_MAXOCCURS_D          = attCount++;
                    int ATT_MAXOCCURS1_D         = attCount++;
                    int ATT_MEMBER_T_N           = attCount++;
                    int ATT_MINOCCURS_D          = attCount++;
                    int ATT_MINOCCURS1_D         = attCount++;
                    int ATT_MIXED_D              = attCount++;
                    int ATT_MIXED_N              = attCount++;
                    int ATT_NAME_R               = attCount++;
                    int ATT_NAMESPACE_D          = attCount++;
                    int ATT_NAMESPACE_N          = attCount++;
                    int ATT_NILLABLE_D           = attCount++;
                    int ATT_PROCESS_C_D          = attCount++;
                    int ATT_PUBLIC_R             = attCount++;
                    int ATT_REF_R                = attCount++;
                    int ATT_REFER_R              = attCount++;
                    int ATT_SCHEMA_L_R           = attCount++;
                    int ATT_SCHEMA_L_N           = attCount++;
                    int ATT_SOURCE_N             = attCount++;
                    int ATT_SUBSTITUTION_G_N     = attCount++;
                    int ATT_SYSTEM_N             = attCount++;
                    int ATT_TARGET_N_N           = attCount++;
                    int ATT_TYPE_N               = attCount++;
                    int ATT_USE_D                = attCount++;
                    int ATT_VALUE_NNI_N          = attCount++;
                    int ATT_VALUE_PI_N           = attCount++;
                    int ATT_VALUE_STR_N          = attCount++;
                    int ATT_VALUE_WS_N           = attCount++;
                    int ATT_VERSION_N            = attCount++;
                    int ATT_XML_LANG             = attCount++;
                    int ATT_XPATH_R              = attCount++;
                    int ATT_XPATH1_R             = attCount++;
                    int ATT_VALUE_INT            = attCount++;

                    // XML Schema 1.1 attributes
                    int ATT_APPLIESTO_EMPTY_D    = attCount++;
                    int ATT_DEFAULT_ATTRIBUTES_N = attCount++;
                    int ATT_DEFAULT_ATTR_APPLY_D = attCount++;
                    int ATT_DEFAULT_XPATH_NS_N   = attCount++;
                    int ATT_MODE_D               = attCount++;
                    int ATT_MODE1_D              = attCount++;
                    int ATT_NAMESPACE1_N         = attCount++;
                    int ATT_NOTNAMESPACE_N       = attCount++;
                    int ATT_NOTQNAME_N           = attCount++;
                    int ATT_TEST_XPATH_R         = attCount++;
                    int ATT_INHERITABLE_N        = attCount++;
                    int ATT_VALUE_ET_N           = attCount++;

                    // step 3: store all these attributes in an array
                    OneAttr[] allAttrs = new OneAttr[attCount];
                    allAttrs[ATT_ABSTRACT_D]           = new OneAttr(SchemaSymbols.ATT_ABSTRACT,
                                                                    DT_BOOLEAN,
                                                                    ATTIDX_ABSTRACT,
                                                                    false);
                    allAttrs[ATT_ATTRIBUTE_FD_D]       = new OneAttr(SchemaSymbols.ATT_ATTRIBUTEFORMDEFAULT,
                                                                    DT_FORM,
                                                                    ATTIDX_AFORMDEFAULT,
                                                                    INT_UNQUALIFIED);
                    allAttrs[ATT_BASE_R]               = new OneAttr(SchemaSymbols.ATT_BASE,
                                                                    DT_QNAME,
                                                                    ATTIDX_BASE,
                                                                    null);
                    allAttrs[ATT_BASE_N]               = new OneAttr(SchemaSymbols.ATT_BASE,
                                                                    DT_QNAME,
                                                                    ATTIDX_BASE,
                                                                    null);
                    allAttrs[ATT_BLOCK_N]              = new OneAttr(SchemaSymbols.ATT_BLOCK,
                                                                    DT_BLOCK,
                                                                    ATTIDX_BLOCK,
                                                                    null);
                    allAttrs[ATT_BLOCK1_N]             = new OneAttr(SchemaSymbols.ATT_BLOCK,
                                                                    DT_BLOCK1,
                                                                    ATTIDX_BLOCK,
                                                                    null);
                    allAttrs[ATT_BLOCK_D_D]            = new OneAttr(SchemaSymbols.ATT_BLOCKDEFAULT,
                                                                    DT_BLOCK,
                                                                    ATTIDX_BLOCKDEFAULT,
                                                                    INT_EMPTY_SET);
                    allAttrs[ATT_DEFAULT_N]            = new OneAttr(SchemaSymbols.ATT_DEFAULT,
                                                                    DT_STRING,
                                                                    ATTIDX_DEFAULT,
                                                                    null);
                    allAttrs[ATT_ELEMENT_FD_D]         = new OneAttr(SchemaSymbols.ATT_ELEMENTFORMDEFAULT,
                                                                    DT_FORM,
                                                                    ATTIDX_EFORMDEFAULT,
                                                                    INT_UNQUALIFIED);
                    allAttrs[ATT_FINAL_N]              = new OneAttr(SchemaSymbols.ATT_FINAL,
                                                                    DT_FINAL,
                                                                    ATTIDX_FINAL,
                                                                    null);
                    allAttrs[ATT_FINAL1_N]             = new OneAttr(SchemaSymbols.ATT_FINAL,
                                                                    DT_FINAL1,
                                                                    ATTIDX_FINAL,
                                                                    null);
                    allAttrs[ATT_FINAL_D_D]            = new OneAttr(SchemaSymbols.ATT_FINALDEFAULT,
                                                                    DT_FINAL2,
                                                                    ATTIDX_FINALDEFAULT,
                                                                    INT_EMPTY_SET);
                    allAttrs[ATT_FIXED_N]              = new OneAttr(SchemaSymbols.ATT_FIXED,
                                                                    DT_STRING,
                                                                    ATTIDX_FIXED,
                                                                    null);
                    allAttrs[ATT_FIXED_D]              = new OneAttr(SchemaSymbols.ATT_FIXED,
                                                                    DT_BOOLEAN,
                                                                    ATTIDX_FIXED,
                                                                    false);
                    allAttrs[ATT_FORM_N]               = new OneAttr(SchemaSymbols.ATT_FORM,
                                                                    DT_FORM,
                                                                    ATTIDX_FORM,
                                                                    null);
                    allAttrs[ATT_ID_N]                 = new OneAttr(SchemaSymbols.ATT_ID,
                                                                    DT_ID,
                                                                    ATTIDX_ID,
                                                                    null);
                    allAttrs[ATT_ITEMTYPE_N]           = new OneAttr(SchemaSymbols.ATT_ITEMTYPE,
                                                                    DT_QNAME,
                                                                    ATTIDX_ITEMTYPE,
                                                                    null);
                    allAttrs[ATT_MAXOCCURS_D]          = new OneAttr(SchemaSymbols.ATT_MAXOCCURS,
                                                                    DT_MAXOCCURS,
                                                                    ATTIDX_MAXOCCURS,
                                                                    fXIntPool.GetXInt(1));
                    allAttrs[ATT_MAXOCCURS1_D]         = new OneAttr(SchemaSymbols.ATT_MAXOCCURS,
                                                                    DT_MAXOCCURS1,
                                                                    ATTIDX_MAXOCCURS,
                                                                    fXIntPool.GetXInt(1));
                    allAttrs[ATT_MEMBER_T_N]           = new OneAttr(SchemaSymbols.ATT_MEMBERTYPES,
                                                                    DT_MEMBERTYPES,
                                                                    ATTIDX_MEMBERTYPES,
                                                                    null);
                    allAttrs[ATT_MINOCCURS_D]          = new OneAttr(SchemaSymbols.ATT_MINOCCURS,
                                                                    DT_NONNEGINT,
                                                                    ATTIDX_MINOCCURS,
                                                                    fXIntPool.GetXInt(1));
                    allAttrs[ATT_MINOCCURS1_D]         = new OneAttr(SchemaSymbols.ATT_MINOCCURS,
                                                                    DT_MINOCCURS1,
                                                                    ATTIDX_MINOCCURS,
                                                                    fXIntPool.GetXInt(1));
                    allAttrs[ATT_MIXED_D]              = new OneAttr(SchemaSymbols.ATT_MIXED,
                                                                    DT_BOOLEAN,
                                                                    ATTIDX_MIXED,
                                                                    false);
                    allAttrs[ATT_MIXED_N]              = new OneAttr(SchemaSymbols.ATT_MIXED,
                                                                    DT_BOOLEAN,
                                                                    ATTIDX_MIXED,
                                                                    null);
                    allAttrs[ATT_NAME_R]               = new OneAttr(SchemaSymbols.ATT_NAME,
                                                                    DT_NCNAME,
                                                                    ATTIDX_NAME,
                                                                    null);
                    allAttrs[ATT_NAMESPACE_D]          = new OneAttr(SchemaSymbols.ATT_NAMESPACE,
                                                                    DT_NAMESPACE,
                                                                    ATTIDX_NAMESPACE,
                                                                    INT_ANY_ANY);
                    allAttrs[ATT_NAMESPACE_N]          = new OneAttr(SchemaSymbols.ATT_NAMESPACE,
                                                                    DT_ANYURI,
                                                                    ATTIDX_NAMESPACE,
                                                                    null);
                    allAttrs[ATT_NILLABLE_D]           = new OneAttr(SchemaSymbols.ATT_NILLABLE,
                                                                    DT_BOOLEAN,
                                                                    ATTIDX_NILLABLE,
                                                                    false);
                    allAttrs[ATT_PROCESS_C_D]          = new OneAttr(SchemaSymbols.ATT_PROCESSCONTENTS,
                                                                    DT_PROCESSCONTENTS,
                                                                    ATTIDX_PROCESSCONTENTS,
                                                                    INT_ANY_STRICT);
                    allAttrs[ATT_PUBLIC_R]             = new OneAttr(SchemaSymbols.ATT_PUBLIC,
                                                                    DT_TOKEN,
                                                                    ATTIDX_PUBLIC,
                                                                    null);
                    allAttrs[ATT_REF_R]                = new OneAttr(SchemaSymbols.ATT_REF,
                                                                    DT_QNAME,
                                                                    ATTIDX_REF,
                                                                    null);
                    allAttrs[ATT_REFER_R]              = new OneAttr(SchemaSymbols.ATT_REFER,
                                                                    DT_QNAME,
                                                                    ATTIDX_REFER,
                                                                    null);
                    allAttrs[ATT_SCHEMA_L_R]           = new OneAttr(SchemaSymbols.ATT_SCHEMALOCATION,
                                                                    DT_ANYURI,
                                                                    ATTIDX_SCHEMALOCATION,
                                                                    null);
                    allAttrs[ATT_SCHEMA_L_N]           = new OneAttr(SchemaSymbols.ATT_SCHEMALOCATION,
                                                                    DT_ANYURI,
                                                                    ATTIDX_SCHEMALOCATION,
                                                                    null);
                    allAttrs[ATT_SOURCE_N]             = new OneAttr(SchemaSymbols.ATT_SOURCE,
                                                                    DT_ANYURI,
                                                                    ATTIDX_SOURCE,
                                                                    null);
                    allAttrs[ATT_SUBSTITUTION_G_N]     = new OneAttr(SchemaSymbols.ATT_SUBSTITUTIONGROUP,
                                                                    DT_QNAME,
                                                                    ATTIDX_SUBSGROUP,
                                                                    null);
                    allAttrs[ATT_SYSTEM_N]             = new OneAttr(SchemaSymbols.ATT_SYSTEM,
                                                                    DT_ANYURI,
                                                                    ATTIDX_SYSTEM,
                                                                    null);
                    allAttrs[ATT_TARGET_N_N]           = new OneAttr(SchemaSymbols.ATT_TARGETNAMESPACE,
                                                                    DT_ANYURI,
                                                                    ATTIDX_TARGETNAMESPACE,
                                                                    null);
                    allAttrs[ATT_TYPE_N]               = new OneAttr(SchemaSymbols.ATT_TYPE,
                                                                    DT_QNAME,
                                                                    ATTIDX_TYPE,
                                                                    null);
                    allAttrs[ATT_USE_D]                = new OneAttr(SchemaSymbols.ATT_USE,
                                                                    DT_USE,
                                                                    ATTIDX_USE,
                                                                    INT_USE_OPTIONAL);
                    allAttrs[ATT_VALUE_NNI_N]          = new OneAttr(SchemaSymbols.ATT_VALUE,
                                                                    DT_NONNEGINT,
                                                                    ATTIDX_VALUE,
                                                                    null);
                    allAttrs[ATT_VALUE_PI_N]           = new OneAttr(SchemaSymbols.ATT_VALUE,
                                                                    DT_POSINT,
                                                                    ATTIDX_VALUE,
                                                                    null);
                    allAttrs[ATT_VALUE_STR_N]          = new OneAttr(SchemaSymbols.ATT_VALUE,
                                                                    DT_STRING,
                                                                    ATTIDX_VALUE,
                                                                    null);
                    allAttrs[ATT_VALUE_WS_N]           = new OneAttr(SchemaSymbols.ATT_VALUE,
                                                                    DT_WHITESPACE,
                                                                    ATTIDX_VALUE,
                                                                    null);
                    allAttrs[ATT_VERSION_N]            = new OneAttr(SchemaSymbols.ATT_VERSION,
                                                                    DT_TOKEN,
                                                                    ATTIDX_VERSION,
                                                                    null);
                    allAttrs[ATT_XML_LANG]             = new OneAttr(SchemaSymbols.ATT_XML_LANG,
                                                                    DT_LANGUAGE,
                                                                    ATTIDX_XML_LANG,
                                                                    null);
                    allAttrs[ATT_XPATH_R]              = new OneAttr(SchemaSymbols.ATT_XPATH,
                                                                    DT_XPATH,
                                                                    ATTIDX_XPATH,
                                                                    null);
                    allAttrs[ATT_XPATH1_R]             = new OneAttr(SchemaSymbols.ATT_XPATH,
                                                                    DT_XPATH1,
                                                                    ATTIDX_XPATH,
                                                                    null);
                    allAttrs[ATT_VALUE_INT]            = new OneAttr(SchemaSymbols.ATT_VALUE,
                                                                    DT_INT,
                                                                    ATTIDX_VALUE,
                                                                    null);

                    // XML Schema 1.1
                    allAttrs[ATT_APPLIESTO_EMPTY_D]    = new OneAttr(SchemaSymbols.ATT_APPLIESTOEMPTY,
                                                                    DT_BOOLEAN,
                                                                    ATTIDX_APPLIESTOEMPTY,
                                                                    false);
                    allAttrs[ATT_DEFAULT_ATTRIBUTES_N] = new OneAttr(SchemaSymbols.ATT_DEFAULTATTRIBUTES,
                                                                    DT_QNAME,
                                                                    ATTIDX_DEFAULTATTRIBUTES,
                                                                    null);
                    allAttrs[ATT_DEFAULT_ATTR_APPLY_D] = new OneAttr(SchemaSymbols.ATT_DEFAULTATTRIBUTESAPPLY,
                                                                    DT_BOOLEAN,
                                                                    ATTIDX_DEFAULTATTRAPPLY,
                                                                    true);
                    allAttrs[ATT_DEFAULT_XPATH_NS_N]   = new OneAttr(SchemaSymbols.ATT_XPATH_DEFAULT_NS,
                                                                    DT_XPATH_DEFAULT_NS,
                                                                    ATTIDX_XPATHDEFAULTNS,
                                                                    null);
                    allAttrs[ATT_MODE_D]               = new OneAttr(SchemaSymbols.ATT_MODE,
                                                                    DT_MODE,
                                                                    ATTIDX_MODE,
                                                                    INT_MODE_INTERLEAVE);
                    allAttrs[ATT_MODE1_D]              = new OneAttr(SchemaSymbols.ATT_MODE,
                                                                    DT_MODE1,
                                                                    ATTIDX_MODE,
                                                                    INT_MODE_INTERLEAVE);
                    allAttrs[ATT_NAMESPACE1_N]         = new OneAttr(SchemaSymbols.ATT_NAMESPACE,
                                                                    DT_NAMESPACE,
                                                                    ATTIDX_NAMESPACE,
                                                                    null);
                    allAttrs[ATT_NOTNAMESPACE_N]       = new OneAttr(SchemaSymbols.ATT_NAMESPACE,
                                                                    DT_NOTNAMESPACE,
                                                                    ATTIDX_NOTNAMESPACE,
                                                                    null);
                    allAttrs[ATT_NOTQNAME_N]           = new OneAttr(SchemaSymbols.ATT_NOTQNAME,
                                                                    DT_NOTQNAME,
                                                                    ATTIDX_NOTQNAME,
                                                                    null);
                    allAttrs[ATT_TEST_XPATH_R]         = new OneAttr(SchemaSymbols.ATT_TEST,
                                                                    DT_XPATH1,
                                                                    ATTIDX_XPATH,
                                                                    null);
                    allAttrs[ATT_INHERITABLE_N]        = new OneAttr(SchemaSymbols.ATT_INHERITABLE,
                                                                    DT_BOOLEAN,
                                                                    ATTIDX_INHERITABLE,
                                                                    false);
                    allAttrs[ATT_VALUE_ET_N]           = new OneAttr(SchemaSymbols.ATT_VALUE,
                                                                    DT_EXPLICITTIMEZONE,
                                                                    ATTIDX_VALUE,
                                                                    null);

                    // step 4: for each element, make a list of possible attributes
                    Container attrList;

                    // for element "attribute" - global
                    attrList = Container.GetContainer(5);
                    // default = string
                    attrList.Put(SchemaSymbols.ATT_DEFAULT, allAttrs[ATT_DEFAULT_N]);
                    // fixed = string
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    // type = QName
                    attrList.Put(SchemaSymbols.ATT_TYPE, allAttrs[ATT_TYPE_N]);
                    fEleAttrsMapG[SchemaSymbols.ELT_ATTRIBUTE] = attrList;
                    // XML Schema 1.1
                    attrList = Container.GetContainer(6);
                    // default = string
                    attrList.Put(SchemaSymbols.ATT_DEFAULT, allAttrs[ATT_DEFAULT_N]);
                    // fixed = string
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    // type = QName
                    attrList.Put(SchemaSymbols.ATT_TYPE, allAttrs[ATT_TYPE_N]);
                    // inheritable = boolean
                    attrList.Put(SchemaSymbols.ATT_INHERITABLE, allAttrs[ATT_INHERITABLE_N]);
                    fEleAttrs11MapG[SchemaSymbols.ELT_ATTRIBUTE] = attrList;

                    // for element "attribute" - local name
                    attrList = Container.GetContainer(7);
                    // default = string
                    attrList.Put(SchemaSymbols.ATT_DEFAULT, allAttrs[ATT_DEFAULT_N]);
                    // fixed = string
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_N]);
                    // form = (qualified | unqualified)
                    attrList.Put(SchemaSymbols.ATT_FORM, allAttrs[ATT_FORM_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    // type = QName
                    attrList.Put(SchemaSymbols.ATT_TYPE, allAttrs[ATT_TYPE_N]);
                    // use = (optional | prohibited | required) : optional
                    attrList.Put(SchemaSymbols.ATT_USE, allAttrs[ATT_USE_D]);
                    fEleAttrsMapL[ATTRIBUTE_N] = attrList;

                    // for element "attribute" - local ref
                    attrList = Container.GetContainer(5);
                    // default = string
                    attrList.Put(SchemaSymbols.ATT_DEFAULT, allAttrs[ATT_DEFAULT_N]);
                    // fixed = string
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // ref = QName
                    attrList.Put(SchemaSymbols.ATT_REF, allAttrs[ATT_REF_R]);
                    // use = (optional | prohibited | required) : optional
                    attrList.Put(SchemaSymbols.ATT_USE, allAttrs[ATT_USE_D]);
                    fEleAttrsMapL[ATTRIBUTE_R] = attrList;
                    // XML Schema 1.1
                    attrList = Container.GetContainer(6);
                    // default = string
                    attrList.Put(SchemaSymbols.ATT_DEFAULT, allAttrs[ATT_DEFAULT_N]);
                    // fixed = string
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // ref = QName
                    attrList.Put(SchemaSymbols.ATT_REF, allAttrs[ATT_REF_R]);
                    // use = (optional | prohibited | required) : optional
                    attrList.Put(SchemaSymbols.ATT_USE, allAttrs[ATT_USE_D]);
                    // inheritable = boolean
                    attrList.Put(SchemaSymbols.ATT_INHERITABLE, allAttrs[ATT_INHERITABLE_N]);
                    fEleAttrs11MapL[ATTRIBUTE_R] = attrList;

                    // for element "element" - global
                    attrList = Container.GetContainer(10);
                    // abstract = boolean : false
                    attrList.Put(SchemaSymbols.ATT_ABSTRACT, allAttrs[ATT_ABSTRACT_D]);
                    // block = (#all | List of (extension | restriction | substitution))
                    attrList.Put(SchemaSymbols.ATT_BLOCK, allAttrs[ATT_BLOCK_N]);
                    // default = string
                    attrList.Put(SchemaSymbols.ATT_DEFAULT, allAttrs[ATT_DEFAULT_N]);
                    // final = (#all | List of (extension | restriction))
                    attrList.Put(SchemaSymbols.ATT_FINAL, allAttrs[ATT_FINAL_N]);
                    // fixed = string
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    // nillable = boolean : false
                    attrList.Put(SchemaSymbols.ATT_NILLABLE, allAttrs[ATT_NILLABLE_D]);
                    // substitutionGroup = QName
                    attrList.Put(SchemaSymbols.ATT_SUBSTITUTIONGROUP, allAttrs[ATT_SUBSTITUTION_G_N]);
                    // type = QName
                    attrList.Put(SchemaSymbols.ATT_TYPE, allAttrs[ATT_TYPE_N]);
                    fEleAttrsMapG[SchemaSymbols.ELT_ELEMENT] = attrList;
                    // REVISIT: XML Schema 1.1 - different list?
                    fEleAttrs11MapG[SchemaSymbols.ELT_ELEMENT] = attrList;

                    // for element "element" - local name
                    attrList = Container.GetContainer(10);
                    // block = (#all | List of (extension | restriction | substitution))
                    attrList.Put(SchemaSymbols.ATT_BLOCK, allAttrs[ATT_BLOCK_N]);
                    // default = string
                    attrList.Put(SchemaSymbols.ATT_DEFAULT, allAttrs[ATT_DEFAULT_N]);
                    // fixed = string
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_N]);
                    // form = (qualified | unqualified)
                    attrList.Put(SchemaSymbols.ATT_FORM, allAttrs[ATT_FORM_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // maxOccurs = (nonNegativeInteger | unbounded)  : 1
                    attrList.Put(SchemaSymbols.ATT_MAXOCCURS, allAttrs[ATT_MAXOCCURS_D]);
                    // minOccurs = nonNegativeInteger : 1
                    attrList.Put(SchemaSymbols.ATT_MINOCCURS, allAttrs[ATT_MINOCCURS_D]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    // nillable = boolean : false
                    attrList.Put(SchemaSymbols.ATT_NILLABLE, allAttrs[ATT_NILLABLE_D]);
                    // type = QName
                    attrList.Put(SchemaSymbols.ATT_TYPE, allAttrs[ATT_TYPE_N]);
                    fEleAttrsMapL[ELEMENT_N] = attrList;

                    // for element "element" - local ref
                    attrList = Container.GetContainer(4);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // maxOccurs = (nonNegativeInteger | unbounded)  : 1
                    attrList.Put(SchemaSymbols.ATT_MAXOCCURS, allAttrs[ATT_MAXOCCURS_D]);
                    // minOccurs = nonNegativeInteger : 1
                    attrList.Put(SchemaSymbols.ATT_MINOCCURS, allAttrs[ATT_MINOCCURS_D]);
                    // ref = QName
                    attrList.Put(SchemaSymbols.ATT_REF, allAttrs[ATT_REF_R]);
                    fEleAttrsMapL[ELEMENT_R] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[ELEMENT_R] = attrList;

                    // for element "complexType" - global
                    attrList = Container.GetContainer(6);
                    // abstract = boolean : false
                    attrList.Put(SchemaSymbols.ATT_ABSTRACT, allAttrs[ATT_ABSTRACT_D]);
                    // block = (#all | List of (extension | restriction))
                    attrList.Put(SchemaSymbols.ATT_BLOCK, allAttrs[ATT_BLOCK1_N]);
                    // final = (#all | List of (extension | restriction))
                    attrList.Put(SchemaSymbols.ATT_FINAL, allAttrs[ATT_FINAL_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // mixed = boolean : false
                    attrList.Put(SchemaSymbols.ATT_MIXED, allAttrs[ATT_MIXED_D]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    fEleAttrsMapG[SchemaSymbols.ELT_COMPLEXTYPE] = attrList;

                    // for element "notation" - global
                    attrList = Container.GetContainer(4);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    // public = A public identifier, per ISO 8879
                    attrList.Put(SchemaSymbols.ATT_PUBLIC, allAttrs[ATT_PUBLIC_R]);
                    // system = anyURI
                    attrList.Put(SchemaSymbols.ATT_SYSTEM, allAttrs[ATT_SYSTEM_N]);
                    fEleAttrsMapG[SchemaSymbols.ELT_NOTATION] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapG[SchemaSymbols.ELT_NOTATION] = attrList;

                    // for element "complexType" - local
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // mixed = boolean : false
                    attrList.Put(SchemaSymbols.ATT_MIXED, allAttrs[ATT_MIXED_D]);
                    fEleAttrsMapL[SchemaSymbols.ELT_COMPLEXTYPE] = attrList;

                    // for element "simpleContent" - local
                    attrList = Container.GetContainer(1);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    fEleAttrsMapL[SchemaSymbols.ELT_SIMPLECONTENT] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_SIMPLECONTENT] = attrList;

                    // for element "restriction" - local
                    attrList = Container.GetContainer(2);
                    // base = QName
                    attrList.Put(SchemaSymbols.ATT_BASE, allAttrs[ATT_BASE_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    fEleAttrsMapL[SchemaSymbols.ELT_RESTRICTION] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_RESTRICTION] = attrList;

                    // for element "extension" - local
                    attrList = Container.GetContainer(2);
                    // base = QName
                    attrList.Put(SchemaSymbols.ATT_BASE, allAttrs[ATT_BASE_R]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    fEleAttrsMapL[SchemaSymbols.ELT_EXTENSION] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_EXTENSION] = attrList;

                    // for element "attributeGroup" - local ref
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // ref = QName
                    attrList.Put(SchemaSymbols.ATT_REF, allAttrs[ATT_REF_R]);
                    fEleAttrsMapL[SchemaSymbols.ELT_ATTRIBUTEGROUP] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_ATTRIBUTEGROUP] = attrList;

                    // for element "anyAttribute" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // namespace = ((##any | ##other) | List of (anyURI | (##targetNamespace | ##local)) )  : ##any
                    attrList.Put(SchemaSymbols.ATT_NAMESPACE, allAttrs[ATT_NAMESPACE_D]);
                    // processContents = (lax | skip | strict) : strict
                    attrList.Put(SchemaSymbols.ATT_PROCESSCONTENTS, allAttrs[ATT_PROCESS_C_D]);
                    fEleAttrsMapL[SchemaSymbols.ELT_ANYATTRIBUTE] = attrList;

                    // for element "complexContent" - local
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // mixed = boolean
                    attrList.Put(SchemaSymbols.ATT_MIXED, allAttrs[ATT_MIXED_N]);
                    fEleAttrsMapL[SchemaSymbols.ELT_COMPLEXCONTENT] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_COMPLEXCONTENT] = attrList;

                    // for element "attributeGroup" - global
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    fEleAttrsMapG[SchemaSymbols.ELT_ATTRIBUTEGROUP] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapG[SchemaSymbols.ELT_ATTRIBUTEGROUP] = attrList;

                    // for element "group" - global
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    fEleAttrsMapG[SchemaSymbols.ELT_GROUP] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapG[SchemaSymbols.ELT_GROUP] = attrList;

                    // for element "group" - local ref
                    attrList = Container.GetContainer(4);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // maxOccurs = (nonNegativeInteger | unbounded)  : 1
                    attrList.Put(SchemaSymbols.ATT_MAXOCCURS, allAttrs[ATT_MAXOCCURS_D]);
                    // minOccurs = nonNegativeInteger : 1
                    attrList.Put(SchemaSymbols.ATT_MINOCCURS, allAttrs[ATT_MINOCCURS_D]);
                    // ref = QName
                    attrList.Put(SchemaSymbols.ATT_REF, allAttrs[ATT_REF_R]);
                    fEleAttrsMapL[SchemaSymbols.ELT_GROUP] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_GROUP] = attrList;

                    // for element "all" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // maxOccurs = 1 : 1
                    attrList.Put(SchemaSymbols.ATT_MAXOCCURS, allAttrs[ATT_MAXOCCURS1_D]);
                    // minOccurs = (0 | 1) : 1
                    attrList.Put(SchemaSymbols.ATT_MINOCCURS, allAttrs[ATT_MINOCCURS1_D]);
                    fEleAttrsMapL[SchemaSymbols.ELT_ALL] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_ALL] = attrList;

                    // for element "choice" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // maxOccurs = (nonNegativeInteger | unbounded)  : 1
                    attrList.Put(SchemaSymbols.ATT_MAXOCCURS, allAttrs[ATT_MAXOCCURS_D]);
                    // minOccurs = nonNegativeInteger : 1
                    attrList.Put(SchemaSymbols.ATT_MINOCCURS, allAttrs[ATT_MINOCCURS_D]);
                    fEleAttrsMapL[SchemaSymbols.ELT_CHOICE] = attrList;
                    // for element "sequence" - local
                    fEleAttrsMapL[SchemaSymbols.ELT_SEQUENCE] = attrList;
                    // XML Schema 1.1 - same list
                    // for element "choice" - local
                    fEleAttrs11MapL[SchemaSymbols.ELT_CHOICE] = attrList;
                    // for element "sequence" - local
                    fEleAttrs11MapL[SchemaSymbols.ELT_SEQUENCE] = attrList;

                    // for element "any" - local
                    attrList = Container.GetContainer(5);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // maxOccurs = (nonNegativeInteger | unbounded)  : 1
                    attrList.Put(SchemaSymbols.ATT_MAXOCCURS, allAttrs[ATT_MAXOCCURS_D]);
                    // minOccurs = nonNegativeInteger : 1
                    attrList.Put(SchemaSymbols.ATT_MINOCCURS, allAttrs[ATT_MINOCCURS_D]);
                    // namespace = ((##any | ##other) | List of (anyURI | (##targetNamespace | ##local)) )  : ##any
                    attrList.Put(SchemaSymbols.ATT_NAMESPACE, allAttrs[ATT_NAMESPACE_D]);
                    // processContents = (lax | skip | strict) : strict
                    attrList.Put(SchemaSymbols.ATT_PROCESSCONTENTS, allAttrs[ATT_PROCESS_C_D]);
                    fEleAttrsMapL[SchemaSymbols.ELT_ANY] = attrList;

                    // for element "unique" with the name attribute - local
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    fEleAttrsMapL[SchemaSymbols.ELT_UNIQUE] = attrList;
                    // for element "key" - local
                    fEleAttrsMapL[SchemaSymbols.ELT_KEY] = attrList;
                    // XML Schema 1.1 - same list
                    // for element "unique" - local
                    fEleAttrs11MapL[SchemaSymbols.ELT_UNIQUE] = attrList;
                    // for element "key" - local
                    fEleAttrs11MapL[SchemaSymbols.ELT_KEY] = attrList;

                    // for element "unique", "key", "keyref" with the ref attribute
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // ref = QName
                    attrList.Put(SchemaSymbols.ATT_REF, allAttrs[ATT_REF_R]);
                    fEleAttrs11MapL[UNIQUE_R] = attrList;
                    // for element "key" with the ref attribute - same list
                    fEleAttrs11MapL[KEY_R] = attrList;
                    // for element "keyref" with the ref attribute - same list
                    fEleAttrs11MapL[KEYREF_R] = attrList;

                    // for element "keyref" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    // refer = QName
                    attrList.Put(SchemaSymbols.ATT_REFER, allAttrs[ATT_REFER_R]);
                    fEleAttrsMapL[SchemaSymbols.ELT_KEYREF] = attrList;
                    // XML Schema 1.1
                    fEleAttrs11MapL[SchemaSymbols.ELT_KEYREF] = attrList;

                    // for element "unique" with the ref attribute
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // ref = QName
                    attrList.Put(SchemaSymbols.ATT_REF, allAttrs[ATT_REF_R]);
                    fEleAttrs11MapL[UNIQUE_R] = attrList;
                    // for element "key" with the ref attribute - same list
                    fEleAttrs11MapL[KEY_R] = attrList;
                    // for element "keyref" with the ref attribute - same list
                    fEleAttrs11MapL[KEYREF_R] = attrList;

                    // for element "selector" - local
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // xpath = a subset of XPath expression
                    attrList.Put(SchemaSymbols.ATT_XPATH, allAttrs[ATT_XPATH_R]);
                    fEleAttrsMapL[SchemaSymbols.ELT_SELECTOR] = attrList;

                    // for element "field" - local
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // xpath = a subset of XPath expression
                    attrList.Put(SchemaSymbols.ATT_XPATH, allAttrs[ATT_XPATH1_R]);
                    fEleAttrsMapL[SchemaSymbols.ELT_FIELD] = attrList;

                    // for element "annotation" - global
                    attrList = Container.GetContainer(1);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    fEleAttrsMapG[SchemaSymbols.ELT_ANNOTATION] = attrList;
                    // for element "annotation" - local
                    fEleAttrsMapL[SchemaSymbols.ELT_ANNOTATION] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapG[SchemaSymbols.ELT_ANNOTATION] = attrList;
                    fEleAttrs11MapL[SchemaSymbols.ELT_ANNOTATION] = attrList;

                    // for element "appinfo" - local
                    attrList = Container.GetContainer(1);
                    // source = anyURI
                    attrList.Put(SchemaSymbols.ATT_SOURCE, allAttrs[ATT_SOURCE_N]);
                    fEleAttrsMapG[SchemaSymbols.ELT_APPINFO] = attrList;
                    fEleAttrsMapL[SchemaSymbols.ELT_APPINFO] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapG[SchemaSymbols.ELT_APPINFO] = attrList;
                    fEleAttrs11MapL[SchemaSymbols.ELT_APPINFO] = attrList;

                    // for element "documentation" - local
                    attrList = Container.GetContainer(2);
                    // source = anyURI
                    attrList.Put(SchemaSymbols.ATT_SOURCE, allAttrs[ATT_SOURCE_N]);
                    // xml:lang = language
                    attrList.Put(SchemaSymbols.ATT_XML_LANG, allAttrs[ATT_XML_LANG]);
                    fEleAttrsMapG[SchemaSymbols.ELT_DOCUMENTATION] = attrList;
                    fEleAttrsMapL[SchemaSymbols.ELT_DOCUMENTATION] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapG[SchemaSymbols.ELT_DOCUMENTATION] = attrList;
                    fEleAttrs11MapL[SchemaSymbols.ELT_DOCUMENTATION] = attrList;

                    // for element "simpleType" - global
                    attrList = Container.GetContainer(3);
                    // final = (#all | List of (list | union | restriction | extension))
                    attrList.Put(SchemaSymbols.ATT_FINAL, allAttrs[ATT_FINAL1_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    fEleAttrsMapG[SchemaSymbols.ELT_SIMPLETYPE] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapG[SchemaSymbols.ELT_SIMPLETYPE] = attrList;

                    // for element "simpleType" - local
                    attrList = Container.GetContainer(2);
                    // final = (#all | List of (list | union | restriction))
                    attrList.Put(SchemaSymbols.ATT_FINAL, allAttrs[ATT_FINAL1_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    fEleAttrsMapL[SchemaSymbols.ELT_SIMPLETYPE] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_SIMPLETYPE] = attrList;

                    // for element "restriction" - local
                    // already registered for complexType

                    // for element "list" - local
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // itemType = QName
                    attrList.Put(SchemaSymbols.ATT_ITEMTYPE, allAttrs[ATT_ITEMTYPE_N]);
                    fEleAttrsMapL[SchemaSymbols.ELT_LIST] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_LIST] = attrList;

                    // for element "union" - local
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // memberTypes = List of QName
                    attrList.Put(SchemaSymbols.ATT_MEMBERTYPES, allAttrs[ATT_MEMBER_T_N]);
                    fEleAttrsMapL[SchemaSymbols.ELT_UNION] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_UNION] = attrList;

                    // for element "schema" - global
                    attrList = Container.GetContainer(8);
                    // attributeFormDefault = (qualified | unqualified) : unqualified
                    attrList.Put(SchemaSymbols.ATT_ATTRIBUTEFORMDEFAULT, allAttrs[ATT_ATTRIBUTE_FD_D]);
                    // blockDefault = (#all | List of (extension | restriction | substitution))  : ''
                    attrList.Put(SchemaSymbols.ATT_BLOCKDEFAULT, allAttrs[ATT_BLOCK_D_D]);
                    // elementFormDefault = (qualified | unqualified) : unqualified
                    attrList.Put(SchemaSymbols.ATT_ELEMENTFORMDEFAULT, allAttrs[ATT_ELEMENT_FD_D]);
                    // finalDefault = (#all | List of (extension | restriction | list | union))  : ''
                    attrList.Put(SchemaSymbols.ATT_FINALDEFAULT, allAttrs[ATT_FINAL_D_D]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // targetNamespace = anyURI
                    attrList.Put(SchemaSymbols.ATT_TARGETNAMESPACE, allAttrs[ATT_TARGET_N_N]);
                    // version = token
                    attrList.Put(SchemaSymbols.ATT_VERSION, allAttrs[ATT_VERSION_N]);
                    // xml:lang = language
                    attrList.Put(SchemaSymbols.ATT_XML_LANG, allAttrs[ATT_XML_LANG]);
                    fEleAttrsMapG[SchemaSymbols.ELT_SCHEMA] = attrList;

                    // for element "include" - global
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // schemaLocation = anyURI
                    attrList.Put(SchemaSymbols.ATT_SCHEMALOCATION, allAttrs[ATT_SCHEMA_L_R]);
                    fEleAttrsMapG[SchemaSymbols.ELT_INCLUDE] = attrList;
                    // for element "redefine" - global
                    fEleAttrsMapG[SchemaSymbols.ELT_REDEFINE] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapG[SchemaSymbols.ELT_INCLUDE] = attrList;
                    fEleAttrs11MapG[SchemaSymbols.ELT_REDEFINE] = attrList;
                    // for element "override" - global
                    fEleAttrs11MapG[SchemaSymbols.ELT_OVERRIDE] = attrList;

                    // for element "import" - global
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // namespace = anyURI
                    attrList.Put(SchemaSymbols.ATT_NAMESPACE, allAttrs[ATT_NAMESPACE_N]);
                    // schemaLocation = anyURI
                    attrList.Put(SchemaSymbols.ATT_SCHEMALOCATION, allAttrs[ATT_SCHEMA_L_N]);
                    fEleAttrsMapG[SchemaSymbols.ELT_IMPORT] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapG[SchemaSymbols.ELT_IMPORT] = attrList;

                    // for element "length" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // value = nonNegativeInteger
                    attrList.Put(SchemaSymbols.ATT_VALUE, allAttrs[ATT_VALUE_NNI_N]);
                    // fixed = boolean : false
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_D]);
                    fEleAttrsMapL[SchemaSymbols.ELT_LENGTH] = attrList;
                    // for element "minLength" - local
                    fEleAttrsMapL[SchemaSymbols.ELT_MINLENGTH] = attrList;
                    // for element "maxLength" - local
                    fEleAttrsMapL[SchemaSymbols.ELT_MAXLENGTH] = attrList;
                    // for element "fractionDigits" - local
                    fEleAttrsMapL[SchemaSymbols.ELT_FRACTIONDIGITS] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_LENGTH] = attrList;
                    fEleAttrs11MapL[SchemaSymbols.ELT_MINLENGTH] = attrList;
                    fEleAttrs11MapL[SchemaSymbols.ELT_MAXLENGTH] = attrList;
                    fEleAttrs11MapL[SchemaSymbols.ELT_FRACTIONDIGITS] = attrList;

                    // for element "totalDigits" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // value = positiveInteger
                    attrList.Put(SchemaSymbols.ATT_VALUE, allAttrs[ATT_VALUE_PI_N]);
                    // fixed = boolean : false
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_D]);
                    fEleAttrsMapL[SchemaSymbols.ELT_TOTALDIGITS] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_TOTALDIGITS] = attrList;

                    // for element "pattern" - local
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // value = string
                    attrList.Put(SchemaSymbols.ATT_VALUE, allAttrs[ATT_VALUE_STR_N]);
                    fEleAttrsMapL[SchemaSymbols.ELT_PATTERN] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_PATTERN] = attrList;

                    // for element "enumeration" - local
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // value = anySimpleType
                    attrList.Put(SchemaSymbols.ATT_VALUE, allAttrs[ATT_VALUE_STR_N]);
                    fEleAttrsMapL[SchemaSymbols.ELT_ENUMERATION] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_ENUMERATION] = attrList;

                    // for element "whiteSpace" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // value = preserve | replace | collapse
                    attrList.Put(SchemaSymbols.ATT_VALUE, allAttrs[ATT_VALUE_WS_N]);
                    // fixed = boolean : false
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_D]);
                    fEleAttrsMapL[SchemaSymbols.ELT_WHITESPACE] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_WHITESPACE] = attrList;

                    // for element "maxInclusive" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // value = anySimpleType
                    attrList.Put(SchemaSymbols.ATT_VALUE, allAttrs[ATT_VALUE_STR_N]);
                    // fixed = boolean : false
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_D]);
                    fEleAttrsMapL[SchemaSymbols.ELT_MAXINCLUSIVE] = attrList;
                    // for element "maxExclusive" - local
                    fEleAttrsMapL[SchemaSymbols.ELT_MAXEXCLUSIVE] = attrList;
                    // for element "minInclusive" - local
                    fEleAttrsMapL[SchemaSymbols.ELT_MININCLUSIVE] = attrList;
                    // for element "minExclusive" - local
                    fEleAttrsMapL[SchemaSymbols.ELT_MINEXCLUSIVE] = attrList;
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_MAXINCLUSIVE] = attrList;
                    fEleAttrs11MapL[SchemaSymbols.ELT_MAXEXCLUSIVE] = attrList;
                    fEleAttrs11MapL[SchemaSymbols.ELT_MININCLUSIVE] = attrList;
                    fEleAttrs11MapL[SchemaSymbols.ELT_MINEXCLUSIVE] = attrList;

                    //for element "maxScale", "minScale - local
                    attrList = Container.GetContainer(3);
                    //id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // value = integer
                    //attrList.put(SchemaSymbols.ATT_VALUE, allAttrs[ATT_VALUE_INT_N]);
                    attrList.Put(SchemaSymbols.ATT_VALUE, allAttrs[ATT_VALUE_INT]);
                    // fixed = boolean : false
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_D]);
                    //for element "maxScale", in Schema 1.1 - local
                    fEleAttrs11MapL[SchemaSymbols.ELT_MAXSCALE] = attrList;
                    //for element "minScale", in Schema 1.1 - local
                    fEleAttrs11MapL[SchemaSymbols.ELT_MINSCALE] = attrList;

                    // for element "explicitTimezone" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // value = optional | required | prohibited
                    attrList.Put(SchemaSymbols.ATT_VALUE, allAttrs[ATT_VALUE_ET_N]);
                    // fixed = boolean : false
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_D]);
                    // XML Schema 1.1 - same list
                    fEleAttrs11MapL[SchemaSymbols.ELT_EXPLICITTIMEZONE] = attrList;
                    // XML Schema 1.1
                    // same components - modified representation

                    // for element "schema" - global
                    attrList = Container.GetContainer(10);
                    // attributeFormDefault = (qualified | unqualified) : unqualified
                    attrList.Put(SchemaSymbols.ATT_ATTRIBUTEFORMDEFAULT, allAttrs[ATT_ATTRIBUTE_FD_D]);
                    // defaultAttributes = xs:QName
                    attrList.Put(SchemaSymbols.ATT_DEFAULTATTRIBUTES, allAttrs[ATT_DEFAULT_ATTRIBUTES_N]);
                    // blockDefault = (#all | List of (extension | restriction | substitution))  : ''
                    attrList.Put(SchemaSymbols.ATT_BLOCKDEFAULT, allAttrs[ATT_BLOCK_D_D]);
                    // xpathDefaultNamespace = (anyURI | (##defaultNamespace | ##targetNamespace | ##local))  : ##local
                    attrList.Put(SchemaSymbols.ATT_XPATH_DEFAULT_NS, allAttrs[ATT_DEFAULT_XPATH_NS_N]);
                    // elementFormDefault = (qualified | unqualified) : unqualified
                    attrList.Put(SchemaSymbols.ATT_ELEMENTFORMDEFAULT, allAttrs[ATT_ELEMENT_FD_D]);
                    // finalDefault = (#all | List of (extension | restriction | list | union))  : ''
                    attrList.Put(SchemaSymbols.ATT_FINALDEFAULT, allAttrs[ATT_FINAL_D_D]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // targetNamespace = anyURI
                    attrList.Put(SchemaSymbols.ATT_TARGETNAMESPACE, allAttrs[ATT_TARGET_N_N]);
                    // version = token
                    attrList.Put(SchemaSymbols.ATT_VERSION, allAttrs[ATT_VERSION_N]);
                    // xml:lang = language
                    attrList.Put(SchemaSymbols.ATT_XML_LANG, allAttrs[ATT_XML_LANG]);
                    fEleAttrs11MapG[SchemaSymbols.ELT_SCHEMA] = attrList;

                    // for element "attribute" - local name
                    attrList = Container.GetContainer(9);
                    // default = string
                    attrList.Put(SchemaSymbols.ATT_DEFAULT, allAttrs[ATT_DEFAULT_N]);
                    // fixed = string
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_N]);
                    // form = (qualified | unqualified)
                    attrList.Put(SchemaSymbols.ATT_FORM, allAttrs[ATT_FORM_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    // targeNamespace = anyURI
                    attrList.Put(SchemaSymbols.ATT_TARGETNAMESPACE, allAttrs[ATT_TARGET_N_N]);
                    // type = QName
                    attrList.Put(SchemaSymbols.ATT_TYPE, allAttrs[ATT_TYPE_N]);
                    // use = (optional | prohibited | required) : optional
                    attrList.Put(SchemaSymbols.ATT_USE, allAttrs[ATT_USE_D]);
                    // inheritable = boolean
                    attrList.Put(SchemaSymbols.ATT_INHERITABLE, allAttrs[ATT_INHERITABLE_N]);
                    fEleAttrs11MapL[ATTRIBUTE_N] = attrList;

                    // for element "element" - local name
                    attrList = Container.GetContainer(11);
                    // block = (#all | List of (extension | restriction | substitution))
                    attrList.Put(SchemaSymbols.ATT_BLOCK, allAttrs[ATT_BLOCK_N]);
                    // default = string
                    attrList.Put(SchemaSymbols.ATT_DEFAULT, allAttrs[ATT_DEFAULT_N]);
                    // fixed = string
                    attrList.Put(SchemaSymbols.ATT_FIXED, allAttrs[ATT_FIXED_N]);
                    // form = (qualified | unqualified)
                    attrList.Put(SchemaSymbols.ATT_FORM, allAttrs[ATT_FORM_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // maxOccurs = (nonNegativeInteger | unbounded)  : 1
                    attrList.Put(SchemaSymbols.ATT_MAXOCCURS, allAttrs[ATT_MAXOCCURS_D]);
                    // minOccurs = nonNegativeInteger : 1
                    attrList.Put(SchemaSymbols.ATT_MINOCCURS, allAttrs[ATT_MINOCCURS_D]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    // nillable = boolean : false
                    attrList.Put(SchemaSymbols.ATT_NILLABLE, allAttrs[ATT_NILLABLE_D]);
                    // targeNamespace = anyURI
                    attrList.Put(SchemaSymbols.ATT_TARGETNAMESPACE, allAttrs[ATT_TARGET_N_N]);
                    // type = QName
                    attrList.Put(SchemaSymbols.ATT_TYPE, allAttrs[ATT_TYPE_N]);
                    fEleAttrs11MapL[ELEMENT_N] = attrList;

                    // for element "complexType" - global
                    attrList = Container.GetContainer(7);
                    // abstract = boolean : false
                    attrList.Put(SchemaSymbols.ATT_ABSTRACT, allAttrs[ATT_ABSTRACT_D]);
                    // block = (#all | List of (extension | restriction))
                    attrList.Put(SchemaSymbols.ATT_BLOCK, allAttrs[ATT_BLOCK1_N]);
                    // final = (#all | List of (extension | restriction))
                    attrList.Put(SchemaSymbols.ATT_FINAL, allAttrs[ATT_FINAL_N]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // mixed = boolean : false
                    attrList.Put(SchemaSymbols.ATT_MIXED, allAttrs[ATT_MIXED_D]);
                    // name = NCName
                    attrList.Put(SchemaSymbols.ATT_NAME, allAttrs[ATT_NAME_R]);
                    // defaultAttributesApply = boolean : true
                    attrList.Put(SchemaSymbols.ATT_DEFAULTATTRIBUTESAPPLY, allAttrs[ATT_DEFAULT_ATTR_APPLY_D]);
                    fEleAttrs11MapG[SchemaSymbols.ELT_COMPLEXTYPE] = attrList;

                    // for element "complexType" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // mixed = boolean : false
                    attrList.Put(SchemaSymbols.ATT_MIXED, allAttrs[ATT_MIXED_D]);
                    // defaultAttributesApply = boolean : true
                    attrList.Put(SchemaSymbols.ATT_DEFAULTATTRIBUTESAPPLY, allAttrs[ATT_DEFAULT_ATTR_APPLY_D]);
                    fEleAttrs11MapL[SchemaSymbols.ELT_COMPLEXTYPE] = attrList;

                    // for element "selector" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // xpath = a subset of XPath expression
                    attrList.Put(SchemaSymbols.ATT_XPATH, allAttrs[ATT_XPATH_R]);
                    // xpathDefaultNamespace = (anyURI | (##defaultNamespace | ##targetNamespace | ##local))
                    attrList.Put(SchemaSymbols.ATT_XPATH_DEFAULT_NS, allAttrs[ATT_DEFAULT_XPATH_NS_N]);
                    fEleAttrs11MapL[SchemaSymbols.ELT_SELECTOR] = attrList;

                    // for element "field" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // xpath = a subset of XPath expression
                    attrList.Put(SchemaSymbols.ATT_XPATH, allAttrs[ATT_XPATH1_R]);
                    // xpathDefaultNamespace = (anyURI | (##defaultNamespace | ##targetNamespace | ##local))
                    attrList.Put(SchemaSymbols.ATT_XPATH_DEFAULT_NS, allAttrs[ATT_DEFAULT_XPATH_NS_N]);
                    fEleAttrs11MapL[SchemaSymbols.ELT_FIELD] = attrList;

                    // for element "any" - local
                    attrList = Container.GetContainer(7);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // maxOccurs = (nonNegativeInteger | unbounded)  : 1
                    attrList.Put(SchemaSymbols.ATT_MAXOCCURS, allAttrs[ATT_MAXOCCURS_D]);
                    // minOccurs = nonNegativeInteger : 1
                    attrList.Put(SchemaSymbols.ATT_MINOCCURS, allAttrs[ATT_MINOCCURS_D]);
                    // namespace = ((##any | ##other) | List of (anyURI | (##targetNamespace | ##local)) )
                    attrList.Put(SchemaSymbols.ATT_NAMESPACE, allAttrs[ATT_NAMESPACE1_N]);
                    // notNamespace = List of (anyURI | (##targetNamespace | ##local))
                    attrList.Put(SchemaSymbols.ATT_NOTNAMESPACE, allAttrs[ATT_NOTNAMESPACE_N]);
                    // notQName = List of (QName | (##defined | ##definedSibling))
                    attrList.Put(SchemaSymbols.ATT_NOTQNAME, allAttrs[ATT_NOTQNAME_N]);
                    // processContents = (lax | skip | strict) : strict
                    attrList.Put(SchemaSymbols.ATT_PROCESSCONTENTS, allAttrs[ATT_PROCESS_C_D]);
                    fEleAttrs11MapL[SchemaSymbols.ELT_ANY] = attrList;

                    // for element "anyAttribute" - local
                    attrList = Container.GetContainer(5);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // namespace = ((##any | ##other) | List of (anyURI | (##targetNamespace | ##local)) )
                    attrList.Put(SchemaSymbols.ATT_NAMESPACE, allAttrs[ATT_NAMESPACE1_N]);
                    // notNamespace = List of (anyURI | (##targetNamespace | ##local))
                    attrList.Put(SchemaSymbols.ATT_NOTNAMESPACE, allAttrs[ATT_NOTNAMESPACE_N]);
                    // notQName = List of (QName | (##defined | ##definedSibling))
                    attrList.Put(SchemaSymbols.ATT_NOTQNAME, allAttrs[ATT_NOTQNAME_N]);
                    // processContents = (lax | skip | strict) : strict
                    attrList.Put(SchemaSymbols.ATT_PROCESSCONTENTS, allAttrs[ATT_PROCESS_C_D]);
                    fEleAttrs11MapL[SchemaSymbols.ELT_ANYATTRIBUTE] = attrList;

                    // new components

                    // for element "alternative" - local
                    attrList = Container.GetContainer(4);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // test = an XPath expression
                    attrList.Put(SchemaSymbols.ATT_TEST, allAttrs[ATT_TEST_XPATH_R]);
                    // type = QName
                    attrList.Put(SchemaSymbols.ATT_TYPE, allAttrs[ATT_TYPE_N]);
                    // xpathDefaultNamespace = (anyURI | (##defaultNamespace | ##targetNamespace | ##local))
                    attrList.Put(SchemaSymbols.ATT_XPATH_DEFAULT_NS, allAttrs[ATT_DEFAULT_XPATH_NS_N]);
                    fEleAttrs11MapL[SchemaSymbols.ELT_ALTERNATIVE] = attrList;

                    // for element "assert" - local
                    attrList = Container.GetContainer(3);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // test = an XPath expression
                    attrList.Put(SchemaSymbols.ATT_TEST, allAttrs[ATT_TEST_XPATH_R]);
                    // xpathDefaultNamespace = (anyURI | (##defaultNamespace | ##targetNamespace | ##local))
                    attrList.Put(SchemaSymbols.ATT_XPATH_DEFAULT_NS, allAttrs[ATT_DEFAULT_XPATH_NS_N]);
                    fEleAttrs11MapL[SchemaSymbols.ELT_ASSERT] = attrList;
                    // for element "assertion" - local
                    fEleAttrs11MapL[SchemaSymbols.ELT_ASSERTION] = attrList;

                    // for element "defaultOpenContent" - global
                    attrList = Container.GetContainer(3);
                    // appliesToEmpty = boolean : false
                    attrList.Put(SchemaSymbols.ATT_APPLIESTOEMPTY, allAttrs[ATT_APPLIESTO_EMPTY_D]);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // mode = (interleave | suffix) : interleave
                    attrList.Put(SchemaSymbols.ATT_MODE, allAttrs[ATT_MODE_D]);
                    fEleAttrs11MapG[SchemaSymbols.ELT_DEFAULTOPENCONTENT] = attrList;

                    // for element "openContent" - local
                    attrList = Container.GetContainer(2);
                    // id = ID
                    attrList.Put(SchemaSymbols.ATT_ID, allAttrs[ATT_ID_N]);
                    // mode = (none | interleave | suffix) : interleave
                    attrList.Put(SchemaSymbols.ATT_MODE, allAttrs[ATT_MODE1_D]);
                    fEleAttrs11MapL[SchemaSymbols.ELT_OPENCONTENT] = attrList;
                }
        }

        protected internal const int DT_BLOCK = -1;

        protected internal const int DT_BLOCK1 = -2;

        protected internal const int DT_FINAL = -3;

        protected internal const int DT_FINAL1 = -4;

        protected internal const int DT_FINAL2 = -5;

        protected internal const int DT_FORM = -6;

        protected internal const int DT_MAXOCCURS = -7;

        protected internal const int DT_MAXOCCURS1 = -8;

        protected internal const int DT_MEMBERTYPES = -9;

        protected internal const int DT_MINOCCURS1 = -10;

        protected internal const int DT_NAMESPACE = -11;

        protected internal const int DT_PROCESSCONTENTS = -12;

        protected internal const int DT_USE = -13;

        protected internal const int DT_WHITESPACE = -14;

        protected internal const int DT_BOOLEAN = -15;

        protected internal const int DT_NONNEGINT = -16;

        protected internal const int DT_POSINT = -17;

        protected internal const int DT_XPATH_DEFAULT_NS = -18;

        protected internal const int DT_MODE = -19;

        protected internal const int DT_MODE1 = -20;

        protected internal const int DT_NOTNAMESPACE = -21;

        protected internal const int DT_NOTQNAME = -22;

        protected internal const int DT_INT = -23;

        protected internal const int DT_EXPLICITTIMEZONE = -24;

        // used to resolver namespace prefixes
        protected internal XSDHandler fSchemaHandler = null;

        // used to store symbols.
        protected internal SymbolTable fSymbolTable = null;

        // used to store the mapping from processed element to attributes
        protected internal Hashtable fNonSchemaAttrs = new Hashtable();

        // temprory vector, used to hold the namespace list
        protected internal ArrayList fNamespaceList = new ArrayList();

        // whether this attribute appeared in the current element
        // PORT: Java initializer uses 'this'; it runs at the start of the constructors.
        protected internal bool[] fSeen;

        private static bool[] fSeenTemp = new bool[ATTIDX_COUNT];

        // constructor. Sets fErrorReproter and get datatype validators
        public XSAttributeChecker(XSDHandler schemaHandler)
        {
            fSeen = new bool[ATTIDX_COUNT];
            fSchemaHandler = schemaHandler;
        }

        public virtual void Reset(SymbolTable symbolTable)
        {
            fSymbolTable = symbolTable;
            fNonSchemaAttrs.Clear();
        }

        public virtual string CheckTargetNamespace(Element element, XSDocumentInfo schemaDoc)
        {
            if (DOMUtil.GetAttr(element, SchemaSymbols.ATT_TARGETNAMESPACE) != null) {
                string value = DOMUtil.GetAttrValueTrimmed(element, SchemaSymbols.ATT_TARGETNAMESPACE);
                try {
                    fExtraDVs[DT_ANYURI].Validate(value, schemaDoc.fValidationContext, null);
                    return fSymbolTable.AddSymbol(value);
                } catch (InvalidDatatypeValueException) {
                    // REVISIT: bypass checking in checkAttributes?
                    // Ignore for now, it will be reported when we call checkAttributes
                }
            }
            return null;
        }

        /// <summary>
        /// Check whether the specified element conforms to the attributes restriction.
        /// an array of attribute values is returned. the caller must call
        /// <c>returnAttrArray</c> to return that array.
        /// </summary>
        /// <param name="element">which element to check</param>
        /// <param name="isGlobal">whether a child of &lt;schema&gt; or &lt;redefine&gt;</param>
        /// <param name="schemaDoc">the document where the element lives in</param>
        /// <returns>an array containing attribute values</returns>
        public virtual object[] CheckAttributes(Element element, bool isGlobal, XSDocumentInfo schemaDoc)
        {
            return CheckAttributes(element, isGlobal, schemaDoc, false);
        }

        /// <summary>
        /// Check whether the specified element conforms to the attributes restriction.
        /// an array of attribute values is returned. the caller must call
        /// <c>returnAttrArray</c> to return that array. This method also takes
        /// an extra parameter: if the element is "enumeration", whether to make a
        /// copy of the namespace context, so that the value can be resolved as a
        /// QName later.
        /// </summary>
        /// <param name="element">which element to check</param>
        /// <param name="isGlobal">whether a child of &lt;schema&gt; or &lt;redefine&gt;</param>
        /// <param name="schemaDoc">the document where the element lives in</param>
        /// <param name="enumAsQName">whether to tread enumeration value as QName</param>
        /// <returns>an array containing attribute values</returns>
        public virtual object[] CheckAttributes(Element element, bool isGlobal, XSDocumentInfo schemaDoc, bool enumAsQName)
        {
            if (element == null)
                return null;

            // get all attributes
            Attr[] attrs = DOMUtil.GetAttrs(element);

            // update NamespaceSupport
            ResolveNamespace(element, attrs, schemaDoc.fNamespaceSupport);

            string uri = DOMUtil.GetNamespaceURI(element);
            string elName = DOMUtil.GetLocalName(element);

            if (!SchemaSymbols.URI_SCHEMAFORSCHEMA.Equals(uri, StringComparison.Ordinal)) {
                ReportSchemaError("s4s-elt-schema-ns", new object[] {elName}, element);
            }

            Hashtable eleAttrsMap = (fSchemaHandler.fSchemaVersion < Constants.SCHEMA_VERSION_1_1)
                   ? fEleAttrsMapG : fEleAttrs11MapG;
            string lookupName = elName;

            // REVISIT: only local element and attribute are different from others.
            //          it's possible to have either name or ref. all the others
            //          are only allowed to have one of name or ref, or neither of them.
            //          we'd better move such checking to the traverser.
            if (!isGlobal) {
                eleAttrsMap = (fSchemaHandler.fSchemaVersion < Constants.SCHEMA_VERSION_1_1)
                    ? fEleAttrsMapL : fEleAttrs11MapL;
                if (elName.Equals(SchemaSymbols.ELT_ELEMENT, StringComparison.Ordinal)) {
                    if (DOMUtil.GetAttr(element, SchemaSymbols.ATT_REF) != null)
                        lookupName = ELEMENT_R;
                    else
                        lookupName = ELEMENT_N;
                } else if (elName.Equals(SchemaSymbols.ELT_ATTRIBUTE, StringComparison.Ordinal)) {
                    if (DOMUtil.GetAttr(element, SchemaSymbols.ATT_REF) != null)
                        lookupName = ATTRIBUTE_R;
                    else
                        lookupName = ATTRIBUTE_N;
                } else if (fSchemaHandler.fSchemaVersion==Constants.SCHEMA_VERSION_1_1 && DOMUtil.GetAttr(element, SchemaSymbols.ATT_REF)!=null) {
                    if (elName.Equals(SchemaSymbols.ELT_UNIQUE, StringComparison.Ordinal))
                        lookupName = UNIQUE_R;
                    else if (elName.Equals(SchemaSymbols.ELT_KEY, StringComparison.Ordinal))
                        lookupName = KEY_R;
                    else if (elName.Equals(SchemaSymbols.ELT_KEYREF, StringComparison.Ordinal))
                        lookupName = KEYREF_R;
                }
            }

            // get desired attribute list of this element
            Container attrList = (Container)eleAttrsMap[lookupName];
            if (attrList == null) {
                // should never gets here.
                // when this method is called, the call already knows that
                // the element can appear.
                ReportSchemaError("s4s-elt-invalid", new object[] {elName}, element);
                return null;
            }

            //Hashtable attrValues = new Hashtable();
            object[] attrValues = AvailableArray;
            //Hashtable otherValues = new Hashtable();
            long fromDefault = 0;

            // clear the "seen" flag.
            Array.Copy(fSeenTemp, 0, fSeen, 0, ATTIDX_COUNT);

            // traverse all attributes
            int length = attrs.Length;
            Attr sattr = null;
            for (int i = 0; i < length; i++) {
                sattr = attrs[i];
                // get the attribute name/value
                //String attrName = DOMUtil.getLocalName(sattr);
                string attrName = sattr.Name;
                string attrURI = DOMUtil.GetNamespaceURI(sattr);
                string attrVal = DOMUtil.GetValue(sattr);

                if (attrName.StartsWith("xml", StringComparison.Ordinal)) {
                    string attrPrefix = DOMUtil.GetPrefix(sattr);
                    // we don't want to add namespace declarations to the non-schema attributes
                    if ("xmlns".Equals(attrPrefix, StringComparison.Ordinal) || "xmlns".Equals(attrName, StringComparison.Ordinal)) {
                        continue;
                    }
                    // Both <schema> and <documentation> may have an xml:lang attribute.
                    // Set the URI for this attribute to null so that we process it
                    // like any other schema attribute.
                    else if (SchemaSymbols.ATT_XML_LANG.Equals(attrName, StringComparison.Ordinal) &&
                            (SchemaSymbols.ELT_SCHEMA.Equals(elName, StringComparison.Ordinal) ||
                                    SchemaSymbols.ELT_DOCUMENTATION.Equals(elName, StringComparison.Ordinal))) {
                        attrURI = null;
                    }
                }

                // for attributes with namespace prefix
                //
                if (attrURI != null && attrURI.Length != 0) {
                    // attributes with schema namespace are not allowed
                    // and not allowed on "document" and "appInfo"
                    if (attrURI.Equals(SchemaSymbols.URI_SCHEMAFORSCHEMA, StringComparison.Ordinal)) {
                        ReportSchemaError("s4s-att-not-allowed", new object[] {elName, attrName}, element);
                    }
                    else {
                        if(attrValues[ATTIDX_NONSCHEMA] == null) {
                            // these are usually small
                            attrValues[ATTIDX_NONSCHEMA] = new ArrayList(4) /* PORT: Vector(4, 2) */;
                        }
                        ((ArrayList)attrValues[ATTIDX_NONSCHEMA]).Add(attrName);
                        ((ArrayList)attrValues[ATTIDX_NONSCHEMA]).Add(attrVal);
                        // for attributes from other namespace
                        // store them in a list, and TRY to validate them after
                        // schema traversal (because it's "lax")
                        //otherValues.put(attrName, attrVal);
                        // REVISIT:  actually use this some day...
                        // String attrRName = attrURI + "," + attrName;
                        // Vector values = (Vector)fNonSchemaAttrs.get(attrRName);
                        // if (values == null) {
                            // values = new Vector();
                            // values.addElement(attrName);
                            // values.addElement(elName);
                            // values.addElement(attrVal);
                            // fNonSchemaAttrs.put(attrRName, values);
                        // }
                        // else {
                            // values.addElement(elName);
                            // values.addElement(attrVal);
                        // }
                    }
                    continue;
                }

                // check whether this attribute is allowed
                OneAttr oneAttr = attrList.Get(attrName);
                if (oneAttr == null) {
                    ReportSchemaError("s4s-att-not-allowed",
                                       new object[] {elName, attrName},
                                       element);
                    continue;
                }

                // we've seen this attribute
                fSeen[oneAttr.valueIndex] = true;

                // check the value against the datatype
                try {
                    // no checking on string needs to be done here.
                    // no checking on xpath needs to be done here.
                    // xpath values are validated in xpath parser
                    if (oneAttr.dvIndex >= 0) {
                        if (oneAttr.dvIndex != DT_STRING &&
                            oneAttr.dvIndex != DT_XPATH &&
                            oneAttr.dvIndex != DT_XPATH1) {
                            XSSimpleType dv = fExtraDVs[oneAttr.dvIndex];

                            // if version 1.1 and attr is subgroup, split the attrVal String and perform validation on each subgroup head
                            // will end up with multiple avalue
                            if (oneAttr.valueIndex == ATTIDX_SUBSGROUP) {
                                if (attrValues[ATTIDX_SUBSGROUP] == null) {
                                    attrValues[ATTIDX_SUBSGROUP] = new ArrayList();
                                }
                                if (fSchemaHandler.fSchemaVersion == Constants.SCHEMA_VERSION_1_1) {
                                    StringTokenizer st = new StringTokenizer(attrVal, " \n\t\r");
                                    while (st.HasMoreTokens()) {
                                        object avalue = dv.Validate(st.NextToken(), schemaDoc.fValidationContext, null);
                                        ModifyQNameForChameleonProcessing(schemaDoc, avalue);
                                        ((ArrayList)attrValues[ATTIDX_SUBSGROUP]).Add(avalue);
                                    }
                                }
                                else {
                                    object avalue = dv.Validate(attrVal, schemaDoc.fValidationContext, null);
                                    ModifyQNameForChameleonProcessing(schemaDoc, avalue);
                                    ((ArrayList)attrValues[ATTIDX_SUBSGROUP]).Add(avalue);
                                }
                            }
                            else {
                                object avalue = dv.Validate(attrVal, schemaDoc.fValidationContext, null);
                                if (oneAttr.dvIndex == DT_QNAME) {
                                   ModifyQNameForChameleonProcessing(schemaDoc, avalue);
                                }
                                attrValues[oneAttr.valueIndex] = avalue;
                            }
                        } else {
                            attrValues[oneAttr.valueIndex] = attrVal;
                        }
                    }
                    else {
                        attrValues[oneAttr.valueIndex] = Validate(attrValues, attrName, attrVal, oneAttr.dvIndex, schemaDoc);
                    }
                } catch (InvalidDatatypeValueException ide) {
                    ReportSchemaError("s4s-att-invalid-value",
                                       new object[] {elName, attrName, ide.Message},
                                       element);
                    if (oneAttr.dfltValue != null)
                        //attrValues.put(attrName, oneAttr.dfltValue);
                        attrValues[oneAttr.valueIndex] = oneAttr.dfltValue;
                }

                // For "enumeration", and type is possible to be a QName, we need
                // to return namespace context for later QName resolution.
                if (elName.Equals(SchemaSymbols.ELT_ENUMERATION, StringComparison.Ordinal) && enumAsQName) {
                    attrValues[ATTIDX_ENUMNSDECLS] = new SchemaNamespaceSupport(schemaDoc.fNamespaceSupport);
                }
            }

            // apply default values
            OneAttr[] reqAttrs = attrList.values;
            for (int i = 0; i < reqAttrs.Length; i++) {
                OneAttr oneAttr = reqAttrs[i];

                // if the attribute didn't apprear, and
                // if the attribute is optional with default value, apply it
                if (oneAttr.dfltValue != null && !fSeen[oneAttr.valueIndex]) {
                    //attrValues.put(oneAttr.name, oneAttr.dfltValue);
                    attrValues[oneAttr.valueIndex] = oneAttr.dfltValue;
                    #pragma warning disable CS0675 // PORT: Java sign-extends the operand the same way
                    fromDefault |= (1<<oneAttr.valueIndex);
                    #pragma warning restore CS0675
                }
            }

            attrValues[ATTIDX_FROMDEFAULT] = JavaLong.ValueOf(fromDefault);
            //attrValues[ATTIDX_OTHERVALUES] = otherValues;

            // Check that minOccurs isn't greater than maxOccurs.
            // p-props-correct 2.1
            if (attrValues[ATTIDX_MAXOCCURS] != null) {
                int min = ((XInt)attrValues[ATTIDX_MINOCCURS]).IntValue();
                int max = ((XInt)attrValues[ATTIDX_MAXOCCURS]).IntValue();
                if (max != SchemaSymbols.OCCURRENCE_UNBOUNDED) {
                    if (min > max) {
                        ReportSchemaError("p-props-correct.2.1",
                                           new object[] {elName, attrValues[ATTIDX_MINOCCURS], attrValues[ATTIDX_MAXOCCURS]},
                                           element);
                        attrValues[ATTIDX_MINOCCURS] = attrValues[ATTIDX_MAXOCCURS];
                    }
                }
            }

            return attrValues;
        }

        /*
        * If chameleon pre-processing is required, then this method would modify the QName value appropriately.
        *
        * @param schemaDoc     metadata about the schema document
        * @param qnameVal      validated QName value
        *
        */
        private void ModifyQNameForChameleonProcessing(XSDocumentInfo schemaDoc, object qnameVal)
        {
            // kludge to handle chameleon includes/redefines...
            QName qname = (QName)qnameVal;
            if(qname.prefix == XMLSymbols.EMPTY_STRING && qname.uri == null && schemaDoc.fIsChameleonSchema) {
               qname.uri = schemaDoc.fTargetNamespace;
            }
        }

        private object Validate(object[] attrValues, string attr, string ivalue, int dvIndex, XSDocumentInfo schemaDoc)
        {
            if (ivalue == null)
                return null;

            // To validate these types, we don't actually need to normalize the
            // strings. We only need to remove the whitespace from both ends.
            // In some special cases (list types), StringTokenizer can correctly
            // process the un-normalized whitespace.

            string value = XMLChar.Trim(ivalue);
            object retValue = null;
            ArrayList memberType;
            int choice;

            switch (dvIndex) {
            case DT_BOOLEAN:
                if (value.Equals(SchemaSymbols.ATTVAL_FALSE, StringComparison.Ordinal) ||
                    value.Equals(SchemaSymbols.ATTVAL_FALSE_0, StringComparison.Ordinal)) {
                    retValue = false;
                } else if (value.Equals(SchemaSymbols.ATTVAL_TRUE, StringComparison.Ordinal) ||
                           value.Equals(SchemaSymbols.ATTVAL_TRUE_1, StringComparison.Ordinal)) {
                    retValue = true;
                } else {
                    throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{value, "boolean"});
                }
                break;
            case DT_NONNEGINT:
                try {
                    if (value.Length > 0 && value[0] == '+')
                        value = value.Substring(1);
                    retValue = fXIntPool.GetXInt(JavaInteger.ParseInt(value));
                } catch (FormatException) {
                    throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{value, "nonNegativeInteger"});
                }
                if (((XInt)retValue).IntValue() < 0)
                    throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{value, "nonNegativeInteger"});
                break;
            case DT_POSINT:
                try {
                    if (value.Length > 0 && value[0] == '+')
                        value = value.Substring(1);
                    retValue = fXIntPool.GetXInt(JavaInteger.ParseInt(value));
                } catch (FormatException) {
                    throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{value, "positiveInteger"});
                }
                if (((XInt)retValue).IntValue() <= 0)
                    throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{value, "positiveInteger"});
                break;
            case DT_BLOCK:
                // block = (#all | List of (extension | restriction | substitution))
                choice = 0;
                if (value.Equals(SchemaSymbols.ATTVAL_POUNDALL, StringComparison.Ordinal)) {
                    choice = XSConstants.DERIVATION_SUBSTITUTION|XSConstants.DERIVATION_EXTENSION|
                             XSConstants.DERIVATION_RESTRICTION|XSConstants.DERIVATION_LIST|
                             XSConstants.DERIVATION_UNION;
                }
                else {
                    StringTokenizer t = new StringTokenizer(value, " \n\t\r");
                    while (t.HasMoreTokens()) {
                        string token = t.NextToken();

                        if (token.Equals(SchemaSymbols.ATTVAL_EXTENSION, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_EXTENSION;
                        }
                        else if (token.Equals(SchemaSymbols.ATTVAL_RESTRICTION, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_RESTRICTION;
                        }
                        else if (token.Equals(SchemaSymbols.ATTVAL_SUBSTITUTION, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_SUBSTITUTION;
                        }
                        else {
                            throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.3", new object[]{value, "(#all | List of (extension | restriction | substitution))"});
                        }
                    }
                }
                retValue = fXIntPool.GetXInt(choice);
                break;
            case DT_BLOCK1:
            case DT_FINAL:
                // block = (#all | List of (extension | restriction))
                // final = (#all | List of (extension | restriction))
                choice = 0;
                if (value.Equals(SchemaSymbols.ATTVAL_POUNDALL, StringComparison.Ordinal)) {
                    //choice = SchemaSymbols.EXTENSION|SchemaSymbols.RESTRICTION;
                    // REVISIT: if #all, then make the result the combination of
                    //          everything: substitution/externsion/restriction/list/union.
                    //          would this be a problem?
                    // the reason doing so is that when final/blockFinal on <schema>
                    // is #all, it's not always the same as the conbination of those
                    // values allowed by final/blockFinal.
                    // for example, finalDefault="#all" is not always the same as
                    // finalDefault="extension restriction".
                    // if finalDefault="#all", final on any simple type would be
                    // "extension restriction list union".
                    choice = XSConstants.DERIVATION_SUBSTITUTION|XSConstants.DERIVATION_EXTENSION|
                             XSConstants.DERIVATION_RESTRICTION|XSConstants.DERIVATION_LIST|
                             XSConstants.DERIVATION_UNION;
                }
                else {
                    StringTokenizer t = new StringTokenizer(value, " \n\t\r");
                    while (t.HasMoreTokens()) {
                        string token = t.NextToken();

                        if (token.Equals(SchemaSymbols.ATTVAL_EXTENSION, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_EXTENSION;
                        }
                        else if (token.Equals(SchemaSymbols.ATTVAL_RESTRICTION, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_RESTRICTION;
                        }
                        else {
                            throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.3", new object[]{value, "(#all | List of (extension | restriction))"});
                        }
                    }
                }
                retValue = fXIntPool.GetXInt(choice);
                break;
            case DT_FINAL1:
                // final = (#all | List of (list | union | restriction | extension))
                choice = 0;
                if (value.Equals(SchemaSymbols.ATTVAL_POUNDALL, StringComparison.Ordinal)) {
                    //choice = SchemaSymbols.RESTRICTION|SchemaSymbols.LIST|
                    //         SchemaSymbols.UNION;
                    // REVISIT: if #all, then make the result the combination of
                    //          everything: substitution/externsion/restriction/list/union.
                    //          would this be a problem?
                    // same reason as above DT_BLOCK1/DT_FINAL
                    choice = XSConstants.DERIVATION_SUBSTITUTION|XSConstants.DERIVATION_EXTENSION|
                             XSConstants.DERIVATION_RESTRICTION|XSConstants.DERIVATION_LIST|
                             XSConstants.DERIVATION_UNION;
                }
                else {
                    StringTokenizer t = new StringTokenizer(value, " \n\t\r");
                    while (t.HasMoreTokens()) {
                        string token = t.NextToken();

                        if (token.Equals(SchemaSymbols.ATTVAL_LIST, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_LIST;
                        }
                        else if (token.Equals(SchemaSymbols.ATTVAL_UNION, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_UNION;
                        }
                        else if (token.Equals(SchemaSymbols.ATTVAL_RESTRICTION, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_RESTRICTION;
                        }
                        else if (token.Equals(SchemaSymbols.ATTVAL_EXTENSION, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_EXTENSION;
                        }
                        else {
                            throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.3", new object[]{value, "(#all | List of (list | union | restriction | extension))"});
                        }
                    }
                }
                retValue = fXIntPool.GetXInt(choice);
                break;
            case DT_FINAL2:
                // finalDefault = (#all | List of (extension | restriction | list | union))
                choice = 0;
                if (value.Equals(SchemaSymbols.ATTVAL_POUNDALL, StringComparison.Ordinal)) {
                    //choice = SchemaSymbols.RESTRICTION|SchemaSymbols.LIST|
                    //         SchemaSymbols.UNION;
                    // REVISIT: if #all, then make the result the combination of
                    //          everything: substitution/externsion/restriction/list/union.
                    //          would this be a problem?
                    // same reason as above DT_BLOCK1/DT_FINAL
                    choice = XSConstants.DERIVATION_SUBSTITUTION|XSConstants.DERIVATION_EXTENSION|
                             XSConstants.DERIVATION_RESTRICTION|XSConstants.DERIVATION_LIST|
                             XSConstants.DERIVATION_UNION;
                }
                else {
                    StringTokenizer t = new StringTokenizer(value, " \n\t\r");
                    while (t.HasMoreTokens()) {
                        string token = t.NextToken();

                        if (token.Equals(SchemaSymbols.ATTVAL_EXTENSION, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_EXTENSION;
                        }
                        else if (token.Equals(SchemaSymbols.ATTVAL_RESTRICTION, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_RESTRICTION;
                        }
                        else if (token.Equals(SchemaSymbols.ATTVAL_LIST, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_LIST;
                        }
                        else if (token.Equals(SchemaSymbols.ATTVAL_UNION, StringComparison.Ordinal)) {
                            choice |= XSConstants.DERIVATION_UNION;
                        }
                        else {
                            throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.3", new object[]{value, "(#all | List of (extension | restriction | list | union))"});
                        }
                    }
                }
                retValue = fXIntPool.GetXInt(choice);
                break;
            case DT_FORM:
                // form = (qualified | unqualified)
                if (value.Equals(SchemaSymbols.ATTVAL_QUALIFIED, StringComparison.Ordinal))
                    retValue = INT_QUALIFIED;
                else if (value.Equals(SchemaSymbols.ATTVAL_UNQUALIFIED, StringComparison.Ordinal))
                    retValue = INT_UNQUALIFIED;
                else
                    throw new InvalidDatatypeValueException("cvc-enumeration-valid",
                                                            new object[]{value, "(qualified | unqualified)"});
                break;
            case DT_MAXOCCURS:
                // maxOccurs = (nonNegativeInteger | unbounded)
                if (value.Equals(SchemaSymbols.ATTVAL_UNBOUNDED, StringComparison.Ordinal)) {
                    retValue = INT_UNBOUNDED;
                } else {
                    try {
                        retValue = Validate(attrValues, attr, value, DT_NONNEGINT, schemaDoc);
                    } catch (FormatException) {
                        throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.3", new object[]{value, "(nonNegativeInteger | unbounded)"});
                    }
                }
                break;
            case DT_MAXOCCURS1:
                // maxOccurs = 1
                if (value.Equals("1", StringComparison.Ordinal))
                    retValue = fXIntPool.GetXInt(1);
                else
                    throw new InvalidDatatypeValueException("cvc-enumeration-valid",
                                                            new object[]{value, "(1)"});
                break;
            case DT_MEMBERTYPES:
                // memberTypes = List of QName
                memberType = new ArrayList();
                try {
                    StringTokenizer t = new StringTokenizer(value, " \n\t\r");
                    while (t.HasMoreTokens()) {
                        string token = t.NextToken();
                        QName qname = (QName)fExtraDVs[DT_QNAME].Validate(token, schemaDoc.fValidationContext, null);
                        // kludge to handle chameleon includes/redefines...
                        if(qname.prefix == XMLSymbols.EMPTY_STRING && qname.uri == null && schemaDoc.fIsChameleonSchema)
                            qname.uri = schemaDoc.fTargetNamespace;
                        memberType.Add(qname);
                    }
                    retValue = memberType;
                }
                catch (InvalidDatatypeValueException) {
                    throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.2", new object[]{value, "(List of QName)"});
                }
                break;
            case DT_MINOCCURS1:
                // minOccurs = (0 | 1)
                if (value.Equals("0", StringComparison.Ordinal))
                    retValue = fXIntPool.GetXInt(0);
                else if (value.Equals("1", StringComparison.Ordinal))
                    retValue = fXIntPool.GetXInt(1);
                else
                    throw new InvalidDatatypeValueException("cvc-enumeration-valid",
                                                            new object[]{value, "(0 | 1)"});
                break;
            case DT_NAMESPACE:
                // namespace = ((##any | ##other) | List of (anyURI | (##targetNamespace | ##local)) )
                if (value.Equals(SchemaSymbols.ATTVAL_TWOPOUNDANY, StringComparison.Ordinal)) {
                    // ##any
                    retValue = INT_ANY_ANY;
                } else if (value.Equals(SchemaSymbols.ATTVAL_TWOPOUNDOTHER, StringComparison.Ordinal)) {
                    // ##other
                    retValue = INT_ANY_NOT;
                    string[] list = new string[2];
                    list[0] = schemaDoc.fTargetNamespace;
                    list[1] = null;
                    attrValues[ATTIDX_NAMESPACE_LIST] = list;
                } else {
                    // list
                    retValue = INT_ANY_LIST;
                    attrValues[ATTIDX_NAMESPACE_LIST] = ProcessNamespaceList(value, schemaDoc);
                }
                break;
            case DT_PROCESSCONTENTS:
                // processContents = (lax | skip | strict)
                if (value.Equals(SchemaSymbols.ATTVAL_STRICT, StringComparison.Ordinal))
                    retValue = INT_ANY_STRICT;
                else if (value.Equals(SchemaSymbols.ATTVAL_LAX, StringComparison.Ordinal))
                    retValue = INT_ANY_LAX;
                else if (value.Equals(SchemaSymbols.ATTVAL_SKIP, StringComparison.Ordinal))
                    retValue = INT_ANY_SKIP;
                else
                    throw new InvalidDatatypeValueException("cvc-enumeration-valid",
                                                            new object[]{value, "(lax | skip | strict)"});
                break;
            case DT_USE:
                // use = (optional | prohibited | required)
                if (value.Equals(SchemaSymbols.ATTVAL_OPTIONAL, StringComparison.Ordinal))
                    retValue = INT_USE_OPTIONAL;
                else if (value.Equals(SchemaSymbols.ATTVAL_REQUIRED, StringComparison.Ordinal))
                    retValue = INT_USE_REQUIRED;
                else if (value.Equals(SchemaSymbols.ATTVAL_PROHIBITED, StringComparison.Ordinal))
                    retValue = INT_USE_PROHIBITED;
                else
                    throw new InvalidDatatypeValueException("cvc-enumeration-valid",
                                                            new object[]{value, "(optional | prohibited | required)"});
                break;
            case DT_MODE1:
                // value = none | interleave | suffix
                if (value.Equals(SchemaSymbols.ATTVAL_NONE, StringComparison.Ordinal)) {
                    retValue = INT_MODE_NONE;
                    break;
                }
                goto case DT_MODE; // PORT: Java falls through
            case DT_MODE:
                // value = interleave | suffix
                if (value.Equals(SchemaSymbols.ATTVAL_INTERLEAVE, StringComparison.Ordinal))
                    retValue = INT_MODE_INTERLEAVE;
                else if (value.Equals(SchemaSymbols.ATTVAL_SUFFIX, StringComparison.Ordinal))
                    retValue = INT_MODE_SUFFIX;
                else
                    throw new InvalidDatatypeValueException("cvc-enumeration-valid",
                                                            (dvIndex == DT_MODE1) ? new object[]{value, "(none | interleave | suffix)"}
                                                                                  : new object[]{value, "(interleave | sufix)"});
                break;
            case DT_NOTQNAME:
                {
                    // notQName = List of (QName | (##defined| ##definedSibling))
                    if (attrValues[ATTIDX_NOTQNAME] == null) {
                        attrValues[ATTIDX_NOTQNAME] = new ArrayList();
                    }
                    ArrayList notQNameList = (ArrayList)attrValues[ATTIDX_NOTQNAME];

                    // tokenize
                    StringTokenizer tokens = new StringTokenizer(value, " \n\t\r");
                    string token;
                    QName qname;
                    bool? definedKeyword = false;
                    bool? siblingKeyword = false;
                    try {
                        while (tokens.HasMoreTokens()) {
                            token = tokens.NextToken();
                            if (token.Equals(SchemaSymbols.ATTVAL_TWOPOUNDDEFINED, StringComparison.Ordinal)) {
                                definedKeyword = true;
                            }
                            else if (token.Equals(SchemaSymbols.ATTVAL_TWOPOUNDDEFINEDSIBLING, StringComparison.Ordinal)) {
                                siblingKeyword = true;
                            }
                            else {
                                // we have found a qname here
                                qname = (QName)fExtraDVs[DT_QNAME].Validate(token, schemaDoc.fValidationContext, null);
                                // check for duplicate qnames in the list
                                if (!notQNameList.Contains(qname)) {
                                    notQNameList.Add(qname);
                                }
                            }
                        }

                        // convert to a QName[] and add it back to the list
                        int num = notQNameList.Count;
                        QName[] list = new QName[num];
                        notQNameList.CopyTo(list, 0);
                        notQNameList.Clear();
                        notQNameList.Add(list);

                        // add ##defined and ##definedSibling keyword to the list
                        notQNameList.Add(definedKeyword);
                        notQNameList.Add(siblingKeyword);
                    } catch (InvalidDatatypeValueException) {
                        throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.3", new object[]{value, "(List of (QName | ##defined) )"});
                    }

                    retValue = notQNameList;
                }
                break;
            case DT_NOTNAMESPACE:
                // notNamespace = List of (anyURI | (##targetNamespace | ##local))
                retValue = ProcessNamespaceList(value, schemaDoc);
                break;
            case DT_WHITESPACE:
                // value = preserve | replace | collapse
                if (value.Equals(SchemaSymbols.ATTVAL_PRESERVE, StringComparison.Ordinal))
                    retValue = INT_WS_PRESERVE;
                else if (value.Equals(SchemaSymbols.ATTVAL_REPLACE, StringComparison.Ordinal))
                    retValue = INT_WS_REPLACE;
                else if (value.Equals(SchemaSymbols.ATTVAL_COLLAPSE, StringComparison.Ordinal))
                    retValue = INT_WS_COLLAPSE;
                else
                    throw new InvalidDatatypeValueException("cvc-enumeration-valid",
                                                            new object[]{value, "(preserve | replace | collapse)"});
                break;
            case DT_XPATH_DEFAULT_NS:
                // value = anyURI | ##defaultNamespace | ##targetNamespace | ##local
                retValue = null;
                if (value.Equals(SchemaSymbols.ATTVAL_TWOPOUNDTARGETNS, StringComparison.Ordinal)) {
                    retValue = schemaDoc.fTargetNamespace;
                } else if (value.Equals(SchemaSymbols.ATTVAL_TWOPOUNDDEFAULTNS, StringComparison.Ordinal)) {
                    retValue = schemaDoc.fValidationContext.GetURI(XMLSymbols.EMPTY_STRING);
                    if (retValue != null) {
                        retValue = fSymbolTable.AddSymbol((string)retValue);
                    }
                    attrValues[ATTIDX_XPATHDEFAULTNS_TWOPOUNDDFLT] = true;
                } else if (!value.Equals(SchemaSymbols.ATTVAL_TWOPOUNDLOCAL, StringComparison.Ordinal)){
                    // we have found namespace URI here
                    // need to add it to the symbol table
                    try {
                        fExtraDVs[DT_ANYURI].Validate(value, schemaDoc.fValidationContext, null);
                        retValue = fSymbolTable.AddSymbol(value);
                    } catch (InvalidDatatypeValueException) {
                        throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.3", new object[]{value, "anyURI | ##defaultNamespace | ##targetNamespace | ##local"});
                    }
                }
                break;
            case DT_INT:
                {
                    bool isPositive = false;
                    try {
                        if (value.Length > 0 &&  value[0] == '+') {
                            isPositive = true;
                            value = value.Substring(1);
                        }
                        retValue = fXIntPool.GetXInt(JavaInteger.ParseInt(value));
                    } catch (FormatException) {
                        throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{value, "Integer"});
                    }
                    if (isPositive && (((XInt)retValue).IntValue() < 0)) {
                        throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.1", new object[]{"+" + value, "Integer"});
                    }
                }
                break;
            case DT_EXPLICITTIMEZONE:
                // value = optional | required | prohibited
                if (value.Equals(SchemaSymbols.ATTVAL_OPTIONAL, StringComparison.Ordinal))
                    retValue = INT_ET_OPTION;
                else if (value.Equals(SchemaSymbols.ATTVAL_REQUIRED, StringComparison.Ordinal))
                    retValue = INT_ET_REQUIRED;
                else if (value.Equals(SchemaSymbols.ATTVAL_PROHIBITED, StringComparison.Ordinal))
                    retValue = INT_ET_PROHIBITED;
                else
                    throw new InvalidDatatypeValueException("cvc-enumeration-valid",
                                                            new object[]{value, "(optional | required | prohibited)"});
                break;
            }
            return retValue;
        }

        private string[] ProcessNamespaceList(string value, XSDocumentInfo schemaDoc)
        {
            fNamespaceList.Clear();

            // tokenize
            StringTokenizer tokens = new StringTokenizer(value, " \n\t\r");
            string token;
            string tempNamespace;
            try {
                while (tokens.HasMoreTokens()) {
                    token = tokens.NextToken();
                    if (token.Equals(SchemaSymbols.ATTVAL_TWOPOUNDLOCAL, StringComparison.Ordinal)) {
                        tempNamespace = null;
                    } else if (token.Equals(SchemaSymbols.ATTVAL_TWOPOUNDTARGETNS, StringComparison.Ordinal)) {
                        tempNamespace = schemaDoc.fTargetNamespace;
                    } else {
                        // we have found namespace URI here
                        // need to add it to the symbol table
                        fExtraDVs[DT_ANYURI].Validate(token, schemaDoc.fValidationContext, null);
                        tempNamespace = fSymbolTable.AddSymbol(token);
                    }

                    //check for duplicate namespaces in the list
                    if (!fNamespaceList.Contains(tempNamespace)) {
                        fNamespaceList.Add(tempNamespace);
                    }
                }
            } catch (InvalidDatatypeValueException) {
                throw new InvalidDatatypeValueException("cvc-datatype-valid.1.2.3", new object[]{value, "((##any | ##other) | List of (anyURI | (##targetNamespace | ##local)) )"});
            }

            // convert the vector to an array
            int num = fNamespaceList.Count;
            string[] list = new string[num];
            fNamespaceList.CopyTo(list, 0);
            return list;
        }

        internal virtual void ReportSchemaError(string key, object[] args, Element ele)
        {
            fSchemaHandler.ReportSchemaError(key, args, ele);
        }

        // validate attriubtes from non-schema namespaces
        // REVISIT: why we store the attributes in this way? why not just a list
        //          of structure {element node, attr name/qname, attr value)?
        // REVISIT: pass the proper element node to reportSchemaError
        public virtual void CheckNonSchemaAttributes(XSGrammarBucket grammarBucket)
        {
            // for all attributes
            Iterator entries = fNonSchemaAttrs.ToIterator();
            XSAttributeDecl attrDecl;
            while (entries.HasNext()) {
                DictionaryEntry entry = (DictionaryEntry) entries.Next();
                // get name, uri, localpart
                string attrRName = (string) entry.Key;
                string attrURI = attrRName.Substring(0, attrRName.IndexOf(','));
                string attrLocal = attrRName.Substring(attrRName.IndexOf(',')+1);
                // find associated grammar
                SchemaGrammar sGrammar = grammarBucket.GetGrammar(attrURI);
                if (sGrammar == null) {
                    continue;
                }
                // and get the datatype validator, if there is one
                attrDecl = sGrammar.GetGlobalAttributeDecl(attrLocal);
                if (attrDecl == null) {
                    continue;
                }
                XSSimpleType dv = (XSSimpleType)attrDecl.TypeDefinition;
                if (dv == null) {
                    continue;
                }

                // get all values appeared with this attribute name
                ArrayList values = (ArrayList) entry.Value;
                string elName;
                string attrName = (string)values[0];
                // for each of the values
                int count = values.Count;
                for (int i = 1; i < count; i += 2) {
                    elName = (string)values[i];
                    try {
                        // and validate it using the XSSimpleType
                        // REVISIT: what would be the proper validation context?
                        //          guess we need to save that in the vectors too.
                        dv.Validate((string)values[i+1], null, null);
                    } catch(InvalidDatatypeValueException ide) {
                        ReportSchemaError("s4s-att-invalid-value",
                                           new object[] {elName, attrName, ide.Message},
                                           null);
                    }
                }
            }
        }

        // normalize the string according to the whiteSpace facet
        public static string Normalize(string content, short ws)
        {
            int len = content == null ? 0 : content.Length;
            if (len == 0 || ws == XSSimpleTypeConstants.WS_PRESERVE)
                return content;

            StringBuilder sb = new StringBuilder();
            if (ws == XSSimpleTypeConstants.WS_REPLACE) {
                char ch;
                // when it's replace, just replace #x9, #xa, #xd by #x20
                for (int i = 0; i < len; i++) {
                    ch = content[i];
                    if (ch != 0x9 && ch != 0xa && ch != 0xd)
                        sb.Append(ch);
                    else
                        sb.Append((char)0x20);
                }
            } else {
                char ch;
                int i;
                bool isLeading = true;
                // when it's collapse
                for (i = 0; i < len; i++) {
                    ch = content[i];
                    // append real characters, so we passed leading ws
                    if (ch != 0x9 && ch != 0xa && ch != 0xd && ch != 0x20) {
                        sb.Append(ch);
                        isLeading = false;
                    }
                    else {
                        // for whitespaces, we skip all following ws
                        for (; i < len-1; i++) {
                            ch = content[i+1];
                            if (ch != 0x9 && ch != 0xa && ch != 0xd && ch != 0x20)
                                break;
                        }
                        // if it's not a leading or tailing ws, then append a space
                        if (i < len - 1 && !isLeading)
                            sb.Append((char)0x20);
                    }
                }
            }

            return sb.ToString();
        }

        // the following part implements an attribute-value-array pool.
        // when checkAttribute is called, it calls getAvailableArray to get
        // an array from the pool; when the caller is done with the array,
        // it calls returnAttrArray to return that array to the pool.
        
        // initial size of the array pool. 10 is big enough
        internal const int INIT_POOL_SIZE = 10;

        // the incremental size of the array pool
        internal const int INC_POOL_SIZE = 10;

        // the array pool
        internal object[][] fArrayPool = JavaArrays.NewArray<object>(INIT_POOL_SIZE, ATTIDX_COUNT);

        // used to clear the returned array
        // I think System.arrayCopy is more efficient than setting 35 fields to null
        private static object[] fTempArray = new object[ATTIDX_COUNT];

        // current position of the array pool (# of arrays not returned)
        internal int fPoolPos = 0;

        // get the next available array
        protected internal virtual object[] AvailableArray
        {
            get
            {
                // if no array left in the pool, increase the pool size
                if (fArrayPool.Length == fPoolPos) {
                    // increase size
                    fArrayPool = new object[fPoolPos+INC_POOL_SIZE][];
                    // initialize each *new* array
                    for (int i = fPoolPos; i < fArrayPool.Length; i++)
                        fArrayPool[i] = new object[ATTIDX_COUNT];
                }
                // get the next available one
                object[] retArray = fArrayPool[fPoolPos];
                // clear it from the pool. this is for GC: if a caller forget to
                // return the array, we want that array to be GCed.
                fArrayPool[fPoolPos++] = null;
                // to make sure that one array is not returned twice, we use
                // the last entry to indicate whether an array is already returned
                // now set it to false.
                Array.Copy(fTempArray, 0, retArray, 0, ATTIDX_COUNT-1);
                retArray[ATTIDX_ISRETURNED] = false;
                retArray[ATTIDX_XPATHDEFAULTNS_TWOPOUNDDFLT] = false;

                return retArray;
            }
        }

        // return an array back to the pool
        public virtual void ReturnAttrArray(object[] attrArray, XSDocumentInfo schemaDoc)
        {
            // pop the namespace context
            if (schemaDoc != null)
                schemaDoc.fNamespaceSupport.PopContext();

            // if 1. the pool is full; 2. the array is null;
            // 3. the array is of wrong size; 4. the array is already returned
            // then we can't accept this array to be returned
            if (fPoolPos == 0 ||
                attrArray == null ||
                attrArray.Length != ATTIDX_COUNT ||
                ((bool?)attrArray[ATTIDX_ISRETURNED]).Value) {
                return;
            }

            // mark this array as returned
            attrArray[ATTIDX_ISRETURNED] = true;
            // better clear nonschema vector
            if(attrArray[ATTIDX_NONSCHEMA] != null)
                ((ArrayList)attrArray[ATTIDX_NONSCHEMA]).Clear();
            // clear the subsgroup vector
            if(attrArray[ATTIDX_SUBSGROUP] != null)
                ((ArrayList)attrArray[ATTIDX_SUBSGROUP]).Clear();
            // clear notQname vector
            if (attrArray[ATTIDX_NOTQNAME] != null)
                ((ArrayList)attrArray[ATTIDX_NOTQNAME]).Clear();
            // and put it into the pool
            fArrayPool[--fPoolPos] = attrArray;
        }

        public virtual void ResolveNamespace(Element element, Attr[] attrs, SchemaNamespaceSupport nsSupport)
        {
            // push the namespace context
            nsSupport.PushContext();

            // search for new namespace bindings
            int length = attrs.Length;
            Attr sattr = null;
            string rawname, prefix, uri;
            for (int i = 0; i < length; i++) {
                sattr = attrs[i];
                rawname = DOMUtil.GetName(sattr);
                prefix = null;
                if (rawname.Equals(XMLSymbols.PREFIX_XMLNS, StringComparison.Ordinal))
                    prefix = XMLSymbols.EMPTY_STRING;
                else if (rawname.StartsWith("xmlns:", StringComparison.Ordinal))
                    prefix = fSymbolTable.AddSymbol(DOMUtil.GetLocalName(sattr));
                if (prefix != null) {
                    uri = fSymbolTable.AddSymbol(DOMUtil.GetValue(sattr));
                    nsSupport.DeclarePrefix(prefix, uri.Length!=0 ? uri : null);
                }
            }
        }
    }

    internal class OneAttr
    {
        // name of the attribute
        public string name;

        // index of the datatype validator
        public int dvIndex;

        // whether it's optional, and has default value
        public int valueIndex;

        // the default value of this attribute
        public object dfltValue;

        public OneAttr(string name, int dvIndex, int valueIndex, object dfltValue)
        {
            this.name = name;
            this.dvIndex = dvIndex;
            this.valueIndex = valueIndex;
            this.dfltValue = dfltValue;
        }
    }

    internal abstract class Container
    {
        internal const int THRESHOLD = 5;

        internal static Container GetContainer(int size)
        {
            if (size > THRESHOLD)
                return new LargeContainer(size);
            else
                return new SmallContainer(size);
        }

        internal abstract void Put(string key, OneAttr value);

        internal abstract OneAttr Get(string key);

        internal OneAttr[] values;

        internal int pos = 0;
    }

    internal class SmallContainer : Container
    {
        internal string[] keys;

        internal SmallContainer(int size)
        {
            keys = new string[size];
            values = new OneAttr[size];
        }

        internal override void Put(string key, OneAttr value)
        {
            keys[pos] = key;
            values[pos++] = value;
        }

        internal override OneAttr Get(string key)
        {
            for (int i = 0; i < pos; i++) {
                if (keys[i].Equals(key, StringComparison.Ordinal)) {
                    return values[i];
                }
            }
            return null;
        }
    }

    internal class LargeContainer : Container
    {
        internal Hashtable items;

        internal LargeContainer(int size)
        {
            items = new Hashtable(size*2+1);
            values = new OneAttr[size];
        }

        internal override void Put(string key, OneAttr value)
        {
            items[key] = value;
            values[pos++] = value;
        }

        internal override OneAttr Get(string key)
        {
            OneAttr ret = (OneAttr)items[key];
            return ret;
        }
    }
}
